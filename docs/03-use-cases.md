# Use cases – Installer Support
## Use case-diagram

![Use case-diagram](use-case-diagram.png)
## UC-01 – Skapa supportärende

**Aktör:** Elektriker.

**Förvillkor:** Elektrikern är inloggad och tillhör ett installationsföretag.

**Huvudflöde:**

1. Elektrikern väljer att skapa ett nytt ärende.
2. Elektrikern väljer installation.
3. Elektrikern väljer symtom och beskriver problemet i fritext.
4. Elektrikern anger när problemet började och om slutkunden är påverkad.
5. Elektrikern skickar in ärendet.
6. Systemet sparar ärendet med status Ny.

**Alternativa flöden:**

- Elektrikern avbryter innan ärendet skickas in.

**Felflöden:**

- Om obligatoriska uppgifter saknas visas ett felmeddelande.
- Om elektrikern försöker välja ett annat företags installation nekas åtkomst.

## UC-02 – Följa upp och komplettera ärende

**Aktör:** Elektriker.

**Förvillkor:** Elektrikern är inloggad och det finns ett ärende som tillhör installationsföretaget.

**Huvudflöde:**

1. Elektrikern öppnar företagets supportärenden.
2. Elektrikern väljer ett ärende.
3. Systemet visar ärendets information, status och kommentarer.
4. Elektrikern skriver en kommentar med kompletterande information.
5. Kommentaren sparas utan att den ursprungliga beskrivningen ändras.

**Alternativa flöden:**

- Elektrikern läser ärendet utan att skriva en kommentar.
- Om samma problem återkommer inom 30 dagar kan elektrikern begära återöppning.
- Om mer än 30 dagar har gått eller det gäller ett annat problem skapas ett nytt ärende.

**Felflöden:**

- Elektrikern nekas åtkomst till andra företags ärenden.
- Elektrikern nekas att ändra den ursprungliga beskrivningen.

## UC-03 – Hantera och avsluta ärende

**Aktör:** Supportpersonal.

**Förvillkor:** Supportmedarbetaren är inloggad och det finns ett supportärende.

**Huvudflöde:**

1. Supportmedarbetaren öppnar ärendet.
2. Status ändras till Hanteras.
3. Supportmedarbetaren granskar informationen och felsöker problemet.
4. Supportmedarbetaren identifierar och kopplar berörd produkt till ärendet.
5. Lösningen dokumenteras.
6. Supportmedarbetaren väljer ett utfall: Löst på distans, Återbesök behövs eller Produktbyte.
7. Ärendet får status Avslutad.
8. Om utfallet är Löst på distans räknas det som ett undviket återbesök.

**Alternativa flöden:**

- Om mer information behövs ändras status till Väntar på elektriker.
- Ärendet överlämnas till en annan supportmedarbetare.
- Supporten återöppnar ett ärende efter en giltig begäran från elektrikern.

**Felflöden:**

- Ärendet kan inte avslutas utan ett valt utfall.
- Användare utan supportbehörighet nekas att ändra status.

## UC-04 – Följa upp produktproblem

**Aktör:** Kvalitetsavdelningen.

**Förvillkor:** Användaren är inloggad och har behörighet till kvalitetsuppföljningen.

**Huvudflöde:**

1. Användaren öppnar statistikvyn.
2. Systemet visar antal ärenden per produktmodell och firmware.
3. Användaren filtrerar statistiken efter modell, firmware eller tidsperiod.
4. Användaren granskar resultatet för att identifiera återkommande produktproblem.

**Alternativa flöden:**

- Användaren granskar statistiken utan filtrering.
- Användaren flaggar en produkt som Under utredning.

**Felflöden:**

- Om inga ärenden matchar filtreringen visas ett meddelande.
- Användare utan rätt behörighet nekas åtkomst.
