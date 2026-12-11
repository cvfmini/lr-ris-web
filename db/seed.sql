-- ============================================================================
-- Дисциплина: РИС и Web-приложения (КГЭУ, 2026/2027)
-- Студент: Гайнуллин Айназ Азатович (ТРИС-2-23)
-- Тема: Информационная система управления заявками на поверку приборов КИПиА
-- База данных: tatenergo_kip
-- Файл: seed.sql (ЛР9 - начальное наполнение тестовыми данными)
-- ============================================================================

-- Очистка существующих данных перед наполнением
TRUNCATE TABLE instrument_requests, users, workshops RESTART IDENTITY CASCADE;
ALTER SEQUENCE request_number_seq RESTART WITH 101;

-- 1. Наполнение справочника производственных цехов
INSERT INTO workshops (id, code, name, building) VALUES
(1, 'KTC-1', 'Котельный цех №1', 'Главный корпус, котельное отделение, отм. 0.000'),
(2, 'TTC-1', 'Турбинный цех №1', 'Главный корпус, турбинное отделение, отм. 9.600'),
(3, 'ETC-1', 'Электротехнический цех', 'ОРУ-110/220 кВ, центральный щит управления'),
(4, 'XTC-1', 'Химический цех (ХВО)', 'Корпус водоподготовки и химводоочистки');

SELECT setval('workshops_id_seq', (SELECT MAX(id) FROM workshops));

-- 2. Наполнение пользователей (пароли захэшированы по стандарту ASP.NET Identity PasswordHasher)
INSERT INTO users (id, username, password_hash, full_name, role) VALUES
(1, 'dispatcher1', 'AQAAAAEAACcQAAAAECFh6zjEAFj/GQ+xTkuqe2uHek3yBobRTroq1mGmxzbLBXCGKyXOeZbw5qrhp59qzw==', 'Сабиров И.А. (Диспетчер КТЦ-1)', 'Dispatcher'),
(2, 'metrologist1', 'AQAAAAEAACcQAAAAELP3m2hcBK3oCgQ40bhOVS7UlWRQLG0FHsohMQKlfXaibX1Qr4cud5WOtjFVsexjgw==', 'Гайнуллин А.А. (Инженер-метролог)', 'Engineer'),
(3, 'metrologist2', 'AQAAAAEAACcQAAAAEEZfvVEswYFYk6bmn9C1wixmJGA2ugAd4nCexdsLij7cWy3NbsnVCU05+idtkwZFCQ==', 'Фаттахов Р.М. (Мастер КИПиА)', 'Engineer'),
(4, 'supervisor', 'AQAAAAEAACcQAAAAELYIQQX2rgoMRlAVpnft1vK9UoX6TicPYS7ZAAkVN1nJ4TKEnuSQxt+lk3rk0z0Qqg==', 'Мингазов Д.Р. (Главный метролог)', 'Supervisor'),
(5, 'admin', 'AQAAAAEAACcQAAAAEITB/5+WmJK1KvSuurEa7uw2fdEGdP9YIOeikg1xOLvRxR2xvI78pDG3FVFwF4397Q==', 'Администратор АСУ ТП', 'Admin');

SELECT setval('users_id_seq', (SELECT MAX(id) FROM users));

-- 3. Наполнение демонстрационных заявок (все 4 статуса жизненного цикла)
INSERT INTO instrument_requests (id, number, title, description, workshop_id, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
(1, 101, 'Манометр питательного узла МП-4У (поз. М-101)', 'Плановая периодическая поверка на образцовом грузопоршневом манометре МП-60. Диапазон 0-16 МПа.', 1, 'New', 1, NULL, CURRENT_TIMESTAMP - INTERVAL '3 days', CURRENT_TIMESTAMP - INTERVAL '3 days'),

(2, 102, 'Датчик разности давлений Метран-150 (поз. ДР-204)', 'Внеплановая калибровка расходомера перегретого пара турбины ТГ-1. Погрешность превысила 0.5%.', 2, 'InProgress', 1, 2, CURRENT_TIMESTAMP - INTERVAL '2 days', CURRENT_TIMESTAMP - INTERVAL '1 day'),

(3, 103, 'Термометр сопротивления ТСП-0879 (поз. ТС-305)', 'Государственная поверка датчика температуры статора турбогенератора. Метрологические испытания завершены успешно.', 3, 'Closed', 1, 2, CURRENT_TIMESTAMP - INTERVAL '5 days', CURRENT_TIMESTAMP - INTERVAL '4 days'),

(4, 104, 'pH-метр промышленный ПХ-101 (поз. АХ-402)', 'Заявка отозвана в связи с переносом профилактических работ в химическом отделении на следующий квартал.', 4, 'Cancelled', 1, NULL, CURRENT_TIMESTAMP - INTERVAL '1 day', CURRENT_TIMESTAMP - INTERVAL '12 hours');

SELECT setval('instrument_requests_id_seq', (SELECT MAX(id) FROM instrument_requests));
SELECT setval('request_number_seq', (SELECT MAX(number) FROM instrument_requests));
