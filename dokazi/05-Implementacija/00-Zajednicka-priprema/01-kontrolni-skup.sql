-- MASTER RAD: zajednicki kontrolni skup CSV-CONTROL-V1.
-- Pokrenuti lokalno u Visual Studio SQL editoru, ne u Package Manager Console.
-- Namenjeno iskljucivo bazi MedicalAppointment_Master_Baseline.
-- Ne menja i ne brise postojece redove. Dodaje sopstvene sinteticne podatke.
-- Ponovno izvrsavanje je dozvoljeno samo dok postojece kontrolne vrednosti nisu menjane.
USE [MedicalAppointment_Master_Baseline];
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    IF DB_NAME() <> N'MedicalAppointment_Master_Baseline'
        THROW 51000, 'Pogresna baza: prekinuto bez izmena.', 1;

    BEGIN TRANSACTION;

    DECLARE @DoctorId uniqueidentifier = '71000000-0000-0000-0000-000000000001';
    DECLARE @PatientId uniqueidentifier = '72000000-0000-0000-0000-000000000001';
    DECLARE @AppointmentId uniqueidentifier = '74000000-0000-0000-0000-000000000001';
    DECLARE @Slots TABLE (
        Label varchar(2) NOT NULL,
        Id uniqueidentifier PRIMARY KEY,
        DoctorId uniqueidentifier NOT NULL,
        StartTime datetime2 NOT NULL,
        EndTime datetime2 NOT NULL,
        IsBooked bit NOT NULL
    );

    INSERT INTO @Slots VALUES
    ('T1', '75000000-0000-0000-0000-000000000001', @DoctorId, '2027-06-14T23:30:00', '2027-06-15T00:00:00', 0),
    ('T2', '75000000-0000-0000-0000-000000000002', @DoctorId, '2027-06-15T00:00:00', '2027-06-15T00:30:00', 0),
    ('T3', '75000000-0000-0000-0000-000000000003', @DoctorId, '2027-06-15T09:00:00', '2027-06-15T09:30:00', 0),
    ('T4', '75000000-0000-0000-0000-000000000004', @DoctorId, '2027-06-15T09:30:00', '2027-06-15T10:00:00', 1),
    ('T5', '75000000-0000-0000-0000-000000000005', @DoctorId, '2027-06-16T23:30:00', '2027-06-17T00:00:00', 0),
    ('T6', '75000000-0000-0000-0000-000000000006', @DoctorId, '2027-06-17T00:00:00', '2027-06-17T00:30:00', 0);

    -- Ceo period mora biti poznat, jer izvoz u ogledu obuhvata sve lekare.
    IF EXISTS (
        SELECT 1 FROM dbo.AvailabilitySlots AS a
        WHERE a.StartTime >= '2027-06-14T00:00:00'
          AND a.StartTime < '2027-06-19T00:00:00'
          AND NOT EXISTS (SELECT 1 FROM @Slots AS s WHERE s.Id = a.Id)
    )
        THROW 51001, 'U kontrolnom periodu vec postoje drugi termini. Ne brisati ih; poslati ovu poruku radi prilagodjavanja ogleda.', 1;

    IF EXISTS (
        SELECT a.Id, a.DoctorId, a.StartTime, a.EndTime, a.IsBooked
        FROM dbo.AvailabilitySlots AS a JOIN @Slots AS s ON s.Id = a.Id
        EXCEPT
        SELECT Id, DoctorId, StartTime, EndTime, IsBooked FROM @Slots
    )
        THROW 51002, 'Postojeci kontrolni termini razlikuju se od plana. Prekinuto bez izmena.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Doctors WHERE Id = @DoctorId AND
        (FirstName <> N'Test' OR LastName <> N'CSV' OR Email <> N'csv.doctor@example.invalid'
         OR Phone <> N'+381000000001' OR Specialization <> 0))
        THROW 51003, 'Kontrolni DoctorId vec pripada drugacijem redu.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE Id = @DoctorId)
        INSERT INTO dbo.Doctors (Id, FirstName, LastName, Specialization, Phone, Email)
        VALUES (@DoctorId, N'Test', N'CSV', 0, N'+381000000001', N'csv.doctor@example.invalid');

    IF EXISTS (SELECT 1 FROM dbo.Patients WHERE Id = @PatientId AND
        (FirstName <> N'Test' OR LastName <> N'CSV' OR
         MedicalId <> '73000000-0000-0000-0000-000000000001' OR
         ISNULL(Email, N'') <> N'csv.patient@example.invalid' OR
         ISNULL(Phone, N'') <> N'+381000000002'))
        THROW 51004, 'Kontrolni PatientId vec pripada drugacijem redu.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Patients WHERE Id = @PatientId)
        INSERT INTO dbo.Patients (Id, FirstName, LastName, Email, Phone, MedicalId)
        VALUES (@PatientId, N'Test', N'CSV', N'csv.patient@example.invalid', N'+381000000002',
                '73000000-0000-0000-0000-000000000001');

    INSERT INTO dbo.AvailabilitySlots (Id, DoctorId, StartTime, EndTime, IsBooked)
    SELECT s.Id, s.DoctorId, s.StartTime, s.EndTime, s.IsBooked
    FROM @Slots AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.AvailabilitySlots AS a WHERE a.Id = s.Id);

    -- Zauzeti kontrolni slot ima i odgovarajuce zakazivanje.
    -- Vrednosti 0 u postojecim enum tipovima znace Consulatation i Scheduled.
    IF EXISTS (SELECT 1 FROM dbo.Appointments WHERE Id = @AppointmentId AND
        (PatientId <> @PatientId OR DoctorId <> @DoctorId OR [Type] <> 0 OR [Status] <> 0 OR
         StartTime <> '2027-06-15T09:30:00' OR EndTime <> '2027-06-15T10:00:00' OR
         Notes <> N'MASTER_CSV_CONTROL_V1'))
        THROW 51005, 'Kontrolno zakazivanje razlikuje se od plana.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Appointments WHERE DoctorId = @DoctorId
        AND StartTime < '2027-06-19T00:00:00' AND EndTime > '2027-06-14T00:00:00'
        AND Id <> @AppointmentId)
        THROW 51006, 'Za kontrolnog lekara postoji dodatno zakazivanje. Prekinuto bez izmena.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Appointments WHERE Id = @AppointmentId)
        INSERT INTO dbo.Appointments
            (Id, PatientId, DoctorId, [Type], [Status], StartTime, EndTime, Notes)
        VALUES (@AppointmentId, @PatientId, @DoctorId, 0, 0,
                '2027-06-15T09:30:00', '2027-06-15T10:00:00', N'MASTER_CSV_CONTROL_V1');

    COMMIT TRANSACTION;

    SELECT N'Kontrolni skup spreman: 6 termina, od toga 1 zauzet.' AS Result;

    SELECT s.Label AS Oznaka, a.Id, a.DoctorId, a.StartTime, a.EndTime, a.IsBooked,
           CASE WHEN a.StartTime >= '2027-06-15T00:00:00'
                     AND a.StartTime < '2027-06-17T00:00:00' AND a.IsBooked = 0
                THEN N'DA' ELSE N'NE' END AS OcekivanoUCSV_15_do_16_juna
    FROM dbo.AvailabilitySlots AS a JOIN @Slots AS s ON a.Id = s.Id
    ORDER BY a.StartTime;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
