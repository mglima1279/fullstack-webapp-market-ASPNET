# Regras de Negócio

Este documento consolida as regras de negócio do **EstrelaMarket**, derivadas das necessidades operacionais descritas em [`PROJECT_BRIEF.md`](../PROJECT_BRIEF.md) e aplicadas diretamente na camada de aplicação e banco de dados.

---

## 1. Catálogo e Controle de Estoque

| Código | Regra | Onde é aplicada |
| :--- | :--- | :--- |
| **RN-PROD-01** | **Validação de preço:** O preço de um produto deve ser maior que zero e inferior a 1 milhão (`0,01` a `999.999,99`). | `ProductDTO` (`Range`), `ProductController` e `brValidation.js` |
| **RN-PROD-02** | **Estoque não negativo:** A quantidade em estoque deve ser maior ou igual a zero (`>= 0`). | `ProductDTO` (`Range`) e `ProductController` |
| **RN-PROD-03** | **Atualização condicional da última reposição (`LastRestockedAt`):** Na edição de um produto, a data de última reposição só é atualizada para a data UTC atual quando a nova quantidade informada for **estritamente maior** que o estoque anterior (`estoqueAtual < novoEstoque`). Alterações de preço, nome, descrição ou redução de estoque mantêm a data original. | `ProductController.Edit` (POST) |
| **RN-PROD-04** | **Exclusão lógica de produtos:** Produtos descontinuados não são removidos fisicamente do banco; têm `IsActive` alterado para `false` e podem ser reativados posteriormente. | `ProductController.DeactivateConfirmed` / `ReactivateConfirmed` |
| **RN-PROD-05** | **Visibilidade por perfil:** Funcionários comuns visualizam apenas produtos ativos (`IsActive = true`). Se um funcionário tentar acessar os detalhes de um produto inativo pela URL, recebe `404 Not Found`. Administradores visualizam ativos e inativos. | `ProductController.Index` e `Details` |
| **RN-PROD-06** | **Cálculo de vendas acumuladas:** O total de unidades vendidas de um produto (`Sales`) é calculado dinamicamente pela soma de `OrderItems.Amount` vinculados ao `ProductId`. | `ProductController.Index`, `Details`, `Deactivate` e `Reactivate` |

---

## 2. Frente de Caixa (PDV) e Vendas

| Código | Regra | Onde é aplicada |
| :--- | :--- | :--- |
| **RN-SALE-01** | **Apenas produtos ativos podem ser vendidos:** A pesquisa no caixa e as ações de adição/atualização/finalização filtram exclusivamente produtos com `IsActive = true`. | `SaleController` (`Index`, `AddItem`, `UpdateItem`, `Finalize`) |
| **RN-SALE-02** | **Persistência temporária em sessão:** Os itens da venda em andamento ficam armazenados na sessão HTTP (`"CartItems"`), isolados por sessão de usuário e limpos ao finalizar, cancelar ou fazer logout. | `SaleController` e `AuthController.Logout` |
| **RN-SALE-03** | **Validação imediata de estoque no carrinho:** Não é permitido adicionar uma unidade se a quantidade já presente no carrinho atingir ou superar `StockQuantity`, nem atualizar um item para quantidade superior ao estoque disponível. | `SaleController.AddItem` e `UpdateItem` |
| **RN-SALE-04** | **Remoção por quantidade zerada ou negativa:** Ao atualizar a quantidade de um item no carrinho para `<= 0`, o item é removido automaticamente da venda. | `SaleController.UpdateItem` |
| **RN-SALE-05** | **Venda não pode ser finalizada vazia:** Tentar finalizar sem itens no carrinho interrompe a operação e exibe mensagem de erro. | `SaleController.Finalize` |
| **RN-SALE-06** | **Revalidação em tempo real na finalização:** Antes de persistir o pedido, o servidor recarrega todos os produtos do carrinho diretamente do banco e revalida se continuam ativos, se as quantidades são `> 0` e se há estoque suficiente. | `SaleController.Finalize` |
| **RN-SALE-07** | **Preço autoritativo e recálculo no servidor:** Ao criar cada `OrderItem`, o `UnitPrice` é obtido do registro atual do produto no banco de dados (ignorando o preço armazenado na sessão), e o `TotalAmount` do pedido é calculado no servidor (`Sum(Amount * UnitPrice)`). | `SaleController.Finalize` |
| **RN-SALE-08** | **Baixa automática e atômica de estoque:** Ao finalizar a venda, a quantidade vendida é descontada de `Product.StockQuantity` e gravada junto com `Order` e `OrderItems` em um único `SaveChangesAsync()` (transação implícita do EF Core). | `SaleController.Finalize` |

---

## 3. Pedidos e Histórico

| Código | Regra | Onde é aplicada |
| :--- | :--- | :--- |
| **RN-ORD-01** | **Imutabilidade do histórico:** Pedidos finalizados são somente leitura; não existem operações de edição ou exclusão de pedidos ou itens. | `OrderController` |
| **RN-ORD-02** | **Rastreabilidade de autoria:** Todo pedido registra o `AuthorizedById` extraído da claim `NameIdentifier` do usuário logado no momento da finalização. | `SaleController.Finalize` |
| **RN-ORD-03** | **Preservação de valor histórico:** Como `OrderItem` armazena `UnitPrice`, reajustes futuros em `Products.Price` não alteram subtotais nem o `TotalAmount` de pedidos antigos. | `OrderItem` / `SaleController.Finalize` |
| **RN-ORD-04** | **Fuso horário de armazenamento e exibição:** As datas de pedidos são gravadas em UTC (`DateTime.UtcNow`) e convertidas para o horário local do servidor na exibição (`.ToLocalTime()`). | `Order.cs` e `Views/Order/*.cshtml` |

---

## 4. Usuários, Perfis e Segurança

| Código | Regra | Onde é aplicada |
| :--- | :--- | :--- |
| **RN-USR-01** | **Unicidade de login:** Não podem existir dois usuários com o mesmo `Login` (validado antes de cadastrar/editar e reforçado pela constraint `UQ_Users_Login`). | `UserController.Register`, `Edit` e `dbo.Users` |
| **RN-USR-02** | **Bloqueio de usuários inativos:** Contas com `IsActive = false` não conseguem autenticar no sistema. | `AuthController.Login` |
| **RN-USR-03** | **Prevenção de enumeração de contas:** Falhas de login por usuário inexistente, senha incorreta ou conta inativa retornam exatamente a mesma mensagem: `"Usuário ou senha inválidos."`. | `AuthController.Login` |
| **RN-USR-04** | **Proteção da conta Proprietário (`IsOwner`):** Nenhum outro administrador pode editar os dados do Owner (`403 Forbidden`). Caso o próprio Owner edite seu perfil, o campo `IsAdmin` é sempre mantido como `true`. | `UserController.Edit` (POST) |
| **RN-USR-05** | **Proibição de desativar/reativar Owner ou a si mesmo:** Nenhum administrador pode desativar ou reativar a conta do proprietário nem a própria conta logada (`403 Forbidden`). | `UserController.Deactivate` e `Reactivate` |
| **RN-USR-06** | **Alteração opcional de senha na edição:** Ao editar um usuário, deixar `Password` em branco mantém o `PasswordHash` atual intacto. Caso preenchida, `ConfirmPassword` deve coincidir e um novo hash BCrypt é gerado. | `EditUserDTO` e `UserController.Edit` |
| **RN-USR-07** | **Auditoria de data de alteração:** Toda edição, desativação ou reativação atualiza `User.UpdatedAt` para a data UTC atual. | `UserController` |

---

## 5. Regras de Pesquisa e Ordenação por Relevância

Todos os módulos com busca (`ProductService`, `OrderService` e `UserService`) utilizam correspondência parcial textual (`Contains`) e detecção automática de termo numérico (`int.TryParse`) para busca por prefixo de código (`Id`), ordenando os resultados por prioridade:

1. **Correspondência exata do `Id`** (quando o termo é numérico).
2. **Status ativo primeiro** (em produtos e usuários).
3. **Correspondência por prefixo (`StartsWith`)** no `Id`, `Name` ou `Login`.
4. **Desempate:** alfabético por `Name` (produtos e usuários) ou cronológico decrescente por `CreatedAt` e `Id` (pedidos).