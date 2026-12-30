USE [master];
GO

IF DB_ID(N'NemeiaKanban') IS NULL
BEGIN
	CREATE DATABASE [NemeiaKanban];
END;
GO

IF NOT EXISTS
(
	SELECT 1
	FROM sys.server_principals
	WHERE name = N'Notebook-Leo\leona'
)
BEGIN
	CREATE LOGIN [Notebook-Leo\leona] FROM WINDOWS;
END;
GO

USE [NemeiaKanban];
GO

IF NOT EXISTS
(
	SELECT 1
	FROM sys.database_principals
	WHERE name = N'Notebook-Leo\leona'
)
BEGIN
	CREATE USER [Notebook-Leo\leona]
		FOR LOGIN [Notebook-Leo\leona];
END;
GO

IF IS_ROLEMEMBER(N'db_owner', N'Notebook-Leo\leona') <> 1
BEGIN
	ALTER ROLE [db_owner]
		ADD MEMBER [Notebook-Leo\leona];
END;
GO
