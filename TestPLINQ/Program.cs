using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.NetworkInformation;

namespace TestPLINQ
{
    class Program
    {
        static void Main(string[] args)
        {
            //Example1();
            Example2();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadLine();
        }

        static void Example1()
        {
            var source = Enumerable.Range(100, 20000);

            // Result sequence might be out of order.
            var parallelQuery = from num in source.AsParallel()
                                where num % 10 == 0
                                select num;

            // Process result sequence in parallel
            parallelQuery.ForAll((e) => DoSomething(e));

            // Or use foreach to merge results first.
            foreach (var n in parallelQuery)
            {
                Console.WriteLine(n);
            }

            // You can also use ToArray, ToList, etc as with LINQ to Objects.
            var parallelQuery2 = (from num in source.AsParallel()
                                  where num % 10 == 0
                                  select num).ToArray();

            // Method syntax is also supported
            var parallelQuery3 = source.AsParallel().Where(n => n % 10 == 0).Select(n => n);
        }
        static void DoSomething(int i) { }

        static void Example2()
        {
            List<string> sites = new List<string>
            {
            "www.yahoo.com",
            "www.google.com",
            "www.aspsnippets.com"
            };

            List<PingReply> pingReplies = (from site in sites.AsParallel().WithDegreeOfParallelism(sites.Count)
                                           select DoPing(site)).ToList() as List<PingReply>;

            foreach (var s in pingReplies.ToList())
            {
                Console.WriteLine("ip: "+s.Address + " round trip time: " + s.RoundtripTime + " status" + s.Status);
            }
        }

        private static PingReply DoPing(string site)
        {
            Ping p = new Ping();
            return p.Send(site);
        }

    }
}
