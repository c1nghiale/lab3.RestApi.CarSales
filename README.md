# CarSalesApi — REST API для продажи авто

## Структура БД

```
Brand (1) ──────── (many) Car (many) ──────── (many) Buyer
                              └────── Sale ──────┘
                                  (связующая таблица)
```

**Связи:**
- `Brand → Cars` — один ко многим (у одного бренда много авто)
- `Cars ↔ Buyers` — многие ко многим через таблицу `Sales`

---

## Запуск

```bash
# 1. Восстановить зависимости
dotnet restore

# 2. Создать и применить миграцию
dotnet ef migrations add InitialCreate
dotnet ef database update

# 3. Запустить сервер
dotnet run
```

API будет доступен на: `https://localhost:5001` / `http://localhost:5000`

---

## Эндпоинты

### Бренды `/api/brands`
| Метод  | URL              | Действие         |
|--------|------------------|------------------|
| GET    | /api/brands      | Список брендов   |
| GET    | /api/brands/{id} | Бренд по ID      |
| POST   | /api/brands      | Создать бренд    |
| PUT    | /api/brands/{id} | Обновить бренд   |
| DELETE | /api/brands/{id} | Удалить бренд    |

### Автомобили `/api/cars`
| Метод  | URL           | Действие           |
|--------|---------------|--------------------|
| GET    | /api/cars     | Список авто        |
| GET    | /api/cars/{id}| Авто по ID         |
| POST   | /api/cars     | Создать авто       |
| PUT    | /api/cars/{id}| Обновить авто      |
| DELETE | /api/cars/{id}| Удалить авто       |

### Покупатели `/api/buyers`
| Метод  | URL              | Действие             |
|--------|------------------|----------------------|
| GET    | /api/buyers      | Список покупателей   |
| GET    | /api/buyers/{id} | Покупатель по ID     |
| POST   | /api/buyers      | Создать покупателя   |
| PUT    | /api/buyers/{id} | Обновить покупателя  |
| DELETE | /api/buyers/{id} | Удалить покупателя   |

### Продажи `/api/sales` (многие ко многим)
| Метод  | URL              | Действие           |
|--------|------------------|--------------------|
| GET    | /api/sales       | Список продаж      |
| GET    | /api/sales/{id}  | Продажа по ID      |
| POST   | /api/sales       | Оформить продажу   |
| PUT    | /api/sales/{id}  | Обновить продажу   |
| DELETE | /api/sales/{id}  | Удалить продажу    |

---

## Примеры запросов (curl)

```bash
# Создать бренд
curl -X POST http://localhost:5000/api/brands \
  -H "Content-Type: application/json" \
  -d '{"name": "Mercedes", "country": "Germany"}'

# Создать автомобиль
curl -X POST http://localhost:5000/api/cars \
  -H "Content-Type: application/json" \
  -d '{"model": "C300", "year": 2024, "price": 45000, "color": "Silver", "brandId": 1}'

# Создать покупателя
curl -X POST http://localhost:5000/api/buyers \
  -H "Content-Type: application/json" \
  -d '{"fullName": "Иван Петров", "email": "ivan@mail.ru", "phone": "+7-900-123-45-67"}'

# Оформить продажу (связь многие ко многим)
curl -X POST http://localhost:5000/api/sales \
  -H "Content-Type: application/json" \
  -d '{"carId": 1, "buyerId": 1, "finalPrice": 44500}'
```
