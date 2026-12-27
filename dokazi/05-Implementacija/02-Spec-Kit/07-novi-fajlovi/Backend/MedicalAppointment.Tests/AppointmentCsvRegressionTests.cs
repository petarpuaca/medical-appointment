using System.Text;
using MedicalAppointment.Api.Controllers;
using MedicalAppointment.Application.Services;
using MedicalAppointment.Domain.Entities;
using MedicalAppointment.Infrastructure.ExportCSV;
using MedicalAppointment.Infrastructure.Repositories;
using MedicalAppointment.Tests.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace MedicalAppointment.Tests;

public class AppointmentCsvRegressionTests
{
    [Fact]
    public async Task ExistingExportKeepsMetadataAndCsvFields()
    {
        var fixture = new IsolatedDbFixture();
        await using var context = fixture.OpenContext();
        var doctor = IsolatedDbFixture.CreateDoctor("1");
        var patient = new Patient("Test", "Patient", "patient@example.test", "5551001", Guid.NewGuid());
        var start = new DateTime(2027, 6, 15, 9, 30, 0, DateTimeKind.Utc);
        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            Doctor = doctor,
            Patient = patient,
            StartTime = start,
            EndTime = start.AddMinutes(30),
            Type = AppointmentType.FollowUp,
            Status = AppointmentStatus.Scheduled,
            Notes = "a,b \"quoted\""
        };
        context.Add(appointment);
        await context.SaveChangesAsync();

        var appointments = new AppointmentRepository(context);
        var slots = new AvailabilitySlotRepository(context);
        var service = new AppointmentService(appointments, new PatientRepository(context),
            new DoctorRepository(context), new CsvExporter(), new AvailabilityService(slots, appointments), slots);
        var result = Assert.IsType<FileContentResult>(await new AppointmentController(service).ExportAppointmentsCsv());

        Assert.Equal("text/csv", result.ContentType);
        Assert.Equal("appointments.csv", result.FileDownloadName);
        var lines = Encoding.UTF8.GetString(result.FileContents).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
        Assert.Equal("Id,PatientId,PatientFullName,PatientEmail,PatientPhone,DoctorId,DoctorFullName,DoctorEmail,DoctorPhone,Specialization,Type,Status,StartTime,EndTime,Notes", lines[0]);
        Assert.Equal($"{appointment.Id},{patient.Id},Test Patient,{patient.Email},{patient.Phone}," +
            $"{doctor.Id},Test Doctor,{doctor.Email},{doctor.Phone},{doctor.Specialization}," +
            $"FollowUp,Scheduled,{start:O},{appointment.EndTime:O},\"a,b \"\"quoted\"\"\"", lines[1]);
    }
}
