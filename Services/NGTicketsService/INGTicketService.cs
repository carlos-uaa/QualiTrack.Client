using DigitalPIR.Client.DTOs;

namespace DigitalPIR.Client.Services.NGTicketsService
{
    public interface INGTicketService
    {
        Task<TicketPaginationDto> GetAll(int page, int size, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null);
        Task<TicketPaginationDto> GetAllReady(int page, int size, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null);
        Task<TicketPaginationDto> GetTicketsByUsr(int uid, int page, int size, int? sortOrder, string? sortLabel, string? filter = null, DateTime? start = null, DateTime? end = null);
        Task<List<NgTktDto>> GetTicketsToRelate(string modelCode, string? filter = null);
        Task<NGTicket> GetSingle(int tid);
        Task<bool> CreateTicket(MultipartFormDataContent content);
        Task<bool> UpdateTicket(MultipartFormDataContent content);
        Task<bool> ChangeStatus(MultipartFormDataContent content);
        Task<bool> DeleteTicket(int tid);
        Task<bool> RemoveTicket(int tid);
        Task<bool> DeleteFile(int tid, int fid);
    }
}
