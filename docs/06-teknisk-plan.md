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
| POST | /api/cases/{id}/comments | Lägga till kommentar | Elektriker, Support |
| PATCH | /api/cases/{id}/status | Ändra status | Support |
| GET | /api/installations/{id}/products | Visa installationens produkter | Support |
| PATCH | /api/cases/{id}/product | Koppla produkt till ärende | Support |
| GET | /api/users/support | Visa supportmedarbetare | Support |
| PATCH | /api/cases/{id}/assignee | Överlämna ärende | Support |
| POST | /api/cases/{id}/close | Avsluta ärende med utfall | Support |
| POST | /api/cases/{id}/reopen-request | Begära återöppning | Elektriker |
| POST | /api/cases/{id}/reopen | Återöppna ärende | Support |
| GET | /api/statistics/products | Visa och filtrera produktstatistik | Kvalitetsavdelning |
| GET | /api/statistics/avoided-visits | Visa undvikna återbesök | Support |
| PATCH | /api/products/{id}/investigation | Flagga produkt för utredning | Kvalitetsavdelning |

Elektriker får endast tillgång till det egna företagets ärenden och installationer. Supportpersonal får hantera ärenden från samtliga företag. Kvalitetsavdelningen får tillgång till produktstatistik.

Supportens ärendekö visar det äldsta öppna ärendet först.

Alla endpoints utom inloggning kräver autentisering.

## 4. Behörighetsmatris

| Funktion | Elektriker | Supportpersonal | Kvalitetsavdelning |
|---|---|---|---|
| Logga in | Ja | Ja | Ja |
| Visa installationer | Eget företag | Alla | Nej |
| Skapa supportärende | Ja | Nej | Nej |
| Visa ärenden | Eget företag | Alla | Nej |
| Lägga till kommentarer | Eget företags ärenden | Ja | Nej |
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

Syftet är att visa hur många återbesök som har kunnat undvikas med hjälp av supporten.

### Mätvärde 2 – Genomsnittlig handläggningstid

Den genomsnittliga tiden från att ett supportärende skapas tills det avslutas.

Syftet är att följa upp hur effektivt supporten hanterar inkommande ärenden.

Båda mätvärdena ska beräknas med hjälp av informationen som sparas i databasen och testas med fiktiva ärenden.