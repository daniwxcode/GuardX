using System;

namespace GuardX.Extensions;

/// <summary>
/// Extension methods for adding custom guard clauses to the fluent API.
/// Example:
/// <code>
/// Guard.Against.Custom(() => condition, nameof(param), "message");
/// </code>
/// </summary>
public static class GuardExtensions
{
 /// <summary>
 /// Adds a custom predicate-based validation to the chain.
 /// </summary>
 /// <param name="against">The current guard context.</param>
 /// <param name="predicate">Predicate that should evaluate to true when the value is valid.</param>
 /// <param name="paramName">Parameter name.</param>
 /// <param name="message">Message to use when predicate evaluates to false.</param>
 /// <param name="exceptionFactory">Optional factory for a custom exception.</param>
 /// <returns>The same guard context instance for chaining.</returns>
 public static Guard.AgainstClause Custom(
 this Guard.AgainstClause against,
 Func<bool> predicate,
 string paramName,
 string message,
 Func<Exception>? exceptionFactory = null)
 {
 if (predicate is null) throw new ArgumentNullException(nameof(predicate));
 if (!predicate())
 {
 throw exceptionFactory?.Invoke() ?? new ArgumentException(message, paramName);
 }
 return against;
 }
}
