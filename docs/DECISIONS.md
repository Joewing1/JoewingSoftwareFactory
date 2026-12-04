# DECISIONS LOG

## GLOBAL_PREFERENCES

- **GP-001 (2026-12-04):** Idioma de la documentació en català; identificadors tècnics i codi en anglès. **Estat:** Aprovada.
- **GP-002 (2026-12-04):** Preferència per eines gratuïtes, open source i execució local-first sense pagaments ni fallbacks automàtics de pagament. **Estat:** Aprovada (via bootstrap).

## PROJECT_DECISIONS

- **PD-001 (2026-12-04):** **Stack tecnològic inicial: .NET 10 (ASP.NET Core + Blazor Web App) + EF Core + SQLite.**
  - *Context:* Cal un MVP senzill, modular i mantenible per a un sol usuari en local, amb opció futura de Docker o migració de BD.
  - *Alternatives considerades:* Backend .NET + React/Vite separat; SQL Server Express.
  - *Justificació:* Un sol procés desplegable en .NET 10 (SDK `10.0.402` disponible), zero instal·lació de BD amb SQLite, i portabilitat futura cap a Docker/PostgreSQL/SQL Server gràcies a EF Core.
  - *Conseqüències:* Tota la UI i el backend inicial viuen a `VirtualSoftwareCompany.App`.
  - *Estat:* Aprovada per l'usuari.

- **PD-002 (2026-12-04):** **Control de versions local amb còpia remota a GitHub privat.**
  - *Context:* L'usuari vol fer còpia directa a GitHub quan creï el repositori.
  - *Estat:* Aprovada (pendent de rebre la URL del remot `origin`).

- **PD-003 (2026-12-04):** **Abast de la Fita 1 (MVP):** `US-01` a `US-05` (projectes, tasques, historial, estructura d'agents, contracte base Ollama i dashboard senzill), ajornant execució real d'agents, Director Agent complet i integracions externes.
  - *Estat:* Aprovada per l'usuari.
