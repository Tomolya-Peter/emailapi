using Microsoft.EntityFrameworkCore;
using sendmailapi.Controllers.Models;
using sendmailapi.Services.Interfaces;
using SendMailApi.Services;
using Scalar.AspNetCore;

namespace sendmailapi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // ÚJ: adatbázis kapcsolat
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A DefaultConnection konfiguráció hiányzik.");
            builder.Services.AddDbContext<SendmailContext>(options =>
                options.UseMySQL(connectionString));

            // ÚJ: email szolgáltatás regisztrálása
            builder.Services.AddScoped<ISend, Send>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<SendmailContext>();
                db.Database.EnsureCreated();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}