# NEXT ACTIONS

## Fita 2 (en curs)

1. **Integració real amb model local (Ollama) — pendent d'autorització:**
   - Consultar especificacions de hardware (amb autorització de l'usuari) per recomanar un model local lleuger.
   - Instal·lar Ollama i verificar un model local.
   - Connectar el flux de `Discovery` / `Director Agent` amb inferència local real (`/api/chat` o `/api/generate`).
2. **Revisió de seguretat:**
   - Revisar i integrar progressivament les 5 skills de seguretat quan l'usuari en faciliti l'accés.
3. **Migracions EF Core:**
   - Substituir `EnsureCreatedAsync()` per EF Core Migrations formals.
