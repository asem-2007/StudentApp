# StudentApp: Студенттер жүйесі

ASP.NET Core MVC қосымшасы. Студенттер тізімін басқаруға арналған (CRUD), тіркелу мен кіру (ASP.NET Core Identity), рөлдер (Admin, Student), аты немесе мамандығы бойынша іздеу, пагинация және сурет жүктеу функциялары бар.

## Мүмкіндіктер

- Тіркелу, кіру, шығу (ASP.NET Core Identity)
- Рөлдер: **Admin** студенттерді қосады, өзгертеді, жояды; **Student** тек тізімді қарайды
- Студенттер CRUD: аты-жөні, мамандығы, курсы, email, суреті
- Аты немесе мамандығы бойынша іздеу
- Пагинация (бір бетте 5 жазба), іздеу шарты беттер арасында сақталады
- Сурет жүктеу: тек JPEG және PNG, ең көбі 2 МБ, файл мазмұны да тексеріледі
- Production ортасында қате туралы толық мәлімет (Stack Trace) пайдаланушыға көрсетілмейді, ол журналға жазылады

## Жүйелік талаптар

- Windows (IIS-пен жариялау үшін)
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (немесе `StudentApp.csproj` файлындағы `TargetFramework` нұсқасына сәйкес SDK)
- SQL Server LocalDB (Visual Studio-мен бірге орнатылады) немесе кез келген SQL Server
- Visual Studio 2022+ ("ASP.NET and web development" жүктемесімен) немесе `dotnet` CLI
- IIS-та жариялау үшін серверде сәйкес **.NET Hosting Bundle** орнатылған болуы керек

## Іске қосу (Development)

1. Репозиторийді клондаңыз және бумаға өтіңіз:
   ```
   git clone https://github.com/asem-2007/StudentApp.git
   cd StudentApp
   ```
2. Құпия деректерді орнатыңыз (төмендегі "Конфигурация" бөлімін қараңыз).
3. Дерекқорды жасаңыз (төмендегі "Миграциялар" бөлімін қараңыз).
4. Қосымшаны іске қосыңыз:
   ```
   dotnet run
   ```
   Немесе Visual Studio-да F5 басыңыз.

## Конфигурация

Connection string, құпиясөздер және басқа құпия мәндер **репозиторийде сақталмайды**. Нақты мәндер осы файлда да жазылмаған.

### Development: user-secrets

Visual Studio-да жобаны тінтуірдің оң жағымен басып, "Manage User Secrets" ("Управление секретами пользователя") таңдаңыз және төмендегі үлгіні өз мәндеріңізбен толтырыңыз. Не болмаса терминалда:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>"
dotnet user-secrets set "Seed:Enabled" "true"
dotnet user-secrets set "Seed:AdminEmail" "<admin email>"
dotnet user-secrets set "Seed:AdminPassword" "<admin құпиясөзі>"
dotnet user-secrets set "Seed:StudentEmail" "<student email>"
dotnet user-secrets set "Seed:StudentPassword" "<student құпиясөзі>"
```

LocalDB үшін connection string үлгісі:
`Server=(localdb)\MSSQLLocalDB;Database=StudentAppDb;Trusted_Connection=True;MultipleActiveResultSets=true`

Құпиясөз талаптары: кемінде 8 таңба, бас әріп, кіші әріп, сан және арнайы таңба.

### Production: environment variables

Production ортасында user-secrets жұмыс істемейді. Мәндер сервердің environment variables арқылы беріледі (қос төменгі сызық `:` орнына жүреді):

| Айнымалы | Мағынасы |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `ConnectionStrings__DefaultConnection` | дерекқорға қосылу жолы |
| `Seed__Enabled` | алғашқы іске қосуда ғана `true`, содан кейін өшіріледі |
| `Seed__AdminEmail`, `Seed__AdminPassword` | Admin аккаунты |
| `Seed__StudentEmail`, `Seed__StudentPassword` | Student аккаунты |

`appsettings.Production.json` ішінде тек құпия емес баптаулар (журнал деңгейлері) сақталады.

## Миграциялар

Миграция қосымша іске қосылған сайын автоматты **орындалмайды**. Оны қолмен орындау керек.

Visual Studio-да (Package Manager Console):

```
Add-Migration InitialCreate
Update-Database
```

Немесе терминалда (`dotnet-ef` құралы қажет: `dotnet tool install --global dotnet-ef`):

```
dotnet ef migrations add InitialCreate
dotnet ef database update
```

`Migrations` бумасы репозиторийде бар, сондықтан басқа компьютерде тек `Update-Database` / `dotnet ef database update` жеткілікті.

## Тесттік аккаунттарды жасау

1. User-secrets ішінде `Seed:Enabled` = `true` және `Seed:Admin*`, `Seed:Student*` мәндерін толтырыңыз.
2. Миграцияны орындаңыз (жоғарыдағы бөлім).
3. Қосымшаны іске қосыңыз. Іске қосылғанда `Admin` және `Student` рөлдері мен екі аккаунт жасалады.
4. Жаңа аккаунттар "Тіркелу" беті арқылы да құрылады. Олар рөлсіз болады, яғни тізімді көреді, бірақ өзгерте алмайды.

## Release жинағын жасау

```
dotnet publish -c Release -o ./publish
```

Алынған `publish` бумасын (репозиторийге қосылмайды, `.gitignore` ішінде) жеке ортада тексеру үшін:

```
cd publish
set ASPNETCORE_ENVIRONMENT=Production
set ConnectionStrings__DefaultConnection=<connection string>
dotnet StudentApp.dll
```

## Жариялау алдындағы тәртіп (IIS)

1. **Резервтік көшірме.** Дерекқордың көшірмесін жасаңыз, мысалы:
   ```sql
   BACKUP DATABASE [StudentAppDb] TO DISK = 'C:\Backup\StudentAppDb.bak';
   ```
   Ескі publish бумасының көшірмесін де сақтаңыз.
2. **Миграцияны қолдану.** Миграцияны қолмен қолданыңыз (`dotnet ef database update` немесе `dotnet ef migrations script --idempotent -o migrate.sql` арқылы SQL скрипт жасап, оны орындаңыз). Қосымша өзі миграция жасамайды.
3. **Файлдарды көшіру.** `publish` бумасының мазмұнын сайттың физикалық бумасына көшіріңіз.
4. **IIS баптауы:**
   - сервердегі .NET Hosting Bundle орнатылғанына көз жеткізіңіз;
   - Application Pool үшін **.NET CLR version = No Managed Code** таңдаңыз;
   - Application Pool identity-ге сайт бумасына оқу рұқсатын, `wwwroot\uploads` бумасына жазу рұқсатын беріңіз;
   - environment variables (жоғарыдағы кесте) орнатыңыз.
5. **Smoke test.** Таза ортада негізгі сценарийлерді тексеріңіз: басты бет ашылады, кіру жұмыс істейді, студенттер тізімі дерекқордан көрсетіледі.

### Сәтсіз жариялаудан кейін кері қайтару (Rollback)

1. Сайтты тоқтатыңыз (App Pool stop).
2. Ескі publish бумасын қайтадан көшіріңіз.
3. Дерекқорды `.bak` көшірмесінен қалпына келтіріңіз:
   ```sql
   RESTORE DATABASE [StudentAppDb] FROM DISK = 'C:\Backup\StudentAppDb.bak' WITH REPLACE;
   ```
4. Сайтты қайта іске қосып, smoke test қайталаңыз.

## Қауіпсіздік және шектеулер

- Құпия мәндер репозиторийде жоқ: user-secrets және environment variables қолданылады.
- Production-да `UseExceptionHandler`, `UseHsts`, `UseHttpsRedirection` қосылған; Developer Exception Page тек Development-те жұмыс істейді.
- CUD әрекеттері (қосу, өзгерту, жою) тек `Admin` рөліне рұқсат етілген, формалар antiforgery токенімен қорғалған.
- Жүктелген суреттер `wwwroot/uploads` бумасында сақталады және сілтемесін білетін адамға ашық. Жеке деректері бар суреттер үшін бұл қолайлы емес.
- Өздігінен тіркелген кез келген пайдаланушы студенттер тізімін (email-дарымен) көре алады. Нақты жүйеде бұл шектелуі керек.
- Тіркелгенде email растау өшірілген (`RequireConfirmedAccount = false`), өйткені email жіберу қызметі қосылмаған.

## Жоба құрылымы

```
Controllers/    HomeController, StudentsController
Data/           ApplicationDbContext, SeedData
Models/         Student, StudentListViewModel, ErrorViewModel
Views/          Razor беттері
wwwroot/        статикалық файлдар, uploads/
Program.cs      қосымшаны баптау
```
