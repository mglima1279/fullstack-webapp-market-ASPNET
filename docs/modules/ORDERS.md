# Módulo de Pedidos

O módulo de pedidos fornece a visualização somente leitura do histórico de vendas finalizadas no **EstrelaMarket**, permitindo pesquisar registros por código ou operador responsável e inspecionar os itens e valores históricos de cada compra.

---

## Componentes Envolvidos

| Tipo | Arquivo | Papel |
| :--- | :--- | :--- |
| **Controller** | `Controllers/OrderController.cs` | Expõe a listagem paginada e o detalhamento de pedidos |
| **Service** | `Controllers/Services/OrderService.cs` | Implementa `ISearchService<OrderDTO>` com busca e ordenação por relevância |
| **Entidades** | `Models/Order.cs`, `Models/OrderItem.cs` | Mapeamento das tabelas `dbo.Orders` e `dbo.OrderItems` |
| **DTO** | `Models/DTOs/OrderDTO.cs` | Projeção do pedido com `AuthorizingUser` e lista de `OrderItems` |
| **ViewModel** | `Models/OrderViewModel.cs` | Encapsula `Items`, `Pagination` e termo `Search` |
| **Views** | `Views/Order/Index.cshtml`, `Views/Order/Details.cshtml` | Telas de histórico de pedidos e detalhe de itens vendidos |

---

## Endpoints e Permissões

O módulo exige autenticação (`[Authorize]`), estando disponível tanto para **Funcionários** quanto para **Administradores** (exibido no menu superior como **"Vendas"**).

| Método | Rota | Acesso | Descrição |
| :---: | :--- | :--- | :--- |
| `GET` | `/Order` (`Index`) | Autenticado | Lista pedidos paginados (20 por página) com contador total e barra de pesquisa. |
| `GET` | `/Order/Details/{id}` | Autenticado | Exibe dados completos do pedido, funcionário autorizador e tabela de itens vendidos (`404` se inexistente). |

---

## Pesquisa e Ordenação (`OrderService`)

A consulta em `OrderService.CustomSearchAsync` utiliza `.AsNoTracking()` e permite pesquisar simultaneamente por:
- **Código do pedido (`Id`):** correspondência por prefixo quando o termo é numérico.
- **Nome do funcionário autorizador:** `AuthorizingUser.Name.Contains(term)`.
- **Login do funcionário autorizador:** `AuthorizingUser.Login.Contains(term)`.

### Critérios de Ordenação

1. Código exato (`Id == searchId`).
2. Código que começa com o termo (`Id.ToString().StartsWith(term)`).
3. Nome do funcionário que começa com o termo (`AuthorizingUser.Name.StartsWith(term)`).
4. Login do funcionário que começa com o termo (`AuthorizingUser.Login.StartsWith(term)`).
5. Data de criação mais recente primeiro (`CreatedAt DESC`).
6. Desempate por `Id DESC`.

---

## Detalhamento do Pedido (`OrderController.Details`)

Ao acessar `/Order/Details/{id}`, o controller carrega os relacionamentos necessários com eager loading:

- `Include(o => o.AuthorizingUser)` — exibe nome e `@login` do responsável pela venda.
- `Include(o => o.OrderItems).ThenInclude(oi => oi.Product)` — exibe nome, código (`ProductId`), quantidade (`Amount`), preço unitário histórico (`UnitPrice`) e subtotal (`Amount * UnitPrice`) de cada item.

### Informações Apresentadas

| Seção | Campos Exibidos |
| :--- | :--- |
| **Informações da venda** | Código (`#Id`), data e hora local (`CreatedAt.ToLocalTime()` no formato `dd/MM/yyyy HH:mm:ss`), nome do funcionário, `@login` e quantidade de itens distintos (`OrderItems.Count`). |
| **Produtos vendidos** | Nome e código do produto, quantidade vendida, preço unitário praticado na data da compra (`UnitPrice`) e subtotal por item. |
| **Rodapé** | Valor total consolidado (`TotalAmount`) formatado em moeda brasileira (`pt-BR`). |

---

## Garantias de Auditoria e Integridade

- **Sem edição ou exclusão:** O controller não expõe ações de alteração ou remoção, assegurando que o registro de vendas permaneça íntegro.
- **Resiliência a desativações:** Como `Users` e `Products` utilizam exclusão lógica (`IsActive = false`) e não há `CASCADE DELETE`, pedidos antigos continuam exibindo corretamente o operador responsável e os produtos vendidos mesmo após a desativação de qualquer um deles.