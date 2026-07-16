using CleanArchitect.Application.Interfaces;
using CleanArchitect.Infrastructure.DbContexts;
using CleanArchitect.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<EBikeShopDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("EBikeShopConnection")
    )
);

builder.Services.AddScoped<IBikeService, BikeService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategoryGetAll, CategoryGetAllService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//builder.Services.AddOpenApi(options =>
//{
//    options.AddDocumentTransformer((document, context, cancellationToken) =>
//    {
//        // 1. Khởi tạo Components nếu chưa có
//        document.Components ??= new OpenApiComponents();

//        // 2. Định nghĩa cơ chế mã hóa Bearer Token
//        var securityScheme = new OpenApiSecurityScheme
//        {
//            Type = SecuritySchemeType.Http,
//            Scheme = "bearer",
//            BearerFormat = "JWT",
//            Description = "Nhập Token JWT của bạn vào đây:"
//        };

//        // 3. Áp dụng cấu hình bảo mật này cho TOÀN BỘ các API trong hệ thống
//        document.Components.SecuritySchemes.Add("Bearer", securityScheme);

//        // 3. Áp dụng cấu hình bảo mật này toàn cục (Global)
//        // FIX: Key phải là OpenApiSecurityScheme, bên trong chứa Reference
//        var securityRequirement = new OpenApiSecurityRequirement
//        {
//            {
//                new OpenApiSecurityScheme
//                {
//                    Reference = new OpenApiReference
//                    {
//                        Type = ReferenceType.SecurityScheme,
//                        Id = "Bearer"
//                    }
//                },
//                [] // Mảng rỗng các scope áp dụng (để trống đối với Bearer Token thông thường)
//            }
//        };

//        document.Security.Add(securityRequirement);

//        return Task.CompletedTask;
//    });
//});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //Step 1: Cài đặt package Scalar.AspNetCore
    // Kích hoạt giao diện Scalar để test dữ liệu
    app.MapScalarApiReference(options => {
        options.WithTitle("Hệ thống API Của Tôi")
               .WithTheme(ScalarTheme.Purple);
        // Ép buộc Scalar đọc file JSON kèm theo tham số thời gian để tránh cache
        //.WithEndpoint("/scalar/v1.json?v=" + DateTime.Now.Ticks);
    });

    //Step 2: Gọi theo đường dẫn này https://localhost:7007/scalar/v1
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
