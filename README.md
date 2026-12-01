# Estoque da Loja — Trabalho Prático C# / .NET Core

Trabalho Prático da disciplina **Desenvolvimento em C# e .NET Core** (Sistemas de Informação — UNIPAM).

## 1. Identificação

| | |
|---|---|
| **Integrante** | Bruno Carvalho |
| **Formato** | Individual |
| **Domínio escolhido** | Estoque de Loja — **Categoria (1) → Produto (N)** |

### Entidades

| Entidade | Propriedades | Observação |
|---|---|---|
| **Categoria** (pai) | `Id`, `Nome`, `Descricao`, `DataCadastro` | Navegação `Produtos` (coleção) |
| **Produto** (filha) | `Id`, `Nome`, `Preco`, `Quantidade`, `CategoriaId` (FK) | Navegação `Categoria` |

### Regras de negócio (camada Application / Service)

1. Não é permitido **excluir uma Categoria que possui Produtos** vinculados.
2. Não é permitido cadastrar **duas Categorias com o mesmo nome**.
3. O **preço** do produto deve ser **maior que zero**.
4. A **quantidade em estoque** não pode ser **negativa**.
5. O produto deve pertencer a uma **Categoria existente**.

As violações lançam `NegocioException` (tratada como mensagem na tela MVC e como **400 Bad Request** na API). Registros inexistentes lançam `NaoEncontradoException` (**404 Not Found**).

## 2. Comandos de Execução

### Pré-requisitos

- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL rodando em `localhost:5432` com usuário `postgres` e senha `postgres`
  (string de conexão em `src/EstoqueLoja.Web/appsettings.json`:
  `Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres`)
- Ferramenta do EF Core:

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

### Passo a passo (na pasta raiz do repositório, onde está o `EstoqueLoja.sln`)

```bash
# 1) Restaurar os pacotes
dotnet restore

# 2) Aplicar as migrations (cria o banco trabalho_dotnet e as tabelas)
dotnet ef database update --project src/EstoqueLoja.Infrastructure --startup-project src/EstoqueLoja.Web

# 3) Iniciar a aplicação
dotnet run --project src/EstoqueLoja.Web
```

Depois de iniciar, acesse:

- Interface Web (MVC): **http://localhost:5030**
- Swagger (API REST): **http://localhost:5030/swagger**

Testes unitários das regras de negócio (opcional):

```bash
dotnet test
```

## 3. Exemplos de Requisição JSON

> É preciso existir uma categoria antes de cadastrar produtos. Crie pelo menu **Categorias** ou pela API:
> `POST /api/categorias` com `{ "nome": "Bebidas", "descricao": "Refrigerantes, sucos e águas" }`

### POST `/api/produtos` → 201 Created

```json
{
  "nome": "Refrigerante Cola 2L",
  "preco": 9.90,
  "quantidade": 50,
  "categoriaId": 1
}
```

### PUT `/api/produtos/1` → 200 OK

```json
{
  "nome": "Refrigerante Cola 2L Zero",
  "preco": 10.50,
  "quantidade": 40,
  "categoriaId": 1
}
```

O arquivo [`src/EstoqueLoja.Web/EstoqueLoja.Web.http`](src/EstoqueLoja.Web/EstoqueLoja.Web.http) contém todas as requisições prontas (inclusive casos de erro 400 e 404).

### Endpoints

| Método | Rota | Resposta |
|---|---|---|
| GET | `/api/produtos` | 200 OK — lista todos |
| GET | `/api/produtos/{id}` | 200 OK / 404 Not Found |
| POST | `/api/produtos` | 201 Created / 400 Bad Request |
| PUT | `/api/produtos/{id}` | 200 OK / 400 Bad Request / 404 Not Found |
| DELETE | `/api/produtos/{id}` | 204 No Content / 404 Not Found |

Os mesmos endpoints existem para a entidade pai em `/api/categorias` (o `DELETE` retorna 400 se a categoria tiver produtos).

## Estrutura da Solução

```
EstoqueLoja.sln
├── src/
│   ├── EstoqueLoja.Domain/          # Entidades, interfaces de repositório (IRepository) e exceções de negócio
│   ├── EstoqueLoja.Application/     # Serviços com as regras de negócio e DTOs
│   ├── EstoqueLoja.Infrastructure/  # AppDbContext, mapeamentos Fluent API, Migrations (PostgreSQL), repositórios e Unit of Work
│   └── EstoqueLoja.Web/             # ASP.NET Core MVC (Controllers, ViewModels, Views Razor) + API REST (Controllers/Api)
└── tests/
    └── EstoqueLoja.Tests/           # Testes unitários (xUnit + Moq) das regras de negócio
```

Referências entre projetos: `Domain` não depende de nenhum projeto; `Application` → `Domain`; `Infrastructure` → `Domain`; `Web` → `Application`, `Infrastructure` e `Domain`.

## Tecnologias

.NET 8 · ASP.NET Core MVC (Razor + Tag Helpers) · Entity Framework Core 8 (Code-First + Migrations) · PostgreSQL (Npgsql) · Swagger (Swashbuckle) · Bootstrap 5 · xUnit + Moq
