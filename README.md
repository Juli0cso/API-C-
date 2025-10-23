#  Maromba API 

Este é um projeto de API REST para o trabalho de Desenvolvimento de Sistemas, com o objetivo de gerenciar uma ficha de treino.

A API permite operações CRUD (Criar, Ler, Atualizar, Deletar) para a entidade `Exercicio`.

## Tecnologias Utilizadas

* .NET 9 (C#)
* ASP.NET Core Web API
* Entity Framework Core 9
* SQLite

## Como Rodar o Projeto

1.  Clone o repositório.
2.  Abra um terminal e navegue para a pasta `MarombaApi`:
    cd MarombaApiProjeto/MarombaApi

3.  Crie o banco de dados (o arquivo `maromba.db`):
    dotnet ef database update
  
4.  Execute a API:
    dotnet run

5.  A API estará rodando em (verifique seu terminal, ex: `http://localhost:5123`).
6.  Acesse a documentação e os testes via Swagger em `/swagger`.

## Entidade: Exercicio

| Campo           | Tipo     | Validação                           |
| --------------- | -------- | ----------------------------------- |
| `Id`            | `int`    | Chave Primária                      |
| `Nome`          | `string` | Obrigatório, 3-50 chars, Único      |
| `GrupoMuscular` | `string` | Obrigatório, máx 30 chars           |
| `Series`        | `int`    | Obrigatório, Range (1-10)           |
| `Repeticoes`    | `string` | Obrigatório, máx 20 chars           |
| `DescansoSegundos` | `int` | Obrigatório, Range (30-300)         |
| `DataCadastro`  | `DateTime` | Gerado automaticamente              |

## Rotas da API (Endpoints)

#### `POST /api/exercicios`
Cria um novo exercício.
* **Respostas:** `201 Created`, `400 Bad Request`, `409 Conflict`.

#### `GET /api/exercicios`
Lista todos os exercícios.
* **Respostas:** `200 OK`.

#### `GET /api/exercicios/{id}`
Busca um exercício específico.
* **Respostas:** `200 OK`, `404 Not Found`.

#### `PUT /api/exercicios/{id}`
Atualiza um exercício existente.
* **Respostas:** `204 No Content`, `400 Bad Request`, `404 Not Found`.

#### `DELETE /api/exercicios/{id}`
Deleta um exercício.
* **Respostas:** `204 No Content`, `404 Not Found`.