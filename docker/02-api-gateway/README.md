# 2. API Gateway + Microservice

Nginx перенаправляє `GET /api/info` на `GET /info` сервісу Flask за адресою `service-a:8000`. Обидва сервіси підключені до мережі bridge та збираються з власних Dockerfile. Порт Service A доступний усередині мережі Compose.

## Запуск і демонстрація

У цій папці виконайте:

```bash
cp .env.example .env
docker compose up --build --wait
curl -fsS http://localhost/api/info
docker compose ps
docker logs --tail 15 "$(docker compose ps -q gateway)"
docker logs --tail 15 "$(docker compose ps -q service-a)"
```

Очікувана відповідь:

```json
{"service":"service-a","status":"ok"}
```

За замовчуванням шлюз використовує порт `80`. Якщо цей порт зайнятий або недоступний поточному користувачу, встановіть `GATEWAY_PORT=8082` у `.env` і відкрийте `http://localhost:8082/api/info`.

## Фрагмент журналу

Один запит до шлюзу з'явився у журналах обох контейнерів.

```text
gateway    … "GET /api/info HTTP/1.1" 200 38
service-a  … "GET /info HTTP/1.1" 200 -
```
