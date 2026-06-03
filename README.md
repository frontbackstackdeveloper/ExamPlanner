````



Connection string:



```text

Server=localhost;Database=ExamPlannerDb;Trusted\_Connection=True;TrustServerCertificate=True;

````



\## Kurulum



1\. SQL Server ve SQL Server Management Studio kurulu olmalıdır.

2\. `database/ExamPlannerDb.bak` dosyası SQL Server üzerinde restore edilir.

3\. Restore edilen veritabanı adı `ExamPlannerDb` olmalıdır.

4\. Visual Studio ile `VeritabaniProjesi-UI/ExamPlanner.Web/ExamPlanner.Web.slnx` dosyası açılır.

5\. `appsettings.json` içindeki connection string kontrol edilir.

6\. Proje çalıştırılır.

7\. Yönetici girişi ile Dashboard, Kriterler, Sınav Atama, Raporlar ve Loglar ekranları test edilir.



\## Sunum Canlı Demo



Sunumda canlı demo için kullanılacak sınav:



```text

MAK 1106 - Statik

```



Bu sınavda sistem 150 öğrenci için 309, 310 ve 311 salonlarını önerir. Toplam kapasite 150, kapasite fazlası 0 olur.



