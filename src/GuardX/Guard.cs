using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Mail;

namespace GuardX;

/// <summary>
/// Entry point for fluent guard clauses.
/// Usage: <c>Guard.Against.Null(foo, nameof(foo)).NullOrEmpty(bar, nameof(bar))</c>
/// </summary>
public static class Guard
{
 /// <summary>
 /// Returns a fluent guard context to chain validations.
 /// </summary>
 public static AgainstClause Against => new();

 /// <summary>
 /// Fluent guard context allowing chained validations.
 /// </summary>
 public readonly record struct AgainstClause
 {
 /// <summary>
 /// Ensures the provided reference <paramref name="value"/> is not null.
 /// Throws <see cref="ArgumentNullException"/> when null.
 /// </summary>
 /// <typeparam name="T">Reference type.</typeparam>
 /// <param name="value">The value to validate.</param>
 /// <param name="paramName">Parameter name.</param>
 /// <exception cref="ArgumentNullException">Thrown when value is null.</exception>
 public AgainstClause Null<T>([NotNull] T? value, string paramName)
 where T : class
 {
 if (value is null)
 throw new ArgumentNullException(paramName, "Value cannot be null.");
 return this;
 }

 /// <summary>
 /// Ensures the provided nullable struct <paramref name="value"/> has a value.
 /// Throws <see cref="ArgumentNullException"/> when null.
 /// </summary>
 /// <typeparam name="T">Value type.</typeparam>
 /// <param name="value">Nullable value to validate.</param>
 /// <param name="paramName">Parameter name.</param>
 /// <exception cref="ArgumentNullException">Thrown when value is null.</exception>
 public AgainstClause Null<T>(T? value, string paramName)
 where T : struct
 {
 if (value is null)
 throw new ArgumentNullException(paramName, "Value cannot be null.");
 return this;
 }

 /// <summary>
 /// Ensures the provided sequence is neither null nor empty.
 /// Throws <see cref="ArgumentNullException"/> for null and <see cref="ArgumentException"/> for empty.
 /// </summary>
 /// <typeparam name="T">Element type.</typeparam>
 /// <param name="value">Collection to validate.</param>
 /// <param name="paramName">Parameter name.</param>
 public AgainstClause NullOrEmpty<T>(ICollection<T>? value, string paramName)
 {
 if (value is null)
 throw new ArgumentNullException(paramName, "Collection cannot be null.");
 if (value.Count ==0)
 throw new ArgumentException("Collection cannot be empty.", paramName);
 return this;
 }

 /// <summary>
 /// Ensures the provided string is neither null nor empty.
 /// Throws <see cref="ArgumentNullException"/> for null and <see cref="ArgumentException"/> for empty.
 /// </summary>
 /// <param name="value">String to validate.</param>
 /// <param name="paramName">Parameter name.</param>
 public AgainstClause NullOrEmpty(string? value, string paramName)
 {
 if (value is null)
 throw new ArgumentNullException(paramName, "String cannot be null.");
 if (value.Length ==0)
 throw new ArgumentException("String cannot be empty.", paramName);
 return this;
 }

 /// <summary>
 /// Ensures the provided string is neither null nor consists only of white-space characters.
 /// Throws <see cref="ArgumentNullException"/> for null and <see cref="ArgumentException"/> for whitespace.
 /// </summary>
 public AgainstClause NullOrWhiteSpace(string? value, string paramName)
 {
 if (value is null)
 throw new ArgumentNullException(paramName, "String cannot be null.");
 if (string.IsNullOrWhiteSpace(value))
 throw new ArgumentException("String cannot be empty or whitespace.", paramName);
 return this;
 }

 /// <summary>
 /// Ensures the provided numeric <paramref name="value"/> is not negative.
 /// Throws <see cref="ArgumentOutOfRangeException"/> when negative.
 /// </summary>
 public AgainstClause Negative(int value, string paramName)
 {
 if (value <0)
 throw new ArgumentOutOfRangeException(paramName, value, "Value cannot be negative.");
 return this;
 }

 /// <inheritdoc cref="Negative(int,string)" />
 public AgainstClause Negative(long value, string paramName)
 {
 if (value <0)
 throw new ArgumentOutOfRangeException(paramName, value, "Value cannot be negative.");
 return this;
 }

 /// <inheritdoc cref="Negative(int,string)" />
 public AgainstClause Negative(double value, string paramName)
 {
 if (value <0)
 throw new ArgumentOutOfRangeException(paramName, value, "Value cannot be negative.");
 return this;
 }

 /// <summary>
 /// Ensures the provided numeric <paramref name="value"/> is not zero.
 /// Throws <see cref="ArgumentOutOfRangeException"/> when zero.
 /// </summary>
 public AgainstClause Zero(int value, string paramName)
 {
 if (value ==0)
 throw new ArgumentOutOfRangeException(paramName, value, "Value cannot be zero.");
 return this;
 }

 /// <inheritdoc cref="Zero(int,string)" />
 public AgainstClause Zero(long value, string paramName)
 {
 if (value ==0)
 throw new ArgumentOutOfRangeException(paramName, value, "Value cannot be zero.");
 return this;
 }

 /// <inheritdoc cref="Zero(int,string)" />
 public AgainstClause Zero(double value, string paramName)
 {
 if (Math.Abs(value) ==0)
 throw new ArgumentOutOfRangeException(paramName, value, "Value cannot be zero.");
 return this;
 }

 /// <summary>
 /// Ensures the provided numeric <paramref name="value"/> is within the inclusive <paramref name="min"/> and <paramref name="max"/> range.
 /// Throws <see cref="ArgumentOutOfRangeException"/> if out of range.
 /// </summary>
 public AgainstClause OutOfRange<T>(T value, T min, T max, string paramName)
 where T : IComparable<T>
 {
 if (min.CompareTo(max) >0)
 throw new ArgumentException("Min must be less than or equal to Max.", nameof(min));
 if (value.CompareTo(min) <0 || value.CompareTo(max) >0)
 throw new ArgumentOutOfRangeException(paramName, value, $"Value must be in range [{min}, {max}].");
 return this;
 }

 /// <summary>
 /// Ensures the provided <paramref name="email"/> is a valid email address.
 /// Throws <see cref="ArgumentException"/> when invalid.
 /// </summary>
 public AgainstClause InvalidEmail(string? email, string paramName)
 {
 if (email is null)
 throw new ArgumentNullException(paramName, "Email cannot be null.");
 try
 {
 _ = new MailAddress(email);
 }
 catch (Exception)
 {
 throw new ArgumentException("Email format is invalid.", paramName);
 }
 return this;
 }
 }
}
