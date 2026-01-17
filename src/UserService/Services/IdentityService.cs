using AutoMapper;
using SharedBlocks.Shared.Database;
using SharedBlocks.Shared.Domain.DTOs;
using SharedBlocks.Shared.Queue;
using SharedBlocks.Shared.Queue.MassTransit;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using UserService.Entities;
using UserService.Repositories;

namespace UserService.Services
{
    public class IdentityService : ServiceManager<IIdentityRepository, Identity>, IIdentityService
    {
        private readonly IEnterpriseServiceBus _enterpriseServiceBus;
        private readonly IMapper _mapper;
        public IdentityService(IIdentityRepository repository,
        IMapper mapper,
        IEnterpriseServiceBus enterpriseServiceBus) : base(repository)
        {
            _mapper = mapper;
            _enterpriseServiceBus = enterpriseServiceBus;
        }
        public override async Task<Identity> AddAsync(Identity entity)
        {
            var identity = await base.AddAsync(entity);
            
            // Sadece MassTransit Publish kullan
            await _enterpriseServiceBus.Publish<UserCreated>(x =>
            {
                x.Metadata = new(1, 0);
                x.Payload = new UserCreated(
                    identity.Id,
                    _enterpriseServiceBus.GetUserId() ?? Guid.Empty,
                    identity.Name,
                    identity.Email
                );
                x.Source = "IdentityService.Create";
            });
            
            return identity;
        }
        public async Task<Identity?> GetByIdAsync(Guid Id, bool publishEvent = true)
        {
            var identity = await base.GetByIdAsync(Id);
            if (identity == null)
                throw new Exception("Identity not found");
            
            if (publishEvent)
            {
                await _enterpriseServiceBus.Publish<UserViewed>(x =>
                {
                    x.Metadata = new(1, 0);
                    x.Payload = new UserViewed(
                        identity.Id,
                        _enterpriseServiceBus.GetUserId() ?? Guid.Empty,
                        identity.Name,
                        identity.Email
                    );
                    x.Source = "IdentityService.View";
                });
            }
            
            return identity;
        }
        
        public override async Task<Identity?> GetByIdAsync(Guid Id)
        {
            return await GetByIdAsync(Id, publishEvent: false);
        }
        public override async Task<bool> DeleteAsync(Identity entity)
        {
            var result = await base.DeleteAsync(entity);
            Console.WriteLine($"[IdentityService.Delete] {entity.Id} is deleted!");
            
            await _enterpriseServiceBus.RequestResponsePublish<UserHardDeleted>(x =>
            {
                x.MessageId = Guid.NewGuid();
                x.Datas.Metadata = new Metadata(1, 0);
                x.Datas.Payload = new UserHardDeleted(entity.Id, entity.Email);
                x.Datas.Source = "IdentityService.Delete";
            });
            
            return result;
        }
    }
}