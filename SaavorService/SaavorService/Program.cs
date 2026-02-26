using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Topshelf;

namespace SaavorService
{
    class Program
    {
        static void Main(string[] args)
        {
            var exitCode = HostFactory.Run(x=>{
                x.Service<StripeService>(s=>
                {
                    s.ConstructUsing(stripeService => new StripeService());
                    s.WhenStarted(stripeService => stripeService.Start());
                    s.WhenStopped(stripeService => stripeService.Stop());
                });

                x.RunAsLocalSystem();
                x.SetServiceName("Saavor3rdDayService");
                x.SetDisplayName("Saavor 3rd Day Service");
                x.SetDescription("This is saavor payout service to connect account");
            });

            int exitCodeValue = (int)Convert.ChangeType(exitCode, exitCode.GetTypeCode());
            Environment.ExitCode = exitCodeValue;
        }
    }
}
