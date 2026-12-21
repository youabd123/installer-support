# Reflektion

## Mina viktigaste designbeslut

**Lager med tydliga ansvar.** Backend är uppdelad i API, Application, Domain och Infrastructure, och beroenden pekar inåt mot domänen. DTO:erna ligger i Application, eftersom tjänsternas gränssnitt använder dem. Det gör att controllers och databaskod kan ändras utan att affärslogiken berörs.

**Rollerna kontrolleras på servern.** Elektriker, Support och Kvalitet har olika behörigheter enligt behörighetsmatrisen, och det är API:et som nekar, inte frontenden. Ett ärende som tillhör en annan firma ger 404 i stället för 403, så att appen inte avslöjar att ärendet finns. Det är bevisat både med automatiska tester och med curl mot den driftsatta appen (se [säkerhetsgenomgången](sakerhet.md)).

**Utlåsning av konton.** Jag tog tak för inloggningsförsök från övningen vi gjorde i vecka 4. Efter fem felaktiga försök låses kontot i 15 minuter. Jag valde det i stället för refresh tokens eftersom det var enkel och något jag gjort inann, och jag testade det både med ett integrationstest och med curl mot den driftsatta appen.

**En container och driftsättning från GitHub Actions.** Frontenden byggs in i samma Docker-image som API:et, så det finns bara en sak att driftsätta. Efter grön CI anropar en deploy-hook Render, och det är testerna som avgör om något släpps.

## Vad kundsvaren ändrade

- Elektrikern väljer **installation**, inte produkt. Supporten kopplar produkten senare, så ett ärende kan skapas utan att elektrikern vet vad som är fel, och produkten kopplas på ärendet i efterhand.
- Elektriker ser **företagets** ärenden, inte bara sina egna. Därför är datan avgränsad per företag och inte per användare.
- Elektrikern **kompletterar med kommentarer** och kan inte ändra den ursprungliga beskrivningen.
- Ett avslutat ärende kan **återöppnas inom 30 dagar**, vilket kräver att systemet sparar när ärendet avslutades.
- Supporten anger ett **utfall** när ett ärende avslutas. "Löst på distans" räknas som ett undvikt återbesök, och det blev mitt första mätvärde.
- Kvalitetsavdelningen får **bara statistik** per produktmodell och firmware, inga personuppgifter, och kan flagga en produkt som under utredning.

## Avvägningar jag gjorde

- **Gratisnivå på Render.** Det kostar ingenting, men appen somnar och första anropet tar ungefär 50 sekunder, och databasen upphör efter 30 dagar. För en kursuppgift med påhittad data accepterade jag det. Men i framtiden med något seriöst projekt ska man betala.
- **Från SQL Server till PostgreSQL.** Jag bytte databas för att kunna driftsätta gratis, vilket krävde nya migreringar.
- **Enkel frontend utan router.** Det gick snabbt att bygga, men det saknas länkar till enskilda ärenden och några filer, till exempel `SupportQueue.jsx` och `SupportCaseService`, är större än jag vill ha. 
- **Mätvärde 2 byttes** från genomsnittlig handläggningstid till andel ärenden med produkt kopplad, eftersom jag inte hade tid att bygga stödet för handläggningstid. Det nya går att mäta med data som redan finns.
- **CD kom sent.** Jag byggde först appen och satte upp automatisk driftsättning efteråt. Nästa gång sätter jag upp driftsättningen i början, så att jag hittar problem i produktionsmiljön tidigare. Det var mycket att hålla koll på i den här inlämningen, så jag kom på det först ganska sent.

## Vad jag skulle göra i nästa version

1. Dela upp stora filer i mindre tjänster och komponenter.
2. Lägga till en router i frontenden så att varje ärende får en egen länk.
3. Bygga mätvärdet handläggningstid på riktigt, och följa mätvärdena över tid.
4. Använda refresh tokens som roteras, och begränsa antalet anrop per användare.
5. Byta till betald hosting med säkerhetskopior av databasen.
6. Lägga till sidindelning i ärendelistorna när antalet ärenden växer.