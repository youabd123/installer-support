# Installer Support

Installer Support är en fullstackapplikation baserad på ett fiktivt
kundcase från Plejd. Elektriker rapporterar problem på sina
installationer, supportpersonal hanterar ärendena och
kvalitetsavdelningen ser vilka produkter som ger flest problem.

Projektet är ett utbildningsprojekt och använder endast fiktiva uppgifter.

## Testa appen

**Publik app:** https://installer-support.onrender.com

Appen ligger på Renders gratisnivå och somnar när ingen använder den.
Den första laddningen kan därför ta upp till en minut.

### Testkonton

Alla konton har samma lösenord: `Aa1!fa1b4f119615`

| Roll | E-post |
|---|---|
| Elektriker (Elinstallation AB) | elektriker@example.com |
| Elektriker (Nordic El AB) | elektriker2@example.com |
| Support | support@example.com |
| Support (för överlämning) | support2@example.com |
| Kvalitet | kvalitet@example.com |

Den andra elektrikern tillhör en annan firma och kan användas för att
se att man bara når sin egen firmas ärenden.

## Syfte

Syftet är att underlätta hanteringen av supportärenden, minska antalet
återbesök och hjälpa kvalitetsavdelningen att identifiera återkommande
produktproblem.

## Användarroller

- **Elektriker** skapar och följer sina egna ärenden och kan återöppna
  avslutade ärenden.
- **Supportpersonal** hanterar ärendekön, kommenterar, avslutar och
  lämnar över ärenden.
- **Kvalitetsavdelning** ser statistik över produkter med återkommande
  problem.

## Tekniker

- C# och .NET 10 Web API
- React (Vite)
- Entity Framework Core med PostgreSQL
- ASP.NET Core Identity och JWT
- Docker och Docker Compose
- GitHub Actions (CI och automatisk driftsättning, CD)
- Driftsatt på Render

## Köra lokalt

Kräver Docker Desktop.

1. Kopiera `.env.example` till `.env` och fyll i värdena
   (`DB_PASSWORD`, `JWT_KEY` på minst 32 tecken och `SEED_PASSWORD`).
   Filen `.env` committas aldrig.
2. Starta allt från repots rotmapp:

   ```
   docker compose up --build -d
   ```

3. Öppna http://localhost:8080 och logga in med testkontona ovan.
   Lokalt är lösenordet det värde du satte som `SEED_PASSWORD`.

Kör testerna från mappen `backend`:

```
dotnet test
```

## Dokumentation

- [01 – Företaget](docs/01-foretaget.md)
- [02 – Kundfrågor](docs/02-kundfragor.md)
- [03 – Use cases](docs/03-use-cases.md)
- [04 – User stories](docs/04-user-stories.md)
- [05 – Design](docs/05-design/)
- [06 – Teknisk plan](docs/06-teknisk-plan.md)
- [Säkerhetsgenomgång](docs/sakerhet.md)
- [Reflektion](docs/reflektion.md)
- [AI-logg](docs/ai-logg.md)
- [GitHub Project](https://github.com/users/youabd123/projects/3)
- Skärmbilder av projektplaneringen: [Del A](docs/board/) och [Del B](docs/board/del-b/)
- - [Demovideo]
(https://docs.google.com/videos/d/1GYo5vn7q1iEeqaLVWp1yuOJYkrP_9ZJY6asokOHzRik/play?usp=sharing)

## Klickbar prototyp

Prototypen är skapad i Figma och visar arbetsflödet för elektriker och
supportpersonal.

[Testa prototypen i Figma](https://www.figma.com/proto/MlsRSLbF1cnwbdDOfhzhBF/Installer-Support?node-id=2-2&starting-point-node-id=2%3A2)

## Mätvärden

Jag har mätt de två mätvärdena från [teknisk plan](docs/06-teknisk-plan.md) i den driftsatta appen den 21 december 2026. Datan är påhittad demodata.

| Mätvärde | Resultat | Så mättes det |
|----------|----------|---------------|
| 1. Antal undvikna återbesök | **2** | Supportvyn visar "Undvikna återbesök: 2", alltså avslutade ärenden med utfallet "Löst på distans". |
| 2. Andel ärenden med produkt kopplad | **5 av 8 (62,5 %)** | Kvalitetsavdelningens statistikvy visar 5 ärenden med produkt kopplad (DIM-01: 2, GW-01: 1, SEN-03: 1, SW-02: 1). Totalt finns 8 ärenden, 5 hos Elinstallation AB och 3 hos Nordic El AB. |

Siffrorna visar att båda mätvärdena går att läsa av direkt i appen. Tre av åtta ärenden saknar en kopplad produkt, och just de kan Kvalitetsavdelningen inte använda för att hitta mönster. Med riktig data skulle jag följa mätvärdena över tid i stället för vid ett enstaka tillfälle.
