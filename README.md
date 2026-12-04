# Virtual Software Company Platform

Plataforma local-first per gestionar projectes, tasques, agents i proveïdors d'IA locals amb un Dashboard senzill i persistència d'estat.

## Stack inicial (MVP — Fita 1)

- **.NET 10** (ASP.NET Core + Blazor Web App)
- **Entity Framework Core + SQLite** (base de dades local en un sol fitxer)
- **xUnit** per a proves automàtiques

## Estructura del repositori

```text
c:\SoftwareFactoryJoewing\
├── docs\                         # Estat actual, decisions, següents passos i handoff
├── src\
│   └── VirtualSoftwareCompany.App\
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

## Documentació de continuïtat

- [Estat actual](docs/CURRENT-STATE.md)
- [Següents accions](docs/NEXT-ACTIONS.md)
- [Registre de decisions](docs/DECISIONS.md)
- [Handoff de sessió](docs/HANDOFF.md)
