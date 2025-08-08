using Quartz;
using QuartzPoc.Jobs;

var builder = WebApplication.CreateBuilder(args);

string? defaultConnection = builder.Configuration.GetConnectionString("ConnectionString");

// Add services to the container.
builder.Services.AddQuartz(quartz =>
{
    quartz.Properties["quartz.jobStore.tablePrefix"] = "QRTZ_";
    quartz.UseDefaultThreadPool(x => x.MaxConcurrency = 5);
    quartz.MisfireThreshold = TimeSpan.FromSeconds(10);
    quartz.UsePersistentStore(x =>
    {
        x.UseProperties = true;
        x.UseSqlServer(defaultConnection);
        x.UseSystemTextJsonSerializer();
        x.PerformSchemaValidation = true;
    });
});
builder.Services.AddQuartzHostedService(quartz => { 
    quartz.AwaitApplicationStarted = true;
    quartz.WaitForJobsToComplete = true;
});

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.Map("/hello", () => { return 1; });

app.UseAuthorization();

app.MapControllers();

var jobKey = new JobKey("hello-world", "test-jobs");
var jobTrigger = TriggerBuilder.Create()
    .WithIdentity("trigger-name","test-triggers")
    .ForJob(jobKey)
    .StartAt(DateTimeOffset.Now.AddSeconds(5))
    .WithSimpleSchedule(t => t.WithIntervalInSeconds(2).RepeatForever())
    .Build();

var jobDetail = JobBuilder.Create<TestJob>().WithIdentity(jobKey).Build();

var scheduler = await app.Services.GetRequiredService<ISchedulerFactory>().GetScheduler();
await scheduler.ScheduleJob(jobDetail, jobTrigger);

app.Run();
