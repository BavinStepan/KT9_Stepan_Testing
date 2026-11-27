using System.Net;
using ApiTests.Fixtures;
using ApiTests.Infrastructure;

namespace ApiTests.Tests;

[Collection("api")]
public sealed class ProfileTests
{
    private readonly ApiFixture _api;

    public ProfileTests(ApiFixture api) => _api = api;

    [Fact]
    public async Task GetProfile_ReturnsCurrentUser()
    {
        var response = await _api.Client.GetProfileAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var profile = response.Data!.Data!;
        Assert.Equal(TestUserFactory.DefaultEmail, profile.Email);
        Assert.False(string.IsNullOrWhiteSpace(profile.Id));
    }

    [Fact]
    public async Task UpdateProfile_ChangesName()
    {
        var profile = await _api.Client.GetProfileAsync();
        var originalName = profile.Data!.Data!.Name;
        var newName = $"QA Renamed {DateTime.UtcNow:HHmmss}";

        var update = await _api.Client.UpdateProfileAsync(newName, string.Empty, string.Empty);
        var after = await _api.Client.GetProfileAsync();

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal(newName, after.Data!.Data!.Name);

        await _api.Client.UpdateProfileAsync(originalName, string.Empty, string.Empty);
    }

    [Fact]
    public async Task UpdateProfile_StoresPhoneAndCompany()
    {
        var profile = await _api.Client.GetProfileAsync();
        var originalName = profile.Data!.Data!.Name;
        const string phone = "+79990000000";
        const string company = "QA Company";

        var update = await _api.Client.UpdateProfileAsync(originalName, phone, company);
        var after = await _api.Client.GetProfileAsync();

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal(phone, after.Data!.Data!.Phone);
        Assert.Equal(company, after.Data.Data.Company);

        await _api.Client.UpdateProfileAsync(originalName, string.Empty, string.Empty);
    }

    [Fact]
    public async Task UpdateProfile_WithFormattedPhone_ReturnsBadRequest()
    {
        var profile = await _api.Client.GetProfileAsync();
        var originalName = profile.Data!.Data!.Name;

        var update = await _api.Client.UpdateProfileAsync(originalName, "+7 999 000-00-00", "QA Company");

        Assert.Equal(HttpStatusCode.BadRequest, update.StatusCode);
        Assert.Contains("Phone number should be between 8 and 20", update.Data!.Message);
    }
}
