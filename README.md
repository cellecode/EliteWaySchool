<div align="center">

<img src="EliteWaySchool.API/wwwroot/img/logo.jpg" alt="Elite Way School" width="140">

# Elite Way School
### Sistema de Gestão Acadêmica

API REST em ASP.NET Core com MySQL, autenticação JWT e uma interface web em Bootstrap para acompanhar alunos, notas e situação final.

![.NET 10](https://img.shields.io/badge/.NET-10-0b0b45?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-POO-0b0b45?style=for-the-badge&logo=csharp&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-8-d10a10?style=for-the-badge&logo=mysql&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-d10a10?style=for-the-badge&logo=bootstrap&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-docs-0b0b45?style=for-the-badge&logo=swagger&logoColor=white)

**[🌐 Acessar o sistema](https://SEU-APP.onrender.com)** · **[📘 Swagger](https://SEU-APP.onrender.com/swagger)** · **[💚 Status](https://SEU-APP.onrender.com/health)**

</div>

---

## 📑 Sumário

1. [Sobre o projeto](#-sobre-o-projeto)
2. [Funcionalidades](#-funcionalidades)
3. [Tecnologias](#-tecnologias)
4. [Arquitetura](#-arquitetura)
5. [Banco de dados](#-banco-de-dados)
6. [Como executar](#-como-executar)
7. [Endpoints da API](#-endpoints-da-api)
8. [Deploy em produção](#-deploy-em-produção)
9. [Documentação funcional](#-documentação-funcional)
10. [Autoria](#-autoria)

---

## 🎓 Sobre o projeto

A **Elite Way School** precisava de um sistema para organizar a vida acadêmica dos alunos. Este projeto resolve isso com:

- cadastro de **alunos, professores, disciplinas e turmas**;
- **lançamento de notas** por bimestre;
- cálculo automático da **média** e da **situação final** (Aprovado ou Reprovado);
- uma **tela web** com a lista de alunos e o botão **"Lançar Notas"**.

> Projeto da **Sprint 04 · Implantação e Documentação de Sistemas**, com o tema **Sistema de Gestão Acadêmica**.

---

## ✨ Funcionalidades

| | Funcionalidade | Onde |
|---|---|---|
| 🔐 | Login e criação de acesso com senha criptografada (JWT) | Tela inicial |
| 👩‍🎓 | Cadastro de alunos e professores (herança de `Pessoa`) | Tela / API |
| 📚 | Cadastro de disciplinas e turmas | Tela / API |
| 📝 | **Lançar Notas** por disciplina e bimestre | Botão na tabela |
| 📊 | **Média e situação** calculadas automaticamente | `GET /api/Alunos/{id}/media` |
| 📋 | Boletim por disciplina | Botão 📋 na tabela |
| 🔎 | Busca de alunos por nome ou matrícula | Tela principal |
| 💚 | Monitoramento da aplicação | `GET /health` |

### Regra de aprovação

```
Média = soma das notas ÷ quantidade de notas

Média ≥ 7,0  →  ✅ Aprovado
Média < 7,0  →  ❌ Reprovado
Sem notas    →  ➖ Sem notas
```

---

## 🛠 Tecnologias

**Back-end:** C# · ASP.NET Core (.NET 10) · Entity Framework Core 9 · JWT
**Banco de dados:** MySQL 8 (Pomelo)
**Front-end:** HTML · JavaScript · Bootstrap 5.3 · Bootstrap Icons
**Documentação e testes:** Swagger · OpenAPI · Postman
**Implantação:** Docker · Render (API) · Aiven (MySQL)
**Versionamento:** Git · GitHub

<details>
<summary><b>📦 Pacotes NuGet utilizados</b></summary>

| Pacote | Versão | Para quê |
|---|---|---|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.15 | Login com token |
| `Microsoft.AspNetCore.OpenApi` | 10.0.12 | Documento OpenAPI |
| `Microsoft.EntityFrameworkCore.Design` | 9.0.0 | Migrations |
| `Microsoft.EntityFrameworkCore.Tools` | 9.0.0 | Comandos do console (Add-Migration) |
| `Pomelo.EntityFrameworkCore.MySql` | 9.0.0 | Conexão com MySQL |
| `Swashbuckle.AspNetCore` | 10.3.1 | Tela do Swagger com cadeado |

</details>

---

## 🧱 Arquitetura

O projeto é dividido em camadas. Cada uma tem uma única responsabilidade:

```mermaid
flowchart LR
    A[🌐 Tela web / Swagger / Postman] --> B[Controllers]
    B --> C[Services<br/>regras de negócio]
    C --> D[Repositories<br/>acesso a dados]
    D --> E[AppDbContext<br/>Entity Framework]
    E --> F[(MySQL)]
```

```
EliteWaySchool.API
├── Controllers    → recebem as requisições HTTP
├── Services       → regras de negócio (média, validações)
├── Repositories   → consultas ao banco
├── Models         → entidades (Pessoa, Aluno, Professor...)
├── DTOs           → dados que entram e saem da API
├── Data           → AppDbContext e relacionamentos
├── Filters        → tratamento global de erros
├── Migrations     → histórico do banco
└── wwwroot        → telas (HTML, CSS, JS, imagens)
```

---

## 🗄 Banco de dados

```mermaid
erDiagram
    PESSOAS ||--o{ NOTAS : "aluno tem"
    PESSOAS ||--o{ TURMAS : "professor tem"
    DISCIPLINAS ||--o{ NOTAS : ""
    DISCIPLINAS ||--o{ TURMAS : ""

    PESSOAS {
        int Id PK
        string Nome
        string Email
        string Cpf
        datetime DataNascimento
        string TipoPessoa "Aluno ou Professor"
        string Matricula
        string Formacao
    }
    NOTAS {
        int Id PK
        decimal Valor
        int Bimestre
        int AlunoId FK
        int DisciplinaId FK
    }
    TURMAS {
        int Id PK
        string Nome
        int AnoLetivo
        string Turno
        int ProfessorId FK
        int DisciplinaId FK
    }
    DISCIPLINAS {
        int Id PK
        string Nome
        int CargaHoraria
    }
    USUARIOS {
        int Id PK
        string NomeUsuario
        string Senha
    }
```

- **Aluno 1:N Notas** e **Professor 1:N Turmas**
- Alunos e professores ficam na tabela `pessoas` (herança, coluna `TipoPessoa`)
- Script com estrutura e dados de exemplo: [`database/EliteWaySchoolDB.sql`](database/EliteWaySchoolDB.sql)

---

## ▶ Como executar

**Você vai precisar de:** Visual Studio 2022/2026 com .NET 10 e MySQL 8.

```bash
# 1. Baixe o projeto
git clone https://github.com/SEU-USUARIO/EliteWaySchool.git
```

**2. Configure o banco** em `EliteWaySchool.API/appsettings.Development.json`:

```json
"ConexaoBanco": "Server=127.0.0.1;Port=3306;Database=EliteWaySchoolDB;Uid=root;Pwd=SUA_SENHA;"
```

**3. Crie as tabelas** no Console do Gerenciador de Pacotes:

```powershell
Update-Database
```

**4. (Opcional) Carregue os dados de exemplo:** rode `database/EliteWaySchoolDB.sql` no MySQL Workbench.

**5. Rode com F5** e acesse:

| Endereço | O que abre |
|---|---|
| `https://localhost:7107` | Tela de login |
| `https://localhost:7107/swagger` | Documentação da API |
| `https://localhost:7107/health` | Status da aplicação |

**6.** Na tela de login, clique em **Criar acesso** e depois em **Entrar**.

> 💡 Antes de rodar de novo, pare a execução anterior (Shift+F5). Se a API antiga continuar aberta, o Visual Studio não consegue atualizar o programa.

---

## 🔌 Endpoints da API

🔒 = precisa de login. No Swagger, faça login, copie o `token` e cole no botão **Authorize**.

<details open>
<summary><b>🔐 Autenticação</b></summary>

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/Auth/registrar` | Cria um usuário |
| `POST` | `/api/Auth/login` | Retorna o token JWT |

</details>

<details open>
<summary><b>👩‍🎓 Alunos</b></summary>

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/Alunos` | Lista alunos com média e situação |
| `GET` | `/api/Alunos/{id}` | Busca um aluno |
| `GET` | `/api/Alunos/{id}/notas` | Notas do aluno |
| `GET` | `/api/Alunos/{id}/media` | ⭐ Média e situação (regra de negócio) |
| `POST` 🔒 | `/api/Alunos` | Cadastra |
| `PUT` 🔒 | `/api/Alunos/{id}` | Atualiza |
| `DELETE` 🔒 | `/api/Alunos/{id}` | Remove (e as notas dele) |

</details>

<details>
<summary><b>👨‍🏫 Professores</b></summary>

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/Professores` | Lista professores |
| `GET` | `/api/Professores/{id}/turmas` | Professor e suas turmas |
| `POST` 🔒 | `/api/Professores` | Cadastra |
| `PUT` 🔒 | `/api/Professores/{id}` | Atualiza |
| `DELETE` 🔒 | `/api/Professores/{id}` | Remove (se não tiver turmas) |

</details>

<details>
<summary><b>📚 Disciplinas</b></summary>

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/Disciplinas` | Lista disciplinas |
| `POST` 🔒 | `/api/Disciplinas` | Cadastra |
| `PUT` 🔒 | `/api/Disciplinas/{id}` | Atualiza |
| `DELETE` 🔒 | `/api/Disciplinas/{id}` | Remove (se não estiver em uso) |

</details>

<details>
<summary><b>🏫 Turmas</b></summary>

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/Turmas` | Lista turmas com professor e disciplina |
| `POST` 🔒 | `/api/Turmas` | Cadastra |
| `PUT` 🔒 | `/api/Turmas/{id}` | Atualiza |
| `DELETE` 🔒 | `/api/Turmas/{id}` | Remove |

</details>

<details>
<summary><b>📝 Notas</b></summary>

| Método | Rota | Descrição |
|---|---|---|
| `POST` 🔒 | `/api/Notas` | Lança uma nota |
| `PUT` 🔒 | `/api/Notas/{id}` | Corrige uma nota |
| `DELETE` 🔒 | `/api/Notas/{id}` | Remove uma nota |

</details>

### Exemplo: média de um aluno

`GET /api/Alunos/7/media`

```json
{
  "alunoId": 7,
  "nome": "Roberta Pardo",
  "matricula": "EWS2026001",
  "quantidadeNotas": 3,
  "media": 9.0,
  "mediaMinima": 7.0,
  "situacao": "Aprovado",
  "disciplinas": [
    { "disciplina": "Artes",      "notas": [9.5], "media": 9.5, "situacao": "Aprovado" },
    { "disciplina": "Matemática", "notas": [8.5], "media": 8.5, "situacao": "Aprovado" },
    { "disciplina": "Português",  "notas": [9.0], "media": 9.0, "situacao": "Aprovado" }
  ]
}
```

---

## ☁ Deploy em produção

```mermaid
flowchart LR
    G[GitHub<br/>branch main] -- push --> R[Render<br/>API em Docker]
    R -- connection string --> A[(Aiven<br/>MySQL)]
    U[Usuário] --> R
```

| Ambiente | Onde roda | Configuração |
|---|---|---|
| Desenvolvimento | Computador local | `appsettings.Development.json` |
| Homologação | Computador local (perfil `homologacao`) | `appsettings.Staging.json` |
| Produção | Render + Aiven | Variáveis de ambiente |

**Variáveis de ambiente no Render:**

| Variável | Valor |
|---|---|
| `ConnectionStrings__ConexaoBanco` | connection string do Aiven, com `SslMode=Required` |
| `Jwt__Key` | frase secreta com 32+ caracteres |
| `ASPNETCORE_ENVIRONMENT` | `Production` |

Quando a API sobe, ela cria as tabelas sozinha (`Database.Migrate()`). Cada `git push` na `main` gera um novo deploy.

---

## 📄 Documentação funcional

Objetivo do sistema, regras de negócio e funcionalidades em detalhe:
**[docs/DOCUMENTACAO_FUNCIONAL.md](docs/DOCUMENTACAO_FUNCIONAL.md)**

Outros guias:
- [Passo a passo da sprint](docs/GUIA_PASSO_A_PASSO.md)
- [Banco de dados e migrations](docs/BANCO_DE_DADOS_E_MIGRATIONS.md)

---

## 👤 Autoria

<div align="center">

Desenvolvido por **MARCELLE NOVAES** · Sprint 04 · Implantação e Documentação de Sistemas

<img src="EliteWaySchool.API/wwwroot/img/logo.jpg" width="48">

</div>
