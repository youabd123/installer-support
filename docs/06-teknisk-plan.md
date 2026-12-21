# Teknisk plan – Installer Support

## 1. Arkitektur

Applikationen är byggd med React som frontend och C# med .NET 10 Web API som backend. Backend är uppdelad i lager: API (controllers), Application (DTO:er och interfaces), Domain (entiteter) och Infrastructure (databas, Identity och tjänster).

Frontend ansvarar för användargränssnittet och kommunicerar med backend genom API-anrop. Backend hanterar affärslogik, validering och behörigheter.

Entity Framework Core används för att kommunicera med databasen, som är PostgreSQL. Inloggning hanteras med ASP.NET Core Identity och JWT.

GitHub Actions används för att automatiskt bygga och testa applikationen vid kodändringar.

Docker används för att paketera applikationen i en enda container där API:et även serverar den byggda React-appen. Docker Compose används vid lokal körning. Applikationen är driftsatt på Render, och GitHub Actions kör tester och deployar automatiskt efter merge till main (CD).

### Arkitekturskiss

```mermaid
flowchart TD
    A[React] --> B[Web API]
    B --> C[Affärslogik]
    C --> D[Entity Framework Core]
    D --> E[PostgreSQL]
```

## 2. Datamodell

```mermaid
erDiagram
    COMPANY ||--o{ USER : "har anställda"
    COMPANY ||--o{ INSTALLATION : "äger"
    INSTALLATION ||--o{ INSTALLATIONPRODUCT : "innehåller"
    PRODUCT ||--o{ INSTALLATIONPRODUCT : "ingår i"
    INSTALLATION ||--o{ SUPPORTCASE : "har"
    INSTALLATIONPRODUCT |o--o{ SUPPORTCASE : "gäller"
    USER ||--o{ SUPPORTCASE : "skapar"
    USER |o--o{ SUPPORTCASE : "hanterar"
    SUPPORTCASE ||--o{ COMMENT : "har"
    USER ||--o{ COMMENT : "skriver"
    APPLICATIONUSER ||--|| USER : "inloggning"

    COMPANY {
        int CompanyId PK
        string Name
    }
    USER {
        int UserId PK
        int CompanyId FK "nullable"
        string FullName
        string Email
        string Role "Elektriker, Support, Kvalitet"
    }
    APPLICATIONUSER {
        int Id PK
        int UserId FK
        string Email
    }
    INSTALLATION {
        int InstallationId PK
        int CompanyId FK
        string Alias
        string ReferenceNumber
        string BuildingType
        decimal Area
        datetime InstallDate
    }
    PRODUCT {
        int ProductId PK
        string Name
        string Model
        string FirmwareVersion
        bool UnderInvestigation
    }
    INSTALLATIONPRODUCT {
        int InstallationProductId PK
        int InstallationId FK
        int ProductId FK
    }
    SUPPORTCASE {
        int SupportCaseId PK
        int CreatedByUserId FK
        int AssignedToUserId FK "nullable"
        int InstallationId FK
        int InstallationProductId FK "nullable"
        string Title
        string Description
        string Symptom
        datetime ProblemStartedAt
        bool CustomerAffected
        string Status "Ny, Hanteras, Väntar på elektriker, Avslutad"
        string Outcome "nullable"
        string Solution "nullable"
        bool ReopenRequest
        datetime CreatedAt
        datetime ClosedAt "nullable"
    }
    COMMENT {
        int CommentId PK
        int SupportCaseId FK
        int UserId FK
        string Message
        datetime CreatedAt
    }
```

Diagrammet är ritat med Mermaid utifrån entiteterna i Domain-projektet. Inloggning hanteras av ASP.NET Core Identity (tabellen ApplicationUser), som kopplas till User via UserId. SupportCase har två kopplingar till User: CreatedByUserId (elektrikern som skapade ärendet) och AssignedToUserId (supportpersonen som har ärendet). Rollerna i databasen heter Elektriker, Support och Kvalitet.

Varje installation innehåller följande uppgifter:

- Alias
- Referensnummer
- Byggnadstyp
- Yta (m²)

Installationen är kopplad till ett installationsföretag och kan innehålla flera produkter.

Elektrikern väljer installationen när ett ärende skapas. Supporten kopplar produkten till ärendet när felet har identifierats.

## 3. API-endpoints

| Metod | Endpoint | Funktion | Behörighet |
|---|---|---|---|
| POST | /api/auth/login | Logga in | Alla |
| GET | /api/installations | Visa företagets installationer | Elektriker |
| GET | /api/cases | Visa ärenden | Elektriker, Support |
| GET | /api/cases/{id} | Visa ett ärende | Elektriker, Support |
| POST | /api/cases | Skapa ett ärende | Elektriker |
| POST | /api/cases/{id}/comments | Lägga till kommentar | Elektriker |
| PATCH | /api/cases/{id}/status | Ändra status | Support |
| GET | /api/installations/{id}/products | Visa installationens produkter | Support |
| PATCH | /api/cases/{id}/product | Koppla produkt till ärende | Support |
| GET | /api/cases/support-colleagues | Visa supportmedarbetare | Support |
| PATCH | /api/cases/{id}/transfer?assignedToUserId={userId} | Överlämna ärende | Support |
| POST | /api/cases/{id}/close | Avsluta ärende med utfall | Support |
| POST | /api/cases/{id}/reopen-request | Begära återöppning | Elektriker |
| POST | /api/cases/{id}/reopen | Återöppna ärende | Support |
| GET | /api/statistics/products | Visa och filtrera produktstatistik | Kvalitetsavdelning |
| GET | /api/statistics/avoided-visits | Visa undvikna återbesök | Support |
| POST | /api/statistics/products/flag | Flagga produkt för utredning | Kvalitetsavdelning |

Elektriker får endast tillgång till det egna företagets ärenden och installationer. Supportpersonal får hantera ärenden från samtliga företag. Kvalitetsavdelningen får tillgång till produktstatistik.

Supportens ärendekö visar det äldsta öppna ärendet först.

Alla endpoints utom inloggning kräver autentisering.

## 4. Behörighetsmatris

| Funktion | Elektriker | Supportpersonal | Kvalitetsavdelning |
|---|---|---|---|
| Logga in | Ja | Ja | Ja |
| Visa installationer | Eget företag | Endast produkterna på en installation (vid produktkoppling) | Nej |
| Skapa supportärende | Ja | Nej | Nej |
| Visa ärenden | Eget företag | Alla | Nej |
| Lägga till kommentarer | Eget företags ärenden | Nej | Nej |
| Ändra ärendestatus | Nej | Ja | Nej |
| Koppla produkt till ärende | Nej | Ja | Nej |
| Överlämna ärende | Nej | Ja | Nej |
| Avsluta ärende | Nej | Ja | Nej |
| Begära återöppning | Eget företags ärenden | Nej | Nej |
| Återöppna ärende | Nej | Ja | Nej |
| Visa undvikna återbesök | Nej | Ja | Nej |
| Visa produktstatistik | Nej | Nej | Antal ärenden per produktmodell och firmware |
| Filtrera produktstatistik | Nej | Nej | Modell, firmware och tidsperiod |
| Visa produkter under utredning | Nej | Nej | Ja |
| Flagga produkt för utredning | Nej | Nej | Ja |
| Visa kund- och personuppgifter | Eget företag | Uppgifter som behövs för ärendehantering | Nej |

Behörigheter kontrolleras i backend med hjälp av ASP.NET Core Identity och JWT.

- 401: Användaren är inte autentiserad.
- 403: Användaren saknar rätt behörighet.
- 404: Ärendet finns inte eller tillhör ett annat företag än elektrikerns eget.

Kvalitetsavdelningen får endast se produktmodell, firmwareversion, antal ärenden per produktmodell och firmware samt vilka produkter som är under utredning.

Kvalitetsavdelningen får inte se personuppgifter, kunduppgifter eller enskilda supportärenden.

## 5. Mätvärden

### Mätvärde 1 – Antal undvikna återbesök

Antalet avslutade supportärenden med utfallet "Löst på distans".

Syftet är att visa hur många återbesök som har kunnat undvikas med hjälp av supporten. Värdet visas för Support i supportvyn.

### Mätvärde 2 – Andel ärenden med produkt kopplad

Andelen supportärenden där supporten har kopplat ärendet till en specifik produkt på installationen.

Syftet är att visa hur väl ärendena går att spåra till rätt produkt. Det är också det som gör att Kvalitetsavdelningen kan se mönster, till exempel vilken produkt eller firmwareversion som ger flest ärenden. Värdet beräknas som antal ärenden med produkt kopplad delat med totalt antal ärenden. Antalet ärenden med produkt kopplad läses av i Kvalitetsavdelningens statistikvy. Totalt antal ärenden räknas genom att lägga ihop de ärenden som elektrikerna hos de två företagen ser, eftersom supportkön bara visar öppna ärenden.

Båda mätvärdena beräknas med hjälp av informationen som sparas i databasen och testas med fiktiva ärenden. Resultaten redovisas i README när de har mätts.