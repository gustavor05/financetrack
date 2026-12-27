IF DB_ID('FinanceTrackDB') IS NULL
BEGIN
    CREATE DATABASE FinanceTrackDB;
END;
GO

USE FinanceTrackDB;
GO