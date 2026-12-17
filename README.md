# Equipment & Order Management API

Projeto de estudo para cadastro de equipamentos, gestão de ordens e atualização de status. A estrutura inclui camadas de domínio, aplicação e infraestrutura. Alguns endpoints ainda estão em desenvolvimento.

## Tecnologias

.NET 10, ASP.NET Core, Entity Framework Core, SQL Server, FluentMigrator e Serilog.

## Executar localmente

### Pré-requisitos

- SDK .NET 10.0
- Instância de SQL Server disponível para desenvolvimento
- Git para clonar o repositório

### 1. Configurar o banco de dados com segurança

Não grave credenciais em arquivos versionados. A configuração de conexão no appsettings.json é intencionalmente vazia; informe a string via variável de ambiente na sessão em que executará a aplicação.

Formato de referência (substitua todos os valores por sua configuração local; não use os valores de exemplo como credenciais):

```text
Server=localhost;Database=SEU_BANCO;User Id=SEU_USUARIO;Password=SUA_SENHA;TrustServerCertificate=True;
```

**Bash (Linux/macOS/Git Bash):**

```bash
read -rsp "String de conexão: " MSSQLServerSQLConnection__MSSQLServerSQLConnectionString; echo
export MSSQLServerSQLConnection__MSSQLServerSQLConnectionString
```

**PowerShell 7.2 ou superior:**

```powershell
$env:MSSQLServerSQLConnection__MSSQLServerSQLConnectionString = Read-Host "String de conexão" -MaskInput
```

A variável é lida automaticamente pela configuração do ASP.NET Core. O separador de hierarquia é o duplo sublinhado (`__`). A entrada acima não grava a string no histórico de comandos. Use uma conta de banco dedicada ao desenvolvimento, com permissões mínimas necessárias. Configure TLS e validação de certificados adequadamente em outros ambientes; eventuais opções para certificados de teste são apenas para desenvolvimento local.

### 2. Preparar o banco

A API chama o FluentMigrator durante a inicialização. Crie previamente um banco de desenvolvimento e utilize uma conta com as permissões necessárias para executar as migrações. Não aponte este projeto de estudo para um banco de produção.

### 3. Iniciar a aplicação

Na raiz do repositório, na mesma sessão de terminal:

```bash
cd src/backend/LoanManagement.API
dotnet restore
dotnet run
```

Consulte a URL exibida no terminal. As configurações de desenvolvimento e o banco devem estar disponíveis para realizar chamadas aos endpoints.

## Segurança

- Nunca faça commit de senhas, tokens ou strings de conexão reais, inclusive em arquivos de desenvolvimento e saídas de compilação.
- Utilize variáveis de ambiente ou um gerenciador de segredos apropriado.
- Se uma credencial já foi publicada, revogue-a ou troque-a: removê-la da árvore atual não elimina o conteúdo de commits antigos.
- Referência: [Configuração no .NET](https://learn.microsoft.com/dotnet/core/extensions/configuration-providers) e [remoção de dados sensíveis no GitHub](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository).

## Status

Projeto de estudo e portfólio. A configuração local foi documentada; a execução depende do ambiente e do banco de dados de cada desenvolvedor.
