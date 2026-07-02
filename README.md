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

**Vantagem principal**

Cada feature é **autossuficiente e isolada** — você modifica `CreateActivity` sem tocar em nada de `GetActivity` ou `Workouts`.
