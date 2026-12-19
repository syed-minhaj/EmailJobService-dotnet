using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using EmailJobService.Data;
using Microsoft.Extensions.Configuration;
using EmailJobService.Email;
using EmailJobService.EmailW;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration["Database_connection"]
    )
);

builder.Services.AddScoped<EmailJobReceiver>();
builder.Services.AddTransient<SmtpEmailSender>();

builder.Services.AddHostedService<EmailWorker>();

var host = builder.Build();


await host.StartAsync();

using (var scope = host.Services.CreateScope())
{
    var receiver = scope.ServiceProvider
        .GetRequiredService<EmailJobReceiver>();

    await receiver.EnqueueAsync(
        "ggbbvbb301@gmail.com",
        "Test Email",
        "Hello! This email was sent using a .NET background job processor."
    );
}

// Keep application running so the worker can process jobs
await host.WaitForShutdownAsync();