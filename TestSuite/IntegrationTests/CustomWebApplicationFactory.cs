using Infrastructure.Database;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.MsSql;
using Webly;

namespace TestSuite.IntegrationTests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        //WebApplicationFactory will create an api instance that can reference the main api project
        //the program class must be public and partial in the main api project

        //create database instance with test container
        private readonly MsSqlContainer _dbContainer = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword("Strong_password_123!")
            .Build();

        //ovveride the ConfigureWebHost method to change service registrations
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            //override service registrations here
            builder.ConfigureTestServices(services =>
            {
                //remove the existing ApplicationDbContext registration
                services.RemoveAll(typeof(DbContextOptions<ApplicationDbContext>));

                //add it again with the test container connection string
                //this connection string will be different every time the container is started
                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlServer(_dbContainer.GetConnectionString())
                );
            });
        }

        public Task InitializeAsync()
        {
            //start the container
            return _dbContainer.StartAsync();
        }


        public new Task DisposeAsync()
        {
            //stop and dispose the container
            return _dbContainer.StopAsync();
        }
    }
}
