public class CalismaGrubuService : ICalismaGrubuService
{
    private readonly TampDbContext _context;

    public CalismaGrubuService(TampDbContext context)
    {
        _context = context;
    }

    public void AfetIcinGruplariAktifEt(int afetId, AfetTuru afetTuru)
    {
        List<string> aktifGruplar = afetTuru switch
        {
            AfetTuru.Deprem => new() { "Sağlık", "Ulaşım", "Güvenlik", "Arama Kurtarma", "Haberleşme", "Tahliye" },
            AfetTuru.OrmanYangini => new() { "Sağlık", "Ulaşım", "Güvenlik", "Yangın" },
            AfetTuru.SelSuBaskini => new() { "Arama Kurtarma", "Sağlık", "Tahliye", "Haberleşme" },
            _ => new()
        };

        var gruplar = _context.CalismaGruplari
            .Where(x => aktifGruplar.Contains(x.Ad))
            .ToList();

        foreach (var grup in gruplar)
        {
            _context.AfetCalismaGruplari.Add(new AfetCalismaGrubu
            {
                AfetId = afetId,
                CalismaGrubuId = grup.Id
            });
        }

        _context.SaveChanges();
    }
}