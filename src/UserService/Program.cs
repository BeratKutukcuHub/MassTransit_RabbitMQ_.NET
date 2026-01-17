using MassTransit;
using SharedBlocks.Shared.Core;
using SharedBlocks.Shared.Core.Extensions;
using UserService.Mappers;
using UserService.Repositories;
using UserService.Services;
using UserService.Worker.Extension;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services.AddSharedCore(servicesType: ServicesType.USER_SERVICE, out var envPort);

builder.WebHost.UseUrls($"http://localhost:{envPort}");
builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddScoped<IIdentityRepository, IdentityRepository>(); 
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>(); 
builder.Services.AddScoped<IRoleService, RoleService>(); 
builder.Services.AddScoped<IUserProfileRepository, UserProfileRepository>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();
builder.Services.AddAutoMapper(
                config => config.AddMaps(typeof(IdentityMapperProfile).Assembly)
            );
builder.Services.AddMasstransitIdentityService(services.configs);
var app = builder.Build();

app.UseGlobalExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.UseHttpsRedirection();

app.Run();
