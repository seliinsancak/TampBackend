public class AfetService : IAfetService
{
    private readonly TampDbContext _context;

    public AfetService(TampDbContext context)
    {
        _context = context;
    }
   
    public void AfetEkle(AfetCreateRequestDTO dto)
    {
        var afet = new Afet
        {
            AfetTuru = dto.AfetTuru,
            MudahaleSeviyesi = dto.MudahaleSeviyesi,
            Il = dto.Il,
            Tarih = DateTime.Now,
            AktifMi = true
        };

        _context.Afetler.Add(afet);
        _context.SaveChanges();
    }

    public List<AfetResponseDTO> TumAfetleriGetir()
    {
        return _context.Afetler.Select(a => new AfetResponseDTO
        {
            Id = a.Id,
            AfetTuru = a.AfetTuru.ToString(),
            MudahaleSeviyesi = a.MudahaleSeviyesi.ToString(),
            Il = a.Il,
            Tarih = a.Tarih
        }).ToList();
    }
}