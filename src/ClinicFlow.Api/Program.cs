using ClinicFlow.Infrastructure.Identity;
using ClinicFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ClinicFlow.Application.Common.Interfaces;
using ClinicFlow.Application;


var builder = WebApplication.CreateBuilder(args);

// 1. ربط PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. تفعيل نظام الصلاحيات Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ربط الواجهة IApplicationDbContext بالتنفيذ الفعلي ApplicationDbContext
builder.Services.AddScoped<IApplicationDbContext>(provider => 
    provider.GetRequiredService<ApplicationDbContext>());

// استدعاء دالة  AddApplicationServices() الموجودة في كلاس DependencyInjection  الموجود في ملف DependencyInjection.cs الموجود في طبقة ال Application
builder.Services.AddApplicationServices();


builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 3. تطبيق الـ Migrations وإضافة البيانات الأولية تلقائياً عند التشغيل
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    await context.Database.MigrateAsync();

    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    await DbInitializer.SeedAsync(userManager, roleManager);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
