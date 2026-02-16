public interface IAuthService
{
    void Register(RegisterRequestDTO dto);
    LoginResponseDTO Login(LoginRequestDTO dto);
}