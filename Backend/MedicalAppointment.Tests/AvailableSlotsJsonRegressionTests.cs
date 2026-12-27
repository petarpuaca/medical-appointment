using MedicalAppointment.Application.DTOs.AvailableSlot;
using MedicalAppointment.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace MedicalAppointment.Tests;

public class AvailableSlotsJsonRegressionTests
{
    [Fact]
    public async Task ExistingActionPreservesFiltersAndIncludesBookedSlots()
    {
        var fixture = new IsolatedDbFixture();
        await using var context = fixture.OpenContext();
        var doctor = IsolatedDbFixture.CreateDoctor("1");
        var otherDoctor = IsolatedDbFixture.CreateDoctor("2");
        var day = new DateTime(2027, 6, 15);
        var free = IsolatedDbFixture.CreateSlot(doctor, day);
        var booked = IsolatedDbFixture.CreateSlot(doctor, day.AddHours(9), booked: true);
        var nextDay = IsolatedDbFixture.CreateSlot(doctor, day.AddDays(1));
        var other = IsolatedDbFixture.CreateSlot(otherDoctor, day);
        context.AddRange(doctor, otherDoctor, free, booked, nextDay, other);
        await context.SaveChangesAsync();

        var controller = IsolatedDbFixture.CreateDoctorController(context);
        async Task<List<ReturnAvailabilitySlotDTO>> Read(Guid? doctorId, DateTime? date) =>
            Assert.IsType<List<ReturnAvailabilitySlotDTO>>(
                Assert.IsType<OkObjectResult>(await controller.GetAvailableSlots(doctorId, date)).Value);

        var filtered = await Read(doctor.Id, day);
        Assert.Equal(new[] { free.Id, booked.Id }.Order(), filtered.Select(slot => slot.Id).Order());
        var row = Assert.Single(filtered, slot => slot.Id == booked.Id);
        Assert.Equal((booked.DoctorId, booked.StartTime, booked.EndTime, true),
            (row.DoctorId, row.StartTime, row.EndTime, row.IsBooked));
        Assert.Equal(3, (await Read(doctor.Id, null)).Count);
        Assert.Equal(3, (await Read(null, day)).Count);
        Assert.Equal(4, (await Read(null, null)).Count);
    }
}
