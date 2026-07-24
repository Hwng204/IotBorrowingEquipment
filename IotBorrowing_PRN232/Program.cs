using Microsoft.EntityFrameworkCore;
using IotBorrowing_PRN232.Infrastructure.Data;
using IotBorrowing_PRN232.Core.Application.Interfaces;
using IotBorrowing_PRN232.Core.Application.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Infrastructure.Middleware;
using IotBorrowing_PRN232.Infrastructure.Grpc;
using IotBorrowingManagement.Services.User;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<IotBorrowingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn")));

builder.Services.AddGrpc();
builder.Services.AddSingleton<PenaltyNotificationService>();
builder.Services.AddSingleton<IPenaltyNotificationService>(sp => sp.GetRequiredService<PenaltyNotificationService>());
builder.Services.AddHttpClient();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();
builder.Services.AddScoped<IBorrowRequestService, BorrowRequestService>();
builder.Services.AddScoped<IReturnAndPenaltyService, ReturnAndPenaltyService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IUserService, UserService>();

static IEdmModel GetEdmModel()
{
    ODataConventionModelBuilder builder = new ODataConventionModelBuilder();
    builder.EnableLowerCamelCase(); // BẮT BUỘC ĐỂ ANGULAR NHẬN ĐƯỢC CHỮ THƯỜNG
    builder.EntitySet<EquipmentDto>("Equipment");
    builder.EntitySet<BorrowRequestDto>("BorrowRequests");
    return builder.GetEdmModel();
}

builder.Services.AddControllers().AddOData(opt => opt.Select().Filter().OrderBy().Expand().Count().SetMaxTop(100).AddRouteComponents("odata", GetEdmModel()));

var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

var wwwrootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
if (!Directory.Exists(wwwrootPath))
{
    Directory.CreateDirectory(wwwrootPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(wwwrootPath),
    RequestPath = ""
});
app.UseCors("AllowAngular");

app.UseRouting();
app.UseGrpcWeb(); 

app.UseAuthentication();
app.UseAuthorization();

app.MapGrpcService<NotificationGrpcService>().EnableGrpcWeb();
app.MapControllers();

app.Run();
