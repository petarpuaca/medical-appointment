using System.Text;
using MedicalAppointment.Domain.Entities;
using MedicalAppointment.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MedicalAppointment.Tests;

public class AvailableSlotsSelectionTests
{
    [Theory]
    [InlineData("2000-06-15", "2000-06-15", false)]
    [InlineData("2000-06-15", "2000-06-16", true)]
    public async Task SelectsFreeStartsWithinUtcBoundariesWithoutWriting(string start, string end, bool multiDay)
    {
        var fixture = new IsolatedDbFixture();
        await using var context = fixture.OpenContext();
        var doctor = IsolatedDbFixture.CreateDoctor("1");
        var other = IsolatedDbFixture.CreateDoctor("2");
        var lower = new DateTime(2000, 6, 15);
        var upper = lower.AddDays(multiDay ? 2 : 1);
        var first = IsolatedDbFixture.CreateSlot(doctor, lower);
        var second = IsolatedDbFixture.CreateSlot(other, lower.AddTicks(1));
        var last = IsolatedDbFixture.CreateSlot(doctor, upper.AddTicks(-1));
        context.AddRange(doctor, other, first, second, last,
            IsolatedDbFixture.CreateSlot(other, lower.AddTicks(-1)),
            IsolatedDbFixture.CreateSlot(doctor, lower.AddHours(9), booked: true),
            IsolatedDbFixture.CreateSlot(other, upper),
            IsolatedDbFixture.CreateSlot(doctor, upper.AddTicks(1)));
        await context.SaveChangesAsync();

        var before = await ReadSnapshot(fixture);
        var saveAttempts = fixture.SaveAttempts;
        await using var exportContext = fixture.OpenContext();
        var rows = await ExportRows(exportContext, start, end);
        Assert.Equal(new[] { first, second, last }.Select(ExpectedRow).Order(), rows.Order());
        Assert.Equal(saveAttempts, fixture.SaveAttempts);
        Assert.Equal(before, await ReadSnapshot(fixture));
    }

    [Fact]
    public async Task MaximumDateIncludesLastRepresentableStart()
    {
        var fixture = new IsolatedDbFixture();
        await using var context = fixture.OpenContext();
        var doctor = IsolatedDbFixture.CreateDoctor("1");
        var slot = IsolatedDbFixture.CreateSlot(doctor, DateTime.MaxValue.Date);
        slot.StartTime = DateTime.MaxValue.AddTicks(-1);
        slot.EndTime = DateTime.MaxValue;
        context.AddRange(doctor, slot,
            IsolatedDbFixture.CreateSlot(doctor, DateTime.MaxValue.Date.AddDays(-1)));
        await context.SaveChangesAsync();

        Assert.Equal(ExpectedRow(slot), Assert.Single(await ExportRows(context, "9999-12-31", "9999-12-31")));
    }

    private static string ExpectedRow(AvailablilitySlot slot) =>
        FormattableString.Invariant($"{slot.DoctorId},{slot.StartTime:yyyy-MM-ddTHH:mm:ss},{slot.EndTime:yyyy-MM-ddTHH:mm:ss}");

    private static async Task<string[]> ExportRows(
        MedicalAppointment.Infrastructure.Data.AppDbContext context, string start, string end)
    {
        var result = Assert.IsType<FileContentResult>(
            await IsolatedDbFixture.CreateDoctorController(context).ExportAvailableSlotsCsv(start, end));
        return Encoding.UTF8.GetString(result.FileContents)
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)[1..];
    }

    private static async Task<(Guid, Guid, DateTime, DateTime, bool)[]> ReadSnapshot(IsolatedDbFixture fixture)
    {
        await using var context = fixture.OpenContext();
        var slots = await context.AvailabilitySlots.AsNoTracking().OrderBy(slot => slot.Id).ToListAsync();
        return slots.Select(slot => (slot.Id, slot.DoctorId, slot.StartTime, slot.EndTime, slot.IsBooked)).ToArray();
    }
}
