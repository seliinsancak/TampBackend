using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AfetController : ControllerBase
{
    private readonly IAfetService _afetService;

    public AfetController(IAfetService afetService)
    {
        _afetService = afetService;
    }

    [HttpPost]
    public IActionResult AfetEkle(AfetCreateRequestDTO dto)
    {
        _afetService.AfetEkle(dto);
        return Ok("Afet kaydı oluşturuldu");
    }

    [HttpGet]
    public IActionResult TumAfetler()
    {
        return Ok(_afetService.TumAfetleriGetir());
    }

}