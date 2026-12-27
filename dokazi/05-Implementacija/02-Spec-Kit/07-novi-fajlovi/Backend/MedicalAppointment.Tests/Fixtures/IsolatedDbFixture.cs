using MedicalAppointment.Api.Controllers;
using MedicalAppointment.Application.Services;
using MedicalAppointment.Domain.Entities;
using MedicalAppointment.Infrastructure.Data;
using MedicalAppointment.Infrastructure.ExportCSV;
using MedicalAppointment.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MedicalAppointment.Tests.Fixtures;

internal sealed class IsolatedDbFixture : SaveChangesInterceptor
{
    private readonly DbContextOptions<AppDbContext> _options;
    public int SaveAttempts { get; private set; }

    public IsolatedDbFixture()
    {
        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(this)
            .Options;
    }

    public AppDbContext OpenContext() => new(_options);

    public static DoctorController CreateDoctorController(AppDbContext context) =>
        new(new DoctorService(new DoctorRepository(context), new CsvExporter(),
            new AvailabilitySlotRepository(context)));

    public static Doctor CreateDoctor(string suffix) =>
        new("Test", "Doctor", $"doctor{suffix}@example.test", $"555000{suffix}", default);

    public static AvailablilitySlot CreateSlot(Doctor doctor, DateTime start, bool booked = false) =>
        new()
        {
            Id = Guid.NewGuid(),
            Doctor = doctor,
            StartTime = start,
            EndTime = start.AddMinutes(30),
            IsBooked = booked
        };

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        SaveAttempts++;
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        SaveAttempts++;
        return ValueTask.FromResult(result);
    }
}
