
# FinanceTrack | Financial Analytics System

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=for-the-badge)

## Sobre o projeto

O FinanceTrack é uma aplicação web de controle e análise financeira desenvolvida com ASP.NET Core MVC e SQL Server.

O sistema permite gerenciar receitas, despesas e categorias financeiras, transformando registros transacionais em indicadores de desempenho e visualizações interativas.

O projeto foi desenvolvido com o objetivo de aplicar conhecimentos em desenvolvimento de software, modelagem de banco de dados, análise de dados e construção de dashboards.

## Dashboard financeiro

![Dashboard financeiro](images/dashboard.png)

## Funcionalidades

- Cadastro, edição e exclusão de receitas e despesas.
- Gerenciamento de categorias financeiras.
- Filtros por mês, ano, categoria e tipo de movimentação.
- Dashboard financeiro interativo.
- Análise da evolução financeira mensal.
- Distribuição de receitas e despesas por categoria.
- Cálculo automático do saldo financeiro.
- Cálculo da taxa de economia.
- Visualização das últimas movimentações.
- Validação de formulários e regras de negócio.
- Interface responsiva com tema escuro.

## Indicadores financeiros

| Indicador | Descrição |
|---|---|
| Total de receitas | Soma das entradas financeiras do período |
| Total de despesas | Soma das saídas financeiras do período |
| Saldo financeiro | Diferença entre receitas e despesas |
| Taxa de economia | Percentual da receita que permaneceu como saldo |
| Total de transações | Quantidade de movimentações registradas |
| Evolução mensal | Comparação entre receitas, despesas e saldo |

## Análise por categoria

![Análise por categoria](images/analise-categorias.png)

## Gerenciamento de transações

![Transações](images/transacoes.png)

## Gerenciamento de categorias

![Categorias](images/categorias.png)

## Cadastro de movimentações

![Nova transação](images/nova-transacao.png)

## Tecnologias utilizadas

### Back-end

- C#
- .NET 10
- ASP.NET Core MVC
- Entity Framework Core

### Banco de dados

- Microsoft SQL Server
- SQL
- Modelagem relacional
- Chaves primárias e estrangeiras
- Restrições de integridade

### Front-end

- HTML5
- CSS3
- JavaScript
- Bootstrap
- Razor Views
- Chart.js

### Ferramentas

- Visual Studio Code
- SQL Server Management Studio
- Git
- GitHub

## Arquitetura

O projeto utiliza o padrão MVC (Model-View-Controller), separando as responsabilidades de acesso aos dados, regras de negócio e apresentação.

```mermaid
flowchart TD
    A[Usuário] --> B[Interface Web]
    B --> C[Controllers]
    C --> D[Models e ViewModels]
    C --> E[Entity Framework Core]
    E --> F[(SQL Server)]
    C --> G[Razor Views]
    G --> H[Chart.js]
    H --> B
```

## Modelagem do banco de dados

```mermaid
erDiagram
    CATEGORIAS ||--o{ TRANSACOES : possui

    CATEGORIAS {
        int CategoriaID PK
        varchar Nome
        varchar Tipo
    }

    TRANSACOES {
        int TransacaoID PK
        varchar Descricao
        decimal Valor
        date DataTransacao
        int CategoriaID FK
    }
```

## Estrutura do projeto

```text
FinanceTrack/
├── Controllers/
├── Data/
├── Models/
├── Views/
├── wwwroot/
├── database/
├── documentation/
├── images/
├── appsettings.json
├── FinanceTrack.csproj
├── Program.cs
└── README.md
```

## Como executar o projeto

### Pré-requisitos

- .NET SDK 10
- Microsoft SQL Server
- SQL Server Management Studio ou ferramenta equivalente
- Git

### 1. Clonar o repositório

```bash
git clone https://github.com/gustavor05/financetrack.git
cd financetrack
```

### 2. Configurar o banco de dados

Execute os scripts disponíveis na pasta `database`, na seguinte ordem:

1. `01_create_database.sql`
2. `02_create_tables.sql`
3. `03_insert_demo_data.sql`

O terceiro script é opcional e disponibiliza dados fictícios para demonstração.

### 3. Configurar a conexão

Ajuste a connection string conforme sua instância do SQL Server.

Para utilizar uma configuração local no ambiente de desenvolvimento:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=FinanceTrackDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 4. Restaurar as dependências

```bash
dotnet restore
```

### 5. Executar a aplicação

```bash
dotnet run
```

Acesse o endereço informado no terminal.

## Competências demonstradas

- Desenvolvimento de aplicações web.
- Modelagem de bancos de dados relacionais.
- Consultas e agregações de dados.
- Construção de indicadores financeiros.
- Análise exploratória de dados.
- Desenvolvimento de dashboards.
- Integração entre aplicação e banco de dados.
- Validação e integridade de dados.
- Versionamento de código.
- Documentação técnica.

## Documentação técnica

A documentação detalhada está disponível em:

[Documentação do projeto](documentation/documentacao-projeto.md)

## Considerações

Este projeto possui finalidade educacional e profissional.

Os dados apresentados nas imagens de demonstração devem ser fictícios e não representam informações financeiras reais.

A versão atual foi desenvolvida para execução local e não possui autenticação de usuários ou integração com instituições financeiras.

## Autor

**Gustavo Ramos**

Desenvolvedor com foco em análise de dados, banco de dados, automação e desenvolvimento de soluções tecnológicas.

[GitHub](https://github.com/gustavor05)
