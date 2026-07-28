using Microsoft.AspNetCore.Mvc;
using Middleware.DTOs;
using Middleware.Interfaces;
using WebApp.DTOs;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Cadastra um novo usuário na plataforma.
    /// </summary>
    /// <param name="request">Dados do usuário a ser registrado.</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição.</param>
    /// <returns>Retorna os dados do usuário recém-criado.</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            // Mapeamento do DTO do contrato HTTP para o DTO de serviço
            var serviceDto = new RegisterUserDto(
                request.TenantId,
                request.Name,
                request.Email,
                request.Password,
                request.Role
            );

            var result = await _userService.RegisterAsync(serviceDto, cancellationToken);

            // Mapeamento de retorno para o DTO da API
            var response = new UserResponse(
                result.Id,
                result.TenantId,
                result.Name,
                result.Email,
                result.Role,
                result.CreatedAt
            );

            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (InvalidOperationException ex)
        {
            // Conflito: E-mail já cadastrado
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtém os dados de um usuário pelo seu ID.
    /// </summary>
    /// <param name="id">Identificador único do usuário (GUID).</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Dados do usuário encontrado.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _userService.GetByIdAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = "Usuário não encontrado." });
        }

        var response = new UserResponse(
            result.Id,
            result.TenantId,
            result.Name,
            result.Email,
            result.Role,
            result.CreatedAt
        );

        return Ok(response);
    }
    
    /// <summary>
    /// Autentica o usuário e gera o token de acesso JWT.
    /// </summary>
    [HttpPost("/api/auth/login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        var response = await _userService.AuthenticateAsync(request, cancellationToken);
        if (response == null)
        {
            return Unauthorized(new { message = "E-mail ou senha inválidos." });
        }

        return Ok(response);
    }

    /// <summary>
    /// Exemplo de endpoint protegido (Requer Token JWT Válido no Header)
    /// </summary>
    [Microsoft.AspNetCore.Authorization.Authorize]
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var tenantId = User.FindFirst("TenantId")?.Value;
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

        return Ok(new { userId, tenantId, email });
    }
}