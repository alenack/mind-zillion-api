using EmployeeManagementApi.Models;
using EmployeeManagementApi.Service.BusinessLayer;
using EmployeeManagementApi.Service.DataLayer;
using Moq;

namespace EmployeeManagmentApi.Tests;

public class EmployeeBusinessServiceTests
{
    private readonly Mock<IEmployeeDataRepository> _mockRepo;
    private readonly EmployeeBusinessService _service;

    public EmployeeBusinessServiceTests()
    {
        _mockRepo = new Mock<IEmployeeDataRepository>();
        _service = new EmployeeBusinessService(_mockRepo.Object);
    }

    [Theory]
    [InlineData("", "Koshy")]
    [InlineData("Alena", "")]
    [InlineData("   ", "   ")]
    public async Task SaveEmployeeAsync_WhenFirstOrLastNameIsMissing_ThrowsArgumentExceptionAndNeverCallsRepo(string firstName, string lastName)
    {
        var request = new EmployeeSaveRequest { FirstName = firstName, LastName = lastName };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveEmployeeAsync(request, null));
        _mockRepo.Verify(r => r.SaveEmployeeAsync(It.IsAny<EmployeeSaveRequest>(), It.IsAny<int?>()), Times.Never);
    }

    [Fact]
    public async Task SaveEmployeeAsync_WithValidNames_DelegatesToRepository()
    {
        var request = new EmployeeSaveRequest { FirstName = "Alena", LastName = "Koshy" };
        var expected = new EmployeeDto { EmployeeId = 1, FirstName = "Alena", LastName = "Koshy" };
        _mockRepo.Setup(r => r.SaveEmployeeAsync(request, null)).ReturnsAsync(expected);

        var actual = await _service.SaveEmployeeAsync(request, null);

        Assert.NotNull(actual);
        Assert.Equal("Alena", actual.FirstName);
        _mockRepo.Verify(r => r.SaveEmployeeAsync(request, null), Times.Once);
    }
}
