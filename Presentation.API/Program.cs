using Presentation.API.Controllers;
using Presentation.API.Middleware;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;

// Serilog yapılandırması - appsettings.json'dan oku
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .Build())
    .CreateLogger();

try
{
    Log.Information("DHCP Management API başlatılıyor...");

    var builder = WebApplication.CreateBuilder(args);

    // Serilog'u ASP.NET Core logging provider olarak ekle
    builder.Host.UseSerilog();

    // Add services to the container.
    builder.Services.AddControllers();

    // Add DbContext with SQL Server
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Add Swagger/OpenAPI services
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "DHCP Management API",
            Version = "v1",
            Description = "Uzak Windows DHCP sunucularını yönetmek için API"
        });
    });

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    
    // Global Exception Handling Middleware (en başta olmalı)
    app.UseMiddleware<ExceptionMiddleware>();
    
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "DHCP Management API v1");
            c.RoutePrefix = string.Empty; // Swagger UI'ı root URL'de göster
        });
    }

    app.UseHttpsRedirection();

    app.MapControllers();

    Log.Information("DHCP Management API başarıyla başlatıldı");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "DHCP Management API başlatılamadı");
}
finally
{
    Log.CloseAndFlush();
}
