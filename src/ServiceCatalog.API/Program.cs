using Serilog;
using ServiceCatalog.API;
using ServiceCatalog.Application;
using ServiceCatalog.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(
    (ctx, services, configuration) => configuration
        .ReadFrom.Configuration(ctx.Configuration)
        .ReadFrom.Services(services));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "ServiceCatalog public read API", Version = "v1" });
});

var catalogConnectionString = builder.Configuration.GetConnectionString("Catalog")
                              ?? throw new InvalidOperationException(
                                  "Connection string 'ConnectionStrings:Catalog' is required.");

builder.Services.AddInfrastructure(catalogConnectionString);
builder.Services.AddApplication();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1"));
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

public partial class Program;
