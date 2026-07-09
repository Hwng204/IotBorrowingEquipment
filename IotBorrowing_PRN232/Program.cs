using Microsoft.EntityFrameworkCore;
using IotBorrowing_PRN232.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<IotBorrowingContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn")));

builder.Services.AddControllersWithViews();


var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
