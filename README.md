# EstrelaMarket

Sistema de gerenciamento de mercado desenvolvido com **ASP.NET Core MVC**, voltado ao controle de produtos, estoque, vendas e pedidos.

O projeto busca simular operações comuns de um estabelecimento comercial, oferecendo funcionalidades de gerenciamento de catálogo, controle de estoque e registro de vendas, com autenticação e controle de acesso por níveis de autorização.

## Funcionalidades

### Autenticação e autorização
- Autenticação de usuários.
- Controle de acesso por níveis de permissão.
- Gerenciamento de sessão.
- Proteção de rotas e operações administrativas.

### Produtos
- Cadastro e edição de produtos.
- Consulta de detalhes.
- Pesquisa e paginação.
- Ativação e desativação de produtos.
- Acompanhamento de estoque e quantidade de vendas.

### Vendas
- Pesquisa de produtos para venda.
- Adição e remoção de itens do carrinho.
- Atualização de quantidades.
- Validação de disponibilidade em estoque.
- Finalização de vendas.
- Cálculo automático do valor total.

### Pedidos
- Registro de pedidos realizados.
- Histórico de vendas.
- Consulta de detalhes dos pedidos.
- Identificação do usuário responsável pela autorização da venda.

## Tecnologias utilizadas

- C#
- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server
- Razor
- Bootstrap
- BCrypt.Net

## Arquitetura

A aplicação utiliza uma organização baseada no padrão MVC, com separação das responsabilidades entre Controllers, Services, Models e Views.

- **Controllers:** recebem as requisições, coordenam as operações e retornam as respostas.
- **Services:** concentram funcionalidades reutilizáveis e regras específicas de processamento.
- **Models:** representam as entidades e estruturas utilizadas pela aplicação.
- **DTOs:** controlam a transferência e projeção de dados.
- **Views:** apresentam as interfaces utilizando Razor.

A aplicação também utiliza serviços de pesquisa reutilizáveis, com suporte a filtros, ordenação e paginação.

## Modelo de dados

As principais entidades do sistema são:

- **User:** representa os usuários e seus níveis de autorização.
- **Product:** representa os produtos comercializados.
- **Order:** representa um pedido realizado.
- **OrderItem:** representa os produtos e quantidades associados a um pedido.

## Como executar

### Pré-requisitos

- .NET 8 SDK
- SQL Server
- Visual Studio ou outra IDE compatível com .NET

### Configuração

1. Clone o repositório.
2. Abra a solução no Visual Studio.
3. Configure a connection string do SQL Server utilizando a configuração `Default`.
4. Verifique se o banco de dados e as tabelas necessárias estão disponíveis.
5. Execute a aplicação.

### Executando pelo terminal

Entre na pasta do projeto ASP.NET Core:

```bash
cd EstrelaMarket/EstrelaMarket
```

Execute:

```bash
dotnet restore
dotnet run
```

## Documentação

A documentação técnica detalhada está disponível na pasta [`docs`](./docs/):

- [Arquitetura](./docs/ARCHITETURE.md)
- [Banco de dados](./docs/DATABASE.md)
- [Regras de negócio](./docs/BLOGIC.md)
- [Autenticação e autorização](./docs/AUTH.md)
- [Módulo de produtos](./docs/modules/PRODUCTS.md)
- [Módulo de vendas](./docs/modules/SALES.md)
- [Módulo de pedidos](./docs/modules/ORDERS.md)
- [Módulo de usuários](./docs/modules/USERS.md)

## Autor

**Miguel Lima**

- GitHub: [@mglima1279](https://github.com/mglima1279)