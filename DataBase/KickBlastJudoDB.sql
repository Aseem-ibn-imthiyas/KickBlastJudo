




CREATE DATABASE KickBlastJudoDB;
GO

USE KickBlastJudoDB;
GO










CREATE TABLE AdminRegister
(
    AdminID INT PRIMARY KEY IDENTITY(1,1),

    Username VARCHAR(100) NOT NULL UNIQUE,

    Password VARCHAR(100) NOT NULL
);









CREATE TABLE AthleteRegistration
(
    AthleteID INT PRIMARY KEY IDENTITY(1,1),

    AthleteName VARCHAR(100) NOT NULL,

    Email VARCHAR(100),

    Phone VARCHAR(20),

    NIC VARCHAR(20),

    DOB DATE,

    Age INT,

    Gender VARCHAR(20),

    Address VARCHAR(255),
);


CREATE TABLE CoachRegistration
(
    CoachID INT PRIMARY KEY IDENTITY(1,1),

    CoachName VARCHAR(100),

    Email VARCHAR(100),

    Phone VARCHAR(20),

    NIC VARCHAR(20),

    DOB DATE,

    Age INT,

    Gender VARCHAR(20),

    Address VARCHAR(255),

    Specialization VARCHAR(100),

    ExperienceYears INT,

    Salary FLOAT
);






CREATE TABLE TrainingAssignment
(
    TrainingID INT PRIMARY KEY IDENTITY(1,1),

    AthleteID INT,

    CoachID INT,

    TrainingPlan VARCHAR(50),

    CurrentWeight FLOAT,

    WeightCategory VARCHAR(50),

    RegisteredDate DATE,

    FOREIGN KEY (AthleteID) REFERENCES AthleteRegistration(AthleteID),

    FOREIGN KEY (CoachID) REFERENCES CoachRegistration(CoachID)
);






CREATE TABLE PrivateTraining
(
    PrivateTrainingID INT PRIMARY KEY IDENTITY(1,1),

    AthleteID INT,

    CoachID INT,

    TrainingHours INT,

    HourlyRate FLOAT DEFAULT 90.50,

    TotalAmount FLOAT,

    TrainingMonth VARCHAR(30),

    RegisteredDate DATE,

    FOREIGN KEY (AthleteID) REFERENCES AthleteRegistration(AthleteID),

    FOREIGN KEY (CoachID) REFERENCES CoachRegistration(CoachID)
);






CREATE TABLE Competition
(
    CompetitionID INT PRIMARY KEY IDENTITY(1,1),

    CompetitionName VARCHAR(100),

    CoachID INT,

    StartDate DATE,

    EndDate DATE,

    StartTime TIME,

    EndTime TIME,

    Location VARCHAR(255),

    RegisteredDate DATE,

    FOREIGN KEY (CoachID) REFERENCES CoachRegistration(CoachID)
);





CREATE TABLE CompetitionAssignment
(
    CompetitionAssignmentID INT PRIMARY KEY IDENTITY(1,1),

    AthleteID INT,

    CompetitionID INT,

    NumberOfCompetitions INT,

    CompetitionFee FLOAT DEFAULT 220.00,

    TotalCompetitionCost FLOAT,

    RegisteredDate DATE,

    FOREIGN KEY (AthleteID) REFERENCES AthleteRegistration(AthleteID),

    FOREIGN KEY (CompetitionID) REFERENCES Competition(CompetitionID)
);




CREATE TABLE Payments
(
    PaymentID INT PRIMARY KEY IDENTITY(1,1),

    AthleteID INT,

    TotalAmount FLOAT,

    PaymentDate DATE,

    PaymentMethod VARCHAR(50),

    PaymentStatus VARCHAR(50),

    RegisteredDate DATE,

    FOREIGN KEY (AthleteID) REFERENCES AthleteRegistration(AthleteID)
);




-- ================================
-- AdminRegister Data
-- ================================

INSERT INTO AdminRegister (Username, Password)
VALUES
('admin01', 'admin123'),
('admin02', 'kickblast456'),
('manager01', 'judo789'),
('coachadmin', 'secure111'),
('systemadmin', 'kbj2026'),
('masteradmin', 'admin999');



-- ================================
-- AthleteRegistration Data
-- ================================

INSERT INTO AthleteRegistration
(AthleteName, Email, Phone, NIC, DOB, Age, Gender, Address)
VALUES
('Ahmed Rizwan', 'ahmed@gmail.com', '0771234567', '200112345678', '2001-05-10', 25, 'Male', 'Colombo'),
('Fathima Nila', 'nila@gmail.com', '0712345678', '200245678912', '2002-08-15', 24, 'Female', 'Kandy'),
('Mohamed Irfan', 'irfan@gmail.com', '0756789123', '199956789123', '1999-11-20', 27, 'Male', 'Galle'),
('Ayesha Shifan', 'ayesha@gmail.com', '0767891234', '200356781234', '2003-02-05', 23, 'Female', 'Batticaloa'),
('Sajith Kumar', 'sajith@gmail.com', '0789123456', '200067891234', '2000-07-18', 26, 'Male', 'Jaffna'),
('Nirosha Perera', 'nirosha@gmail.com', '0745678912', '200145678123', '2001-09-25', 25, 'Female', 'Negombo');



-- ================================
-- CoachRegistration Data
-- ================================

INSERT INTO CoachRegistration
(CoachName, Email, Phone, NIC, DOB, Age, Gender, Address, Specialization, ExperienceYears, Salary)
VALUES
('Ruwan Silva', 'ruwan@gmail.com', '0775551111', '198512345678', '1985-03-12', 41, 'Male', 'Colombo', 'Beginner Training', 10, 85000),
('Nadeesha Fernando', 'nadeesha@gmail.com', '0716662222', '198845678912', '1988-06-18', 38, 'Female', 'Kandy', 'Advanced Combat', 8, 92000),
('Kamal Perera', 'kamal@gmail.com', '0757773333', '198256789123', '1982-09-05', 44, 'Male', 'Galle', 'Fitness Coaching', 12, 98000),
('Shalini Raj', 'shalini@gmail.com', '0768884444', '199056781234', '1990-12-22', 36, 'Female', 'Batticaloa', 'Competition Training', 6, 76000),
('Imran Azeez', 'imran@gmail.com', '0789995555', '198756789111', '1987-01-30', 39, 'Male', 'Jaffna', 'Private Coaching', 9, 88000),
('Kasuni De Silva', 'kasuni@gmail.com', '0741116666', '199156789222', '1991-04-14', 35, 'Female', 'Negombo', 'Weight Management', 5, 72000);



-- ================================
-- TrainingAssignment Data
-- ================================

INSERT INTO TrainingAssignment
(AthleteID, CoachID, TrainingPlan, CurrentWeight, WeightCategory, RegisteredDate)
VALUES
(1, 1, 'Beginner', 52.5, 'Lightweight', '2026-01-10'),
(2, 2, 'Intermediate', 58.0, 'Middleweight', '2026-01-11'),
(3, 3, 'Elite', 71.2, 'Heavyweight', '2026-01-12'),
(4, 4, 'Beginner', 49.7, 'Lightweight', '2026-01-13'),
(5, 5, 'Intermediate', 66.4, 'Middleweight', '2026-01-14'),
(6, 6, 'Elite', 75.1, 'Heavyweight', '2026-01-15');



-- ================================
-- PrivateTraining Data
-- ================================

INSERT INTO PrivateTraining
(AthleteID, CoachID, TrainingHours, TotalAmount, TrainingMonth, RegisteredDate)
VALUES
(1, 1, 10, 905.00, 'January', '2026-01-10'),
(2, 2, 8, 724.00, 'January', '2026-01-11'),
(3, 3, 12, 1086.00, 'January', '2026-01-12'),
(4, 4, 6, 543.00, 'January', '2026-01-13'),
(5, 5, 9, 814.50, 'January', '2026-01-14'),
(6, 6, 7, 633.50, 'January', '2026-01-15');



-- ================================
-- Competition Data
-- ================================

INSERT INTO Competition
(CompetitionName, CoachID, StartDate, EndDate, StartTime, EndTime, Location, RegisteredDate)
VALUES
('National Judo Cup', 1, '2026-02-01', '2026-02-03', '09:00:00', '17:00:00', 'Colombo Stadium', '2026-01-10'),
('Eastern Province Championship', 2, '2026-02-05', '2026-02-06', '10:00:00', '16:00:00', 'Batticaloa Arena', '2026-01-11'),
('Youth Judo League', 3, '2026-02-10', '2026-02-12', '08:30:00', '15:30:00', 'Kandy Sports Hall', '2026-01-12'),
('Elite Fighters Tournament', 4, '2026-02-15', '2026-02-17', '09:30:00', '18:00:00', 'Galle Indoor Stadium', '2026-01-13'),
('Southern Open Championship', 5, '2026-02-20', '2026-02-21', '11:00:00', '17:30:00', 'Matara Sports Complex', '2026-01-14'),
('Interclub Judo Battle', 6, '2026-02-25', '2026-02-26', '08:00:00', '16:00:00', 'Negombo Arena', '2026-01-15');



-- ================================
-- CompetitionAssignment Data
-- ================================

INSERT INTO CompetitionAssignment
(AthleteID, CompetitionID, NumberOfCompetitions, TotalCompetitionCost, RegisteredDate)
VALUES
(1, 1, 2, 440.00, '2026-01-10'),
(2, 2, 1, 220.00, '2026-01-11'),
(3, 3, 3, 660.00, '2026-01-12'),
(4, 4, 2, 440.00, '2026-01-13'),
(5, 5, 1, 220.00, '2026-01-14'),
(6, 6, 4, 880.00, '2026-01-15');



-- ================================
-- Payments Data
-- ================================

INSERT INTO Payments
(AthleteID, TotalAmount, PaymentDate, PaymentMethod, PaymentStatus, RegisteredDate)
VALUES
(1, 1345.00, '2026-01-16', 'Cash', 'Paid', '2026-01-16'),
(2, 944.00, '2026-01-16', 'Card', 'Paid', '2026-01-16'),
(3, 1746.00, '2026-01-16', 'Online Transfer', 'Pending', '2026-01-16'),
(4, 983.00, '2026-01-16', 'Cash', 'Paid', '2026-01-16'),
(5, 1034.50, '2026-01-16', 'Card', 'Pending', '2026-01-16'),
(6, 1513.50, '2026-01-16', 'Online Transfer', 'Paid', '2026-01-16');