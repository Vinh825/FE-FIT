using BLL.Interfaces;
using BLL.Services;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using WebBLAZOR.Components;

var builder = WebApplication.CreateBuilder(args);



// 2. Cấu hình Database Context
// Lưu ý: Chuỗi kết nối "DefaultConnection" phải có trong appsettings.json
builder.Services.AddDbContext<FitConnectDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("FitConnectDB")
    )
);

// ĐĂNG KÝ REPOSITORY TẠI ĐÂY:
// 1. Đăng ký Repository (Tầng DAL)
builder.Services.AddScoped<IPlanScheduleRepository, PlanScheduleRepository>();

// 2. Đăng ký Service (Tầng BLL) - Đây là cái bạn đang thiếu
builder.Services.AddScoped<IPlanScheduleService, PlanScheduleService>();
builder.Services.AddScoped<IPlanScheduleRepository, PlanScheduleRepository>();

builder.Services.AddScoped<ITrainingPlanRepository, TrainingPlanRepository>();
builder.Services.AddScoped<ITrainingPlanService, TrainingPlanService>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
