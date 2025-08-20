using Microsoft.KernelMemory;
using Microsoft.KernelMemory.AI.Ollama;
using System.Threading.Tasks;

namespace ragserver
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // step 1 Configure  ollama 
            var config = new OllamaConfig
            {
                Endpoint = "http://localhost:11434",
                TextModel = new OllamaModelConfig("deepseek-r1:1.5b",131072),
                EmbeddingModel = new OllamaModelConfig("deepseek-r1:1.5b", 8192),

            };
            //step 2 create a MemoryStore kernel
            var memory = new KernelMemoryBuilder().WithOllamaTextGeneration(config)
                                                  .WithOllamaTextEmbeddingGeneration(config)
                                                  .Build<MemoryServerless>();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("RAG Server is running...");
            Console.ResetColor();

            // step 3 Memory import document
            await memory.ImportDocumentAsync("normal.txt", documentId:"doc001");

            Console.ForegroundColor= ConsoleColor.Cyan;
            Console.WriteLine("Model is processing the document...");
            Console.ResetColor();
            // step 4 wait for the model to process the document

            while(await memory.IsDocumentReadyAsync("doc001"))
            {
                
                var quesion = Console.ReadLine();
                var answer = await memory.AskAsync(quesion);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Answer: {answer.Result}");
            }

        }
    }
}
