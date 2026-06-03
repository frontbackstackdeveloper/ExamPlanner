USE ExamPlannerDb;
GO

-- Role-Based Security kanıt sorgusu
-- App_Admin / App_Viewer kullanıcıları, roller ve izinler burada gösterilir.

SELECT 
    name AS KullaniciAdi,
    type_desc AS KullaniciTipi,
    create_date AS OlusturulmaTarihi
FROM sys.database_principals
WHERE name IN ('App_Admin', 'App_Viewer', 'AppAdminRole', 'AppViewerRole')
ORDER BY name;
GO

SELECT 
    dp.state_desc AS IzinDurumu,
    dp.permission_name AS IzinAdi,
    USER_NAME(dp.grantee_principal_id) AS YetkiVerilen,
    OBJECT_NAME(dp.major_id) AS NesneAdi
FROM sys.database_permissions dp
WHERE USER_NAME(dp.grantee_principal_id) IN ('App_Admin', 'App_Viewer', 'AppAdminRole', 'AppViewerRole')
ORDER BY YetkiVerilen, IzinAdi, NesneAdi;
GO