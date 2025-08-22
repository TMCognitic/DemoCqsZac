using DemoCqsZac.Models.Commands;
using DemoCqsZac.Models.Entities;
using DemoCqsZac.Models.Queries;
using DemoCqsZac.Models.Repositories;
using DemoCqsZac.Models.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DemoCqsZac
{
    public class Program
    {
        static void Main(string[] args)
        {
            IServiceCollection serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton<ISampleRepository, SampleService>();
            serviceCollection.AddSingleton<IList<LogData>, List<LogData>>();
            IServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();

            ISampleRepository repository = serviceProvider.GetService<ISampleRepository>()!;
            Console.WriteLine(repository.Execute(new GetDateQuery()));

            if(repository.Execute(new AddLogCommand("Coucou Zac", LogLevel.Information)))
            {
                foreach(LogData data in repository.Execute(new GetLogData()))
                {
                    Console.WriteLine($"{DateTime.Now} : {data.Content}");
                }
            }
        }
    }
}
