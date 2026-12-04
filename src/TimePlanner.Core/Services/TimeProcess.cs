namespace TimePlanner.Core.Services;

// Gün kuralları için "bugün" bilgisinin okunduğu tek yer (ADR-027).
public static class TimeProcess
{
    // Gün, kullanıcının yerel saatine göre 00:00'da biter (ADR-015).
    // Bugün henüz bitmemiştir, bu yüzden sadece bugünden önceki günler "bitmiş" sayılır.
    public static bool IsDayFinished(DateOnly day)
    {
        return day < DateOnly.FromDateTime(DateTime.Now);
    }
}
