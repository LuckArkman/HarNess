using SkillTree.Interfaces;

namespace SkillTree.Services;

public class VectorizationService : IVectorizationService
{
    public Task<float[]> VectorizeTextAsync(string text, CancellationToken cancellationToken = default)
    {
        // Implementação Mock que retorna um vetor de 1536 floats 
        // simulando o text-embedding-ada-002
        if (string.IsNullOrWhiteSpace(text)) return Task.FromResult(new float[1536]);
        
        var vector = new float[1536];
        int hash = text.GetHashCode();
        var rand = new Random(hash); // Random com seed determinística baseada no texto
        for (int i = 0; i < 1536; i++)
        {
            vector[i] = (float)rand.NextDouble();
        }
        
        return Task.FromResult(vector);
    }
}
