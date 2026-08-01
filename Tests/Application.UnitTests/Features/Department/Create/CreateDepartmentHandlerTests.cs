using Application.Common.Interfaces.Repositories;
using Application.Features.Departments.Create;
using Domain.Entities;
using Moq;

[TestFixture]
public class CreateDepartmentHandlerTests
{
    private Mock<IDepartmentRepository> _departmentRepository;
    private CreateDepartmentHandler _handler;

    [SetUp]
    public void SetUp()
    {
        _departmentRepository = new Mock<IDepartmentRepository>();
        _handler = new CreateDepartmentHandler(_departmentRepository.Object);
    }

    [TestCase]
    public async Task Handle_Should_Create_Department()
    {
        // Arrange
        var command = DepartmentTestData.ValidCommand();

        var department = new Department(
               command.Code,
               command.Name
           );

        _departmentRepository.Setup(x => x.Create(It.IsAny<Department>()))
            .ReturnsAsync(department);

        // Act
        var result = await _handler.Handle(command);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Code, Is.EqualTo("HR"));
        Assert.That(result.Name, Is.EqualTo("Human Rights"));

        _departmentRepository.Verify(x => x.Create(It.IsAny<Department>()), Times.Once);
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

        // Act
        var department = new Department(command.Code, command.Name);

        _departmentRepository
            .Setup(x => x.Create(It.IsAny<Department>()))
            .ReturnsAsync(department);

        var result = await _handler.Handle(command);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Code, Is.EqualTo(code));
    }
}