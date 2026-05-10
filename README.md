# ⚡ OrcaFlow — Sistema de Orçamentos Inteligente

> Plataforma profissional para criação, gestão e fechamento de orçamentos, com foco em conversão de vendas.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql)
![Clean Architecture](https://img.shields.io/badge/Clean-Architecture-1E3A5F)
![CQRS](https://img.shields.io/badge/Pattern-CQRS-2E86DE)

---

## 📐 Arquitetura

```
OrcaFlow/
├── src/
│   ├── OrcaFlow.Domain/          # Entidades, ValueObjects, Interfaces, Regras de negócio
│   ├── OrcaFlow.Application/     # CQRS (Commands/Queries), Validações, DTOs, Mapeamentos
│   ├── OrcaFlow.Infrastructure/  # EF Core, PostgreSQL, Identity, PDF, Repositórios
│   └── OrcaFlow.Web/             # MVC Controllers, Razor Views, Middleware, wwwroot
└── tests/
    ├── OrcaFlow.Domain.Tests/    # Testes unitários do domínio
    └── OrcaFlow.Application.Tests/
```

**Padrões e princípios aplicados:**
- ✅ Clean Architecture (Domain → Application → Infrastructure → Presentation)
- ✅ CQRS com MediatR (Commands e Queries separados)
- ✅ Repository Pattern + Unit of Work
- ✅ SOLID Principles
- ✅ Value Objects (Email, PhoneNumber, Document, Address)
- ✅ Domain Events / Rich Domain Model
- ✅ Pipeline Behaviors (Validation + Logging via MediatR)
- ✅ Soft Delete global (QueryFilter no EF Core)

---

## 🔐 Segurança implementada

| Recurso                         | Implementação                      |
|--------------------------------|-------------------------------------|
| Autenticação                   | ASP.NET Core Identity               |
| Autorização                    | Role-based (Admin/Seller/Viewer)    |
| Proteção CSRF                  | AntiforgeryToken em todos os forms  |
| Rate Limiting                  | AspNetCoreRateLimit (100 req/min)   |
| Brute Force (login)            | Lockout após 5 tentativas (10 min)  |
| SQL Injection                  | EF Core ORM + queries parametrizadas|
| XSS                            | Razor auto-encode + CSP Header      |
| Security Headers               | X-Frame-Options, CSP, HSTS, etc.   |
| Cookie Seguro                  | HttpOnly, SameSite=Strict, Secure   |
| Logging estruturado            | Serilog (console + arquivo rotativo)|

---

## 🚀 Como rodar localmente

### Opção 1 — Docker Compose (recomendado)

```bash
# Clone e acesse o diretório
cd OrcaFlow

# Suba PostgreSQL + App
docker-compose up -d

# Acesse em
open http://localhost:8080
```

### Opção 2 — Rodar com .NET SDK local

#### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 14+](https://www.postgresql.org/download/)

#### Passo a passo

**1. Configure o banco de dados**

```sql
-- No psql ou pgAdmin:
CREATE DATABASE orcaflow_dev;
```

**2. Configure a connection string**

Edite `src/OrcaFlow.Web/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=orcaflow_dev;Username=SEU_USER;Password=SUA_SENHA"
  }
}
```

**3. Instale o EF Core CLI (primeira vez)**

```bash
dotnet tool install --global dotnet-ef
```

**4. Aplique as migrations**

```bash
cd src/OrcaFlow.Infrastructure
dotnet ef database update --startup-project ../OrcaFlow.Web
```

> **Nota:** As migrations são geradas automaticamente ao rodar a aplicação (`MigrateAndSeedAsync` no `Program.cs`). Mas você pode gerar manualmente com:
> ```bash
> dotnet ef migrations add InitialCreate --startup-project ../OrcaFlow.Web -o Data/Migrations
> ```

**5. Rode a aplicação**

```bash
cd src/OrcaFlow.Web
dotnet run
```

Acesse: **https://localhost:7xxx** (porta exibida no terminal)

---

## 👤 Usuários padrão (Seed)

| Perfil        | Email                       | Senha          |
|---------------|-----------------------------|----------------|
| Administrador | admin@orcaflow.com          | Admin@123456   |
| Vendedor      | vendedor@orcaflow.com       | Seller@123456  |

---

## 🧪 Rodando os testes

```bash
# Todos os testes
dotnet test

# Com relatório de cobertura (requer reportgenerator)
dotnet test --collect:"XPlat Code Coverage"
```

---

## 📋 Funcionalidades

### Dashboard
- KPIs: total de orçamentos, enviados, ganhos, perdidos
- Taxa de conversão (win rate) com barra visual
- Pipeline de orçamentos ativos (enviados + visualizados)
- Orçamentos recentes

### Orçamentos
- Criação com seleção de cliente e validade configurável
- Adição de itens com busca de produtos (autocomplete)
- Desconto percentual e/ou valor fixo
- Fluxo de status: Rascunho → Enviado → Ganho/Perdido
- **Link público para o cliente** (token único, sem login)
- Exportação em PDF profissional (QuestPDF)
- Histórico de atividades por orçamento

### Clientes
- Cadastro completo (nome, empresa, email, telefone, CPF/CNPJ)
- Listagem com contador de orçamentos
- Soft delete (inativação)

### Produtos/Serviços
- Catálogo com categorias, SKU, unidades
- Agrupamento visual por categoria
- Autocomplete na adição de itens em orçamentos

### Controle de Acesso
- **Admin:** acesso total, exclusão de registros
- **Seller:** criar e gerenciar orçamentos e clientes
- **Viewer:** apenas leitura

---

## 🏗️ Migrations (EF Core)

```bash
# Adicionar nova migration
dotnet ef migrations add NomeDaMigration \
  --project src/OrcaFlow.Infrastructure \
  --startup-project src/OrcaFlow.Web

# Aplicar migrations
dotnet ef database update \
  --project src/OrcaFlow.Infrastructure \
  --startup-project src/OrcaFlow.Web

# Reverter última migration
dotnet ef database update PreviousMigrationName \
  --project src/OrcaFlow.Infrastructure \
  --startup-project src/OrcaFlow.Web
```

---

## ☁️ Deploy em Cloud

### Variáveis de ambiente em produção

```bash
ConnectionStrings__DefaultConnection="Host=...;Database=...;Username=...;Password=..."
ASPNETCORE_ENVIRONMENT=Production
```

### Plataformas testadas
- **Railway** / **Render** (Dockerfile pronto)
- **Azure App Service** (ajustar `WEBSITES_PORT=8080`)
- **AWS ECS / Fargate** (use o Dockerfile)
- **VPS com Nginx** (proxy reverso para porta 8080)

---

## 📦 Dependências principais

| Pacote                              | Versão  | Uso                          |
|-------------------------------------|---------|------------------------------|
| MediatR                             | 12.2    | CQRS / Pipeline behaviors    |
| FluentValidation                    | 11.9    | Validação de commands        |
| AutoMapper                          | 13.0    | DTO ↔ Entity mapping         |
| EF Core + Npgsql                    | 8.0     | ORM e acesso ao PostgreSQL   |
| ASP.NET Core Identity               | 8.0     | Auth + password hashing      |
| QuestPDF                            | 2024.3  | Geração de PDFs profissionais|
| Serilog                             | 3.1     | Logging estruturado          |
| AspNetCoreRateLimit                 | 4.0     | Rate limiting / DDoS         |

---

## 🤝 Contribuindo

1. Fork o repositório
2. Crie sua branch: `git checkout -b feature/nova-funcionalidade`
3. Commit: `git commit -m 'feat: adiciona nova funcionalidade'`
4. Push: `git push origin feature/nova-funcionalidade`
5. Abra um Pull Request

---

**OrcaFlow** — *Fechar mais vendas, com menos esforço.*
