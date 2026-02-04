using Microsoft.EntityFrameworkCore;
using OutboxPattern.BackgroundWorkers;
using OutboxPattern.Database;
using OutboxPattern.Database.Contracts;
using OutboxPattern.Database.Interceptors;
using OutboxPattern.Database.Repositories;
using Quartz;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OutboxDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    opt.AddInterceptors(new EventInterceptor());
});

builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey("HandlingAccountCreationJob");
    q.AddJob<HandlingAccountCreationJob>(opts => opts.WithIdentity(jobKey));

    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("HandlingAccountCreationJob-trigger")
        .WithSimpleSchedule(x => x
            .WithIntervalInSeconds(5)
            .RepeatForever()));
});

builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
