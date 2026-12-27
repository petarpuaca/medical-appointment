using System.Globalization;
using System.Text;
using MedicalAppointment.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace MedicalAppointment.Tests;

public class AvailableSlotsCsvTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public async Task WritesExactCsvUnderNonGregorianCulture(bool hasSlot, bool booked)
    {
        var fixture = new IsolatedDbFixture();
        await using var context = fixture.OpenContext();
        var doctor = IsolatedDbFixture.CreateDoctor("1");
        var patient = new MedicalAppointment.Domain.Entities.Patient(
            "Synthetic", "Patient", "private@example.test", "5552001", Guid.NewGuid());
        context.AddRange(doctor, patient);
        if (hasSlot)
        {
            context.Add(IsolatedDbFixture.CreateSlot(doctor,
                new DateTime(2027, 6, 15, 9, 10, 11, 123), booked));
        }
        await context.SaveChangesAsync();

        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("th-TH");
            var result = Assert.IsType<FileContentResult>(
                await IsolatedDbFixture.CreateDoctorController(context)
                    .ExportAvailableSlotsCsv("2027-06-15", "2027-06-15"));
            var expected = "DoctorId,StartTime,EndTime" + Environment.NewLine;
            if (hasSlot && !booked)
            {
                expected += $"{doctor.Id},2027-06-15T09:10:11,2027-06-15T09:40:11" + Environment.NewLine;
            }
            Assert.Equal(Encoding.UTF8.GetBytes(expected), result.FileContents);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
