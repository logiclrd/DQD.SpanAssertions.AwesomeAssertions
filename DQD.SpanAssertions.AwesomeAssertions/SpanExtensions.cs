using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using AwesomeAssertions.Execution;

namespace AwesomeAssertions;

public static class SpanExtensions
{
    public static void ShouldBe<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
    {
        string expected;
        string actual;

        if (subject.IsEmpty)
        {
            expected = "an empty span";
            actual = "a non-empty span";
        }
        else
        {
            expected = "the specified span";
            actual = expectation.IsEmpty ? "an empty span" : "a different span";
        }

        string failureMessage =
            $"Expected {{context:span}} to be {expected}{{reason}}, but found {actual}";

        AssertionChain.GetOrCreate()
            .ForCondition(subject == expectation)
            .BecauseOf(because, becauseArgs)
            .FailWith(failureMessage);
    }

    public static void ShouldNotBe<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
    {
        string expected = expectation.IsEmpty ? "an empty span" : "the specified span";

        string failureMessage =
            $"Expected {{context:span}} to not be {expected}{{reason}}, but found the same span";

        AssertionChain.GetOrCreate()
            .ForCondition(subject != expectation)
            .BecauseOf(because, becauseArgs)
            .FailWith(failureMessage);
    }

    public static void ShouldMatch<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where T : IEquatable<T>
    {
        AssertionChain.GetOrCreate()
            .ForCondition(subject.SequenceEqual(expectation))
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected content of {context:span} to match the specified span{reason}, but found different content");
    }

    public static void ShouldNotMatch<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where T : IEquatable<T>
    {
        AssertionChain.GetOrCreate()
            .ForCondition(!subject.SequenceEqual(expectation))
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected content of {context:span} to differ from the specified span{reason}, but found identical content");
    }

    public static void ShouldStartWith<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where T : IEquatable<T>
    {
        AssertionChain.GetOrCreate()
            .ForCondition(subject.StartsWith(expectation))
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected content of {context:span} to start with the specified span{reason}, but it did not");
    }

    public static void ShouldNotStartWith<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where T : IEquatable<T>
    {
        AssertionChain.GetOrCreate()
            .ForCondition(!subject.StartsWith(expectation))
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected content of {context:span} to not start with the specified span{reason}, but it did");
    }

    public static void ShouldEndWith<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where T : IEquatable<T>
    {
        AssertionChain.GetOrCreate()
            .ForCondition(subject.EndsWith(expectation))
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected content of {context:span} to end with the specified span{reason}, but it did not");
    }

    public static void ShouldNotEndWith<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where T : IEquatable<T>
    {
        AssertionChain.GetOrCreate()
            .ForCondition(!subject.EndsWith(expectation))
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected content of {context:span} to not end with the specified span{reason}, but it did");
    }

    public static void ShouldContain<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where T : IEquatable<T>
    {
        AssertionChain.GetOrCreate()
            .ForCondition(subject.IndexOf(expectation) >= 0)
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected content of {context:span} to contain the specified span{reason}, but it did not");
    }

    public static void ShouldNotContain<T>(this ReadOnlySpan<T> subject, ReadOnlySpan<T> expectation,
        [StringSyntax("CompositeFormat")] string because = "", params object[] becauseArgs)
        where T : IEquatable<T>
    {
        AssertionChain.GetOrCreate()
            .ForCondition(subject.IndexOf(expectation) < 0)
            .BecauseOf(because, becauseArgs)
            .FailWith("Expected content of {context:span} to not contain with the specified span{reason}, but it did");
    }
}
