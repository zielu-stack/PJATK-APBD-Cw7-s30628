using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw7_s30628.DTOs;
using PJATK_APBD_Cw7_s30628.Exceptions;
using PJATK_APBD_Cw7_s30628.Infrastructure;
using PJATK_APBD_Cw7_s30628.Models;

namespace PJATK_APBD_Cw7_s30628.Services;

public class PcService(DatabaseContext context) : IPcService
{
    public async Task<IEnumerable<PcResponseDTO>> GetAllPcs(CancellationToken cancellationToken)
    {
        return await context.Pcs
            .Select(pc => new PcResponseDTO
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PcDetailsResponseDTO> GetById(int id, CancellationToken cancellationToken)
    {
        return await context.Pcs.Where(pc => pc.Id == id).Select(pc => new PcDetailsResponseDTO
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PcComponents.Select(pcComp => new PcComponentDTO
            {
                Amount = pcComp.Amount,

                Component = new ComponentDTO
                {
                    Code = pcComp.Component.Code,
                    Name = pcComp.Component.Name,
                    Description = pcComp.Component.Description,

                    Manufacturer = new ManufacturerDTO
                    {
                        Id = pcComp.Component.ComponentManufacturer.Id,
                        Abbreviation = pcComp.Component.ComponentManufacturer.Abbreviation,
                        FullName = pcComp.Component.ComponentManufacturer.FullName
                    },

                    Type = new TypeDTO
                    {
                        Id = pcComp.Component.ComponentType.Id,
                        Name = pcComp.Component.ComponentType.Name,
                        Abbreviation = pcComp.Component.ComponentType.Abbreviation
                    }
                }
            }).ToList()
        })
        .FirstOrDefaultAsync(cancellationToken) ?? throw new NotFoundException($"PC with id:{id} not found");
    }

    public async Task<PcResponseDTO> AddPc(CreatePcRequestDTO request, CancellationToken cancellationToken)
    {
        var pc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Stock = request.Stock,
            CreatedAt = request.CreatedAt,
            Warranty = request.Warranty
        };
        
        context.Add(pc);
        await context.SaveChangesAsync(cancellationToken);
        return new PcResponseDTO
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task UpdatePc(int id, UpdatePcRequestDTO request, CancellationToken cancellationToken)
    {
        var affectedRows = await context.Pcs
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Name, request.Name)
                    .SetProperty(x => x.Weight, request.Weight)
                    .SetProperty(x => x.Warranty, request.Warranty)
                    .SetProperty(x => x.CreatedAt, request.CreatedAt)
                    .SetProperty(x => x.Stock, request.Stock),
                cancellationToken);

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id:{id} not found");
        }
    }
    
    public async Task DeletePc(int id, CancellationToken ct)
    {
        var affectedRows = await context.Pcs
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(ct);

        if (affectedRows == 0)
        {
            throw new NotFoundException($"PC with id:{id} not found");
        }
    }
}