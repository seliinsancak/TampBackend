public interface IAfetService
{
    void AfetEkle(AfetCreateRequestDTO dto);
    List<AfetResponseDTO> TumAfetleriGetir();
}