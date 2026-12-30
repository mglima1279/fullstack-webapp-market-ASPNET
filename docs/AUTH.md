# Autenticação e Autorização

O controle de acesso do **EstrelaMarket** é baseado em **ASP.NET Core Cookie Authentication** aliado a **Claims**, **Roles** e regras de proteção adicionais no nível de domínio (como a flag `IsOwner`).

---

## Fluxo de Autenticação

![Demonstração](./AuthDiagram.png)


### Detalhes do Login (`AuthController`)

- **`GET /Auth/Login` (`[AllowAnonymous]`):** Se o usuário já estiver autenticado (`User.Identity.IsAuthenticated`), redireciona automaticamente para `Sale/Index`.
- **`POST /Auth/Login` (`[AllowAnonymous]`, `[ValidateAntiForgeryToken]`):**
  1. Consulta o usuário na tabela `Users` pelo campo `Login`.
  2. Verifica a senha com `IHashService.HashMatch` (`BCrypt.Verify`).
  3. Verifica se `IsActive == true`.
  4. Em caso de falha em qualquer etapa, retorna a mesma mensagem genérica (`"Usuário ou senha inválidos."`) para evitar enumeração de logins válidos ou status de conta.
  5. Em caso de sucesso, emite o cookie de autenticação com as seguintes claims:

| Claim | Valor | Uso na Aplicação |
| :--- | :--- | :--- |
| `ClaimTypes.NameIdentifier` | `existingUser.Id.ToString()` | Identificação do operador em vendas (`AuthorizedById`) e verificação de auto-edição/auto-desativação em `UserController` |
| `ClaimTypes.Name` | `existingUser.Name` | Exibição do nome do usuário autenticado na barra de navegação (`_Layout.cshtml`) |
| `ClaimTypes.Role` | `"Admin"` (se `IsAdmin == true`) ou `""` | Controle de acesso via `[Authorize(Roles = "Admin")]` e renderização condicional de menus/botões |

### Fluxo de Logout (`AuthController.Logout`)

Acionado via formulário `POST` na barra de navegação:
1. Executa `HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme)` invalidando o cookie de autenticação.
2. Remove o carrinho temporário da sessão (`HttpContext.Session.Remove("CartItems")`).
3. Redireciona para `/Auth/Login`.

---

## Armazenamento Seguro de Senhas

A aplicação abstrai o hashing pela interface `IHashService`, implementada por `BCryptService` (pacote `BCrypt.Net-Next` 4.2.0):

- **Algoritmo:** BCrypt com *salt* automático embutido no hash de 60 caracteres.
- **Work Factor (custo):** `12` (`BCrypt.HashPassword(txt, 12)`).
- **Verificação:** `BCrypt.Verify(raw, hash)`.

> O projeto auxiliar `EstrelaMarket/Quick/Program.cs` utiliza `BCryptService` para gerar hashes manualmente quando necessário popular scripts SQL.

---

## Configuração de Cookies e Sessão (`Program.cs`)

| Recurso | Configuração | Valor |
| :--- | :--- | :--- |
| **Cookie de Autenticação** | Esquema | `CookieAuthenticationDefaults.AuthenticationScheme` |
| | `LoginPath` | `/Auth/Login` |
| | `AccessDeniedPath` | `/Auth/Login` |
| | `ExpireTimeSpan` | `30 minutos` |
| | `Cookie.IsEssential` | `true` |
| **Sessão HTTP (Carrinho)** | Armazenamento | `DistributedMemoryCache` |
| | `IdleTimeout` | `60 minutos` |
| | `Cookie.HttpOnly` | `true` |
| | `Cookie.IsEssential` | `true` |

---

## Perfis de Acesso e Matriz de Permissões

O sistema possui três níveis efetivos de autorização:

1. **Funcionário (`IsAdmin = false`, `IsOwner = false`):** Focado na operação de caixa e consulta de catálogo ativo e pedidos.
2. **Administrador (`IsAdmin = true`, `IsOwner = false`):** Acesso completo ao gerenciamento de produtos e usuários (com restrições sobre o Owner e sobre a própria conta).
3. **Proprietário / Owner (`IsAdmin = true`, `IsOwner = true`):** Conta raiz criada no banco de dados com proteções adicionais contra alteração por terceiros ou desativação.

### Matriz de Permissões por Funcionalidade

| Módulo / Ação | Anônimo | Funcionário | Administrador | Proprietário (Owner) |
| :--- | :---: | :---: | :---: | :---: |
| Login / Logout (`AuthController`) | Sim | Sim | Sim | Sim |
| Páginas de erro (`ErrorController`) | Sim | Sim | Sim | Sim |
| Caixa / Vendas (`SaleController`) | Não | Sim | Sim | Sim |
| Histórico e detalhes de pedidos (`OrderController`) | Não | Sim | Sim | Sim |
| Listar e ver detalhes de produtos **ativos** | Não | Sim | Sim | Sim |
| Listar e ver detalhes de produtos **inativos** | Não | Não | Sim | Sim |
| Cadastrar, editar, desativar e reativar produtos | Não | Não | Sim | Sim |
| Listar, ver detalhes e cadastrar usuários | Não | Não | Sim | Sim |
| Editar outros usuários (não-Owner) | Não | Não | Sim | Sim |
| Editar o próprio perfil | Não | Não | Sim | Sim (`IsAdmin` travado em `true`) |
| Editar conta do Owner | Não | Não | Não (`403`) | Apenas o próprio Owner |
| Desativar / reativar outros usuários (não-Owner) | Não | Não | Sim | Sim |
| Desativar / reativar a própria conta ou o Owner | Não | Não | Não (`403`) | Não (`403`) |

---

## Proteções Complementares

- **Proteção contra CSRF:** Todos os formulários `POST` de mutação (`Login`, cadastro/edição/desativação/reativação de produtos e usuários, e todas as ações do caixa) são decorados com `[ValidateAntiForgeryToken]`.
- **Autorização em profundidade:** Além de ocultar links na interface (`_Layout.cshtml` e views), as restrições são validadas no servidor via `[Authorize]`, `[Authorize(Roles = "Admin")]` e verificações explícitas no banco (`existingUser.IsOwner`, `existingProduct.IsActive`).