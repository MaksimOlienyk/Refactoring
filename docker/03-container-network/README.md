# 3. Мережа з кількох контейнерів

Nginx віддає сторінку каталогу. Сторінка робить REST-запит до `/api/products` на тому ж хості. Nginx проксіює його до `backend:8000/products`. Flask підключається до PostgreSQL за мережевим іменем `db`.

## Запуск і перевірка

У цій папці виконайте:

```bash
cp .env.example .env
docker compose up --build --wait
curl -fsS http://localhost:8083/api/products
curl -fsS http://localhost:8003/products
docker compose ps
docker logs --tail 15 "$(docker compose ps -q frontend)"
docker logs --tail 15 "$(docker compose ps -q backend)"
docker logs --tail 15 "$(docker compose ps -q db)"
```

Відкрийте [каталог](http://localhost:8083/) у браузері. Він має показати три товари з PostgreSQL.

| Сервіс | Доступ |
| --- | --- |
| Frontend | `127.0.0.1:8083`, змінна `FRONTEND_PORT` |
| Backend | `127.0.0.1:8003`, змінна `BACKEND_PORT` |
| PostgreSQL | `db:5432` у мережі Compose |

Іменований том `db-data` зберігає каталог після `docker compose down`. SQL-скрипт `db/init.sql` додає початкові записи під час першої ініціалізації.

## Фрагмент журналу

```text
frontend  … "GET /api/products HTTP/1.1" 200 219
backend   … "GET /products HTTP/1.1" 200 -
db        … database system is ready to accept connections
```
