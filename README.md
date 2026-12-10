# RotaVest

O **RotaVest** é uma plataforma de apoio aos estudantes que estão se preparando para vestibulares. O sistema permite explorar disciplinas e conteúdos, resolver questões, acompanhar o desempenho e gerenciar a própria conta.

## 1. Requisitos necessários

Antes de executar o projeto, certifique-se de possuir:

- Visual Studio Community 2022 ou superior.
- .NET SDK 10.
- XAMPP com MySQL.
- phpMyAdmin.
- Git (opcional, para clonar o repositório).

## 2. Acessando o projeto

Após baixar ou clonar o repositório, abra o terminal e acesse a pasta interna do projeto, onde está localizado o arquivo `RotaVest.csproj`.

```bash
cd caminho/para/RotaVest/RotaVest
```

**Importante:** os comandos seguintes devem ser executados dentro dessa pasta.

## 3. Dependências necessárias

Instale as dependências do Entity Framework Core e do provedor MySQL:

```bash
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.12

dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.12

dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.12

dotnet add package Microting.EntityFrameworkCore.MySql --version 10.0.12
```

Instale também a ferramenta Entity Framework Core CLI:

```bash
dotnet tool install --global dotnet-ef
```

Para a proteção das senhas dos usuários, instale o pacote Argon2id:

```bash
dotnet add package Isopoh.Cryptography.Argon2 --version 2.0.0
```

Após instalar as dependências, execute:

```bash
dotnet restore
```

Esse comando restaura os pacotes necessários para a compilação do projeto.

## 4. Configuração do banco de dados

Inicie o serviço MySQL pelo XAMPP e acesse o phpMyAdmin.

Crie o banco de dados utilizando o seguinte comando SQL:

```sql
CREATE DATABASE rotavest
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;
```

O banco utiliza:

- **Charset:** `utf8mb4`
- **Collation:** `utf8mb4_unicode_ci`

## 5. Configuração da conexão

Abra o arquivo `appsettings.json`, localizado na raiz do projeto.

Configure a conexão com o MySQL:

```json
{
  "ConnectionStrings": {
    "Database": "Server=localhost;Port=3306;Database=rotavest;User=root;Password=;"
  }
}
```

A configuração apresentada considera o ambiente local padrão do XAMPP, com usuário `root` e senha vazia.

Caso seu MySQL utilize outras credenciais ou porta, ajuste a string de conexão conforme sua configuração.

## 6. Configuração das Migrations

O projeto utiliza Entity Framework Core para gerenciar a estrutura do banco de dados.

As migrations existentes já estão incluídas no projeto. Para criar as tabelas e aplicar as atualizações no banco recém-criado, execute:

```bash
dotnet ef database update --context DatabaseContext
```

### Criando novas migrations

Caso sejam realizadas alterações nos Models ou na estrutura do banco de dados, utilize:

```bash
dotnet ef migrations add NomeDaMigration --context DatabaseContext
```

Para aplicar as alterações:

```bash
dotnet ef database update --context DatabaseContext
```

Substitua `NomeDaMigration` pelo nome desejado para a nova migration.

## 7. Executando a aplicação

Após configurar o banco e aplicar as migrations, existem duas maneiras de executar o projeto.

**Pelo Visual Studio:**

1. Abra a solução `RotaVest.slnx`.
2. Aguarde o carregamento do projeto.
3. Verifique se o XAMPP está com o MySQL iniciado.
4. Execute a aplicação pressionando `F5`.

**Pelo terminal:**

Dentro da pasta que contém `RotaVest.csproj`, execute:

```bash
dotnet run
```

O terminal informará o endereço local utilizado pela aplicação. Acesse esse endereço pelo navegador.

## 8. Funcionalidades do sistema

O RotaVest possui as seguintes funcionalidades:

- Cadastro de estudantes e autenticação de usuários.
- Proteção de senhas utilizando Argon2id.
- Gerenciamento de perfil, com edição de dados, alteração de senha e exclusão da conta.
- Gerenciamento de sessões de autenticação.
- Catálogo organizado por áreas de conhecimento e disciplinas.
- Organização de conteúdos por disciplina.
- Resolução de questões de múltipla escolha.
- Correção automática das respostas.
- Apresentação de gabaritos e explicações.
- Histórico de questões respondidas.
- Dashboard com indicadores gerais de desempenho.
- Desempenho individual por disciplina.
- Evolução de desempenho nos últimos sete dias.

## 9. Tecnologias utilizadas

| Tecnologia | Aplicação |
|---|---|
| C# | Linguagem do backend |
| ASP.NET Core MVC | Estrutura da aplicação |
| Entity Framework Core | Mapeamento e acesso ao banco de dados |
| MySQL | Banco de dados relacional |
| XAMPP | Ambiente local de banco de dados |
| HTML5 | Estrutura das páginas |
| CSS3 | Estilização da interface |
| Bootstrap | Componentes e responsividade |
| JavaScript | Interatividade |
| Argon2id | Proteção das senhas |
| Git e GitHub | Controle de versão |
