using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace lab11
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHost(args).Build().Run();
        }

        public static IHostBuilder CreateHost(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
