# Vertical Slice Architecture 
Essa é a arquitetura **Vertical Slice Architecture** (Arquitetura de Fatia Vertical), combinada com padrões do **CQRS** (Command Query Responsibility Segregation).

<img width="720" height="897" alt="FB_IMG_1723233650909" src="https://github.com/user-attachments/assets/8ce99ce8-7f5b-45a9-a2a5-78fd348ba9c4" />

Por que Vertical Slice? A organização não é por camada técnica (Controllers, Services, Repositories...), mas sim **por feature/funcionalidade**. Cada "fatia" contém tudo que aquela operação precisa:

```
Features/
  Activities/
    GetActivity/
      ActivityResponse.cs
      GetActivityEndpoint.cs
      GetActivityQuery.cs
      GetActivityQueryHandler.cs
    CreateActivity/
      CreateActivity.Command.cs
      CreateActivity.Endpoint.cs
      CreateActivity.Handler.cs
      CreateActivity.Validator.cs
```

Por que CQRS? Dentro de cada slice, há separação explícita entre:

- **Query** → operação de leitura (`GetActivityQuery`, `GetActivityQueryHandler`)
- **Command** → operação de escrita (`CreateActivity.Command`, `CreateActivity.Handler`)
- **Validator** → validação da entrada (`CreateActivity.Validator`)
- **Endpoint** → exposição HTTP (`CreateActivity.Endpoint`)

Isso sugere o uso de **MediatR** como mediador, padrão comum em projetos .NET com essa arquitetura.

**Estrutura geral do projeto** É uma **Web API em .NET** (`Program.cs`, `appsettings.json`), com:

- `Database/Entities` — modelos de domínio (`Activity.cs`, `Workout.cs`)
- `Features` — lógica organizada por feature
- `Middleware` — middlewares customizados

> [!Important]
> **Vantagem principal**: Cada feature é **autossuficiente e isolada** — você modifica `CreateActivity` sem tocar em nada de `GetActivity` ou `Workouts`.

O Projeto completo seguindo fielmente a estrutura da imagem. Agora vou gerar todos os arquivos:26 arquivos, tudo certo. Agora vou zipar e disponibilizar:Projeto completo! Aqui está o que foi gerado — **26 arquivos** seguindo fielmente a estrutura da imagem:

**Para rodar localmente:**

```bash
cd RunTracker.API
dotnet restore
dotnet run
```

Acesse: `http://localhost:5000/swagger`

**O que foi implementado:**

| Slice | Arquivos |
|---|---|
| `GetActivity` | Query, QueryHandler, Response, Endpoint |
| `CreateActivity` | Command, Handler, Validator, Endpoint |
| `GetWorkout` | Query, QueryHandler, Response, Endpoint |
| `CreateWorkout` | Command, Handler, Validator, Endpoint |

**Decisões técnicas:**
- **Carter** para os endpoints (Minimal API por módulo, sem Controllers)
- **MediatR** como mediador entre endpoint e handler
- **FluentValidation** com validação inline no endpoint antes de despachar o comando
- **Mapster** para mapeamento automático Command → Entity e Entity → Response
- **SQLite** com `EnsureCreated` no startup — sem necessidade de rodar migrations manualmente
- **ExceptionHandlingMiddleware** centraliza todos os erros com resposta JSON padronizada
