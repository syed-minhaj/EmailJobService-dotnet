using Microsoft.EntityFrameworkCore;
namespace EmailJobService.Models;

[Index(nameof(Status))]
public class EmailJob
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Recipient { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";

    public string Status { get; set; } = "Pending";

    public int Attempts { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}