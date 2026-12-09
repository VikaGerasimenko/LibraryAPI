# REST API «Электронная библиотека»

## Назначение проекта
Представляет собой REST API для ведения каталога книг. Реализованы CRUD-операции, поиск по названию и автору, фильтрация по жанру и году, а также пагинация.

## Стек технологий
- Язык: C# (.NET 10)
- Фреймворк: ASP.NET Core Web API
- ORM: Entity Framework Core
- База данных: SQLite

## Зависимости
- Microsoft.EntityFrameworkCore.Sqlite
- Microsoft.EntityFrameworkCore.Design
- Swashbuckle.AspNetCore

## Инструкция по запуску
1. Установите .NET SDK.
2. Восстановите зависимости:
   `dotnet restore`
3. Примените миграции к базе данных:
   `dotnet ef database update`
4. Запустите сервер:
   `dotnet run`
5. Перейдите в Swagger для тестирования API по адресу: `http://localhost:<порт>/swagger`

## Примеры запросов
- `GET /api/books?page=1&pageSize=5` — получить первую страницу (5 книг).
- `GET /api/books?author=Толстой` — поиск по автору.
- `POST /api/books` — добавить книгу (требуется JSON body).
- `DELETE /api/books/1` — удалить книгу с ID 1.
