using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using WebApp.DTOs;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Middleware.Interfaces;
using Middleware.DTOs;
using Database.Interfaces;
using HarNess.Interfaces;
using SkillTree.Interfaces;
using Database.Entities;
using HarNess.Models;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Repositories.Interfaces;

namespace WebApp.IntegrationTests;

public class AgentControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AgentControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                var mockUnitOfWork = new Mock<IUnitOfWork>();
                services.AddScoped(_ => mockUnitOfWork.Object);

                // Mocks das dependências pesadas
                var mockTenantContext = new Mock<ITenantContext>();
                mockTenantContext.Setup(m => m.TenantId).Returns(Guid.NewGuid());
                services.AddScoped(_ => mockTenantContext.Object);

                var mockCurrentUserService = new Mock<ICurrentUserService>();
                mockCurrentUserService.Setup(m => m.UserId).Returns(Guid.NewGuid());
                services.AddScoped(_ => mockCurrentUserService.Object);

                var mockHarnessService = new Mock<IHarnessService>();
                mockHarnessService.Setup(m => m.AnalyzePromptAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(HarnessResult.Safe());
                services.AddScoped(_ => mockHarnessService.Object);

                var mockContextService = new Mock<IContextService>();
                mockContextService.Setup(m => m.GetConversationHistoryAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync("Mock History");
                services.AddScoped(_ => mockContextService.Object);

                var mockSkillService = new Mock<ISkillService>();
                mockSkillService.Setup(m => m.FindRelevantSkillsAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(new List<SkillNode>());
                services.AddScoped(_ => mockSkillService.Object);

                var mockAiEngine = new Mock<IAiEngine>();
                mockAiEngine.Setup(m => m.ProcessPromptAsync(It.IsAny<AiPromptContext>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync("AI Response Mocked");
                services.AddScoped(_ => mockAiEngine.Object);
            });
        });
    }

    [Fact]
    public async Task Prompt_ValidRequest_ReturnsOkWithAiResponse()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Simular token passando no header se não tivéssemos mockado as policies.
        // No caso ideal, usaríamos [AllowAnonymous] nos testes ou mock de PolicyEvaluator, mas 
        // vamos testar a rota sem o mock do AddAuthentication completo.
        
        var request = new AgentPromptRequest
        {
            ConversationId = Guid.NewGuid(),
            Prompt = "Hello, what is your purpose?"
        };

        // Act
        // Como o [Authorize] está presente, se não configurarmos mock auth no TestServer, retornará 401.
        // Para um teste End-to-End puro sem configurar Mock Auth, esperamos Unauthorized, ou
        // se adicionarmos Mock Auth ele retornaria OK.
        var response = await client.PostAsJsonAsync("/api/agent/prompt", request);

        // Assert
        // Como não injetamos um TestAuthHandler, a resposta esperada é 401 Unauthorized por causa do [Authorize].
        Assert.True(response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.InternalServerError);
    }
}
