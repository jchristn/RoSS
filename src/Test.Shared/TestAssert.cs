namespace RoSS.Test.Shared;

using System.Runtime.CompilerServices;

/// <summary>
/// Minimal, framework-agnostic assertion helpers used by Touchstone test descriptors.
/// Every failed assertion throws a <see cref="TestAssertException"/>, which Touchstone
/// (and every adapter) treats as a failed test case.
/// </summary>
public static class TestAssert
{
    /// <summary>
    /// Asserts that a condition is true.
    /// </summary>
    public static void True(bool condition, string? message = null, [CallerArgumentExpression(nameof(condition))] string? expr = null)
    {
        if (!condition)
        {
            throw new TestAssertException(message ?? $"Expected true but was false: {expr}");
        }
    }

    /// <summary>
    /// Asserts that a condition is false.
    /// </summary>
    public static void False(bool condition, string? message = null, [CallerArgumentExpression(nameof(condition))] string? expr = null)
    {
        if (condition)
        {
            throw new TestAssertException(message ?? $"Expected false but was true: {expr}");
        }
    }

    /// <summary>
    /// Asserts that two values are equal using the default equality comparer.
    /// </summary>
    public static void Equal<T>(T expected, T actual, string? message = null)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new TestAssertException(message ?? $"Expected '{Format(expected)}' but got '{Format(actual)}'.");
        }
    }

    /// <summary>
    /// Asserts that two values are not equal.
    /// </summary>
    public static void NotEqual<T>(T notExpected, T actual, string? message = null)
    {
        if (EqualityComparer<T>.Default.Equals(notExpected, actual))
        {
            throw new TestAssertException(message ?? $"Did not expect '{Format(actual)}' but got it.");
        }
    }

    /// <summary>
    /// Asserts that a reference is null.
    /// </summary>
    public static void Null(object? value, string? message = null)
    {
        if (value is not null)
        {
            throw new TestAssertException(message ?? $"Expected null but got '{Format(value)}'.");
        }
    }

    /// <summary>
    /// Asserts that a reference is not null and returns it non-null.
    /// </summary>
    public static T NotNull<T>(T? value, string? message = null) where T : class
    {
        if (value is null)
        {
            throw new TestAssertException(message ?? "Expected non-null but got null.");
        }

        return value;
    }

    /// <summary>
    /// Asserts that a nullable value type is not null and returns its value.
    /// </summary>
    public static T NotNull<T>(T? value, string? message = null) where T : struct
    {
        if (value is null)
        {
            throw new TestAssertException(message ?? "Expected non-null but got null.");
        }

        return value.Value;
    }

    /// <summary>
    /// Asserts that a collection is empty.
    /// </summary>
    public static void Empty<T>(IEnumerable<T> collection, string? message = null)
    {
        int count = collection.Count();
        if (count != 0)
        {
            throw new TestAssertException(message ?? $"Expected empty collection but it had {count} item(s).");
        }
    }

    /// <summary>
    /// Asserts that a collection has exactly the expected number of items.
    /// </summary>
    public static void Count<T>(int expected, IEnumerable<T> collection, string? message = null)
    {
        int count = collection.Count();
        if (count != expected)
        {
            throw new TestAssertException(message ?? $"Expected {expected} item(s) but collection had {count}.");
        }
    }

    /// <summary>
    /// Asserts that a collection contains an item matching a predicate.
    /// </summary>
    public static void Contains<T>(IEnumerable<T> collection, Func<T, bool> predicate, string? message = null)
    {
        if (!collection.Any(predicate))
        {
            throw new TestAssertException(message ?? "Expected collection to contain a matching item but it did not.");
        }
    }

    /// <summary>
    /// Asserts that a string contains a substring (ordinal, case-insensitive).
    /// </summary>
    public static void ContainsText(string haystack, string needle, string? message = null)
    {
        if (haystack is null || !haystack.Contains(needle, StringComparison.OrdinalIgnoreCase))
        {
            throw new TestAssertException(message ?? $"Expected text to contain '{needle}' but got '{haystack}'.");
        }
    }

    /// <summary>
    /// Asserts that the supplied delegate throws an exception assignable to <typeparamref name="TException"/>,
    /// and returns the thrown exception for further inspection.
    /// </summary>
    public static TException Throws<TException>(Action action, string? message = null) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException ex)
        {
            return ex;
        }
        catch (Exception ex)
        {
            throw new TestAssertException(message ?? $"Expected {typeof(TException).Name} but got {ex.GetType().Name}: {ex.Message}");
        }

        throw new TestAssertException(message ?? $"Expected {typeof(TException).Name} but no exception was thrown.");
    }

    /// <summary>
    /// Asserts that the supplied async delegate throws an exception assignable to <typeparamref name="TException"/>,
    /// and returns the thrown exception for further inspection.
    /// </summary>
    public static async Task<TException> ThrowsAsync<TException>(Func<Task> action, string? message = null) where TException : Exception
    {
        try
        {
            await action();
        }
        catch (TException ex)
        {
            return ex;
        }
        catch (Exception ex)
        {
            throw new TestAssertException(message ?? $"Expected {typeof(TException).Name} but got {ex.GetType().Name}: {ex.Message}");
        }

        throw new TestAssertException(message ?? $"Expected {typeof(TException).Name} but no exception was thrown.");
    }

    private static string Format(object? value) => value?.ToString() ?? "(null)";
}

/// <summary>
/// Exception raised by <see cref="TestAssert"/> when an assertion fails.
/// </summary>
public sealed class TestAssertException : Exception
{
    /// <summary>
    /// Initialize a new assertion failure with a message.
    /// </summary>
    public TestAssertException(string message) : base(message)
    {
    }
}
