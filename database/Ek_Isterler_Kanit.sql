USE ExamPlannerDb;
GO

/* ============================================================
   EK İSTERLER KANIT SORGUSU
   1) Transaction / Rollback
   2) Log Tablosu
   3) Role-Based Security
   ============================================================ */

-- 1) Transaction / Rollback kanıtı
-- sp_CreateExamAssignment içinde BEGIN TRANSACTION / COMMIT / ROLLBACK ifadeleri aranır.
SELECT 
    'Transaction / Rollback' AS EkIster,
    CASE 
        WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.sp_CreateExamAssignment')) LIKE '%BEGIN TRAN%'
         AND OBJECT_DEFINITION(OBJECT_ID('dbo.sp_CreateExamAssignment')) LIKE '%ROLLBACK%'
        THEN 'Sağlandı'
        ELSE 'Kontrol Edilmeli'
    END AS Durum,
    'sp_CreateExamAssignment içinde transaction ve rollback kontrolü bulunmaktadır.' AS Kanit;
GO

-- 2) Log tablosu kanıtı
SELECT 
    'Log Tablosu' AS EkIster,
    COUNT(*) AS LogKayitSayisi,
    'ExamChangeLogs tablosunda sınav tarih/oturum değişiklik kayıtları tutulur.' AS Kanit
FROM ExamChangeLogs;
GO

-- 3) Son log kayıtları
SELECT TOP 10
    l.LogId,
    c.CourseCode + N' - ' + c.CourseName AS Sinav,
    l.OldExamDate AS EskiTarih,
    oldS.SessionName AS EskiOturum,
    l.NewExamDate AS YeniTarih,
    newS.SessionName AS YeniOturum,
    l.ChangedBy AS Degistiren,
    l.ChangedAt AS DegisiklikTarihi,
    l.Description
FROM ExamChangeLogs l
LEFT JOIN Exams e ON l.ExamId = e.ExamId
LEFT JOIN Courses c ON e.CourseId = c.CourseId
LEFT JOIN ExamSessions oldS ON l.OldSessionId = oldS.SessionId
LEFT JOIN ExamSessions newS ON l.NewSessionId = newS.SessionId
ORDER BY l.ChangedAt DESC;
GO

-- 4) Role-Based Security kullanıcı/rol kanıtı
SELECT 
    name AS KullaniciVeyaRol,
    type_desc AS Tip,
    create_date AS OlusturulmaTarihi
FROM sys.database_principals
WHERE name IN ('App_Admin', 'App_Viewer', 'AppAdminRole', 'AppViewerRole')
ORDER BY name;
GO

-- 5) Yetki kanıtı: GRANT / DENY / REVOKE sonrası mevcut izinler
SELECT 
    dp.state_desc AS IzinDurumu,
    dp.permission_name AS IzinAdi,
    USER_NAME(dp.grantee_principal_id) AS YetkiVerilen,
    OBJECT_NAME(dp.major_id) AS NesneAdi
FROM sys.database_permissions dp
WHERE USER_NAME(dp.grantee_principal_id) IN ('App_Admin', 'App_Viewer', 'AppAdminRole', 'AppViewerRole')
ORDER BY YetkiVerilen, IzinAdi, NesneAdi;
GO