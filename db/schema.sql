-- ============================================================================
-- Дисциплина: РИС и Web-приложения (КГЭУ, 2026/2027)
-- Студент: Гайнуллин Айназ Азатович (ТРИС-2-23)
-- Тема: Информационная система управления заявками на поверку приборов КИПиА
-- База данных: tatenergo_kip
-- Файл: schema.sql (ЛР9 - схема базы данных)
-- ============================================================================

DROP TABLE IF EXISTS instrument_requests CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS workshops CASCADE;
DROP SEQUENCE IF EXISTS request_number_seq;

-- 1. Справочник производственных цехов ТЭЦ
CREATE TABLE workshops (
    id SERIAL PRIMARY KEY,
    code VARCHAR(30) NOT NULL UNIQUE,
    name VARCHAR(120) NOT NULL,
    building VARCHAR(100) NOT NULL
);

-- 2. Пользователи и системные роли
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    full_name VARCHAR(120) NOT NULL,
    role VARCHAR(30) NOT NULL,
    CONSTRAINT chk_user_role CHECK (role IN ('Dispatcher', 'Engineer', 'Supervisor', 'Admin'))
);

-- Последовательность для формирования сквозных номеров заявок
CREATE SEQUENCE request_number_seq START WITH 101 INCREMENT BY 1;

-- 3. Главная таблица: заявки на поверку и ТО КИПиА
CREATE TABLE instrument_requests (
    id SERIAL PRIMARY KEY,
    number INTEGER NOT NULL UNIQUE DEFAULT nextval('request_number_seq'),
    title VARCHAR(120) NOT NULL,
    description TEXT NOT NULL,
    workshop_id INTEGER NOT NULL REFERENCES workshops(id) ON DELETE RESTRICT,
    status VARCHAR(20) NOT NULL DEFAULT 'New',
    created_by_user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    assignee_user_id INTEGER NULL REFERENCES users(id) ON DELETE SET NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    
    -- Ограничения целостности
    CONSTRAINT chk_req_title_length CHECK (char_length(trim(title)) >= 5),
    CONSTRAINT chk_req_desc_length CHECK (char_length(trim(description)) >= 10),
    CONSTRAINT chk_req_status CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled'))
);

-- Индексы для оптимизации выборок и фильтрации
CREATE INDEX idx_instrument_requests_status ON instrument_requests(status);
CREATE INDEX idx_instrument_requests_workshop ON instrument_requests(workshop_id);
CREATE INDEX idx_instrument_requests_assignee ON instrument_requests(assignee_user_id);
CREATE INDEX idx_instrument_requests_created_at ON instrument_requests(created_at DESC);
