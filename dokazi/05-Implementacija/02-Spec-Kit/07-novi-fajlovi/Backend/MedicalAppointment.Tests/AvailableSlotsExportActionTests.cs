using MedicalAppointment.Api.Controllers;
using MedicalAppointment.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace MedicalAppointment.Tests;

public class AvailableSlotsExportActionTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData(null, "2027-06-15")]
    [InlineData("2027-06-15", null)]
    [InlineData("", "2027-06-15")]
    [InlineData("2027-06-15", "")]
    [InlineData("2027-02-30", "2027-06-15")]
    [InlineData("2027-06-15", "2027-06-31")]
    [InlineData("2027-6-15", "2027-06-15")]
    [InlineData("2027-06-15", "2027/06/15")]
    [InlineData(" 2027-06-15", "2027-06-15")]
    [InlineData("2027-06-15", "2027-06-15 ")]
    [InlineData("2027-06-16", "2027-06-15")]
    public async Task InvalidDatesReturn400BeforeCallingService(string? start, string? end)
    {
        var controller = new DoctorController(null!);

        var result = Assert.IsType<BadRequestObjectResult>(await controller.ExportAvailableSlotsCsv(start, end));
        Assert.Equal(400, result.StatusCode);
    }

    [Fact]
    public async Task EqualDatesReturnCsvFile()
    {
        var fixture = new IsolatedDbFixture();
        await using var context = fixture.OpenContext();
        var controller = IsolatedDbFixture.CreateDoctorController(context);

        var result = Assert.IsType<FileContentResult>(
            await controller.ExportAvailableSlotsCsv("2027-06-15", "2027-06-15"));
        Assert.Equal("text/csv", result.ContentType);
        Assert.Equal("available-slots.csv", result.FileDownloadName);
    }
}
