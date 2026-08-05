namespace Aurix.Domain.Entities;

public class SistemAyar
{
    public int Id { get; set; }
    public string SistemAdi { get; set; } = "Aurix";
    public string Logo { get; set; } = string.Empty;
    public int VarsayilanLisansSuresi { get; set; } = 365;
}
