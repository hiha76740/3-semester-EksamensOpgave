# VidensVejen

VidensVejen er vores eksamensprojekt på 3. semester. Løsningen er udviklet til interaktive udstillinger med fakta og quizzer. I adminfrontenden opretter og vedligeholder medarbejdere udstillinger og quizzer. Kioskfrontenden er den planlagte indgang for besøgende.

## Kom i gang

### Docker Compose

1. Sørg for, at Docker og Docker Compose kører, og at du har adgang til de containerimages fra GitHub Container Registry, som Compose-filen bruger.
2. Opret `.env` i repoets rod efter [miljøvariablerne nedenfor](#miljøvariabler-til-docker-compose). Udfyld også adminvariablerne, så du kan logge ind.
3. Læg de certifikater og private nøgler, som frontendens Nginx-konfiguration læser, i mappen `certs/`. Compose monterer mappen i begge frontendcontainere.

   | Frontend | Certifikat | Privat nøgle |
   | --- | --- | --- |
   | Admin | `frontend_admin.crt` | `frontend_admin.key` |
   | Kiosk | `frontend_kiosk.crt` | `frontend_kiosk.key` |

4. Start løsningen fra repoets rod, og kontrollér containerstatus.

   ```bash
   docker compose up -d
   docker compose ps
   ```

5. Åbn [adminfrontenden](https://localhost:8091/login) og [kioskfrontenden](https://localhost:8191/). Ved kørsel på en anden maskine skal du bruge dens værtsnavn.

AuthService, UserService, ExhibitionService, GameService, ImageService og StatisticsService anvender deres manglende EF Core-migrationer ved opstart. Forbindelsen til hver SQL Server skal bruge en databasebruger med rettigheder til at anvende migrationerne.

Brug `docker compose ps` til at se status. Frontendcontainerne har sundhedstjek over intern HTTP på port 80. YARP og API-containerne har sundhedstjek på `/health` på deres interne port 8080 i Compose-opsætningen.

### Lokal udvikling med Aspire

Brug .NET 10 SDK, Docker og Dapr CLI. Start AppHost fra repoets rod.

```bash
dotnet run --project VidensVejen/VidensVejen.AppHost --launch-profile https
```

Åbn [Aspire-dashboardet](https://localhost:17143) for at se API-adresser, status og logge. AppHost bruger [port 7237 til admin](https://localhost:7237) og [port 7296 til kiosken](https://localhost:7296).

`.env`-opsætningen ovenfor gælder Docker Compose. Brug lokal .NET-konfiguration til de værdier, API’erne skal bruge under Aspire, herunder JWT og eventuelt `BootstrapAdmin:Email` og `BootstrapAdmin:Password` til AuthService. UserService skal have samme `BootstrapAdmin:Email` for at oprette adminprofilen.

## Prøv løsningen

1. Log ind i adminfrontenden med den konfigurerede adminmail og startadgangskode.
2. Åbn **Udstillinger** på `/exhibitions`, og opret en kladde. Udfyld navn, tema og emner. Brug udstillingsoversigten til at åbne kladden igen.
3. Åbn **Quizzer** på `/games`, og opret en quizkladde. Tilføj spørgsmål og svarmuligheder, og publicér quizzen fra adminfrontenden. Du kan også tilknytte en quiz fra udstillingseditoren.
4. Publicér udstillingen fra adminfrontenden. For at opdatere en publiceret udstilling kan du oprette en revisionskladde og publicere ændringerne på den oprindelige udstilling.

Kioskens forside er stadig en pladsholder. En quizrunde kan afprøves direkte via GameService, fx fra Scalar under lokal udvikling.

| Handling | Endpoint på GameService |
| --- | --- |
| Publicér en quizkladde via API'et | `POST /v1/games/quizzes?quizDraftId={id}` |
| Start en quizrunde med ID'et på den publicerede quiz | `POST /v1/games/sessions` |
| Besvar et spørgsmål med det returnerede sessions-ID | `POST /v1/games/sessions/{id}/answers` |
| Afslut runden | `POST /v1/games/sessions/{id}/finish` |

## Arkitektur

```mermaid
flowchart TD
    front["Admin og kiosk (Blazor WebAssembly)"] --> nginx["Nginx"]
    nginx --> yarp["YARP"]
    yarp --> apis["Service-API’er"]
    apis --> db["SQL Server (separate databaser)"]
    apis --> dapr["Dapr pub/sub"]
    dapr --> kafka["Kafka"]
```

Diagrammet viser Docker Compose-opsætningen. YARP videresender API-kald til AuthService, UserService, ExhibitionService, GameService, ImageService og StatisticsService. Dapr bruger Kafka til de integrationsbeskeder, der sendes via pub/sub.

AuthService og UserService bruger Outbox og Inbox til brugerhændelser. Outbox gemmer hændelsen sammen med databaseændringen, så den kan publiceres bagefter. Inbox registrerer event-ID’et, så samme hændelse kan genkendes ved genlevering. AuthService udsteder JWT’er, og adminrettigheder repræsenteres som permission-claims.

## Permissions

AuthService udsteder et JWT med brugerens permissions som claims. Adminfrontenden bruger dem til at styre adgang til sider og til at vise de handlinger, brugeren har adgang til. Standardadminkontoen får alle de permissions, som er registreret i AuthService.

| Permission | Hvad bruges den til? |
| --- | --- |
| `User.Create` | Oprette en ny bruger fra brugeradministrationen. |
| `User.Read` | Se brugerlisten og åbne andres brugerprofiler med læseadgang. |
| `User.Edit` | Administrere andres profiler, ændre deres permissions og nulstille deres adgangskode. Giver også adgang til brugerlisten. |
| `User.Delete` | Slette brugere fra brugerlisten. Giver også adgang til brugerlisten. |
| `Exhibition.Read` | Se udstillingsoversigten med kladder og publicerede udstillinger. |
| `Exhibition.Edit` | Oprette, redigere og slette udstillingskladder samt oprette en revisionskladde fra en publiceret udstilling. |
| `Exhibition.Publish` | Åbne en kladde til publicering og publicere en ny udstilling eller en revision. Hvis udstillingen indeholder quizkladder, der skal publiceres samtidig, kræver editoren også `Game.Publish`. |
| `Exhibition.Delete` | Slette publicerede udstillinger fra udstillingsoversigten. |
| `Game.Read` | Se quizoversigten med kladder og publicerede quizzer. |
| `Game.Edit` | Oprette, redigere og slette quizkladder samt kopiere en publiceret quiz til en ny kladde. |
| `Game.Publish` | Åbne en quizkladde til publicering og publicere den som en quiz. |
| `Game.Delete` | Slette publicerede quizzer fra quizoversigten. |
| `Image.Read` | Se billederne i adminfrontendens billedbibliotek. |
| `Image.Delete` | Åbne billedbiblioteket og slette billeder. |
| `Image.Upload` | Registreret i AuthService til upload af billeder. Den aktuelle uploadhandling i ImageService har ingen tilknyttet permission-policy. |

En bruger, der er logget ind, kan åbne **Min profil** og opdatere sine egne profiloplysninger uden `User.Edit`. Visning og redigering af andres permissions i adminfrontenden kræver `User.Edit`.

### Håndhævelse i API'erne

AuthService bruger permission-policies på brugeroprettelse, opslag af en brugers AuthService-oplysninger, ændring af permissions, nulstilling af adgangskode og sletning af brugere. De konkrete policies kan ses i [AuthServices brugercontroller](VidensVejen/src/AuthService/AuthService.Api/Controllers/UsersController.cs).

I den aktuelle version har controllerhandlingerne i UserService, ExhibitionService, GameService og ImageService ingen permission-policies på de tilsvarende endpoints. Et skjult menupunkt eller en skjult knap i Blazor begrænser adgangen via brugerfladen. Serveren skal håndhæve den tilsvarende permission for at begrænse direkte API-kald.

## API-dokumentation og tests

- **Scalar** findes på `/scalar/v1` på det enkelte API i `Development`. Brug API’ets adresse fra Aspire-dashboardet. OpenAPI-dokumentet findes på `/openapi/v1.json`.
- **Postman** kan bruges med projektets separate samling `VidensVejen-API.postman_collection.json`. Importér den og brug adressen til YARP eller det relevante API, alt efter requestets rute.
- **Tests** ligger i `VidensVejen/tests/`. Domæne- og applikationstestene bruger xUnit, og der er særskilte testprojekter til begge Blazor-frontends.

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

Compose kræver, at alle seks connection strings er udfyldt. Brug SQL Server-containerens servicenavn og interne port i connection stringen, fx `Server=mssql-UserDb,1433` for UserService. Hvis connection stringen bruger `sa`, skal adgangskoden svare til den, SQL Server er sat op med.

### JWT

| Variabel | Bruges til |
| --- | --- |
| `JWT_KEY` | Hemmelig nøgle til at signere og validere JWT’er. |
| `JWT_ISSUER` | Udstederen, der sættes på og valideres i JWT’er. |
| `JWT_AUDIENCE` | Den målgruppe, der sættes på og valideres i JWT’er. |

Compose sender de samme JWT-værdier til AuthService og de øvrige services, der bruger JWT.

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

Frontendportene er publiceret på alle værtsmaskinens netværksinterfaces. SQL Server-portene er bundet til `127.0.0.1` og kan derfor kun tilgås fra selve værtsmaskinen via de viste værtsporte.

YARP-proxyen og API-services lytter på port `8080` internt i Docker. Kafka bruger `kafka-broker:9092` internt. Compose-filen publicerer ingen værtsporte for disse services.
