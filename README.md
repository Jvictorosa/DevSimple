# DevSimple API 🚀

API RESTful para gerenciamento de projetos e tarefas de desenvolvedores, desenvolvida com ASP.NET Core 8 e Entity Framework Core.

## 📋 Sobre o Projeto

O DevSimple é uma API que permite:
- 👤 Cadastro e autenticação de usuários (developers)
- 📁 Criação e gerenciamento de projetos
- ✅ Criação e acompanhamento de tarefas
- 🔐 Autenticação via JWT

## 🛠️ Tecnologias Utilizadas

- [ASP.NET Core 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Entity Framework Core 8](https://docs.microsoft.com/en-us/ef/core/)
- [SQL Server](https://www.microsoft.com/pt-br/sql-server)
- [JWT Bearer Authentication](https://jwt.io/)
- [Swagger UI](https://swagger.io/)

## 📚 Endpoints

### Autenticação
| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/api/Auth/register` | Registrar novo usuário |
| POST | `/api/Auth/login` | Login e geração de token |
| GET  | `/api/Auth/me` | Dados do usuário logado |

### Desenvolvedores
| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/Developers` | Lista todos os desenvolvedores |
| GET | `/api/Developers/{id}` | Busca desenvolvedor por ID |
| PUT | `/api/Developers/{id}` | Atualiza dados do desenvolvedor |

### Projetos
| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/api/Projects` | Cria um novo projeto |
| GET  | `/api/Projects` | Lista todos os projetos |
| GET  | `/api/Projects/{id}` | Busca projeto por ID |
| PUT  | `/api/Projects/{id}` | Atualiza um projeto |

### Tarefas
| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/api/Tasks` | Cria uma nova tarefa |
| GET  | `/api/Tasks` | Lista todas as tarefas |
| GET  | `/api/Tasks/{id}` | Busca tarefa por ID |
| PUT  | `/api/Tasks/{id}/status` | Atualiza status da tarefa |

## 🚀 Como Executar

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/pt-br/sql-server) (ou SQL Server LocalDB)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (opcional)

### Passo a Passo

1. Clone o repositório
```bash
git clone https://github.com/seu-usuario/DevSimple.git
cd DevSimple
```

2. Configure a string de conexão no `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DevSimpleDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "JwtSettings": {
    "SecretKey": "minha-chave-super-segura-com-32-caracteres!!"
  }
}
```

3. Execute as migrations
```bash
dotnet ef database update
```

4. Execute o projeto
```bash
dotnet run
```

5. Acesse o Swagger
```
https://localhost:5001/swagger
```

## 📦 Estrutura do Projeto

```
DevSimple/
├── Controllers/     # Controladores da API
├── DTOs/            # Objetos de transferência de dados
├── Models/          # Entidades do banco de dados
├── Data/            # DbContext e configurações
├── Repositories/    # Camada de acesso a dados
├── Services/        # Lógica de negócio (autenticação)
└── Migrations/      # Migrations do Entity Framework
```

## 🔒 Autenticação

A API utiliza JWT (JSON Web Tokens) para autenticação. Para acessar endpoints protegidos:

1. Faça login em `POST /api/Auth/login` com email e senha
2. Copie o token retornado
3. Clique em **"Authorize"** no Swagger e insira: `Bearer {seu-token}`

## 📝 Exemplos de Uso

### Registro de usuário
```json
POST /api/Auth/register
{
  "name": "João Silva",
  "email": "joao@email.com",
  "password": "123456",
  "phone": "11999999999"
}
```

### Criação de projeto
```json
POST /api/Projects
{
  "name": "Meu Projeto",
  "description": "Descrição do projeto",
  "startDate": "2024-01-01T00:00:00Z",
  "endDate": "2024-12-31T00:00:00Z"
}
```

### Criação de tarefa
```json
POST /api/Tasks
{
  "title": "Minha Tarefa",
  "description": "Descrição da tarefa",
  "priority": "High",
  "dueDate": "2024-03-01T00:00:00Z",
  "projectId": 1,
  "assignedToId": 1
}
```

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## 📧 Contato

João Victor Rosa - [@_jvictorosa](https://www.instagram.com/_jvictorosa) - Email: jvictorosa6@gmail.com

Link do projeto: (https://github.com/Jvictorosa/DevSimple)