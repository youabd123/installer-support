# AI-logg – Installer Support

## Hur jag har använt AI

Jag har använt AI som ett stöd under hela arbetet med Installer Support, mest som bollplank och för att komma vidare när jag fastnat. Det gäller dokumentationen, kravanalysen, designen, den tekniska planen och själva utvecklingen. Arbetet har hela tiden utgått från uppgiftens instruktioner, kundens svar och lärarens feedback, och jag ansvarar själv för innehållet. Jag kan förklara det jag lämnar in och varför jag har gjort de val som finns i projektet.

## Del A

Jag valde själv Plejd som företag och avgränsade projektet till supportärenden för installatörer. Jag arbetade med kundfrågorna för att förstå kundens behov bättre, och jag bestämde prioriteringarna och vad som skulle ingå i första versionen. Jag satte upp epics, issues och projekttavlan i GitHub och gick igenom dokumentationen, prototypen och arbetsflödena. Jag exporterade själv designbilderna och ordnade dokumentationen.

AI hjälpte mig att bolla kundfrågorna och formulera dem, att strukturera use cases och user stories med acceptanskriterier, och att komma på säkerhetskrav till missbruksberättelserna. Jag fick också stöd med den tekniska planen (arkitektur, datamodell och API-endpoints) och med att skapa vyerna i prototypen.

Efter lärarens feedback gick jag tillbaka till kundens svar och jämförde dem med dokumenten och prototypen. Då ändrade jag att produktvalet togs bort från elektrikerns formulär, eftersom det är supporten som ska peka ut produkten. Formuläret fick i stället en symtomlista, fritext, starttid och uppgift om slutkunden är påverkad. Jag förtydligade supportens statusflöde och vilka utfall man kan välja när ett ärende avslutas, lät supportöversikten visa det äldsta öppna ärendet först, lade till en user story för antal undvikna återbesök och kompletterade prototypen med en vy för kvalitetsavdelningen. Jag förtydligade också vad kvalitetsavdelningen får se och anpassade installationsuppgifterna i den tekniska planen och datamodellen. AI hjälpte mig att skriva om dokumenten efter ändringarna, och jag uppdaterade issues i GitHub.

## Del B

Under Del B pratade jag först igenom vad som återstod med AI och lade en plan, som jag stämde av mot kraven i uppgiften så att inget skulle glömmas. Sedan fick jag hjälp med koden: att byta databas till PostgreSQL, lägga in demodata och skriva sju nya integrationstester för utlåsning, överlämning och återöppning. Jag körde testerna själv och såg att alla 22 gick igenom, och jag kan förklara vad varje test visar.

Driftsättningen var det jag behövde mest hjälp med. Jag fick instruktioner för Docker, Render och GitHub Actions och gjorde stegen själv. När något inte fungerade felsökte jag med hjälp av AI tills det gick igenom.

Säkerhetstesterna med curl körde jag själv mot den driftsatta appen och skrev ner resultatet. Jag hittade också ett paket med en känd sårbarhet och uppdaterade det. Mätvärdena mätte jag själv i appen. README, tekniska planen, säkerhetsgenomgången och reflektionen fick jag hjälp att finslipa, och jag justerade utkasten så att de stämmer med hur jag arbetade.

Det första ER-diagrammet var en bild som inte gick att redigera och inte stämde med koden, så jag ersatte det med ett nytt som jag kontrollerade mot entiteterna. Jag bytte också mätvärde 2 när jag såg att jag inte kunde mäta handläggningstid, och jag rättade uppgifter i den tekniska planen som inte stämde med appen.

## Reflektion

AI har varit ett bra stöd och hjälpt mig att få mer struktur i arbetet. Jag har samtidigt märkt att förslagen inte alltid stämmer med kundens krav eller uppgiften. Därför har jag gått tillbaka till underlaget, granskat förslagen och ändrat där det behövdes. Jag försöker hålla lösningen på en nivå som jag själv kan förstå och förklara, utan onödiga funktioner.