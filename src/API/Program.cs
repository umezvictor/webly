using Application;
using Infrastructure;
using Infrastructure.Database;
using Serilog;
using Shared;
using Webly;

var builder = WebApplication.CreateBuilder(args);

var _config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();


Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Seq("http://seq:80")
    .CreateLogger();


builder.Host.UseSerilog();

builder.Services.AddPresentation(_config)
    .AddInfrastructure(_config)
    .AddApplicationLayer();



builder.Services.AddControllers();

var app = builder.Build();

await MigrationManager.ApplyMigrationsAsync(app.Services);
await Seeder.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}


app.UseCors(Constants.CorsPolicy);
app.UseHttpsRedirection();
app.UseExceptionHandler();
app.UseRouting();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.MapRazorPages();
app.MapControllers();

app.Run();

//Required for functional and integration tests to work.
namespace Webly
{
    public partial class Program;
}




