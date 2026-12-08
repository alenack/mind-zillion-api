using EmployeeManagementApi.Models;
using EmployeeManagementApi.Service.BusinessLayer;
using EmployeeManagementApi.ServiceLayer.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace EmployeeManagmentApi.Tests;

public class EmployeesControllerTests
{
    private readonly Mock<IEmployeeBusinessService> _mockService;
    private readonly EmployeesController _controller;

    public EmployeesControllerTests()
    {
        _mockService = new Mock<IEmployeeBusinessService>();
        _controller = new EmployeesController(_mockService.Object);
    }

    [Fact]
    public async Task GetEmployeesAsync_WhenEmployeesExist_ReturnsOkWithEmployeeList()
    {
        var expected = new List<EmployeeDto>
        {
            new() { EmployeeId = 1, FirstName = "Alena", LastName = "Koshy", Email = "alena@example.com" },
            new() { EmployeeId = 2, FirstName = "Riddhi", LastName = "Chavan", Email = "riddhi@example.com" }
        };
        _mockService.Setup(s => s.GetEmployeesAsync()).ReturnsAsync(expected);

        var result = await _controller.GetEmployeesAsync();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var actual = Assert.IsAssignableFrom<List<EmployeeDto>>(okResult.Value);
        Assert.Equal(2, actual.Count);
    }

    [Fact]
    public async Task SaveEmployeeAsync_PostWithValidRequest_ReturnsOkWithCreatedEmployee()
    {
        var request = new EmployeeSaveRequest { FirstName = "Aryan", LastName = "Sharma", Email = "aryan@example.com" };
        var created = new EmployeeDto { EmployeeId = 3, FirstName = "Aryan", LastName = "Sharma", Email = "aryan@example.com" };
        _mockService.Setup(s => s.SaveEmployeeAsync(request, null)).ReturnsAsync(created);

        var result = await _controller.SaveEmployeeAsync(request);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var actual = Assert.IsType<EmployeeDto>(okResult.Value);
        Assert.Equal(3, actual.EmployeeId);
    }

    [Fact]
    public async Task SaveEmployeeAsync_PostWithMissingRequiredFields_ReturnsBadRequest()
    {
        var request = new EmployeeSaveRequest { FirstName = "", LastName = "" };
        _mockService.Setup(s => s.SaveEmployeeAsync(request, null))
                    .ThrowsAsync(new ArgumentException("First Name and Last Name are required."));

        var result = await _controller.SaveEmployeeAsync(request);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task SaveEmployeeAsync_PutWhenEmployeeDoesNotExist_ReturnsNotFound()
    {
        var request = new EmployeeSaveRequest { FirstName = "Test", LastName = "User" };
        _mockService.Setup(s => s.SaveEmployeeAsync(request, 999)).ReturnsAsync((EmployeeDto?)null);

        var result = await _controller.SaveEmployeeAsync(999, request);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task DeleteEmployeeAsync_WhenEmployeeExists_ReturnsNoContent()
    {
        _mockService.Setup(s => s.DeleteEmployeeAsync(1)).ReturnsAsync(true);

        var result = await _controller.DeleteEmployeeAsync(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteEmployeeAsync_WhenEmployeeDoesNotExist_ReturnsNotFound()
    {
        _mockService.Setup(s => s.DeleteEmployeeAsync(999)).ReturnsAsync(false);

        var result = await _controller.DeleteEmployeeAsync(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
