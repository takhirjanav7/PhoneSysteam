using PhoneSysteam.Api.Configurations;
using PhoneSysteam.Api.Middleware;
using PhoneSysteam.Infrastructure;
using Serilog;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // 🔥 Serilogni qo‘shish
        builder.Host.UseSerilog((context, config) =>
        {
            config.ReadFrom.Configuration(context.Configuration);
        });

        // Add services to the container
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.ConfigureDB();
        builder.Services.AddInfrastructure(builder.Configuration);

        builder.Services.AddAuthorization();

        var app = builder.Build();

        // 🔥 Requestlarni log qilish
        app.UseSerilogRequestLogging();

        // Configure the HTTP request pipeline
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();

        }

        app.UseHttpsRedirection();
        app.UseAuthorization();

        // 🔥 Global Exception Middleware
        app.UseMiddleware<ExceptionMiddleware>();

        // 🔥 Endpointlarni chaqiramiz
        app.ConfigureEndpoints();

        app.Run();
    }
}