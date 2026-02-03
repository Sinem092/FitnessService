using FitnessService.BL;
using FitnessService.DL;
using FitnessService.Host.Validators;
using FitnessService.Models.Configurations;
using FluentValidation;
using Mapster;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using Serilog;
using Serilog.Sinks.SystemConsole.Themes;

namespace FitnessService.Host
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .WriteTo.Console(theme: AnsiConsoleTheme.Code)
                .CreateLogger();

            builder.Host.UseSerilog();
            builder.Services.AddValidatorsFromAssemblyContaining<AddClientValidator>();

            builder.Services
                .AddConfigurations(builder.Configuration)
                .AddDataLayer(builder.Configuration)
                .AddBusinessLogicLayer();

            builder.Services.AddMapster();

            builder.Services.AddControllers();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Fitness Service", Version = "v1" });
            });

            var mongoConfig = builder.Configuration.GetSection("MongoDbConfiguration").Get<MongoDbConfiguration>();
            if (mongoConfig != null)
            {
                builder.Services.AddHealthChecks()
                    .AddMongoDb(
                        sp => sp.GetRequiredService<IMongoClient>(),
                        name: "mongodb",
                        tags: new[] { "db", "mongodb" });
            }
            else
            {
                builder.Services.AddHealthChecks();
            }

            var app = builder.Build();

            // Return actual error in response body so you see it in Swagger (e.g. MongoDB connection failed)
            app.Use(async (context, next) =>
            {
                try
                {
                    await next(context);
                }
                catch (Exception ex)
                {
                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "application/json";
                    var error = new
                    {
                        error = "Internal Server Error",
                        message = ex.Message,
                        detail = app.Environment.IsDevelopment() ? ex.ToString() : null
                    };
                    await context.Response.WriteAsJsonAsync(error);
                }
            });

            // Swagger first so /swagger is always available (not blocked by auth)
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Fitness Service V1");
            });

            app.UseAuthorization();

            app.MapControllers();

            app.MapHealthChecks("/health");

            app.MapGet("/", () => Results.Redirect("/swagger"));

            app.Run();
        }
    }
}
