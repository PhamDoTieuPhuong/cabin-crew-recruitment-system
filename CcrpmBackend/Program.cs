var builder = WebApplication.CreateBuilder(args);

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

// Thêm dịch vụ Controllers (để nó tìm thấy AuthController)
builder.Services.AddControllers();

// Thêm dịch vụ Swagger (dùng để test API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Cấu hình HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Sử dụng CORS đã định nghĩa ở trên
app.UseCors("AllowFrontend");

// Ánh xạ các Controllers (để nó chạy code trong AuthController)
app.MapControllers();

app.Run();