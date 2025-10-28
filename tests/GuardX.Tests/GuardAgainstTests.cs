using System;
using System.Collections.Generic;
using GuardX;
using GuardX.Extensions;
using FluentAssertions;
using Xunit;

namespace GuardX.Tests;

public class GuardAgainstTests
{
 [Fact]
 public void Null_Reference_Throws()
 {
 string? s = null;
 Action act = () => Guard.Against.Null(s, nameof(s));
 act.Should().Throw<ArgumentNullException>();
 }

 [Fact]
 public void Null_ValueType_Throws()
 {
 int? i = null;
 Action act = () => Guard.Against.Null(i, nameof(i));
 act.Should().Throw<ArgumentNullException>();
 }

 [Fact]
 public void NullOrEmpty_String_Throws_When_Empty()
 {
 var s = string.Empty;
 Action act = () => Guard.Against.NullOrEmpty(s, nameof(s));
 act.Should().Throw<ArgumentException>();
 }

 [Fact]
 public void NullOrEmpty_Collection_Throws_When_Empty()
 {
 var list = new List<int>();
 Action act = () => Guard.Against.NullOrEmpty(list, nameof(list));
 act.Should().Throw<ArgumentException>();
 }

 [Theory]
 [InlineData(-1)]
 [InlineData(-10)]
 public void Negative_Int_Throws(int value)
 {
 Action act = () => Guard.Against.Negative(value, nameof(value));
 act.Should().Throw<ArgumentOutOfRangeException>();
 }

 [Fact]
 public void Zero_Int_Throws()
 {
 Action act = () => Guard.Against.Zero(0, "p");
 act.Should().Throw<ArgumentOutOfRangeException>();
 }

 [Fact]
 public void OutOfRange_Throws()
 {
 Action act = () => Guard.Against.OutOfRange(11,1,10, "p");
 act.Should().Throw<ArgumentOutOfRangeException>();
 }

 [Theory]
 [InlineData("not-an-email")]
 [InlineData("missing-at.domain.com")]
 public void InvalidEmail_Throws(string email)
 {
 Action act = () => Guard.Against.InvalidEmail(email, nameof(email));
 act.Should().Throw<ArgumentException>();
 }

 [Fact]
 public void Chain_Multiple_Validations()
 {
 var name = "john";
 var age =18;
 var email = "john@site.com";

 var against = Guard.Against
 .NullOrWhiteSpace(name, nameof(name))
 .OutOfRange(age,18,65, nameof(age))
 .InvalidEmail(email, nameof(email));

 // Assert chaining returns context
 against.GetType().Name.Should().Be(nameof(Guard.AgainstClause));
 }

 [Fact]
 public void Custom_Extension_Fails_When_Predicate_IsFalse()
 {
 int v =5;
 Action act = () => Guard.Against.Custom(() => v >10, nameof(v), "v must be >10");
 act.Should().Throw<ArgumentException>().WithMessage("*v must be >10*");
 }
}
