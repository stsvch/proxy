# Nginx reverse proxy with .NET backends

Пример инфраструктуры, где nginx выступает reverse-proxy перед несколькими .NET API. Поддомены мультиплексируются через `map` и направляются на разные upstream-ы.

## Состав
- **nginx** — один входной reverse proxy (`nginx/conf.d/reverse-proxy.conf`).
- **public_api** — минимальный .NET 8 API для публичных вызовов (`services/public`).
- **admin_api** — минимальный .NET 8 API для административных вызовов (`services/admin`).

## Быстрый старт
1. Требуются Docker и Docker Compose.
2. Запустите сборку и старт сервисов:
   ```bash
   docker compose up --build
   ```
3. Используйте домены, резолвящиеся в `127.0.0.1`. Удобно применять `localtest.me`, например:
   ```bash
   curl -H "Host: api.localtest.me" http://127.0.0.1:8080/
   curl -H "Host: admin.localtest.me" http://127.0.0.1:8080/
   # wildcard-поддомены (*.apps.localtest.me) тоже уйдут в public_api
   curl -H "Host: tenant1.apps.localtest.me" http://127.0.0.1:8080/health
   ```

## Как работает маршрутизация
- `map $host $upstream_name` назначает upstream в зависимости от поддомена (api → `public_api`, admin → `admin_api`, все `*.apps.localtest.me` → `public_api`).
- Один `server`-блок слушает 80 порт и использует переменную `$upstream_name` в `proxy_pass`, что обеспечивает мультиплексирование без дублирования конфигурации.
- В backend передаются типичные заголовки (`X-Real-IP`, `X-Forwarded-*`).

## Проверка состояний
- `/healthz` на nginx: отвечает `nginx-ok` (не проксируется).
- `/health` на каждом API: отвечает текстом `*-api-ok`, что удобно для `depends_on` и внешних мониторингов.

## Структура
```
docker-compose.yml          # описывает nginx и два .NET сервиса
nginx/conf.d/reverse-proxy.conf  # маршруты, upstream-ы и заголовки
services/public/            # публичный API + Dockerfile
services/admin/             # админский API + Dockerfile
```
