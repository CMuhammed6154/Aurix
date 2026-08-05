namespace Aurix.Application.DTOs;

public class SistemAyarDto
{
    public int Id { get; set; }
    public string SistemAdi { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public int VarsayilanLisansSuresi { get; set; }
}

public class SistemAyarGuncelleDto
{
    public string SistemAdi { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public int VarsayilanLisansSuresi { get; set; }
}
