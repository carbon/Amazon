using System.Text.Json;

using Amazon.Bedrock.Actions;
using Amazon.Bedrock.Models;

namespace Amazon.Bedrock.Tests;

public class ConverseResultTests
{
    [Fact]
    public void Text_SkipsReasoningBlocks()
    {
        var result = JsonSerializer.Deserialize<ConverseResult>(
            """
            {
              "output": {
                "message": {
                  "role": "assistant",
                  "content": [
                    { "reasoningContent": { "reasoningText": { "text": "Let me think...", "signature": "abc" } } },
                    { "text": "The answer is 42." }
                  ]
                }
              },
              "stopReason": "end_turn"
            }
            """)!;

        Assert.Equal("The answer is 42.", result.Text);
    }

    [Fact]
    public void GetText_ReturnsLastTextBlock()
    {
        var message = new Message(Role.Assistant, "first", "second");

        Assert.Equal("second", message.GetText());
    }

    [Fact]
    public void GetText_ReasoningOnly_ReturnsNull()
    {
        var message = new Message(Role.Assistant, new ContentBlock {
            ReasoningContent = new ReasoningContentBlock { RedactedContent = "xyz" }
        });

        Assert.Null(message.GetText());
    }

    [Fact]
    public void GetText_NoContent_ReturnsNull()
    {
        Assert.Null(new Message().GetText());
    }
}
