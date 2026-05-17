using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw7_s30628.DTOs;
using PJATK_APBD_Cw7_s30628.Exceptions;
using PJATK_APBD_Cw7_s30628.Models;
using PJATK_APBD_Cw7_s30628.Services;

namespace PJATK_APBD_Cw7_s30628.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PcController(IPcService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllPcs(cancellationToken));
    }
    
    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.GetById(id, cancellationToken));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> AddPc([FromBody] CreatePcRequestDTO request, CancellationToken cancellationToken)
    {
        var result = await service.AddPc(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePc([FromRoute] int id, [FromBody] UpdatePcRequestDTO request, CancellationToken cancellationToken)
    {
        try
        {
            await service.UpdatePc(id, request, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            await service.DeletePc(id, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}