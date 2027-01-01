using FluentAssertions;
using FxKit.Testing.FluentAssertions;

namespace FxKit.Tests.UnitTests.Assertions;

/// <summary>
///     When the value is a string, a call like <c>BeOk("text")</c> matches both the overload with
///     <c>expected</c> and the one with only <c>because</c>. It has to pick the one with <c>expected</c>.
/// </summary>
public class StringValueAssertionTests
{
    [Test]
    public void Result_BeOk_ComparesTheText()
    {
        var result = Result<string, int>.Ok("actual");

        result.Should().BeOk("actual");
        result.Should().BeOk(because: "the text isn't compared");
        result.Invoking(r => r.Should().BeOk("other")).Should().Throw<AssertionException>();
    }

    [Test]
    public void Result_BeErr_ComparesTheText()
    {
        var result = Result<int, string>.Err("actual");

        result.Should().BeErr("actual");
        result.Should().BeErr(because: "the text isn't compared");
        result.Invoking(r => r.Should().BeErr("other")).Should().Throw<AssertionException>();
    }

    [Test]
    public void Option_BeSome_ComparesTheText()
    {
        var option = Option<string>.Some("actual");

        option.Should().BeSome("actual");
        option.Should().BeSome(because: "the text isn't compared");
        option.Invoking(o => o.Should().BeSome("other")).Should().Throw<AssertionException>();
    }

    [Test]
    public void Validation_BeValid_ComparesTheText()
    {
        var validation = Validation<string, int>.Valid("actual");

        validation.Should().BeValid("actual");
        validation.Should().BeValid(because: "the text isn't compared");
        validation.Invoking(v => v.Should().BeValid("other")).Should().Throw<AssertionException>();
    }

    [Test]
    public async Task TaskOfResult_BeOk_ComparesTheText()
    {
        var result = Task.FromResult(Result<string, int>.Ok("actual"));

        await result.Should().BeOk("actual");
        await result.Should().BeOk(because: "the text isn't compared");
        await result.Awaiting(r => r.Should().BeOk("other")).Should().ThrowAsync<AssertionException>();
    }

    [Test]
    public async Task TaskOfResult_BeErr_ComparesTheText()
    {
        var result = Task.FromResult(Result<int, string>.Err("actual"));

        await result.Should().BeErr("actual");
        await result.Should().BeErr(because: "the text isn't compared");
        await result.Awaiting(r => r.Should().BeErr("other")).Should().ThrowAsync<AssertionException>();
    }

    [Test]
    public async Task TaskOfOption_BeSome_ComparesTheText()
    {
        var option = Task.FromResult(Option<string>.Some("actual"));

        await option.Should().BeSome("actual");
        await option.Should().BeSome(because: "the text isn't compared");
        await option.Awaiting(o => o.Should().BeSome("other")).Should().ThrowAsync<AssertionException>();
    }
}
