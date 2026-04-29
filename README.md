# 💼 Case Itaú - API de Fundos

## 📌 Descrição
Este projeto consiste na refatoração de uma API de Fundos originalmente fornecida com problemas de qualidade de código, organização e tratamento de erros.

O objetivo foi melhorar a estrutura da aplicação, aplicar boas práticas e corrigir falhas existentes, mantendo a funcionalidade original.

---

## 🚀 Tecnologias utilizadas

- .NET (ASP.NET Core)
- SQLite
- ADO.NET

---

## 🛠️ Melhorias realizadas

### ✅ Correção de bug crítico
- Corrigido erro no método GET após inserção de novo fundo
- Problema identificado: uso de `decimal.Parse` em campo nullable (`PATRIMONIO`)
- Solução: tratamento adequado de valores nulos (`DBNull`)

---

### ✅ Refatoração de arquitetura
- Remoção de lógica de acesso a dados do Controller
- Criação da camada de serviço (`FundoService`)
- Aplicação do princípio de responsabilidade única (SRP)

---

### ✅ Segurança
- Substituição de SQL concatenado por queries parametrizadas
- Prevenção de vulnerabilidade de SQL Injection

---

### ✅ Legibilidade e manutenção
- Remoção de índices mágicos (`reader[0]`, `reader[1]`)
- Uso de nomes de colunas (`reader["NOME"]`)
- Código mais claro e menos propenso a erros

---

### ✅ Validação de dados
- Implementação de validações básicas:
  - Código obrigatório
  - Nome obrigatório
  - CNPJ com 14 caracteres
  - CódigoTipo válido
  - Patrimônio não negativo

---

### ✅ Boas práticas REST
- Ajuste no retorno do POST (`CreatedAtAction`)
- Uso adequado de status HTTP (200, 400, 404)

---

## 🔍 Endpoints disponíveis

| Método | Endpoint | Descrição |
|--------|---------|----------|
| GET | /api/fundo | Lista todos os fundos |
| GET | /api/fundo/{codigo} | Busca fundo por código |
| POST | /api/fundo | Cria novo fundo |
| PUT | /api/fundo/{codigo} | Atualiza fundo |
| DELETE | /api/fundo/{codigo} | Remove fundo |
| PUT | /api/fundo/{codigo}/patrimonio | Atualiza patrimônio |

---

## ▶️ Como executar o projeto

```bash
dotnet restore
dotnet run
```

## 📂 Estrutura do projeto

- **Controllers** → Camada de entrada HTTP  
- **Services** → Regras de negócio e acesso a dados  
- **Model** → Entidades  

## 🧪 Testes

Testes realizados manualmente via requisições HTTP para validação dos endpoints.