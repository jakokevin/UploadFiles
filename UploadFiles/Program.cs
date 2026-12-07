
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UploadFiles.Models;
using UploadFiles.Services;
using UploadFiles.Services.Interfaces;

namespace UploadFiles
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<FilestoreContext>(options =>//DI listához történő hozzáadása
            {
                options.UseMySQL(builder.Configuration.GetConnectionString("Mysql")!);
            });

            builder.Services.AddScoped<MemoryStream>();//DI listához történő hozzáadása
            builder.Services.AddScoped<IUploadFile, UploadFile>();//DI listához történő hozzáadása

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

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
