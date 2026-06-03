using System.Data;
using ExamPlanner.Web.Models;
using Microsoft.Data.SqlClient;

namespace ExamPlanner.Web.Services;

public class ExamPlannerRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public ExamPlannerRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var model = new DashboardViewModel();
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        model.CourseCount = await ScalarIntAsync(connection, "SELECT COUNT(*) FROM Courses");
        model.ClassroomCount = await ScalarIntAsync(connection, "SELECT COUNT(*) FROM Classrooms");
        model.InstructorCount = await ScalarIntAsync(connection, "SELECT COUNT(*) FROM Instructors");
        model.ExamCount = await ScalarIntAsync(connection, "SELECT COUNT(*) FROM Exams");
        model.AssignedExamCount = await ScalarIntAsync(connection, "SELECT COUNT(*) FROM Exams WHERE ExamStatus = N'Atandı'");
        model.UnassignedExamCount = await ScalarIntAsync(connection, "SELECT COUNT(*) FROM Exams WHERE ExamStatus <> N'Atandı'");
        model.AssignmentClassroomCount = await ScalarIntAsync(connection, "SELECT COUNT(*) FROM ExamClassrooms");
        model.AssignmentInvigilatorCount = await ScalarIntAsync(connection, "SELECT COUNT(*) FROM ExamInvigilators");
        model.ObjectCounts = await GetSqlObjectCountsAsync(connection);
        model.UpcomingExams = await GetExamScheduleAsync(connection, 6);

        return model;
    }

    public async Task<SqlObjectCounts> GetSqlObjectCountsAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await GetSqlObjectCountsAsync(connection);
    }

    private async Task<SqlObjectCounts> GetSqlObjectCountsAsync(SqlConnection connection)
    {
        var counts = new SqlObjectCounts();

        const string sql = @"
SELECT 'Tables' AS NesneTipi, COUNT(*) AS Adet FROM sys.tables
UNION ALL
SELECT 'Views' AS NesneTipi, COUNT(*) AS Adet FROM sys.views WHERE name LIKE 'vw_%'
UNION ALL
SELECT 'Stored Procedures' AS NesneTipi, COUNT(*) AS Adet FROM sys.procedures WHERE name LIKE 'sp_%'
UNION ALL
SELECT 'User Defined Functions' AS NesneTipi, COUNT(*) AS Adet FROM sys.objects WHERE type IN ('FN', 'IF', 'TF') AND name LIKE 'fn_%'
UNION ALL
SELECT 'Triggers' AS NesneTipi, COUNT(*) AS Adet FROM sys.triggers;";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var type = reader.GetString(reader.GetOrdinal("NesneTipi"));
            var count = Convert.ToInt32(reader["Adet"]);

            switch (type)
            {
                case "Tables":
                    counts.Tables = count;
                    break;
                case "Views":
                    counts.Views = count;
                    break;
                case "Stored Procedures":
                    counts.StoredProcedures = count;
                    break;
                case "User Defined Functions":
                    counts.UserDefinedFunctions = count;
                    break;
                case "Triggers":
                    counts.Triggers = count;
                    break;
            }
        }

        return counts;
    }

    public async Task<List<CourseRow>> GetCoursesAsync()
    {
        const string sql = @"
SELECT c.CourseId, d.DepartmentName, c.CourseCode, c.CourseName, c.SemesterNo,
       c.TermType, c.StudentCount, c.SourceClassroomCode, c.IsRequired
FROM Courses c
INNER JOIN Departments d ON c.DepartmentId = d.DepartmentId
ORDER BY d.DepartmentName, c.SemesterNo, c.CourseCode;";

        var list = new List<CourseRow>();

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new CourseRow
            {
                CourseId = Convert.ToInt32(reader["CourseId"]),
                DepartmentName = reader["DepartmentName"].ToString() ?? "",
                CourseCode = reader["CourseCode"].ToString() ?? "",
                CourseName = reader["CourseName"].ToString() ?? "",
                SemesterNo = Convert.ToInt32(reader["SemesterNo"]),
                TermType = reader["TermType"].ToString() ?? "",
                StudentCount = Convert.ToInt32(reader["StudentCount"]),
                SourceClassroomCode = reader["SourceClassroomCode"] == DBNull.Value ? null : reader["SourceClassroomCode"].ToString(),
                IsRequired = Convert.ToBoolean(reader["IsRequired"])
            });
        }

        return list;
    }

    public async Task<List<ClassroomRow>> GetClassroomsAsync()
    {
        const string sql = @"
SELECT ClassroomId, RoomCode, ExamCapacity, RoomGroup, FloorNo, IsActive
FROM Classrooms
ORDER BY FloorNo, RoomCode;";

        var list = new List<ClassroomRow>();

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new ClassroomRow
            {
                ClassroomId = Convert.ToInt32(reader["ClassroomId"]),
                RoomCode = reader["RoomCode"].ToString() ?? "",
                ExamCapacity = Convert.ToInt32(reader["ExamCapacity"]),
                RoomGroup = reader["RoomGroup"].ToString() ?? "",
                FloorNo = reader["FloorNo"] == DBNull.Value ? null : Convert.ToInt32(reader["FloorNo"]),
                IsActive = Convert.ToBoolean(reader["IsActive"])
            });
        }

        return list;
    }

    public async Task<List<InstructorRow>> GetInstructorsAsync()
    {
        const string sql = @"
SELECT i.InstructorId, d.DepartmentName, i.Title, i.FirstName + N' ' + i.LastName AS FullName,
       i.Email, i.IsActive, ISNULL(w.ToplamGorevSayisi, 0) AS Workload,
       ISNULL(w.GorevliGunSayisi, 0) AS DayCount
FROM Instructors i
INNER JOIN Departments d ON i.DepartmentId = d.DepartmentId
LEFT JOIN vw_InstructorWorkload w ON i.InstructorId = w.InstructorId
ORDER BY d.DepartmentName, i.LastName, i.FirstName;";

        var list = new List<InstructorRow>();

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new InstructorRow
            {
                InstructorId = Convert.ToInt32(reader["InstructorId"]),
                DepartmentName = reader["DepartmentName"].ToString() ?? "",
                Title = reader["Title"]?.ToString() ?? "",
                FullName = reader["FullName"].ToString() ?? "",
                Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                Workload = Convert.ToInt32(reader["Workload"]),
                DayCount = Convert.ToInt32(reader["DayCount"])
            });
        }

        return list;
    }

    public async Task<List<ExamScheduleRow>> GetExamScheduleAsync(int? take = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await GetExamScheduleAsync(connection, take);
    }

    private async Task<List<ExamScheduleRow>> GetExamScheduleAsync(SqlConnection connection, int? take = null)
    {
        var sql = @"
SELECT " + (take.HasValue ? $"TOP ({take.Value})" : "") + @"
    ExamId, BolumAdi, DersKodu, DersAdi, Yariyil, Donem, OgrenciSayisi,
    SinavTarihi, OturumAdi, BaslangicSaati, BitisSaati, OturumSirasi, SinavDurumu
FROM vw_ExamSchedule
ORDER BY SinavTarihi, OturumSirasi, BolumAdi, DersKodu;";

        var list = new List<ExamScheduleRow>();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapExamSchedule(reader));
        }

        return list;
    }

    public async Task<List<ExamOptionRow>> GetExamOptionsAsync()
    {
        const string sql = @"
SELECT 
       e.ExamId,
       c.StudentCount,
       e.ExamStatus,
       c.CourseCode + N' - ' + c.CourseName + N' | ' +
       d.DepartmentName + N' | ' +
       CAST(c.SemesterNo AS NVARCHAR(10)) + N'. Yarıyıl | ' +
       c.TermType + N' | ' +
       CONVERT(NVARCHAR(10), e.ExamDate, 104) + N' | ' +
       s.SessionName + N' | ' +
       CAST(c.StudentCount AS NVARCHAR(10)) + N' öğrenci' AS DisplayText
FROM Exams e
INNER JOIN Courses c ON e.CourseId = c.CourseId
INNER JOIN Departments d ON c.DepartmentId = d.DepartmentId
INNER JOIN ExamSessions s ON e.SessionId = s.SessionId
ORDER BY e.ExamDate, s.SessionOrder, d.DepartmentName, c.CourseCode;";

        var list = new List<ExamOptionRow>();

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new ExamOptionRow
            {
                ExamId = Convert.ToInt32(reader["ExamId"]),
                StudentCount = Convert.ToInt32(reader["StudentCount"]),
                Status = reader["ExamStatus"].ToString() ?? "",
                DisplayText = reader["DisplayText"].ToString() ?? ""
            });
        }

        return list;
    }

    public async Task<List<RecommendedClassroomRow>> GetRecommendedClassroomsAsync(int examId)
    {
        var list = new List<RecommendedClassroomRow>();

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand("dbo.sp_GetRecommendedClassrooms", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ExamId", examId);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new RecommendedClassroomRow
            {
                ClassroomId = Convert.ToInt32(reader["ClassroomId"]),
                Derslik = reader["Derslik"].ToString() ?? "",
                DerslikTuru = reader["DerslikTuru"].ToString() ?? "",
                Kat = reader["Kat"] == DBNull.Value ? null : Convert.ToInt32(reader["Kat"]),
                SinavKapasitesi = Convert.ToInt32(reader["SinavKapasitesi"]),
                ToplamKapasite = Convert.ToInt32(reader["ToplamKapasite"]),
                KapasiteFazlasi = Convert.ToInt32(reader["KapasiteFazlasi"]),
                SalonSayisi = Convert.ToInt32(reader["SalonSayisi"])
            });
        }

        return list;
    }

    public async Task<AssignmentResultViewModel> CreateAssignmentAsync(int examId, string assignedBy = "Admin")
    {
        var result = new AssignmentResultViewModel { ExamId = examId };

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand("dbo.sp_CreateExamAssignment", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ExamId", examId);
        command.Parameters.AddWithValue("@AssignedBy", assignedBy);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            result.Message = reader["Sonuc"].ToString() ?? "Atama tamamlandı.";
            result.AssignedRoomCount = Convert.ToInt32(reader["AtananSalonSayisi"]);
            result.AvailableInstructorCount = Convert.ToInt32(reader["UygunGozetmenSayisi"]);
        }

        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                result.Details.Add(MapAssignmentDetail(reader));
            }
        }

        return result;
    }

    public async Task<ReportsViewModel> GetReportsAsync()
    {
        var model = new ReportsViewModel();

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        model.ExamSchedule = await GetExamScheduleAsync(connection, null);
        model.AssignmentDetails = await GetAssignmentDetailsAsync(connection);
        model.ClassroomUsage = await GetClassroomUsageAsync(connection);
        model.InstructorWorkloads = await GetInstructorWorkloadsAsync(connection);

        return model;
    }

    public async Task<List<AssignmentDetailRow>> GetAssignmentDetailsAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return await GetAssignmentDetailsAsync(connection);
    }

    private async Task<List<AssignmentDetailRow>> GetAssignmentDetailsAsync(SqlConnection connection)
    {
        const string sql = "SELECT * FROM vw_AssignmentDetails ORDER BY SinavTarihi, OturumAdi, Derslik;";

        var list = new List<AssignmentDetailRow>();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapAssignmentDetail(reader));
        }

        return list;
    }

    private async Task<List<ClassroomUsageRow>> GetClassroomUsageAsync(SqlConnection connection)
    {
        const string sql = "SELECT * FROM vw_ClassroomUsage ORDER BY SinavTarihi, OturumSirasi, Derslik;";

        var list = new List<ClassroomUsageRow>();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new ClassroomUsageRow
            {
                ClassroomId = Convert.ToInt32(reader["ClassroomId"]),
                Derslik = reader["Derslik"].ToString() ?? "",
                DerslikTuru = reader["DerslikTuru"].ToString() ?? "",
                SinavKapasitesi = Convert.ToInt32(reader["SinavKapasitesi"]),
                ExamId = reader["ExamId"] == DBNull.Value ? null : Convert.ToInt32(reader["ExamId"]),
                SinavTarihi = reader["SinavTarihi"] == DBNull.Value ? null : Convert.ToDateTime(reader["SinavTarihi"]),
                OturumAdi = reader["OturumAdi"]?.ToString() ?? "",
                OturumSirasi = reader["OturumSirasi"] == DBNull.Value ? null : Convert.ToInt32(reader["OturumSirasi"]),
                DersKodu = reader["DersKodu"]?.ToString() ?? "",
                DersAdi = reader["DersAdi"]?.ToString() ?? "",
                BolumAdi = reader["BolumAdi"]?.ToString() ?? ""
            });
        }

        return list;
    }

    private async Task<List<InstructorWorkloadRow>> GetInstructorWorkloadsAsync(SqlConnection connection)
    {
        const string sql = "SELECT * FROM vw_InstructorWorkload ORDER BY ToplamGorevSayisi DESC, GozetmenAdi;";

        var list = new List<InstructorWorkloadRow>();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new InstructorWorkloadRow
            {
                InstructorId = Convert.ToInt32(reader["InstructorId"]),
                BolumAdi = reader["BolumAdi"].ToString() ?? "",
                Unvan = reader["Unvan"]?.ToString() ?? "",
                GozetmenAdi = reader["GozetmenAdi"].ToString() ?? "",
                ToplamGorevSayisi = Convert.ToInt32(reader["ToplamGorevSayisi"]),
                GorevliGunSayisi = Convert.ToInt32(reader["GorevliGunSayisi"])
            });
        }

        return list;
    }

    public async Task<List<LogRow>> GetLogsAsync()
    {
        const string sql = @"
SELECT 
    l.LogId,
    l.ExamId,
    ISNULL(c.CourseCode + N' - ' + c.CourseName, N'Sınav #' + CAST(l.ExamId AS NVARCHAR(20))) AS ExamDisplayName,
    l.OldExamDate,
    l.OldSessionId,
    ISNULL(oldSession.SessionName, N'-') AS OldSessionName,
    l.NewExamDate,
    l.NewSessionId,
    ISNULL(newSession.SessionName, N'-') AS NewSessionName,
    l.ChangedBy,
    l.ChangedAt,
    l.Description
FROM ExamChangeLogs l
LEFT JOIN Exams e ON l.ExamId = e.ExamId
LEFT JOIN Courses c ON e.CourseId = c.CourseId
LEFT JOIN ExamSessions oldSession ON l.OldSessionId = oldSession.SessionId
LEFT JOIN ExamSessions newSession ON l.NewSessionId = newSession.SessionId
ORDER BY l.ChangedAt DESC;";

        var list = new List<LogRow>();

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new LogRow
            {
                LogId = Convert.ToInt32(reader["LogId"]),
                ExamId = Convert.ToInt32(reader["ExamId"]),
                ExamDisplayName = reader["ExamDisplayName"].ToString() ?? "",
                OldExamDate = reader["OldExamDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["OldExamDate"]),
                OldSessionId = reader["OldSessionId"] == DBNull.Value ? null : Convert.ToInt32(reader["OldSessionId"]),
                OldSessionName = reader["OldSessionName"].ToString() ?? "-",
                NewExamDate = reader["NewExamDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["NewExamDate"]),
                NewSessionId = reader["NewSessionId"] == DBNull.Value ? null : Convert.ToInt32(reader["NewSessionId"]),
                NewSessionName = reader["NewSessionName"].ToString() ?? "-",
                ChangedBy = reader["ChangedBy"].ToString() ?? "",
                ChangedAt = Convert.ToDateTime(reader["ChangedAt"]),
                Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString()
            });
        }

        return list;
    }


    public async Task<List<EvaluationCriterionRow>> GetEvaluationCriteriaAsync()
    {
        const string sql = @"
SELECT CriterionNo, Category, CriterionName, StatusText, EvidenceText
FROM dbo.vw_EvaluationCriteriaProof
ORDER BY CriterionNo;";

        var list = new List<EvaluationCriterionRow>();

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(new EvaluationCriterionRow
            {
                CriterionNo = Convert.ToInt32(reader["CriterionNo"]),
                Category = reader["Category"].ToString() ?? string.Empty,
                CriterionName = reader["CriterionName"].ToString() ?? string.Empty,
                StatusText = reader["StatusText"].ToString() ?? string.Empty,
                EvidenceText = reader["EvidenceText"].ToString() ?? string.Empty
            });
        }

        return list;
    }


    public async Task<(string Sonuc, string BackupDosyasi)> BackupDatabaseAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand("dbo.sp_BackupExamPlannerDatabase", connection);
        command.CommandType = CommandType.StoredProcedure;

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            var sonuc = reader["Sonuc"].ToString() ?? "Veritabanı yedeği alındı.";
            var backupDosyasi = reader["BackupDosyasi"].ToString() ?? string.Empty;

            return (sonuc, backupDosyasi);
        }

        return ("Veritabanı yedeği alındı.", string.Empty);
    }

    public async Task<string> TestConnectionAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var tableCount = await ScalarIntAsync(connection, "SELECT COUNT(*) FROM sys.tables");

        return $"Bağlantı başarılı. Veritabanı: {connection.Database}, Sunucu: {connection.DataSource}, Tablo sayısı: {tableCount}";
    }

    private static async Task<int> ScalarIntAsync(SqlConnection connection, string sql)
    {
        using var command = new SqlCommand(sql, connection);
        var value = await command.ExecuteScalarAsync();

        return Convert.ToInt32(value);
    }

    private static ExamScheduleRow MapExamSchedule(SqlDataReader reader)
    {
        return new ExamScheduleRow
        {
            ExamId = Convert.ToInt32(reader["ExamId"]),
            BolumAdi = reader["BolumAdi"].ToString() ?? "",
            DersKodu = reader["DersKodu"].ToString() ?? "",
            DersAdi = reader["DersAdi"].ToString() ?? "",
            Yariyil = Convert.ToInt32(reader["Yariyil"]),
            Donem = reader["Donem"].ToString() ?? "",
            OgrenciSayisi = Convert.ToInt32(reader["OgrenciSayisi"]),
            SinavTarihi = Convert.ToDateTime(reader["SinavTarihi"]),
            OturumAdi = reader["OturumAdi"].ToString() ?? "",
            BaslangicSaati = (TimeSpan)reader["BaslangicSaati"],
            BitisSaati = (TimeSpan)reader["BitisSaati"],
            OturumSirasi = Convert.ToInt32(reader["OturumSirasi"]),
            SinavDurumu = reader["SinavDurumu"].ToString() ?? ""
        };
    }

    private static AssignmentDetailRow MapAssignmentDetail(SqlDataReader reader)
    {
        return new AssignmentDetailRow
        {
            ExamId = Convert.ToInt32(reader["ExamId"]),
            BolumAdi = reader["BolumAdi"].ToString() ?? "",
            DersKodu = reader["DersKodu"].ToString() ?? "",
            DersAdi = reader["DersAdi"].ToString() ?? "",
            OgrenciSayisi = Convert.ToInt32(reader["OgrenciSayisi"]),
            SinavTarihi = Convert.ToDateTime(reader["SinavTarihi"]),
            OturumAdi = reader["OturumAdi"].ToString() ?? "",
            Derslik = reader["Derslik"].ToString() ?? "",
            DerslikSinavKapasitesi = Convert.ToInt32(reader["DerslikSinavKapasitesi"]),
            GozetmenUnvani = reader["GozetmenUnvani"]?.ToString() ?? "",
            GozetmenAdi = reader["GozetmenAdi"].ToString() ?? "",
            AtamaKaynagi = reader["AtamaKaynagi"].ToString() ?? ""
        };
    }
}