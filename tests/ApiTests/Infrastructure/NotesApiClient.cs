using ApiTests.Models;
using RestSharp;

namespace ApiTests.Infrastructure;

public sealed class NotesApiClient : IDisposable
{
    public const string BaseUrl = "https://practice.expandtesting.com/notes/api/";

    private readonly RestClient _client;
    private string? _token;

    public NotesApiClient(string baseUrl = BaseUrl)
    {
        _client = new RestClient(new RestClientOptions(baseUrl) { ThrowOnAnyError = false });
    }

    public void Authorize(string token) => _token = token;

    public Task<RestResponse<ApiEnvelope<UserData>>> RegisterAsync(string name, string email, string password) =>
        SendAsync<ApiEnvelope<UserData>>("users/register", Method.Post, new { name, email, password });

    public Task<RestResponse<ApiEnvelope<UserData>>> LoginAsync(string email, string password) =>
        SendAsync<ApiEnvelope<UserData>>("users/login", Method.Post, new { email, password });

    public Task<RestResponse<ApiEnvelope<object>>> LogoutAsync() =>
        SendAsync<ApiEnvelope<object>>("users/logout", Method.Delete);

    public Task<RestResponse<ApiEnvelope<ProfileData>>> GetProfileAsync() =>
        SendAsync<ApiEnvelope<ProfileData>>("users/profile", Method.Get);

    public Task<RestResponse<ApiEnvelope<ProfileData>>> UpdateProfileAsync(string name, string phone, string company) =>
        SendAsync<ApiEnvelope<ProfileData>>("users/profile", Method.Patch, new { name, phone, company });

    public Task<RestResponse<ApiEnvelope<object>>> DeleteAccountAsync() =>
        SendAsync<ApiEnvelope<object>>("users/delete-account", Method.Delete);

    public Task<RestResponse<ApiEnvelope<List<NoteListData>>>> GetNotesAsync() =>
        SendAsync<ApiEnvelope<List<NoteListData>>>("notes", Method.Get);

    public Task<RestResponse<ApiEnvelope<NoteData>>> GetNoteAsync(string id) =>
        SendAsync<ApiEnvelope<NoteData>>($"notes/{id}", Method.Get);

    public Task<RestResponse<ApiEnvelope<NoteData>>> CreateNoteAsync(string title, string description, string category) =>
        SendAsync<ApiEnvelope<NoteData>>("notes", Method.Post, new { title, description, category });

    public Task<RestResponse<ApiEnvelope<NoteData>>> UpdateNoteAsync(string id, string title, string description, bool completed, string category) =>
        SendAsync<ApiEnvelope<NoteData>>($"notes/{id}", Method.Put, new { title, description, completed, category });

    public Task<RestResponse<ApiEnvelope<NoteData>>> PatchNoteAsync(string id, bool completed) =>
        SendAsync<ApiEnvelope<NoteData>>($"notes/{id}", Method.Patch, new { completed });

    public Task<RestResponse<ApiEnvelope<object>>> DeleteNoteAsync(string id) =>
        SendAsync<ApiEnvelope<object>>($"notes/{id}", Method.Delete);

    public Task<RestResponse<ApiEnvelope<object>>> GetNotesWithoutAuthorizationAsync() =>
        SendAsync<ApiEnvelope<object>>("notes", Method.Get);

    private async Task<RestResponse<T>> SendAsync<T>(string resource, Method method, object? body = null)
    {
        var request = new RestRequest(resource, method);
        request.AddHeader("Accept", "application/json");

        if (_token is not null)
        {
            request.AddHeader("x-auth-token", _token);
        }

        if (body is not null)
        {
            request.AddJsonBody(body);
        }

        return await _client.ExecuteAsync<T>(request);
    }

    public void Dispose() => _client.Dispose();
}
