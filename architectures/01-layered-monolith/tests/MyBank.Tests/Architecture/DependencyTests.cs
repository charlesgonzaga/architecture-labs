using System.Reflection;
using MyBank.Core.Ledger;
using MyBank.Domain;

namespace MyBank.Tests.Architecture;

/// <summary>As camadas do monólito: Api e Worker → Core → Domain, nunca o contrário.</summary>
public sealed class DependencyTests
{
    [Fact]
    public void Dominio_nao_depende_de_nenhum_outro_projeto_nem_pacote()
    {
        Assert.All(References(typeof(LedgerRules).Assembly), name => Assert.StartsWith("System", name, StringComparison.Ordinal));
    }

    [Fact]
    public void Core_nao_conhece_a_API_nem_o_HTTP()
    {
        var references = References(typeof(LedgerService).Assembly);

        Assert.DoesNotContain("MyBank.Api", references);
        Assert.DoesNotContain("MyBank.Worker", references);
        Assert.DoesNotContain(references, name => name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal));
    }

    private static List<string> References(Assembly assembly) => [.. assembly.GetReferencedAssemblies().Select(a => a.Name!)];
}
