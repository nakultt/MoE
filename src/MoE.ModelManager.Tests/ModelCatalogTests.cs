using MoE.ModelManager.Models;
using MoE.ModelManager.Services;

namespace MoE.ModelManager.Tests;

[TestClass]
public sealed class ModelCatalogTests
{
    [TestMethod]
    public async Task LoadAsync_ShippedCatalog_HasUniqueUsableEntries()
    {
        IReadOnlyList<ModelDefinition> models = await new ModelCatalogService().LoadAsync(CancellationToken.None);

        Assert.AreEqual(models.Count, models.Select(model => model.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        foreach (ModelDefinition model in models)
        {
            Assert.AreEqual(model.Id.ToLowerInvariant(), model.Id);
            Assert.AreEqual(".gguf", Path.GetExtension(model.ModelPath), model.Id);
            Assert.IsGreaterThanOrEqualTo(8192, model.ContextSize, model.Id);
            Assert.IsGreaterThan(0, model.MeasuredTokensPerSecond, model.Id);
            CollectionAssert.Contains(new[] { "f16", "q8_0", "q4_0" }, model.CacheType, model.Id);
        }
    }

    [TestMethod]
    public async Task LoadAsync_ShippedCatalog_KeepsGemmaAsTheDefaultModel()
    {
        IReadOnlyList<ModelDefinition> models = await new ModelCatalogService().LoadAsync(CancellationToken.None);

        Assert.AreEqual("gemma-4-26b-a4b", models[0].Id);
    }

    [DataRow("lfm2.5-8b-a1b", false)]
    [DataRow("qwen3.5-9b", true)]
    [DataRow("qwen3.5-4b", true)]
    [DataRow("nemotron-3-nano-4b", false)]
    [DataRow("qwen3-4b", false)]
    [DataRow("qwen3-vl-4b", false)]
    [TestMethod]
    public async Task LoadAsync_SmallModels_RunFullyOnTheGpu(string id, bool hasVision)
    {
        IReadOnlyList<ModelDefinition> models = await new ModelCatalogService().LoadAsync(CancellationToken.None);

        ModelDefinition model = models.Single(candidate => candidate.Id == id);

        Assert.AreEqual(0, model.CpuMoeLayers);
        Assert.AreEqual(hasVision, model.HasVision);
    }
}
