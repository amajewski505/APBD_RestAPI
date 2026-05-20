using Lab5_RestAPI.DTOs;
using Lab5_RestAPI.Entities;

namespace Lab5_RestAPI.Services;

public interface IDbService
{
    Task<IEnumerable<GetPcDto>> GetAllPCs();
    Task<GetPcWithComponentsDto?> GetPcWithComponents(int pcId);
    Task<PostPCRespDto> CreatePc(PostPCDto pc);
    
    Task<int> UpdatePc(int id, PutPcDto pc);
    Task<int> DeletePc(int id);
}