# Säkerhetsgenomgång

Jag har testat den driftsatta appen (https://installer-support.onrender.com) med curl, direkt mot API:et. Frontenden döljer knappar som en roll inte ska använda, men det är servern som måste neka. Därför testar jag utan frontenden. Allt testades den 21 december 2026 med påhittad testdata. Lösenordet i exemplen är testlösenordet från README, och jag skriver det som `<testlösenord>`.

## Sammanfattning

| Nr | Försök | Förväntat | Resultat |
|----|--------|-----------|----------|
| 1 | Anrop utan token | 401 | 401 Unauthorized |
| 2 | Elektriker försöker läsa Kvalitetsavdelningens statistik | 403 | 403 Forbidden |
| 3 | Elektriker från en annan firma läser ett ärende | 404 | 404 Not Found |
| 4 | Inloggning efter fem felaktiga försök | 401 | 401 Unauthorized |

## 1. Anrop utan inloggning

```powershell
curl.exe -i https://installer-support.onrender.com/api/cases
```

Svar: `HTTP/1.1 401 Unauthorized`, med rubriken `www-authenticate: Bearer`.

Det här visar att ärendelistan inte går att läsa utan giltig token. Alla endpoints utom inloggningen kräver att man är autentiserad.

## 2. Fel roll

Jag loggade in som `elektriker@example.com` och sparade token i en variabel. Sedan försökte jag nå statistiken som bara Kvalitetsavdelningen får se.

```powershell
$token = (Invoke-RestMethod -Method Post -Uri https://installer-support.onrender.com/api/auth/login -ContentType "application/json" -Body '{"email":"elektriker@example.com","password":"<testlösenord>"}').token
curl.exe -i -H "Authorization: Bearer $token" https://installer-support.onrender.com/api/statistics/products
```

Svar: `HTTP/1.1 403 Forbidden`.

Användaren är inloggad men rollen Elektriker saknar behörighet. Rollen kontrolleras på servern, så det spelar ingen roll att frontenden inte visar vyn.

## 3. Ett ärende som tillhör en annan firma

Ärende 2 tillhör Elinstallation AB. Jag kontrollerade först att rätt elektriker ser det, och försökte sedan öppna det som elektriker hos Nordic El AB.

```powershell
curl.exe -s -o NUL -w "%{http_code}" -H "Authorization: Bearer $token" https://installer-support.onrender.com/api/cases/2
curl.exe -i -H "Authorization: Bearer $token2" https://installer-support.onrender.com/api/cases/2
```

Svar: den första gav `200`, den andra `HTTP/1.1 404 Not Found` med texten "Ärendet hittades inte."

Appen svarar som om ärendet inte finns. Då avslöjas inte att ärendet existerar hos en annan firma, och varje firma ser bara sin egen data.

## 4. Utlåsning efter felaktiga inloggningar

Jag använde kontot `support2@example.com`. Först kontrollerade jag att lösenordet var rätt. Sedan gjorde jag fem inloggningar med fel lösenord, och till sist en med rätt lösenord.

```powershell
1..5 | ForEach-Object { try { Invoke-RestMethod -Method Post -Uri https://installer-support.onrender.com/api/auth/login -ContentType "application/json" -Body '{"email":"support2@example.com","password":"FelLosenord1!"}' | Out-Null } catch { $_.Exception.Response.StatusCode.value__ } }
```

Svar: `401` fem gånger. Försöket efter det, med rätt lösenord, gav också `401`.

Kontot låses efter fem felaktiga försök i 15 minuter. Det gör att någon som gissar lösenord inte kan fortsätta gissa. Samma beteende testas automatiskt i `LockoutTests` (integrationstest).

## Vad jag hittade och lagade

**Sårbart paket.** Jag körde `dotnet list package --vulnerable --include-transitive` och fann att paketet `Microsoft.Bcl.Cryptography` 10.0.2, som projektet fick indirekt, har en känd sårbarhet med hög allvarlighetsgrad (GHSA-jhxf-6qff-p2jg). Jag lade till en direkt referens till version 11.0.1 i Infrastructure-projektet. Efter åtgärden visar kontrollen inga sårbara paket i något projekt, och alla 22 tester passerar (issue #58).

## Begränsningar

Genomgången täcker fyra fall och är ingen fullständig säkerhetsgranskning. Jag har inte testat till exempel begränsning av antal anrop eller skydd mot att tokens stjäls. Render-databasen och appen använder bara påhittad data.