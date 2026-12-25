using AutoMapper;
using KSS.Dto;
using KSS.Entity;
using KSS.Repository.IRepository;
using KSS.Service.IService;

namespace KSS.Service.Service
{
    public class StorageInstanceService : BaseService<StorageInstance, StorageInstanceDto, StorageInstanceAddDto, StorageInstanceUpdateDto>, IStorageInstanceService
    {
        public StorageInstanceService(IMapper mapper, IStorageInstanceRepository repository) : base(mapper, repository) { }
    }
}
