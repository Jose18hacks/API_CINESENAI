# 🎬 CineSenai API — Projeto Base

API base em **.NET 10** para o projeto **CineSenai**. Ela já vem com:

- 🔐 **Login com JWT** (token com validade de 10h)
- 📘 **Swagger** com o botão **Authorize** (cadeado) para testar rotas protegidas
- 👤 **CRUD de Usuário pronto**, que serve de modelo para vocês criarem os outros (Filme, Sala, Sessão…)

---

## 📁 Estrutura do projeto

```
API_CINESENAI/
├── Contexts/        → CineSenaiContext (a "ponte" com o banco)
├── Controllers/     → as rotas da API (LoginController, UsuarioController)
├── DTO/             → o que entra e sai da API (sem expor a senha)
├── Interfaces/      → os contratos (o QUE cada repositório faz)
├── Models/          → as classes que representam as tabelas
├── Repositories/    → as consultas no banco (o COMO)
├── sql/             → script da tabela Usuario
├── Program.cs       → configuração: banco, JWT, Swagger, injeção de dependência
└── appsettings.json → connection string e chave do JWT
```

### Como uma requisição anda pela API

```
Cliente (Swagger/Postman)
      ↓
Controller   → recebe a requisição e devolve o status (200, 201, 404…)
      ↓
Interface    → contrato
      ↓
Repository   → faz a consulta com o Entity Framework
      ↓
Context      → conversa com o SQL Server
```

---

## 🚀 Como rodar

### 1. Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server com o banco **CineSenai**
- Ferramenta do Entity Framework (só uma vez por máquina):

```bash
dotnet tool install --global dotnet-ef
```

### 2. Configurar a conexão
Abra o `appsettings.json` e ajuste a connection string **CineSenai** para o seu banco:

```json
"ConnectionStrings": {
  "CineSenai": "Server=localhost;Database=CineSenai;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

> ⚠️ A string do servidor da turma será enviada pelo professor. **Nunca faça commit dela no GitHub.**

### 3. Criar a tabela de usuários
Se o banco ainda não tiver a tabela `Usuario`, rode o script `sql/usuario.sql`.
Ele já cria dois usuários de teste:

| E-mail | Senha | Perfil |
|---|---|---|
| admin@cinesenai.com | 123456 | Admin |
| aluno@cinesenai.com | 123456 | Comum |

### 4. Rodar a API
```bash
dotnet run
```
O Swagger abre em **http://localhost:5046/swagger**.

---

## 🔐 Testando o login no Swagger

1. Em **POST /api/Login**, envie:
   ```json
   { "email": "admin@cinesenai.com", "senha": "123456" }
   ```
2. Copie o `token` da resposta.
3. Clique em **Authorize** 🔒 (canto superior direito) e cole **só o token**, sem a palavra Bearer.
4. Agora as rotas protegidas funcionam.

---

## 👤 Rotas de Usuário

| Método | Rota | Token? | O que faz |
|---|---|---|---|
| POST | `/api/Usuario` | ❌ livre | Cadastra um usuário |
| GET | `/api/Usuario` | ✅ | Lista todos |
| GET | `/api/Usuario/{id}` | ✅ | Busca por Id |
| PUT | `/api/Usuario/{id}` | ✅ | Atualiza |
| DELETE | `/api/Usuario/{id}` | ✅ **só Admin** | Apaga |

### Códigos de resposta
| Código | Significado |
|---|---|
| 200 | OK, deu certo e voltou dado |
| 201 | Criado |
| 204 | Deu certo, sem conteúdo (PUT/DELETE) |
| 401 | Sem token ou token inválido |
| 403 | Tem token, mas não tem permissão (ex.: não é Admin) |
| 404 | Não encontrado |
| 409 | Conflito (ex.: e-mail já cadastrado) |

---

## 🧩 Gerando as tabelas do banco (scaffold)

O scaffold lê o banco e cria as classes em `Models/` e o `CineSenaiContext` automaticamente:

```bash
dotnet ef dbcontext scaffold "Name=ConnectionStrings:CineSenai" Microsoft.EntityFrameworkCore.SqlServer -o Models --context-dir Contexts -c CineSenaiContext --no-onconfiguring --no-pluralize --force
```

---

## 🛠️ Criando um CRUD novo (ex.: Filme)

Siga a mesma receita do Usuário:

1. **Interface** → `Interfaces/IFilmeRepository.cs` (os métodos do CRUD)
2. **Repository** → `Repositories/FilmeRepository.cs` (implementa usando o `_context.Filme`)
3. **Registrar** no `Program.cs`:
   ```csharp
   builder.Services.AddScoped<IFilmeRepository, FilmeRepository>();
   ```
4. **Controller** → `Controllers/FilmeController.cs` (as rotas)
5. Rodar e testar no Swagger ✅

---

Professor Lucas Aragão — SENAI 134
