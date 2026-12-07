# Kundfrågor – Plejd

**Projekt:** Installer Support  
**Kund:** Alex, chef för installatörssupport  
**Frågor ställda:** 2 december 2026  
**Svar mottagna:** 7 december 2026

## 1. Information vid rapportering

**Fråga:** Vilken information behöver elektrikern fylla i när ett nytt supportärende skapas?

**Svar:** Vilken installation, symtom (från en lista + fritext), när det började och om slutkunden är påverkad.

**Påverkan på lösningen:** Formuläret för nya supportärenden behöver innehålla dessa uppgifter.

## 2. Tillgång till ärenden

**Fråga:** Ska elektriker inom samma installationsföretag kunna se varandras ärenden eller endast sina egna?

**Svar:** Elektriker på samma installationsföretag ser företagets ärenden.

**Påverkan på lösningen:** Elektriker behöver kopplas till ett installationsföretag. De får se företagets ärenden men inte andra företags ärenden.

## 3. Installationer och produkter

**Fråga:** Hur ska ett ärende hanteras om installationen innehåller flera produkter och elektrikern inte vet vilken produkt som orsakar problemet?

**Svar:** Elektrikern väljer installationen, inte produkten. Supporten pekar ut vilken produkt det gäller när de hittat felet.

**Påverkan på lösningen:** Elektrikern behöver inte identifiera produkten när ärendet skapas. Supporten ska kunna koppla produkten till ärendet senare.

## 4. Överlämning av ärenden

**Fråga:** Ska supportpersonalen kunna överlämna ett pågående ärende till en annan supportmedarbetare?

**Svar:** Ja.

**Påverkan på lösningen:** Supporten behöver kunna ändra vem som ansvarar för ett ärende.

## 5. Komplettering av ärenden

**Fråga:** Ska elektrikern kunna komplettera ett ärende med information efter att det har skickats in?

**Svar:** Ja, med kommentarer. Den ursprungliga beskrivningen ändras inte.

**Påverkan på lösningen:** Ärenden behöver ha en kommentarsfunktion. Den ursprungliga beskrivningen ska inte kunna ändras av elektrikern.

## 6. Ärendestatus

**Fråga:** Vilka statusar behöver ett ärende ha, och vem ska kunna ändra dem?

**Svar:** Ny, Hanteras, Väntar på elektriker, Avslutad. Supporten ändrar status, elektrikern kan bara svara.

**Påverkan på lösningen:** Systemet ska ha fyra ärendestatusar. Endast supportpersonalen får ändra status.

## 7. Återöppning av ärenden

**Fråga:** Om ett problem återkommer efter att ett ärende har avslutats, ska elektrikern kunna öppna ärendet igen?

**Svar:** Ja, om det är samma problem inom 30 dagar. Annars ett nytt ärende.

**Påverkan på lösningen:** Systemet behöver spara när ett ärende avslutades och kontrollera att återöppning gäller samma problem inom 30 dagar.

## 8. Undvikna återbesök

**Fråga:** Vem avgör om ett återbesök har undvikits och hur ska detta registreras?

**Svar:** Supporten, när de avslutar: Löst på distans, Återbesök behövs eller Produktbyte. "Löst på distans" räknas som ett undvikt återbesök.

**Påverkan på lösningen:** Supporten ska registrera ett utfall när ett ärende avslutas. Ärenden med utfallet Löst på distans används för att mäta antalet undvikna återbesök.

## 9. Kvalitetsuppföljning

**Fråga:** Vilken information ska kvalitetsavdelningen kunna se, och vilka möjligheter till sökning och filtrering behöver de?

**Svar:** Antal ärenden per produktmodell och firmware. De filtrerar på modell, firmware och tidsperiod, och kan flagga en produkt "under utredning".

**Påverkan på lösningen:** Kvalitetsavdelningen behöver en statistikvy med filtrering på produktmodell, firmware och tidsperiod. Det ska även gå att flagga produkter som är under utredning.

## 10. Prioritering

**Fråga:** Vilka funktioner anser ni är viktigast att prioritera i den första versionen av systemet?

**Svar:** Att elektrikern kan rapportera och att supporten kan hantera och avsluta med ett utfall.

**Påverkan på lösningen:** Rapportering, ärendehantering och avslut med utfall prioriteras som Must-funktioner.

## Sammanfattning

Kundsvaren har förtydligat hur ärenden ska skapas, hanteras och avslutas. De har även klargjort vilka behörigheter användarna behöver och hur kvalitetsavdelningen ska följa upp produktproblem.

Den första versionen ska framför allt fokusera på elektrikerns rapportering och supportens ärendehantering.

Kundsvaren mottogs den 7 december, efter den ursprungliga inlämningsfristen för Del A.