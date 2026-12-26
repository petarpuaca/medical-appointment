using System.Text;
using MedicalAppointment.Api.Controllers;
using MedicalAppointment.Application.Services;
using MedicalAppointment.Domain.Entities;
using MedicalAppointment.Infrastructure.Data;
using MedicalAppointment.Infrastructure.ExportCSV;
using MedicalAppointment.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MedicalAppointment.Tests;

[TestClass]
public class AvailableSlotsExportTests
{
    private const string Header = "DoctorId,StartTime,EndTime";

    [DataTestMethod]
    [DataRow(null, "2020-01-02")]
    [DataRow("2020-01-02", null)]
    [DataRow("", "2020-01-02")]
    [DataRow("2020-1-02", "2020-01-02")]
    [DataRow("2020-02-30", "2020-03-01")]
    [DataRow("2020-01-03", "2020-01-02")]
    [DataRow("2020-01-01", "2020-01-02T00:00:00")]
    public async Task RejectsMissingOrInvalidDates(string? startDate, string? endDate)
    {
        using var context = CreateContext();
        var result = await CreateController(context).ExportAvailableSlotsCsv(startDate, endDate);
        Assert.IsInstanceOfType<BadRequestObjectResult>(result);
    }

    [DataTestMethod]
    [DataRow("2020-01-02", false)]
    [DataRow("2020-01-03", true)]
    public async Task ExportsUnbookedSlotsAcrossDoctorsUsingStartTime(string endDate, bool includesNextDay)
    {
        using var context = CreateContext();
        var firstDoctor = Guid.NewGuid();
        var secondDoctor = Guid.NewGuid();
        var midnight = new DateTime(2020, 1, 2, 0, 0, 0, DateTimeKind.Utc);
        AddSlot(context, firstDoctor, midnight.AddTicks(-1));
        AddSlot(context, firstDoctor, midnight);
        AddSlot(context, secondDoctor, midnight.AddDays(1).AddMilliseconds(-500));
        AddSlot(context, secondDoctor, midnight.AddHours(2), booked: true);
        AddSlot(context, secondDoctor, midnight.AddDays(1));
        AddSlot(context, firstDoctor, midnight.AddDays(2));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var lines = await ExportAsync(context, "2020-01-02", endDate);
        var expected = new List<string>
        {
            $"{firstDoctor},2020-01-02T00:00:00,2020-01-02T00:30:00",
            $"{secondDoctor},2020-01-02T23:59:59,2020-01-03T00:29:59"
        };
        if (includesNextDay)
            expected.Add($"{secondDoctor},2020-01-03T00:00:00,2020-01-03T00:30:00");

        CollectionAssert.AreEquivalent(expected.ToArray(), lines[1..]);
        Assert.AreEqual(0, context.ChangeTracker.Entries().Count());
        Assert.AreEqual(6, await context.AvailabilitySlots.CountAsync());
    }

    [TestMethod]
    public async Task EmptyExportContainsOnlyHeader()
    {
        using var context = CreateContext();
        CollectionAssert.AreEqual(new[] { Header }, await ExportAsync(context, "2020-01-02", "2020-01-02"));
    }

    [TestMethod]
    public async Task SupportsLastRepresentableDate()
    {
        using var context = CreateContext();
        var doctor = Guid.NewGuid();
        AddSlot(context, doctor, new DateTime(9999, 12, 30, 23, 0, 0, DateTimeKind.Utc));
        AddSlot(context, doctor, new DateTime(9999, 12, 31, 23, 0, 0, DateTimeKind.Utc));
        await context.SaveChangesAsync();

        CollectionAssert.AreEqual(
            new[] { Header, $"{doctor},9999-12-31T23:00:00,9999-12-31T23:30:00" },
            await ExportAsync(context, "9999-12-31", "9999-12-31"));
    }

    private static AppDbContext CreateContext() => new(
        new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static DoctorController CreateController(AppDbContext context) => new(
        new DoctorService(new DoctorRepository(context), new CsvExporter(), new AvailabilitySlotRepository(context)));

    private static void AddSlot(AppDbContext context, Guid doctorId, DateTime start, bool booked = false)
    {
        context.AvailabilitySlots.Add(new AvailablilitySlot
        {
            Id = Guid.NewGuid(),
            DoctorId = doctorId,
            StartTime = start,
            EndTime = start.AddMinutes(30),
            IsBooked = booked
        });
    }

    private static async Task<string[]> ExportAsync(AppDbContext context, string startDate, string endDate)
    {
        var result = await CreateController(context).ExportAvailableSlotsCsv(startDate, endDate);
        Assert.IsInstanceOfType<FileContentResult>(result);
        var file = (FileContentResult)result;
        Assert.AreEqual("text/csv; charset=utf-8", file.ContentType);
        Assert.AreEqual("available-slots.csv", file.FileDownloadName);
        var lines = new UTF8Encoding(false, true).GetString(file.FileContents).TrimEnd('\r', '\n').Split(Environment.NewLine);
        Assert.AreEqual(Header, lines[0]);
        return lines;
    }
}
