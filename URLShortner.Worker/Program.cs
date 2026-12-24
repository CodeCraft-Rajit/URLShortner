using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Azure.Storage.Blobs;
using Azure.Messaging.ServiceBus;
using URLShortner.Core;
using URLShortner.Core.Services;
using URLShortner.Worker;

var builder = Host.CreateApplicationBuilder(args);

// 1. Configuration
builder.Services.Configure<URLSettings>(builder.Configuration.GetSection("URLConfiguration"));

// 2. Database - Use shared SQLite file
builder.Services.AddDbContext<UrlDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Infrastructure Services
builder.Services.AddSingleton(sp =>
{
    var settings = sp.GetRequiredService<IOptions<URLSettings>>().Value;
    return new BlobServiceClient(settings.BlobStorageConnectionString);
});

// Only register ServiceBusClient if not in development (matching API behavior)
if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton(sp =>
    {
        var settings = sp.GetRequiredService<IOptions<URLSettings>>().Value;
        return new ServiceBusClient(settings.ServiceBusConnectionString);
    });
}

// 4. Business Logic and Abstractions
builder.Services.AddSingleton<IBlobService, AzureBlobService>();
builder.Services.AddScoped<URLStore>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<IMessageQueueService, LocalMessageQueueService>();
}
else
{
    builder.Services.AddSingleton<IMessageQueueService, AzureServiceBusService>();
}

builder.Services.AddHostedService<URLCreateWorker>();

var host = builder.Build();

// Ensure database is created on startup
using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<UrlDbContext>();
    dbContext.Database.EnsureCreated();
}

host.Run();
