# NEXT ACTIONS

## Immediat (Fita 1 — MVP)

1. **`US-02` — Persistència SQLite i gestió de Projectes:**
   - Afegir paquets EF Core (`Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`).
   - Crear entitats `Project` i `AppDbContext`.
   - Implementar vistes bàsiques al Dashboard per crear, llistar i consultar projectes.
2. **`US-03` — Gestió de Tasques i Historial d'Activitat:**
   - Afegir `ProjectTask` i `ActivityLogEntry`.
   - Permetre crear tasques dins d'un projecte, canviar-ne l'estat i registrar l'activitat.
3. **`US-04` — Agents, connector base Ollama i Dashboard:**
   - Estructura inicial `AgentDefinition` i assignació a tasques.
   - Interfície `ILocalModelClient` preparada per a Ollama (comprovació passiva de disponibilitat).
4. **`US-05` — Proves i documentació final de Fita 1:**
   - Tests unitaris/integració per a projectes, tasques i persistència.

## Pendent de l'usuari

- Facilitar la URL del repositori privat de GitHub quan vulgui fer el primer `git push`.
- (Opcional / Fita 2) Facilitar la ruta de les 5 skills de seguretat i instal·lar Ollama si es vol provar inferència local real.
