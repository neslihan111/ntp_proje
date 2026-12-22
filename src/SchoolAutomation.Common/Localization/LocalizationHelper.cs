using System.Globalization;
using System.Resources;

namespace SchoolAutomation.Common.Localization;

/// <summary>
/// Localization helper for Turkish UI strings
/// </summary>
public static class LocalizationHelper
{
    private static ResourceManager? _resourceManager;
    private static CultureInfo _currentCulture = new CultureInfo("tr-TR");

    /// <summary>
    /// Initialize the localization helper with resource manager
    /// </summary>
    public static void Initialize(ResourceManager resourceManager)
    {
        _resourceManager = resourceManager;
    }

    /// <summary>
    /// Get localized string by key
    /// </summary>
    public static string GetString(string key)
    {
        if (_resourceManager == null) return key;
        
        try
        {
            return _resourceManager.GetString(key, _currentCulture) ?? key;
        }
        catch
        {
            return key;
        }
    }

    /// <summary>
    /// Get localized string with format parameters
    /// </summary>
    public static string GetString(string key, params object[] args)
    {
        var format = GetString(key);
        try
        {
            return string.Format(format, args);
        }
        catch
        {
            return format;
        }
    }

    /// <summary>
    /// Short alias for GetString
    /// </summary>
    public static string T(string key) => GetString(key);

    /// <summary>
    /// Short alias for GetString with format
    /// </summary>
    public static string T(string key, params object[] args) => GetString(key, args);

    // ========================================
    // PRE-DEFINED TURKISH STRINGS
    // ========================================
    
    public static class Strings
    {
        // Application
        public const string AppTitle = "Özel Okul Otomasyonu";
        
        // Menu Items
        public const string MenuDashboard = "Kontrol Paneli";
        public const string MenuStudents = "Öğrenciler";
        public const string MenuTeachers = "Öğretmenler";
        public const string MenuClasses = "Sınıflar";
        public const string MenuCourses = "Dersler";
        public const string MenuAttendance = "Devamsızlık";
        public const string MenuGrades = "Notlar";
        public const string MenuExams = "Sınavlar";
        public const string MenuFees = "Ödemeler";
        public const string MenuReports = "Raporlar";
        public const string MenuSettings = "Ayarlar";
        
        // Common Actions
        public const string ActionNew = "Yeni";
        public const string ActionEdit = "Düzenle";
        public const string ActionDelete = "Sil";
        public const string ActionSave = "Kaydet";
        public const string ActionCancel = "İptal";
        public const string ActionRefresh = "Yenile";
        public const string ActionExport = "Dışa Aktar";
        public const string ActionSearch = "Ara";
        public const string ActionFilter = "Filtrele";
        public const string ActionClear = "Temizle";
        public const string ActionClose = "Kapat";
        public const string ActionPrint = "Yazdır";
        
        // Dialogs
        public const string DialogConfirmDelete = "Silme işlemi geri alınamaz. Devam edilsin mi?";
        public const string DialogConfirmExit = "Kaydetmeden çıkmak istiyor musunuz?";
        public const string DialogSuccess = "İşlem başarıyla tamamlandı.";
        public const string DialogError = "Bir hata oluştu.";
        public const string DialogWarning = "Uyarı";
        public const string DialogInfo = "Bilgi";
        
        // Validation
        public const string ValidationRequired = "Bu alan zorunludur.";
        public const string ValidationInvalidEmail = "Geçerli bir e-posta adresi giriniz.";
        public const string ValidationInvalidPhone = "Geçerli bir telefon numarası giriniz.";
        public const string ValidationInvalidTcNo = "Geçerli bir TC Kimlik Numarası giriniz.";
        public const string ValidationFillRequired = "Zorunlu alanları doldurunuz.";
        
        // Student
        public const string StudentTitle = "Öğrenci";
        public const string StudentList = "Öğrenci Listesi";
        public const string StudentNew = "Yeni Öğrenci";
        public const string StudentEdit = "Öğrenci Düzenle";
        public const string StudentDetail = "Öğrenci Detayı";
        public const string StudentTcNo = "TC Kimlik No";
        public const string StudentNumber = "Öğrenci No";
        public const string StudentName = "Ad";
        public const string StudentSurname = "Soyad";
        public const string StudentBirthDate = "Doğum Tarihi";
        public const string StudentGender = "Cinsiyet";
        public const string StudentPhone = "Telefon";
        public const string StudentEmail = "E-posta";
        public const string StudentAddress = "Adres";
        public const string StudentClass = "Sınıf";
        public const string StudentStatus = "Durum";
        public const string StudentEnrollmentDate = "Kayıt Tarihi";
        public const string StudentPhoto = "Fotoğraf";
        public const string StudentNotes = "Notlar";
        
        // Status values
        public const string StatusActive = "Aktif";
        public const string StatusInactive = "Pasif";
        public const string StatusGraduated = "Mezun";
        public const string StatusTransferred = "Nakil";
        
        // Gender values
        public const string GenderMale = "Erkek";
        public const string GenderFemale = "Kız";
        
        // Dashboard
        public const string DashboardTitle = "Kontrol Paneli";
        public const string DashboardTotalStudents = "Toplam Öğrenci";
        public const string DashboardTodayAbsence = "Bugünkü Devamsızlık";
        public const string DashboardUnpaidFees = "Ödenmemiş Borç";
        public const string DashboardThisWeekExams = "Bu Hafta Sınav";
        public const string DashboardQuickActions = "Hızlı İşlemler";
        public const string DashboardNewStudent = "Yeni Öğrenci";
        public const string DashboardTakeAttendance = "Yoklama Al";
        public const string DashboardReceivePayment = "Ödeme Al";
        public const string DashboardAddExam = "Sınav Ekle";
        public const string DashboardTodayAbsent = "Bugün Devamsız Olanlar";
        public const string DashboardUpcomingPayments = "Yaklaşan Ödemeler";
        public const string DashboardUpcomingExams = "Bu Hafta Sınavları";
        public const string DashboardAttendanceTrend = "Son 7 Gün Devamsızlık";
        public const string DashboardFeeStatus = "Ödeme Durumu";
        
        // Attendance
        public const string AttendanceTitle = "Devamsızlık";
        public const string AttendancePresent = "Var";
        public const string AttendanceAbsent = "Yok";
        public const string AttendanceExcused = "İzinli";
        public const string AttendanceDate = "Tarih";
        public const string AttendanceNote = "Not";
        
        // Fees
        public const string FeeTitle = "Tahakkuk";
        public const string FeeAmount = "Tutar";
        public const string FeeDueDate = "Son Ödeme Tarihi";
        public const string FeeStatus = "Durum";
        public const string FeePaid = "Ödendi";
        public const string FeePending = "Beklemede";
        public const string FeeOverdue = "Gecikmiş";
        public const string FeePartiallyPaid = "Kısmi Ödendi";
        
        // Payment
        public const string PaymentTitle = "Ödeme";
        public const string PaymentAmount = "Ödeme Tutarı";
        public const string PaymentDate = "Ödeme Tarihi";
        public const string PaymentType = "Ödeme Türü";
        public const string PaymentCash = "Nakit";
        public const string PaymentCreditCard = "Kredi Kartı";
        public const string PaymentTransfer = "Havale/EFT";
        
        // Login
        public const string LoginTitle = "Giriş";
        public const string LoginUsername = "Kullanıcı Adı";
        public const string LoginPassword = "Şifre";
        public const string LoginButton = "Giriş Yap";
        public const string LoginFailed = "Kullanıcı adı veya şifre hatalı.";
        public const string LoginInactiveAccount = "Bu hesap devre dışı bırakılmış.";
        
        // Tabs (Student Detail)
        public const string TabGeneral = "Genel";
        public const string TabContact = "İletişim";
        public const string TabParents = "Veli";
        public const string TabAttendance = "Devamsızlık";
        public const string TabGrades = "Notlar";
        public const string TabFees = "Ödemeler";
        public const string TabDocuments = "Belgeler";
        
        // Risk Assessment (AI/Başarı Analizi)
        public const string TabRiskAnalysis = "Başarı Analizi";
        public const string RiskScore = "Risk Skoru";
        public const string RiskLevel = "Risk Seviyesi";
        public const string RiskReasons = "Risk Nedenleri";
        public const string RiskLow = "Düşük Risk";
        public const string RiskMedium = "Orta Risk";
        public const string RiskHigh = "Yüksek Risk";
        public const string RiskCritical = "Kritik Risk";
        public const string GradeTrend = "Not Trendi";
        public const string PerformanceSummary = "Performans Özeti";
        public const string NoRiskDetected = "Risk faktörü tespit edilmedi";
        
        // AI Parent Message
        public const string AiTabParentMessage = "Veli Mesajı";
        public const string AiGenerateDraft = "AI Taslak Oluştur";
        public const string AiMessageSubject = "Konu";
        public const string AiMessageBody = "Mesaj İçeriği";
        public const string AiGenerating = "Taslak oluşturuluyor...";
        public const string AiCopyToClipboard = "Panoya Kopyala";
        public const string AiCopySuccess = "Mesaj panoya kopyalandı.";
        public const string AiGenerateSuccess = "Taslak başarıyla oluşturuldu.";
        public const string AiGenerateError = "Taslak oluşturulurken hata oluştu.";
        public const string AiApiKeyMissing = "AI API anahtarı yapılandırılmamış.";
    }
}
