using SharedBlocks.Shared.Core;
using SharedBlocks.Shared.Core.Extensions;
using MailNotificationService.Repositories;
using MailNotificationService.Services;
using MailNotificationService.Worker;
using SharedBlocks.Shared.Domain.DTOs;
using SharedBlocks.Shared.Domain;
using MailNotificationService.Worker.Extension;

var builder = WebApplication.CreateBuilder(args);

var service = builder.Services.AddSharedCore(servicesType: ServicesType.MAILNOTIFICATION_SERVICE, out var envPort);

builder.WebHost.UseUrls($"http://localhost:{envPort}");
builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IMailNotificationRepository, MailNotificationRepository>();
builder.Services.AddScoped<IMailNotificationService, MailNotificationService.Services.MailNotificationService>();
// CosumeService kapatıldı - MassTransit kullanıyoruz
// builder.Services.AddSingleton<CosumeService>();
// builder.Services.AddHostedService<CosumeService>();
// builder.Services.AddScoped<IDomainEventHandler<IdentityUserCreateEvent>, IdentityUserCreateEventHandler>();
builder.Services.AddMassTransitMailService(service.configs);
builder.Services.AddAutoMapper(
    config => config.AddMaps(typeof(IdentityUserCreateEvent).Assembly)
);
var app = builder.Build();

app.UseGlobalExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.UseHttpsRedirection();

app.Run();
