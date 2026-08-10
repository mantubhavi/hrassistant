using Application.Features.Departments.Get;
using Application.Features.Departments.Interfaces;
using Domain.Entities;
using Moq;

[TestFixture]
public class GetAllDepartmentTest
{
    private Mock<IDepartmentRepository> _departmentRepository;
    private GetAllDepartmentHandler _getAllDepartmentHandler;

    [SetUp]
    public void Setup()
    {
        _departmentRepository = new Mock<IDepartmentRepository>();
        _getAllDepartmentHandler = new GetAllDepartmentHandler(_departmentRepository.Object);
    }

    [Test]
    public async Task GetAllDepartments_Should_Return_Success_When_Departments_Exist()
    {
        // Arrange
        var departments = new List<Department>
        {
            new Department("IT", "Information Technology"),
            new Department("HR", "Human Resources")
        };

        _departmentRepository
            .Setup(x => x.GetAllDepartments(It.IsAny<CancellationToken>()))
            .ReturnsAsync(departments);

        // Act 
        var result = await _getAllDepartmentHandler.GetAllDepartments(CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Data, Has.Count.GreaterThanOrEqualTo(1));

        _departmentRepository
            .Verify(x => x.GetAllDepartments(It.IsAny<CancellationToken>()),
          Times.Once);
    }

    [Test]
    public async Task GetAllDepartments_Should_Return_Failure_When_No_Departments_Exist()
    {
        // Arrange
        _departmentRepository
            .Setup(x => x.GetAllDepartments(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Department>());

        // Act
        var result = await _getAllDepartmentHandler.GetAllDepartments(CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Data, Is.Null);
        Assert.That(result.Message,
            Is.EqualTo("Failed to load the departments."));

        _departmentRepository.Verify(
            x => x.GetAllDepartments(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GetAllDepartments_Should_Return_Failure_When_Repository_Returns_Null()
    {
        // Arrange
        _departmentRepository
            .Setup(x => x.GetAllDepartments(It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<Department>)null!);

        // Act
        var result = await _getAllDepartmentHandler.GetAllDepartments(CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Message,
            Is.EqualTo("Failed to load the departments."));

        _departmentRepository
            .Verify(x => x.GetAllDepartments(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}