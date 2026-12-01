namespace PersonalCV.Models;

public sealed record Profile(
    string Name,
    string Title,
    string Location,
    string Email,
    string LinkedIn,
    string Summary,
    IReadOnlyList<Fact> Facts);

public sealed record Fact(string Label, string Value);
