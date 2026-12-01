namespace PersonalCV.Models;

public sealed record EducationData(
    IReadOnlyList<Degree> Degrees,
    IReadOnlyList<string> Certifications,
    IReadOnlyList<LanguageSkill> Languages);

public sealed record Degree(string Title, string Institution, string Period);

public sealed record LanguageSkill(string Name, string Level);
