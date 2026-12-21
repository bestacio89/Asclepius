using Asclepius.Application;
using Franz.Common.Business.Extensions;
using Franz.Common.EntityFramework.Auditing;
using Franz.Common.Http.Bootstrap.Extensions;
using Franz.Common.Http.EntityFramework.Extensions;
using Franz.Common.Http.MultiTenancy.Extensions;
using Franz.Common.Logging.Extensions;
using Franz.Common.Mediator.Extensions;
using Franz.Common.Mediator.Polly;
using Asclepius.Domain.Entities;
using Asclepius.Persistence;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var environment = builder.Environment;
var configuration = builder.Configuration;

builder.Host.UseLog();
builder.Services.AddFranzTelemetry(environment, configuration);

builder.Services.RegisterApplicationServices();
builder.Services.AddBusiness(typeof(WorkStream).Assembly);

builder.Services.AddRelationalDatabase<ApplicationDbContext>(environment, configuration);
builder.Services.AddFranzAuditing();
builder.Services.RegisterPersistenceServices(configuration);

builder.Services.AddHttpArchitecture(environment, configuration);
builder.Services.AddFranzMultiTenancy(options =>
    configuration.GetSection("MultiTenancy:Http").Bind(options));
builder.Services.AddTenantClaimsAuthorizer(options =>
    configuration.GetSection("MultiTenancy:Claims").Bind(options));

builder.Services
    .AddFranzSerilogAuditPipelineV2()
    .AddFranzSerilogLoggingPipelineV2();

builder.Services.AddFranzResilience(configuration);

var app = builder.Build();

app.Lifetime.ApplicationStopped.Register(Log.CloseAndFlush);
app.UseHttpArchitecture();

if (app.Environment.IsDevelopment())
{
    app.UseDocumentation();
}

app.MapControllers();
app.Run();

public partial class Program { }
