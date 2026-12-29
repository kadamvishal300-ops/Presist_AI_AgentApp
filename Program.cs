using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Presist_AI_AgentApp.Agents;
namespace Presist_AI_AgentApp;
public class Program
{
    public static async Task Main(string[] args)
    {
        var factory = new OllamaAgentFatory();
        //var agent = factory.CreateAgent();
        // Normal AgentSession 
        //AgentSession session = await agent.CreateSessionAsync();
        //// Start a conversation with the agent
        //Console.WriteLine("AI Agent is Ready!");
        //while(true)
        //{
        //    Console.Write("You: ");
        //    var input = Console.ReadLine();
        //    if(string.IsNullOrWhiteSpace(input))
        //    {
        //        continue;
        //    }
        //    if(input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        //    {
        //        break;
        //    }
        //    var response = await agent.RunAsync(input,session);
        //    Console.WriteLine($"Agent: {response}");
        //}

        // Persistent AgentSession
        AIAgent agent = factory.CreateAgent();
        const string conversationId = "demo-user";
        var sessionStore = new SessionStore("D:\\Ai Projects\\Presist_AI_AgentApp\\SessionStore");
        AgentSession session;
        var savedSession = await sessionStore.LoadAsync(conversationId);
        if(savedSession.HasValue)
        {
            session = await agent.DeserializeSessionAsync(savedSession.Value);
            Console.WriteLine("Existing conversation restored.");
        }
        else
        {
            session = await agent.CreateSessionAsync();
            Console.WriteLine("Starting a new conversation.");
        }
        Console.WriteLine("AI Agent is Ready!");
        while(true)
        {
            Console.Write("You: ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }
            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
            var response = await agent.RunAsync(input, session);
            Console.WriteLine($"Agent: {response}");
            savedSession = await agent.SerializeSessionAsync(session);
            await sessionStore.SaveAsync(conversationId, savedSession);
        }
    }
}
