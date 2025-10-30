using Microsoft.EntityFrameworkCore;
using ZEnergyApi.Extensions;
using ZEnergyBL.Interfaces;
using ZEnergyBL.Mapping;
using ZEnergyBL.Services;
using ZEnergyDAL.EF.Contexts;
using ZEnergyDAL.EF.Interfaces;
using ZEnergyDAL.EF.Services;
using ZEnergyEntities;
using AutoMapper;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.UseSerilog();

builder.Services.Configure<AppSettings>(builder.Configuration);
AppSettings appSettings = builder.Configuration.Get<AppSettings>();

builder.Services.AddDbContext<EnergyContext>(options =>
    options.UseSqlServer(appSettings.ConnectionStrings.ZEnergy));

builder.Services.AddScoped<ICarDAL, CarDAL>();
builder.Services.AddScoped<IStationDAL, StationDAL>();

builder.Services.AddScoped<ICarBL, CarBL>();
builder.Services.AddScoped<IStationBL, StationBL>();

builder.Services.AddAutoMapper(typeof(ZEnergyProfile));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
