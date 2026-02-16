using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public class TampDbContext : DbContext
{
    public TampDbContext(DbContextOptions<TampDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Afet> Afetler { get; set; }
    public DbSet<CalismaGrubu> CalismaGruplari { get; set; }
    public DbSet<AfetCalismaGrubu> AfetCalismaGruplari { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<BlacklistedToken> BlacklistedTokens { get; set; }
}