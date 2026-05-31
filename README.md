# Sistema-de-Chamados
Sistema de Chamados desenvolvido em ASP.NET Core com Entity Framework Core e MySQL. A API permite cadastrar, listar, buscar, atualizar status e excluir chamados, com documentação e testes via Swagger.

# Sistema de Chamados

API para gerenciamento de chamados desenvolvida em ASP.NET Core, Entity Framework Core e MySQL.

## Funcionalidades

- Cadastrar chamados
- Listar chamados
- Buscar chamado por ID
- Atualizar status do chamado
- Excluir chamados
- Testar endpoints pelo Swagger

## Tecnologias utilizadas

- C#
- ASP.NET Core
- Entity Framework Core
- MySQL
- Swagger

## Como executar o projeto

1. Clone o repositório:

git clone https://github.com/gabriela774/Sistema-de-Chamados.git

2. Acesse a pasta do projeto:

cd Sistema-de-Chamados

3. Configure o banco de dados MySQL no arquivo appsettings.json:

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=helpdesk;User=root;Password=;"
}

4. Execute o projeto:

dotnet run

5. Acesse o Swagger no navegador:

http://localhost:5042/swagger

## Exemplo de chamado

{
  "titulo": "Computador nao liga",
  "descricao": "O computador do setor financeiro não está ligando desde hoje pela manhã.
  "prioridade": 2
}

## Prioridades

0 = Baixa
1 = Media
2 = Alta
3 = Critica

## Status

0 = Aberto
1 = EmAndamento
2 = Resolvido
3 = Fechado
