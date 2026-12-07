# Teknisk plan – Installer Support

## 1. Arkitektur

Applikationen kommer att byggas med React som frontend och C# med .NET 10 Web API som backend.

Frontend ansvarar för användargränssnittet och kommunicerar med backend genom API-anrop. Backend hanterar affärslogik, validering och behörigheter.

Entity Framework Core används för att kommunicera med databasen. Inloggning hanteras med ASP.NET Core Identity och JWT.

GitHub Actions används för att automatiskt bygga och testa applikationen vid kodändringar.

Docker och Docker Compose används för att köra applikationen i containrar. GitHub Actions används även för automatisk driftsättning av applikationen.

### Arkitekturskiss

```mermaid
flowchart TD
    A[React] --> B[Web API]
    B --> C[Affärslogik]
    C --> D[Entity Framework Core]
    D --> E[Databas]
```
## 2. Datamodell

![ER-diagram](er-diagram.png)