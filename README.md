# AKFilms: онлайн-кінотеатр

Вебзастосунок онлайн-кінотеатру: каталог фільмів, сеанси, коментарі, пропозиції фільмів, користувачі з ролями, підписки з рівнями доступу та оплата через Stripe (тестовий режим).

Складається з двох частин:
- **API** на ASP.NET Core (.NET 10) з EF Core, Identity і JWT, Swagger на `http://localhost:5199/swagger`.
- **Frontend** на React 19 + Vite на `http://localhost:5173`.

## Реалізований функціонал

### Автентифікація та користувачі
- Реєстрація, вхід по логіну або email, паролі зберігаються як хеші (ASP.NET Core Identity).
- JWT access-токен (60 хвилин) і refresh-токен (14 днів) з ротацією: кожне оновлення видає нову пару, старий токен відкликається.
- Повторне використання відкликаного refresh-токена закриває всю сесію. Вихід (`logout`) відкликає сесію.
- У БД зберігаються лише SHA-256 хеші refresh-токенів.
- Ролі `User`, `Manager`, `Admin`. Адміністратор і менеджер створюються при старті з налаштувань (див. нижче).
- Профіль поточного користувача: перегляд з ролями, редагування (ім'я для показу, ім'я, прізвище, телефон, місто, улюблений жанр), зміна пароля з перевіркою поточного.
- Адмін-панель (`/api/AdminUsers`, лише `Admin`): список користувачів, пошук за іменем або email, перегляд за ID, додавання і зняття ролей. Адмін не може зняти роль `Admin` у себе.

### Фільми та сеанси
- Каталог фільмів: перегляд, пошук (назва, жанр, рік, країна, ключове слово), додавання і редагування (`Manager`, `Admin`), видалення (`Admin`).
- Публікація: нові фільми створюються неопублікованими, публікує `Manager` або `Admin` (`PATCH .../publication`). Неопубліковані фільми для звичайних користувачів приховані.
- Сеанси фільмів: створення, редагування, видалення з перевіркою часу (час у UTC).
- Коментарі до фільмів: для авторизованих користувачів, редагування і видалення власних.
- Пропозиції фільмів: користувач пропонує фільм, `Manager` або `Admin` приймає чи відхиляє (рішення можна прийняти один раз).

### Імпорт з TMDB
- `GET /api/Tmdb/search?query=...` — пошук фільмів у The Movie Database (для `Manager` і `Admin`).
- `POST /api/Tmdb/import` — імпорт вибраного фільму в локальну БД. Повторний імпорт повертає наявний запис, дубліката не створюється.

### Підписки та рівні доступу
- Тарифи: **Free** (безкоштовний контент), **Standard** (безкоштовний і стандартний), **Premium** (усе). Ціна і тривалість зберігаються в БД і визначаються на сервері.
- Кожен фільм має мінімальний рівень підписки (`requiredTier`).
- Одна активна підписка на користувача. Продовження додає тривалість до залишку, тож невикористані дні не втрачаються. Після закінчення терміну доступний лише Free.
- Посилання на відео (`movieUrl`) видається лише тоді, коли рівень підписки дозволяє перегляд.
- Оплата через Stripe Checkout (тестовий режим): оплата підтверджується на сервері, а повторні повідомлення про одну оплату не продовжують підписку вдруге.

### Архітектура та технології
- Багатошарова архітектура: `WebApplication1` (API) → `Cinema.Business` → `Cinema.DataAccess` → `Cinema.Domain`.
- EF Core (SQL Server LocalDB), міграції, Dependency Injection.
- DTO, AutoMapper, FluentValidation.
- MediatR: команда `SubscribeCommand`, `ProcessPaidCheckoutCommand`, запити `GetPlansQuery`, `GetMySubscriptionQuery`, `GetAvailableMoviesQuery`, `GetMovieForViewerQuery`.
- Асинхронні операції з БД і зовнішніми API.
- Логування через Serilog (консоль і файли `WebApplication1/logs/`), структуровані шаблони в обробниках.
- Помилки з HTTP-статусами: 400 (валідація), 401, 403, 404, 409 (конфлікт), 502 (зовнішній сервіс недоступний).
- Frontend: вхід, каталог, сеанси, пропозиції, профіль, тарифи, моя підписка, фільми за підпискою, перегляд.

## Вимоги

- Windows, .NET 10 SDK
- SQL Server LocalDB (входить у Visual Studio)
- Node.js 20 або новіший
- Необов'язково: Stripe CLI (для webhook, див. нижче)

## Порядок запуску

### 1. Клонування
```powershell
git clone https://github.com/ArseniiKorzun/AKFilms.git
cd AKFilms
```

### 2. Налаштування секретів (user-secrets)

Секрети не зберігаються в репозиторії. Виконайте в папці `WebApplication1` (значення задає той, хто запускає):

```powershell
cd WebApplication1
dotnet user-secrets set "Jwt:Key" "ДОВГИЙ_ВИПАДКОВИЙ_РЯДОК_НЕ_МЕНШЕ_32_СИМВОЛІВ"
dotnet user-secrets set "Seed:Admin:Email" "admin@example.com"
dotnet user-secrets set "Seed:Admin:Password" "ПАРОЛЬ_АДМІНА"
dotnet user-secrets set "Seed:Manager:Email" "manager@example.com"
dotnet user-secrets set "Seed:Manager:Password" "ПАРОЛЬ_МЕНЕДЖЕРА"
dotnet user-secrets set "Tmdb:ReadAccessToken" "ТОКЕН_TMDB"
dotnet user-secrets set "Stripe:SecretKey" "sk_test_..."
dotnet user-secrets set "Stripe:WebhookSecret" "whsec_..."
cd ..
```

- `Jwt:Key` обов'язковий. Без нього входи не працюють.
- `Seed:*` створюють облікові записи адміна і менеджера при старті API. Без них адміністративні функції недоступні.
- `Tmdb:ReadAccessToken` потрібен лише для пошуку і імпорту з TMDB.
- `Stripe:*` потрібні лише для оплати. Ключі тестового режиму Stripe (`sk_test_...`) і webhook-секрет (`whsec_...`).

Значення цих секретів тут не наводяться. Їх передає відповідальна особа окремо.

### 3. База даних
```powershell
dotnet tool restore
dotnet ef database update --project Cinema.DataAccess --startup-project WebApplication1
```
Команда створює БД `Films` у LocalDB і застосовує всі міграції, включно з тарифами.

### 4. Запуск API
```powershell
dotnet run --project WebApplication1 --urls http://localhost:5199
```
Swagger: http://localhost:5199/swagger

### 5. Запуск frontend
В окремому терміналі:
```powershell
cd client
npm install
npm run dev
```
Застосунок: http://localhost:5173

### 6. Stripe (необов'язково, для повного циклу оплати)

Оплата працює без webhook: після повернення з Stripe сервер сам перевіряє оплату через Stripe API (`POST /api/Payments/confirm`). Для webhook (потрібен для обробки оплат, якщо користувач не повернувся на сайт) запускається Stripe CLI:
```powershell
stripe listen --forward-to http://localhost:5199/api/payments/stripe/webhook
```
Його `whsec_...` має відповідати `Stripe:WebhookSecret`.

## Сценарій перевірки

1. Увійдіть адміністратором (облікові дані передає відповідальна особа) на http://localhost:5173 або в Swagger через `POST /api/Auth/token`.
2. Зареєструйте звичайного користувача (`POST /api/Auth/register`) або увійдіть з наданим обліковим записом.
3. Тарифи: `GET /api/Subscriptions/plans`.
4. Оформлення: `POST /api/Payments/checkout` з `{"planId": 2}` (Standard) — відкрийте `url` з відповіді.
5. Оплата: тестова картка Stripe `4242 4242 4242 4242`, будь-яка майбутня дата, будь-які CVC і ZIP. Після повернення на сайт підписка активується.
6. Статус: `GET /api/Subscriptions/me`.
7. Фільми за підпискою: `GET /api/Subscriptions/movies`. Перегляд конкретного фільму: `GET /api/Subscriptions/movies/{id}`. Для фільму вищого рівня буде 403.
8. Адмін: створення фільму з рівнем (`requiredTier`), публікація, пошук користувачів, ролі.
9. TMDB: `GET /api/Tmdb/search?query=Dune`, потім `POST /api/Tmdb/import`.

## Структура репозиторію

| Папка | Зміст |
|---|---|
| `WebApplication1` | API: контролери, Program.cs, налаштування |
| `Cinema.Business` | Бізнес-логіка, MediatR-команди і запити, сервіси |
| `Cinema.DataAccess` | EF Core: DbContext, репозиторії, міграції |
| `Cinema.Domain` | Сутності і enum-и |
| `client` | Frontend (React + Vite) |
| `docs` | Додаткові матеріали (зокрема перевірка правил доступу) |
| `screenshot` | Скріншоти інтерфейсу |
| `відеопрезентація` | Відеодемонстрація |

## Примітки

- Оплата реалізована в тестовому режимі Stripe. Реальні гроші не списуються.
- Асинхронні способи оплати (наприклад, переказ) не обробляються.
- Адміністратори і менеджери не обходять підписку: для фільму вищого рівня їм також потрібна підписка.
- Файли логів у `WebApplication1/logs/` не потрапляють у репозиторій.
