USE ExamPlannerDb;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BackupExamPlannerDatabase
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @BackupPath NVARCHAR(500);
    DECLARE @TimeStamp NVARCHAR(50);

    SET @TimeStamp = REPLACE(REPLACE(REPLACE(CONVERT(NVARCHAR(19), GETDATE(), 120), '-', ''), ':', ''), ' ', '_');

    SET @BackupPath = N'C:\Yedekler\ExamPlannerDb_' + @TimeStamp + N'.bak';

    BACKUP DATABASE ExamPlannerDb
    TO DISK = @BackupPath
    WITH 
        INIT,
        COMPRESSION,
        CHECKSUM,
        STATS = 10;

    SELECT 
        N'Veritabanı yedeği başarıyla alındı.' AS Sonuc,
        @BackupPath AS BackupDosyasi;
END;
GO


EXEC dbo.sp_BackupExamPlannerDatabase;
GO