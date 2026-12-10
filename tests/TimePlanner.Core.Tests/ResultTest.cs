using TimePlanner.Core.Common;
namespace TimePlanner.Core.Tests;


public class ResultTest
{
    [Fact]
    public void Success()
    {
        var result = Result.Success();
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Fail()
    {
        var result = Result.Fail(ErrorCode.DayFrozen);
        Assert.Equal(ErrorCode.DayFrozen, result.Error);
    }
}