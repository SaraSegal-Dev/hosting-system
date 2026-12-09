using Hosting_System.Api;
using Hosting_System.Core.Repositories;
using Hosting_System.Core.Services;
using Hosting_System.Data.DateRepository;
using Hosting_System.Service.Services;
using HostingSystem.Core.Mapping;
using HostingSystem.Core.Models;
using HostingSystem.Core.Repositories;
using HostingSystem.Core.Services;
using HostingSystem.Data;
using HostingSystem.Data.DateRepository;
using HostingSystem.Service;
using HostingSystem.Service.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<Context>(options => options.UseSqlServer(connectionString, x => x.UseNetTopologySuite()));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddAutoMapper(cfg => { }, typeof(HostingSystem.Core.Mapping.MappingProfile));
builder.Services.AddScoped<IHostingListingRepository, HostingListingRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IHostingListingService,HostingListingService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddScoped<IAiSearchService, AiSearchService>();
var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(options => options
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.UseAuthorization();

app.MapControllers();

app.Run();
