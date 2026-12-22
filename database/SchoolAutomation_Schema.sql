-- =============================================
-- ÖZEL OKUL OTOMASYONU - VERİTABANI ŞEMASI
-- SQL Server Database Schema
-- =============================================

-- Veritabanı oluştur
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SchoolAutomationDB')
BEGIN
    CREATE DATABASE SchoolAutomationDB;
END
GO

USE SchoolAutomationDB;
GO

-- =============================================
-- TABLO: Roles (Roller)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Roles')
BEGIN
    CREATE TABLE Roles (
        RoleId INT IDENTITY(1,1) PRIMARY KEY,
        RoleName NVARCHAR(50) NOT NULL UNIQUE,
        Description NVARCHAR(200) NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL
    );
END
GO

-- =============================================
-- TABLO: Permissions (Yetkiler)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Permissions')
BEGIN
    CREATE TABLE Permissions (
        PermissionId INT IDENTITY(1,1) PRIMARY KEY,
        [Key] NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(200) NULL,
        Module NVARCHAR(50) NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- =============================================
-- TABLO: RolePermissions (Rol-Yetki İlişkisi)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RolePermissions')
BEGIN
    CREATE TABLE RolePermissions (
        RoleId INT NOT NULL,
        PermissionId INT NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        PRIMARY KEY (RoleId, PermissionId),
        CONSTRAINT FK_RolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId) ON DELETE CASCADE,
        CONSTRAINT FK_RolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES Permissions(PermissionId) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- TABLO: Users (Kullanıcılar)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(256) NOT NULL,
        Email NVARCHAR(100) NULL,
        FullName NVARCHAR(100) NULL,
        RoleId INT NOT NULL,
        IsActive BIT DEFAULT 1,
        LastLoginAt DATETIME2 NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
    );
END
GO

-- =============================================
-- TABLO: Classes (Sınıflar)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Classes')
BEGIN
    CREATE TABLE Classes (
        ClassId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(50) NOT NULL,
        Grade INT NOT NULL,
        Section NVARCHAR(10) NULL,
        Capacity INT DEFAULT 30,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL
    );
END
GO

-- =============================================
-- TABLO: Students (Öğrenciler)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Students')
BEGIN
    CREATE TABLE Students (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        TcNo NVARCHAR(11) NOT NULL,
        StudentNumber NVARCHAR(20) NULL,
        Name NVARCHAR(50) NOT NULL,
        Surname NVARCHAR(50) NOT NULL,
        BirthDate DATE NULL,
        Gender NVARCHAR(10) NULL,
        Phone NVARCHAR(20) NULL,
        Email NVARCHAR(100) NULL,
        Address NVARCHAR(500) NULL,
        ClassId INT NULL,
        Status NVARCHAR(20) DEFAULT 'Active',
        EnrollmentDate DATE DEFAULT GETDATE(),
        PhotoPath NVARCHAR(500) NULL,
        Notes NVARCHAR(MAX) NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_Students_Classes FOREIGN KEY (ClassId) REFERENCES Classes(ClassId),
        CONSTRAINT UQ_Students_TcNo UNIQUE (TcNo)
    );
END
GO

-- =============================================
-- TABLO: Parents (Veliler)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Parents')
BEGIN
    CREATE TABLE Parents (
        ParentId INT IDENTITY(1,1) PRIMARY KEY,
        TcNo NVARCHAR(11) NULL,
        Name NVARCHAR(50) NOT NULL,
        Surname NVARCHAR(50) NOT NULL,
        Phone NVARCHAR(20) NULL,
        Phone2 NVARCHAR(20) NULL,
        Email NVARCHAR(100) NULL,
        Address NVARCHAR(500) NULL,
        Occupation NVARCHAR(100) NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL
    );
END
GO

-- =============================================
-- TABLO: StudentParents (Öğrenci-Veli İlişkisi)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StudentParents')
BEGIN
    CREATE TABLE StudentParents (
        StudentParentId INT IDENTITY(1,1) PRIMARY KEY,
        StudentId INT NOT NULL,
        ParentId INT NOT NULL,
        RelationType NVARCHAR(30) NOT NULL, -- Anne, Baba, Vasi, Diger
        IsPrimaryContact BIT DEFAULT 0,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        CONSTRAINT FK_StudentParents_Students FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
        CONSTRAINT FK_StudentParents_Parents FOREIGN KEY (ParentId) REFERENCES Parents(ParentId) ON DELETE CASCADE,
        CONSTRAINT UQ_StudentParents UNIQUE (StudentId, ParentId)
    );
END
GO

-- =============================================
-- TABLO: Teachers (Öğretmenler)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Teachers')
BEGIN
    CREATE TABLE Teachers (
        TeacherId INT IDENTITY(1,1) PRIMARY KEY,
        TcNo NVARCHAR(11) NULL,
        Name NVARCHAR(50) NOT NULL,
        Surname NVARCHAR(50) NOT NULL,
        Branch NVARCHAR(100) NULL,
        Phone NVARCHAR(20) NULL,
        Email NVARCHAR(100) NULL,
        Address NVARCHAR(500) NULL,
        HireDate DATE NULL,
        Status NVARCHAR(20) DEFAULT 'Active',
        PhotoPath NVARCHAR(500) NULL,
        UserId INT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_Teachers_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );
END
GO

-- =============================================
-- TABLO: Courses (Dersler)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Courses')
BEGIN
    CREATE TABLE Courses (
        CourseId INT IDENTITY(1,1) PRIMARY KEY,
        CourseName NVARCHAR(100) NOT NULL,
        CourseCode NVARCHAR(20) NULL,
        WeeklyHour INT DEFAULT 0,
        Description NVARCHAR(500) NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL
    );
END
GO

-- =============================================
-- TABLO: TeacherCourses (Öğretmen-Ders İlişkisi)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TeacherCourses')
BEGIN
    CREATE TABLE TeacherCourses (
        TeacherCourseId INT IDENTITY(1,1) PRIMARY KEY,
        TeacherId INT NOT NULL,
        CourseId INT NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        CONSTRAINT FK_TeacherCourses_Teachers FOREIGN KEY (TeacherId) REFERENCES Teachers(TeacherId) ON DELETE CASCADE,
        CONSTRAINT FK_TeacherCourses_Courses FOREIGN KEY (CourseId) REFERENCES Courses(CourseId) ON DELETE CASCADE,
        CONSTRAINT UQ_TeacherCourses UNIQUE (TeacherId, CourseId)
    );
END
GO

-- =============================================
-- TABLO: Schedule (Ders Programı)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Schedule')
BEGIN
    CREATE TABLE Schedule (
        ScheduleId INT IDENTITY(1,1) PRIMARY KEY,
        ClassId INT NOT NULL,
        CourseId INT NOT NULL,
        TeacherId INT NOT NULL,
        DayOfWeek INT NOT NULL, -- 1=Pazartesi, 2=Salı, ...
        StartTime TIME NOT NULL,
        EndTime TIME NOT NULL,
        Classroom NVARCHAR(50) NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_Schedule_Classes FOREIGN KEY (ClassId) REFERENCES Classes(ClassId),
        CONSTRAINT FK_Schedule_Courses FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
        CONSTRAINT FK_Schedule_Teachers FOREIGN KEY (TeacherId) REFERENCES Teachers(TeacherId)
    );
END
GO

-- =============================================
-- TABLO: Attendance (Devamsızlık)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Attendance')
BEGIN
    CREATE TABLE Attendance (
        AttendanceId INT IDENTITY(1,1) PRIMARY KEY,
        StudentId INT NOT NULL,
        Date DATE NOT NULL,
        IsPresent BIT NOT NULL DEFAULT 1,
        IsExcused BIT DEFAULT 0,
        Note NVARCHAR(500) NULL,
        RecordedBy INT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_Attendance_Students FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
        CONSTRAINT FK_Attendance_Users FOREIGN KEY (RecordedBy) REFERENCES Users(UserId),
        CONSTRAINT UQ_Attendance_StudentDate UNIQUE (StudentId, Date)
    );
END
GO

-- =============================================
-- TABLO: Exams (Sınavlar)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Exams')
BEGIN
    CREATE TABLE Exams (
        ExamId INT IDENTITY(1,1) PRIMARY KEY,
        CourseId INT NOT NULL,
        ClassId INT NOT NULL,
        ExamName NVARCHAR(100) NOT NULL,
        ExamDate DATE NOT NULL,
        ExamType NVARCHAR(50) NOT NULL, -- Yazili, Sozlu, Performans, Proje
        MaxScore DECIMAL(5,2) DEFAULT 100,
        Weight DECIMAL(5,2) DEFAULT 1,
        Description NVARCHAR(500) NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_Exams_Courses FOREIGN KEY (CourseId) REFERENCES Courses(CourseId),
        CONSTRAINT FK_Exams_Classes FOREIGN KEY (ClassId) REFERENCES Classes(ClassId)
    );
END
GO

-- =============================================
-- TABLO: Grades (Notlar)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Grades')
BEGIN
    CREATE TABLE Grades (
        GradeId INT IDENTITY(1,1) PRIMARY KEY,
        ExamId INT NOT NULL,
        StudentId INT NOT NULL,
        Score DECIMAL(5,2) NULL,
        LetterGrade NVARCHAR(5) NULL,
        Note NVARCHAR(500) NULL,
        EnteredBy INT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_Grades_Exams FOREIGN KEY (ExamId) REFERENCES Exams(ExamId) ON DELETE CASCADE,
        CONSTRAINT FK_Grades_Students FOREIGN KEY (StudentId) REFERENCES Students(StudentId),
        CONSTRAINT FK_Grades_Users FOREIGN KEY (EnteredBy) REFERENCES Users(UserId),
        CONSTRAINT UQ_Grades_ExamStudent UNIQUE (ExamId, StudentId),
        CONSTRAINT CHK_Grades_Score CHECK (Score >= 0 AND Score <= 100)
    );
END
GO

-- =============================================
-- TABLO: Fees (Tahakkuklar)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Fees')
BEGIN
    CREATE TABLE Fees (
        FeeId INT IDENTITY(1,1) PRIMARY KEY,
        StudentId INT NOT NULL,
        Period NVARCHAR(50) NOT NULL, -- 2024-2025 Güz, Ocak 2025, vb.
        FeeType NVARCHAR(50) NULL, -- Ögretim, Yemek, Servis, Diger
        Amount DECIMAL(18,2) NOT NULL,
        DueDate DATE NOT NULL,
        Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, PartiallyPaid, Paid, Overdue
        Description NVARCHAR(500) NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 NULL,
        CONSTRAINT FK_Fees_Students FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE
    );
END
GO

-- =============================================
-- TABLO: Payments (Ödemeler)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Payments')
BEGIN
    CREATE TABLE Payments (
        PaymentId INT IDENTITY(1,1) PRIMARY KEY,
        FeeId INT NOT NULL,
        PaidAmount DECIMAL(18,2) NOT NULL,
        PaidDate DATE NOT NULL,
        PaymentType NVARCHAR(50) NULL, -- Nakit, Kredi Kartı, Havale, EFT
        ReceiptNumber NVARCHAR(50) NULL,
        ReceivedBy INT NULL,
        Note NVARCHAR(500) NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        CONSTRAINT FK_Payments_Fees FOREIGN KEY (FeeId) REFERENCES Fees(FeeId) ON DELETE CASCADE,
        CONSTRAINT FK_Payments_Users FOREIGN KEY (ReceivedBy) REFERENCES Users(UserId)
    );
END
GO

-- =============================================
-- INDEXLER
-- =============================================

-- Students indexleri
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Students_ClassId')
    CREATE INDEX IX_Students_ClassId ON Students(ClassId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Students_Status')
    CREATE INDEX IX_Students_Status ON Students(Status);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Students_Name')
    CREATE INDEX IX_Students_Name ON Students(Name, Surname);

-- Attendance indexleri
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Attendance_Date')
    CREATE INDEX IX_Attendance_Date ON Attendance(Date);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Attendance_StudentId')
    CREATE INDEX IX_Attendance_StudentId ON Attendance(StudentId);

-- Grades indexleri
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Grades_StudentId')
    CREATE INDEX IX_Grades_StudentId ON Grades(StudentId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Grades_ExamId')
    CREATE INDEX IX_Grades_ExamId ON Grades(ExamId);

-- Fees indexleri
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Fees_StudentId')
    CREATE INDEX IX_Fees_StudentId ON Fees(StudentId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Fees_Status')
    CREATE INDEX IX_Fees_Status ON Fees(Status);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Fees_DueDate')
    CREATE INDEX IX_Fees_DueDate ON Fees(DueDate);

-- Schedule indexleri
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Schedule_ClassId')
    CREATE INDEX IX_Schedule_ClassId ON Schedule(ClassId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Schedule_TeacherId')
    CREATE INDEX IX_Schedule_TeacherId ON Schedule(TeacherId);

-- Exams indexleri
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Exams_ClassId')
    CREATE INDEX IX_Exams_ClassId ON Exams(ClassId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Exams_ExamDate')
    CREATE INDEX IX_Exams_ExamDate ON Exams(ExamDate);

-- Users indexleri
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_RoleId')
    CREATE INDEX IX_Users_RoleId ON Users(RoleId);

GO

-- =============================================
-- SEED DATA (Başlangıç Verileri)
-- =============================================

-- Rolleri ekle
IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName = 'Admin')
BEGIN
    INSERT INTO Roles (RoleName, Description) VALUES 
    ('Admin', 'Sistem Yöneticisi - Tam Yetki'),
    ('Secretary', 'Sekreter - Öğrenci/Veli/Ödeme İşlemleri'),
    ('Teacher', 'Öğretmen - Devamsızlık/Not Girişi');
END
GO

-- Temel yetkileri ekle
IF NOT EXISTS (SELECT * FROM Permissions WHERE [Key] = 'Students.View')
BEGIN
    INSERT INTO Permissions ([Key], Description, Module) VALUES 
    -- Öğrenci Modülü
    ('Students.View', 'Öğrenci listesini görüntüleme', 'Students'),
    ('Students.Create', 'Yeni öğrenci ekleme', 'Students'),
    ('Students.Edit', 'Öğrenci bilgilerini düzenleme', 'Students'),
    ('Students.Delete', 'Öğrenci silme', 'Students'),
    -- Öğretmen Modülü
    ('Teachers.View', 'Öğretmen listesini görüntüleme', 'Teachers'),
    ('Teachers.Create', 'Yeni öğretmen ekleme', 'Teachers'),
    ('Teachers.Edit', 'Öğretmen bilgilerini düzenleme', 'Teachers'),
    ('Teachers.Delete', 'Öğretmen silme', 'Teachers'),
    -- Sınıf Modülü
    ('Classes.View', 'Sınıf listesini görüntüleme', 'Classes'),
    ('Classes.Create', 'Yeni sınıf ekleme', 'Classes'),
    ('Classes.Edit', 'Sınıf bilgilerini düzenleme', 'Classes'),
    ('Classes.Delete', 'Sınıf silme', 'Classes'),
    -- Devamsızlık Modülü
    ('Attendance.View', 'Devamsızlık listesini görüntüleme', 'Attendance'),
    ('Attendance.Create', 'Yoklama alma', 'Attendance'),
    ('Attendance.Edit', 'Devamsızlık düzenleme', 'Attendance'),
    -- Not Modülü
    ('Grades.View', 'Not listesini görüntüleme', 'Grades'),
    ('Grades.Create', 'Not girişi', 'Grades'),
    ('Grades.Edit', 'Not düzenleme', 'Grades'),
    -- Ödeme Modülü
    ('Fees.View', 'Ödeme listesini görüntüleme', 'Fees'),
    ('Fees.Create', 'Tahakkuk oluşturma', 'Fees'),
    ('Fees.Edit', 'Tahakkuk düzenleme', 'Fees'),
    ('Payments.Create', 'Ödeme alma', 'Fees'),
    -- Raporlar
    ('Reports.View', 'Raporları görüntüleme', 'Reports'),
    ('Reports.Export', 'Rapor dışa aktarma', 'Reports'),
    -- Ayarlar
    ('Settings.View', 'Ayarları görüntüleme', 'Settings'),
    ('Settings.Edit', 'Ayarları düzenleme', 'Settings'),
    ('Users.Manage', 'Kullanıcı yönetimi', 'Settings');
END
GO

-- Admin rolüne tüm yetkileri ver
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT r.RoleId, p.PermissionId 
FROM Roles r, Permissions p 
WHERE r.RoleName = 'Admin'
AND NOT EXISTS (
    SELECT 1 FROM RolePermissions rp 
    WHERE rp.RoleId = r.RoleId AND rp.PermissionId = p.PermissionId
);
GO

-- Secretary rolüne belirli yetkileri ver
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT r.RoleId, p.PermissionId 
FROM Roles r, Permissions p 
WHERE r.RoleName = 'Secretary'
AND p.[Key] IN (
    'Students.View', 'Students.Create', 'Students.Edit',
    'Classes.View',
    'Attendance.View',
    'Fees.View', 'Fees.Create', 'Fees.Edit', 'Payments.Create',
    'Reports.View', 'Reports.Export'
)
AND NOT EXISTS (
    SELECT 1 FROM RolePermissions rp 
    WHERE rp.RoleId = r.RoleId AND rp.PermissionId = p.PermissionId
);
GO

-- Teacher rolüne belirli yetkileri ver
INSERT INTO RolePermissions (RoleId, PermissionId)
SELECT r.RoleId, p.PermissionId 
FROM Roles r, Permissions p 
WHERE r.RoleName = 'Teacher'
AND p.[Key] IN (
    'Students.View',
    'Classes.View',
    'Attendance.View', 'Attendance.Create', 'Attendance.Edit',
    'Grades.View', 'Grades.Create', 'Grades.Edit',
    'Reports.View'
)
AND NOT EXISTS (
    SELECT 1 FROM RolePermissions rp 
    WHERE rp.RoleId = r.RoleId AND rp.PermissionId = p.PermissionId
);
GO

-- Admin kullanıcısı oluştur (şifre: Admin123!)
IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, PasswordHash, Email, FullName, RoleId, IsActive)
    SELECT 'admin', 
           'AQAAAAIAAYagAAAAEH8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8kP8=', -- Placeholder hash
           'admin@schoolautomation.com',
           'Sistem Yöneticisi',
           RoleId,
           1
    FROM Roles WHERE RoleName = 'Admin';
END
GO

-- Örnek sınıflar
IF NOT EXISTS (SELECT * FROM Classes WHERE Name = '9-A')
BEGIN
    INSERT INTO Classes (Name, Grade, Section, Capacity) VALUES 
    ('9-A', 9, 'A', 30),
    ('9-B', 9, 'B', 30),
    ('10-A', 10, 'A', 28),
    ('10-B', 10, 'B', 28),
    ('11-A', 11, 'A', 25),
    ('11-B', 11, 'B', 25),
    ('12-A', 12, 'A', 24),
    ('12-B', 12, 'B', 24);
END
GO

-- Örnek dersler
IF NOT EXISTS (SELECT * FROM Courses WHERE CourseName = 'Matematik')
BEGIN
    INSERT INTO Courses (CourseName, CourseCode, WeeklyHour) VALUES 
    ('Matematik', 'MAT', 6),
    ('Fizik', 'FIZ', 4),
    ('Kimya', 'KIM', 4),
    ('Biyoloji', 'BIY', 4),
    ('Türk Dili ve Edebiyatı', 'TDE', 5),
    ('Tarih', 'TAR', 2),
    ('Coğrafya', 'COG', 2),
    ('İngilizce', 'ING', 6),
    ('Beden Eğitimi', 'BED', 2),
    ('Görsel Sanatlar', 'GOR', 1),
    ('Müzik', 'MUZ', 1);
END
GO

PRINT 'Veritabanı şeması başarıyla oluşturuldu!';
GO
