USE [master]
GO
/****** Object:  Database [GayaDB]    Script Date: 2/3/2026 2:08:01 PM ******/
CREATE DATABASE [GayaDB]
GO

USE [GayaDB]
GO
/****** Object:  Table [dbo].[__EFMigrationsHistory]    Script Date: 2/3/2026 2:08:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OperationExecutions]    Script Date: 2/3/2026 2:08:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OperationExecutions](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OperationId] [int] NOT NULL,
	[FieldA] [nvarchar](max) NOT NULL,
	[FieldB] [nvarchar](max) NOT NULL,
	[Result] [nvarchar](max) NOT NULL,
	[ExecutedAt] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_OperationExecutions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Operations]    Script Date: 2/3/2026 2:08:01 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Operations](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Code] [nvarchar](max) NOT NULL,
	[DisplayName] [nvarchar](max) NOT NULL,
	[Expression] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_Operations] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260203103553_InitialGayaCreate', N'8.0.23')
GO
SET IDENTITY_INSERT [dbo].[OperationExecutions] ON 
GO
INSERT [dbo].[OperationExecutions] ([Id], [OperationId], [FieldA], [FieldB], [Result], [ExecutedAt]) VALUES (1, 1, N'3', N'4', N'7', CAST(N'2026-02-03T10:45:30.1089282' AS DateTime2))
GO
INSERT [dbo].[OperationExecutions] ([Id], [OperationId], [FieldA], [FieldB], [Result], [ExecutedAt]) VALUES (2, 3, N'22', N'2222', N'48884', CAST(N'2026-02-03T10:45:53.8329925' AS DateTime2))
GO
INSERT [dbo].[OperationExecutions] ([Id], [OperationId], [FieldA], [FieldB], [Result], [ExecutedAt]) VALUES (3, 1, N'2', N'4', N'6', CAST(N'2026-02-03T10:49:51.6097479' AS DateTime2))
GO
INSERT [dbo].[OperationExecutions] ([Id], [OperationId], [FieldA], [FieldB], [Result], [ExecutedAt]) VALUES (4, 1, N'3', N'3', N'6', CAST(N'2026-02-03T10:49:59.5147797' AS DateTime2))
GO
INSERT [dbo].[OperationExecutions] ([Id], [OperationId], [FieldA], [FieldB], [Result], [ExecutedAt]) VALUES (5, 1, N'44', N'44', N'88', CAST(N'2026-02-03T10:50:05.0242739' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[OperationExecutions] OFF
GO
SET IDENTITY_INSERT [dbo].[Operations] ON 
GO
INSERT [dbo].[Operations] ([Id], [Code], [DisplayName], [Expression]) VALUES (1, N'ADD', N'Addition', N'{A} + {B}')
GO
INSERT [dbo].[Operations] ([Id], [Code], [DisplayName], [Expression]) VALUES (2, N'SUB', N'Subtraction', N'{A} - {B}')
GO
INSERT [dbo].[Operations] ([Id], [Code], [DisplayName], [Expression]) VALUES (3, N'MUL', N'Multiplication', N'{A} * {B}')
GO
INSERT [dbo].[Operations] ([Id], [Code], [DisplayName], [Expression]) VALUES (4, N'CONCAT', N'Concatenate Strings', N'CONCAT({A},{B})')
GO
INSERT [dbo].[Operations] ([Id], [Code], [DisplayName], [Expression]) VALUES (5, N'LEN_SUM', N'Sum of Lengths', N'LEN({A}) + LEN({B})')
GO
SET IDENTITY_INSERT [dbo].[Operations] OFF
GO
/****** Object:  Index [IX_OperationExecutions_OperationId]    Script Date: 2/3/2026 2:08:01 PM ******/
CREATE NONCLUSTERED INDEX [IX_OperationExecutions_OperationId] ON [dbo].[OperationExecutions]
(
	[OperationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[OperationExecutions]  WITH CHECK ADD  CONSTRAINT [FK_OperationExecutions_Operations_OperationId] FOREIGN KEY([OperationId])
REFERENCES [dbo].[Operations] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[OperationExecutions] CHECK CONSTRAINT [FK_OperationExecutions_Operations_OperationId]
GO
USE [master]
GO
ALTER DATABASE [GayaDB] SET  READ_WRITE 
GO
