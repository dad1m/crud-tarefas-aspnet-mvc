# CRUD de Tarefas para recrutamento

Aplicação web desenvolvida em ASP.NET MVC (.NET Framework) com Entity Framework,
implementando um CRUD completo de tarefas. Optei por usar C# e Entity Framework por ser um modelo que tenho mais 
familiaridade e já desenvolvi projetos outrora.

## Tecnologias utilizadas
- ASP.NET MVC 5
- .NET Framework 4.7.2
- Entity Framework 
- SQL Server LocalDB
- Razor Views

## Funcionalidades
- Cadastro de tarefas
- Listagem de tarefas
- Edição de tarefas
- Exclusão de tarefas
- Validação de dados
- Persistência em banco de dados via EF

## Estrutura
- Controllers: controle de fluxo da aplicação
- Models: entidades e DbContext
- Views: interface com o usuário (Razor)

## Como executar o projeto
1. Clone o repositório
2. Abra a solução no Visual Studio
3. Restaure pacotes NuGet
4. Abra o Package Manager Console
5. Rode `Update-Database`
6. Rode o projeto

## Observações
O projeto utiliza Entity Framework com migrations habilitadas
para criação automática do banco de dados.

