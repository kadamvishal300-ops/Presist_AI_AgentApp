using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace Presist_AI_AgentApp.Agents;

public sealed class OllamaAgentFatory
{
    public AIAgent CreateAgent()
    {
        var endpint = "http://localhost:11434";
        var modelName = "llama3.2";
        // Create chat client for Ollama
        var client = new OllamaApiClient(new Uri(endpint), modelName);
        //use ollama chat client to construct an Agent
        AIAgent agent = client.AsAIAgent(
            name: "ChatAssistantAgent",
            description: "An AI agent that remembers everyting.",
            instructions:
            """
                You are a helpful assistant.
                Remember information the user tells you during the convertion.
            """);
        return agent;   
    }

}
