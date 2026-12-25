using KSS.Dto;
using KSS.Entity;
using KSS.Service.IService;

namespace KSS.API.Controller
{
    public class StorageInstanceController : BaseController<StorageInstance, StorageInstanceDto, StorageInstanceAddDto, StorageInstanceUpdateDto>
    {
        public StorageInstanceController(IStorageInstanceService service) : base(service) { }
    }
}
