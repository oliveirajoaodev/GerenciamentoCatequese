# Sistema de Gerenciamento de Catequese

Sistema web para gerenciamento de catequese paroquial, desenvolvido com ASP.NET Core 8 e Razor Pages. Permite controle de catequisandos, catequistas, frequência, pagamentos, relatórios e comunicação interna entre líderes e coordenação.

---

## Funcionalidades

### Coordenação (Admin)
- Cadastro e edição de catequisandos com dados pessoais, responsáveis e documentos
- Cadastro e edição de catequistas com foto, sacramentos e experiências
- Lançamento e edição de frequência por turma
- Controle de pagamento de taxas por parcela
- Relatórios exportados em Excel: completo, frequência, responsáveis e pagamentos
- Observações dos catequisandos e das turmas com suporte a Markdown
- Quadro de avisos com formatação Markdown
- Visualização de faltosos por data de frequência

### Líder (Catequista)
- Visualização dos catequisandos da própria turma
- Lançamento de frequência
- Registro de observações sobre catequisandos e turma
- Acesso ao quadro de avisos

---

## Tecnologias

| Camada | Tecnologia |
|---|---|
| Framework | ASP.NET Core 8 — Razor Pages |
| ORM / Data Access | Dapper 2.1 + Stored Procedures |
| Banco de dados | SQL Server (via Microsoft.Data.SqlClient 6) |
| Autenticação | Cookie Authentication |
| Exportação Excel | ClosedXML 0.104 |
| Markdown | Markdig 1.1 |
| Notificações UI | AspNetCoreHero.ToastNotification |
| CSS | Tailwind CSS (CDN) + Bootstrap 5 |
| Logs | Serilog (console + arquivo) |

---

## Estrutura do Projeto

```
GerenciamentoCatequese/
├── Interfaces/          # Contratos de serviço (ILookupService, ICatequisandoService, ...)
├── Models/              # Modelos de domínio, DTOs, ViewModels e Enums
├── Pages/               # Razor Pages organizadas por feature
│   ├── Auth/            # Login e Logout
│   ├── Avisos/          # Quadro de avisos
│   ├── Catequisando/    # Cadastro, Detalhes, Faltas, Observações, Pagamento
│   ├── Catequista/      # Listagem, Cadastro, Detalhes
│   ├── Lider/           # Gerência de turma, Observações (líder e coordenação)
│   ├── Relatorio/       # Frequências lançadas, frequência por turma, pagamentos
│   └── Shared/          # Layout principal e layout de login
├── Repositories/        # Implementações de acesso a dados (Dapper + SQL Server)
├── Utils/               # FileManager — geração de arquivos Excel
├── wwwroot/             # Assets estáticos (CSS, JS, imagens)
└── scripts/             # Scripts SQL de migração
```

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- SQL Server (Express ou superior)
- Visual Studio 2022+ ou VS Code com extensão C#

---

## Configuração

### 1. Banco de dados

Execute os scripts da pasta `scripts/` no SQL Server para criar as estruturas necessárias. As stored procedures devem estar presentes no banco antes de executar a aplicação.

### 2. Connection string

A aplicação lê a connection string da chave `ConnectionStrings:Default` no `appsettings.json`.

**Para desenvolvimento**, use [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) para não expor credenciais no repositório:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Server=SEU_SERVIDOR;Database=Catequese;Integrated Security=True;TrustServerCertificate=True"
```

Ou edite diretamente o `appsettings.Development.json` (não versionar com credenciais reais):

```json
{
  "ConnectionStrings": {
    "Default": "Server=SEU_SERVIDOR;Database=Catequese;Integrated Security=True;TrustServerCertificate=True"
  }
}
```

### 3. Executar

```bash
cd GerenciamentoCatequese
dotnet run
```

A aplicação estará disponível em `https://localhost:{porta}`. O redirecionamento inicial aponta para `/Auth/Login`.

---

## Perfis de acesso

| Perfil | IdPerfil | Acesso |
|---|---|---|
| Coordenação | 1 | Acesso total — gestão de catequistas, relatórios, todas as turmas |
| Catequista Líder | 2+ | Acesso restrito à própria turma |

O perfil é atribuído ao usuário no banco e carregado via claims no cookie de autenticação.

---

## Observações

- O `appsettings.json` **não deve ser commitado com credenciais reais**. Adicione-o ao `.gitignore` ou use variáveis de ambiente/User Secrets.
- As fotos dos catequistas são salvas em `wwwroot/assets/` com o nome baseado no nome do catequista.
- Os logs são gravados em arquivo (caminho configurável via `appsettings.json`, chave `Serilog:WriteTo`).
