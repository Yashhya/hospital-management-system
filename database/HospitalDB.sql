-- =====================================================
-- Hospital Management System - Database Script
-- Database: HospitalDB
-- Engine: MySQL
-- Normalized to 3NF with proper foreign key relationships
-- =====================================================

CREATE DATABASE IF NOT EXISTS HospitalDB;
USE HospitalDB;

-- =====================================================
-- Table: Users (Authentication)
-- =====================================================
CREATE TABLE Users (
    UserId INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(500) NOT NULL,
    Role ENUM('Admin', 'Staff') NOT NULL DEFAULT 'Staff',
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- =====================================================
-- Table: Patients
-- =====================================================
CREATE TABLE Patients (
    PatientId INT AUTO_INCREMENT PRIMARY KEY,
    PatientName VARCHAR(200) NOT NULL,
    Gender ENUM('Male', 'Female', 'Other') NOT NULL,
    DateOfBirth DATE NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    Email VARCHAR(200),
    Address TEXT,
    RegistrationDate DATETIME DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- =====================================================
-- Table: Specializations
-- =====================================================
CREATE TABLE Specializations (
    SpecializationId INT AUTO_INCREMENT PRIMARY KEY,
    SpecializationName VARCHAR(200) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- =====================================================
-- Table: Doctors
-- =====================================================
CREATE TABLE Doctors (
    DoctorId INT AUTO_INCREMENT PRIMARY KEY,
    DoctorName VARCHAR(200) NOT NULL,
    SpecializationId INT NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    Email VARCHAR(200),
    ExperienceYears INT DEFAULT 0,
    CONSTRAINT FK_Doctors_Specialization FOREIGN KEY (SpecializationId)
        REFERENCES Specializations(SpecializationId)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- =====================================================
-- Table: DoctorSchedules
-- =====================================================
CREATE TABLE DoctorSchedules (
    ScheduleId INT AUTO_INCREMENT PRIMARY KEY,
    DoctorId INT NOT NULL,
    AvailableDay ENUM('Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday') NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    CONSTRAINT FK_Schedules_Doctor FOREIGN KEY (DoctorId)
        REFERENCES Doctors(DoctorId)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- =====================================================
-- Table: Appointments
-- =====================================================
CREATE TABLE Appointments (
    AppointmentId INT AUTO_INCREMENT PRIMARY KEY,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    AppointmentDate DATE NOT NULL,
    AppointmentTime TIME NOT NULL,
    Status ENUM('Scheduled', 'Completed', 'Cancelled') NOT NULL DEFAULT 'Scheduled',
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_Appointments_Patient FOREIGN KEY (PatientId)
        REFERENCES Patients(PatientId)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT FK_Appointments_Doctor FOREIGN KEY (DoctorId)
        REFERENCES Doctors(DoctorId)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

-- =====================================================
-- Table: MedicalRecords
-- =====================================================
CREATE TABLE MedicalRecords (
    RecordId INT AUTO_INCREMENT PRIMARY KEY,
    AppointmentId INT NOT NULL,
    Diagnosis TEXT NOT NULL,
    Treatment TEXT,
    Prescription TEXT,
    RecordDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_Records_Appointment FOREIGN KEY (AppointmentId)
        REFERENCES Appointments(AppointmentId)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- =====================================================
-- Table: Bills
-- =====================================================
CREATE TABLE Bills (
    BillId INT AUTO_INCREMENT PRIMARY KEY,
    AppointmentId INT NOT NULL,
    TotalAmount DECIMAL(10, 2) NOT NULL,
    PaymentStatus ENUM('Pending', 'Paid', 'Cancelled') NOT NULL DEFAULT 'Pending',
    BillDate DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_Bills_Appointment FOREIGN KEY (AppointmentId)
        REFERENCES Appointments(AppointmentId)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- =====================================================
-- Indexes for performance
-- =====================================================
CREATE INDEX IX_Doctors_Specialization ON Doctors(SpecializationId);
CREATE INDEX IX_Schedules_Doctor ON DoctorSchedules(DoctorId);
CREATE INDEX IX_Appointments_Patient ON Appointments(PatientId);
CREATE INDEX IX_Appointments_Doctor ON Appointments(DoctorId);
CREATE INDEX IX_Appointments_Date ON Appointments(AppointmentDate);
CREATE INDEX IX_Records_Appointment ON MedicalRecords(AppointmentId);
CREATE INDEX IX_Bills_Appointment ON Bills(AppointmentId);

-- =====================================================
-- Seed Data
-- =====================================================

-- Default Admin User (Password: Admin@123)
-- BCrypt hash for "Admin@123"
INSERT INTO Users (Username, PasswordHash, Role) VALUES
('admin', '$2a$11$rZPvMLfLbP4jMPnX5b5hAOZ.YhGpJQvYcHMK1VpBOQK7rjuEKyRXm', 'Admin'),
('staff1', '$2a$11$rZPvMLfLbP4jMPnX5b5hAOZ.YhGpJQvYcHMK1VpBOQK7rjuEKyRXm', 'Staff');

-- Specializations
INSERT INTO Specializations (SpecializationName) VALUES
('Cardiology'),
('Neurology'),
('Orthopedics'),
('Pediatrics'),
('Dermatology'),
('General Medicine'),
('Ophthalmology'),
('ENT'),
('Gynecology'),
('Psychiatry');

-- Doctors
INSERT INTO Doctors (DoctorName, SpecializationId, Phone, Email, ExperienceYears) VALUES
('Dr. Rajesh Kumar', 1, '9876543210', 'rajesh.kumar@hospital.com', 15),
('Dr. Priya Sharma', 2, '9876543211', 'priya.sharma@hospital.com', 10),
('Dr. Amit Patel', 3, '9876543212', 'amit.patel@hospital.com', 12),
('Dr. Sneha Reddy', 4, '9876543213', 'sneha.reddy@hospital.com', 8),
('Dr. Vikram Singh', 5, '9876543214', 'vikram.singh@hospital.com', 20),
('Dr. Neha Gupta', 6, '9876543215', 'neha.gupta@hospital.com', 5);

-- Doctor Schedules
INSERT INTO DoctorSchedules (DoctorId, AvailableDay, StartTime, EndTime) VALUES
(1, 'Monday', '09:00:00', '13:00:00'),
(1, 'Wednesday', '09:00:00', '13:00:00'),
(1, 'Friday', '14:00:00', '18:00:00'),
(2, 'Tuesday', '10:00:00', '14:00:00'),
(2, 'Thursday', '10:00:00', '14:00:00'),
(3, 'Monday', '14:00:00', '18:00:00'),
(3, 'Wednesday', '14:00:00', '18:00:00'),
(4, 'Tuesday', '09:00:00', '13:00:00'),
(4, 'Saturday', '09:00:00', '12:00:00'),
(5, 'Monday', '10:00:00', '16:00:00'),
(6, 'Monday', '09:00:00', '17:00:00'),
(6, 'Tuesday', '09:00:00', '17:00:00'),
(6, 'Wednesday', '09:00:00', '17:00:00');

-- Patients
INSERT INTO Patients (PatientName, Gender, DateOfBirth, Phone, Email, Address) VALUES
('Arjun Mehta', 'Male', '1990-05-15', '9988776601', 'arjun.mehta@email.com', '123 MG Road, Mumbai'),
('Kavita Desai', 'Female', '1985-08-22', '9988776602', 'kavita.desai@email.com', '456 Park Street, Delhi'),
('Rohit Nair', 'Male', '2000-01-10', '9988776603', 'rohit.nair@email.com', '789 Lake View, Bangalore'),
('Ananya Joshi', 'Female', '1995-11-30', '9988776604', 'ananya.joshi@email.com', '321 Hill Road, Pune'),
('Suresh Iyer', 'Male', '1978-03-18', '9988776605', 'suresh.iyer@email.com', '654 Temple Street, Chennai');

-- Appointments
INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, AppointmentTime, Status) VALUES
(1, 1, '2026-03-14', '09:30:00', 'Scheduled'),
(2, 2, '2026-03-14', '10:00:00', 'Scheduled'),
(3, 3, '2026-03-15', '14:30:00', 'Scheduled'),
(4, 4, '2026-03-15', '09:00:00', 'Scheduled'),
(5, 6, '2026-03-13', '11:00:00', 'Completed'),
(1, 6, '2026-03-10', '09:00:00', 'Completed'),
(2, 1, '2026-03-08', '10:00:00', 'Completed');

-- Medical Records
INSERT INTO MedicalRecords (AppointmentId, Diagnosis, Treatment, Prescription) VALUES
(5, 'Common Cold and Flu', 'Rest and medication', 'Paracetamol 500mg - 3 times daily for 5 days\nCetirizine 10mg - once daily for 3 days'),
(6, 'Seasonal Allergies', 'Antihistamine course', 'Loratadine 10mg - once daily for 7 days\nNasal spray - twice daily'),
(7, 'Mild Hypertension', 'Lifestyle changes and medication', 'Amlodipine 5mg - once daily\nRegular BP monitoring');

-- Bills
INSERT INTO Bills (AppointmentId, TotalAmount, PaymentStatus) VALUES
(5, 500.00, 'Paid'),
(6, 750.00, 'Paid'),
(7, 1200.00, 'Pending');
