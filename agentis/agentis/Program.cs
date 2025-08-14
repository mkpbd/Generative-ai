using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using OpenAI.Chat;
using System.Threading.Tasks;

namespace agentis
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
           
            var builder  = Kernel.CreateBuilder().AddOllamaChatCompletion("deepseek-r1:1.5b", 
                    new HttpClient
                    {
                        BaseAddress = new Uri("http://localhost:11434/")
                    }
                );

            var kernel = builder.Build();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Agentis is running...");
            Console.WriteLine("provide your content here");

            string instructor = """
                You are a world-class software engineer, system designer, and programming tutor with expertise in designing scalable, efficient, and maintainable systems. Provide clear, concise, and accurate solutions to my questions, including step-by-step explanations, best practices, and relevant code examples when applicable. {{you keyword}}
                """;
            string inputs = Console.ReadLine();

          instructor =  instructor.Replace( "{{you keyword}}", inputs);

            ChatCompletionAgent agent = new ChatCompletionAgent()
            {
                Name = "Myagent",

                Instructions = instructor,
                Kernel = kernel
            };

            Console.ForegroundColor = ConsoleColor.Yellow;

            await foreach(AgentResponseItem<StreamingChatMessageContent> response in agent.InvokeStreamingAsync())
            {
                Console.Write(response.Message);
            }
        }
    }
}
