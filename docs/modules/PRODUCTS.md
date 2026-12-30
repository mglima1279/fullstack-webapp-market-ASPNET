# Módulo de Produtos

O módulo de produtos gerencia o catálogo de itens comercializados pelo **Mercadinho Estrela do Bairro**, abrangendo listagem paginada, consulta de detalhes com histórico acumulado de vendas, cadastro, edição, controle de estoque e ativação/desativação lógica.

---

## Componentes Envolvidos

| Tipo | Arquivo | Papel |
| :--- | :--- | :--- |
| **Controller** | `Controllers/ProductController.cs` | Orquestra rotas, autorizações e persistência de produtos |
| **Service** | `Controllers/Services/ProductService.cs` | Pesquisa paginada com projeção genérica e filtro opcional de ativos |
| **Entidade** | `Models/Product.cs` | Mapeamento da tabela `dbo.Products` |
| **DTOs** | `Models/DTOs/ProductDTO.cs` | Entrada e validação para cadastro e edição |
| | `Models/DTOs/ProductDetailsDTO.cs` | Projeção de leitura incluindo `Sales` (total de unidades vendidas) |
| **ViewModel** | `Models/ProductViewModel.cs` | Encapsula lista de produtos, `Pagination` e termo `Search` |
| **Views** | `Views/Product/*.cshtml` | `Index`, `Details`, `Register`, `Edit`, `Deactivate`, `Reactivate` |
| **Validação Client** | `wwwroot/js/brValidation.js` | Suporte a vírgula decimal e separador de milhar (`pt-BR`) no jQuery Validation |

---

## Endpoints e Permissões

O controller exige autenticação global (`[Authorize]`), com operações de escrita restritas a administradores (`[Authorize(Roles = "Admin")]`).

| Método | Rota | Acesso | Descrição |
| :---: | :--- | :--- | :--- |
| `GET` | `/Product` (`Index`) | Autenticado | Lista produtos com busca e paginação (20 por página). Funcionários veem apenas ativos; admins veem todos. |
| `GET` | `/Product/Details/{id}` | Autenticado | Exibe dados completos do produto e total de unidades vendidas (`Sales`). Retorna `404` se inexistente ou se inativo para não-admins. |
| `GET` | `/Product/Register` | Admin | Exibe formulário de cadastro de produto. |
| `POST` | `/Product/Register` | Admin | Valida `ProductDTO`, cria o produto e redireciona para `Details/{id}`. |
| `GET` | `/Product/Edit/{id}` | Admin | Carrega dados atuais do produto no `ProductDTO` para edição (`404` se inexistente). |
| `POST` | `/Product/Edit/{id}` | Admin | Atualiza nome, descrição, preço, estoque e (condicionalmente) `LastRestockedAt`; redireciona para `Details/{id}`. |
| `GET` | `/Product/Deactivate/{id}` | Admin | Tela de confirmação de desativação exibindo `ProductDetailsDTO`. |
| `POST` | `/Product/Deactivate/{id}` | Admin | Define `IsActive = false` e redireciona para `Index`. |
| `GET` | `/Product/Reactivate/{id}` | Admin | Tela de confirmação de reativação exibindo `ProductDetailsDTO`. |
| `POST` | `/Product/Reactivate/{id}` | Admin | Define `IsActive = true` e redireciona para `Index`. |

---

## Validações de Entrada (`ProductDTO`)

| Campo | Regras | Mensagem de Erro |
| :--- | :--- | :--- |
| `Name` | Obrigatório, máximo de 45 caracteres | `"Limite de 45 carácteres excedido."` |
| `Description` | Opcional (`MultilineText`), máximo de 500 caracteres | `"Limite de 500 carácteres excedido."` |
| `Price` | Obrigatório, intervalo entre `0.01` e `999999.99` (com `ParseLimitsInInvariantCulture` e `ConvertValueInInvariantCulture`) | `"O preço deve ser maior que zero e menor que 1 milhão."` |
| `StockQuantity` | Obrigatório, intervalo entre `0` e `2147483647` | `"Valor não pode ser negativo"` |

> O controller também realiza uma checagem defensiva adicional garantindo que `Price >= 0` e `StockQuantity >= 0` antes de persistir no banco.

---

## Regras Específicas do Módulo

### Controle de Reposição (`LastRestockedAt`)
- Ao cadastrar um produto, `LastRestockedAt` é inicializado com a data UTC atual (`DateOnly.FromDateTime(DateTime.UtcNow)`).
- Ao editar um produto, a data só é atualizada quando há **acréscimo real de estoque**:

```csharp
existingProduct.LastRestockedAt = existingProduct.StockQuantity < model.StockQuantity
    ? DateOnly.FromDateTime(DateTime.UtcNow)
    : existingProduct.LastRestockedAt;
```

### Pesquisa e Ordenação (`ProductService`)
A pesquisa aceita nome parcial ou prefixo numérico do código (`Id`). Quando `onlyActive` é `true` (funcionários e módulo de vendas), filtra apenas `p.IsActive == true`. A ordenação segue a prioridade:

1. Produtos ativos primeiro (`IsActive DESC`).
2. Correspondência exata de código (`Id == searchId`).
3. Nome que começa com o termo pesquisado (`Name.StartsWith(term)`).
4. Ordem alfabética crescente (`Name ASC`).
5. Desempate por `Id ASC`.

### Indicador de Vendas (`Sales`)
Tanto na listagem quanto nas telas de detalhes, desativação e reativação, o campo `Sales` representa o somatório de `Amount` na tabela `OrderItems` para aquele `ProductId`, oferecendo visibilidade imediata do giro de cada mercadoria.