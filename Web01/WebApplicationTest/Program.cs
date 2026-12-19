using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using WebApplicationTest.DataAccess.Interface;
using WebApplicationTest.Models;
using WebApplicationTest.Services;
using WebApplicationTest.DataAccess;
using WebApplicationTest.Services.Interface;

namespace WebApplicationTest
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            // ✅ Configure JWT authentication
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(delegate (JwtBearerOptions options)
                {
                    var parameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                    };

                    options.TokenValidationParameters = parameters;
                });

            builder.Services.AddAuthorization();

            // ✅ Application & Authentication Plugin Services
            // Keep Scoped so services that eventually wrap a Scoped EF Core DbContext don't hit captive-dependency errors
            builder.Services.AddSingleton<UserService>();
            builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();

            // TODO: Replace InMemoryUserRoleStore with your EF Core / database-backed IUserRoleStore implementation
            //builder.Services.AddScoped<IUserRoleStore, InMemoryUserRoleStore>();
            builder.Services.AddUserRoleStore(builder.Configuration);

            // Active Authenticator plugin (swap DatabaseAuthenticator for a 3rd-party plugin later)
            builder.Services.AddScoped<IAuthenticator, DatabaseAuthenticator>();

            // Business Logic layer consuming IAuthenticator
            builder.Services.AddScoped<AuthService>();

            // Add services to the container
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter JWT token in the format: Bearer {token}"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        //new string[] {}
                        Array.Empty<string>()
                    }
                });
            });

            // Before builder.Build()
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("ReactDevClient", policy =>
                {
                    policy.WithOrigins(
                            "http://localhost:5173",
                            "http://192.168.1.7:5173" // Replace <LINUX_IP> with your Linux machine's IP
                          )
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            WebApplication app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // After builder.Build()
            app.UseHttpsRedirection();

            app.UseCors("ReactDevClient");

            // ✅ Authentication must come before Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}