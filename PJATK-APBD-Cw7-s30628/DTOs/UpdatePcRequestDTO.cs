namespace PJATK_APBD_Cw7_s30628.DTOs;

public class UpdatePcRequestDTO
{
    public string Name { get; set; } = string.Empty;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}