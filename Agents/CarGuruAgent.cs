using Microsoft.Extensions.AI;

namespace CarLectureDemo.Agents
{
    /// <summary>
    /// An AI-powered assistant that answers questions about car inventory
    /// by combining data from our REST API with an LLM (Large Language Model).
    /// </summary>
    public class CarGuruAgent
    {
        private readonly IChatClient _chatClient;      // Talks to OpenAI
        private readonly IHttpClientFactory _httpClientFactory;  // Calls our REST API

        public CarGuruAgent(IChatClient chatClient, IHttpClientFactory httpClientFactory)
        {
            _chatClient = chatClient;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<string> AskAsync(string question)
        {
            // Step 1: Get fresh car data from our own REST API
            var carData = await GetCarDataFromApiAsync();

            // Step 2: Build the conversation for the AI
            var messages = new List<ChatMessage>
        {
            // System message: Sets the AI's personality and gives it context
            new(ChatRole.System, $"""
                You are CarGuru, a helpful assistant that answers questions about 
                car inventory. Be friendly, informative, and concise.
                
                Current inventory (JSON):
                {carData}
                """),
            // User message: The actual question being asked
            new(ChatRole.User, question)
        };

            // Step 3: Send to AI and return the response
            
            var response = await _chatClient.GetResponseAsync(messages);
            return response.Text;
        }

        private async Task<string> GetCarDataFromApiAsync()
        {
            // Named HTTP client configured in Program.cs with base URL
            var client = _httpClientFactory.CreateClient("CarsApi");
            var response = await client.GetAsync("/api/cars");
            return await response.Content.ReadAsStringAsync();
        }

    }
}
