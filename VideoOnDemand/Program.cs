
using System;
using Application;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using VideoOnDemand.Repositories;
using VideoOnDemand.Repositories.Interfaces;
using VideoOnDemand.Services;
using VideoOnDemand.Services.Interfaces;

namespace VideoOnDemand
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularDev", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
                options.AddPolicy("AllowAngularDevTwo", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:59651")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

            builder.Services.AddScoped<IVideoRepository, VideoRepository>();

            builder.Services.AddScoped<IVideoService, VideoService>();
            builder.Services.AddScoped<IUploadService, UploadService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();

            app.UseCors("AllowAngularDev");
            app.UseCors("AllowAngularDevTwo");

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
