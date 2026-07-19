using Microsoft.EntityFrameworkCore;
using CleanArchitect.Application.Interfaces;
using CleanArchitect.Infrastructure.DbContexts;
using CleanArchitect.Infrastructure.Services;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IPollVotingService, PollVotingService>();
builder.Services.AddScoped<IQRCodeService, QRCodeService>();

// Add services to the container.

builder.Services.AddDbContext<EBikeShopDbContext>(options =>
	options.UseSqlServer(
		builder.Configuration.GetConnectionString("EBikeShopConnection")));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
