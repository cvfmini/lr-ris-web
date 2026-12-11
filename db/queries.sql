-- ============================================================================
-- Дисциплина: РИС и Web-приложения (КГЭУ, 2026/2027)
-- Студент: Гайнуллин Айназ Азатович (ТРИС-2-23)
-- Тема: Информационная система управления заявками на поверку приборов КИПиА
-- База данных: tatenergo_kip
-- Файл: queries.sql (ЛР9 - демонстрационные SQL-запросы)
-- ============================================================================

-- Запрос 1: Фильтрация заявок по статусу и цеху (активные заявки в работе)
SELECT 
    r.number AS "№ Заявки",
    r.title AS "Прибор",
    r.status AS "Статус",
    w.name AS "Цех",
    u_creator.full_name AS "Заявитель"
FROM instrument_requests r
JOIN workshops w ON r.workshop_id = w.id
JOIN users u_creator ON r.created_by_user_id = u_creator.id
WHERE r.status = 'InProgress' AND w.code = 'TTC-1';

-- Запрос 2: Сортировка заявок по дате создания (новые первыми)
SELECT 
    r.id AS "ID",
    r.number AS "№",
    r.title AS "Наименование прибора",
    r.status AS "Статус",
    r.created_at AS "Дата подачи"
FROM instrument_requests r
ORDER BY r.created_at DESC;

-- Запрос 3: JOIN таблиц заявок, цехов и пользователей (полная сводка для диспетчера)
SELECT 
    r.number AS "№",
    r.title AS "Позиция КИПиА",
    w.name AS "Технологический цех",
    w.building AS "Корпус/отметка",
    r.status AS "Статус",
    u_creator.full_name AS "Диспетчер",
    COALESCE(u_assignee.full_name, 'Не назначен') AS "Ответственный метролог"
FROM instrument_requests r
JOIN workshops w ON r.workshop_id = w.id
JOIN users u_creator ON r.created_by_user_id = u_creator.id
LEFT JOIN users u_assignee ON r.assignee_user_id = u_assignee.id
ORDER BY r.number;

-- Запрос 4: GROUP BY и агрегатные функции (сводная статистика заявок по цехам ТЭЦ)
SELECT 
    w.name AS "Цех",
    COUNT(r.id) AS "Всего заявок",
    COUNT(CASE WHEN r.status = 'New' THEN 1 END) AS "Новых",
    COUNT(CASE WHEN r.status = 'InProgress' THEN 1 END) AS "В работе",
    COUNT(CASE WHEN r.status = 'Closed' THEN 1 END) AS "Закрыто",
    COUNT(CASE WHEN r.status = 'Cancelled' THEN 1 END) AS "Отменено"
FROM workshops w
LEFT JOIN instrument_requests r ON w.id = r.workshop_id
GROUP BY w.id, w.name
ORDER BY "Всего заявок" DESC;

-- Запрос 5: Проверка ограничения целостности (CHECK constraint)
-- Закомментированный запрос ниже вызовет ошибку ограничения status_check:
-- INSERT INTO instrument_requests (title, description, workshop_id, status, created_by_user_id) 
-- VALUES ('Некорректный статус', 'Тестирование недопустимого статуса', 1, 'Done', 1);
