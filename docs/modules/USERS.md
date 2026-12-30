# Módulo de Usuários

O módulo de usuários permite que administradores gerenciem as contas de acesso ao **EstrelaMarket**, incluindo criação de novos funcionários ou administradores, edição de credenciais e perfis, e desativação/reativação lógica de contas.

---

## Componentes Envolvidos

| Tipo | Arquivo | Papel |
| :--- | :--- | :--- |
| **Controller** | `Controllers/UserController.cs` | Gerencia CRUD administrativo de usuários e regras de proteção de contas |
| **Services** | `Controllers/Services/UserService.cs` | Implementa `ISearchService<User>` com busca e ordenação paginada |
| | `Controllers/Services/BCryptService.cs` | Geração de hash BCrypt (work factor 12) para novas senhas |
| **Entidade** | `Models/User.cs` | Mapeamento da tabela `dbo.Users` |
| **DTOs** | `Models/DTOs/RegisterUserDTO.cs` | Validação de entrada para criação de novos usuários |
| | `Models/DTOs/EditUserDTO.cs` | Validação de entrada para edição (com alteração de senha opcional) |
| **ViewModel** | `Models/UserViewModel.cs` | Encapsula `Users`, `Pagination` e termo `Search` |
| **Views** | `Views/User/*.cshtml` | `Index`, `Details`, `Register`, `Edit`, `Deactivate`, `Reactivate` |

---

## Endpoints e Permissões

Todo o controller é protegido por **`[Authorize(Roles = "Admin")]`**. Funcionários comuns não visualizam o menu de usuários e são redirecionados caso tentem acessar as rotas diretamente.

| Método | Rota | Regras de Acesso Adicionais | Descrição |
| :---: | :--- | :--- | :--- |
| `GET` | `/User` (`Index`) | Admin | Lista usuários paginados (20 por página) com busca e quantidade de pedidos vinculados (`Include(u => u.Orders)`). |
| `GET` | `/User/Details/{id}` | Admin | Exibe dados completos do usuário e pedidos autorizados (`404` se inexistente). |
| `GET` | `/User/Register` | Admin | Exibe formulário de cadastro de novo usuário. |
| `POST` | `/User/Register` | Admin + AntiForgery | Valida unicidade do `Login`, gera hash BCrypt da senha, persiste e redireciona para `Details/{id}`. |
| `GET` | `/User/Edit/{id}` | Admin | Carrega dados do usuário em `EditUserDTO` (`404` se inexistente). |
| `POST` | `/User/Edit/{id}` | Admin + AntiForgery + Proteção Owner | Atualiza nome, login, papel (`IsAdmin`), `UpdatedAt` e senha (se informada); redireciona para `Index`. |
| `GET` | `/User/Deactivate/{id}` | Admin + Não-Owner + Não-próprio | Exibe tela de confirmação para desativação (`403` se Owner ou usuário logado). |
| `POST` | `/User/Deactivate/{id}` | Admin + AntiForgery + Não-Owner + Não-próprio | Define `IsActive = false`, atualiza `UpdatedAt` e redireciona para `Index`. |
| `GET` | `/User/Reactivate/{id}` | Admin + Não-Owner + Não-próprio | Exibe tela de confirmação para reativação (`403` se Owner ou usuário logado). |
| `POST` | `/User/Reactivate/{id}` | Admin + AntiForgery + Não-Owner + Não-próprio | Define `IsActive = true`, atualiza `UpdatedAt` e redireciona para `Index`. |

---

## Validações de Entrada

### Cadastro (`RegisterUserDTO`)

| Campo | Regras | Mensagem de Erro |
| :--- | :--- | :--- |
| `Name` | Obrigatório, máximo de 45 caracteres | `"Limite de 45 carácteres excedido."` |
| `Username` | Obrigatório, máximo de 255 caracteres, único no banco | `"Limite de 255 carácteres excedido."` / `"Este login já existe"` |
| `Password` | Obrigatório (`DataType.Password`) | Validação padrão ASP.NET |
| `ConfirmPassword` | Obrigatório, deve coincidir com `Password` | `"As senhas devem ser iguais."` |
| `IsAdmin` | Obrigatório (`bool`) | Define se o novo login será Administrador ou Funcionário |

### Edição (`EditUserDTO`)

| Campo | Regras | Observação |
| :--- | :--- | :--- |
| `Name` | Obrigatório, máximo de 45 caracteres | — |
| `Username` | Obrigatório, máximo de 255 caracteres, único entre os demais usuários (`u.Id != id`) | Retorna `"Este login já existe"` em caso de conflito |
| `Password` | Opcional (`string?`) | Se vazio/nulo, mantém o `PasswordHash` atual |
| `ConfirmPassword` | Deve coincidir com `Password` | `"As senhas devem ser iguais."` |
| `IsAdmin` | `bool` | Ignorado para o Owner (forçado para `true`) |

---

## Regras de Proteção de Contas

O `UserController` aplica salvaguardas críticas para evitar perda de acesso administrativo ao sistema:

1. **Proteção da conta Proprietário (`IsOwner == true`):**
   - Na edição (`POST /User/Edit/{id}`), se o usuário alvo for `Owner` e o ID não corresponder ao usuário autenticado (`ClaimTypes.NameIdentifier`), o servidor retorna **`403 Forbidden`**.
   - Mesmo quando o próprio Owner edita sua conta, a linha abaixo impede o rebaixamento acidental:
     ```csharp
     existingUser.IsAdmin = existingUser.IsOwner ? true : model.IsAdmin;
     ```
2. **Bloqueio de desativação/reativação do Owner e da própria conta:**
   - Tanto nos endpoints `GET` quanto `POST` de `Deactivate` e `Reactivate`, o servidor retorna **`403 Forbidden`** se `existingUser.IsOwner` for `true` ou se `id` for igual ao `NameIdentifier` do administrador logado.

---

## Pesquisa e Ordenação (`UserService`)

A pesquisa em `UserService.CustomSearchAsync` usa `.AsNoTracking().Include(u => u.Orders)` e filtra por `Name`, `Login` ou prefixo numérico de `Id`, ordenando os resultados por:

1. Correspondência exata de `Id`.
2. Usuários ativos primeiro (`IsActive DESC`).
3. Nome começando com o termo (`Name.StartsWith(term)`).
4. Login começando com o termo (`Login.StartsWith(term)`).
5. Ordem alfabética (`Name ASC`).
6. Desempate por `Id ASC`.