using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterRequestDTO dto)
    {
        _authService.Register(dto);
        return Ok("Kullanıcı oluşturuldu");
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequestDTO dto)
    {
        return Ok(_authService.Login(dto));
    }
}