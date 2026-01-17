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
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;

        public UserProfileController(IUserProfileService userProfileService)
        {
            _userProfileService = userProfileService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters parameters)
        {
            var result = await _userProfileService.GetPagedAsync(parameters);
            var response = new PagedResult<UserProfileResponseDto>
            {
                Items = UserProfileMapper.ToResponseDtoList(result.Items),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };
            return this.Ok(response, "User profiles retrieved successfully");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var profile = await _userProfileService.GetByIdAsync(id);
            if (profile == null)
                return this.NotFound("User profile not found");
            
            return this.Ok(UserProfileMapper.ToResponseDto(profile), "User profile retrieved successfully");
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserProfileDto dto)
        {
            var entity = UserProfileMapper.ToEntity(dto);
            var created = await _userProfileService.AddAsync(entity);
            return this.Created(UserProfileMapper.ToResponseDto(created), "User profile created successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserProfileDto dto)
        {
            var existing = await _userProfileService.GetByIdAsync(id);
            if (existing == null)
                return this.NotFound("User profile not found");

            var address = new Entities.Address
            {
                Street = dto.Address.Street,
                City = dto.Address.City,
                Country = dto.Address.Country
            };

            var socialMedia = dto.SocialMedia.Select(sm => new Entities.SocialMedia
            {
                SocialMediaType = sm.Type,
                Url = sm.Url
            }).ToList();

            existing.Update(dto.Name, dto.Surname, dto.PhoneNumber, address, socialMedia);
            var updated = await _userProfileService.UpdateAsync(existing);
            return this.Ok(UserProfileMapper.ToResponseDto(updated), "User profile updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _userProfileService.GetByIdAsync(id);
            if (existing == null)
                return this.NotFound("User profile not found");

            await _userProfileService.DeleteAsync(existing);
            return this.NoContent("User profile deleted successfully");
        }

        [HttpGet("phone/{phoneNumber}")]
        public async Task<IActionResult> GetByPhone(string phoneNumber)
        {
            var profile = await _userProfileService.FindAsync(p => p.PhoneNumber == phoneNumber);
            if (profile == null)
                return this.NotFound("User profile not found");
            
            return this.Ok(UserProfileMapper.ToResponseDto(profile), "User profile retrieved successfully");
        }
    }
}
