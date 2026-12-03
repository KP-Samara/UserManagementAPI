namespace UserManagementAPI.Models;

public sealed class UserPage
{
    public int Page { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }

    public IReadOnlyList<User> Items { get; init; } = Array.Empty<User>();
}
