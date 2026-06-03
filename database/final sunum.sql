USE ExamPlannerDb;
GO

PRINT N'1) SINAV DURUMLARI';
SELECT 
    ExamStatus,
    COUNT(*) AS Sayi
FROM Exams
GROUP BY ExamStatus;

PRINT N'2) ATANMIŞ SINAV-SALON SAYISI';
SELECT COUNT(*) AS ExamClassroomCount
FROM ExamClassrooms;

PRINT N'3) GÖZETMEN ATAMA SAYISI';
SELECT COUNT(*) AS ExamInvigilatorCount
FROM ExamInvigilators;

PRINT N'4) SINAV PROGRAMI';
SELECT *
FROM dbo.vw_ExamSchedule;

PRINT N'5) ATAMA DETAYLARI';
SELECT *
FROM dbo.vw_AssignmentDetails;

PRINT N'6) DERSLİK KULLANIMI';
SELECT *
FROM dbo.vw_ClassroomUsage;

PRINT N'7) GÖZETMEN GÖREV YÜKÜ';
SELECT *
FROM dbo.vw_InstructorWorkload;