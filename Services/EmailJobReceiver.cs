using EmailJobService.Data;
using EmailJobService.Models;
namespace EmailJobService.Email;
public class EmailJobReceiver
{
    private readonly AppDbContext _db;

    public EmailJobReceiver(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> EnqueueAsync(
        string recipient,
        string subject,
        string body)
    {
        var job = new EmailJob
        {
            Recipient = recipient,
            Subject = subject,
            Body = body
        };

        _db.EmailJobs.Add(job);

        await _db.SaveChangesAsync();

        Console.WriteLine($"Email job queued: {job.Id}");

        return job.Id;
    }
}