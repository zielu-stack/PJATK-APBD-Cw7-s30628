namespace PJATK_APBD_Cw7_s30628.DTOs;

public class ComponentDTO
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ManufacturerDTO Manufacturer { get; set; } = null!;
    public TypeDTO Type { get; set; } = null!;
}