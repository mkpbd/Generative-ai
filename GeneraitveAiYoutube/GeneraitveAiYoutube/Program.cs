using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using System.Threading.Tasks;

namespace GeneraitveAiYoutube
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // step one  Create a new kernel builder and add the Ollama chat completion service
            var builder = Kernel.CreateBuilder().AddOllamaChatCompletion(
                "deepseek-r1:1.5b",
                new HttpClient
                {
                    BaseAddress = new Uri("http://localhost:11434/"),

                });
            // step two  Build the kernel
            var kernel = builder.Build();

            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.ResetColor();
            Console.WriteLine("Welcome to the Generative AI YouTube demo!");
            var keyword = Console.ReadLine();
            string instruction = """

                You are  a professional YouTube video script writer.
                Write a script for a YouTube video about the following topic: {{keyword}}.
                The script should be engaging, informative, and suitable for a general audience.
                The script should be structured with an introduction, main content, and conclusion.
                Use a friendly and conversational tone.
                Make sure to include relevant examples and anecdotes to illustrate the points.
                Keep the script concise and to the point, aiming for a duration of about 5-10 minutes when spoken.
                
            """;
            instruction = instruction.Replace("{{keyword}}", keyword);
            // step three  Create a chat completion request

            ChatCompletionAgent agent = new ChatCompletionAgent()
            {
                Kernel = kernel,
                Name = "YouTube Script Writer",
                Description = "A professional YouTube video script writer that creates engaging and informative scripts.",
                Instructions = instruction
            };
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Generating Title and Script for YouTube Video...");


            // step four  Run the agent with the provided keyword
            await foreach (AgentResponseItem<StreamingChatMessageContent> respone in agent.InvokeStreamingAsync())
            {
                Console.Write(respone.Message);
            }
            //Console.ReadLine();
        }
    }
}
