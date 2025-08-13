using Codeblaze.SemanticKernel.Connectors.Ollama;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using System.Threading.Tasks;

namespace GenerativeAiOne
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            var builder = Kernel.CreateBuilder().AddOllamaChatCompletion(
                modelId: "deepseek-r1:8b",
    baseUrl: "http://localhost:11434",
    serviceId: "deepseek"
    //httpClient: new HttpClient() { Timeout = TimeSpan.FromMinutes(5) }
                );

            builder.Services.AddScoped<HttpClient>();

            var kernel = builder.Build();

            while (true)
            {
                string input = "";
                Console.WriteLine("Write your promt");
                input = Console.ReadLine();

                var response = await kernel.InvokePromptAsync(input);
                Console.WriteLine($"{response}\n");

            }
        }
    }
}
