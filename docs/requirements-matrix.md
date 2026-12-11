# Матрица требований и трассируемости

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Гайнуллин Айназ Азатович · Группа: ТРИС-2-23  
Тема: Информационная система управления заявками на поверку и техническое обслуживание приборов КИПиА

---

| Идентификатор требования | Описание требования | Сущность в модели данных (БД) | Метод и путь REST API | Компонент интерфейса (Vue) |
|---|---|---|---|---|
| **ФТ-1** | Создание новой заявки с выбором цеха и валидацией полей | Таблица `instrument_requests`, внешняя ссылка `workshop_id` | `POST /api/instrument-requests` | `RequestNew.vue` |
| **ФТ-2** | Генерация человекочитаемого номера заявки | Колонка `number INTEGER UNIQUE` в таблице `instrument_requests` | `POST /api/instrument-requests` (генерация на сервере) | `RequestList.vue` (колонка №) |
| **ФТ-3** | Назначение инженера-метролога при сохранении статуса `New` | Колонка `assignee_user_id` таблицы `instrument_requests` | `PATCH /api/instrument-requests/{id}/assignee` | `RequestTable.vue` (кнопка и селект «Назначить») |
| **ФТ-4** | Фильтрация реестра по исполнителю для роли метролога | Внешний ключ `assignee_user_id` | `GET /api/instrument-requests` | `RequestList.vue` |
| **ФТ-5** | Перевод заявки в статус `InProgress` («В работу») | Колонка `status` со значением `'InProgress'` | `PATCH /api/instrument-requests/{id}/status` | `RequestTable.vue` (кнопка «В работу») |
| **ФТ-6** | Завершение поверки и перевод в статус `Closed` | Колонка `status` со значением `'Closed'` | `PATCH /api/instrument-requests/{id}/status` | `RequestTable.vue` (кнопка «Завершить») |
| **ФТ-7** | Запрет перевода чужих заявок и прыжков статусов | `CHECK (status IN (...))` + проверка прав в сервисе | `PATCH /api/instrument-requests/{id}/status` | Серверная валидация, код 403 / 409 |
| **ФТ-8** | Отмена заявки диспетчером | Колонка `status` со значением `'Cancelled'` | `PATCH /api/instrument-requests/{id}/status` | `RequestTable.vue` (кнопка «Отменить») |
| **ФТ-9** | Сводный мониторинг всех цехов для главного метролога | Вся таблица `instrument_requests` + JOIN `workshops` | `GET /api/instrument-requests` | `RequestList.vue` (фильтры цехов и статусов) |
| **ФТ-10** | Защита от неавторизованного доступа (401) | Таблица `users`, заголовок Authorization Bearer | Промежуточное ПО ASP.NET Core JWT | `session.js`, редирект на `/login` |
| **ФТ-11** | Защита от действий вне полномочий роли (403) | Колонка `role` в таблице `users` | Фильтры `[Authorize(Roles = "...")]` | Скрытие недоступных кнопок и 403 от сервера |
| **НФТ-1** | Персистентность при перезапуске сервера | Таблицы `instrument_requests`, `workshops`, `users` в PostgreSQL | Подключение EF Core через `ConnectionStrings:Default` | Данные остаются неизменными после рестарта |
