using PJATK_APBD_Cw7_s30628.DTOs;

namespace PJATK_APBD_Cw7_s30628.Services;

public interface IPcService
{
    Task<IEnumerable<PcResponseDTO>> GetAllPcs(CancellationToken cancellationToken);
    Task<PcDetailsResponseDTO> GetById(int id, CancellationToken cancellationToken);
    Task<PcResponseDTO> AddPc(CreatePcRequestDTO request, CancellationToken cancellationToken);
    Task UpdatePc(int id, UpdatePcRequestDTO request, CancellationToken cancellationToken);
    Task DeletePc(int id, CancellationToken cancellationToken);
}