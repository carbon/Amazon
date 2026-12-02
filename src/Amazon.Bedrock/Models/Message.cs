using System.Text.Json.Serialization;

namespace Amazon.Bedrock.Models;

public class Message
{
    public Message() { }

    public Message(Role role, params ContentBlock[] content)
    {
        Role = role;
        Content = content;
    }

    [JsonPropertyName("content")]
    public IReadOnlyList<ContentBlock>? Content { get; set; }

    [JsonPropertyName("role")]
    public Role? Role { get; set; }

    /// <summary>
    /// Returns the text of the last text content block, or null if the message has none.
    /// Reasoning blocks are skipped (their text is carried in <see cref="ContentBlock.ReasoningContent"/>).
    /// </summary>
    public string? GetText()
    {
        if (Content is null) return null;

        for (int i = Content.Count - 1; i >= 0; i--)
        {
            if (Content[i].Text is { } text)
            {
                return text;
            }
        }

        return null;
    }
}