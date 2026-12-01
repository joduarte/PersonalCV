namespace PersonalCV.Models;

public sealed record ExperienceEntry(
    string Company,
    string Role,
    string Period,
    string Location,
    bool Current,
    string Summary,
    IReadOnlyList<string> Highlights,
    IReadOnlyList<string> Technologies);
