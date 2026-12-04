using MoE.ModelManager.Services;

namespace MoE.ModelManager.Models;

/// <summary>
/// Describes one local GGUF model and its measured llama.cpp configuration.
/// </summary>
public sealed class ModelDefinition
{
    /// <summary>
    /// Gets the stable OpenAI API model identifier.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the model name shown in the user interface.
    /// </summary>
    public required string DisplayName { get; init; }

    /// <summary>
    /// Gets the short model description.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// Gets the absolute target GGUF path.
    /// </summary>
    public required string ModelPath { get; init; }

    /// <summary>
    /// Gets the optional multimodal projector used for image understanding.
    /// </summary>
    public string? VisionProjectorPath { get; init; }

    /// <summary>
    /// Gets the fixed image-token budget for dynamic-resolution vision models.
    /// </summary>
    public int VisionImageTokens { get; init; }

    /// <summary>
    /// Gets a value indicating whether the multimodal projector accepts audio input.
    /// </summary>
    public bool SupportsAudio { get; init; }

    /// <summary>
    /// Gets a value indicating whether the multimodal projector accepts video input.
    /// </summary>
    public bool SupportsVideo { get; init; }

    /// <summary>
    /// Gets a value indicating whether the chat template supports reasoning mode selection.
    /// </summary>
    public bool SupportsReasoning { get; init; }

    /// <summary>
    /// Gets the configured context size.
    /// </summary>
    public int ContextSize { get; init; }

    /// <summary>
    /// Gets the number of expert layers kept on the CPU.
    /// </summary>
    public int CpuMoeLayers { get; init; }

    /// <summary>
    /// Gets the KV cache quantization type passed to llama.cpp.
    /// </summary>
    public required string CacheType { get; init; }

    /// <summary>
    /// Gets the number of CPU inference threads.
    /// </summary>
    public int Threads { get; init; }

    /// <summary>
    /// Gets the optional MTP draft model path.
    /// </summary>
    public string? DraftModelPath { get; init; }

    /// <summary>
    /// Gets the llama.cpp speculative decoding type used with <see cref="DraftModelPath"/>, such as draft-mtp or draft-dspark.
    /// </summary>
    public string DraftType { get; init; } = "draft-mtp";

    /// <summary>
    /// Gets the maximum MTP draft length.
    /// </summary>
    public int DraftTokens { get; init; }

    /// <summary>
    /// Gets the measured sustained generation speed.
    /// </summary>
    public double MeasuredTokensPerSecond { get; init; }

    /// <summary>
    /// Gets optional llama-server arguments appended after the generated ones, for model-specific flags.
    /// </summary>
    public IReadOnlyList<string> ExtraArguments { get; init; } = [];

    /// <summary>
    /// Gets the <c>reasoning_effort</c> sent with a non-thinking request, for templates that read
    /// the effort instead of <c>enable_thinking</c> (Inkling 2: <c>none</c>). <see langword="null"/>
    /// sends no effort, because some templates reject unknown values (Qwen4 accepts only
    /// <c>xhigh</c>, <c>high</c>, <c>low</c> and <c>off</c>, and rejects <c>off</c> with thinking on).
    /// </summary>
    public string? ThinkingOffReasoningEffort { get; init; }

    /// <summary>
    /// Gets which bundled llama.cpp build runs the model: <c>default</c> (the <c>Runtime</c> folder) or
    /// <c>next</c> (the <c>RuntimeNext</c> folder, a newer build for models the default one cannot run).
    /// </summary>
    public string Runtime { get; init; } = "default";

    /// <summary>
    /// Gets whether the model runs on the newer <c>RuntimeNext</c> build.
    /// </summary>
    public bool UsesNextRuntime => string.Equals(Runtime, "next", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Gets a value indicating whether MTP speculative decoding is configured.
    /// </summary>
    public bool HasDraftModel => !string.IsNullOrWhiteSpace(DraftModelPath) && DraftTokens > 0;

    /// <summary>
    /// Gets a value indicating whether this model accepts image input.
    /// </summary>
    public bool HasVision => !string.IsNullOrWhiteSpace(VisionProjectorPath);

    /// <summary>
    /// Gets a value indicating whether this model accepts any media attachment.
    /// </summary>
    public bool HasMultimodalInput => HasVision || SupportsAudio || SupportsVideo;

    /// <summary>
    /// Gets the packaged publisher logo shown beside the model.
    /// </summary>
    public Uri LogoUri => ModelBrandCatalog.GetLogo(Id);

    /// <summary>
    /// Gets the model publisher name, or an empty string when unknown.
    /// </summary>
    public string Publisher => ModelBrandCatalog.GetPublisher(Id);
}
