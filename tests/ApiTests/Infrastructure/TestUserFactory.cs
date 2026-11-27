namespace ApiTests.Infrastructure;

public static class TestUserFactory
{
    public const string DefaultName = "QA Notes 2026";
    public const string DefaultEmail = "qa.notes.2026@example.com";
    public const string DefaultPassword = "Qa!Notes2026";

    public static (string Name, string Email, string Password) CreateUnique()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return ($"QA Auto {suffix}", $"qa.auto.{suffix}@example.com", DefaultPassword);
    }
}
