public class AfetCalismaGrubu
{
    public int Id { get; set; }

    public int AfetId { get; set; }
    public Afet Afet { get; set; }

    public int CalismaGrubuId { get; set; }
    public CalismaGrubu CalismaGrubu { get; set; }
}