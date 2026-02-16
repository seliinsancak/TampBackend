public class Afet
{
    public int Id { get; set; }
    public AfetTuru AfetTuru { get; set; }
    public MudahaleSeviyesi MudahaleSeviyesi { get; set; }
    public DateTime Tarih { get; set; }
    public string Il { get; set; }
    public bool AktifMi { get; set; }
}