# TestePraticoDevCSharp

Sistema desktop (Windows Forms) para **Gestão de Ordens de Serviço (OS)** com controle financeiro simplificado, auditoria, concorrência otimista e relatórios gerenciais.

## Stack (obrigatória)
- Windows Forms
- .NET Framework 4.6
- PostgreSQL
- Npgsql (ADO.NET, sem ORM)
- ReportViewer (RDLC) + exportação PDF

## Visão geral da arquitetura
Separação mínima por camadas/projetos:
- **UI**: `TestePraticoDevCSharp` (Windows Forms)
- **Services (regras de negócio)**: `TestePraticoDevCSharp.BLL`
- **Repositories (acesso a dados)**: `TestePraticoDevCSharp.DAL`
- **Domain (entidades/DTOs/exceções)**: `TestePraticoDevCSharp.Domain`
- **Infra** (conexão/log/sessão/config): dentro do projeto `TestePraticoDevCSharp.DAL` (namespace `TestePraticoDevCSharp.Infra.*`)

Princípios adotados:
- Regras/validações centralizadas em **Services** (não na UI).
- Repositórios com responsabilidade de **persistência** (sem regra de negócio).
- **Transação** única para salvar OS + itens + histórico + auditoria.
- **Concorrência otimista** via campo `versao`.

## Banco de dados (PostgreSQL)
Scripts estão em `db/postgres`:
- `00_instalacao_completa.sql` (schema + índices/constraints + triggers opcionais + seed)
- `01_schema.sql` (apenas schema/índices)
- `02_auditoria_trigger.sql` (diferencial: auditoria via trigger)
- `03_seed_usuarios.sql`

### Requisitos atendidos no schema
- PK/FK
- `UNIQUE` em `clientes.documento` (`uq_clientes_documento`)
- CHECKs principais (tipo, valor base > 0, imposto 0-100, etc.)
- Índices obrigatórios:
  - `clientes(documento)`
  - `ordens_servico(data_abertura)`
  - `ordens_servico(status)`
  - `ordens_servico(cliente_id)`

## Como rodar
### Pré-requisitos
- Windows
- Visual Studio (recomendado)
- PostgreSQL

### 1) Criar banco e aplicar scripts
1. Crie um banco no PostgreSQL (ex.: `teste`).
2. Execute o script `db/postgres/00_instalacao_completa.sql`.

### 2) Configurar a connection string
Arquivo: `TestePraticoDevCSharp/App.config`

Exemplo (já presente no projeto):
- `name="Postgres"` (usada pelo `DbConnectionFactory`)

```xml
<add name="Postgres" connectionString="Host=localhost;Port=5433;Database=teste;Username=postgres;Password=postgres;Search Path=public" providerName="Npgsql" />
```

A aplicação usa `DbProviderFactories` com o provider `Npgsql` registrado no `App.config`.

### 3) Executar
- Projeto startup: `TestePraticoDevCSharp`.
- Executável (Debug): `TestePraticoDevCSharp/bin/Debug/TestePraticoDevCSharp.exe`.

Usuários seed (se executou o seed):
- `admin` / `admin`
- `operador` / `123`

## Decisões técnicas importantes
### Concorrência otimista (campo `versao`)
- `ordens_servico.versao` é incrementado a cada atualização.
- Atualização usa condição `WHERE id = @id AND versao = @versao_atual`.
- Se outro usuário salvar antes, o segundo recebe **ConcurrencyException**.

### Transação completa ao salvar OS
Na gravação de OS, os seguintes passos ocorrem em **uma única transação**:
- Insert/Update de OS
- Regravação dos itens (delete + insert)
- Inserção no histórico de status
- Auditoria (snapshot JSON)

### Auditoria
Tabela: `auditoria_registros`
- `entidade`, `id_registro`, `operacao`, `data_hora`, `usuario_id`, `snapshot_json`.

Há duas abordagens:
- Auditoria via aplicação (repositories/services)
- Auditoria via trigger (diferencial) em `02_auditoria_trigger.sql`

### Logs em arquivo
- Logger simples: `TestePraticoDevCSharp.DAL/Infra/Logging/FileLogger.cs`
- Caminho configurável em `App.config` (chave `LogDirectory`, padrão `logs`).
- Captura global de exceções:
  - `Application.ThreadException`
  - `AppDomain.CurrentDomain.UnhandledException`

## Relatórios (ReportViewer)
- RDLC embutido: `TestePraticoDevCSharp/Reports/RelatorioOrdemServico.rdlc`
- Dataset: `Linhas` (DTO `RelatorioOrdemServicoLinhaDto`)
- Filtros: período, cliente, status
- Exibição:
  - agrupado por cliente
  - totais por cliente
  - totais gerais e impostos
- Exportação: PDF via `LocalReport.Render("PDF")`

## Observações
- Campos **internos/calculados** (ex.: `Versao`, `ValorTotal`) não devem ser editados manualmente na UI.
