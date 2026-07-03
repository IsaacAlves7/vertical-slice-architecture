# RunTracker API

API REST para rastreamento de atividades físicas construída com **.NET 8**, **Vertical Slice Architecture** e **CQRS**.

## Stack

| Biblioteca | Função |
|---|---|
| **Carter** | Módulos de endpoints (Minimal API) |
| **MediatR** | Mediador para CQRS |
| **FluentValidation** | Validação de comandos |
| **Mapster** | Mapeamento de objetos |
| **EF Core + SQLite** | Banco de dados |
| **Swagger** | Documentação da API |

## Como rodar

```bash
# Entrar na pasta do projeto
cd RunTracker.API

# Restaurar pacotes
dotnet restore

# Rodar
dotnet run
```

Acesse: `http://localhost:5000/swagger`

## Endpoints

### Activities
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/activities | Lista todas as atividades |
| GET | /api/activities/{id} | Busca atividade por Id |
| POST | /api/activities | Cria uma atividade |

### Workouts
| Método | Rota | Descrição |
|---|---|---|
| GET | /api/workouts | Lista todos os workouts |
| GET | /api/workouts/{id} | Busca workout por Id |
| POST | /api/workouts | Cria um workout |

## Exemplo de uso

### Criar Workout
```json
POST /api/workouts
{
  "title": "Treino Matinal",
  "description": "Corrida leve pela manhã"
}
```

### Criar Activity
```json
POST /api/activities
{
  "name": "Corrida no parque",
  "type": "Run",
  "distanceKm": 5.2,
  "duration": "00:32:00",
  "date": "2024-07-15T07:00:00Z",
  "notes": "Ritmo moderado",
  "workoutId": "<guid-do-workout>"
}
```

## Estrutura do projeto

```
RunTracker.API/
├── Database/
│   ├── Entities/
│   │   ├── Activity.cs
│   │   └── Workout.cs
│   └── AppDbContext.cs
├── Features/
│   ├── Activities/
│   │   ├── GetActivity/
│   │   │   ├── ActivityResponse.cs
│   │   │   ├── GetActivityEndpoint.cs
│   │   │   ├── GetActivityQuery.cs
│   │   │   └── GetActivityQueryHandler.cs
│   │   └── CreateActivity/
│   │       ├── CreateActivity.Command.cs
│   │       ├── CreateActivity.Endpoint.cs
│   │       ├── CreateActivity.Handler.cs
│   │       └── CreateActivity.Validator.cs
│   └── Workouts/
│       ├── GetWorkout/
│       │   ├── WorkoutResponse.cs
│       │   ├── GetWorkoutEndpoint.cs
│       │   ├── GetWorkoutQuery.cs
│       │   └── GetWorkoutQueryHandler.cs
│       └── CreateWorkout/
│           ├── CreateWorkout.Command.cs
│           ├── CreateWorkout.Endpoint.cs
│           ├── CreateWorkout.Handler.cs
│           └── CreateWorkout.Validator.cs
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── appsettings.json
├── appsettings.Development.json
└── Program.cs
```
