# Arquitetura do Sistema

O **EstrelaMarket** é uma aplicação web monolítica construída com **ASP.NET Core MVC (.NET 8)**, organizada em camadas lógicas que separam apresentação, controle de fluxo, serviços de aplicação/consulta e persistência de dados.

---

## Visão Geral da Solução

A solução (`EstrelaMarket/EstrelaMarket.slnx`) é composta por três projetos e uma pasta dedicada ao banco de dados:

```text
fullstack-webapp-market-ASPNET/
├── database/
│   ├── schema.sql              # DDL de criação do banco dbMarket e tabelas
│   ├── insert.sql              # Seed do usuário proprietário e catálogo inicial
│   └── diagram.png             # Diagrama relacional do banco
├── docs/                       # Documentação técnica
├── PROJECT_BRIEF.md            # Levantamento de requisitos (relato do cliente)
├── README.md                   # Visão geral do repositório
└── EstrelaMarket/
    ├── EstrelaMarket/          # Aplicação web principal (ASP.NET Core MVC)
    │   ├── Controllers/
    │   │   ├── Extensions/     # Extensões de sessão (JSON)
    │   │   └── Services/       # Serviços de busca e hashing
    │   ├── Models/
    │   │   └── DTOs/           # Objetos de transferência e projeção de dados
    │   ├── Views/              # Páginas Razor e partials compartilhadas
    │   ├── wwwroot/            # Arquivos estáticos (CSS, JS, Bootstrap, jQuery)
    │   ├── Program.cs          # Composição de serviços e pipeline HTTP
    │   └── appsettings.json    # Configurações e connection string
    ├── EstrelaMarketTests/     # Projeto de testes automatizados (xUnit)
    └── Quick/                  # Utilitário console para geração de hashes BCrypt
```

---

### Responsabilidades por Pasta

| Camada / Diretório | Responsabilidade | Principais Componentes |
| :--- | :--- | :--- |
| **Controllers** | Receber requisições HTTP, validar entrada, aplicar autorização, coordenar regras e retornar Views ou redirecionamentos. | `AuthController`, `SaleController`, `ProductController`, `OrderController`, `UserController`, `ErrorController` |
| **Services** | Encapsular consultas reutilizáveis com busca/paginação e operações de criptografia de senhas. | `ProductService`, `OrderService`, `UserService`, `SearchQuery`, `ISearchService<T>`, `BCryptService`, `IHashService` |
| **Extensions** | Facilitar a serialização/desserialização de objetos complexos na `ISession`. | `SessionExtensions` (`SetObject<T>`, `GetObject<T>`) |
| **Models** | Representar entidades persistidas no banco, contexto do EF Core e ViewModels de telas. | `User`, `Product`, `Order`, `OrderItem`, `DbMarketContext`, `Pagination`, `PagedResult<T>`, `*ViewModel` |
| **Models/DTOs** | Desacoplar formulários e projeções das entidades de banco, concentrando validações via *Data Annotations*. | `LoginDTO`, `ProductDTO`, `ProductDetailsDTO`, `CartItemDTO`, `OrderDTO`, `RegisterUserDTO`, `EditUserDTO` |
| **Views** | Renderizar a interface HTML via Razor, reutilizando layout e paginação. | `_Layout.cshtml`, `_Pagination.cshtml`, `Error.cshtml` e views por módulo |
| **wwwroot/js** | Scripts de apoio no cliente, incluindo adaptação de validação numérica para o padrão brasileiro (`pt-BR`). | `brValidation.js`, `site.js` |

---

## Injeção de Dependência

Todos os serviços são registrados em `Program.cs` no contêiner nativo do ASP.NET Core:

| Registro | Implementação | Ciclo de Vida | Finalidade |
| :--- | :--- | :--- | :--- |
| `DbMarketContext` | SQL Server (`ConnectionStrings:Default`) | Scoped | Acesso a dados via Entity Framework Core |
| `IHashService` | `BCryptService` | Scoped | Geração e verificação de hash de senhas |
| `ISearchService<OrderDTO>` | `OrderService` | Scoped | Pesquisa e paginação de pedidos |
| `ISearchService<User>` | `UserService` | Scoped | Pesquisa e paginação de usuários |
| `ProductService` | `ProductService` (registro concreto) | Scoped | Pesquisa genérica de produtos com projeção customizada e filtro de ativos |

> **Por que `ProductService` não implementa `ISearchService<T>`?**  
> Diferente de pedidos e usuários, produtos precisam ser projetados em formatos distintos conforme o contexto (`ProductDetailsDTO` no catálogo e `CartItemDTO` no caixa) e filtrados dinamicamente por `onlyActive`. Por isso, `ProductService.CustomSearchAsync<T>` recebe uma `Expression<Func<Product, T>> selector` e o parâmetro `onlyActive`.

---

## Padrão Reutilizável de Pesquisa e Paginação

O projeto centraliza paginação e execução de consultas paginadas na classe estática `SearchQuery`:

- **Entrada:** `IQueryable<TEntity>`, expressão opcional de filtro (`Expression<Func<TEntity, bool>>?`), função de ordenação, expressão de projeção (`selector`), página (`page`) e tamanho da página (`pageSize`, padrão `20`).
- **Comportamento:**
  1. Aplica o filtro caso um termo de busca tenha sido informado.
  2. Conta o total de registros (`CountAsync`).
  3. Calcula `TotalPages = Math.Max(1, Ceiling(TotalCount / PageSize))` e limita a página solicitada com `Math.Clamp(page, 1, TotalPages)`.
  4. Executa ordenação, `Skip`/`Take` e projeção no banco de dados (com `AsNoTracking()` nos serviços).
  5. Retorna `PagedResult<TResult>(Items, Pagination)`.
- **Interface:** A partial view `Views/Shared/_Pagination.cshtml` consome `Pagination` e preserva o parâmetro `search` da query string ao navegar entre páginas.

---

## Pipeline de Requisições HTTP

A ordem dos middlewares configurados em `Program.cs` é:

1. **Tratamento de exceções e códigos de status:**
   - Em ambientes fora de `Development`: `UseExceptionHandler("/Error")`.
   - Para códigos HTTP de erro (400, 403, 404, 405, etc.): `UseStatusCodePagesWithReExecute("/Error/{0}")`, tratado por `ErrorController` e renderizado em `Views/Shared/Error.cshtml`.
2. **Localização (`pt-BR`):** `UseRequestLocalization` define cultura padrão e suportada como `pt-BR`, garantindo formatação monetária (`R$`) e parsing numérico brasileiro em conjunto com `wwwroot/js/brValidation.js`.
3. **Arquivos estáticos:** `UseStaticFiles()`.
4. **Roteamento:** `UseRouting()`.
5. **Autenticação e Autorização:** `UseAuthentication()` seguido de `UseAuthorization()` (baseado em cookies).
6. **Sessão:** `UseSession()` (armazenada em `DistributedMemoryCache`, timeout de 60 minutos, usada para o carrinho de vendas).
7. **Rota padrão MVC:** `{controller=Auth}/{action=Login}/{id?}`.

---

## Decisões Técnicas e Pontos de Atenção

- **Database-First:** O `DbMarketContext` mapeia diretamente o esquema criado por `database/schema.sql`, sem uso de EF Core Migrations.
- **Estado do Carrinho em Memória:** A sessão utiliza `AddDistributedMemoryCache()`. Em cenários com múltiplas instâncias (scale-out), seria necessário migrar para um provedor distribuído (como Redis ou SQL Server Cache).
- **Segurança em Formulários:** Todos os endpoints `POST` de alteração de estado aplicam `[ValidateAntiForgeryToken]`.
- **Testes:** A estrutura `EstrelaMarketTests` está preparada com xUnit para expansão de testes unitários e de integração.

---

## Referências Relacionadas

- [Banco de dados](./DATABASE.md)
- [Regras de negócio](./BLOGIC.md)
- [Autenticação e autorização](./AUTH.md)