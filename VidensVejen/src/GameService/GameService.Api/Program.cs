using VidensVejen.BuildingBlocksLib.DependencyInjection;
using GameService.InfrastructureLib.Extensions;
using GameService.ApplicationLib.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddDatabaseDI(builder.Configuration);

builder.Services.AddHandlerDI();
builder.Services.AddRepositoryDI();
builder.Services.AddQueryDI();
builder.Services.AddUnitOfWorkDI();
builder.Services.AddBackgroundWorkerDI();
builder.Services.AddInboxStrategiesDI();
builder.Services.AddEventPublisherDI();
builder.Services.AddInternalServicesDI();
builder.Services.AddDaprClient();

builder.Services.AddVidensVejenAuthentication(builder);
builder.Services.AddVidensVejenAuthorization();

builder.Services.AddControllers();

var serviceName = builder.Environment.ApplicationName[..^4];

builder.Services.AddOpenApi(options =>
    options.WithCustomApiInfo(serviceName));

var app = builder.Build();
app.Services.ApplyDatabaseMigrations();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapDefaultEndpoints();
    app.MapOpenApi();
    app.AddCustomScalar(serviceName);
}
else
{
    app.MapHealthChecks("/health");
}

//app.UseHttpsRedirection();
app.UseCloudEvents();
app.UseAuthorization();
app.MapSubscribeHandler();
app.MapControllers();

app.Run();
