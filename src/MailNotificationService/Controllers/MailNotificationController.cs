using Microsoft.AspNetCore.Mvc;
using MailNotificationService.Services;
using MailNotificationService.DTOs;
using MailNotificationService.Mappers;
using SharedBlocks.Shared.Values;
using SharedBlocks.Shared.Core.Extensions;

namespace MailNotificationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MailNotificationController : ControllerBase
    {
        private readonly IMailNotificationService _mailNotificationService;

        public MailNotificationController(IMailNotificationService mailNotificationService)
        {
            _mailNotificationService = mailNotificationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
        {
            var result = await _mailNotificationService.GetPagedAsync(parameters);
            var response = new PagedResult<MailNotificationResponseDto>
            {
                Items = MailNotificationMapper.ToResponseDtoList(result.Items),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
            return this.Ok(response, "Mail notifications retrieved successfully");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var notification = await _mailNotificationService.GetByIdAsync(id);
            if (notification == null)
                return this.NotFound("Mail notification not found");
            
            return this.Ok(MailNotificationMapper.ToResponseDto(notification), "Mail notification retrieved successfully");
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMailNotificationDto dto)
        {
            var entity = MailNotificationMapper.ToEntity(dto);
            var created = await _mailNotificationService.AddAsync(entity);
            return this.Created(MailNotificationMapper.ToResponseDto(created), "Mail notification created successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMailNotificationDto dto)
        {
            var existing = await _mailNotificationService.GetByIdAsync(id);
            if (existing == null)
                return this.NotFound("Mail notification not found");

            existing.Update(dto.To, dto.Subject, dto.Body, dto.IsSent);
            var updated = await _mailNotificationService.UpdateAsync(existing);
            return this.Ok(MailNotificationMapper.ToResponseDto(updated), "Mail notification updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _mailNotificationService.GetByIdAsync(id);
            if (existing == null)
                return this.NotFound("Mail notification not found");

            await _mailNotificationService.DeleteAsync(existing);
            return this.NoContent("Mail notification deleted successfully");
        }

        [HttpGet("sent")]
        public async Task<IActionResult> GetSent()
        {
            var notifications = await _mailNotificationService.SearchAsync(n => n.IsSent);
            return this.Ok(MailNotificationMapper.ToResponseDtoList(notifications), "Sent mail notifications retrieved successfully");
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            var notifications = await _mailNotificationService.SearchAsync(n => !n.IsSent);
            return this.Ok(MailNotificationMapper.ToResponseDtoList(notifications), "Pending mail notifications retrieved successfully");
        }

        [HttpGet("recipient/{email}")]
        public async Task<IActionResult> GetByRecipient(string email)
        {
            var notifications = await _mailNotificationService.SearchAsync(n => n.To == email);
            return this.Ok(MailNotificationMapper.ToResponseDtoList(notifications), "Recipient mail notifications retrieved successfully");
        }
    }
}
