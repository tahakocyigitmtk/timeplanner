namespace TimePlanner.Core.Common;

public enum ErrorCode
{
    NotFound,        // görev/blok/kategori bulunamadı
    DayFrozen,       // bitmiş günün planı değiştirilemez
    InvalidPlan,     // plan süresi 0'dan büyük olmalı
}