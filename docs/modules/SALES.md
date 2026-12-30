# Módulo de Vendas (Frente de Caixa / PDV)

O módulo de vendas é a tela principal da aplicação após o login, projetada para o atendimento rápido no caixa. Permite buscar produtos ativos por código ou nome, montar e ajustar um carrinho temporário em sessão e finalizar a compra com baixa automática no estoque e geração do pedido.

---

## Componentes Envolvidos

| Tipo | Arquivo | Papel |
| :--- | :--- | :--- |
| **Controller** | `Controllers/SaleController.cs` | Gerencia busca, manipulação do carrinho em sessão e finalização da venda |
| **Service** | `Controllers/Services/ProductService.cs` | Busca de produtos ativos projetados diretamente para `CartItemDTO` |
| **Extensão** | `Controllers/Extensions/SessionExtensions.cs` | Serialização/desserialização JSON do carrinho na `HttpContext.Session` |
| **DTO** | `Models/DTOs/CartItemDTO.cs` | Representa um item no carrinho (`Id`, `Name`, `Price`, `Quantity`) |
| **ViewModel** | `Models/SaleViewModel.cs` | Agrupa `Items` (carrinho), `SearchItems` (resultados), `Search` e `Total` calculado |
| **View** | `Views/Sale/Index.cshtml` | Interface do PDV com busca, tabela do carrinho e resumo lateral |

---

## Endpoints e Permissões

Todos os endpoints exigem apenas que o usuário esteja autenticado (`[Authorize]`), sendo acessíveis tanto por **Funcionários** quanto por **Administradores**. Todos os endpoints `POST` exigem `[ValidateAntiForgeryToken]`.

| Método | Rota | Parâmetros | Comportamento |
| :---: | :--- | :--- | :--- |
| `GET` | `/Sale` (`Index`) | `string? search` | Carrega o carrinho da sessão (`"CartItems"`). Se `search` for informado, pesquisa produtos ativos (até 20 resultados da página 1). |
| `POST` | `/Sale/AddItem/{id}` | `int id` | Adiciona 1 unidade do produto ativo ao carrinho (ou incrementa se já existir), validando estoque disponível. |
| `POST` | `/Sale/UpdateItem` | `int id`, `int quantity` | Atualiza a quantidade de um item existente no carrinho. Se `quantity <= 0`, remove o item. Valida limite de estoque. |
| `POST` | `/Sale/RemoveItem` | `int id` | Remove o item especificado do carrinho na sessão. |
| `POST` | `/Sale/Cancel` | — | Remove a chave `"CartItems"` da sessão, descartando a venda em andamento (com confirmação JS na view). |
| `POST` | `/Sale/Finalize` | — | Revalida todos os itens contra o banco, deduz estoque, cria `Order` e `OrderItems`, limpa o carrinho e exibe confirmação. |

---

## Fluxo de Finalização de Venda

![Demonstração](./SaleDiagram.png)

---

## Armazenamento do Carrinho em Sessão

- **Chave da sessão:** `"CartItems"`
- **Formato:** `List<CartItemDTO>` serializada em JSON via `SessionExtensions.SetObject` e recuperada via `SessionExtensions.GetObject`.
- **Ciclo de vida:**
  - Expira após **60 minutos** de inatividade (`SessionOptions.IdleTimeout`).
  - É limpa explicitamente em `SaleController.Finalize`, `SaleController.Cancel` e `AuthController.Logout`.
- **Cálculo na interface:** `SaleViewModel.Total` soma `Items.Sum(i => i.Price * i.Quantity)` apenas para exibição em tela; o valor definitivo gravado no banco é sempre recalculado no servidor em `Finalize`.

---

## Tratamento de Erros e Feedback ao Operador

O `SaleController` utiliza o padrão **PRG (Post/Redirect/Get)** combinado com `TempData` para exibir alertas Bootstrap na tela do caixa:

- **`TempData["Error"]`** (alerta vermelho):
  - `"Produto não encontrado."`
  - `"Estoque insuficiente de {Nome}."`
  - `"{Nome} não está no carrinho."`
  - `"Carrinho sem itens."`
  - `"Produto {Nome} não encontrado."` (caso desativado entre a adição e a finalização)
  - `"Quantidade inválida para {Nome}."`
  - `"Estoque insuficiente para {Nome}. Disponível: {StockQuantity}."`
- **`TempData["Success"]`** (alerta verde):
  - `"Compra finalizada com sucesso"`