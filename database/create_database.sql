-- ============================================================
-- VeterinarySystem - MySQL Database Setup Script
-- Run this script as a MySQL root or admin user
-- ============================================================

CREATE DATABASE IF NOT EXISTS veterinary_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE veterinary_db;

-- ------------------------------------------------------------
-- Table: Owners
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Owners (
    Id          INT          NOT NULL AUTO_INCREMENT,
    Name        VARCHAR(150) NOT NULL,
    Document    VARCHAR(20)  NOT NULL,
    Phone       VARCHAR(20)  NOT NULL,
    Email       VARCHAR(150) NOT NULL,
    IsBlocked   TINYINT(1)   NOT NULL DEFAULT 0,
    BlockedUntil DATETIME    NULL,
    PRIMARY KEY (Id),
    UNIQUE INDEX UQ_Owners_Document (Document),
    UNIQUE INDEX UQ_Owners_Email    (Email)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Table: Pets
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Pets (
    Id       INT            NOT NULL AUTO_INCREMENT,
    Name     VARCHAR(100)   NOT NULL,
    Species  INT            NOT NULL COMMENT '1=Dog,2=Cat,3=Bird,4=Rabbit,5=Other',
    Breed    VARCHAR(100)   NOT NULL DEFAULT '',
    AgeYears INT            NOT NULL DEFAULT 0,
    Weight   DECIMAL(6,2)   NOT NULL DEFAULT 0.00,
    OwnerId  INT            NOT NULL,
    PRIMARY KEY (Id),
    CONSTRAINT FK_Pets_Owner FOREIGN KEY (OwnerId)
        REFERENCES Owners(Id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Table: Veterinarians
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Veterinarians (
    Id        INT          NOT NULL AUTO_INCREMENT,
    Name      VARCHAR(150) NOT NULL,
    Specialty VARCHAR(100) NOT NULL,
    WorkStart TIME         NOT NULL,
    WorkEnd   TIME         NOT NULL,
    PRIMARY KEY (Id),
    UNIQUE INDEX UQ_Vet_NameSpecialty (Name, Specialty)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Table: Appointments
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Appointments (
    Id              INT          NOT NULL AUTO_INCREMENT,
    PetId           INT          NOT NULL,
    OwnerId         INT          NOT NULL,
    VeterinarianId  INT          NOT NULL,
    Date            DATE         NOT NULL,
    StartTime       TIME         NOT NULL,
    EndTime         TIME         NOT NULL,
    Status          INT          NOT NULL DEFAULT 1
        COMMENT '1=Scheduled,2=Cancelled,3=Attended,4=NoShow',
    Notes           VARCHAR(500) NULL,
    PRIMARY KEY (Id),
    CONSTRAINT FK_Appt_Pet  FOREIGN KEY (PetId)
        REFERENCES Pets(Id)          ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT FK_Appt_Owner FOREIGN KEY (OwnerId)
        REFERENCES Owners(Id)        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT FK_Appt_Vet  FOREIGN KEY (VeterinarianId)
        REFERENCES Veterinarians(Id) ON DELETE RESTRICT ON UPDATE CASCADE,
    INDEX IX_Appt_Vet_Date    (VeterinarianId, Date),
    INDEX IX_Appt_Pet_Date    (PetId, Date),
    INDEX IX_Appt_Owner_Status (OwnerId, Status)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Table: Treatments
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Treatments (
    Id            INT           NOT NULL AUTO_INCREMENT,
    AppointmentId INT           NOT NULL,
    Diagnosis     VARCHAR(500)  NOT NULL,
    Observations  VARCHAR(1000) NULL,
    PRIMARY KEY (Id),
    UNIQUE INDEX UQ_Treatment_Appointment (AppointmentId),
    CONSTRAINT FK_Treatment_Appointment FOREIGN KEY (AppointmentId)
        REFERENCES Appointments(Id) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Table: Medications
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Medications (
    Id    INT          NOT NULL AUTO_INCREMENT,
    Name  VARCHAR(150) NOT NULL,
    Stock INT          NOT NULL DEFAULT 0,
    PRIMARY KEY (Id)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Table: TreatmentMedications  (junction table)
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TreatmentMedications (
    Id           INT          NOT NULL AUTO_INCREMENT,
    TreatmentId  INT          NOT NULL,
    MedicationId INT          NOT NULL,
    Dose         VARCHAR(100) NOT NULL,
    Frequency    VARCHAR(100) NOT NULL,
    PRIMARY KEY (Id),
    CONSTRAINT FK_TM_Treatment  FOREIGN KEY (TreatmentId)
        REFERENCES Treatments(Id)  ON DELETE CASCADE  ON UPDATE CASCADE,
    CONSTRAINT FK_TM_Medication FOREIGN KEY (MedicationId)
        REFERENCES Medications(Id) ON DELETE RESTRICT ON UPDATE CASCADE,
    INDEX IX_TM_Treatment  (TreatmentId),
    INDEX IX_TM_Medication (MedicationId)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Seed: EF Core migrations history table (created by EF,
--       included here for reference only)
-- ------------------------------------------------------------
-- CREATE TABLE IF NOT EXISTS __EFMigrationsHistory ( ... );

-- ------------------------------------------------------------
-- Seed: Medications
-- ------------------------------------------------------------
INSERT INTO Medications (Name, Stock) VALUES
    ('Amoxicillin 250mg',    100),
    ('Ivermectin 1%',         50),
    ('Meloxicam 1.5mg/ml',    80),
    ('Metronidazole 250mg',   60),
    ('Dexamethasone 2mg/ml',  40)
ON DUPLICATE KEY UPDATE Stock = VALUES(Stock);

-- ------------------------------------------------------------
-- Seed: Sample Veterinarians
-- ------------------------------------------------------------
INSERT INTO Veterinarians (Name, Specialty, WorkStart, WorkEnd) VALUES
    ('Dr. Ana Restrepo',   'General Medicine',  '08:00:00', '17:00:00'),
    ('Dr. Carlos Muñoz',   'Surgery',           '09:00:00', '18:00:00'),
    ('Dr. Laura Jiménez',  'Dermatology',       '07:00:00', '15:00:00')
ON DUPLICATE KEY UPDATE Specialty = VALUES(Specialty);

-- ------------------------------------------------------------
-- Useful queries for verification
-- ------------------------------------------------------------

-- Active scheduled appointments per veterinarian (today)
-- SELECT v.Name, COUNT(*) AS Total
-- FROM Appointments a
-- JOIN Veterinarians v ON v.Id = a.VeterinarianId
-- WHERE a.Date = CURDATE() AND a.Status = 1
-- GROUP BY v.Name;

-- No-show rate
-- SELECT
--     COUNT(*) AS Total,
--     SUM(Status = 4) AS NoShows,
--     ROUND(SUM(Status = 4) / COUNT(*) * 100, 2) AS NoShowPct
-- FROM Appointments;

-- Clinical history for a given pet (replace 1 with actual PetId)
-- SELECT a.Date, a.StartTime, v.Name AS Vet,
--        t.Diagnosis, m.Name AS Medication, tm.Dose, tm.Frequency
-- FROM Appointments a
-- JOIN Veterinarians v       ON v.Id  = a.VeterinarianId
-- LEFT JOIN Treatments t     ON t.AppointmentId = a.Id
-- LEFT JOIN TreatmentMedications tm ON tm.TreatmentId = t.Id
-- LEFT JOIN Medications m    ON m.Id = tm.MedicationId
-- WHERE a.PetId = 1
-- ORDER BY a.Date DESC;
