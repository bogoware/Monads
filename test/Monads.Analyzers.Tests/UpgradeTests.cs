namespace Bogoware.Monads.Analyzers.Tests;

public class UpgradeTests
{
    [Fact]
    public async Task Project_of_version_11_compiles_after_the_automatic_fixes()
    {
        const string USINGS = "global using System; global using System.Collections.Generic; global using System.Linq; global using System.Threading.Tasks;";
        var files = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Version11"), "*.cs").Select(File.ReadAllText);
        var project = Code.Project(files.Prepend(USINGS));
        (await Code.Errors(project)).Should().NotBeEmpty();

        var upgraded = await Code.Fix(project);

        (await Code.Errors(upgraded)).Should().BeEmpty();
        (await Code.Diagnostics(upgraded)).Should().BeEmpty();
    }
}
