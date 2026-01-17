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
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
        {
            var result = await _roleService.GetPagedAsync(parameters);
            var response = new PagedResult<RoleResponseDto>
            {
                Items = RoleMapper.ToResponseDtoList(result.Items),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
            return this.Ok(response, "Roles retrieved successfully");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var role = await _roleService.GetByIdAsync(id);
            if (role == null)
                return this.NotFound("Role not found");
            
            return this.Ok(RoleMapper.ToResponseDto(role), "Role retrieved successfully");
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoleDto dto)
        {
            var entity = RoleMapper.ToEntity(dto);
            var created = await _roleService.AddAsync(entity);
            return this.Created(RoleMapper.ToResponseDto(created), "Role created successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleDto dto)
        {
            var existing = await _roleService.GetByIdAsync(id);
            if (existing == null)
                return this.NotFound("Role not found");

            existing.Update(dto.Name, dto.Description, dto.Permissions);
            var updated = await _roleService.UpdateAsync(existing);
            return this.Ok(RoleMapper.ToResponseDto(updated), "Role updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _roleService.GetByIdAsync(id);
            if (existing == null)
                return this.NotFound("Role not found");

            await _roleService.DeleteAsync(existing);
            return this.NoContent("Role deleted successfully");
        }

        [HttpGet("name/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var role = await _roleService.FindAsync(r => r.Name == name);
            if (role == null)
                return this.NotFound("Role not found");
            
            return this.Ok(RoleMapper.ToResponseDto(role), "Role retrieved successfully");
        }
    }
}
