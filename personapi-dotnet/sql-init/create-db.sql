IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'arq_per_db')
BEGIN
    CREATE DATABASE arq_per_db;
END
GO

