USE [AtaTechDB]
GO
/****** Object:  Table [dbo].[__EFMigrationsHistory]    Script Date: 07.04.2026 17:00:29 ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Contracts]    Script Date: 07.04.2026 17:00:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Contracts](
	[Id] [uniqueidentifier] NOT NULL,
	[ContDate] [datetime] NOT NULL,
	[Salary] [decimal](18, 2) NOT NULL,
	[EmployeeId] [uniqueidentifier] NOT NULL,
	[PositionId] [uniqueidentifier] NOT NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK_Contracts] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Employees]    Script Date: 07.04.2026 17:00:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Employees](
	[Id] [uniqueidentifier] NOT NULL,
	[FullName] [nvarchar](50) NOT NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK_Employees] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Positions]    Script Date: 07.04.2026 17:00:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Positions](
	[Id] [uniqueidentifier] NOT NULL,
	[PositionName] [nvarchar](50) NOT NULL,
	[IsDeleted] [bit] NOT NULL,
 CONSTRAINT [PK_Positions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260407110750_InitialMigration', N'8.0.25')
GO
INSERT [dbo].[Contracts] ([Id], [ContDate], [Salary], [EmployeeId], [PositionId], [IsDeleted]) VALUES (N'861d0c1d-ffb1-49b9-ab17-06ebab8a3e89', CAST(N'2026-05-05T00:00:00.000' AS DateTime), CAST(1000.00 AS Decimal(18, 2)), N'3460873d-4a75-4147-ae0f-0c7a1333de26', N'1bb75ee3-8998-4726-98a9-110b00a1b6b3', 0)
GO
INSERT [dbo].[Contracts] ([Id], [ContDate], [Salary], [EmployeeId], [PositionId], [IsDeleted]) VALUES (N'42211d63-7b5d-464d-b174-7a52ac8d6946', CAST(N'2024-09-08T00:00:00.000' AS DateTime), CAST(2000.00 AS Decimal(18, 2)), N'c9e45b6a-47b9-4ede-8e62-75e95103588a', N'ded8c785-d9ae-4ebb-8099-268fbbc9dafd', 0)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'3460873d-4a75-4147-ae0f-0c7a1333de26', N'Laman Safarlieee', 0)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'5b1e0b06-bb1d-46fa-95ff-0f63bdf642ee', N'Elvin Quliyev', 0)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'8da4cc60-2e12-4767-8af4-35455cf34a8b', N'Sahibe Zamanova', 0)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'affd09a4-8219-4c2a-882e-3ed98baa803c', N'Aysel Karimova', 0)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'c9e45b6a-47b9-4ede-8e62-75e95103588a', N'Rashad Mammadov', 0)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'5c9ad3d0-0ef4-4ede-9666-95a44eed2842', N'Gunel Ismayilova', 0)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'2650c7d4-8d3f-49f4-a03c-982b7d5b9382', N'Nigar Aliyeva', 0)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'261421ab-9a75-4776-9795-c0aa51c5f560', N'Orkhan Abbasov', 0)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'868a70d9-875c-4998-944d-da050736397b', N'Tural Huseynov', 1)
GO
INSERT [dbo].[Employees] ([Id], [FullName], [IsDeleted]) VALUES (N'5fc74014-d6b1-4aae-a187-e8788befa51c', N'Sabina Jafarova', 1)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'41c1f8c3-20dd-40f3-86d3-074858f03a18', N'Frontend Developer', 0)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'997ce549-dc6b-4f86-8d9c-0e20f5b2112d', N'QA Engineer', 1)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'1bb75ee3-8998-4726-98a9-110b00a1b6b3', N'Project Manager', 0)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'84ece61c-d437-4296-b043-2345afd9b6ba', N'Full Stack Developer', 0)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'ded8c785-d9ae-4ebb-8099-268fbbc9dafd', N'Backend Developer', 0)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'5721f5f2-2278-4d7f-b469-299c74b4f79c', N'Software Developer', 0)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'e72c48ae-f9b9-4f4c-9b08-4ad9241d9228', N'DevOps Engineer', 0)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'82ee6098-fafe-41b2-893a-bd2fc84bcf64', N'Business Analyst', 0)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'f9035e7d-8038-4733-aa0d-e91c5212c59f', N'UI/UX Designer', 1)
GO
INSERT [dbo].[Positions] ([Id], [PositionName], [IsDeleted]) VALUES (N'60ade6ae-8f45-49f0-9864-fffd530b3111', N'System Administrator', 0)
GO
ALTER TABLE [dbo].[Contracts]  WITH CHECK ADD  CONSTRAINT [FK_Contracts_Employees_EmployeeId] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[Contracts] CHECK CONSTRAINT [FK_Contracts_Employees_EmployeeId]
GO
ALTER TABLE [dbo].[Contracts]  WITH CHECK ADD  CONSTRAINT [FK_Contracts_Positions_PositionId] FOREIGN KEY([PositionId])
REFERENCES [dbo].[Positions] ([Id])
GO
ALTER TABLE [dbo].[Contracts] CHECK CONSTRAINT [FK_Contracts_Positions_PositionId]
GO
/****** Object:  StoredProcedure [dbo].[usp_Contracts_GetAll]    Script Date: 07.04.2026 17:00:29 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[usp_Contracts_GetAll]
    @EmployeeId UNIQUEIDENTIFIER = NULL,
    @PositionId UNIQUEIDENTIFIER = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.Id,
        c.ContDate,
        c.Salary,
        c.EmployeeId,
        e.FullName AS EmployeeFullName,
        c.PositionId,
        p.PositionName,
        c.IsDeleted
    FROM dbo.Contracts c
    INNER JOIN dbo.Employees e ON e.Id = c.EmployeeId
    INNER JOIN dbo.Positions p ON p.Id = c.PositionId
    WHERE c.IsDeleted = 0
      AND e.IsDeleted = 0
      AND p.IsDeleted = 0
      AND (@EmployeeId IS NULL OR c.EmployeeId = @EmployeeId)
      AND (@PositionId IS NULL OR c.PositionId = @PositionId)
    ORDER BY c.ContDate DESC;
END
GO
