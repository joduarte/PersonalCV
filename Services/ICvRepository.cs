using PersonalCV.Models;

namespace PersonalCV.Services;

public interface ICvRepository
{
    Task<Profile> GetProfileAsync();
    Task<IReadOnlyList<ExperienceEntry>> GetExperienceAsync();
    Task<IReadOnlyList<SkillGroup>> GetSkillsAsync();
    Task<EducationData> GetEducationAsync();
}
