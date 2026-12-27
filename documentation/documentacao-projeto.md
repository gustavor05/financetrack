
# Documentação Técnica — FinanceTrack

## 1. Identificação do projeto

- Projeto: FinanceTrack
- Versão: 1.0
- Autor: Gustavo Ramos
- Categoria: Desenvolvimento Web e Análise de Dados
- Arquitetura: MVC
- Banco de dados: Microsoft SQL Server

## 2. Objetivo

Desenvolver uma aplicação web capaz de centralizar movimentações financeiras e transformar dados transacionais em informações relevantes para acompanhamento e análise financeira.

## 3. Requisitos funcionais

| Código | Requisito |
|---|---|
| RF01 | Cadastrar categorias financeiras |
| RF02 | Editar categorias |
| RF03 | Excluir categorias não vinculadas |
| RF04 | Cadastrar receitas e despesas |
| RF05 | Editar movimentações financeiras |
| RF06 | Excluir movimentações financeiras |
| RF07 | Filtrar movimentações |
| RF08 | Apresentar indicadores financeiros |
| RF09 | Apresentar gráficos de evolução mensal |
| RF10 | Apresentar distribuição por categoria |
| RF11 | Consultar indicadores por ano |
| RF12 | Exibir últimas movimentações |

## 4. Requisitos não funcionais

- Interface responsiva.
- Organização do código utilizando MVC.
- Persistência em banco de dados relacional.
- Validação de entradas.
- Integridade referencial.
- Configuração local separada do código público.
- Interface com identidade visual padronizada.

## 5. Regras de negócio

- Toda transação deve possuir uma categoria.
- O valor de uma transação deve ser superior a zero.
- As categorias devem ser classificadas como Receita ou Despesa.
- Não são permitidas categorias duplicadas com o mesmo nome e tipo.
- Categorias vinculadas a transações não podem ser excluídas.
- O tipo de uma categoria vinculada não pode ser alterado.
- O saldo financeiro é calculado pela diferença entre receitas e despesas.
- A taxa de economia é calculada quando existem receitas no período.

## 6. Indicadores financeiros

### Total de receitas

Somatório dos valores das transações classificadas como Receita.

### Total de despesas

Somatório dos valores das transações classificadas como Despesa.

### Saldo financeiro

Saldo = Total de receitas - Total de despesas

### Taxa de economia

Taxa de economia = (Saldo / Total de receitas) x 100

Quando não existem receitas, o indicador é apresentado como indefinido.

### Participação por categoria

Participação = (Total da categoria / Total do tipo) x 100

## 7. Banco de dados

O banco FinanceTrackDB possui duas tabelas principais.

### Categorias

| Campo | Tipo | Restrição |
|---|---|---|
| CategoriaID | INT | Primary Key |
| Nome | VARCHAR(100) | NOT NULL |
| Tipo | VARCHAR(10) | Receita ou Despesa |

### Transacoes

| Campo | Tipo | Restrição |
|---|---|---|
| TransacaoID | INT | Primary Key |
| Descricao | VARCHAR(200) | NOT NULL |
| Valor | DECIMAL(12,2) | Maior que zero |
| DataTransacao | DATE | NOT NULL |
| CategoriaID | INT | Foreign Key |

## 8. Processamento dos dados

O fluxo de processamento consiste em:

1. Cadastro das movimentações pela interface.
2. Validação dos dados recebidos.
3. Persistência utilizando Entity Framework Core.
4. Consulta dos registros armazenados no SQL Server.
5. Agrupamento e agregação dos valores.
6. Cálculo dos indicadores financeiros.
7. Transferência dos resultados para as Views.
8. Renderização dos gráficos utilizando Chart.js.

## 9. Testes realizados

- Cadastro, edição e exclusão de categorias.
- Cadastro, edição e exclusão de transações.
- Validação de valores inválidos.
- Validação de campos obrigatórios.
- Validação de categorias duplicadas.
- Proteção de categorias vinculadas.
- Validação dos filtros.
- Comparação dos indicadores com consultas SQL.
- Consulta de períodos sem movimentações.
- Validação da interface responsiva.
- Compilação em modo Release.

Os testes foram realizados manualmente durante o desenvolvimento.

## 10. Limitações da versão atual

- Aplicação destinada à execução local.
- Ausência de autenticação e autorização de usuários.
- Ausência de integração bancária.
- Ausência de gerenciamento de múltiplas contas.
- Ausência de uma suíte de testes automatizados.

## 11. Melhorias futuras

- Autenticação de usuários.
- Controle de múltiplas contas.
- Planejamento de orçamento mensal.
- Metas financeiras.
- Exportação de relatórios.
- Importação de planilhas.
- Testes automatizados.
- Integração com ferramentas de Business Intelligence.

## 12. Conclusão

O FinanceTrack demonstra a aplicação prática de conhecimentos em desenvolvimento de software, modelagem relacional, processamento de dados e análise de indicadores financeiros.

A solução integra uma aplicação web com um banco de dados relacional, permitindo transformar movimentações financeiras em informações organizadas e visualizações analíticas.
