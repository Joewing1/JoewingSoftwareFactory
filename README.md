# Virtual Software Company Platform

Plataforma local-first per gestionar projectes, tasques, agents i proveïdors d'IA locals amb un Dashboard senzill i persistència d'estat.

## Funcionalitats actuals (Fita 1 — MVP completat)

- **Dashboard (`/`):** resum de projectes, tasques pendents/en curs, agents actius, estat d'Ollama local i feed d'activitat recent.
- **Projectes i tasques (`/projects`):** creació i consulta de projectes, canvi d'estat, gestió de tasques amb prioritat, assignació d'agents i historial d'activitat per projecte.
- **Agents i IA (`/agents`):** catàleg inicial d'agents (amb 5 perfils precarregats), alta de nous agents, activació/desactivació i comprovació passiva de connexió amb Ollama (`http://localhost:11434`).
- **Guia d'ús (`/guide`) i toasts contextuals:** explicació de cada apartat i ajuda breu ampliable (`SectionInfoToast`) integrada a cada pantalla.
- **Persistència local:** SQLite amb EF Core (`data/vsc.db`, creat automàticament en arrencar).

## Stack tecnològic

- **.NET 10** (ASP.NET Core + Blazor Web App, interactivitat Server)
- **Entity Framework Core + SQLite**
- **xUnit** per a proves automàtiques

## Estructura del repositori

```text
c:\SoftwareFactoryJoewing\
├── docs\                         # Estat actual, decisions, següents passos i handoff
├── src\
│   └── VirtualSoftwareCompany.App\
│       ├── Components\           # Layout i pàgines Blazor (Dashboard, Projectes, Agents)
│       ├── Domain\               # Project, ProjectTask, ActivityLogEntry, AgentDefinition
│       ├── Persistence\          # AppDbContext, ProjectService, TaskService, ActivityLogService, AgentService
│       └── Providers\            # ILocalModelClient, OllamaLocalModelClient
├── tests\
│   └── VirtualSoftwareCompany.Tests\
├── .gitignore
└── README.md
```

## Com executar en local

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/VirtualSoftwareCompany.App
```

Un cop arrencada, obre la URL local que mostri la consola (per exemple `https://localhost:xxxx` o `http://localhost:xxxx`).

> **Nota sobre la base de dades en desenvolupament:** durant l'MVP inicial s'utilitza `EnsureCreatedAsync()` sobre `src/VirtualSoftwareCompany.App/data/vsc.db`. Si actualitzes des d'una versió anterior amb canvis d'esquema, elimina `data/vsc.db` abans de tornar a arrencar l'aplicació.

## Documentació de continuïtat

- [Estat actual](docs/CURRENT-STATE.md)
- [Següents accions](docs/NEXT-ACTIONS.md)
- [Registre de decisions](docs/DECISIONS.md)
- [Handoff de sessió](docs/HANDOFF.md)
