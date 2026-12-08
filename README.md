# WaterBilling

MVP systemu billingowego dla wodociągów — klienci, wodomierze, odczyty, taryfy i wystawianie
faktur, z prostym raportem miesięcznym.

## Stack

- .NET 10, ASP.NET Core MVC (Razor Views, Bootstrap)
- EF Core + Firebird 5 (`FirebirdSql.EntityFrameworkCore.Firebird`, nazwy tabel/kolumn
  UPPER_SNAKE_CASE przez `EFCore.NamingConventions`)
- Dapper — jedno zapytanie raportowe, poza modelem EF Core
- xUnit — testy jednostkowe logiki domenowej (SQLite w pamięci jako podstawienie Firebirda)
- Firebird uruchamiany w Dockerze (`docker-compose.yml`)

## Wymagania

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) — wersja przypięta w
  `global.json` (`10.0.404`). Jeśli to nie Twoja domyślna wersja SDK, zainstaluj ją obok
  istniejącej (np. przez oficjalny skrypt `dotnet-install.sh --channel 10.0 --install-dir
  ~/.dotnet10`) i dodaj do `PATH` tylko w tym katalogu projektu.
- Docker (Apple Silicon: obraz `firebirdsql/firebird:5` ma natywny build `arm64`, bez emulacji).

## Uruchomienie od zera

```bash
# 1. Baza danych
docker compose up -d

# 2. Migracje i dane seedowe nakładają się automatycznie przy starcie w Development,
#    nie trzeba nic robić ręcznie — patrz Program.cs
cd src/WaterBilling.Web
dotnet run
```

Konsola wypisze faktyczny port (`Now listening on: http://localhost:XXXX`) — numer portu może
się różnić między uruchomieniami, zależnie od `Properties/launchSettings.json`.

Przy pierwszym uruchomieniu na pustej bazie `SeedData.cs` wstawia 2 klientów, 2 wodomierze,
kilka odczytów i jedną taryfę. Przy kolejnych uruchomieniach nic nie nadpisuje — seed sprawdza
najpierw, czy w tabeli `CUSTOMERS` jest już cokolwiek.

Żeby zacząć całkowicie od nowa (wyczyścić bazę): `docker compose down -v` (usuwa wolumen),
potem `docker compose up -d` i `dotnet run` ponownie.

## Dane logowania do Firebirda (tylko lokalny dev)

| | |
|---|---|
| Host | `localhost` |
| Port | `3050` |
| Baza | `/var/lib/firebird/data/waterbilling.fdb` (ścieżka po stronie kontenera) |
| User | `SYSDBA` |
| Hasło | `masterkey` |

Te same dane są w `appsettings.json` i `docker-compose.yml` — hasło deweloperskie, nie sekret
produkcyjny.

## Testy

```bash
dotnet test
```

Testy (`tests/WaterBilling.Tests`) uruchamiają `ApplicationDbContext` na SQLite w pamięci
(`:memory:`), nie na żywym Firebirdzie — wystarczające dla logiki domenowej (walidacja
odczytów, wybór taryfy, liczenie zużycia, zaokrąglenia, nakładające się okresy faktur).
Zależność od generatora numeru faktury (Firebird-specific SQL) jest podstawiona fałszywą
implementacją (`FakeInvoiceNumberSequence`) — zobacz `BillingServiceTests.cs`.

## Struktura

```
src/WaterBilling.Web/
  Controllers/   — cienkie, tylko binding + wywołanie serwisu + wybór widoku
  Services/      — logika domenowa i walidacje (tu dzieje się cała reszta)
  Models/        — encje EF Core
  ViewModels/    — kształty danych pod konkretne widoki
  Data/          — DbContext, migracje, dane seedowe
  Views/         — Razor, Bootstrap, teksty po polsku
tests/WaterBilling.Tests/
```

## Migracje EF Core

```bash
cd src/WaterBilling.Web
dotnet ef migrations add NazwaMigracji -o Data/Migrations
dotnet ef database update
```

(wymaga `dotnet-ef` z lokalnego manifestu narzędzi — `dotnet tool restore` przy pierwszym
użyciu).
