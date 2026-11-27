using ApiTests.Infrastructure;

namespace ApiTests.Fixtures;

public sealed class ApiFixture : IAsyncLifetime
{
    public NotesApiClient Client { get; private set; } = null!;

    public string Token { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        Client = new NotesApiClient();

        var response = await Client.LoginAsync(TestUserFactory.DefaultEmail, TestUserFactory.DefaultPassword);
        Token = response.Data?.Data?.Token ?? string.Empty;

        Client.Authorize(Token);
    }

    public Task DisposeAsync()
    {
        Client.Dispose();
        return Task.CompletedTask;
    }
}

[CollectionDefinition("api")]
public sealed class ApiCollection : ICollectionFixture<ApiFixture>
{
}
