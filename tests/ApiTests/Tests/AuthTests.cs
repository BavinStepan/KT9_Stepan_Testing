using System.Net;
using ApiTests.Fixtures;
using ApiTests.Infrastructure;

namespace ApiTests.Tests;

[Collection("api")]
public sealed class AuthTests
{
    private readonly ApiFixture _api;

    public AuthTests(ApiFixture api) => _api = api;

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        var response = await _api.Client.LoginAsync(TestUserFactory.DefaultEmail, TestUserFactory.DefaultPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Data);
        Assert.True(response.Data!.Success);
        Assert.False(string.IsNullOrWhiteSpace(response.Data.Data!.Token));
        Assert.Equal(64, response.Data.Data.Token.Length);
        Assert.Equal(TestUserFactory.DefaultEmail, response.Data.Data.Email);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        var response = await _api.Client.LoginAsync(TestUserFactory.DefaultEmail, "Wrong!Pass2026");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False(response.Data!.Success);
        Assert.Empty(response.Data.Data?.Token ?? string.Empty);
    }

    [Fact]
    public async Task Login_WithUnknownEmail_ReturnsUnauthorized()
    {
        var response = await _api.Client.LoginAsync("unknown.user@example.com", TestUserFactory.DefaultPassword);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False(response.Data!.Success);
    }

    [Fact]
    public async Task Register_WithUniqueEmail_CreatesAccount()
    {
        var user = TestUserFactory.CreateUnique();
        using var client = new NotesApiClient();

        var response = await client.RegisterAsync(user.Name, user.Email, user.Password);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(response.Data!.Success);
        Assert.Equal(user.Email, response.Data.Data!.Email);

        var login = await client.LoginAsync(user.Email, user.Password);
        client.Authorize(login.Data!.Data!.Token);

        var deletion = await client.DeleteAccountAsync();
        Assert.Equal(HttpStatusCode.OK, deletion.StatusCode);
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsConflict()
    {
        using var client = new NotesApiClient();

        var response = await client.RegisterAsync(TestUserFactory.DefaultName, TestUserFactory.DefaultEmail, TestUserFactory.DefaultPassword);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.False(response.Data!.Success);
        Assert.Contains("already exists", response.Data.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Logout_InvalidatesToken()
    {
        var user = TestUserFactory.CreateUnique();
        using var client = new NotesApiClient();

        await client.RegisterAsync(user.Name, user.Email, user.Password);
        var login = await client.LoginAsync(user.Email, user.Password);
        var token = login.Data!.Data!.Token;
        client.Authorize(token);

        var logout = await client.LogoutAsync();
        var afterLogout = await client.GetProfileAsync();

        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);

        var secondLogin = await client.LoginAsync(user.Email, user.Password);
        Assert.NotEqual(token, secondLogin.Data!.Data!.Token);

        client.Authorize(secondLogin.Data.Data.Token);
        await client.DeleteAccountAsync();
    }
}
