using System;
using System.ClientModel;
using System.Threading.Tasks;
using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;


namespace AzureOpenAI
{

    class Program
    {
        static async Task Main(string[] args)
        {
            AzureOpenAIClient client = new AzureOpenAIClient(
     new Uri("https://cryptobot.openai.azure.com/"),
     new AzureKeyCredential(Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY")));

            ChatClient chatClient = client.GetChatClient("CryptoBotDeploy");

            // ### If streaming is selected
            AsyncCollectionResult<StreamingChatCompletionUpdate> response = chatClient.CompleteChatStreamingAsync(
                new ChatMessage[]
                {
            new SystemChatMessage(@"You are an AI assistant that helps people find information."),

                },
                new ChatCompletionOptions()
                {
                    Temperature = (float)0.7,
                    MaxOutputTokenCount = 800,
                    TopP = (float)0.95,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0,
                });

            // The 2.x client sends the request lazily, when the stream is enumerated.
            await foreach (StreamingChatCompletionUpdate update in response)
            {
            }


        }


    }

}
