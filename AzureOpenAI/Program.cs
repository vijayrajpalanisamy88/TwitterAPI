using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Azure;
using Azure.AI.TextAnalytics;
using Newtonsoft.Json;
using static System.Environment;
using Azure.AI.OpenAI;


namespace AzureOpenAI
{

    class Program
    {
        static async Task Main(string[] args)
        {
            OpenAIClient client = new OpenAIClient(
     new Uri("https://cryptobot.openai.azure.com/"),
     new AzureKeyCredential(Environment.GetEnvironmentVariable("b3352acb42f74172ab76e28381921cfe")));

            // ### If streaming is selected
            Response<StreamingChatCompletions> response = await client.GetChatCompletionsStreamingAsync(
                deploymentOrModelName: "CryptoBotDeploy",
                new ChatCompletionsOptions()
                {
                    Messages =
                    {
            new ChatMessage(ChatRole.System, @"You are an AI assistant that helps people find information."),
            
                    },
                    Temperature = (float)0.7,
                    MaxTokens = 800,
                    NucleusSamplingFactor = (float)0.95,
                    FrequencyPenalty = 0,
                    PresencePenalty = 0,
                });
            


        }


    }

}
