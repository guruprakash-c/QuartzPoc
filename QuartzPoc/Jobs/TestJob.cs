using Quartz;

namespace QuartzPoc.Jobs
{
    public class TestJob : IJob
    {
        public Task Execute(IJobExecutionContext context)
        {
            Console.WriteLine("Hello, World :)");
            return Task.CompletedTask;
        }
    }
}
