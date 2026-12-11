# ris-web-2026

Лабораторные работы по дисциплине «Разработка информационных систем и Web-приложений» (РИС и Web · КГЭУ · 2026/2027).

- **Тема:** Информационная система управления заявками на поверку и техническое обслуживание приборов КИПиА (контрольно-измерительных приборов и автоматики).
- **Организация:** АО «Татэнерго» (филиал Казанская ТЭЦ-1 / Служба измерений, наладки и испытаний).
- **Студент:** Гайнуллин Айназ Азатович, группа ТРИС-2-23.
- **Стек:** Vue 3 + Vite + ASP.NET Core 8 Web API + PostgreSQL 15+.
- **Статус темы:** на утверждении.

---

## Описание системы и предметная область

Информационная система предназначена для автоматизации учета и контроля выполнения заявок на поверку, калибровку и техническое обслуживание контрольно-измерительных приборов технологических участков (цехов) Казанской ТЭЦ-1.

**Основной бизнес-процесс:**
1. **Диспетчер технологического цеха / инженер ПТО** регистрирует заявку на поверку/ТО прибора, указывая цех (`workshopId`), наименование прибора/заголовок (`title`) и подробное описание параметров работы (`description`). Заявка получает статус `New`.
2. Диспетчер цеха назначает ответственного **инженера-метролога / мастера КИПиА** (статус остается `New`, фиксируется `assigneeUserId`).
3. Назначенный **инженер-метролог** видит заявку в своем реестре, принимает ее в работу (`New` → `InProgress`) и после завершения метрологических испытаний закрывает (`InProgress` → `Closed`).
4. При необходимости отзыва заявка может быть отменена (`New`/`InProgress` → `Cancelled`).
5. **Главный метролог / начальник службы** имеет доступ к сводному мониторингу всех цехов станции.

---

## Структура репозитория

```text
ris-web-2026/
├── README.md                          # Главный документ репозитория
├── .gitignore                         # Исключения Git
├── db/                                # База данных PostgreSQL (ЛР9)
│   ├── schema.sql                     # Схема DDL (таблицы, связи, ограничения)
│   ├── seed.sql                       # Тестовые данные цехов, пользователей и заявок
│   └── queries.sql                    # Демонстрационные аналитические SQL-запросы
├── backend/                           # Сервер ASP.NET Core 8 Web API (ЛР7, ЛР8, ЛР10, ЛР11)
│   ├── Controllers/                   # REST-контроллеры (Requests, Workshops, Auth, Info)
│   ├── Data/                          # AppDbContext и конфигурация сущностей EF Core
│   ├── Models/                        # Доменные сущности (InstrumentRequest, Workshop, User)
│   ├── Dtos/                          # DTO запросов и ответов API
│   ├── Services/                      # Бизнес-логика и хранилище
│   ├── Auth/                          # Аутентификация JWT / хэширование паролей
│   ├── Migrations/                    # Миграции Entity Framework Core
│   └── appsettings.json               # Базовая конфигурация приложения
├── frontend/                          # Клиентское приложение Vue 3 (ЛР3, ЛР4, ЛР5, ЛР6, ЛР11)
│   ├── src/
│   │   ├── api/                       # API-клиент (fetch, обработка состояний и ошибок)
│   │   ├── auth/                      # Управление сессией и токеном доступа
│   │   ├── components/                # Компоненты UI (шапка, таблица заявок, фильтры)
│   │   ├── pages/                     # Страницы (список заявок, создание, авторизация)
│   │   └── router.js                  # Маршрутизация Vue Router
│   ├── package.json
│   └── vite.config.js
└── docs/                              # Документация и отчеты по всем лабораторным работам
    ├── project-proposal.md            # ЛР1: Заявка на тему (12 критериев, ВКР)
    ├── lab-01-requirements.md         # ЛР1: Техническое задание
    ├── architecture.md                # ЛР2: Трехуровневая архитектура системы
    ├── data-model.md                  # ЛР2: Модель данных, ER-диаграмма, нормализация 3НФ
    ├── api-contract.md                # ЛР2: Спецификация REST API контракта
    ├── requirements-matrix.md         # ЛР2: Матрица трассируемости требований
    ├── role-matrix.md                 # ЛР11: Матрица ролей и разграничения доступа
    ├── acceptance-check.md            # ЛР12: План и результаты приемочного тестирования
    ├── known-defects.md               # ЛР12: Журнал дефектов и проверочных критериев
    ├── predefense-check.md            # ЛР13: Чеклист предзащиты и тайминг доклада
    ├── kursovaya-zapiska.md           # ЛР13: Шаблон пояснительной записки курсовой работы
    ├── api-collection/                # Коллекция запросов Postman (ЛР8)
    └── reports/                       # Отчеты по лабораторным работам (ЛР3–ЛР13)
        ├── lab-03.md ... lab-13.md
```

---

## Стек и системные адреса

- Frontend: Vue 3, Vite, Vue Router 4 (`http://localhost:5173`)
- Backend Web API: ASP.NET Core 8.0, C# (`http://localhost:5000`)
- Swagger UI (Development): `http://localhost:5000/swagger`
- СУБД: PostgreSQL 15+ (`127.0.0.1:5432`, БД `tatenergo_kip`)

---

## Учетные записи для проверки (ЛР11)

| Логин | Пароль | Роль | Описание |
|---|---|---|---|
| `dispatcher1` | `Kip2026!Disp` | Диспетчер цеха | Создание заявок, выбор цеха, назначение инженера |
| `metrologist1`| `Kip2026!Metro1`| Инженер-метролог | Исполнитель (берет в работу, закрывает заявки) |
| `metrologist2`| `Kip2026!Metro2`| Инженер-метролог | Второй исполнитель (проверка изоляции заявок) |
| `supervisor`  | `Kip2026!Super` | Главный метролог | Просмотр всех заявок станции |
| `admin`       | `Kip2026!Admin` | Администратор | Полный доступ и сброс назначений |

---

## Порядок запуска для локальной проверки

### 1. Подготовка базы данных PostgreSQL
В PowerShell выполните:
```powershell
# Запуск psql (укажите ваш пароль к postgres при запросе):
& "C:\Program Files\PostgreSQL\15\bin\createdb.exe" -U postgres -h 127.0.0.1 -p 5432 tatenergo_kip
& "C:\Program Files\PostgreSQL\15\bin\psql.exe" -U postgres -h 127.0.0.1 -p 5432 -d tatenergo_kip -f .\db\schema.sql
& "C:\Program Files\PostgreSQL\15\bin\psql.exe" -U postgres -h 127.0.0.1 -p 5432 -d tatenergo_kip -f .\db\seed.sql
```

### 2. Запуск Backend API
```powershell
cd backend
dotnet restore
dotnet user-secrets set "ConnectionStrings:Default" "Host=127.0.0.1;Port=5432;Database=tatenergo_kip;Username=postgres;Password=ВАШ_ПАРОЛЬ_POSTGRES"
dotnet user-secrets set "Jwt:SigningKey" "SuperSecretKeyForTatenergoKip2026SystemMinimum64BytesLongRequiredByJwtAlgorithm123456"
dotnet run --launch-profile http
```
Сервер будет доступен по адресу `http://localhost:5000`, спецификация Swagger — `http://localhost:5000/swagger`.

### 3. Запуск Frontend
В отдельном окне PowerShell:
```powershell
cd frontend
npm install
npm run dev
```
Откройте браузер по адресу `http://localhost:5173`.

---

## Публикация и сдача преподавателю (после личной проверки)

1. Создайте **приватный** репозиторий на GitHub: `https://github.com/AJnaz/ris-web-2026`
2. Отправьте коммиты в удаленный репозиторий:
   ```powershell
   git remote add origin https://github.com/AJnaz/ris-web-2026.git
   git branch -M main
   git push -u origin main
   ```
3. Добавьте преподавателя в Collaborators:
   - В репозитории GitHub перейдите в **Settings → Collaborators**
   - Нажмите **Add people** и введите логин: `martitrofan`
   - Отправьте приглашение с ролью Collaborator
4. Отправьте ссылку на репозиторий через форму на сайте курса:
   `https://martitrofan.github.io/ris-web-labs-2026/#/`
