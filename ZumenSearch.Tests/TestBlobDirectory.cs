namespace ZumenSearch.Tests;

internal sealed class TestBlobDirectory : IDisposable
{
    public string Id { get; } = $"test-{Guid.NewGuid():N}";
    public string Path { get; }

    public TestBlobDirectory()
    {
        Path = System.IO.Path.Combine(App.PropertyBlobDataFolder, Id);
        if (Directory.Exists(Path) || File.Exists(Path)) throw new IOException($"Test path already exists: {Path}");
    }

    public void Dispose()
    {
        if (Directory.Exists(Path)) Directory.Delete(Path, true);
    }
}
