using System;
using System.Threading.Tasks;
using OllamaSharp;

namespace CivSim
{
    public class OllamaService
    {
        private readonly OllamaApiClient _client;

        public OllamaService()
        {
            // Connects to your local Ollama server
            _client = new OllamaApiClient(new Uri("http://localhost:11434"));

            // Set this to whatever model you have downloaded (e.g., "llama3" or "mistral")
            _client.SelectedModel = "gemma4";
        }

        public async Task<string> AskTheBrain(WorldState state)
        {
            // 1. Determine instruction based on user intervention or random simulation
            string instruction;
            if (!string.IsNullOrEmpty(state.PendingIntervention))
            {
                instruction = $"CRITICAL EVENT: {state.PendingIntervention}. " +
                              "Base the news on this. If a specific region is hit, " +
                              "you MUST start with its tag: [EVENT:NorthAmerica], [EVENT:Europe], [EVENT:Asia], [EVENT:SouthAmerica], [EVENT:Africa], or [EVENT:Oceania].";

                state.PendingIntervention = ""; // Reset after capture
            }
            else
            {
                instruction = "Generate one realistic world news headline. " +
                              "Start with a region tag like [EVENT:Europe] if the news is localized.";
            }

            // 2. The Full Prompt - Merged with Map logic and strict word count rules
            string prompt = $"[SYSTEM]: You are a world simulator. Current Year: {state.CurrentDate:yyyy}. " +
                            $"Population: {state.Population:N0}. Politics: {state.PoliticalSystem}. " +
                            $"[INSTRUCTION]: {instruction} " +
                            $"[RULE]: Keep response under 20 words. Always include the [EVENT:RegionName] tag if possible.";

            try
            {
                var response = "";

                // 3. Send to Ollama
                var generateRequest = _client.GenerateAsync(prompt);

                await foreach (var stream in generateRequest)
                {
                    response += stream.Response;
                }

                return string.IsNullOrWhiteSpace(response) ? "The world remains quiet this month." : response.Trim();
            }
            catch (Exception ex)
            {
                return $"[OFFLINE] Connection failed: {ex.Message}. Check 'ollama serve'.";
            }
        }
    }
}