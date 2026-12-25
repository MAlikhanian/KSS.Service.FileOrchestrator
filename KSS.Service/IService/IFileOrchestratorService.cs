using KSS.Dto;

namespace KSS.Service.IService
{
    public interface IFileOrchestratorService
    {
        Task<StorageInstanceDto> GetInstanceByCodeAsync(string instanceCode);
        Task<StorageInstanceDto> GetAvailableInstanceAsync(string category);
        Task<StorageStatsDto> GetStatsAsync();
        Task UploadFileAsync(Guid documentId, string category, byte[] fileData, string authHeader);
        Task<byte[]?> DownloadFileAsync(Guid documentId, int storageInstanceId, string authHeader);
        Task DeleteFileAsync(Guid documentId, int storageInstanceId, string authHeader);
    }
}
