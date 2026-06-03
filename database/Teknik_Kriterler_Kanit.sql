USE ExamPlannerDb;
GO

/* ============================================================
   YZM 2126 - TEKNİK KRİTERLER KANIT SORGUSU
   Amaç:
   - ER / ilişki altyapısı
   - Keys
   - Constraints
   - Indexing
   - View / SP / UDF / Trigger sayıları ve isimleri
   - SP içinde UDF/View kullanım kanıtı
   ============================================================ */


-- 1) Tablo sayısı
SELECT 
    'Tables' AS NesneTipi,
    COUNT(*) AS Adet
FROM sys.tables
WHERE is_ms_shipped = 0;
GO


-- 2) Primary Key listesi
SELECT 
    t.name AS TableName,
    kc.name AS PrimaryKeyName
FROM sys.key_constraints kc
INNER JOIN sys.tables t ON kc.parent_object_id = t.object_id
WHERE kc.type = 'PK'
ORDER BY t.name;
GO


-- 3) Foreign Key listesi
SELECT 
    fk.name AS ForeignKeyName,
    parentTable.name AS ParentTable,
    referencedTable.name AS ReferencedTable
FROM sys.foreign_keys fk
INNER JOIN sys.tables parentTable ON fk.parent_object_id = parentTable.object_id
INNER JOIN sys.tables referencedTable ON fk.referenced_object_id = referencedTable.object_id
ORDER BY parentTable.name, fk.name;
GO


-- 4) Check / Default / Unique Constraints
SELECT 
    'Check Constraint' AS ConstraintType,
    OBJECT_NAME(parent_object_id) AS TableName,
    name AS ConstraintName
FROM sys.check_constraints

UNION ALL

SELECT 
    'Default Constraint' AS ConstraintType,
    OBJECT_NAME(parent_object_id) AS TableName,
    name AS ConstraintName
FROM sys.default_constraints

UNION ALL

SELECT 
    'Unique Constraint' AS ConstraintType,
    OBJECT_NAME(parent_object_id) AS TableName,
    name AS ConstraintName
FROM sys.key_constraints
WHERE type = 'UQ'
ORDER BY TableName, ConstraintType, ConstraintName;
GO


-- 5) Index listesi
SELECT 
    t.name AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType,
    i.is_unique AS IsUnique
FROM sys.indexes i
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE 
    i.name IS NOT NULL
    AND t.is_ms_shipped = 0
ORDER BY t.name, i.name;
GO


-- 6) SP / UDF / View / Trigger sayıları
SELECT 
    'Views' AS NesneTipi,
    COUNT(*) AS Adet
FROM sys.views
WHERE is_ms_shipped = 0

UNION ALL

SELECT 
    'Stored Procedures' AS NesneTipi,
    COUNT(*) AS Adet
FROM sys.procedures
WHERE is_ms_shipped = 0

UNION ALL

SELECT 
    'User Defined Functions' AS NesneTipi,
    COUNT(*) AS Adet
FROM sys.objects
WHERE type IN ('FN', 'IF', 'TF') AND is_ms_shipped = 0

UNION ALL

SELECT 
    'Triggers' AS NesneTipi,
    COUNT(*) AS Adet
FROM sys.triggers
WHERE is_ms_shipped = 0;
GO


-- 7) Programlanabilirlik nesnelerinin isimleri
-- PDF kriteri: En az 3 SP, en az 3 UDF, en az 3 View, en az 2 Trigger.
SELECT 
    'View' AS NesneTipi,
    name AS NesneAdi
FROM sys.views
WHERE is_ms_shipped = 0

UNION ALL

SELECT 
    'Stored Procedure' AS NesneTipi,
    name AS NesneAdi
FROM sys.procedures
WHERE is_ms_shipped = 0

UNION ALL

SELECT 
    'User Defined Function' AS NesneTipi,
    name AS NesneAdi
FROM sys.objects
WHERE type IN ('FN', 'IF', 'TF') AND is_ms_shipped = 0

UNION ALL

SELECT 
    'Trigger' AS NesneTipi,
    name AS NesneAdi
FROM sys.triggers
WHERE is_ms_shipped = 0

ORDER BY NesneTipi, NesneAdi;
GO


-- 8) Stored Procedure içinde kullanılan UDF / View bağımlılıkları
-- Bu sorgu, uygulamanın çağırdığı SP'lerin arka planda hangi UDF/View yapılarını kullandığını gösterir.
SELECT 
    OBJECT_NAME(d.referencing_id) AS KullananNesne,
    o.type_desc AS KullananNesneTipi,
    d.referenced_entity_name AS KullanilanNesne
FROM sys.sql_expression_dependencies d
INNER JOIN sys.objects o ON d.referencing_id = o.object_id
WHERE 
    OBJECT_NAME(d.referencing_id) IN 
    (
        'sp_CreateExamAssignment',
        'sp_GetRecommendedClassrooms',
        'sp_UpdateExamSchedule',
        'sp_BackupExamPlannerDatabase'
    )
ORDER BY KullananNesne, KullanilanNesne;
GO


-- 9) Triggerların bağlı olduğu tablolar
-- Trigger doğrudan uygulamadan çağrılmaz; tabloya insert/update/delete gelince otomatik çalışır.
SELECT 
    tr.name AS TriggerName,
    OBJECT_NAME(tr.parent_id) AS TableName,
    tr.is_disabled AS IsDisabled
FROM sys.triggers tr
WHERE tr.is_ms_shipped = 0
ORDER BY TableName, TriggerName;
GO


-- 10) Viewlerin uygulama/raporlama tarafında kullanılan isimleri
SELECT 
    name AS ViewName,
    create_date AS CreatedAt,
    modify_date AS ModifiedAt
FROM sys.views
WHERE is_ms_shipped = 0
ORDER BY name;
GO


-- 11) Stored Procedure isimleri
SELECT 
    name AS StoredProcedureName,
    create_date AS CreatedAt,
    modify_date AS ModifiedAt
FROM sys.procedures
WHERE is_ms_shipped = 0
ORDER BY name;
GO


-- 12) User Defined Function isimleri
SELECT 
    name AS FunctionName,
    type_desc AS FunctionType,
    create_date AS CreatedAt,
    modify_date AS ModifiedAt
FROM sys.objects
WHERE type IN ('FN', 'IF', 'TF') AND is_ms_shipped = 0
ORDER BY name;
GO