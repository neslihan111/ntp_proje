-- SADECE OKUR. Programın ekranlarda gösterdiği sorguların aynısını çalıştırır.
SET NOCOUNT ON;
SELECT t.name AS Tablo, SUM(p.rows) AS KayitSayisi FROM sys.tables t JOIN sys.partitions p ON p.object_id=t.object_id AND p.index_id IN (0,1) WHERE t.name<>'__EFMigrationsHistory' GROUP BY t.name ORDER BY t.name;
SELECT (SELECT COUNT(*) FROM Students WHERE Status='Active') AS AktifOgrenci,
 (SELECT COUNT(*) FROM Attendances WHERE IsPresent=0 AND Date='20261223') AS Devamsiz23Aralik,
 (SELECT COUNT(*) FROM Exams WHERE ExamDate BETWEEN '20261223' AND '20261230') AS Sinav23Aralik,
 (SELECT SUM(f.Amount) FROM Fees f WHERE f.Status<>'Paid')-(SELECT ISNULL(SUM(p.PaidAmount),0) FROM Payments p JOIN Fees f ON f.FeeId=p.FeeId WHERE f.Status<>'Paid') AS OdenmemisBorc;
SELECT Status AS UcretDurumu, COUNT(*) AS Adet, SUM(Amount) AS Tutar FROM Fees GROUP BY Status ORDER BY Status;
SELECT 'Odenmis ama eksik' AS Kontrol, COUNT(*) AS Hata FROM Fees f WHERE f.Status='Paid' AND f.Amount<>(SELECT ISNULL(SUM(p.PaidAmount),0) FROM Payments p WHERE p.FeeId=f.FeeId)
UNION ALL SELECT 'Fazla odeme', COUNT(*) FROM Fees f WHERE f.Amount<(SELECT ISNULL(SUM(p.PaidAmount),0) FROM Payments p WHERE p.FeeId=f.FeeId)
UNION ALL SELECT 'Baska sinifin sinavindan not', COUNT(*) FROM Grades g JOIN Exams e ON e.ExamId=g.ExamId JOIN Students s ON s.StudentId=g.StudentId WHERE s.ClassId<>e.ClassId
UNION ALL SELECT 'Ogretmen ders cakismasi', COUNT(*) FROM (SELECT TeacherId,DayOfWeek,StartTime FROM Schedules GROUP BY TeacherId,DayOfWeek,StartTime HAVING COUNT(*)>1) z
UNION ALL SELECT 'Kapasitesi asilan sinif', COUNT(*) FROM Classes c WHERE c.Capacity<(SELECT COUNT(*) FROM Students s WHERE s.ClassId=c.ClassId);
SELECT s.Name+' '+s.Surname AS Ogrenci, e.ExamName AS Sinav, e.ExamDate AS Tarih, g.Score AS Puan FROM Grades g JOIN Exams e ON e.ExamId=g.ExamId JOIN Students s ON s.StudentId=g.StudentId WHERE s.TcNo='90000000011' ORDER BY e.ExamDate;
SELECT s.Name+' '+s.Surname AS Ogrenci, (SELECT COUNT(*) FROM Attendances a WHERE a.StudentId=s.StudentId AND a.IsPresent=0 AND a.Date>='20261209') AS Son14GunDevamsiz,
 (SELECT AVG(g.Score) FROM Grades g WHERE g.StudentId=s.StudentId) AS Ortalama, (SELECT AVG(g.Score) FROM Grades g JOIN Students z ON z.StudentId=g.StudentId WHERE z.ClassId=s.ClassId) AS SinifOrtalamasi FROM Students s WHERE s.TcNo='90000000011';
SELECT u.Username AS Kullanici, r.RoleName AS Rol, (SELECT COUNT(*) FROM RolePermissions x WHERE x.RoleId=r.RoleId) AS YetkiSayisi FROM Users u JOIN Roles r ON r.RoleId=u.RoleId ORDER BY u.UserId;
