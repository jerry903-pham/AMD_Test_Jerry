using System.Threading.RateLimiting;
using CleanArchitect.Application.Interfaces;
using CleanArchitect.Common.Configs;
using CleanArchitect.Domain.Entities.Identity;
using CleanArchitect.Infrastructure.DbContexts;
using CleanArchitect.Infrastructure.Services;
using CleanArchitect.MVC.Hubs;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================
// Identity Database
// ==========================
builder.Services.AddDbContext<EBikeIdentityDbContext>(options =>
	options.UseSqlServer(
		builder.Configuration.GetConnectionString("EBikeShopIdentityConnection")
	)
);

builder.Services.AddIdentity<EBikeUser, EBikeRole>(options =>
{
	options.Password.RequireDigit = true;
	options.Password.RequiredLength = 8;
	options.Password.RequireNonAlphanumeric = true;
	options.Password.RequireUppercase = true;
	options.Password.RequireLowercase = true;

	options.Lockout.MaxFailedAccessAttempts = 5;
	options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromHours(10);
	options.Lockout.AllowedForNewUsers = true;

	options.User.RequireUniqueEmail = true;

	options.SignIn.RequireConfirmedEmail = true;
	options.SignIn.RequireConfirmedAccount = true;
	options.SignIn.RequireConfirmedPhoneNumber = false;
})
.AddEntityFrameworkStores<EBikeIdentityDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
	options.LoginPath = "/Authentication/Login";
	options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// ==========================
// Session
// ==========================
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromMinutes(60);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
});

var redisConnectionString = builder.Configuration["Redis:ConnectionString"];

if (!string.IsNullOrWhiteSpace(redisConnectionString))
{
	builder.Services.AddStackExchangeRedisCache(options =>
	{
		options.Configuration = redisConnectionString;
		options.InstanceName = builder.Configuration["Redis:InstanceName"] ?? "SampleInstance";
	});
}

// ==========================
// API HttpClient
// ==========================
builder.Services.AddHttpClient("API", client =>
{
	client.BaseAddress = new Uri(
		builder.Configuration["ApiSettings:BaseUrl"]!);
});

builder.Services.AddScoped<IQRCodeService, QRCodeService>();

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddRateLimiter(options =>
{
	options.AddFixedWindowLimiter(AppConstants.LimitName, opt =>
	{
		opt.PermitLimit = AppConstants.RequestLimit;
		opt.Window = TimeSpan.FromSeconds(10);

		opt.QueueLimit = 0;
		opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
	});

	options.AddPolicy(AppConstants.PollVoteLimitName, httpContext =>
	{
		var key = httpContext.User?.Identity?.Name
				  ?? httpContext.Connection.RemoteIpAddress?.ToString()
				  ?? "anonymous";

		return RateLimitPartition.GetFixedWindowLimiter(
			key,
			_ => new FixedWindowRateLimiterOptions
			{
				PermitLimit = AppConstants.PollVoteRequestLimit,
				Window = TimeSpan.FromSeconds(15),
				QueueLimit = 0,
				QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
				AutoReplenishment = true
			});
	});
});

builder.Services.AddSignalR();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

var disableHttpsRedirection =
	builder.Configuration.GetValue("DisableHttpsRedirection", false);

if (!disableHttpsRedirection)
{
	app.UseHttpsRedirection();
}

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllers();

app.MapControllerRoute(
	name: "poll-share",
	pattern: "Polls/Share/{code?}",
	defaults: new { controller = "Polls", action = "Share" });

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}")
	.WithStaticAssets();

app.MapRazorPages();

app.MapHub<PollStatisticsHub>("/pollStatisticsHub");

app.Run();