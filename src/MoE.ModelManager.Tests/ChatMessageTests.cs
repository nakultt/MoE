using MoE.ModelManager.Models;

namespace MoE.ModelManager.Tests;

[TestClass]
public sealed class ChatMessageTests
{
    [TestMethod]
    public void IsWaitingForAnswer_NewMessage_ReturnsFalse()
    {
        ChatMessage message = new() { Role = "assistant" };

        Assert.IsFalse(message.IsWaitingForAnswer);
    }

    [TestMethod]
    public void IsWaitingForAnswer_GeneratingWithoutText_ReturnsTrue()
    {
        ChatMessage message = new() { Role = "assistant", IsGenerating = true };

        Assert.IsTrue(message.IsWaitingForAnswer);
    }

    [TestMethod]
    public void IsWaitingForAnswer_OnlyReasoningStreamed_ReturnsTrue()
    {
        ChatMessage message = new() { Role = "assistant", IsGenerating = true };

        message.Reasoning += "Let me think";

        Assert.IsTrue(message.IsWaitingForAnswer);
    }

    [TestMethod]
    public void IsWaitingForAnswer_FirstAnswerText_ReturnsFalseAndNotifies()
    {
        ChatMessage message = new() { Role = "assistant", IsGenerating = true };
        List<string?> changed = [];
        message.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        message.Content += "Hi";

        Assert.IsFalse(message.IsWaitingForAnswer);
        Assert.Contains(nameof(ChatMessage.IsWaitingForAnswer), changed);
    }

    [TestMethod]
    public void IsWaitingForAnswer_StoppedBeforeAnyText_ReturnsFalseAndNotifies()
    {
        ChatMessage message = new() { Role = "assistant", IsGenerating = true };
        List<string?> changed = [];
        message.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        message.IsGenerating = false;

        Assert.IsFalse(message.IsWaitingForAnswer);
        Assert.Contains(nameof(ChatMessage.IsWaitingForAnswer), changed);
    }
}
