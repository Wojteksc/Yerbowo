# AGENTS.md — Yerbowo

## Cel pliku

Ten plik jest mapą repozytorium i zestawem zasad pracy dla agentów AI. Ma ułatwić szybkie odnalezienie właściwego kodu, zachowanie istniejącej architektury i ograniczenie niepotrzebnych zmian.

Traktuj ten plik jako wskazówki projektowe, a nie substytut analizy kodu. Przy każdym zadaniu najpierw sprawdź aktualną implementację, użycia i testy w obszarze, którego dotyczy zmiana.

## Najważniejsze zasady pracy

- Pracuj wyłącznie w zakresie zleconego zadania; nie wykonuj pobocznych refaktoryzacji bez wyraźnej potrzeby.
- Przed zmianą przeanalizuj implementację, jej użycia oraz istniejące testy.
- Preferuj istniejące wzorce i konwencje repozytorium zamiast wprowadzania nowych abstrakcji.
- Nie zmieniaj publicznego zachowania, semantyki zapytań ani granic warstw „przy okazji”.
- Nie modyfikuj wersji .NET, Angulara, zależności, pipeline'ów, Dockera ani infrastruktury, jeśli zadanie tego nie wymaga.
- Nie zapisuj sekretów, tokenów, connection stringów ani danych uwierzytelniających w kodzie, logach, testach ani tym pliku.
- Jeśli informacja w tym pliku jest sprzeczna z aktualnym kodem, kod i konfiguracja repozytorium są źródłem prawdy; wskaż rozbieżność.
- Po zmianie uruchom możliwie najmniejszy sensowny zestaw testów, a przy zmianach przekrojowych rozszerz zakres testów.
- Nie wykonuj `git commit`, `git push` ani nie otwieraj PR bez wyraźnego polecenia użytkownika. Po zmianie pokaż diff, zatrzymaj się i poczekaj na akceptację.
- Commituj wyłącznie pliki wskazane przez użytkownika i tylko wtedy, gdy o to poprosi; nie dołączaj innych zmian i nie pushuj ich „przy okazji”.
- Przed zakończeniem zadania przejrzyj diff i usuń zmiany niezwiązane z zadaniem.

---

## Projekt

Yerbowo to sklep internetowy z yerba mate, herbatami, ziołami i akcesoriami.

Główny stos technologiczny:

- frontend: Angular 22.3.x, TypeScript 6.0, standalone + lazy routes, RxJS 7.8, Vitest 5,
- backend: ASP.NET Core / .NET 11 (`net11.0`), C#,
- persistence: EF Core 11 + SQL Server,
- komunikacja wewnętrzna: MediatR + własny `IRequestDispatcher`,
- architektura: warstwy Domain / Application / Infrastructure / Api, CQRS, repozytoria, Unit of Work, domain events, outbox,
- testy backendu: xUnit, Moq, FluentAssertions, Testcontainers, NetArchTest,
- infrastruktura: Docker, Docker Compose, Azure DevOps, Azure Key Vault, Azure App Service i Azure Container Apps.

---

## Struktura repozytorium

```text
Yerbowo_joined/
├─ YerbowoBackend/
│  ├─ YerbowoBackend.sln
│  ├─ src/
│  │  ├─ Yerbowo.Api/              # host ASP.NET Core, controllers, Startup/Program
│  │  ├─ Yerbowo.Application/      # use cases, CQRS handlers, repo interfaces, mappingi
│  │  ├─ Yerbowo.Domain/           # encje, value objects, domain events, request abstractions
│  │  └─ Yerbowo.Infrastructure/   # EF Core, repozytoria, UoW, auth, outbox, background jobs
│  ├─ tests/
│  │  ├─ Yerbowo.Unit.Tests/
│  │  ├─ Yerbowo.Integration.Tests/
│  │  └─ Yerbowo.Architecture.Tests/
│  ├─ .runsettings
│  ├─ Clean-BinObj.ps1
│  └─ Dockerfile
├─ YerbowoFrontend/
│  ├─ src/app/
│  ├─ eslint.config.mjs
│  ├─ vitest-base.config.mts
│  ├─ angular.json
│  └─ package.json
├─ pipelines/
│  ├─ ci/
│  ├─ cd/
│  └─ templates/
├─ docker-compose.yml
├─ build-docker.ps1
├─ run-docker-compose.ps1
├─ .env.template
└─ README.md
```

---

## Backend — zależności i odpowiedzialności warstw

Rzeczywiste referencje projektów są następujące:

```text
Yerbowo.Api
  ├─> Yerbowo.Application
  └─> Yerbowo.Infrastructure

Yerbowo.Infrastructure
  └─> Yerbowo.Application
        └─> Yerbowo.Domain
```

### `Yerbowo.Domain`

- Encje i agregaty domenowe.
- Value Objects.
- Domain Events.
- Bazowe prymitywy domenowe.
- Abstrakcje request processing (`ICommand`, `IQuery`, `INotification`, `IRequestDispatcher`).
- Nie dodawaj zależności Domain do Application, Infrastructure ani Api.

### `Yerbowo.Application`

- Use case'y pogrupowane w `Functions/<obszar>/Command|Query|Events`.
- Handlery MediatR.
- Interfejsy repozytoriów i `IUnitOfWork`.
- AutoMapper i logika aplikacyjna.
- Application zależy od Domain; nie odwołuj jej bezpośrednio do Infrastructure ani Api.

### `Yerbowo.Infrastructure`

- Implementacje repozytoriów EF Core.
- `YerbowoContext` i konfiguracja SQL Server.
- `UnitOfWork` oraz dekoratory command handlerów.
- Implementacja `IRequestDispatcher` oparta o MediatR.
- Autoryzacja/authentication, integracje zewnętrzne, security.
- Outbox i background jobs.

### `Yerbowo.Api`

- Host ASP.NET Core.
- Controllers.
- `Program.cs` i `Startup.cs`.
- Kontrolery korzystają z `IRequestDispatcher`; nie omijaj tego mechanizmu bez uzasadnienia.

Testy architektury znajdują się w `Yerbowo.Architecture.Tests`. Przy zmianie zależności między warstwami uruchom je obowiązkowo.

---

## Centralna konfiguracja .NET i NuGet

- `YerbowoBackend/Directory.Build.props` ustawia `TargetFramework=net11.0` dla wszystkich projektów backendu.
- Nie powtarzaj `TargetFramework` w plikach `.csproj`; dodaj go lokalnie tylko wtedy, gdy projekt świadomie targetuje inny framework.
- Wersje pakietów backendu są zarządzane centralnie w `YerbowoBackend/Directory.Packages.props` przez `ManagePackageVersionsCentrally=true`.
- W plikach `.csproj` używaj `PackageReference Include="..."` bez atrybutu `Version`.
- Nowy pakiet dodawaj w dwóch miejscach: `PackageVersion` w `Directory.Packages.props` oraz `PackageReference` bez wersji w projekcie.
- Nie dodawaj `Version` ani `VersionOverride` w `.csproj` bez wyraźnego uzasadnienia.
- `YerbowoBackend/Dockerfile` musi kopiować `Directory.Build.props` i `Directory.Packages.props` przed `dotnet restore`; nie usuwaj tych kroków.

---

## Typowy przepływ żądania backendowego

```text
HTTP request
  -> Controller
  -> IRequestDispatcher
  -> MediatR
  -> Command/Query Handler
  -> Repository / inne abstrakcje Application
  -> EF Core / usługi Infrastructure
```

Dla commandów handlery `IRequestHandler<...>` są dekorowane przez `UnitOfWorkCommandHandlerDecorator`, który wykonuje operację w transakcji i wywołuje `SaveChangesAsync()`.

Nie dodawaj rutynowo `SaveChangesAsync()` bezpośrednio do handlerów commandów. Najpierw sprawdź istniejący mechanizm Unit of Work i granicę transakcji.

---

## Własność zasobów i dane pochodzące z serwera

- `RequestingUserId` oznacza użytkownika wywołującego żądanie (z JWT lub route), a nie właściciela zasobu.
- Właściciela zasobu w encjach i DTO oznaczaj jako `UserId` lub `Id`; nie używaj `UserId` na określenie wywołującego.
- Pola uzupełniane przez serwer w command/query oznaczaj `[JsonIgnore]` z `System.Text.Json.Serialization`, aby klient nie mógł ich nadpisać w body.
- Kontrolery zawsze ustawiają `RequestingUserId` na podstawie aktualnego użytkownika lub route, nawet jeśli body zawiera tę wartość.
- Endpointy zależne od użytkownika scope'uj po zalogowanym użytkowniku. Przy zmianach dodawaj test cross-user oraz test potwierdzający ignorowanie ownership przekazanego w body.

---

## Nullable reference types

- Nie dodawaj dyrektyw `#nullable` w plikach `.cs`; konfiguruj nullowalność na poziomie projektu.
- `Yerbowo.Application` ma `<Nullable>annotations</Nullable>` w pliku `.csproj`.
- Nie włączaj adnotacji nullowalności globalnie dla `Yerbowo.Domain` ani pozostałych projektów backendu. EF Core odczytuje metadane NRT: opcjonalne właściwości `string` (np. `CompanyName`, `PhotoUrl`, `Provider`) stałyby się kolumnami `NOT NULL` przy tworzeniu schematu z modelu.
- `Yerbowo.Api` ustawia `SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true`, aby adnotacje w request DTO nie dodawały automatycznie `[Required]`. Walidacja opiera się na jawnych atrybutach.
- Projekty testowe mają własne ustawienie nullowalności w `.csproj`; nie zmieniaj go przy okazji zmian produkcyjnych.

---

## Persistence i EF Core

### `YerbowoContext`

- Rejestracja przez `AddDbContextPool<YerbowoContext>`.
- Provider: SQL Server.
- `InsertOutboxMessagesInterceptor` jest podpięty do `SaveChanges`.
- Inicjalizacja bazy korzysta z `MigrateAsync()`; migracje EF Core znajdują się w `src/Yerbowo.Infrastructure/DAL/Migrations`.
- Bazy utworzone wcześniej przez `EnsureCreatedAsync()` wymagają jednorazowego bazowania (wpis `InitialCreate` w `__EFMigrationsHistory`) przed uruchomieniem wersji z migracjami; istniejące bazy Yerbowo zostały już zbazowane.

Nie dodawaj nowych migracji ani nie zmieniaj strategii tworzenia schematu bez zadania dotyczącego zmiany modelu lub bazy.

### Repozytoria i soft delete

Bazowy `DbEntityRepository<TEntity>` rozróżnia:

- `_entities` — pełny `DbSet`,
- `_entitiesNotRemoved` — dane z `IsRemoved == false`.

Aktualne zachowanie jest istotne:

- `GetAsync()` i `GetAllAsync()` pracują na `_entitiesNotRemoved`,
- `RemoveAsync()` wykonuje soft delete przez `IsRemoved = true`,
- `ExistsAsync(Guid id)` korzysta obecnie z `_entities`, więc może uwzględniać rekordy usunięte logicznie.

Nie zmieniaj tej semantyki globalnie bez sprawdzenia wszystkich użyć i wymagań biznesowych.

### Zasady zapytań

Przy nowym lub modyfikowanym kodzie bazodanowym:

- używaj asynchronicznych API EF Core,
- dla odczytów bez potrzeby trackingu preferuj `AsNoTracking()`,
- unikaj N+1,
- preferuj projekcję do potrzebnego kształtu danych, jeśli pełna encja/graf nie jest potrzebna,
- używaj `Include` tylko dla potrzebnych relacji,
- przy rozbudowanych grafach oceń `AsSplitQuery()` — wzorzec jest już używany w repozytorium,
- nie materializuj dużych kolekcji przed filtrowaniem/paginacją,
- zachowuj istniejącą semantykę soft delete.

---

## Unit of Work, Domain Events i Outbox

### Unit of Work

`UnitOfWorkCommandHandlerDecorator` dekoruje command handlery i deleguje zapis do `IUnitOfWork`.

`UnitOfWork`:

- respektuje istniejącą transakcję,
- tworzy nową transakcję, jeśli żadna nie istnieje,
- wykonuje `SaveChangesAsync()` po handlerze,
- commit/rollback wykonuje na poziomie infrastruktury.

### Outbox

`InsertOutboxMessagesInterceptor` podczas `SaveChangesAsync()`:

1. pobiera domain events z trackowanych `AgregateRoot`,
2. czyści domain events z agregatu,
3. serializuje je do `OutboxMessage`,
4. dodaje wiadomości do kontekstu.

`OutboxMessagesJob` przetwarza zapisane wiadomości w tle.

Przy zmianach w commandach, agregatach, transakcjach lub persistence nie omijaj istniejącego przepływu domain eventów/outboxu. Zmiana miejsca lub liczby wywołań `SaveChangesAsync()` może zmienić zachowanie outboxu.

---

## Testy backendu

### Unit tests

Projekt:

```text
YerbowoBackend/tests/Yerbowo.Unit.Tests
```

Stos:

- xUnit,
- Moq,
- FluentAssertions.

Testy są pogrupowane podobnie do obszarów Application.

### Integration tests

Projekt:

```text
YerbowoBackend/tests/Yerbowo.Integration.Tests
```

Ważne fakty:

- używają `WebApplicationFactory<Startup>`,
- baza to SQL Server 2022 uruchamiany przez `Testcontainers.MsSql`,
- nie wymagają osobno uruchomionego lokalnego SQL Servera,
- `TestDatabaseManager` uruchamia kontener i tworzy unikalną bazę testową,
- schemat testowy jest tworzony przez migracje (`Database.MigrateAsync()`),
- seedery przygotowują dane testowe,
- `TestHostFactory` wyłącza automatyczne uruchamianie `DatabaseInitializerJob` i `OutboxMessagesJob` w hoście API,
- `BackgroundJobs/DatabaseInitializerJobTest` i `BackgroundJobs/OutboxMessagesJobTest` uruchamiają joby jawnie,
- testy API obejmują scenariusze cross-user/IDOR oraz próby nadpisania właściciela zasobu z body,
- testy wymagają działającego Docker Engine / Docker Desktop.

`ApiTestBase` w buildzie DEBUG ustawia środowisko `Development`. W środowisku `Test` ładowana jest konfiguracja `.env`/environment variables i dodawany jest Azure Key Vault. Pipeline CI ustawia zmienne Key Vault przed testami.

### Architecture tests

Projekt:

```text
YerbowoBackend/tests/Yerbowo.Architecture.Tests
```

Używa NetArchTest i chroni granice warstw oraz część konwencji zależności. Uruchamiaj po zmianach referencji projektów, namespace'ów, handlerów i kontrolerów.

---

## Frontend

Frontend znajduje się w `YerbowoFrontend`.

- Angular 22.3.x, TypeScript ~6.0.3, Node 26.x.
- RxJS 7.8.
- Bootstrap 4 CSS + własny `PaginationComponent` (bez `ngx-bootstrap`).
- `ngx-sonner` do powiadomień + własny `ConfirmDialogComponent` (bez `alertifyjs`).
- `@fortawesome/fontawesome-free` 7.x.
- `jwt-decode` + funkcyjny `jwtInterceptor` i `errorInterceptor` (bez `@auth0/angular-jwt`).
- `@abacritt/angularx-social-login` 2.6.x.
- Komponenty standalone, bootstrap przez `bootstrapApplication` i `src/app/app.config.ts`, routing lazy przez `*.routes.ts`.
- Funkcyjne guardy (`CanActivateFn`/`CanDeactivateFn`), resolvery (`ResolveFn`) i interceptory (`HttpInterceptorFn`).
- Vitest 5 + `@vitest/coverage-v8` (`@angular/build:unit-test`, jsdom) zamiast Karmy/Jasmine.
- ESLint 10 flat config (`eslint.config.mjs`, `angular-eslint` + `typescript-eslint`).
- Brak Protractora i katalogu `e2e/`; testy E2E są do dodania w osobnym zadaniu.

Główne obszary w `src/app`:

- `account`,
- `auth`,
- `cart`,
- `core`,
- `home`,
- `newsletter`,
- `products`,
- `shared`.

Przy zmianach frontendowych:

- zachowuj istniejący podział na components/services/guards/resolvers/models,
- używaj komponentów standalone i wzorców z Angulara 22 (`@if`/`@for`, `inject`/konstruktor zgodnie z istniejącym kodem, sygnały tam, gdzie już są używane),
- nie migruj samodzielnie Angulara ani Vitesta,
- nie zmieniaj globalnie sposobu routingu, auth lub HTTP interceptors bez zadania przekrojowego,
- sprawdzaj istniejące komponenty i serwisy przed tworzeniem nowych odpowiedników,
- nie dodawaj `ChangeDetectionStrategy.OnPush` globalnie „przy okazji” — komponenty historycznie używają `ChangeDetectionStrategy.Eager`,
- w testach używaj API Vitest (`vi.fn`, `vi.spyOn`, `vi.useFakeTimers`, `await vi.advanceTimersByTimeAsync`) zamiast Jasmine/fakeAsync,
- nowe lub zmieniane testy trzymaj w pokryciu ≥ 90% (progi globalne w `angular.json`).

---

## Komendy lokalne

### Backend

Z katalogu repozytorium:

```powershell
dotnet restore .\YerbowoBackend\YerbowoBackend.sln
dotnet build .\YerbowoBackend\YerbowoBackend.sln
```

Uruchomienie API z profilem developerskim:

```powershell
dotnet run --project .\YerbowoBackend\src\Yerbowo.Api\Yerbowo.Api.csproj --launch-profile "Run (dev)"
```

Profil `Run (dev)` używa:

```text
http://localhost:5000
```

### Testy backendu

```powershell
dotnet test .\YerbowoBackend\tests\Yerbowo.Unit.Tests\Yerbowo.Unit.Tests.csproj
dotnet test .\YerbowoBackend\tests\Yerbowo.Integration.Tests\Yerbowo.Integration.Tests.csproj
dotnet test .\YerbowoBackend\tests\Yerbowo.Architecture.Tests\Yerbowo.Architecture.Tests.csproj
```

Coverage zgodnie z ustawieniami repozytorium:

```powershell
dotnet test .\YerbowoBackend\tests\Yerbowo.Unit.Tests\Yerbowo.Unit.Tests.csproj --settings .\YerbowoBackend\.runsettings
```

### Czyszczenie `bin`/`obj`

Najpierw bez usuwania:

```powershell
cd .\YerbowoBackend
.\Clean-BinObj.ps1 -DryRun
```

Właściwe czyszczenie:

```powershell
.\Clean-BinObj.ps1
```

Skrypt domyślnie przeszukuje bieżący katalog rekursywnie, dlatego uruchamiaj go z `YerbowoBackend`, jeśli chcesz czyścić tylko backend.

### Frontend

```powershell
cd .\YerbowoFrontend
npm ci
npm start
npm run lint
npm run build
npm run production
npm run test
npm run test-headless
```

`npm start` uruchamia `ng serve --ssl`. `npm run test` uruchamia Vitest w trybie watch, a `npm run test-headless` uruchamia testy jednorazowo z coverage i raportem JUnit (`coverage/junit.xml`, `coverage/cobertura-coverage.xml`).

---

## Docker

`docker-compose.yml` definiuje:

- `db`: SQL Server 2019 na porcie `1433`,
- `web`: aplikacja Yerbowo na porcie hosta `8888` -> port `80` kontenera.

Uruchomienie z buildem lokalnym:

```powershell
docker compose up --build
```

Uruchomienie w tle zgodnie ze skryptem repozytorium:

```powershell
.\run-docker-compose.ps1
```

Budowa obrazu:

```powershell
.\build-docker.ps1
```

lub bezpośrednio:

```powershell
docker build -t wojtuchny/yerbowo-app:latest -f .\YerbowoBackend\Dockerfile .
```

Build context dla `YerbowoBackend/Dockerfile` musi być rootem repozytorium, ponieważ Dockerfile kopiuje zarówno `YerbowoFrontend`, jak i `YerbowoBackend/src`.

### Dockerfile a wersja .NET

`YerbowoBackend/Dockerfile` używa obrazów zgodnych z `TargetFramework`:

```text
mcr.microsoft.com/dotnet/sdk:11.0
mcr.microsoft.com/dotnet/aspnet:11.0-alpine
```

Przy aktualizacji `TargetFramework` zaktualizuj również oba obrazy bazowe w Dockerfile.

---

## Azure — koszty, limity i niezmienność zasobów

Projekt jest utrzymywany na darmowych lub najtańszych tierach. **Nie twórz płatnych zasobów i nie zmieniaj typu istniejących zasobów bez wyraźnej zgody użytkownika.**

### Zasada nadrzędna

Typ i SKU zasobu jest częścią kontraktu produkcyjnego. Nie traktuj zmiany SKU jako „drobnej korekty przy okazji”. Odtworzenie bazy w innym tierze to utworzenie innego typu zasobu i realny, stały koszt.

### Obowiązująca konfiguracja produkcyjna

| Zasób | Wymagana konfiguracja | Koszt |
|---|---|---|
| App Service `yerbowoapp` | plan `yerbowo-app-service-plan`, **F1 Free**, bez Always On, bez skalowania | 0 USD |
| Azure SQL `yerbowo-sql-server/yerbowo` | **GP_S_Gen5, serverless, free tier** (`useFreeLimit=true`, `freeLimitExhaustionBehavior=AutoPause`), max 2 vCore, min 0.5 vCore, auto-pause **15 min** (stały dla free tier), max size **32 GB** | 0 USD do 100 000 vCore-s/mies. |
| Container App `yerbowo-app-container` | **minReplicas 0**, scale-to-zero, zatrzymany gdy nieużywany | 0 USD przy braku replik |
| Log Analytics `yerbowo-app-container-monitoring` | bez zwiększania retencji i bez dziennego limitu | ~ingestia |

Azure SQL ma ofertę **free tier** (edycja „Free”) — 100 000 vCore-sekund, 32 GB danych i 32 GB backupu miesięcznie na bazę, do 10 baz na subskrypcję. Oferta działa tylko dla **nowo tworzonej** bazy; nie da się do niej przekonwertować ani przywrócić istniejącej bazy. Każdy tier provisioned (Standard/Basic DTU, provisioned vCore) generuje stały koszt niezależnie od ruchu.

### Czego nie wolno

- tworzyć nowych zasobów Azure (VM, dyski, public IP, load balancery, dodatkowe plany App Service, dodatkowe bazy, nowe serwery SQL) bez zgody,
- przełączać bazy na Standard/Basic DTU ani na provisioned vCore,
- zwiększać `maxSizeBytes` powyżej 32 GB,
- włączać Always On ani skaluć planu App Service,
- ustawiać `minReplicas > 0` w Container App,
- zwiększać retencji Log Analytics,
- usuwać bazy, danych ani backupów bez wyraźnego polecenia użytkownika.

### Restore / clone / copy bazy

Operacje odtworzenia bazy **domyślnie tworzą płatny tier i większy max size**. Po każdym restore/clone/copy natychmiast przywróć konfigurację oryginału:

```powershell
az sql db update -g yerbowo -s yerbowo-sql-server -n yerbowo `
  --edition GeneralPurpose --compute-model Serverless --family Gen5 `
  --capacity 2 --min-capacity 0.5 --max-size 32GB `
  --use-free-limit true --free-limit-exhaustion-behavior AutoPause
```

Następnie zweryfikuj `sku`, `minCapacity`, `maxSizeBytes`, `useFreeLimit` i `freeLimitExhaustionBehavior` przez `az sql db show`. Nie zostawiaj bazy na domyślnym Standard S0 ani bez `useFreeLimit=true`.

### Azure SQL free tier — ograniczenia

- 100 000 vCore-sekund / mies. na bazę (przy min. 0.5 vCore to ok. 55 h aktywnej pracy),
- auto-pause **15 min** — wartość stała, nie da się jej zmienić (`autoPauseDelay` może nadal raportować 60 min, ale dla free tier jest ignorowany),
- po wyczerpaniu limitu `AutoPause` wyłącza bazę do 1. dnia następnego miesiąca; `BillOverUsage` przechodzi na płatne zużycie i **nie da się wrócić** do AutoPause,
- brak SLA,
- region pierwszej darmowej bazy jest przypisywany na stałe dla wszystkich darmowych baz w subskrypcji,
- nie usuwaj `useFreeLimit` ani nie zmieniaj `freeLimitExhaustionBehavior` bez zgody użytkownika.

### Przed każdą operacją w Azure

1. Ustal, czy operacja tworzy lub zmienia płatny zasób.
2. Jeśli tak — zapytaj użytkownika przed wykonaniem.
3. Po zakończeniu sprawdź `az resource list` i usuń zasoby tymczasowe.
4. Zatrzymaj App Service / Container App, jeśli nie są potrzebne.
5. Koszty weryfikuj w Cost Management → Cost analysis dla resource group `yerbowo`.

---

## Konfiguracja i sekrety

Szablon znajduje się w `.env.template` i zawiera m.in.:

```text
ASPNETCORE_ENVIRONMENT
ANGULAR_ENVIRONMENT
ASPNETCORE_URLS
ConnectionStrings__DefaultConnection
SA_PASSWORD
AZURE_KEYVAULT_URL
AZURE_CLIENT_ID
AZURE_CLIENT_SECRET
AZURE_TENANT_ID
```

Nie wpisuj prawdziwych wartości sekretów do `AGENTS.md`, promptów dokumentacyjnych, logów ani commitów.

`Program.cs` dodaje Azure Key Vault dla środowiska `Production`. Testy integracyjne mają dodatkową konfigurację Key Vault dla środowiska `Test`.

---

## CI/CD — Azure DevOps

### CI

Plik wejściowy:

```text
pipelines/ci/ci-build.yml
```

Trigger działa dla wszystkich branchy.

Backend:

- self-hosted pool `Default`,
- .NET SDK `11.x`,
- sekrety pobierane przez `AzureKeyVault@2`,
- restore + build,
- unit + integration + architecture tests,
- coverage przez `.runsettings` i ReportGenerator,
- artefakt `backend-drop`.

Frontend:

- `windows-latest`,
- Node 26.x,
- `npm ci`,
- production build,
- headless tests z coverage (Vitest 5),
- publikacja wyników JUnit (`PublishTestResults@2`), coverage (`PublishCodeCoverageResults@2`) i artefaktu `frontend-drop`.

Docker:

- `ubuntu-latest`,
- build z `YerbowoBackend/Dockerfile`,
- obraz `wojtuchny/yerbowo-app` tagowany commitem (`$(Build.SourceVersion)`),
- push tagu SHA dla każdego builda nie-PR,
- `latest` pushowany wyłącznie z `develop`,
- po pushu odczytuje digest obrazu (`docker buildx imagetools inspect`) i publikuje go jako output stage'a.

Combine:

- uruchamia się po stage'ach `Backend`, `Frontend` i `Docker` (`dependsOn`), więc `app-final` powstaje dopiero po udanym pushu obrazu,
- pobiera `backend-drop` i `frontend-drop`,
- kopiuje frontend do `Yerbowo.Api/wwwroot`,
- zapisuje `docker-image-tag.txt` z SHA commita, z którego powstał artefakt,
- zapisuje `docker-image-digest.txt` z niezmienną referencją `wojtuchny/yerbowo-app@sha256:...`,
- publikuje `app-final`.

### CD

Plik:

```text
pipelines/cd/cd-deploy.yml
```

Pipeline nie ma CI triggera na push. Uruchamia się automatycznie po udanym CI na `develop` przez pipeline resource trigger, a poza tym ręcznie/parametrycznie. Branch filters triggera są oceniane z wersji YAML-a z domyślnego brancha repo (`develop`).

Obsługuje:

- Azure Container App — aktualizacja obrazu po niezmiennym digestcie `wojtuchny/yerbowo-app@sha256:...`; referencja jest odczytywana z `docker-image-digest.txt` w artefakcie `app-final`. Parametr `imageTag` (`auto` domyślnie) pozwala podać tag albo pełny digest; tag jest rozwiązywany do digestu. CD sprawdza, że obraz istnieje, i nie czeka na trwający build,
- Azure Web App — deployment artefaktu `app-final` z wybranego buildu CI.

CD nie buduje ani nie pushuje obrazu Docker — robi to CI. Automatyczny trigger pobiera artefakt dokładnie z runu CI, który wywołał CD (`resources.pipeline.yerbowo_ci.runID`). Ręczne uruchomienie bez `ciBuildId` bierze najnowszy zakończony i udany build z `sourceBranch` (`buildVersionToDownload: latestFromBranch`), a z `ciBuildId` — dokładnie wskazany build (`specific`).

---

## Znane różnice wersji / miejsca wymagające ostrożności

- Projekty backendu: .NET 11 (`net11.0`).
- CI backendu: .NET SDK 11.x.
- Dockerfile backendu: obrazy .NET 11 (`sdk:11.0`, `aspnet:11.0-alpine`).
- Angular: 22.3.x, TypeScript ~6.0.3, Node 26.x (Docker `node:26-alpine`, CI `26.x`).
- Testy frontendu: Vitest 5 (`@angular/build:unit-test`, jsdom, coverage v8); Karma/Jasmine, `fakeAsync` i `karma.conf.js` zostały usunięte.
- `npm run lint` działa przez target `lint` (`@angular-eslint/builder:lint`) i `eslint.config.mjs`; wybrane reguły stylistyczne Angulara 22 są wyłączone, aby nie wymuszać szerokiej migracji istniejących komponentów.
- Protractor, katalog `e2e/` i skrypt `npm run e2e` zostały usunięte; testy E2E wymagają osobnego zadania.
- Repozytorium zawiera migracje EF Core w `YerbowoBackend/src/Yerbowo.Infrastructure/DAL/Migrations`; schemat tworzy `Database.MigrateAsync()`.

---

## Procedura przed większą zmianą

Dla zadania obejmującego więcej niż prostą lokalną poprawkę:

1. Zlokalizuj implementację odpowiedzialną za dane zachowanie.
2. Znajdź wszystkie istotne użycia/referencje.
3. Przeczytaj powiązane testy jednostkowe, integracyjne i — jeśli dotyczy — architektoniczne.
4. Sprawdź wpływ na transakcję, soft delete, domain events i outbox, jeśli zmiana dotyka persistence lub commandów.
5. Dla zmiany przekrojowej przedstaw krótki plan przed implementacją.
6. Wprowadź najmniejszą zmianę rozwiązującą problem.
7. Uruchom testy najbardziej związane ze zmianą.
8. Przy zmianie architektury/dependencies uruchom Architecture.Tests.
9. Przy zmianie backendu o szerokim wpływie uruchom także odpowiedni zestaw integration tests.
10. Przejrzyj końcowy diff i upewnij się, że nie zawiera niezamierzonych zmian.

## Czego agent nie powinien robić samodzielnie

Bez wyraźnego polecenia nie:

- commituj, pushuj ani nie otwieraj PR-ów,
- aktualizuj Angulara, .NET lub głównych bibliotek,
- przywracaj Protractora lub Karmy/Jasmine bez osobnego zadania,
- zmieniaj strategii soft delete,
- zmieniaj granic transakcji Unit of Work,
- omijaj `IRequestDispatcher`/MediatR w kontrolerach,
- usuwaj lub omijaj outbox/domain events,
- dodawaj nowych migracji EF Core lub zmieniaj strategii tworzenia bazy bez wyraźnego polecenia,
- zmieniaj pipeline'ów i konfiguracji Azure,
- wykonuj szerokich refaktoryzacji niezwiązanych z zadaniem,
- zmieniaj publicznych kontraktów API bez analizy użyć frontendowych i testów.
