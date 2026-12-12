using FluentAssertions;
using NexDesk.Domain.Common;

namespace NexDesk.UnitTests.Domain.Common;

public class ResultTests
{
    [Fact]
    public void Success_Should_ReturnSuccessResult_WithCorrectValue()
    {
        // Arrange
        var expectedValue = 42;

        // Act
        var result = Result<int>.Success(expectedValue);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Value.Should().Be(expectedValue);
        result.Error.Should().Be(Error.None);
    }

    [Fact]
    public void Failure_Should_ReturnFailureResult_WithCorrectError()
    {
        // Arrange
        var expectedError = new Error("Test.Error", "Test description");

        // Act
        var result = Result.Failure<int>(expectedError);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(expectedError);
    }

    [Fact]
    public void Value_WhenFailure_Should_ThrowInvalidOperationException()
    {
        // Arrange
        var result = Result.Failure<int>(new Error("Test.Error", "Test description"));

        // Act
        var act = () => result.Value;

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("The value of a failure result can not be accessed.");
    }
}
