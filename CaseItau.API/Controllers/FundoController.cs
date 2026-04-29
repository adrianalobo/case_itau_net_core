using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CaseItau.API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SQLite;
using CaseItau.API.Services;

namespace CaseItau.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FundoController : ControllerBase
    {
        private readonly FundoService _service;

        public FundoController(FundoService service)
        {
            _service = service;
        }

        // GET: api/Fundo
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.Listar());
        }

        // GET: api/Fundo/ITAUTESTE01
        [HttpGet("{codigo}")]
        public IActionResult Get(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                return BadRequest("Código é obrigatório");

            var fundo = _service.BuscarPorCodigo(codigo);

            if (fundo == null)
                return NotFound("Fundo não encontrado");

            return Ok(fundo);
        }

        // POST: api/Fundo
        [HttpPost]
        public IActionResult Post([FromBody] Fundo value)
        {
            var erro = ValidarFundo(value);
            if (erro != null)
                return BadRequest(erro);

            _service.Criar(value);

            return CreatedAtAction(nameof(Get), new { codigo = value.Codigo }, value);
        }

        // PUT: api/Fundo/ITAUTESTE01
        [HttpPut("{codigo}")]
        public IActionResult Put(string codigo, [FromBody] Fundo value)
        {
            if (string.IsNullOrEmpty(codigo))
                return BadRequest("Código é obrigatório");

            var erro = ValidarFundo(value);
            if (erro != null)
                return BadRequest(erro);

            _service.Atualizar(codigo, value);

            return Ok();
        }

        // DELETE: api/Fundo/ITAUTESTE01
        [HttpDelete("{codigo}")]
        public IActionResult Delete(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                return BadRequest("Código é obrigatório");

            _service.Deletar(codigo);

            return Ok();
        }

        [HttpPut("{codigo}/patrimonio")]
        public IActionResult MovimentarPatrimonio(string codigo, [FromBody] decimal valor)
        {
            if (string.IsNullOrEmpty(codigo))
                return BadRequest("Código é obrigatório");

            if (valor == 0)
                return BadRequest("Valor não pode ser zero");

            _service.MovimentarPatrimonio(codigo, valor);

            return Ok();
        }

        // VALIDACAO CENTRALIZADA
        private string ValidarFundo(Fundo f)
        {
            if (f == null)
                return "Objeto inválido";

            if (string.IsNullOrEmpty(f.Codigo))
                return "Código é obrigatório";

            if (f.Codigo.Length > 20)
                return "Código deve ter no máximo 20 caracteres";

            if (string.IsNullOrEmpty(f.Nome))
                return "Nome é obrigatório";

            if (f.Nome.Length > 100)
                return "Nome deve ter no máximo 100 caracteres";

            if (string.IsNullOrEmpty(f.Cnpj))
                return "CNPJ é obrigatório";

            if (f.Cnpj.Length != 14)
                return "CNPJ deve ter 14 caracteres";

            if (f.CodigoTipo <= 0)
                return "CódigoTipo inválido";

            if (f.Patrimonio < 0)
                return "Patrimônio não pode ser negativo";

            return null;
        }
    }
}
