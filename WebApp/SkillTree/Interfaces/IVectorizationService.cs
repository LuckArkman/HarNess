namespace SkillTree.Interfaces;

public interface IVectorizationService
{
    Task<float[]> VectorizeTextAsync(string text, CancellationToken cancellationToken = default);
}
