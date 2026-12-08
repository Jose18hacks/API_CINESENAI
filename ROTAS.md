# 🗺️ Mapa de Rotas — CineSenai

Este é o **contrato** entre a API e o front-end do CineSenai.
O front já está pronto e chama exatamente estas rotas, então a missão de vocês é criar cada uma **com a URL, o body e a resposta iguais aos daqui**.

> ✅ **Já vem pronto na base:** Auth (login e cadastro) e o CRUD de Usuário (modelo para copiar).

---

## 📏 Regras gerais (valem para todas as rotas)

| Regra | Como fazer |
|---|---|
| **JSON em camelCase** | O ASP.NET já converte: `DuracaoMinutos` no C# vira `duracaoMinutos` no JSON |
| **Erros sempre com `mensagem`** | `return NotFound(new { mensagem = "Filme não encontrado." });` — o front mostra esse texto na tela |
| **IDs são Guid** | No banco o `id` é `uniqueidentifier`. Gere com `Guid.NewGuid()` no cadastro (o banco não gera sozinho) |
| **Datas** | Formato `"2026-12-08T19:30:00Z"` (o front exibe em UTC) |
| **Cargos** | `"ADMIN"` ou `"USUARIO"` — use `[Authorize(Roles = "ADMIN")]` |

### Legenda
| Ícone | Significado |
|---|---|
| 🌐 | Livre (sem token) → `[AllowAnonymous]` |
| 🔑 | Precisa de token → `[Authorize]` |
| 👑 | Só ADMIN → `[Authorize(Roles = "ADMIN")]` |

### Receita de cada recurso
Para cada bloco abaixo vocês vão criar:
1. `Interfaces/IXxxRepository.cs`
2. `Repositories/XxxRepository.cs`
3. Registrar no `Program.cs` → `builder.Services.AddScoped<IXxxRepository, XxxRepository>();`
4. `DTO/` → os DTOs de entrada e de resposta
5. `Controllers/XxxController.cs`

---

## 🔐 1. Auth — ✅ PRONTO

**Arquivos:** `Controllers/AuthController.cs`, `DTO/LoginDTO.cs`, `DTO/CadastroDTO.cs`, `DTO/AuthRespostaDTO.cs`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| POST | `/api/auth/login` | 🌐 | `{ email, senha }` | `200` `{ token, nome, cargo }` · `401` |
| POST | `/api/auth/cadastro` | 🌐 | `{ nome, email, senha }` | `201` `{ token, nome, cargo: "USUARIO" }` · `400` · `409` |

---

## 🎬 2. Filmes

**Arquivos:**
- [ ] `Interfaces/IFilmeRepository.cs`
- [ ] `Repositories/FilmeRepository.cs`
- [ ] `DTO/FilmeDTO.cs`
- [ ] `Controllers/FilmeController.cs` → `[Route("api/filmes")]`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/filmes` | 🌐 | — | `200` `[Filme]` |
| GET | `/api/filmes/{id}` | 🌐 | — | `200` `Filme` · `404` |
| POST | `/api/filmes` | 👑 | `{ titulo, genero, duracaoMinutos, descricao, urlPoster }` | `201` `Filme` |
| PUT | `/api/filmes/{id}` | 👑 | mesmo do POST | `200` `Filme` · `404` |
| DELETE | `/api/filmes/{id}` | 👑 | — | `204` · `404` |
| POST | `/api/filmes/{id}/imagem` | 👑 | **form-data**, campo `imagem` (arquivo) | `200` `Filme` com `urlPoster` novo |
| DELETE | `/api/filmes/{id}/imagem` | 👑 | — | `200` `Filme` com `urlPoster: null` |

**Filme:**
```json
{
  "id": "guid",
  "titulo": "Duna: Parte Dois",
  "genero": "FICCAO_CIENTIFICA",
  "duracaoMinutos": 166,
  "descricao": "Paul Atreides une-se aos Fremen...",
  "urlPoster": "https://..."
}
```
**Gêneros usados pelo front:** `ACAO`, `ANIMACAO`, `COMEDIA`, `DRAMA`, `FICCAO_CIENTIFICA`, `SUSPENSE`

> 💡 Upload: receba `IFormFile imagem` com `[FromForm]`, salve em `wwwroot/imagens/` e grave a URL em `urlPoster`. Para a imagem abrir no navegador, adicione `app.UseStaticFiles();` no `Program.cs`.

---

## ⭐ 3. Avaliações

**Arquivos:**
- [ ] `Interfaces/IAvaliacaoRepository.cs`
- [ ] `Repositories/AvaliacaoRepository.cs`
- [ ] `DTO/AvaliacaoDTO.cs`
- [ ] `Controllers/AvaliacaoController.cs` → `[Route("api/filmes/{filmeId}/avaliacoes")]`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/filmes/{filmeId}/avaliacoes` | 🌐 | — | `200` `[Avaliacao]` (mais recentes primeiro) |
| POST | `/api/filmes/{filmeId}/avaliacoes` | 🔑 | `{ nota, comentario }` | `201` `Avaliacao` · `400` nota fora de 1–5 · `404` |

**Avaliacao:**
```json
{ "id": "guid", "nota": 5, "comentario": "Muito bom!", "usuarioNome": "Maria", "criadoEm": "2026-12-08T19:30:00Z" }
```
> 💡 O `usuarioId` vem do **token** (claim `"id"`), não do body: `User.FindFirst("id")!.Value`.
> ⚠️ O banco não deixa o mesmo usuário avaliar o mesmo filme duas vezes → devolva `409`.

---

## 🏛️ 4. Salas

**Arquivos:**
- [ ] `Interfaces/ISalaRepository.cs`
- [ ] `Repositories/SalaRepository.cs`
- [ ] `DTO/SalaDTO.cs`
- [ ] `Controllers/SalaController.cs` → `[Route("api/salas")]`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/salas` | 🌐 | — | `200` `[Sala]` |
| GET | `/api/salas/{id}` | 🌐 | — | `200` `Sala` · `404` |
| POST | `/api/salas` | 👑 | `{ nome, fileiras, assentosPorFileira }` | `201` `Sala` |
| DELETE | `/api/salas/{id}` | 👑 | — | `204` · `404` · `409` se tiver sessões |

**Sala:**
```json
{ "id": "guid", "nome": "Sala 1", "fileiras": 5, "assentosPorFileira": 8, "totalAssentos": 40 }
```
> 💡 Ao criar a sala: `totalAssentos = fileiras * assentosPorFileira` **e** gere os assentos na tabela `assentos` (fileiras `A`, `B`, `C`… e números `1..assentosPorFileira`).

---

## 🕐 5. Sessões

**Arquivos:**
- [ ] `Interfaces/ISessaoRepository.cs`
- [ ] `Repositories/SessaoRepository.cs`
- [ ] `DTO/SessaoDTO.cs` e `DTO/AssentoDTO.cs`
- [ ] `Controllers/SessaoController.cs` → `[Route("api/sessoes")]`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/sessoes?data=2026-12-08` | 🌐 | — | `200` `[SessaoCompleta]` do dia |
| GET | `/api/sessoes?filmeId={id}` | 🌐 | — | `200` `[SessaoCompleta]` do filme |
| GET | `/api/sessoes/{id}` | 🌐 | — | `200` `SessaoCompleta` · `404` |
| GET | `/api/sessoes/{id}/assentos` | 🌐 | — | `200` `[Assento]` com `disponivel` |
| POST | `/api/sessoes` | 👑 | `{ filmeId, salaId, inicio, fim, preco }` | `201` `SessaoCompleta` · `404` filme/sala |
| DELETE | `/api/sessoes/{id}` | 👑 | — | `204` · `404` |

**SessaoCompleta** (filme e sala vêm **dentro** da sessão — use `.Include()`):
```json
{
  "id": "guid",
  "inicio": "2026-12-08T19:30:00Z",
  "fim": "2026-12-08T22:16:00Z",
  "preco": 45.00,
  "filme": { "...": "objeto Filme" },
  "sala":  { "...": "objeto Sala" }
}
```
**Assento:**
```json
{ "id": "guid", "fileira": "A", "numero": 1, "disponivel": true }
```
> 💡 `disponivel = false` quando o assento está numa reserva **ATIVA** daquela sessão.
> 💡 Os dois filtros (`data` e `filmeId`) são **query parameters** → `[FromQuery] DateTime? data, [FromQuery] Guid? filmeId`.

---

## 🎟️ 6. Reservas

**Arquivos:**
- [ ] `Interfaces/IReservaRepository.cs`
- [ ] `Repositories/ReservaRepository.cs`
- [ ] `DTO/ReservaDTO.cs`
- [ ] `Controllers/ReservaController.cs` → `[Route("api/reservas")]`

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| POST | `/api/reservas` | 🔑 | `{ sessaoId, assentoIds: [guid, ...] }` | `201` `ReservaCompleta` · `400` sem assentos · `409` assento ocupado |
| GET | `/api/reservas/minhas` | 🔑 | — | `200` `[ReservaCompleta]` do usuário do token |
| DELETE | `/api/reservas/{id}` | 🔑 | — | `204` · `403` se não for dono nem ADMIN · `404` |

**ReservaCompleta:**
```json
{
  "id": "guid",
  "status": "ATIVA",
  "criadoEm": "2026-12-08T18:00:00Z",
  "usuarioNome": "Maria",
  "sessao": { "...": "objeto SessaoCompleta" },
  "assentos": [ { "id": "guid", "fileira": "A", "numero": 3 } ]
}
```
> ⚠️ **Cancelar não apaga!** O DELETE só muda o `status` para `"CANCELADA"`.
> 💡 Os assentos da reserva ficam na tabela `reserva_assentos` (no C#: `reserva.Assento`).

---

## 👑 7. Admin

**Arquivos:**
- [ ] `Controllers/AdminController.cs` → `[Route("api/admin")]` + `[Authorize(Roles = "ADMIN")]` na classe
- [ ] `DTO/RelatorioDTO.cs`
- (reaproveita os repositórios de Reserva, Filme e Usuário)

| Método | Rota | Acesso | Body | Resposta |
|---|---|---|---|---|
| GET | `/api/admin/reservas` | 👑 | — | `200` `[ReservaCompleta]` de todos |
| GET | `/api/admin/relatorios` | 👑 | — | `200` `Relatorio` |
| PATCH | `/api/admin/usuarios/{id}/promover` | 👑 | — | `200` `{ id, nome, cargo: "ADMIN" }` · `404` |

**Relatorio** (conta só reservas **ATIVAS**):
```json
{
  "totalReservas": 12,
  "totalReceita": 840.00,
  "filmes": [ { "nomeFilme": "Duna: Parte Dois", "totalReservas": 5 } ]
}
```
> 💡 `totalReceita` = soma de `preco da sessão × quantidade de assentos` de cada reserva ativa.

---

## 🧭 Ordem sugerida

```
Auth ✅ → Filmes → Salas → Sessões → Reservas → Avaliações → Admin
```
Cada etapa depende da anterior (sessão precisa de filme e sala, reserva precisa de sessão…).

## 🧪 Testando no Postman
Importe **`docs/CineSenai_Rotas_Completas.postman_collection.json`**: tem uma request para cada rota deste mapa, com body de exemplo e teste do status. Os ids criados (filme, sala, sessão, assento, reserva) ficam salvos nas variáveis da coleção, então rode as pastas **na ordem**.

> 💡 Em **7 - Admin → Promover usuário**, preencha a variável `usuarioId` com o id de um usuário (pegue em `GET /api/Usuario`).

## ✅ Como testar com o front
1. Rode a API: `dotnet run --launch-profile http` (porta **5046**)
2. No front, aponte o proxy de `/api` para `http://localhost:5046`
3. Faça login e navegue: se aparecer uma mensagem de erro na tela, ela veio do `mensagem` da sua API 😉
