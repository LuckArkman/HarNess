using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.DTOs;
using Middleware.Interfaces;
using WebApp.DTOs;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize] // EXIGE AUTENTICAÇÃO JWT PARA TODOS OS ENDPOINTS DESTA CONTROLLER POR PADRÃO
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICurrentUserService _currentUserService;

    public UsersController(IUserService userService, ICurrentUserService currentUserService)
    {
        _userService = userService;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Endpoint público para login de usuários.
    /// </summary>
    [AllowAnonymous] // Isenta este endpoint da exigência de Token JWT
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
    /// Cadastra um novo usuário. Restrito apenas para usuários com Role "Admin".
    /// </summary>
    [HttpPost("register")]
    [Authorize(Roles = "Admin")] // Apenas Admins podem cadastrar novos usuários
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)] // 401: Token Ausente ou Inválido
    [ProducesResponseType(StatusCodes.Status403Forbidden)]    // 403: Usuário Autenticado, mas não é Admin
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var serviceDto = new RegisterUserDto(
                request.TenantId,
                request.Name,
                request.Email,
                request.Password,
                request.Role
            );

            var result = await _userService.RegisterAsync(serviceDto, cancellationToken);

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
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Obtém dados do usuário atual a partir do Token JWT extraído.
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetMe()
    {
        return Ok(new
        {
            UserId = _currentUserService.UserId,
            TenantId = _currentUserService.TenantId,
            Email = _currentUserService.Email,
            Role = _currentUserService.Role,
            IsAdmin = _currentUserService.IsAdmin
        });
    }

    /// <summary>
    /// Obtém um usuário por ID. Permite acesso para Admin ou o próprio usuário logado.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        // Regra de segurança: Se não for Admin e tentar ver o id de outro usuário -> 403 Forbidden
        if (!_currentUserService.IsAdmin && _currentUserService.UserId != id)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Acesso negado aos dados deste usuário." });
        }

        var result = await _userService.GetByIdAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = "Usuário não encontrado." });
        }

        return Ok(new UserResponse(
            result.Id,
            result.TenantId,
            result.Name,
            result.Email,
            result.Role,
            result.CreatedAt
        ));
    }
}