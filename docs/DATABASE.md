# Banco de Dados

O sistema utiliza **Microsoft SQL Server** com o banco de dados `dbMarket`, adotando a abordagem **Database-First**. O esquema é definido manualmente em [`database/schema.sql`](../database/schema.sql), populado inicialmente por [`database/insert.sql`](../database/insert.sql) e mapeado na aplicação por meio do `DbMarketContext` (Entity Framework Core).

---

## Diagrama Entidade-Relacionamento

![Diagrama do sistema](../database/diagram.png)

---

## Dicionário de Dados

### 1. `dbo.Users`

Armazena os usuários do sistema (funcionários, administradores e o proprietário) e seus níveis de permissão.

| Coluna | Tipo SQL | Tipo C# | Nulo | Padrão / Constraint | Descrição |
| :--- | :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | `int` | Não | `PK_Users`, `IDENTITY(1,1)` | Identificador único do usuário |
| `Name` | `VARCHAR(45)` | `string` | Não | — | Nome de exibição do usuário |
| `Login` | `VARCHAR(255)` | `string` | Não | `UQ_Users_Login` (`UNIQUE`) | Nome de usuário utilizado na autenticação |
| `PasswordHash` | `VARCHAR(60)` | `string` | Não | — | Hash BCrypt da senha (60 caracteres) |
| `IsActive` | `BIT` | `bool` | Não | `DF_Users_IsActive` (`1`) | Indica se o usuário pode acessar o sistema |
| `IsAdmin` | `BIT` | `bool` | Não | `DF_Users_IsAdmin` (`0`) | Define se possui permissões administrativas |
| `IsOwner` | `BIT` | `bool` | Não | `DF_Users_IsOwner` (`0`) | Identifica a conta protegida do proprietário |
| `CreatedAt` | `DATE` | `DateOnly` | Não | `DateTime.UtcNow` (C#) | Data de cadastro do usuário |
| `UpdatedAt` | `DATE` | `DateOnly` | Não | `DateTime.UtcNow` (C#) | Data da última atualização cadastral |

---

### 2. `dbo.Products`

Armazena o catálogo de produtos comercializados e seu saldo atual em estoque.

| Coluna | Tipo SQL | Tipo C# | Nulo | Padrão / Constraint | Descrição |
| :--- | :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | `int` | Não | `PK_Products`, `IDENTITY(1,1)` | Código identificador do produto |
| `Name` | `VARCHAR(45)` | `string` | Não | — | Nome comercial do produto |
| `Description` | `VARCHAR(500)` | `string?` | Sim | — | Descrição detalhada opcional |
| `Price` | `DECIMAL(18,2)` | `decimal` | Não | — | Preço unitário atual de venda |
| `StockQuantity` | `INT` | `int` | Não | — | Quantidade disponível em estoque |
| `LastRestockedAt` | `DATE` | `DateOnly` | Não | `DateTime.UtcNow` (C#) | Data da última reposição de estoque |
| `IsActive` | `BIT` | `bool` | Não | `DF_Products_IsActive` (`1`) | Indica se o produto está ativo para venda |

---

### 3. `dbo.Orders`

Registra o cabeçalho de cada venda finalizada no caixa.

| Coluna | Tipo SQL | Tipo C# | Nulo | Padrão / Constraint | Descrição |
| :--- | :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | `int` | Não | `PK_Orders`, `IDENTITY(1,1)` | Código único do pedido |
| `CreatedAt` | `DATETIME` | `DateTime` | Não | `DateTime.UtcNow` (C#) | Data e hora (UTC) da conclusão da venda |
| `AuthorizedById` | `INT` | `int` | Não | `FK_Orders_Users` → `Users(Id)` | Usuário autenticado que finalizou a venda |
| `TotalAmount` | `DECIMAL(18,2)` | `decimal` | Não | — | Valor total consolidado do pedido |

---

### 4. `dbo.OrderItems`

Tabela associativa entre `Orders` e `Products`, detalhando cada item vendido e preservando o preço praticado no momento da compra.

| Coluna | Tipo SQL | Tipo C# | Nulo | Padrão / Constraint | Descrição |
| :--- | :--- | :--- | :---: | :--- | :--- |
| `Id` | `INT` | `int` | Não | `PK_OrderItems`, `IDENTITY(1,1)` | Identificador único do item |
| `ProductId` | `INT` | `int` | Não | `FK_OrderItems_Products` → `Products(Id)` | Produto vendido |
| `OrderId` | `INT` | `int` | Não | `FK_OrderItems_Orders` → `Orders(Id)` | Pedido ao qual o item pertence |
| `Amount` | `INT` | `int` | Não | — | Quantidade vendida do produto |
| `UnitPrice` | `DECIMAL(18,2)` | `decimal` | Não | — | Snapshot do preço unitário no ato da venda |

**Índice único composto:**
- `UQ_OrderItems_Product_Order (ProductId, OrderId)`: impede que o mesmo produto seja inserido em linhas duplicadas dentro de um mesmo pedido.

---

## Relacionamentos e Integridade Referencial

- **`Users` (1) → `Orders` (N):** Um usuário pode autorizar vários pedidos; todo pedido exige um usuário responsável (`AuthorizedById`).
- **`Orders` (1) → `OrderItems` (N):** Um pedido possui um ou mais itens.
- **`Products` (1) → `OrderItems` (N):** Um produto pode aparecer em diversos pedidos ao longo do tempo.
- **Política de Exclusão:** Nenhuma chave estrangeira utiliza `ON DELETE CASCADE`. No `DbMarketContext`, todos os relacionamentos estão configurados com `DeleteBehavior.ClientSetNull`. Para preservar o histórico fiscal/comercial de pedidos, `Users` e `Products` utilizam **exclusão lógica (`IsActive = 0`)**.
- **Snapshot de Preço:** `OrderItems.UnitPrice` registra o valor do produto no instante da venda, garantindo que alterações futuras em `Products.Price` não distorçam o histórico de pedidos já realizados.

---

## Configuração e Carga Inicial

### Connection String

Configurada em `EstrelaMarket/EstrelaMarket/appsettings.json` sob a chave `Default`:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost\\SQLEXPRESS;Database=dbMarket;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Scripts de Inicialização

1. **`database/schema.sql`**: cria o banco `dbMarket` (se não existir) e todas as tabelas, chaves primárias, chaves estrangeiras e índices únicos.
2. **`database/insert.sql`**: script idempotente que:
   - Cria ou atualiza a conta do proprietário (`Login`: `antonio`, senha inicial: `1234`, `IsAdmin = 1`, `IsOwner = 1`).
   - Insere **75 produtos iniciais** (mercearia, bebidas, laticínios, biscoitos, higiene, limpeza e enlatados) caso a tabela `Products` esteja vazia.