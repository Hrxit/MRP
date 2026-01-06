using MRP.Auth;
using Xunit;

public class AuthTokenStoreTests
{
    [Fact]
    public void CreateToken_ReturnsToken()
    {
        var token = AuthTokenStore.CreateToken("user1");
        Assert.False(string.IsNullOrEmpty(token));
    }

    [Fact]
    public void TokenContainsUsername()
    {
        var token = AuthTokenStore.CreateToken("user1");
        Assert.StartsWith("user1-", token);
    }

    [Fact]
    public void TryGetUsername_ValidToken_ReturnsTrue()
    {
        var token = AuthTokenStore.CreateToken("user1");
        var ok = AuthTokenStore.TryGetUsername(token, out var username);

        Assert.True(ok);
        Assert.Equal("user1", username);
    }

    [Fact]
    public void TryGetUsername_InvalidToken_ReturnsFalse()
    {
        var ok = AuthTokenStore.TryGetUsername("invalid", out _);
        Assert.False(ok);
    }

    [Fact]
    public void Clear_RemovesAllTokens()
    {
        AuthTokenStore.CreateToken("user1");
        AuthTokenStore.Clear();

        var ok = AuthTokenStore.TryGetUsername("anything", out _);
        Assert.False(ok);
    }
}
