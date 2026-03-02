using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetNetworkHttpProtocolProject
{
    public static class Example
    {
        public static async Task HttpClienWelcomeExample()
        {
            HttpClient httpClient = new HttpClient();

            using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, @"https://dikidi.net/"))
            {
                using HttpResponseMessage response = await httpClient.SendAsync(request);

                Console.WriteLine($"Status: {response.StatusCode}");
                Console.WriteLine("Headers:");
                foreach (var header in response.Headers)
                {
                    Console.Write($"\t{header.Key}: ");
                    foreach (var hValue in header.Value)
                        Console.Write($"{hValue} ");
                    Console.WriteLine();
                }
                Console.WriteLine("\nContent:");

                string content = await response.Content.ReadAsStringAsync();
                Console.WriteLine(content);
            }
        }
    }
}
