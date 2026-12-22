using System.Drawing;

namespace SchoolAutomation.Common.Theme;

/// <summary>
/// Application theme configuration with color palette
/// Colors extracted from user's image: Primary (#D5CAE4), Secondary (#E1E5EB), Accent (#E59462)
/// </summary>
public static class AppTheme
{
    // ========================================
    // MAIN PALETTE (From User Image)
    // ========================================
    
    /// <summary>Primary color - Lila/Lavender</summary>
    public static Color Primary => ColorTranslator.FromHtml("#D5CAE4");
    
    /// <summary>Secondary color - Light Gray</summary>
    public static Color Secondary => ColorTranslator.FromHtml("#E1E5EB");
    
    /// <summary>Accent color - Orange/Salmon</summary>
    public static Color Accent => ColorTranslator.FromHtml("#E59462");

    // ========================================
    // EXTENDED PALETTE
    // ========================================
    
    /// <summary>Background color - White</summary>
    public static Color Background => Color.White;
    
    /// <summary>Surface color - Light Lila</summary>
    public static Color Surface => ColorTranslator.FromHtml("#EDE8F2");
    
    /// <summary>Card background color</summary>
    public static Color CardBackground => ColorTranslator.FromHtml("#F8F6FB");

    // ========================================
    // TEXT COLORS
    // ========================================
    
    /// <summary>Primary text color - Dark Gray</summary>
    public static Color TextPrimary => ColorTranslator.FromHtml("#2D3436");
    
    /// <summary>Secondary text color - Medium Gray</summary>
    public static Color TextSecondary => ColorTranslator.FromHtml("#636E72");
    
    /// <summary>Light text color - for dark backgrounds</summary>
    public static Color TextLight => Color.White;

    // ========================================
    // STATUS COLORS
    // ========================================
    
    /// <summary>Success color - Green</summary>
    public static Color Success => ColorTranslator.FromHtml("#00B894");
    
    /// <summary>Warning color - Yellow/Orange</summary>
    public static Color Warning => ColorTranslator.FromHtml("#FDCB6E");
    
    /// <summary>Danger color - Red/Coral</summary>
    public static Color Danger => ColorTranslator.FromHtml("#E17055");
    
    /// <summary>Info color - Blue</summary>
    public static Color Info => ColorTranslator.FromHtml("#74B9FF");

    // ========================================
    // DASHBOARD CARD COLORS
    // ========================================
    
    public static Color CardStudents => ColorTranslator.FromHtml("#D5CAE4"); // Lila
    public static Color CardAttendance => ColorTranslator.FromHtml("#E59462"); // Orange
    public static Color CardFees => ColorTranslator.FromHtml("#E17055"); // Coral
    public static Color CardExams => ColorTranslator.FromHtml("#74B9FF"); // Blue

    // ========================================
    // BUTTON COLORS
    // ========================================
    
    public static Color ButtonPrimary => Accent;
    public static Color ButtonPrimaryHover => ColorTranslator.FromHtml("#D4854F");
    public static Color ButtonSecondary => Secondary;
    public static Color ButtonDanger => Danger;

    // ========================================
    // GRID COLORS
    // ========================================
    
    public static Color GridHeader => Primary;
    public static Color GridRowAlternate => ColorTranslator.FromHtml("#F5F3F8");
    public static Color GridSelectedRow => ColorTranslator.FromHtml("#E8E1F0");
    public static Color GridBorder => ColorTranslator.FromHtml("#DDD8E4");

    // ========================================
    // HELPER METHODS
    // ========================================
    
    /// <summary>
    /// Get color with adjusted opacity
    /// </summary>
    public static Color WithAlpha(Color color, int alpha)
    {
        return Color.FromArgb(alpha, color.R, color.G, color.B);
    }

    /// <summary>
    /// Darken a color by percentage
    /// </summary>
    public static Color Darken(Color color, double percentage)
    {
        var factor = 1 - percentage;
        return Color.FromArgb(
            color.A,
            (int)(color.R * factor),
            (int)(color.G * factor),
            (int)(color.B * factor));
    }

    /// <summary>
    /// Lighten a color by percentage
    /// </summary>
    public static Color Lighten(Color color, double percentage)
    {
        return Color.FromArgb(
            color.A,
            (int)(color.R + (255 - color.R) * percentage),
            (int)(color.G + (255 - color.G) * percentage),
            (int)(color.B + (255 - color.B) * percentage));
    }

    /// <summary>
    /// Get contrasting text color (black or white) for a given background
    /// </summary>
    public static Color GetContrastingTextColor(Color background)
    {
        // Calculate luminance
        var luminance = (0.299 * background.R + 0.587 * background.G + 0.114 * background.B) / 255;
        return luminance > 0.5 ? TextPrimary : TextLight;
    }

    // ========================================
    // DEVEXPRESS THEME SETTINGS
    // ========================================
    
    /// <summary>
    /// DevExpress skin name to use
    /// </summary>
    public const string DevExpressSkin = "Office 2019 Colorful";

    /// <summary>
    /// Apply DevExpress theme settings
    /// </summary>
    public static void ApplyDevExpressTheme()
    {
        // This will be called in Program.cs to initialize the theme
        // DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpressSkin);
    }
}
