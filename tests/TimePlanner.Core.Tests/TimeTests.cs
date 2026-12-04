using TimePlanner.Core.Services;

namespace TimePlanner.Core.Tests;

public class TimeTests
{
    // Tarihler bugüne göre hesaplanır, sabit tarih kullanılmaz (ADR-027).
    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.Now);

    [Fact]
    public void IsDayFinished_Yesterday_ReturnsTrue()
    {
        Assert.True(TimeProcess.IsDayFinished(Today().AddDays(-1)));
    }

    [Fact]
    public void IsDayFinished_LongAgo_ReturnsTrue()
    {
        Assert.True(TimeProcess.IsDayFinished(new DateOnly(2020, 1, 10)));
    }

    [Fact]
    public void IsDayFinished_Today_ReturnsFalse()
    {
        Assert.False(TimeProcess.IsDayFinished(Today()));
    }

    [Fact]
    public void IsDayFinished_Tomorrow_ReturnsFalse()
    {
        Assert.False(TimeProcess.IsDayFinished(Today().AddDays(1)));
    }
}
