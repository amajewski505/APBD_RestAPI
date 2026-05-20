using Lab5_RestAPI.Data;
using Lab5_RestAPI.DTOs;
using Lab5_RestAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Lab5_RestAPI.Services;

public class DbService : IDbService
{
    
    private readonly AppDbContext _dbContext;
    
    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<IEnumerable<GetPcDto>> GetAllPCs()
    {
        var pcs = await _dbContext.PCs.Select(e => new GetPcDto()
        {
            Id = e.Id,
            Name = e.Name,
            Weight = e.Weight,
            Warranty = e.Warranty,
            Stock = e.Stock,
            CreatedAt = e.CreatedAt
        }).ToListAsync();

        return pcs;
    }
    
    public async Task<GetPcWithComponentsDto?> GetPcWithComponents(int pcId)
    {
        return await _dbContext.PCs
            .Where(pc => pc.Id == pcId)
            .Select(pc => new GetPcWithComponentsDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PCComponents.Select(pcc => new PcComponentDetailDto
                {
                    Amount = pcc.Amount,
                    Component = new ComponentDetailDto
                    {
                        Code = pcc.Component.Code,
                        Name = pcc.Component.Name,
                        Description = pcc.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcc.Component.ComponentManufacturer.Id,
                            Abbreviation = pcc.Component.ComponentManufacturer.Abbreviation,
                            FullName = pcc.Component.ComponentManufacturer.FullName,
                            FoundationDate = pcc.Component.ComponentManufacturer.FoundationDate
                        },
                        Type = new ComponentTypeDto
                        {
                            Id = pcc.Component.ComponentType.Id,
                            Abbreviation = pcc.Component.ComponentType.Abbreviation,
                            Name = pcc.Component.ComponentType.Name
                        }
                    }
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PostPCRespDto> CreatePc(PostPCDto pc)
    {
        var addPc = await _dbContext.PCs.AddAsync(new PC
        {
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            Stock = pc.Stock,
            CreatedAt = pc.CreatedAt
        });

        await _dbContext.SaveChangesAsync();
        
        return new PostPCRespDto
        {
            Id = addPc.Entity.Id,
            Name = addPc.Entity.Name,
            Weight = addPc.Entity.Weight,
            Warranty = addPc.Entity.Warranty,
            Stock = addPc.Entity.Stock,
            CreatedAt = addPc.Entity.CreatedAt
        };
    }

    public async Task<int> UpdatePc(int id, PutPcDto pc)
    {
        _dbContext.PCs.Update(new PC
        {
            Id = id,
            Name = pc.Name,
            Warranty = pc.Warranty.Value,
            Stock = pc.Stock.Value,
            Weight = pc.Weight.Value,
            CreatedAt = pc.CreatedAt.Value
        });
        
        return await _dbContext.SaveChangesAsync();
    }

    public async Task<int> DeletePc(int id)
    {
        var rowsDeleted = await _dbContext.PCs
            .Where(p => p.Id == id)
            .ExecuteDeleteAsync();
        
        return rowsDeleted;
    }
}