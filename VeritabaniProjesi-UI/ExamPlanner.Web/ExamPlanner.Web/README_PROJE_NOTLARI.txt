ExamPlanner.Web - Proje Notları

Bu sürümde ASP.NET Core MVC Türkçe arayüz eklendi.

Çalıştırmadan önce SQL Server tarafında ExamPlannerDb veritabanının Context Pack 2'deki SQL scriptleriyle oluşturulmuş olması gerekir.

Connection string:
Server=localhost;Database=ExamPlannerDb;Trusted_Connection=True;TrustServerCertificate=True;

Ana ekranlar:
- Dashboard
- Sınavlar
- Sınav Atama
- Dersler
- Derslikler
- Gözetmenler
- Raporlar
- Loglar
- Veritabanı Test: /DatabaseTest

Sınav Atama ekranı sp_GetRecommendedClassrooms ve sp_CreateExamAssignment stored procedurelerini kullanır.
Rapor ekranları SQL View yapılarından veri çeker.

Not: Örnek hoca/ders verileri final öncesi gerçek bölüm web sitesi verileriyle değiştirilecektir.
