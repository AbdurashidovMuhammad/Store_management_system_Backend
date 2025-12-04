using Application;
using Application.Extensions;
using DataAccess;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Servislarni DI ga qo'shish
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger sozlamalari (Authorization button bilan)
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Store Management API",
        Version = "v1",
        Description = "Do'kon boshqaruv tizimi API"
    });

    // JWT Authorization uchun Swagger sozlamalari
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,  // Http o'rniga ApiKey
        In = ParameterLocation.Header,
        Description = "JWT Authorization header ni kiriting. Misol: 'Bearer {token}'"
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

// Application, DataAccess va JWT Authentication qo'shish
builder.Services
    .AddApplication(builder.Configuration)
    .AddDataAccess(builder.Configuration)
    .AddAuth(builder.Configuration);

// Authorization qo'shish
builder.Services.AddAuthorization();

// CORS sozlamalari
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Database migratsiyalarini avtomatik ishga tushirish
using IServiceScope scope = app.Services.CreateScope();
await AutomatedMigration.MigrateAsync(scope.ServiceProvider);

// Development muhitida Swagger ni yoqish
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware'larni tartib bilan qo'shish
app.UseHttpsRedirection();
app.UseCors("CorsPolicy");
app.UseAuthentication();  // JWT Authentication
app.UseAuthorization();   // Authorization (Role-based access)

app.MapControllers();

app.Run();
