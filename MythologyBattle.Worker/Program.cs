using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MythologyBattle.Core;

namespace MythologyBattle.Worker
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices(services =>
                {
                    services.AddSingleton<Tournament>();
                    services.AddHostedService<BattleWorker>();
                })
                .Build();

            await host.RunAsync();
        }
    }
}
