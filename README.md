# Gerenciamento de Sessões de Usuário - ASP.NET Core WebAPI

Este projeto implementa um sistema de gerenciamento de sessões de usuário para uma aplicação de comércio eletrônico, utilizando:
- **MongoDB** para persistência dos dados do perfil do usuário
- **Redis** para cache de sessões ativas
- **C# ASP.NET Core WebAPI** para performance e escalabilidade

## Funcionalidades
- Endpoint de login que:
  - Verifica dados do usuário no Redis
  - Busca no MongoDB se não estiver em cache
  - Armazena no Redis por 15 minutos
  - Retorna dados do usuário com baixa latência

## Como rodar o projeto
1. Instale o .NET 8 SDK
2. Configure as strings de conexão do MongoDB e Redis em `appsettings.json`
3. Execute:
   ```cmd
   dotnet restore
   dotnet build
   dotnet run
   ```
4. Acesse a API em `http://localhost:5000/swagger`

## Estrutura sugerida
- Models/Usuario.cs
- Services/UsuarioService.cs
- Controllers/AuthController.cs

## Observações
- Siga boas práticas de tratamento de exceções e uso assíncrono.
- O projeto já está pronto para customização conforme sua necessidade.
