using EF_core.DAL;
using EF_core.Models;
using EF_core.Models.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using projectApi.BLL;
using projectApi.BLL.interfaces;
using projectApi.DAL;
using projectApi.DAL.interfaces;
using Server.BLL;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ===== Logging =====
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();


// ===== JWT Service =====
builder.Services.AddSingleton<JwtService>();

// ===== JWT Configuration =====
var jwtKey = builder.Configuration["Jwt:Key"]!;
var key = Encoding.UTF8.GetBytes(jwtKey);


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy => policy
              .WithOrigins("http://localhost:4200")   // מאפשר כל מקור, אפשר לשנות לכתובת Angular שלך
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ===== Authentication =====
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

// ===== Authorization =====
builder.Services.AddAuthorization();

// ===== DbContext =====
builder.Services.AddDbContext<ChineseSaleContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("HomeConnection"))
);

// ===== Controllers =====
builder.Services.AddControllers();

// ===== AutoMapper =====
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// ===== Dependency Injection =====
builder.Services.AddScoped<IDonorDal, DonorDal>();
builder.Services.AddScoped<IDonorBLL, DonorBLL>();
builder.Services.AddScoped<IGiftDal, GiftDal>();
builder.Services.AddScoped<IGiftBLL, GiftBLL>();
builder.Services.AddScoped<IPurchaseDal, PurchaseDal>();
builder.Services.AddScoped<IPurchaseBLL, PurchaseBLL>();
builder.Services.AddScoped<IUserBLL, UserBLL>();
builder.Services.AddScoped<IUserDal, UserDal>();
// הוספת שירות לשליחת מיילים
builder.Services.AddScoped<IEmailService, EmailService>();

// ===== Swagger =====
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Project API",
        Version = "v1"
    });

    // JWT Security Definition for Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token"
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
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseCors("AllowAngular");

// ===== Middleware =====
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Project API v1");
});

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();
