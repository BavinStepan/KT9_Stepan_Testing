using System.Net;
using ApiTests.Fixtures;

namespace ApiTests.Tests;

[Collection("api")]
public sealed class NotesCrudTests
{
    private readonly ApiFixture _api;

    public NotesCrudTests(ApiFixture api) => _api = api;

    [Fact]
    public async Task CreateNote_ReturnsNoteWithGeneratedId()
    {
        var response = await _api.Client.CreateNoteAsync("QA note", "created by automated test", "Home");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var note = response.Data!.Data!;
        Assert.False(string.IsNullOrWhiteSpace(note.Id));
        Assert.Equal("QA note", note.Title);
        Assert.Equal("created by automated test", note.Description);
        Assert.Equal("Home", note.Category);
        Assert.False(note.Completed);

        await _api.Client.DeleteNoteAsync(note.Id);
    }

    [Fact]
    public async Task CreatedNote_AppearsInNotesList()
    {
        var created = await _api.Client.CreateNoteAsync("List check", "note must appear in list", "Work");
        var noteId = created.Data!.Data!.Id;

        var list = await _api.Client.GetNotesAsync();

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Contains(list.Data!.Data!, note => note.Id == noteId);

        await _api.Client.DeleteNoteAsync(noteId);
    }

    [Fact]
    public async Task GetNoteById_ReturnsRequestedNote()
    {
        var created = await _api.Client.CreateNoteAsync("Single note", "read by id", "Personal");
        var noteId = created.Data!.Data!.Id;

        var response = await _api.Client.GetNoteAsync(noteId);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(noteId, response.Data!.Data!.Id);
        Assert.Equal("Personal", response.Data.Data.Category);

        await _api.Client.DeleteNoteAsync(noteId);
    }

    [Fact]
    public async Task UpdateNote_ChangesTitleDescriptionAndCategory()
    {
        var created = await _api.Client.CreateNoteAsync("Before update", "old description", "Home");
        var noteId = created.Data!.Data!.Id;

        var response = await _api.Client.UpdateNoteAsync(noteId, "After update", "new description", true, "Work");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var note = response.Data!.Data!;
        Assert.Equal("After update", note.Title);
        Assert.Equal("new description", note.Description);
        Assert.Equal("Work", note.Category);
        Assert.True(note.Completed);

        await _api.Client.DeleteNoteAsync(noteId);
    }

    [Fact]
    public async Task PatchNote_SetsCompletedFlag()
    {
        var created = await _api.Client.CreateNoteAsync("Completion check", "toggle completed", "Home");
        var noteId = created.Data!.Data!.Id;

        var response = await _api.Client.PatchNoteAsync(noteId, true);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Data!.Data!.Completed);

        await _api.Client.DeleteNoteAsync(noteId);
    }

    [Fact]
    public async Task DeleteNote_RemovesItFromList()
    {
        var created = await _api.Client.CreateNoteAsync("To be deleted", "note for delete test", "Work");
        var noteId = created.Data!.Data!.Id;

        var deletion = await _api.Client.DeleteNoteAsync(noteId);
        var list = await _api.Client.GetNotesAsync();

        Assert.Equal(HttpStatusCode.OK, deletion.StatusCode);
        Assert.DoesNotContain(list.Data!.Data!, note => note.Id == noteId);
    }

    [Fact]
    public async Task GetDeletedNote_ReturnsNotFound()
    {
        var created = await _api.Client.CreateNoteAsync("Deleted note", "must disappear", "Home");
        var noteId = created.Data!.Data!.Id;
        await _api.Client.DeleteNoteAsync(noteId);

        var response = await _api.Client.GetNoteAsync(noteId);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateNote_StoresAllCategories()
    {
        foreach (var category in new[] { "Home", "Work", "Personal" })
        {
            var response = await _api.Client.CreateNoteAsync($"Note {category}", "category check", category);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(category, response.Data!.Data!.Category);

            await _api.Client.DeleteNoteAsync(response.Data.Data.Id);
        }
    }
}
