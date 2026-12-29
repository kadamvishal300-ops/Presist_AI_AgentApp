using System.Text;
using System.Text.Json;

namespace Presist_AI_AgentApp.Agents;

public class SessionStore
{
    private readonly string _folder;
    public SessionStore(string folder)
    {
        _folder = folder;
        Directory.CreateDirectory(_folder);
    }
    public async Task SaveAsync(string ConversationId,JsonElement? sessionState)
    {
        var filePath = GetFilePath(ConversationId);
        await File.WriteAllTextAsync(filePath, sessionState?.GetRawText());

    }
    public async Task<JsonElement?> LoadAsync(string conversationId)
    {
        var filepath = GetFilePath(conversationId);
        if(!File.Exists(filepath))
        {
            return null;
        }
        var json = await File.ReadAllTextAsync(filepath);
        return JsonSerializer.Deserialize<JsonElement>(json);
    }
    public string GetFilePath(string ConversationId)
    {
        return Path.Combine(_folder, $"{ConversationId}.json");
    }
}
