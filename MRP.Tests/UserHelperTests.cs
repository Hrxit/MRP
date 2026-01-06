using Xunit;
using MRP.Helpers;

public class UserHelperTests
{
    [Fact]
    public void GetUserIdByUsername_ThrowsForUnknownUser()
    {
        Assert.ThrowsAny<Exception>(() =>
        {
            UserHelper.GetUserIdByUsername("does_not_exist");
        });
    }

    [Fact]
    public void Username_IsCaseSensitive()
    {
        Assert.ThrowsAny<Exception>(() =>
        {
            UserHelper.GetUserIdByUsername("ADMIN");
        });
    }

    [Fact]
    public void EmptyUsername_Throws()
    {
        Assert.ThrowsAny<Exception>(() =>
        {
            UserHelper.GetUserIdByUsername("");
        });
    }

    [Fact]
    public void NullUsername_Throws()
    {
        Assert.ThrowsAny<Exception>(() =>
        {
            UserHelper.GetUserIdByUsername(null!);
        });
    }

    [Fact]
    public void WhitespaceUsername_Throws()
    {
        Assert.ThrowsAny<Exception>(() =>
        {
            UserHelper.GetUserIdByUsername(" ");
        });
    }
}
