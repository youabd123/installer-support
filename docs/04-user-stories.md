# User stories – Installer Support

## Inledning

User stories beskriver vilka funktioner systemets användare behöver och varför de behöver dem. Berättelserna utgår från kundens svar och systemets tre användarroller: elektriker, supportpersonal och kvalitetsavdelningen.

Varje user story innehåller acceptanskriterier som beskriver när funktionen kan betraktas som färdig.

## Prioritering – MoSCoW

- Must: Funktioner som måste finnas i första versionen.
- Should: Viktiga funktioner som bör implementeras om tiden räcker.
- Could: Funktioner som tillför värde men inte är nödvändiga.
- Won't: Funktioner som inte ingår i denna version.

---

## Epic 1 – Elektrikerns ärendehantering

Syftet är att elektrikern enkelt ska kunna rapportera installationsproblem, följa sina ärenden och kommunicera med supporten.

### US-1.1 – Skapa supportärende

Som elektriker vill jag kunna skapa ett supportärende så att jag kan få hjälp med problem i en installation.

**Acceptanskriterier:**

- [ ] **Givet** att jag är inloggad, **när** jag väljer installation, symtom, beskrivning, när problemet började och om slutkunden är påverkad, samt skickar ärendet, **så** sparas ärendet med status Ny.
- [ ] **Givet** att obligatoriska uppgifter saknas, **när** jag försöker skapa ärendet, **så** visas ett felmeddelande.
- [ ] **Givet** att jag skapar ett ärende, **när** jag väljer installation, **så** visas endast installationer som tillhör mitt företag.

**Prioritet:** Must  
**Use case:** UC-01

### US-1.2 – Visa företagets ärenden

Som elektriker vill jag kunna se mitt företags supportärenden så att jag kan följa upp rapporterade problem.

**Acceptanskriterier:**

- [ ] **Givet** att jag är inloggad, **när** jag öppnar ärendelistan, **så** visas endast ärenden som tillhör mitt företag.
- [ ] **Givet** att jag väljer ett ärende, **när** detaljvyn öppnas, **så** visas ärendets information, status och kommentarer.
- [ ] **Givet** att företaget saknar ärenden, **när** listan öppnas, **så** visas ett meddelande om detta.

**Prioritet:** Must  
**Use case:** UC-02

### US-1.3 – Komplettera supportärende

Som elektriker vill jag kunna lägga till kommentarer i ett befintligt ärende så att supporten får ytterligare information.

**Acceptanskriterier:**

- [ ] **Givet** att jag har tillgång till ärendet, **när** jag skickar en kommentar, **så** sparas och visas kommentaren.
- [ ] **Givet** att jag kompletterar ett ärende, **när** kommentaren sparas, **så** förblir den ursprungliga beskrivningen oförändrad.
- [ ] **Givet** att kommentaren är tom, **när** jag försöker skicka den, **så** nekas registreringen.

**Prioritet:** Must  
**Use case:** UC-02

### US-1.4 – Begära återöppning av ärende

Som elektriker vill jag kunna begära att ett avslutat ärende öppnas igen så att jag kan få fortsatt hjälp om samma problem återkommer.

**Acceptanskriterier:**

- [ ] **Givet** att samma problem återkommer inom 30 dagar efter avslut, **när** jag begär återöppning, **så** registreras begäran.
- [ ] **Givet** att en giltig begäran finns, **när** supporten återöppnar ärendet, **så** ändras status till Hanteras.
- [ ] **Givet** att mer än 30 dagar har gått, **när** jag försöker återöppna ärendet, **så** nekas begäran och jag behöver skapa ett nytt ärende.

**Prioritet:** Should  
**Use case:** UC-02

---

## Epic 2 – Supportens ärendehantering

Syftet är att supportpersonalen ska kunna hantera inkommande ärenden, identifiera problem och dokumentera resultatet av supportarbetet.

### US-2.1 – Visa inkommande ärenden

Som supportmedarbetare vill jag kunna se inkommande supportärenden så att jag kan hjälpa elektriker med deras problem.

**Acceptanskriterier:**

- [ ] **Givet** att jag är inloggad som supportpersonal, **när** jag öppnar ärendelistan, **så** visas ärenden från installationsföretagen.
- [ ] **Givet** att det finns flera öppna ärenden, **när** jag öppnar ärendelistan, **så** visas det äldsta öppna ärendet först.
- [ ] **Givet** att jag väljer ett ärende, **när** detaljvyn öppnas, **så** visas installation, problembeskrivning, status och kommentarer.

**Prioritet:** Must  
**Use case:** UC-03

### US-2.2 – Ändra ärendestatus

Som supportmedarbetare vill jag kunna ändra status på ett ärende så att elektrikern kan följa hur arbetet utvecklas.

**Acceptanskriterier:**

- [ ] **Givet** att ett ärende har status Ny, **när** jag börjar arbeta med ärendet, **så** kan status ändras till Hanteras.
- [ ] **Givet** att ytterligare information behövs, **när** jag ändrar status, **så** kan ärendet markeras som Väntar på elektriker.
- [ ] **Givet** att status har ändrats, **när** elektrikern öppnar ärendet, **så** visas den aktuella statusen.

**Prioritet:** Must  
**Use case:** UC-03

### US-2.3 – Koppla produkt till ärende

Som supportmedarbetare vill jag kunna koppla en produkt till ett ärende så att återkommande produktproblem kan identifieras.

**Acceptanskriterier:**

- [ ] **Givet** att jag har identifierat vilken produkt som orsakar problemet, **när** jag väljer produkten från installationen, **så** kopplas den till ärendet.
- [ ] **Givet** att produkten inte tillhör den aktuella installationen, **när** jag försöker koppla den, **så** nekas ändringen.

**Prioritet:** Must  
**Use case:** UC-03

### US-2.4 – Överlämna supportärende

Som supportmedarbetare vill jag kunna överlämna ett pågående ärende till en kollega så att arbetet kan fortsätta vid behov.

**Acceptanskriterier:**

- [ ] **Givet** att ett ärende pågår, **när** jag väljer en annan supportmedarbetare, **så** ändras ansvarig för ärendet.
- [ ] **Givet** att ärendet överlämnas, **när** den nya ansvariga öppnar ärendet, **så** finns tidigare information och kommentarer kvar.

**Prioritet:** Should  
**Use case:** UC-03

### US-2.5 – Avsluta ärende med utfall

Som supportmedarbetare vill jag kunna avsluta ett ärende och registrera resultatet så att företaget kan följa upp hur många återbesök som har undvikits.

Följande utfall ska kunna registreras:

- Löst på distans.
- Återbesök behövs.
- Produktbyte.

**Acceptanskriterier:**

- [ ] **Givet** att ett ärende har hanterats, **när** jag dokumenterar lösningen och väljer ett utfall, **så** ändras status till Avslutad och avslutsdatum sparas.
- [ ] **Givet** att utfallet är Löst på distans, **när** ärendet avslutas, **så** räknas det som ett undviket återbesök.
- [ ] **Givet** att ett utfall saknas, **när** jag försöker avsluta ärendet, **så** nekas avslutet.

**Prioritet:** Must  
**Use case:** UC-03

### US-2.6 – Visa antal undvikna återbesök

Som supportmedarbetare vill jag kunna se antalet undvikna återbesök så att jag kan följa upp resultatet av supportens arbete.

**Acceptanskriterier:**

- [ ] **Givet** att det finns avslutade ärenden med utfallet Löst på distans, **när** jag öppnar supportöversikten, **så** visas antalet undvikna återbesök.
- [ ] **Givet** att ett ärende avslutas med utfallet Återbesök behövs eller Produktbyte, **när** antalet beräknas, **så** räknas inte ärendet som ett undviket återbesök.
- [ ] **Givet** att inga avslutade ärenden har utfallet Löst på distans, **när** supportöversikten öppnas, **så** visas antalet som 0.

**Prioritet:** Must  
**Use case:** UC-03

---

## Epic 3 – Kvalitetsuppföljning och statistik

Syftet är att kvalitetsavdelningen ska kunna identifiera återkommande problem med produkter och använda informationen för vidare utredning.

### US-3.1 – Visa produktstatistik

Som kvalitetsmedarbetare vill jag kunna se statistik över rapporterade produktproblem så att jag kan identifiera återkommande fel.

**Acceptanskriterier:**

- [ ] **Givet** att jag är inloggad som kvalitetsmedarbetare, **när** jag öppnar statistikvyn, **så** visas antal ärenden per produktmodell och firmwareversion.
- [ ] **Givet** att flera ärenden är kopplade till samma produktmodell och firmwareversion, **när** statistiken visas, **så** sammanställs dessa ärenden.
- [ ] **Givet** att statistik saknas, **när** vyn öppnas, **så** visas ett meddelande om detta.

**Prioritet:** Must  
**Use case:** UC-04

### US-3.2 – Filtrera produktstatistik

Som kvalitetsmedarbetare vill jag kunna filtrera produktstatistiken så att jag kan undersöka specifika problem.

**Acceptanskriterier:**

- [ ] **Givet** att statistik finns, **när** jag filtrerar på produktmodell, firmwareversion eller tidsperiod, **så** visas endast matchande resultat.
- [ ] **Givet** att inga resultat matchar filtreringen, **när** sökningen genomförs, **så** visas ett meddelande om detta.
- [ ] **Givet** att ett filter används, **när** jag återställer filtreringen, **så** visas all tillgänglig statistik igen.

**Prioritet:** Should  
**Use case:** UC-04

### US-3.3 – Flagga produkt för utredning

Som kvalitetsmedarbetare vill jag kunna flagga en produkt så att återkommande problem kan utredas vidare.

**Acceptanskriterier:**

- [ ] **Givet** att jag har identifierat en produkt med återkommande problem, **när** jag flaggar produkten, **så** markeras den som Under utredning.
- [ ] **Givet** att produkten har flaggats, **när** statistikvyn öppnas igen, **så** visas markeringen fortfarande.

**Prioritet:** Could  
**Use case:** UC-04

---

## Missbruksberättelser

Missbruksberättelser beskriver hur systemet kan missbrukas och vilka säkerhetsåtgärder som behövs för att förhindra obehörig åtkomst och ändring av information.

### MB-1 – Åtkomst till andra företags ärenden

Som obehörig elektriker vill jag kunna komma åt ett annat företags supportärenden så att jag kan läsa information som jag inte har rätt att se.

**Ska nekas:**

- [ ] **Givet** att jag är inloggad som elektriker, **när** jag försöker hämta ett ärende som tillhör ett annat företag, **så** svarar API:et med 404.
- [ ] **Givet** att jag försöker kommentera ett annat företags ärende, **när** anropet skickas, **så** nekas åtkomst och ingen kommentar sparas.

**Prioritet:** Must  
**Use case:** UC-02

### MB-2 – Obehörig ändring av ärendestatus

Som elektriker vill jag kunna ändra status på ett supportärende utan supportens godkännande så att jag kan påverka ärendets hantering.

**Ska nekas:**

- [ ] **Givet** att jag är inloggad som elektriker, **när** jag försöker anropa supportens endpoint för statusändring, **så** svarar API:et med 403.
- [ ] **Givet** att jag saknar behörighet, **när** ändringen nekas, **så** förblir ärendets status oförändrad.

**Prioritet:** Must  
**Use case:** UC-03

### MB-3 – Obehörig åtkomst till produktstatistik

Som elektriker vill jag kunna komma åt kvalitetsavdelningens produktstatistik så att jag kan läsa intern information som inte tillhör min användarroll.

**Ska nekas:**

- [ ] **Givet** att jag är inloggad som elektriker, **när** jag försöker hämta produktstatistik, **så** svarar API:et med 403.
- [ ] **Givet** att jag inte är inloggad, **när** jag försöker komma åt produktstatistiken, **så** svarar API:et med 401.

**Prioritet:** Must  
**Use case:** UC-04

---

## Sammanfattning av prioriteringar

| Prioritet | Antal user stories |
|---|---:|
| Must | 9 |
| Should | 3 |
| Could | 1 |
| Won't | 0 |
| Totalt | 13 |

Samtliga tre missbruksberättelser har prioriteten Must.

Funktioner som integration med verkliga Plejd-installationer, lagerhantering, betalningar och AI-baserad felsökning ingår inte i denna version.

Prioriteringen utgår från kundens önskemål om att elektrikern ska kunna rapportera problem och att supporten ska kunna hantera och avsluta ärenden med ett registrerat utfall.