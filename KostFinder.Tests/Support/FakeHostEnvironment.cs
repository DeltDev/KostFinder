using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace KostFinder.Tests.Support;

internal sealed class FakeHostEnvironment : IHostEnvironment
{
    public FakeHostEnvironment(string contentRootPath)
    {
        ContentRootPath = contentRootPath;
    }

    public string EnvironmentName { get; set; } = Environments.Development;

    public string ApplicationName { get; set; } = "KostFinder.Tests";

    public string ContentRootPath { get; set; }

    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
}
