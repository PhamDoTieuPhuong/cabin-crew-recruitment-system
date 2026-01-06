using Microsoft.EntityFrameworkCore;
using CcrpmBackend.Data;
using Microsoft.AspNetCore.Identity;
using CcrpmBackend.Models;
using CcrpmBackend.Services; // Thêm namespace cho Services
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Cấu hình Dịch vụ (Services) ---

// Thêm dịch vụ CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            // Cho phép frontend (Live Server) của bạn
            policy.WithOrigins("http://127.0.0.1:5500")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Cấu hình Database Context (Entity Framework Core)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                       ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<CcrpmDbContext>(options =>
    options.UseSqlServer(connectionString));

// Đăng ký dịch vụ băm mật khẩu
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Đăng ký dịch vụ tạo Token
builder.Services.AddScoped<ITokenService, TokenService>();

// Đăng ký dịch vụ lưu trữ file (Sử dụng Singleton cho LocalFileStorage)
builder.Services.AddSingleton<IFileStorageService, LocalFileStorageService>();

// Đăng ký dịch vụ thông báo (Sử dụng Scoped cho EmailNotification)
builder.Services.AddScoped<INotificationService, EmailNotificationService>();

builder.Services.AddScoped<IAuditService, AuditService>();


// Cấu hình JWT Authentication
var key = Encoding.ASCII.GetBytes(builder.Configuration["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("JwtSettings:SecretKey not configured."));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});


// Thêm dịch vụ Controllers và Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        // Tự động tạo Admin nếu chưa có
        await CcrpmBackend.Data.DataSeeder.SeedAdminUserAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Lỗi khi Seed Data: " + ex.Message);
    }
}

// --- 2. Cấu hình HTTP Request Pipeline (Middleware) ---

// Cấu hình HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



//app.UseHttpsRedirection();

// Sử dụng CORS đã định nghĩa ở trên
app.UseCors("AllowFrontend");

// Cho phép phục vụ file tĩnh (cần thiết cho LocalFileStorageService để Candidate truy cập file upload)
app.UseStaticFiles();

app.UseCors("AllowAll");
// Middleware Authentication và Authorization
app.UseAuthentication();
app.UseAuthorization();

// Ánh xạ các Controllers
app.MapControllers();

app.Run();