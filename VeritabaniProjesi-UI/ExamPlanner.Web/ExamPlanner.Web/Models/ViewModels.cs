namespace ExamPlanner.Web.Models;

public class DashboardViewModel
{
    public int CourseCount { get; set; }
    public int ClassroomCount { get; set; }
    public int InstructorCount { get; set; }
    public int ExamCount { get; set; }
    public int AssignedExamCount { get; set; }
    public int UnassignedExamCount { get; set; }
    public int AssignmentClassroomCount { get; set; }
    public int AssignmentInvigilatorCount { get; set; }
    public SqlObjectCounts ObjectCounts { get; set; } = new();
    public List<ExamScheduleRow> UpcomingExams { get; set; } = new();
}

public class SqlObjectCounts
{
    public int Tables { get; set; }
    public int Views { get; set; }
    public int StoredProcedures { get; set; }
    public int UserDefinedFunctions { get; set; }
    public int Triggers { get; set; }
}

public class ExamScheduleRow
{
    public int ExamId { get; set; }
    public string BolumAdi { get; set; } = string.Empty;
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public int Yariyil { get; set; }
    public string Donem { get; set; } = string.Empty;
    public int OgrenciSayisi { get; set; }
    public DateTime SinavTarihi { get; set; }
    public string OturumAdi { get; set; } = string.Empty;
    public TimeSpan BaslangicSaati { get; set; }
    public TimeSpan BitisSaati { get; set; }
    public int OturumSirasi { get; set; }
    public string SinavDurumu { get; set; } = string.Empty;
}

public class CourseRow
{
    public int CourseId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public int SemesterNo { get; set; }
    public string TermType { get; set; } = string.Empty;
    public int StudentCount { get; set; }
    public string? SourceClassroomCode { get; set; }
    public bool IsRequired { get; set; }
}

public class ClassroomRow
{
    public int ClassroomId { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public int ExamCapacity { get; set; }
    public string RoomGroup { get; set; } = string.Empty;
    public int? FloorNo { get; set; }
    public bool IsActive { get; set; }
}

public class InstructorRow
{
    public int InstructorId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public int Workload { get; set; }
    public int DayCount { get; set; }
}

public class ExamOptionRow
{
    public int ExamId { get; set; }
    public string DisplayText { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int StudentCount { get; set; }
}

public class RecommendedClassroomRow
{
    public int ClassroomId { get; set; }
    public string Derslik { get; set; } = string.Empty;
    public string DerslikTuru { get; set; } = string.Empty;
    public int? Kat { get; set; }
    public int SinavKapasitesi { get; set; }
    public int ToplamKapasite { get; set; }
    public int KapasiteFazlasi { get; set; }
    public int SalonSayisi { get; set; }
}

public class AssignmentDetailRow
{
    public int ExamId { get; set; }
    public string BolumAdi { get; set; } = string.Empty;
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public int OgrenciSayisi { get; set; }
    public DateTime SinavTarihi { get; set; }
    public string OturumAdi { get; set; } = string.Empty;
    public string Derslik { get; set; } = string.Empty;
    public int DerslikSinavKapasitesi { get; set; }
    public string GozetmenUnvani { get; set; } = string.Empty;
    public string GozetmenAdi { get; set; } = string.Empty;
    public string AtamaKaynagi { get; set; } = string.Empty;
}

public class ClassroomUsageRow
{
    public int ClassroomId { get; set; }
    public string Derslik { get; set; } = string.Empty;
    public string DerslikTuru { get; set; } = string.Empty;
    public int SinavKapasitesi { get; set; }
    public int? ExamId { get; set; }
    public DateTime? SinavTarihi { get; set; }
    public string OturumAdi { get; set; } = string.Empty;
    public int? OturumSirasi { get; set; }
    public string DersKodu { get; set; } = string.Empty;
    public string DersAdi { get; set; } = string.Empty;
    public string BolumAdi { get; set; } = string.Empty;
}

public class InstructorWorkloadRow
{
    public int InstructorId { get; set; }
    public string BolumAdi { get; set; } = string.Empty;
    public string Unvan { get; set; } = string.Empty;
    public string GozetmenAdi { get; set; } = string.Empty;
    public int ToplamGorevSayisi { get; set; }
    public int GorevliGunSayisi { get; set; }
}

public class LogRow
{
    public int LogId { get; set; }
    public int ExamId { get; set; }

    public string ExamDisplayName { get; set; } = string.Empty;

    public DateTime? OldExamDate { get; set; }
    public int? OldSessionId { get; set; }

    public string OldSessionName { get; set; } = string.Empty;

    public DateTime? NewExamDate { get; set; }
    public int? NewSessionId { get; set; }

    public string NewSessionName { get; set; } = string.Empty;

    public string ChangedBy { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
    public string? Description { get; set; }
}

public class AssignmentPageViewModel
{
    public List<ExamOptionRow> Exams { get; set; } = new();
    public int? SelectedExamId { get; set; }
    public List<RecommendedClassroomRow> Recommendations { get; set; } = new();
    public List<AssignmentDetailRow> LastAssignmentDetails { get; set; } = new();
}

public class ReportsViewModel
{
    public List<ExamScheduleRow> ExamSchedule { get; set; } = new();
    public List<AssignmentDetailRow> AssignmentDetails { get; set; } = new();
    public List<ClassroomUsageRow> ClassroomUsage { get; set; } = new();
    public List<InstructorWorkloadRow> InstructorWorkloads { get; set; } = new();
}

public class AssignmentResultViewModel
{
    public string Message { get; set; } = string.Empty;
    public int ExamId { get; set; }
    public int AssignedRoomCount { get; set; }
    public int AvailableInstructorCount { get; set; }
    public List<AssignmentDetailRow> Details { get; set; } = new();
}

public class EvaluationCriterionRow
{
    public int CriterionNo { get; set; }
    public string Category { get; set; } = string.Empty;
    public string CriterionName { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string EvidenceText { get; set; } = string.Empty;
}