using ErrorOr;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using NSubstitute;
using InnoShop.UserManagement.Application.Authentication.Commands.ForgotPassword;
using InnoShop.UserManagement.Application.Common.Behaviours;
using InnoShop.UserManagement.TestCommon.UserAggregate;


namespace InnoShop.UserManagement.Application.UnitTests.Common.Behaviours;

public class ValidationBehaviorTests
{
    private readonly ValidationBehavior<ForgotPasswordCommand, ErrorOr<Success>> _validationBehavior;
    private readonly IValidator<ForgotPasswordCommand> _mockValidator;
    private readonly RequestHandlerDelegate<ErrorOr<Success>> _mockNextBehavior;

    public ValidationBehaviorTests()
    {
        _mockValidator = Substitute.For<IValidator<ForgotPasswordCommand>>();
        _mockNextBehavior = Substitute.For<RequestHandlerDelegate<ErrorOr<Success>>>();
        _validationBehavior = new ValidationBehavior<ForgotPasswordCommand, ErrorOr<Success>>(_mockValidator);
    }

    [Fact]
    public async Task InvokeBehavior_WhenValidatorResultIsValid_ShouldInvokeNextBehavior()
    {
        // Arrange
        var command = UserCommandFactory.CreateForgotPasswordCommand();

        _mockValidator
            .ValidateAsync(command, Arg.Any<CancellationToken>())
            .Returns(new ValidationResult());

        _mockNextBehavior.Invoke().Returns(Result.Success);

        // Act
        var result = await _validationBehavior.Handle(command, _mockNextBehavior, default);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Should().BeEquivalentTo(Result.Success);
    }

    [Fact]
    public async Task InvokeBehavior_WhenValidatorResultIsNotValid_ShouldReturnListOfErrors()
    {
        // Arrange
        var command = UserCommandFactory.CreateForgotPasswordCommand();
        List<ValidationFailure> validationFailures = [new(propertyName: "бяка", errorMessage: "бяка случилась")];

        _mockValidator
            .ValidateAsync(command, Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(validationFailures));

        // Act
        var result = await _validationBehavior.Handle(command, _mockNextBehavior, default);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("бяка");
        result.FirstError.Description.Should().Be("бяка случилась");
    }
    [Fact]
    public async Task InvokeBehavior_WhenValidatorIsNull_ShouldInvokeNextBehavior()
    {
        // Arrange
        var behaviorWithoutValidator = new ValidationBehavior<ForgotPasswordCommand, ErrorOr<Success>>(validator: null);

        var command = UserCommandFactory.CreateForgotPasswordCommand();

        _mockNextBehavior.Invoke().Returns(Result.Success);

        // Act
        var result = await behaviorWithoutValidator.Handle(command, _mockNextBehavior, default);

        // Assert
        result.IsError.Should().BeFalse();
        await _mockNextBehavior.Received(1).Invoke();
    }
}
