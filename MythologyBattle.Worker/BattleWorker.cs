using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using MythologyBattle.Core;

namespace MythologyBattle.Worker
{
    public class BattleWorker : BackgroundService
    {
        private readonly Tournament _tournament;

        public BattleWorker(Tournament tournament)
        {
            _tournament = tournament;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("Lancement du tournoi mythologique...");

            var scores = _tournament.Run(1000);

            var winner = scores.OrderByDescending(kv => kv.Value).First();

            Console.WriteLine($"Vainqueur : {winner.Key} avec {winner.Value} victoires !");
            Console.WriteLine();

            Console.WriteLine("Classement :");
            foreach (var kv in scores.OrderByDescending(k => k.Value))
            {
                Console.WriteLine($"{kv.Key} : {kv.Value} victoires");
            }

            
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
