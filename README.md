# Girup

**Girup** — SaaS de gestão para pequenos comércios (compras, estoque, vendas, recebimentos e lucratividade).

> O nome vem de **giro** (giro de estoque: comprar → vender → repor) + **up** (crescer). Foco inicial em revendedoras de cosméticos, com arquitetura preparada para qualquer segmento de comércio.

## Status

🟢 **Scaffold criado** — backend .NET 10 (Clean Architecture) + Docker Compose (SQL Server + MinIO) funcionando.

- [x] Visão do produto
- [x] Definição do nome (**Girup**)
- [x] Scaffold do backend (.NET 10) dockerizado
- [ ] Busca de marca no INPI (classes NCL 9 e 42)
- [ ] Modelagem de domínio completa
- [ ] Funcionalidades do MVP (login, produtos, importação XML, vendas...)
- [ ] Frontend (React)

## Stack

| Camada | Tecnologias |
| --- | --- |
| Backend | .NET 10 · Clean Architecture · DDD · EF Core · FluentValidation · MediatR · JWT · Multi-Tenant |
| Frontend | React · Ant Design · TanStack Query *(a criar)* |
| Banco | SQL Server |
| Storage | MinIO (compatível S3) — XMLs de NF-e |
| Infra | Docker · Docker Compose |

## Como rodar

### Opção 1 — Tudo em Docker (igual produção)

```bash
cp .env.example .env          # ajuste as senhas
docker compose up -d --build  # sobe API + SQL Server + MinIO
```

- API: http://localhost:8080/health
- Swagger UI: http://localhost:8080/swagger (interface interativa — só em Development)
- OpenAPI (JSON): http://localhost:8080/openapi/v1.json
- Console do MinIO: http://localhost:9001 (usuário/senha do .env)

A API aplica as **migrations automaticamente** no startup (com retry enquanto o banco sobe).

### Opção 2 — Dev híbrido (hot reload)

Sobe só as dependências em Docker e roda a API nativa:

```bash
docker compose -f docker-compose.dev.yml up -d           # SQL Server (host:1435) + MinIO
dotnet watch --project backend/src/Girup.Api             # API com hot reload
```

> O SQL Server é exposto no host na porta **1435** (a 1433 costuma já estar em uso). Dentro do Docker, os containers conversam normalmente em `db:1433`.

## Estrutura

```
Girup/
├─ README.md
├─ docs/
│  └─ Visao-do-Produto.md
├─ docker-compose.yml          # stack completo (produção / validação)
├─ docker-compose.dev.yml      # só dependências (dev híbrido)
├─ .env.example
└─ backend/
   ├─ Girup.sln
   ├─ Dockerfile
   └─ src/
      ├─ Girup.Domain/         # entidades e regras de negócio (sem dependências)
      ├─ Girup.Application/    # casos de uso (MediatR, validações, interfaces)
      ├─ Girup.Infrastructure/ # EF Core, SQL Server, MinIO, migrations
      └─ Girup.Api/           # API REST, JWT, multi-tenant, OpenAPI
```

### Dependência entre camadas

```
Api → Infrastructure → Application → Domain
```

O `Domain` não depende de ninguém; as dependências apontam sempre "para dentro" (regra da Clean Architecture).
