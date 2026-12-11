# 1. Web + Database

Flask обробляє `GET /users` і читає таблицю `users` з PostgreSQL. Сервіс знаходить БД за іменем `db` у спільній мережі bridge. Налаштування підключення надходять через змінні `DB_*`, а PostgreSQL отримує `POSTGRES_*` з локальної конфігурації.

## Запуск і перевірка

У цій папці виконайте:

```bash
cp .env.example .env
docker compose up --build --wait
curl -fsS http://localhost:8081/users
docker compose ps
docker logs --tail 15 "$(docker compose ps -q web)"
docker logs --tail 15 "$(docker compose ps -q db)"
```

Приклад одного запису з відповіді:

```json
{"id":1,"name":"Ivan","email":"ivan@example.com"}
```

Змінна `WEB_PORT` задає локальний порт, стандартно `8081`. Образ PostgreSQL 17 виконує `db/init.sql` під час першої ініціалізації. Іменований том `db-data` зберігає записи після `docker compose down`. [Ініціалізація та збереження даних PostgreSQL у Docker](https://docs.docker.com/guides/postgresql/immediate-setup-and-data-persistence/).

## Фрагмент журналу

```text
web  … "GET /users HTTP/1.1" 200 -
db   … database system is ready to accept connections
```
