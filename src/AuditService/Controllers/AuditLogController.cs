using Microsoft.AspNetCore.Mvc;
using AuditService.Services;
using AuditService.DTOs;
using AuditService.Mappers;
using SharedBlocks.Shared.Values;
using SharedBlocks.Shared.Core.Extensions;

namespace AuditService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
        {
            var result = await _auditLogService.GetPagedAsync(parameters);
            var response = new PagedResult<AuditLogResponseDto>
            {
                Items = AuditLogMapper.ToResponseDtoList(result.Items),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
            return this.Ok(response, "Audit logs retrieved successfully");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var log = await _auditLogService.GetByIdAsync(id);
            if (log == null)
                return this.NotFound("Audit log not found");
            
            return this.Ok(AuditLogMapper.ToResponseDto(log), "Audit log retrieved successfully");
        }

        [HttpPost]
        public async Task<IActionResult> Log([FromBody] CreateAuditLogDto dto)
        {
            var entity = AuditLogMapper.ToEntity(dto);
            var created = await _auditLogService.LogAsync(entity);
            return this.Created(AuditLogMapper.ToResponseDto(created), "Audit log created successfully");
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var logs = await _auditLogService.SearchAsync(l => l.UserId == userId);
            return this.Ok(AuditLogMapper.ToResponseDtoList(logs), "User audit logs retrieved successfully");
        }

        [HttpGet("entity/{entityType}/{entityId}")]
        public async Task<IActionResult> GetByEntity(string entityType, Guid entityId)
        {
            var logs = await _auditLogService.SearchAsync(l => l.EntityType == entityType && l.EntityId == entityId);
            return this.Ok(AuditLogMapper.ToResponseDtoList(logs), "Entity audit logs retrieved successfully");
        }

        [HttpGet("action/{action}")]
        public async Task<IActionResult> GetByAction(string action)
        {
            var logs = await _auditLogService.SearchAsync(l => l.Action == action);
            return this.Ok(AuditLogMapper.ToResponseDtoList(logs), "Action audit logs retrieved successfully");
        }
    }
}
