using CondoClaims.Data;
using CondoClaims.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text.Json.Serialization;

namespace portalproject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                {
                    builder.WithOrigins("http://localhost:4200") // Replace with your allowed origin
                           .AllowAnyHeader()
                           .AllowCredentials() // Allow cookies and authentication
                           .AllowAnyMethod();
                });
            });

            // Add services to the container.
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
               options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllers().AddJsonOptions(
                option => option.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            

            builder.Services.AddAuthentication("Bearer")
                .AddJwtBearer(options =>
                 {
                     options.TokenValidationParameters = new TokenValidationParameters
                     {
                         ValidateIssuer = true,
                         ValidateAudience = true,
                         ValidateLifetime = true,
                         ValidateIssuerSigningKey = true,
                         ValidIssuer = builder.Configuration["AppSettings:Issuer"],
                         ValidAudience = builder.Configuration["AppSettings:Audience"],
                         IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:TokenKey"]))
                     };

                     options.Events = new JwtBearerEvents
                     {
                         OnMessageReceived = context =>
                         {
                             // Extract token from cookie
                             var token = context.Request.Cookies["AuthToken"];
                             if (!string.IsNullOrEmpty(token))
                             {
                                 context.Token = token;
                             }
                             return Task.CompletedTask;
                         }
                     };
             });

            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IClaimService, ClaimService>();
            
            //builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            // Add this after builder.Services.AddSwaggerGen();
            builder.Services.AddDirectoryBrowser();

            

            // Add this to serve images from the images folder
            

            var app = builder.Build();
            app.UseCors("CorsPolicy");
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
               
            }
          
            app.UseDirectoryBrowser();
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images")),
                RequestPath = "/images"
            });
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}