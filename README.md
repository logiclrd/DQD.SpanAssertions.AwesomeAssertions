DQD.SpanAssertions.AwesomeAssertions
====================================

This library adds a handful of assertions for `Span<T>` values that are "in the spirit of" AwesomeAssertions. The standard fluent model cannot be directly used because there's no way to stash a `Span<T>` in the intermediate object returned by `.Should()`.

With this library, you can perform the following assertions:

* `span1.ShouldBe(span2)`: Tests that `span1` and `span2` point at the same underlying memory.
* `span1.ShouldNotBe(span2)`
* `span1.ShouldMatch(span2)`: Tests that the elements in `span1` match the elements in `span2`, as tested by the `Equals` operator. Uses the `ReadOnlySpan<T>.SequenceEqual(ReadOnlySpan<T>)` extension method.
* `span1.ShouldNotMatch(span2)`
* `span1.ShouldStartWith(span2)`: Tests that the elements in `span1` start with the same elements in `span2`. `span1` may be longer than `span2`. Uses the `ReadOnlySpan<T>.StartsWith(ReadOnlySpan<T>)` extension method.
* `span1.ShouldNotStartWith(span2)`
* `span1.ShouldEndWith(span2)`: Tests that the elements in `span1` start with the same elements in `span2`. `span1` may be longer than `span2`. Uses the `ReadOnlySpan<T>.EndsWith(ReadOnlySpan<T>)` extension method.
* `span1.ShouldNotEndWith(span2)`
* `span1.ShouldContain(span2)`: Tests that the elements in `span1` start with the same elements in `span2`. `span1` may be longer than `span2`. Uses the `ReadOnlySpan<T>.IndexOf(ReadOnlySpan<T>)` extension method.
* `span1.ShouldNotContain(span2)`

As of this writing, AwesomeAssertions is considering accepting a change that makes `Span<T>` assertions work in a different way: All spans are converted (by copying) to arrays, and then the assertions are done on the arrays.
