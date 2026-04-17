USE master;
GO

IF DB_ID(N'WorkshopDB') IS NOT NULL
BEGIN
    ALTER DATABASE WorkshopDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE WorkshopDB;
END
GO

CREATE DATABASE WorkshopDB;
GO
USE WorkshopDB;
GO

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(50) UNIQUE NOT NULL,
    [Password] NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    [Role] NVARCHAR(20) NOT NULL CHECK ([Role] IN (N'User', N'Mechanic', N'Manager', N'Admin')),
    CreatedDate DATETIME2 DEFAULT GETDATE()
);
GO

CREATE TABLE Cars (
    CarID INT IDENTITY(1,1) PRIMARY KEY,
    CarYear INT NOT NULL CHECK (CarYear BETWEEN 1900 AND YEAR(GETDATE()) + 1),
    Quantity INT DEFAULT 0
);
GO

CREATE TABLE Extradition (
    ExtraditionID INT IDENTITY(1,1) PRIMARY KEY,
    CarID INT NOT NULL,
    UserID INT NOT NULL,
    ManagerID INT NULL,
    DateOfCar DATETIME2 NOT NULL DEFAULT GETDATE(),
    ReturnDate DATETIME2 NULL,
    [Status] NVARCHAR(20) NOT NULL DEFAULT N'Активно',
    
    CONSTRAINT CK_Extradition_Status CHECK ([Status] IN (N'Активно', N'Возвращено', N'Нет гаранти-и')),
    
    CONSTRAINT FK_Extradition_Cars FOREIGN KEY (CarID) REFERENCES Cars(CarID) ON DELETE CASCADE,
    CONSTRAINT FK_Extradition_Users_Client FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_Extradition_Users_Manager FOREIGN KEY (ManagerID) REFERENCES Users(UserID)
);
GO

INSERT INTO Users (Login, [Password], FullName, [Role]) VALUES
(N'ivanov_u', N'12345', N'Иванов Иван Иванович', N'User'),
(N'petrov_m', N'secure1', N'Петров Петр Петрович', N'Mechanic'),
(N'sidorov_mgr', N'manager1', N'Сидоров Сидор Сидорович', N'Manager'),
(N'admin_root', N'admin123', N'Администратор Системы', N'Admin');
GO

INSERT INTO Cars (CarYear, Quantity) VALUES
(2018, 0),
(2021, 3),
(2015, 7);
GO

INSERT INTO Extradition (CarID, UserID, ManagerID, DateOfCar, ReturnDate, [Status]) VALUES
(1, 1, 3, '2026-04-01', '2026-04-10', N'Активно'),
(2, 1, NULL, '2026-04-05', NULL, N'Активно'),
(3, 1, 3, '2026-03-20', '2026-03-25', N'Возвращено');
GO

SELECT 
    u.FullName AS Клиент,
    c.CarYear AS [Год авто],
    e.DateOfCar AS [Дата выдачи],
    e.ReturnDate AS [Дата возврата],
    e.[Status] AS Статус,
    mgr.FullName AS Менеджер
FROM Extradition e
JOIN Users u ON e.UserID = u.UserID
JOIN Cars c ON e.CarID = c.CarID
LEFT JOIN Users mgr ON e.ManagerID = mgr.UserID;
GO