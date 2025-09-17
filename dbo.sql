/*
 Navicat Premium Dump SQL

 Source Server         : DockerSQLServer
 Source Server Type    : SQL Server
 Source Server Version : 16004195 (16.00.4195)
 Source Host           : localhost:1433
 Source Catalog        : ShareholderManagement
 Source Schema         : dbo

 Target Server Type    : SQL Server
 Target Server Version : 16004195 (16.00.4195)
 File Encoding         : 65001

 Date: 16/09/2025 15:36:38
*/


-- ----------------------------
-- Table structure for __EFMigrationsHistory
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[__EFMigrationsHistory]') AND type IN ('U'))
	DROP TABLE [dbo].[__EFMigrationsHistory]
GO

CREATE TABLE [dbo].[__EFMigrationsHistory] (
  [MigrationId] nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [ProductVersion] nvarchar(32) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL
)
GO

ALTER TABLE [dbo].[__EFMigrationsHistory] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of __EFMigrationsHistory
-- ----------------------------
INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250915075218_InitialCreate', N'9.0.9')
GO

INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250915075303_SeedData', N'9.0.9')
GO

INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250916033026_Update', N'9.0.9')
GO

INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20250916040614_Init', N'9.0.9')
GO


-- ----------------------------
-- Table structure for DividendPayments
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[DividendPayments]') AND type IN ('U'))
	DROP TABLE [dbo].[DividendPayments]
GO

CREATE TABLE [dbo].[DividendPayments] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [DividendId] int  NOT NULL,
  [ShareholderId] int  NOT NULL,
  [SharesAtRecordDate] int  NOT NULL,
  [Amount] decimal(18,2)  NOT NULL,
  [PaymentStatus] int DEFAULT 0 NOT NULL,
  [PaymentDate] datetime2(7)  NULL
)
GO

ALTER TABLE [dbo].[DividendPayments] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of DividendPayments
-- ----------------------------
SET IDENTITY_INSERT [dbo].[DividendPayments] ON
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'1', N'1', N'1', N'1500', N'2250.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'2', N'1', N'2', N'1500', N'2250.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'3', N'1', N'3', N'2000', N'3000.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'4', N'2', N'1', N'1500', N'2625.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'5', N'2', N'2', N'1500', N'2625.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'6', N'2', N'3', N'2000', N'3500.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'1007', N'3056', N'1', N'1500', N'1500000.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'1008', N'3056', N'2', N'1500', N'1500000.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'1009', N'3056', N'3', N'2200', N'2200000.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'1013', N'3055', N'1', N'1500', N'1500000.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'1014', N'3055', N'2', N'1500', N'1500000.00', N'0', NULL)
GO

INSERT INTO [dbo].[DividendPayments] ([Id], [DividendId], [ShareholderId], [SharesAtRecordDate], [Amount], [PaymentStatus], [PaymentDate]) VALUES (N'1015', N'3055', N'3', N'2200', N'2200000.00', N'0', NULL)
GO

SET IDENTITY_INSERT [dbo].[DividendPayments] OFF
GO


-- ----------------------------
-- Table structure for Dividends
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Dividends]') AND type IN ('U'))
	DROP TABLE [dbo].[Dividends]
GO

CREATE TABLE [dbo].[Dividends] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [DeclarationDate] datetime2(7)  NOT NULL,
  [RecordDate] datetime2(7)  NOT NULL,
  [DividendPerShare] decimal(18,2)  NOT NULL,
  [Type] int  NOT NULL,
  [Status] int DEFAULT 0 NOT NULL,
  [Note] nvarchar(255) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL
)
GO

ALTER TABLE [dbo].[Dividends] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Dividends
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Dividends] ON
GO

INSERT INTO [dbo].[Dividends] ([Id], [DeclarationDate], [RecordDate], [DividendPerShare], [Type], [Status], [Note]) VALUES (N'1', N'2025-03-01 09:00:00.0000000', N'2025-03-15 09:00:00.0000000', N'1.50', N'0', N'0', N'Quarterly Dividend Q1 2025')
GO

INSERT INTO [dbo].[Dividends] ([Id], [DeclarationDate], [RecordDate], [DividendPerShare], [Type], [Status], [Note]) VALUES (N'2', N'2025-06-02 00:00:00.0000000', N'2025-06-15 00:00:00.0000000', N'1.75', N'0', N'0', N'Quarterly Dividend Q2 2025')
GO

INSERT INTO [dbo].[Dividends] ([Id], [DeclarationDate], [RecordDate], [DividendPerShare], [Type], [Status], [Note]) VALUES (N'3055', N'2025-09-20 00:00:00.0000000', N'2025-11-16 00:00:00.0000000', N'1000.00', N'0', N'0', N'Cổ tức mới')
GO

INSERT INTO [dbo].[Dividends] ([Id], [DeclarationDate], [RecordDate], [DividendPerShare], [Type], [Status], [Note]) VALUES (N'3056', N'2025-09-10 00:00:00.0000000', N'2025-11-16 00:00:00.0000000', N'1000.00', N'0', N'0', N'Cổ tức mới')
GO

SET IDENTITY_INSERT [dbo].[Dividends] OFF
GO


-- ----------------------------
-- Table structure for Shareholders
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Shareholders]') AND type IN ('U'))
	DROP TABLE [dbo].[Shareholders]
GO

CREATE TABLE [dbo].[Shareholders] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [FullName] nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [IdentityNumber] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [Email] nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [Phone] nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [BankAccount] nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [Address] nvarchar(255) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [CreatedAt] datetime2(7) DEFAULT getdate() NOT NULL
)
GO

ALTER TABLE [dbo].[Shareholders] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Shareholders
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Shareholders] ON
GO

INSERT INTO [dbo].[Shareholders] ([Id], [FullName], [IdentityNumber], [Email], [Phone], [BankAccount], [Address], [CreatedAt]) VALUES (N'1', N'John Doe', N'ID123456789', N'john.doe@example.com', N'+1234567890', N'1234567890123456', N'123 Main St, City A', N'2025-01-01 10:00:00.0000000')
GO

INSERT INTO [dbo].[Shareholders] ([Id], [FullName], [IdentityNumber], [Email], [Phone], [BankAccount], [Address], [CreatedAt]) VALUES (N'2', N'Jane Smith', N'ID987654321', N'jane.smith@example.com', N'+1234567891', N'6543210987654321', N'456 Oak Ave, City B', N'2025-01-02 12:00:00.0000000')
GO

INSERT INTO [dbo].[Shareholders] ([Id], [FullName], [IdentityNumber], [Email], [Phone], [BankAccount], [Address], [CreatedAt]) VALUES (N'3', N'Alice Johnson', N'ID456789123', N'alice.johnson@example.com', N'+1234567892', N'7891234567891234', N'789 Pine Rd, City ', N'2025-01-03 14:00:00.0000000')
GO

INSERT INTO [dbo].[Shareholders] ([Id], [FullName], [IdentityNumber], [Email], [Phone], [BankAccount], [Address], [CreatedAt]) VALUES (N'4', N'tuan19', N'0230482348253', N'22130313@st.hcmuaf.edu.vn', N'0324324324', N'0120301230124', N'xzcxzc', N'2025-09-15 18:03:47.0000000')
GO

SET IDENTITY_INSERT [dbo].[Shareholders] OFF
GO


-- ----------------------------
-- Table structure for Shareholdings
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Shareholdings]') AND type IN ('U'))
	DROP TABLE [dbo].[Shareholdings]
GO

CREATE TABLE [dbo].[Shareholdings] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [ShareholderId] int  NOT NULL,
  [Quantity] int  NOT NULL,
  [PurchaseDate] datetime2(7)  NOT NULL,
  [Note] nvarchar(255) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL
)
GO

ALTER TABLE [dbo].[Shareholdings] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Shareholdings
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Shareholdings] ON
GO

INSERT INTO [dbo].[Shareholdings] ([Id], [ShareholderId], [Quantity], [PurchaseDate], [Note]) VALUES (N'1', N'1', N'1000', N'2025-01-10 09:00:00.0000000', N'Initial purchase')
GO

INSERT INTO [dbo].[Shareholdings] ([Id], [ShareholderId], [Quantity], [PurchaseDate], [Note]) VALUES (N'2', N'2', N'1500', N'2025-01-15 09:00:00.0000000', N'Initial purchase')
GO

INSERT INTO [dbo].[Shareholdings] ([Id], [ShareholderId], [Quantity], [PurchaseDate], [Note]) VALUES (N'3', N'3', N'2000', N'2025-01-20 09:00:00.0000000', N'Initial purchase')
GO

INSERT INTO [dbo].[Shareholdings] ([Id], [ShareholderId], [Quantity], [PurchaseDate], [Note]) VALUES (N'4', N'1', N'500', N'2025-02-01 09:00:00.0000000', N'Additional purchase')
GO

INSERT INTO [dbo].[Shareholdings] ([Id], [ShareholderId], [Quantity], [PurchaseDate], [Note]) VALUES (N'5', N'3', N'200', N'2025-09-15 00:00:00.0000000', N'Giao dịch #5: Mua 200 cổ phần')
GO

SET IDENTITY_INSERT [dbo].[Shareholdings] OFF
GO


-- ----------------------------
-- Table structure for Transactions
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Transactions]') AND type IN ('U'))
	DROP TABLE [dbo].[Transactions]
GO

CREATE TABLE [dbo].[Transactions] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [FromShareholderId] int  NULL,
  [ToShareholderId] int  NULL,
  [Quantity] int  NOT NULL,
  [TransactionDate] datetime2(7)  NOT NULL,
  [Type] int  NOT NULL,
  [Note] nvarchar(255) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL
)
GO

ALTER TABLE [dbo].[Transactions] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Transactions
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Transactions] ON
GO

INSERT INTO [dbo].[Transactions] ([Id], [FromShareholderId], [ToShareholderId], [Quantity], [TransactionDate], [Type], [Note]) VALUES (N'2', NULL, N'2', N'1500', N'2025-01-15 09:00:00.0000000', N'0', N'Initial share issuance to Jane')
GO

INSERT INTO [dbo].[Transactions] ([Id], [FromShareholderId], [ToShareholderId], [Quantity], [TransactionDate], [Type], [Note]) VALUES (N'3', NULL, N'3', N'2000', N'2025-01-20 09:00:00.0000000', N'0', N'Initial share issuance to Alice')
GO

INSERT INTO [dbo].[Transactions] ([Id], [FromShareholderId], [ToShareholderId], [Quantity], [TransactionDate], [Type], [Note]) VALUES (N'4', N'1', N'2', N'200', N'2025-02-15 00:00:00.0000000', N'2', N'Transfer from John to Jane')
GO

SET IDENTITY_INSERT [dbo].[Transactions] OFF
GO


-- ----------------------------
-- Primary Key structure for table __EFMigrationsHistory
-- ----------------------------
ALTER TABLE [dbo].[__EFMigrationsHistory] ADD CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED ([MigrationId])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for DividendPayments
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[DividendPayments]', RESEED, 2000)
GO


-- ----------------------------
-- Indexes structure for table DividendPayments
-- ----------------------------
CREATE UNIQUE NONCLUSTERED INDEX [IX_DividendPayments_DividendId_ShareholderId]
ON [dbo].[DividendPayments] (
  [DividendId] ASC,
  [ShareholderId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_DividendPayments_ShareholderId]
ON [dbo].[DividendPayments] (
  [ShareholderId] ASC
)
GO


-- ----------------------------
-- Primary Key structure for table DividendPayments
-- ----------------------------
ALTER TABLE [dbo].[DividendPayments] ADD CONSTRAINT [PK_DividendPayments] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Dividends
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Dividends]', RESEED, 4000)
GO


-- ----------------------------
-- Indexes structure for table Dividends
-- ----------------------------
CREATE NONCLUSTERED INDEX [IX_Dividends_DeclarationDate]
ON [dbo].[Dividends] (
  [DeclarationDate] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_Dividends_RecordDate]
ON [dbo].[Dividends] (
  [RecordDate] ASC
)
GO


-- ----------------------------
-- Primary Key structure for table Dividends
-- ----------------------------
ALTER TABLE [dbo].[Dividends] ADD CONSTRAINT [PK_Dividends] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Shareholders
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Shareholders]', RESEED, 4000)
GO


-- ----------------------------
-- Indexes structure for table Shareholders
-- ----------------------------
CREATE NONCLUSTERED INDEX [IX_Shareholders_Email]
ON [dbo].[Shareholders] (
  [Email] ASC
)
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_Shareholders_IdentityNumber]
ON [dbo].[Shareholders] (
  [IdentityNumber] ASC
)
GO


-- ----------------------------
-- Primary Key structure for table Shareholders
-- ----------------------------
ALTER TABLE [dbo].[Shareholders] ADD CONSTRAINT [PK_Shareholders] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Shareholdings
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Shareholdings]', RESEED, 1000)
GO


-- ----------------------------
-- Indexes structure for table Shareholdings
-- ----------------------------
CREATE NONCLUSTERED INDEX [IX_Shareholdings_ShareholderId]
ON [dbo].[Shareholdings] (
  [ShareholderId] ASC
)
GO


-- ----------------------------
-- Primary Key structure for table Shareholdings
-- ----------------------------
ALTER TABLE [dbo].[Shareholdings] ADD CONSTRAINT [PK_Shareholdings] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Transactions
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Transactions]', RESEED, 1000)
GO


-- ----------------------------
-- Indexes structure for table Transactions
-- ----------------------------
CREATE NONCLUSTERED INDEX [IX_Transactions_FromShareholderId]
ON [dbo].[Transactions] (
  [FromShareholderId] ASC
)
GO

CREATE NONCLUSTERED INDEX [IX_Transactions_ToShareholderId]
ON [dbo].[Transactions] (
  [ToShareholderId] ASC
)
GO


-- ----------------------------
-- Primary Key structure for table Transactions
-- ----------------------------
ALTER TABLE [dbo].[Transactions] ADD CONSTRAINT [PK_Transactions] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Foreign Keys structure for table DividendPayments
-- ----------------------------
ALTER TABLE [dbo].[DividendPayments] ADD CONSTRAINT [FK_DividendPayments_Dividends_DividendId] FOREIGN KEY ([DividendId]) REFERENCES [dbo].[Dividends] ([Id]) ON DELETE CASCADE ON UPDATE NO ACTION
GO

ALTER TABLE [dbo].[DividendPayments] ADD CONSTRAINT [FK_DividendPayments_Shareholders_ShareholderId] FOREIGN KEY ([ShareholderId]) REFERENCES [dbo].[Shareholders] ([Id]) ON DELETE CASCADE ON UPDATE NO ACTION
GO


-- ----------------------------
-- Foreign Keys structure for table Shareholdings
-- ----------------------------
ALTER TABLE [dbo].[Shareholdings] ADD CONSTRAINT [FK_Shareholdings_Shareholders_ShareholderId] FOREIGN KEY ([ShareholderId]) REFERENCES [dbo].[Shareholders] ([Id]) ON DELETE CASCADE ON UPDATE NO ACTION
GO


-- ----------------------------
-- Foreign Keys structure for table Transactions
-- ----------------------------
ALTER TABLE [dbo].[Transactions] ADD CONSTRAINT [FK_Transactions_Shareholders_FromShareholderId] FOREIGN KEY ([FromShareholderId]) REFERENCES [dbo].[Shareholders] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO

ALTER TABLE [dbo].[Transactions] ADD CONSTRAINT [FK_Transactions_Shareholders_ToShareholderId] FOREIGN KEY ([ToShareholderId]) REFERENCES [dbo].[Shareholders] ([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO

