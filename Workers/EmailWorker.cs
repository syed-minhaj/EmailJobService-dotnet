using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EmailJobService.Data;
using EmailJobService.Email;
namespace EmailJobService.EmailW;

public class EmailWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailWorker> _logger;

    public EmailWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<EmailWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var sender = scope.ServiceProvider
                .GetRequiredService<SmtpEmailSender>();

            var job = await db.EmailJobs
                .Where(j => j.Status == "Pending")
                .OrderBy(j => j.CreatedAt)
                .FirstOrDefaultAsync(stoppingToken);

            if (job == null)
            {
                await Task.Delay(2000, stoppingToken);
                continue;
            }

            try
            {
                job.Status = "Processing";
                job.Attempts++;

                await db.SaveChangesAsync(stoppingToken);

                await sender.SendAsync(
                    job.Recipient,
                    job.Subject,
                    job.Body
                );

                job.Status = "Sent";

                await db.SaveChangesAsync(stoppingToken);

                _logger.LogInformation(
                    "Email sent to {Recipient}",
                    job.Recipient
                );
            }
            catch (Exception ex)
            {
                job.Status = "Failed";

                await db.SaveChangesAsync(stoppingToken);

                _logger.LogError(
                    ex,
                    "Failed to send email job {JobId}",
                    job.Id
                );
            }
        }
    }
}