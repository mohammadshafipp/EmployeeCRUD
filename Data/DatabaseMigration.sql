-- Create the database
CREATE DATABASE EmployeeDB;
GO

-- Use the newly created database
USE EmployeeDB;
GO

-- Create the Employee table
CREATE TABLE tbl_Employee
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(255) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    Department NVARCHAR(255) NULL,
    JoinDate DATE NOT NULL
);
GO