using System;
using System.Collections.Generic;
using System.Data.SQLite;
using CaseItau.API.Model;
using Microsoft.Extensions.Configuration;

namespace CaseItau.API.Services
{
    public class FundoService
    {
        //private readonly string _connectionString = "Data Source=dbCaseItau.s3db";
        private readonly string _connectionString;

        public FundoService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Fundo> Listar()
        {
            var lista = new List<Fundo>();

            using (var con = new SQLiteConnection(_connectionString))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText = @"SELECT F.*, T.NOME AS NOME_TIPO 
                                    FROM FUNDO F 
                                    INNER JOIN TIPO_FUNDO T 
                                    ON T.CODIGO = F.CODIGO_TIPO";

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var f = new Fundo();

                    f.Codigo = reader["CODIGO"].ToString();
                    f.Nome = reader["NOME"].ToString();
                    f.Cnpj = reader["CNPJ"].ToString();
                    f.CodigoTipo = Convert.ToInt32(reader["CODIGO_TIPO"]);

                    var patrimonioValue = reader["PATRIMONIO"];
                    f.Patrimonio = patrimonioValue == DBNull.Value
                        ? (decimal?)null
                        : Convert.ToDecimal(patrimonioValue);

                    f.NomeTipo = reader["NOME_TIPO"].ToString();

                    lista.Add(f);
                }
            }

            return lista;
        }

        public Fundo BuscarPorCodigo(string codigo)
        {
            using (var con = new SQLiteConnection(_connectionString))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText = @"SELECT F.*, T.NOME AS NOME_TIPO 
                                    FROM FUNDO F 
                                    INNER JOIN TIPO_FUNDO T 
                                    ON T.CODIGO = F.CODIGO_TIPO 
                                    WHERE F.CODIGO = @codigo";

                cmd.Parameters.AddWithValue("@codigo", codigo);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    var f = new Fundo();

                    f.Codigo = reader["CODIGO"].ToString();
                    f.Nome = reader["NOME"].ToString();
                    f.Cnpj = reader["CNPJ"].ToString();
                    f.CodigoTipo = Convert.ToInt32(reader["CODIGO_TIPO"]);

                    var patrimonioValue = reader["PATRIMONIO"];
                    f.Patrimonio = patrimonioValue == DBNull.Value
                        ? (decimal?)null
                        : Convert.ToDecimal(patrimonioValue);

                    f.NomeTipo = reader["NOME_TIPO"].ToString();

                    return f;
                }
            }

            return null;
        }

        public void Criar(Fundo value)
        {
            using (var con = new SQLiteConnection(_connectionString))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText = @"INSERT INTO FUNDO 
                                    (CODIGO, NOME, CNPJ, CODIGO_TIPO, PATRIMONIO)
                                    VALUES (@codigo, @nome, @cnpj, @tipo, NULL)";

                cmd.Parameters.AddWithValue("@codigo", value.Codigo);
                cmd.Parameters.AddWithValue("@nome", value.Nome);
                cmd.Parameters.AddWithValue("@cnpj", value.Cnpj);
                cmd.Parameters.AddWithValue("@tipo", value.CodigoTipo);

                cmd.ExecuteNonQuery();
            }
        }

        public void Atualizar(string codigo, Fundo value)
        {
            using (var con = new SQLiteConnection(_connectionString))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText = @"UPDATE FUNDO 
                                    SET NOME = @nome, 
                                        CNPJ = @cnpj, 
                                        CODIGO_TIPO = @tipo 
                                    WHERE CODIGO = @codigo";

                cmd.Parameters.AddWithValue("@nome", value.Nome);
                cmd.Parameters.AddWithValue("@cnpj", value.Cnpj);
                cmd.Parameters.AddWithValue("@tipo", value.CodigoTipo);
                cmd.Parameters.AddWithValue("@codigo", codigo);

                cmd.ExecuteNonQuery();
            }
        }

        public void Deletar(string codigo)
        {
            using (var con = new SQLiteConnection(_connectionString))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM FUNDO WHERE CODIGO = @codigo";

                cmd.Parameters.AddWithValue("@codigo", codigo);

                cmd.ExecuteNonQuery();
            }
        }

        public void MovimentarPatrimonio(string codigo, decimal valor)
        {
            using (var con = new SQLiteConnection(_connectionString))
            {
                con.Open();

                var cmd = con.CreateCommand();
                cmd.CommandText = @"UPDATE FUNDO 
                                    SET PATRIMONIO = IFNULL(PATRIMONIO, 0) + @valor 
                                    WHERE CODIGO = @codigo";

                cmd.Parameters.AddWithValue("@valor", valor);
                cmd.Parameters.AddWithValue("@codigo", codigo);

                cmd.ExecuteNonQuery();
            }
        }
    }
}