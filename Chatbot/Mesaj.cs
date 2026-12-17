using System.Text.Json.Serialization;

namespace Chatbot;

public class Mesaj
{
    [JsonPropertyName("role")]
    public string Rol { get; set; } = "";

    [JsonPropertyName("content")]
    public string Icerik { get; set; } = "";
}
