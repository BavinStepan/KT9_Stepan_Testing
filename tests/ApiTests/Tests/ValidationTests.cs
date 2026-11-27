using System.Net;
using ApiTests.Fixtures;

namespace ApiTests.Tests;

[Collection("api")]
public sealed class ValidationTests
{
    private readonly ApiFixture _api;

    public ValidationTests(ApiFixture api) => _api = api;

    [Fact]
    public async Task CreateNote_WithEmptyTitle_ReturnsBadRequest()
    {
        var response = await _api.Client.CreateNoteAsync(string.Empty, "description without title", "Home");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(response.Data!.Success);
    }

    [Fact]
    public async Task CreateNote_WithEmptyDescription_ReturnsBadRequest()
    {
        var response = await _api.Client.CreateNoteAsync("Title without description", string.Empty, "Home");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(response.Data!.Success);
    }

    [Fact]
    public async Task CreateNote_WithUnknownCategory_ReturnsBadRequest()
    {
        var response = await _api.Client.CreateNoteAsync("Wrong category", "category is not supported", "Archive");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(response.Data!.Success);
    }

    [Fact]
    public async Task CreateNote_WithLongestAllowedTitle_IsAccepted()
    {
        var title = new string('a', 100);

        var response = await _api.Client.CreateNoteAsync(title, "longest allowed title", "Home");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(title, response.Data!.Data!.Title);

        await _api.Client.DeleteNoteAsync(response.Data.Data.Id);
    }

    [Fact]
    public async Task CreateNote_WithTitleOverLimit_ReturnsBadRequest()
    {
        var title = new string('a', 101);

        var response = await _api.Client.CreateNoteAsync(title, "title is too long", "Home");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Title must be between 4 and 100", response.Data!.Message);
    }

    [Fact]
    public async Task CreateNote_WithTitleUnderLimit_ReturnsBadRequest()
    {
        var response = await _api.Client.CreateNoteAsync("abc", "title is too short", "Home");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Title must be between 4 and 100", response.Data!.Message);
    }

    [Fact]
    public async Task CreateNote_WithDescriptionOverLimit_ReturnsBadRequest()
    {
        var description = new string('b', 1001);

        var response = await _api.Client.CreateNoteAsync("Long description", description, "Home");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Description must be between 4 and 1000", response.Data!.Message);
    }

    [Fact]
    public async Task CreateNote_WithSpecialCharacters_PreservesText()
    {
        const string title = "Список дел <script>alert(1)</script> & \"quotes\"";
        const string description = "Проверка кириллицы, эмодзи 😀 и символов < > & %";

        var response = await _api.Client.CreateNoteAsync(title, description, "Personal");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(title, response.Data!.Data!.Title);
        Assert.Equal(description, response.Data.Data.Description);

        await _api.Client.DeleteNoteAsync(response.Data.Data.Id);
    }
}
