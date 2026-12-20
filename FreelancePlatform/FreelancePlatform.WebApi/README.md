# FreelancePlatform.WebApi

ASP.NET Core Web API для микросервиса фриланс-биржи.

## Что реализовано

- регистрация и вход пользователей;
- хеширование паролей PBKDF2-HMAC-SHA256;
- JWT-аутентификация и авторизация по ролям Client/Freelancer;
- просмотр пользователей, заказов и отзывов;
- создание заказов, откликов и контрактов;
- принятие и отклонение откликов владельцем заказа;
- завершение контракта владельцем заказа;
- добавление навыков, портфолио и отзывов;
- единый ответ ProblemDetails для ошибок.

Swagger не подключён. Для ручной проверки используется файл `FreelancePlatform.WebApi.http`.

## Настройка PowerShell

В корне репозитория выполните:

```powershell
$env:FREELANCEPLATFORM_CONNECTION_STRING = "Host=localhost;Port=5433;Database=FreelancePlatform;Username=postgres;Password=YOUR_PASSWORD"
$env:Jwt__Issuer = "FreelancePlatform"
$env:Jwt__Audience = "FreelancePlatform.WebApi"
$env:Jwt__SigningKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
```

Переменные нужно задавать в том же окне PowerShell, из которого запускаются миграции и API. Не сохраняйте реальные пароли и JWT-ключи в Git.

## Применение миграции последовательности ID

Сначала восстановите зависимости:

```powershell
dotnet restore .\FreelancePlatform\FreelancePlatform.ConsoleDemo\FreelancePlatform.ConsoleDemo.slnx
```

Затем примените миграции:

```powershell
dotnet ef database update --project .\FreelancePlatform\FreelancePlatform.Infrastructure.EntityFramework\FreelancePlatform.Infrastructure.EntityFramework.csproj --startup-project .\FreelancePlatform\FreelancePlatform.WebApi\FreelancePlatform.WebApi.csproj --context ApplicationDbContext
```

Команда использует существующую переменную `FREELANCEPLATFORM_CONNECTION_STRING` через `ApplicationDbContextFactory`.

## Запуск

```powershell
dotnet run --project .\FreelancePlatform\FreelancePlatform.WebApi\FreelancePlatform.WebApi.csproj
```

- HTTP: `http://localhost:5080`
- HTTPS: `https://localhost:7080`
- Health: `/health`

## Проверка

Сценарий проверки отзывов:

1. Зарегистрируйте заказчика и исполнителя с разными адресами Email.
2. Создайте заказ от имени заказчика.
3. Создайте отклик от имени исполнителя.
4. Примите отклик от имени заказчика. В ответе будет `contractId`.
5. Завершите контракт от имени заказчика.
6. Откройте `GET /api/users` и скопируйте GUID исполнителя из поля `id`.
7. Отправьте `POST /api/contracts/{contractId}/reviews` с JWT заказчика и этим GUID в `targetUserId`.
8. Для встречного отзыва используйте JWT исполнителя и GUID заказчика. Рейтинг и комментарий можно задать независимо.

Важно: `ReviewerId` берётся API из JWT. В JSON передаётся только `targetUserId` второго участника контракта. Оба ID должны быть GUID из текущей базы данных. Числа вроде `2` не подходят. Отзыв можно создать только после завершения контракта, а один участник может оставить по нему только один отзыв.

Откройте `FreelancePlatform.WebApi.http` в Visual Studio и отправляйте запросы по порядку. После регистрации скопируйте `accessToken` в соответствующую переменную. После создания заказа, отклика и контракта подставьте возвращённые ID.

Для защищённых операций используйте:
- роль `Client`: создание заказа, принятие/отклонение отклика и завершение контракта;
- роль `Freelancer`: создание отклика, добавление навыков и портфолио;
- обе роли: добавление отзыва, если пользователь является участником контракта.
