using Microsoft.AspNetCore.Mvc;
using UserService.Services;
using UserService.DTOs;
using UserService.Mappers;
using SharedBlocks.Shared.Values;
using SharedBlocks.Shared.Core.Extensions;

namespace UserService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IdentityController : ControllerBase
    {
        private readonly IIdentityService _identityService;

        public IdentityController(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
        {
            var result = await _identityService.GetPagedAsync(parameters);
            var response = new PagedResult<IdentityResponseDto>
            {
                Items = IdentityMapper.ToResponseDtoList(result.Items),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
            return this.Ok(response, "Identities retrieved successfully");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var identity = await _identityService.GetByIdAsync(id, publishEvent: true);
            if (identity == null)
                return this.NotFound("Identity not found");
            
            return this.Ok(IdentityMapper.ToResponseDto(identity), "Identity retrieved successfully");
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIdentityDto dto)
        {
            var entity = IdentityMapper.ToEntity(dto);
            var created = await _identityService.AddAsync(entity);
            return this.Created(IdentityMapper.ToResponseDto(created), "Identity created successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateIdentityDto dto)
        {
            var existing = await _identityService.GetByIdAsync(id, publishEvent: false);
            if (existing == null)
                return this.NotFound("Identity not found");

            existing.Update(dto.Name, dto.Email, dto.RoleIds);
            var updated = await _identityService.UpdateAsync(existing);
            return this.Ok(IdentityMapper.ToResponseDto(updated), "Identity updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            Console.WriteLine($"[IdentityController.Delete] {id} is deleting...");
            var existing = await _identityService.GetByIdAsync(id, publishEvent: false);
            if (existing == null)
                return this.NotFound("Identity not found");

            await _identityService.DeleteAsync(existing);
            return this.NoContent("Identity deleted successfully");
        }

        [HttpGet("email/{email}")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            var identity = await _identityService.FindAsync(i => i.Email == email);
            if (identity == null)
                return this.NotFound("Identity not found");
            
            return this.Ok(IdentityMapper.ToResponseDto(identity), "Identity retrieved successfully");
        }
    }
}
