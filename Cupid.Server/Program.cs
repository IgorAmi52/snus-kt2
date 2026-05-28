using Cupid.Server.Application;
using Cupid.Server.Domain.Services;
using Cupid.Server.Hubs;
using Cupid.Server.Infrastructure;
using Cupid.Server.Options;
using Cupid.Server.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<CupidOptions>(builder.Configuration.GetSection(CupidOptions.SectionName));
builder.Services.AddSingleton<IPersonRepository, InMemoryPersonRepository>();
builder.Services.AddSingleton<ICupidServiceManager, CupidServiceManager>();
builder.Services.AddSingleton<MatchmakingService>();
builder.Services.AddSingleton<LoveLetterFactory>();
builder.Services.AddHostedService<CupidWorker>();
builder.Services.AddSignalR();

builder.WebHost.UseUrls("http://localhost:5000");

var app = builder.Build();

app.MapGet("/", () => "Haoticni Kupidon server is running. SignalR hub: /cupid");
app.MapHub<CupidHub>("/cupid");

app.Run();
