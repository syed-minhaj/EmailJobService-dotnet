using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using EmailJobService.Data;
using Microsoft.Extensions.Configuration;
using EmailJobService.Email;
using EmailJobService.EmailW;
using EmailJobService.Tw;
using EmailJobService.Pwe;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration["Database_connection"]
    )
);

builder.Services.AddScoped<EmailJobReceiver>();
builder.Services.AddTransient<SmtpEmailSender>();

//if (builder.Configuration.GetValue("Email:WorkerEnabled", true))
//{
    builder.Services.AddHostedService<EmailWorker>();
//}





var app = builder.Build();



app.MapPost("/api/addEmail" , async(EmailJobRequest request , EmailJobReceiver receiver) => {
    
    if (string.IsNullOrWhiteSpace(request.Recipient) ||
        string.IsNullOrWhiteSpace(request.Subject) ||
        string.IsNullOrWhiteSpace(request.Body))
    {
        return Results.BadRequest("Recipient, subject and body are required.");
    }

    var jobId = await receiver.EnqueueAsync(
        request.Recipient,
        request.Subject,
        request.Body
    );

    return Results.Accepted(
        $"/api/email-jobs/{jobId}",
        new
        {
            Id = jobId,
            Status = "Pending",
            Message = "Email job added to the queue."
        }
    );

    
});


app.Run();

public record EmailJobRequest(
    string Recipient,
    string Subject,
    string Body
);