using Lab5_RestAPI.DTOs;
using Lab5_RestAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;


namespace Lab5_RestAPI.Controllers;

[Route("api/pcs")]
[ApiController]
public class PCsController(IDbService dbService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var pcs = await dbService.GetAllPCs();
        if (!pcs.Any()) return NoContent();
        
        
        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetComponents(int id)
    {
        var result = await dbService.GetPcWithComponents(id);
        
        if (result == null)
        {
            return NotFound($"PC with ID {id} does not exist.");
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePc(PostPCDto pc)
    {
        PostPCRespDto createdPc;

        try
        {
            createdPc = await dbService.CreatePc(pc);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
        
        return Created("api/pcs", createdPc);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePc(int id, PutPcDto pc)
    {
        int modifiedRows;
        try
        {
            modifiedRows = await dbService.UpdatePc(id, pc);

        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }

        return Ok(modifiedRows);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        var deletedCount = await dbService.DeletePc(id);
        
        if(deletedCount == 0) return NotFound($"PC with ID {id} does not exist.");
        
        return NoContent();
    }
}