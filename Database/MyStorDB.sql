-- Creates the MyStorDB database and its tables, and adds sample categories and products.
-- Safe to run more than once: anything that already exists is left unchanged,
-- and the sample data is added only when both tables are empty.

IF DB_ID(N'MyStorDB') IS NULL
    CREATE DATABASE [MyStorDB];
GO

USE [MyStorDB];
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE [dbo].[Users]
(
    [Id]        INT IDENTITY(1, 1) NOT NULL,
    [FirstName] NVARCHAR(50)       NOT NULL,
    [LastName]  NVARCHAR(50)       NOT NULL,
    [Email]     NVARCHAR(50)       NOT NULL,
    [Password]  NVARCHAR(50)       NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id])
);
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
CREATE TABLE [dbo].[Categories]
(
    [ID]           INT IDENTITY(1, 1) NOT NULL,
    [CategoryName] NVARCHAR(50)       NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED ([ID])
);
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE [dbo].[Products]
(
    [ID]          INT IDENTITY(1, 1) NOT NULL,
    [ProductName] NVARCHAR(50)       NOT NULL,
    [CategoryId]  INT                NOT NULL,
    [Price]       MONEY              NOT NULL,
    [Description] NVARCHAR(MAX)      NOT NULL,
    [ImageName]   NVARCHAR(50)       NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([ID]),
    CONSTRAINT [FK_Products_Categories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories] ([ID])
);
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
CREATE TABLE [dbo].[Orders]
(
    [Id]       INT IDENTITY(1, 1) NOT NULL,
    [TotalSum] MONEY              NOT NULL,
    [Date]     DATETIME           NOT NULL,
    [User_Id]  INT                NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_Orders_Users] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[Users] ([Id])
);
GO

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
CREATE TABLE [dbo].[OrderItems]
(
    [Id]         INT IDENTITY(1, 1) NOT NULL,
    [Order_Id]   INT                NOT NULL,
    [Product_Id] INT                NOT NULL,
    [Quantity]   INT                NOT NULL,
    CONSTRAINT [PK_OrderItems] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY ([Order_Id]) REFERENCES [dbo].[Orders] ([Id]),
    CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY ([Product_Id]) REFERENCES [dbo].[Products] ([ID])
);
GO

IF OBJECT_ID(N'dbo.RATING', N'U') IS NULL
CREATE TABLE [dbo].[RATING]
(
    [RATING_ID]   INT IDENTITY(1, 1) NOT NULL,
    [HOST]        NVARCHAR(50)       NULL,
    [METHOD]      NCHAR(10)          NULL,
    [PATH]        NVARCHAR(50)       NULL,
    [REFERER]     NVARCHAR(100)      NULL,
    [USER_AGENT]  NVARCHAR(MAX)      NULL,
    [Record_Date] DATETIME           NULL,
    CONSTRAINT [PK_RATING] PRIMARY KEY CLUSTERED ([RATING_ID])
);
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[Categories]) AND NOT EXISTS (SELECT 1 FROM [dbo].[Products])
BEGIN
    INSERT INTO [dbo].[Categories] ([CategoryName])
    VALUES (N'Stationery'), (N'Kitchen'), (N'Toys');

    INSERT INTO [dbo].[Products] ([ProductName], [CategoryId], [Price], [Description], [ImageName])
    SELECT sample.[ProductName], category.[ID], sample.[Price], sample.[Description], sample.[ImageName]
    FROM (VALUES
        (N'Notebook',        N'Stationery', 12.90, N'A4 lined notebook, 80 pages',        N'notebook.jpg'),
        (N'Ballpoint Pens',  N'Stationery', 19.90, N'Pack of 10 blue ballpoint pens',     N'pens.jpg'),
        (N'Mixing Bowl',     N'Kitchen',    49.90, N'Stainless steel bowl, 3 liters',     N'mixing-bowl.jpg'),
        (N'Cutting Board',   N'Kitchen',    59.90, N'Bamboo cutting board',               N'cutting-board.jpg'),
        (N'Building Blocks', N'Toys',       89.90, N'Set of 100 wooden building blocks',  N'building-blocks.jpg'),
        (N'Jigsaw Puzzle',   N'Toys',       39.90, N'500 piece landscape jigsaw puzzle',  N'puzzle.jpg')
    ) AS sample ([ProductName], [CategoryName], [Price], [Description], [ImageName])
    INNER JOIN [dbo].[Categories] AS category ON category.[CategoryName] = sample.[CategoryName];
END
GO
