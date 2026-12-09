# VidensVejen

VidensVejen er vores eksamensprojekt på 3. semester. Løsningen er udviklet til interaktive udstillinger med fakta og quizzer. I adminfrontenden opretter og vedligeholder medarbejdere udstillinger og quizzer. På kiosken kan besøgende vælge en publiceret udstilling, læse om dens emner og spille de tilknyttede quizzer på dansk eller engelsk.

## Kom i gang

### Docker Compose

1. Sørg for, at Docker og Docker Compose kører, og at du har adgang til de containerimages fra GitHub Container Registry, som Compose-filen bruger.
2. Opret `.env` i repoets rod efter [miljøvariablerne nedenfor](#miljøvariabler-til-docker-compose). Udfyld adminvariablerne til login og SMTP-variablerne til registreringsmails.
3. Læg de certifikater og private nøgler, som frontendens Nginx-konfiguration læser, i mappen `certs/`. Compose monterer mappen i begge frontendcontainere.

   | Frontend | Certifikat | Privat nøgle |
   | --- | --- | --- |
   | Admin | `frontend_admin.crt` | `frontend_admin.key` |
   | Kiosk | `frontend_kiosk.crt` | `frontend_kiosk.key` |

4. Start løsningen fra repoets rod, og kontrollér containerstatus.

   ```bash
   docker compose config --quiet
   docker compose up -d
   docker compose ps
   ```

5. Åbn [adminfrontenden](https://localhost:8091/login) og [kioskfrontenden](https://localhost:8191/). Ved kørsel på en anden maskine skal du bruge dens værtsnavn.

AuthService, UserService, ExhibitionService, GameService, ImageService, StatisticsService og EmailService anvender deres manglende EF Core-migrationer ved opstart. Forbindelsen til hver SQL Server skal bruge en databasebruger med rettigheder til at anvende migrationerne.

Compose venter på, at hver SQL Server svarer på `SELECT 1`, før det tilhørende API starter. Hver Dapr-sidecar venter på, at dens eget API og Scheduler er `healthy`. For Kafka og Placement venter den på containerstart (`service_started`). Compose bygger Scheduler-imaget fra `Dockerfile.scheduler`, som tilføjer BusyBox til sundhedstjekket på `http://127.0.0.1:8080/healthz` inde i Scheduler-containeren. Sidecarerne forbinder til Scheduler via `scheduler:50007`.

Hvis en container står som `unhealthy` eller genstarter, kan du se dens seneste log med `docker compose logs --tail=100 <servicenavn>`. Frontendcontainerne har sundhedstjek over intern HTTP på port 80. YARP og API-containerne har sundhedstjek på `/health` på deres interne port 8080 i Compose-opsætningen.

### Lokal udvikling med Aspire

Brug .NET 10 SDK, Docker og Dapr CLI. Start AppHost fra repoets rod.

```bash
dotnet run --project VidensVejen/VidensVejen.AppHost --launch-profile https
```

Åbn [Aspire-dashboardet](https://localhost:17143) for at se API-adresser, status og logge. AppHost bruger [port 7237 til admin](https://localhost:7237) og [port 7296 til kiosken](https://localhost:7296).

`.env`-opsætningen ovenfor gælder Docker Compose. Brug lokal .NET-konfiguration til de værdier, API’erne og YARP skal bruge under Aspire. Brug samme JWT-nøgle, issuer og audience hos AuthService og de komponenter, der validerer tokenet. Konfigurér eventuelt `BootstrapAdmin:Email` og `BootstrapAdmin:Password` til AuthService. UserService skal have samme `BootstrapAdmin:Email` for at oprette adminprofilen.

AppHost starter også EmailService med sin egen SQL Server-database. Ved lokal udvikling konfigureres mailserveren på EmailService med `SMTP:Host`, `SMTP:Port`, `SMTP:MailFromName` og `SMTP:MailFromAddress`.

## Prøv løsningen

### Opret og publicér i adminfrontenden

1. Log ind med den konfigurerede adminmail og startadgangskode.
2. Åbn **Udstillinger** på `/exhibitions` og opret en kladde. Tilføj emner, og vælg skrifttype, maskot- og rammebillede samt farver til knapper og tekst. For faktaemner kan du vælge **Trin med detaljepanel**, **Kort med beskrivelse** eller **Store knapper** og forhåndsvise layoutet.
3. Åbn **Quizzer** på `/games` og opret en quiz til udstillingen. Tilføj spørgsmål, svarmuligheder og feedback. Vælg **Vertikalt**, **Horisontalt** eller **Spørgsmål og svar side om side**. I udstillingseditoren kan du markere et emne som **Er en quiz** og vælge eller oprette den tilknyttede quiz. Når du slår quizvalget til, ryddes emnets egne titler og beskrivelser. Kiosken bruger quizzens titel til knappen og viser den på emnets plads i udstillingen.
4. Brug **Vis kiosk-preview** i udstillingseditoren til at se udstillingen, som den vises på kiosken. Quiz-editorens preview viser, hvordan titel, instruktion og svarmulighederne til det første spørgsmål vises med det valgte layout.
5. Publicér quizzen og udstillingen. Fra udstillingsoversigten kan du senere oprette en revisionskladde og publicere ændringer på den oprindelige udstilling.

### Åbn udstillingen på kiosken

Åbn [kiosken i Docker](https://localhost:8191/) eller [kiosken i Aspire](https://localhost:7296/). Vælg en publiceret udstilling. Brug flagene øverst til højre til at skifte mellem dansk og engelsk. Åbn et faktaemne, eller spil en af de quizzer, der er knyttet til udstillingens emner. Kiosken viser feedback undervejs og dit resultat, når runden er færdig.

Quizresultatet viser din score. Kiosken henter også dagens gennemsnit, når StatisticsService har registrerede resultater for quizzen. Kaldet går via `GET /statistics-api/quizzes/{quizId}/average` i YARP. Statistikken opdateres asynkront, så den netop afsluttede runde kan mangle i det første svar.

### Inaktivitet på kiosken

Når en udstilling er valgt, viser kiosken **Er du der stadig?** efter 90 sekunder uden aktivitet. Tryk **Ja, fortsæt** inden for 10 sekunder for at blive på den aktuelle skærm. Hvis tiden udløber, går kiosken tilbage til den valgte udstillings forside. En eventuel igangværende quiz fjernes fra skærmen, og næste besøgende kan starte en ny runde.

### Afprøv quiz og statistik via API

Brug de enkelte API-adresser fra Aspire-dashboardet.

| Service | Handling | Endpoint |
| --- | --- | --- |
| GameService | Publicér en quizkladde | `POST /v1/games/quizzes?quizDraftId={id}` |
| GameService | Hent en publiceret quiz via dens ID | `GET /v1/games/quizzes/{id}` |
| GameService | Start en quizrunde med ID'et på den publicerede quiz | `POST /v1/games/sessions` |
| GameService | Besvar et spørgsmål med det returnerede sessions-ID | `POST /v1/games/sessions/{id}/answers` |
| GameService | Afslut runden og hent resultatet | `POST /v1/games/sessions/{id}/finish` |
| StatisticsService | Hent dagens gennemsnit for quizzen | `GET /v1/statistics/quizzes/{quizId}/average` |

## Arkitektur

### HTTP-kald i Docker Compose

```mermaid
flowchart TD
    front["Admin og kiosk (Blazor WebAssembly)"] -->|HTTPS| nginx["Nginx"]
    nginx -->|API-kald| yarp["YARP"]
    yarp -->|Videresender HTTP-kald| apis["Service-API'er"]
    apis --> db["SQL Server (separate databaser)"]
```

Nginx leverer frontendfilerne og videresender API-kald til YARP. YARP sender dem videre til AuthService, UserService, ExhibitionService, GameService, ImageService og StatisticsService.

### Integrationshændelser via Dapr og Kafka

Registreringsmailen viser, hvordan en hændelse går fra en afsenders Outbox via Kafka til en modtagers Inbox.

```mermaid
sequenceDiagram
    participant Auth as AuthService
    participant Pub as AuthServices Dapr-sidecar
    participant Kafka
    participant Sub as EmailServices Dapr-sidecar
    participant Email as EmailService

    Auth->>Pub: Publicerer user-registered fra Outbox
    Pub->>Kafka: Skriver hændelsen til topic
    Kafka-->>Sub: Sidecaren læser hændelsen fra topic
    Sub->>Email: POST /events/user-registered
    Email->>Email: Gemmer hændelsen i Inbox i EmailDb
```

Kafka er broker for Dapr pub/sub. Efter levering behandler EmailServices Inbox-worker hændelsen og sender registreringsmailen via SMTP med MailKit. I Compose matcher sidecarernes app-ID'er de service-ID'er, som API'erne bruger til direkte Dapr-servicekald, fx `exhibitionservice-api` og `imageservice-api`.

### Services

| Service | Ansvar |
| --- | --- |
| AuthService | Login, JWT, adgangskoder og permissions. |
| UserService | Brugerprofiler og brugeroplysninger. |
| ExhibitionService | Udstillinger, kladder, emner og temaer. |
| GameService | Quizkladder, publicerede quizzer og quizrunder. |
| ImageService | Upload, opslag og sletning af billeder. |
| StatisticsService | Quizresultater og dagens gennemsnit pr. quiz. |
| EmailService | Sender registreringsmails via SMTP og gemmer modtagne hændelser i sin Inbox i EmailDb. |

Admin og kiosk er Blazor WebAssembly-apps. De deler visningskomponenter fra `VidensVejen.KioskUiLib`, så forhåndsvisningen i admin bruger samme komponenter som kiosken.

AuthService og UserService bruger Outbox og Inbox til brugerhændelser. Outbox gemmer hændelsen sammen med databaseændringen, så den kan publiceres bagefter. Inbox registrerer event-ID’et, så samme hændelse kan genkendes ved genlevering. Når GameService afslutter en quizrunde, gemmer den en `GameCompletedIntegrationEvent` i sin Outbox. StatisticsService behandler hændelsen via sin Inbox. Gennemsnittet opdateres derfor asynkront. Ved sletning af en udstilling publicerer ExhibitionService `QuizDeletionIntegrationEvent` på `quiz-deletion`. GameService modtager hændelsen i sin Inbox og fjerner udstillingens quizzer.

## Permissions

AuthService udsteder et JWT med brugerens permissions som claims. Adminfrontenden bruger dem til at styre adgang til sider og til at vise de handlinger, brugeren har adgang til. Standardadminkontoen får alle de permissions, som er registreret i AuthService.

| Permission | Hvad bruges den til? |
| --- | --- |
| `User.Create` | Oprette en ny bruger fra brugeradministrationen. |
| `User.Read` | Se brugerlisten og åbne andres brugerprofiler med læseadgang. |
| `User.Edit` | Administrere andres profiler, ændre deres permissions og nulstille deres adgangskode. Giver også adgang til brugerlisten. |
| `User.Delete` | Se brugerlisten og slette andre brugere. Egen konto og den indbyggede adminkonto er beskyttet mod sletning. |
| `Exhibition.Read` | Se udstillingsoversigten med kladder og publicerede udstillinger. Åbning af en enkelt kladde kræver `Exhibition.Edit` eller `Exhibition.Publish`. |
| `Exhibition.Edit` | Oprette, redigere og slette udstillingskladder samt oprette en revisionskladde fra en publiceret udstilling. Bruges også til at uploade billeder til udstillinger. |
| `Exhibition.Publish` | Åbne en kladde til publicering og publicere en ny udstilling eller en revision. Hvis udstillingen indeholder quizkladder, der skal publiceres samtidig, kræver editoren også `Game.Publish`. |
| `Exhibition.Delete` | Slette publicerede udstillinger fra udstillingsoversigten. |
| `Game.Read` | Se quizoversigten med kladder og publicerede quizzer. Åbning af en enkelt quizkladde kræver `Game.Edit` eller `Game.Publish`. |
| `Game.Edit` | Oprette, redigere og slette quizkladder samt kopiere en publiceret quiz til en ny kladde. |
| `Game.Publish` | Åbne en quizkladde til publicering og publicere den som en quiz. |
| `Game.Delete` | Slette publicerede quizzer fra quizoversigten. |
| `Image.Read` | Se billederne i adminfrontendens billedbibliotek. |
| `Image.Delete` | Åbne billedbiblioteket og slette billeder. |

En bruger, der er logget ind, kan åbne **Min profil** og opdatere sine egne profiloplysninger uden `User.Edit`. Visning og redigering af andres permissions i adminfrontenden kræver `User.Edit`.

Ved sletning bruger admin `Users.AccountLookup` til at hente kontoen. `User.Delete` giver adgang til det opslag og selve sletningen. For en konto, der kun har `User.Delete`, returnerer opslaget en tom permissionliste.

### Håndhævelse i YARP og API'erne

YARP matcher HTTP-metode og rute og anvender den tilknyttede policy, før kaldet videresendes. AuthService, UserService, ExhibitionService, GameService og ImageService håndhæver også adgang i deres egne controllerhandlinger. Sammenlign [YARP-ruterne](VidensVejen/src/Proxy/VidensVejen.Yarp/appsettings.json) med [de fælles policies](VidensVejen/src/Shared/VidensVejen.BuildingBlocksLib/DependencyInjection/AuthenticationDI.cs).

- **Egen profil og andre brugere.** UserService tillader opslag af egen profil for en logget ind bruger. Opslag af en andens profil kræver `User.Read` eller `User.Edit`. Ændringer af andres profiloplysninger kræver `User.Edit`. YARP kræver login på disse ruter, og API'et afgør adgangen ud fra bruger-ID og permissions.
- **Kladder og publicering.** `Exhibitions.Editor` giver adgang til en enkelt udstillingskladde med enten `Exhibition.Edit` eller `Exhibition.Publish`. `Games.Editor` bruger samme princip for quizkladder. Gem og slet kladder med den relevante `Edit`-permission. Publicér med den relevante `Publish`-permission. Ved udstillingsrevision bruger admin `POST /exhibitions-api/publish-revision/{id}` med revisionskladdens ID.
- **Interne servicekald.** ExhibitionService kontrollerer billeder via `GET /v1/images/exists`. ImageService og GameService kontrollerer, om et billede eller en quiz er i brug, via `GET /v1/exhibitions/image/inuse` og `GET /v1/exhibitions/quiz/inuse`. De tre opslag går via Dapr, og deres YARP-ruter er fjernet.
- **Kiosken.** Opslag af publicerede udstillinger, quizzer og temabilleder samt quizrunder og statistik har anonyme ruter, så gæster kan bruge kiosken uden login.

## API-dokumentation og tests

- **Scalar** findes på `/scalar/v1` på det enkelte API i `Development`. Brug API’ets adresse fra Aspire-dashboardet. OpenAPI-dokumentet findes på `/openapi/v1.json`.
- **Postman** kan bruges med projektets separate samling `VidensVejen-API.postman_collection.json`. Importér den og brug adressen til YARP eller det relevante API, alt efter requestets rute.
- **Tests** ligger i `VidensVejen/tests/`. Domæne- og applikationstestene bruger xUnit, og der er særskilte bUnit-testprojekter til admin og kiosk. EmailServices applikationstests dækker registreringsmailen og Inbox-behandlingen. Frontendtestene dækker blandt andet udstillingsvalg på kiosken og forhåndsvisning af udstillinger og quizzer i admin.

Kør løsningens testprojekter fra repoets rod med .NET 10 SDK.

```bash
dotnet test --solution VidensVejen/VidensVejen.slnx
```

## Miljøvariabler til Docker Compose

Opret en `.env` ved siden af `docker-compose.yaml` med indstillingerne til jeres miljø. Hold filen uden for versionsstyring, da den indeholder adgangskoder og JWT-nøglen.

### SQL Server

| Database | SA-adgangskode til SQL Server-containeren | Connection string til API’et |
| --- | --- | --- |
| User | `USERDB_SA_PASSWORD` | `USER_DB_CONNECTION_STRING` |
| AuthUser | `AUTHUSERDB_SA_PASSWORD` | `AUTHUSER_DB_CONNECTION_STRING` |
| Exhibition | `EXHIBITIONDB_SA_PASSWORD` | `EXHIBITION_DB_CONNECTION_STRING` |
| Game | `GAMEDB_SA_PASSWORD` | `GAME_DB_CONNECTION_STRING` |
| Statistics | `STATISTICSDB_SA_PASSWORD` | `STATISTICS_DB_CONNECTION_STRING` |
| Image | `IMAGEDB_SA_PASSWORD` | `IMAGE_DB_CONNECTION_STRING` |
| Email | `EmailDB_SA_PASSWORD` | `EMAIL_DB_CONNECTION_STRING` |

Compose kræver, at alle syv connection strings er udfyldt. Brug SQL Server-containerens servicenavn og interne port i connection stringen, fx `Server=mssql-UserDb,1433` for UserService og `Server=mssql-EmailDb,1433` for EmailService. Hvis connection stringen bruger `sa`, skal adgangskoden svare til den, SQL Server er sat op med.

### JWT

| Variabel | Bruges til |
| --- | --- |
| `JWT_KEY` | Hemmelig nøgle til at signere og validere JWT’er. |
| `JWT_ISSUER` | Udstederen, der sættes på og valideres i JWT’er. |
| `JWT_AUDIENCE` | Den målgruppe, der sættes på og valideres i JWT’er. |

Compose sender de samme JWT-værdier til AuthService og de øvrige services, der bruger JWT.

### SMTP til registreringsmails

| Variabel | Bruges til |
| --- | --- |
| `SMTP_HOST` | SMTP-serverens værtsnavn eller IP-adresse, som EmailService kan nå. |
| `SMTP_PORT` | SMTP-serverens port. |
| `SMTP_MAILFROMNAME` | Afsenderens viste navn. |
| `SMTP_MAILFROMADDRESS` | Afsenderens mailadresse. |

EmailService opretter i den aktuelle kode en SMTP-forbindelse uden TLS og SMTP-login. Brug en SMTP-testserver som Papercut, eller en SMTP-relay der understøtter den opsætning.

#### Test med Papercut på Docker Desktop

Hvis Papercut kører separat med SMTP-porten publiceret som `2525` på værtsmaskinen, kan EmailService nå den via `host.docker.internal`. Inde i EmailService-containeren peger `localhost` på containeren selv.

```dotenv
SMTP_HOST=host.docker.internal
SMTP_PORT=2525
SMTP_MAILFROMNAME=VidensVejen
SMTP_MAILFROMADDRESS=NoReply@VidensVejen.Test
```

Opret en ny bruger i adminfrontenden, og kontrollér registreringsmailen i Papercut. Hvis den udebliver, kan du se EmailServices log med `docker compose logs --tail=100 VidensVejen-EmailService VidensVejen-EmailService-dapr`.

### Standardadminkonto

Sæt disse variabler i `.env` ved siden af `docker-compose.yaml` for at aktivere den automatiske oprettelse af en adminkonto.

| Variabel | Bruges til |
| --- | --- |
| `BOOTSTRAP_ADMIN_EMAIL` | Mailadresse til adminlogin og brugerprofil. Vælg en adresse, der er ledig i begge databaser. |
| `BOOTSTRAP_ADMIN_PASSWORD` | Startadgangskode til adminkontoen. AuthService kræver den, når kontoen oprettes, og gemmer kun dens hash. |

Når adminmailen er sat, opretter AuthService den aktive adminkonto efter migrationerne og tildeler alle permissions fra sin database. UserService opretter profilen **Admin VidensVejen** med samme bruger-ID og mailadresse.

Ved senere opstarter beholder kontoen sin eksisterende adgangskode, og AuthService tilføjer eventuelle manglende permissions. Hvis adminmailen er tom eller udeladt, kører migrationerne stadig, og begge services springer admin-seedingen over.

## Portmapping

| Service | Adresse på værten | Containerport | Protokol |
| --- | --- | ---: | --- |
| `VidensVejen-Frontend-Admin` | `localhost:8090` | `80` | HTTP |
| `VidensVejen-Frontend-Admin` | `localhost:8091` | `443` | HTTPS |
| `VidensVejen-Frontend-Kiosk` | `localhost:8190` | `80` | HTTP |
| `VidensVejen-Frontend-Kiosk` | `localhost:8191` | `443` | HTTPS |
| `mssql-UserDb` | `127.0.0.1:9001` | `1433` | SQL Server |
| `mssql-AuthUserDb` | `127.0.0.1:9002` | `1433` | SQL Server |
| `mssql-ExhibitionDb` | `127.0.0.1:9003` | `1433` | SQL Server |
| `mssql-GameDb` | `127.0.0.1:9004` | `1433` | SQL Server |
| `mssql-StatisticsDb` | `127.0.0.1:9005` | `1433` | SQL Server |
| `mssql-ImageDb` | `127.0.0.1:9006` | `1433` | SQL Server |
| `mssql-EmailDb` | `127.0.0.1:9007` | `1433` | SQL Server |

Frontendportene er publiceret på alle værtsmaskinens netværksinterfaces. SQL Server-portene er bundet til `127.0.0.1` og kan derfor kun tilgås fra selve værtsmaskinen via de viste værtsporte.

YARP-proxyen og API-services lytter på port `8080` internt i Docker. Kafka bruger `kafka-broker:9092` internt. Compose-filen publicerer ingen værtsporte for disse services.
