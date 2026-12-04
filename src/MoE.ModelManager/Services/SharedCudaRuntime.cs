using System.Diagnostics;

namespace MoE.ModelManager.Services;

/// <summary>
/// Points native runtimes at the one bundled copy of the CUDA runtime DLLs.
/// </summary>
/// <remarks>
/// The CUDA 12.4 runtime (cudart, cuBLAS, cuBLASLt) is about 575 MB. Only the default <c>Runtime</c> folder
/// ships it; <c>RuntimeNext</c> and <c>ImageRuntime</c> load it from there, which keeps the MSIX under
/// GitHub's 2 GiB release-asset limit.
/// </remarks>
internal static class SharedCudaRuntime
{
    /// <summary>
    /// Gets the folder that holds the shared CUDA runtime DLLs.
    /// </summary>
    internal static string Directory => Path.Combine(AppContext.BaseDirectory, "Runtime");

    /// <summary>
    /// Puts the shared CUDA runtime folder first on the child process's <c>PATH</c>.
    /// </summary>
    /// <param name="startInfo">The start information of the runtime process.</param>
    internal static void AddToPath(ProcessStartInfo startInfo)
    {
        ArgumentNullException.ThrowIfNull(startInfo);
        string? path = startInfo.Environment.TryGetValue("PATH", out string? current)
            ? current
            : Environment.GetEnvironmentVariable("PATH");
        startInfo.Environment["PATH"] = string.IsNullOrEmpty(path)
            ? Directory
            : Directory + Path.PathSeparator + path;
    }
}
