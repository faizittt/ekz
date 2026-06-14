-- Это пример структуры БД.
-- Если на экзамене нельзя использовать SQL-файл, создай эти таблицы вручную через интерфейс MS SQL Server Management Studio.

CREATE DATABASE ExamDatabase;
GO

USE ExamDatabase;
GO

-- Обязательная таблица для авторизации.
-- Название таблицы и полей должны совпадать с кодом LoginForm.cs.
CREATE TABLE Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(20) NOT NULL
);
GO

-- Пример любой рабочей таблицы.
-- Можно создать вручную таблицу с другим названием: Students, Clients, Orders и т.д.
-- Главное: желательно наличие PRIMARY KEY, лучше поле Id INT IDENTITY PRIMARY KEY.
CREATE TABLE Products
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL
);
GO

INSERT INTO Products (Name, Price, Quantity)
VALUES
(N'Ноутбук', 55000, 5),
(N'Мышь', 1200, 20),
(N'Клавиатура', 2500, 10);
GO
