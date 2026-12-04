using System.Diagnostics;
using MoE.ModelManager.Services;

namespace MoE.ModelManager.Tests;

[TestClass]
public sealed class SharedCudaRuntimeTests
{
    [TestMethod]
    public void AddToPath_PutsRuntimeFolderFirst()
    {
        ProcessStartInfo startInfo = new("server.exe");
        startInfo.Environment["PATH"] = @"C:\Other";

        SharedCudaRuntime.AddToPath(startInfo);

        string expected = SharedCudaRuntime.Directory + Path.PathSeparator + @"C:\Other";
        Assert.AreEqual(expected, startInfo.Environment["PATH"]);
    }

    [TestMethod]
    public void Directory_IsRuntimeFolderNextToApp()
    {
        Assert.AreEqual(Path.Combine(AppContext.BaseDirectory, "Runtime"), SharedCudaRuntime.Directory);
    }
}
