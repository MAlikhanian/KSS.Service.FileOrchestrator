using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AutoMapper;
using KSS.Dto;
using KSS.Entity;
using KSS.Helper;
using KSS.Repository.IRepository;
using KSS.Service.IService;
using Microsoft.EntityFrameworkCore;

namespace KSS.Service.Service
{
    public class FileOrchestratorService : IFileOrchestratorService
    {
        private readonly IStorageInstanceRepository _instanceRepository;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;

        public FileOrchestratorService(
            IMapper mapper,
            IStorageInstanceRepository instanceRepository,
            HttpClient httpClient)
        {
            _mapper = mapper;
            _instanceRepository = instanceRepository;
            _httpClient = httpClient;
        }

        public async Task<StorageInstanceDto> GetInstanceByCodeAsync(string instanceCode)
        {
            var instance = await _instanceRepository.SingleOrDefaultAsync(
                _instanceRepository.InitialIQueryable()
                    .Where(i => i.InstanceCode == instanceCode));

            if (instance == null)
                throw new BusinessRuleException($"Storage instance '{instanceCode}' not found.");

            return _mapper.Map<StorageInstanceDto>(instance);
        }

        public async Task<StorageInstanceDto> GetAvailableInstanceAsync(string category)
        {
            var instance = await _instanceRepository.SingleOrDefaultAsync(
                _instanceRepository.InitialIQueryable()
                    .Where(i => i.IsActive && i.CurrentPersonCount < i.MaxPersonCount && i.Category == category)
                    .OrderBy(i => i.InstanceCode));

            if (instance == null)
                throw new BusinessRuleException("No storage instance available with capacity. Please deploy a new FileStorage instance.");

            return _mapper.Map<StorageInstanceDto>(instance);
        }

        public async Task<StorageStatsDto> GetStatsAsync()
        {
            var instances = await _instanceRepository.ToListAsync();
            var all = instances.ToList();

            return new StorageStatsDto
            {
                TotalInstances = all.Count,
                ActiveInstances = all.Count(i => i.IsActive),
                TotalPersons = all.Sum(i => i.CurrentPersonCount),
                TotalCapacity = all.Where(i => i.IsActive).Sum(i => i.MaxPersonCount),
                AvailableSlots = all.Where(i => i.IsActive).Sum(i => i.MaxPersonCount - i.CurrentPersonCount)
            };
        }

        public async Task UploadFileAsync(Guid documentId, string category, byte[] fileData, string authHeader)
        {
            var instance = await GetAvailableInstanceInternalAsync(category);

            var payload = JsonSerializer.Serialize(new { documentId, fileData });
            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, $"{instance.BaseUrl}/Api/StoredFile/AddDto");
            request.Headers.Add("Authorization", authHeader);
            request.Content = content;

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                throw new BusinessRuleException("Failed to upload file to storage instance.");
        }

        public async Task<byte[]?> DownloadFileAsync(Guid documentId, int storageInstanceId, string authHeader)
        {
            var instance = await GetInstanceByIdInternalAsync(storageInstanceId);

            var file = await FindStoredFileAsync(instance.BaseUrl, documentId, authHeader);
            return file?.FileData;
        }

        public async Task DeleteFileAsync(Guid documentId, int storageInstanceId, string authHeader)
        {
            var instance = await GetInstanceByIdInternalAsync(storageInstanceId);

            var file = await FindStoredFileAsync(instance.BaseUrl, documentId, authHeader);
            if (file == null) return;

            var payload = JsonSerializer.Serialize(new { file.Id, file.DocumentId, file.FileData, file.CreatedAt });
            var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"{instance.BaseUrl}/Api/StoredFile/Remove");
            deleteRequest.Headers.Add("Authorization", authHeader);
            deleteRequest.Content = new StringContent(payload, Encoding.UTF8, "application/json");

            await _httpClient.SendAsync(deleteRequest);
        }

        // Single-row fetch via GET /Api/StoredFile/FindByDocumentId/{documentId}.
        // Avoids pulling the entire StoredFiles table (with every FileData blob)
        // into memory, which OOMs the storage pod.
        private async Task<StoredFileResponse?> FindStoredFileAsync(string baseUrl, Guid documentId, string authHeader)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/Api/StoredFile/FindByDocumentId/{documentId}");
            request.Headers.Add("Authorization", authHeader);

            var response = await _httpClient.SendAsync(request);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            if (!response.IsSuccessStatusCode)
                throw new BusinessRuleException("Failed to fetch file from storage instance.");

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<StoredFileResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        private async Task<StorageInstance> GetAvailableInstanceInternalAsync(string category)
        {
            var instance = await _instanceRepository.SingleOrDefaultAsync(
                _instanceRepository.InitialIQueryable()
                    .Where(i => i.IsActive && i.CurrentPersonCount < i.MaxPersonCount && i.Category == category)
                    .OrderBy(i => i.InstanceCode));

            if (instance == null)
                throw new BusinessRuleException("No storage instance available with capacity.");

            return instance;
        }

        private async Task<StorageInstance> GetInstanceByIdInternalAsync(int id)
        {
            var instance = await _instanceRepository.FindAsync(new KSS.Helper.Model.Filter
            {
                Value = id,
                DataType = KSS.Helper.Enum.Base.DataType.Integer
            });

            if (instance == null)
                throw new BusinessRuleException($"Storage instance with id {id} not found.");

            return instance;
        }

        private class StoredFileResponse
        {
            public int Id { get; set; }
            public Guid DocumentId { get; set; }
            public byte[]? FileData { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}
