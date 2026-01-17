
using SharedBlocks.Shared.Core;
using SharedBlocks.Shared.Core.Extensions;
using AuditService.Repositories;
using AuditService.Services;
using AuditService.Worker;
using SharedBlocks.Shared.Domain;
using AuditService.Worker.Extension;
using AuditService;

var builder = WebApplication.CreateBuilder(args);

var service = builder.Services.AddSharedCore(servicesType: ServicesType.AUDIT_SERVICE, out var envPort);
builder.WebHost.UseUrls($"http://localhost:{envPort}");
builder.Services.AddMassTransitConsumeService(service.configs);
builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
// WorkerService kapatıldı - MassTransit kullanıyoruz
// builder.Services.AddScoped<IDomainEventHandler<SharedBlocks.Shared.Domain.DTOs.AuditCreateEvent>, AuditCreateEventHandler>();
// builder.Services.AddSingleton<WorkerService>();
// builder.Services.AddHostedService<WorkerService>();
var app = builder.Build();

app.UseGlobalExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.UseHttpsRedirection();

app.Run();

