using System.Net;
using ApiTests.Fixtures;
using ApiTests.Infrastructure;

namespace ApiTests.Tests;

[Collection("api")]
public sealed class SecurityTests
{
    private readonly ApiFixture _api;

    public SecurityTests(ApiFixture api) => _api = api;

    [Fact]
    public async Task GetNotes_WithoutToken_ReturnsUnauthorized()
    {
        using var client = new NotesApiClient();

        var response = await client.GetNotesWithoutAuthorizationAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetNotes_WithInvalidToken_ReturnsUnauthorized()
    {
        using var client = new NotesApiClient();
        client.Authorize("invalid-token-value");

        var response = await client.GetNotesWithoutAuthorizationAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task SecondUser_SeesOnlyOwnNotes()
    {
        var ownerNote = await _api.Client.CreateNoteAsync("Private note", "visible only to owner", "Personal");
        var ownerNoteId = ownerNote.Data!.Data!.Id;

        var user = TestUserFactory.CreateUnique();
        using var otherClient = new NotesApiClient();
        var registration = await otherClient.RegisterAsync(user.Name, user.Email, user.Password);
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var login = await otherClient.LoginAsync(user.Email, user.Password);
        otherClient.Authorize(login.Data!.Data!.Token);

        var notes = await otherClient.GetNotesAsync();

        Assert.Equal(HttpStatusCode.OK, notes.StatusCode);
        Assert.DoesNotContain(notes.Data!.Data!, note => note.Id == ownerNoteId);

        var directAccess = await otherClient.GetNoteAsync(ownerNoteId);
        Assert.Equal(HttpStatusCode.NotFound, directAccess.StatusCode);

        await otherClient.DeleteAccountAsync();
        await _api.Client.DeleteNoteAsync(ownerNoteId);
    }
}
