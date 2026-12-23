using Phydelta.Ph4Blazor.Styling;

namespace Phydelta.Ph4Blazor.Tests.Styling;

public class CssBuilderTests
{
    [Fact]
    public void Build_WithoutClasses_ReturnsNull()
    {
        Assert.Null(new CssBuilder().Build());
        Assert.Null(new CssBuilder("  ").AddClass((string?)null).AddClass("").Build());
        Assert.Equal(string.Empty, new CssBuilder().ToString());
    }

    [Fact]
    public void AddClass_WithConditions_AddsOnlyMatching()
    {
        var clases = new CssBuilder("btn")
            .AddClass("btn-primary")
            .AddClass("active", when: true)
            .AddClass("disabled", when: false)
            .Build();

        Assert.Equal("btn btn-primary active", clases);
    }

    [Fact]
    public void AddClass_WithSeveralAndRepeatedClasses_SplitsAndKeepsOrder()
    {
        var clases = new CssBuilder("btn  btn-primary")
            .AddClass(" mt-2 btn ")
            .AddClass("btn-primary mt-2 shadow")
            .Build();

        Assert.Equal("btn btn-primary mt-2 shadow", clases);
    }

    [Fact]
    public void AddClass_WithFunctionAndFalseCondition_DoesNotEvaluateFunction()
    {
        var evaluada = false;

        var clases = new CssBuilder("a").AddClass(() => { evaluada = true; return "b"; }, when: false).Build();

        Assert.Equal("a", clases);
        Assert.False(evaluada);
        Assert.Equal("a b", new CssBuilder("a").AddClass(() => "b").Build());
    }

    [Fact]
    public void AddClass_WithOtherBuilder_AddsItsClasses()
    {
        var otro = new CssBuilder("c d");

        Assert.Equal("a c d", new CssBuilder("a").AddClass(otro).AddClass((CssBuilder?)null).ToString());
    }

    [Fact]
    public void AddClass_DifferentCase_TreatsThemAsDistinctClasses()
    {
        Assert.Equal("Btn btn", new CssBuilder("Btn").AddClass("btn").Build());
    }
}
