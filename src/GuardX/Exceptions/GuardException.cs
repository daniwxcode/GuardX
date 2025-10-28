using System;

namespace GuardX.Exceptions;

/// <summary>
/// Represents an exception thrown by GuardX validations.
/// Inherits from <see cref="ArgumentException"/> so it is compatible with standard argument validation expectations.
/// </summary>
public class GuardException : ArgumentException
{
 /// <summary>
 /// Initializes a new instance of the <see cref="GuardException"/> class.
 /// </summary>
 public GuardException() { }

 /// <summary>
 /// Initializes a new instance of the <see cref="GuardException"/> class with a specified error message.
 /// </summary>
 public GuardException(string? message) : base(message) { }

 /// <summary>
 /// Initializes a new instance of the <see cref="GuardException"/> class with a specified error message and the name of the parameter that causes this exception.
 /// </summary>
 public GuardException(string? message, string? paramName) : base(message, paramName) { }

 /// <summary>
 /// Initializes a new instance of the <see cref="GuardException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
 /// </summary>
 public GuardException(string? message, Exception? innerException) : base(message, innerException) { }
}
