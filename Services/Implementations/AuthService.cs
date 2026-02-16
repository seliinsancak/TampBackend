public class AuthService : IAuthService
{
    private readonly TampDbContext _context;
    private readonly JwtTokenHelper _jwt;

    public AuthService(TampDbContext context, JwtTokenHelper jwt)
    {
        _context = context;
        _jwt = jwt;
    }

    public void Register(RegisterRequestDTO dto)
    {
        _context.Users.Add(new User
        {
            KullaniciAdi = dto.KullaniciAdi,
            Email = dto.Email,
            PasswordHash = PasswordHelper.HashPassword(dto.Password),
            Rol = dto.Rol,
            AktifMi = true
        });
        _context.SaveChanges();
    }

    public LoginResponseDTO Login(LoginRequestDTO dto)
    {
        var hash = PasswordHelper.HashPassword(dto.Password);
        var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email && x.PasswordHash == hash);

        if (user == null)
            throw new Exception("Hatalı giriş");

        var refresh = new RefreshToken
        {
            UserId = user.Id,
            Token = _jwt.GenerateRefreshToken(),
            ExpireDate = DateTime.Now.AddDays(14)
        };

        _context.RefreshTokens.Add(refresh);
        _context.SaveChanges();

        return new LoginResponseDTO
        {
            AccessToken = _jwt.GenerateToken(user),
            RefreshToken = refresh.Token,
            ExpireDate = DateTime.Now.AddMinutes(30),
            Rol = user.Rol
        };
    }
}