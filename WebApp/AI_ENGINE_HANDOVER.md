# Manual de Transição: Acoplando o Motor de IA Real

Bem-vindo à arquitetura HarNess! Se você está lendo este documento, significa que toda a base de segurança, persistência e orquestração está 100% testada e fluida, e sua missão agora é substituir o `MockAiEngine` por um serviço real de Inteligência Artificial (OpenAI, Anthropic, LLaMA, etc).

## 1. Onde Iniciar?

Todo o fluxo de Inteligência Artificial foi abstraído através de uma única interface localizada em:
`/Middleware/Interfaces/IAiEngine.cs`

Atualmente, o projeto utiliza uma classe *Mock* para fins de desenvolvimento, a `MockAiEngine`, que apenas ecoa os dados.

## 2. Estrutura do Contexto (`AiPromptContext`)

Quando a interface for chamada, o seu novo motor receberá um objeto do tipo `AiPromptContext` populado pela orquestração do Controller.
O objeto tem a seguinte forma:

```csharp
public class AiPromptContext
{
    // O texto limpo e certificado pelo Firewall HarNess
    public string SanitizedPrompt { get; set; } 
    
    // Todo o histórico de conversa prévia
    public string ConversationHistory { get; set; }
    
    // Lista de nós (Skills) carregadas do banco de Grafos (Neo4j)
    public IEnumerable<SkillNode> RelevantSkills { get; set; }
}
```

**Sua missão:**
Pegar essas três propriedades, montar o *System Prompt* instruindo o LLM sobre quais *Skills* ele pode invocar e sobre qual é a pergunta principal do usuário (baseada no histórico).

## 3. Exemplo Prático de Implementação (OpenAI)

Crie um novo serviço `OpenAiEngine.cs` no pacote `Middleware` que implemente a `IAiEngine`:

```csharp
using Middleware.Interfaces;
using Middleware.DTOs;
using System.Text.Json;

public class OpenAiEngine : IAiEngine
{
    private readonly string _apiKey;

    public OpenAiEngine(IConfiguration configuration)
    {
        _apiKey = configuration["AiEngine:ApiKey"];
    }

    public async Task<string> ProcessPromptAsync(AiPromptContext context, CancellationToken ct)
    {
        // 1. Monte o System Prompt com as Skills
        var systemMessage = "Você é um agente. Você possui as seguintes skills disponíveis: " + 
                            JsonSerializer.Serialize(context.RelevantSkills);
                            
        // 2. Chame o SDK oficial da OpenAI ou HttpClient REST
        // ...
        
        // 3. Retorne o texto gerado
        return "Resposta da OpenAI gerada.";
    }
}
```

## 4. Efetuando a Troca no Contêiner de Dependências

Assim que o novo motor estiver codificado, vá até:
`/Middleware/Extensions/ServiceCollectionExtensions.cs`

Localize a seguinte linha (por volta da linha 28):
```csharp
services.AddScoped<IAiEngine, MockAiEngine>();
```

E simplesmente troque a injeção para o seu novo motor:
```csharp
services.AddScoped<IAiEngine, OpenAiEngine>();
```

**E pronto!** Sem tocar em mais nenhuma linha de código de Controllers ou Repositórios, sua IA passará a ser servida protegida, contextada e equipada com habilidades de grafos para todo o ecossistema Web.
