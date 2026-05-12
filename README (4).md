# Shop REST API

## Запуск

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Swagger: http://localhost:5000/swagger

## Endpoints

| Метод | URL | Опис |
|---|---|---|
| GET | /api/customers | Всі покупці |
| GET | /api/customers/{id} | Покупець за ID |
| POST | /api/customers | Створити покупця |
| PUT | /api/customers/{id} | Оновити покупця |
| DELETE | /api/customers/{id} | Видалити покупця |
| GET | /api/categories | Всі категорії |
| POST | /api/categories | Створити категорію |
| PUT | /api/categories/{id} | Оновити категорію |
| DELETE | /api/categories/{id} | Видалити категорію |
| GET | /api/products | Всі товари |
| GET | /api/products/category/{id} | Товари за категорією |
| POST | /api/products | Створити товар |
| PUT | /api/products/{id} | Оновити товар |
| DELETE | /api/products/{id} | Видалити товар |
| GET | /api/orders | Всі замовлення |
| GET | /api/orders/customer/{id} | Замовлення покупця |
| POST | /api/orders | Створити замовлення |
| PUT | /api/orders/{id} | Оновити замовлення |
| DELETE | /api/orders/{id} | Видалити замовлення |
| GET | /api/orders/{id}/items | Позиції замовлення |
| POST | /api/orders/{id}/items | Додати позицію |
| PUT | /api/orders/{id}/items/{itemId} | Оновити позицію |
| DELETE | /api/orders/{id}/items/{itemId} | Видалити позицію |
| GET | /api/reviews | Всі відгуки |
| GET | /api/reviews/product/{id} | Відгуки на товар |
| POST | /api/reviews | Створити відгук |
| PUT | /api/reviews/{id} | Оновити відгук |
| DELETE | /api/reviews/{id} | Видалити відгук |
