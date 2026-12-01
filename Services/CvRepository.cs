using PersonalCV.Models;

namespace PersonalCV.Services;

public sealed class CvRepository(IContentLoader loader, ILanguageService language) : ICvRepository
{
    public Task<Profile> GetProfileAsync() =>
        loader.LoadAsync<Profile>("profile", language.Current);

    public async Task<IReadOnlyList<ExperienceEntry>> GetExperienceAsync() =>
        await loader.LoadAsync<List<ExperienceEntry>>("experience", language.Current);

    public async Task<IReadOnlyList<SkillGroup>> GetSkillsAsync() =>
        await loader.LoadAsync<List<SkillGroup>>("skills", language.Current);

    public Task<EducationData> GetEducationAsync() =>
        loader.LoadAsync<EducationData>("education", language.Current);
}
