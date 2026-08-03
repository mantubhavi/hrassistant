using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.Departments.Create;
using Application.Features.Departments.Interfaces;
using Domain.Entities;
using Moq;

[TestFixture]
public class CreateDepartmentHandlerTests
{
    private Mock<IDepartmentRepository> _departmentRepository;
    private Mock<IValidator<CreateDepartmentCommand>> _validator;
    private CreateDepartmentHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _departmentRepository = new Mock<IDepartmentRepository>();
        _validator = new Mock<IValidator<CreateDepartmentCommand>>();

        _handler = new CreateDepartmentHandler(
            _departmentRepository.Object,
            _validator.Object);
    }

    [TestCase("OPS")]
    [TestCase("IT")]
    public async Task Handle_Should_Create_Department_With_Different_Codes(string code)
    {
        // Arrange
        var command = new CreateDepartmentCommand
        {
            Code = code,
            Name = "Department"
        };

        _validator
            .Setup(x => x.Validate(It.IsAny<CreateDepartmentCommand>()))
            .Returns(new List<ValidationError>());

        _departmentRepository
            .Setup(x => x.Create(
                It.IsAny<Department>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act 
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Data?.Code, Is.EqualTo(command.Code));

        _departmentRepository
            .Verify(x => x.DepartmentCodeExists(
                code.ToUpper(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _departmentRepository
            .Verify(x => x.Create(
                It.IsAny<Department>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [TestCase("DEV")]
    public async Task Handle_Create_Department_Name_Validation(string code)
    {
        // Arrange
        var command = new CreateDepartmentCommand
        {
            Code = code,
            Name = ""
        };

        _validator
            .Setup(x => x.Validate(It.IsAny<CreateDepartmentCommand>()))
            .Returns(new List<ValidationError>
            {
                new ValidationError
                {
                    Field = nameof(command.Name),
                    Message = "Department Name is required."
                }
            });

        _departmentRepository
            .Setup(x => x.Create(
                It.IsAny<Department>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act 
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Errors?.ToList(), Has.Count.EqualTo(1));
        Assert.That(result.Errors.ToArray()[0].Field, Is.EqualTo(nameof(command.Name)));

        _departmentRepository
            .Verify(x => x.DepartmentCodeExists(
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()),
        Times.Never);

        _departmentRepository
            .Verify(x => x.Create(
                It.IsAny<Department>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [TestCase("")]
    public async Task Handle_Create_Department_Code_validation(string code)
    {
        // Arrage
        var command = new CreateDepartmentCommand
        {
            Code = code,
            Name = "Department"
        };

        _validator
            .Setup(x => x.Validate(It.IsAny<CreateDepartmentCommand>()))
            .Returns(new List<ValidationError>
            {
                new ValidationError
                {
                    Field = nameof(command.Code),
                    Message = "Department Code is required."
                }
            });

        // Act 
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Errors?.ToList(), Has.Count.EqualTo(1));
        Assert.That(result.Errors.ToArray()[0].Field, Is.EqualTo(nameof(command.Code)));

        _departmentRepository
           .Verify(x => x.DepartmentCodeExists(
               It.IsAny<string>(),
               It.IsAny<CancellationToken>()),
            Times.Never);

        _departmentRepository
           .Verify(x => x.Create(
               It.IsAny<Department>(),
               It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [TestCase]
    public async Task Handle_Should_Return_Failure_When_Department_Code_Already_Exists()
    {
        // Arrange
        var command = DepartmentTestData.ValidCommand();

        _validator
         .Setup(x => x.Validate(It.IsAny<CreateDepartmentCommand>()))
         .Returns(new List<ValidationError>());

        _departmentRepository
            .Setup(x => x.DepartmentCodeExists(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Arrange
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Message,
            Is.EqualTo($"Department code {command.Code.ToUpper()} already exists"));

        _departmentRepository
            .Verify(x => x.DepartmentCodeExists(
                command.Code.ToUpper(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _departmentRepository
            .Verify(x => x.Create(
                It.IsAny<Department>(),
                It.IsAny<CancellationToken>()),
             Times.Never);
    }

    [TestCase]
    public async Task Handle_Should_Return_Success_When_Department_Code_Does_Not_Exist()
    {
        // Arrange
        var command = DepartmentTestData.ValidCommand();

        _validator
        .Setup(x => x.Validate(It.IsAny<CreateDepartmentCommand>()))
        .Returns(new List<ValidationError>());

        _departmentRepository
            .Setup(x => x.Create(
                It.IsAny<Department>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Data?.Code, Is.EqualTo(command.Code));

        _departmentRepository.Verify(
            x => x.Create(
                It.IsAny<Department>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}