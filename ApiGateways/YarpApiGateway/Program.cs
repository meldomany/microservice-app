using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", configuration =>
    {
        configuration.Window = TimeSpan.FromSeconds(10);
        configuration.PermitLimit = 5;
    });
});

var app = builder.Build();

app.MapReverseProxy();

app.Run();
