-- LTO Vehicle Impounding and Retrieval System Database Schema
-- MSSQL Server Database Creation Script
-- Created for accurate LTO process flow tracking

USE master;
GO

-- Create Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'LTOImpoundingDB')
BEGIN
    CREATE DATABASE LTOImpoundingDB;
END
GO

USE LTOImpoundingDB;
GO

-- =============================================
-- Users and Authentication
-- =============================================
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    ContactNumber NVARCHAR(20),
    EntityType NVARCHAR(20) NOT NULL CHECK (EntityType IN ('LTO', 'PNP', 'LGU', 'MMDA', 'LTFRB', 'TOWING', 'ADMIN')),
    LocationAssignment NVARCHAR(100), -- Barangay/City for LGU users
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    LastLoginDate DATETIME,
    CONSTRAINT CHK_Users_EntityType CHECK (EntityType IN ('LTO', 'PNP', 'LGU', 'MMDA', 'LTFRB', 'TOWING', 'ADMIN'))
);

-- =============================================
-- Vehicle Information
-- =============================================
CREATE TABLE Vehicles (
    VehicleID INT PRIMARY KEY IDENTITY(1,1),
    PlateNumber NVARCHAR(20) NOT NULL UNIQUE,
    ChassisNumber NVARCHAR(50),
    EngineNumber NVARCHAR(50),
    Make NVARCHAR(50),
    Model NVARCHAR(50),
    Color NVARCHAR(30),
    YearManufactured INT,
    VehicleType NVARCHAR(30) CHECK (VehicleType IN ('Light', 'Medium', 'Heavy', 'Motorcycle', 'PUV', 'PUJ', 'Tricycle')),
    RegistrationStatus NVARCHAR(20) CHECK (RegistrationStatus IN ('Registered', 'Unregistered', 'Expired', 'Suspended')),
    RegistrationExpiry DATE,
    IsCompanyOwned BIT DEFAULT 0,
    CompanyName NVARCHAR(100),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedDate DATETIME
);

-- =============================================
-- Vehicle Owners
-- =============================================
CREATE TABLE Owners (
    OwnerID INT PRIMARY KEY IDENTITY(1,1),
    VehicleID INT NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Address NVARCHAR(200) NOT NULL,
    ContactNumber NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100),
    GovernmentIDType NVARCHAR(50), -- Driver's License, Passport, etc.
    GovernmentIDNumber NVARCHAR(50),
    IsPrimaryOwner BIT DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (VehicleID) REFERENCES Vehicles(VehicleID)
);

-- =============================================
-- Violation Categories (Based on LTO 2025)
-- =============================================
CREATE TABLE ViolationCategories (
    ViolationCategoryID INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(50) NOT NULL,
    Description NVARCHAR(500),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);

-- Insert violation categories
INSERT INTO ViolationCategories (CategoryName, Description) VALUES
('Registration/Document Issues', 'Unregistered, expired registration, fake documents, tampered plates'),
('Vehicle Defects/Safety', 'Defective parts, smoke belching, unauthorized modifications'),
('PUV-Specific', 'No franchise/CPC, overcharging, trip cutting, PWD violations'),
('License/Driver Issues', 'No valid license, DUI, reckless driving, allowing unlicensed driver'),
('Other Serious', 'Accident involvement, illegal parking, vehicle used in crime');

-- =============================================
-- Violation Types (Specific violations with graduated penalties)
-- =============================================
CREATE TABLE ViolationTypes (
    ViolationTypeID INT PRIMARY KEY IDENTITY(1,1),
    ViolationCategoryID INT NOT NULL,
    ViolationCode NVARCHAR(20) NOT NULL UNIQUE,
    ViolationName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    Fine1stOffense DECIMAL(10,2) NOT NULL,
    Fine2ndOffense DECIMAL(10,2),
    Fine3rdOffense DECIMAL(10,2),
    Fine4thOffense DECIMAL(10,2),
    ImpoundTrigger NVARCHAR(50) CHECK (ImpoundTrigger IN ('Immediate', '2nd Offense', '3rd Offense', 'Never')),
    ImpoundDuration NVARCHAR(100), -- e.g., "Until registered", "30 days", "45 days"
    AdditionalPenalty NVARCHAR(200), -- License suspension, etc.
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (ViolationCategoryID) REFERENCES ViolationCategories(ViolationCategoryID)
);

-- Insert common violations based on LTO 2025
INSERT INTO ViolationTypes (ViolationCategoryID, ViolationCode, ViolationName, Description, Fine1stOffense, Fine2ndOffense, Fine3rdOffense, Fine4thOffense, ImpoundTrigger, ImpoundDuration, AdditionalPenalty) VALUES
(1, 'V001', 'Unregistered Motor Vehicle', 'Vehicle not registered or expired > 1 month', 12000.00, 15000.00, 20000.00, 25000.00, 'Immediate', 'Until registered (30 days if >1 month)', 'Plates confiscated'),
(1, 'V002', 'Fake OR/CR/Plate', 'Counterfeit documents or plates', 10000.00, 15000.00, 20000.00, 30000.00, 'Immediate', 'Indefinite until cleared', 'Registration suspended 1-2 years'),
(2, 'V003', 'Defective Parts', 'Faulty brakes, lights, tires', 2000.00, 5000.00, 8000.00, 12000.00, '3rd Offense', 'Until fixed (30 days)', 'Vehicle barred until inspection pass'),
(2, 'V004', 'Smoke Belching', 'Excessive smoke emissions', 2000.00, 4000.00, 6000.00, 10000.00, '3rd Offense', '1 year registration suspension', 'Mandatory emission test'),
(3, 'V005', 'No Franchise (Colorum)', 'Operating PUV without franchise', 5000.00, 10000.00, 15000.00, 20000.00, '3rd Offense', '30-45 days', 'Franchise cancellation'),
(3, 'V006', 'PWD Accessibility Violation', 'PUV not PWD compliant', 5000.00, 10000.00, 75000.00, 100000.00, '3rd Offense', '45 days', 'Franchise suspension'),
(4, 'V007', 'No Valid License', 'Driving without valid license', 3000.00, 5000.00, 10000.00, 15000.00, '3rd Offense', 'Until license obtained', 'License disqualification'),
(4, 'V008', 'DUI (Driving Under Influence)', 'Alcohol/drug impairment', 50000.00, 100000.00, 200000.00, 500000.00, 'Immediate', 'Indefinite until court order', 'License revocation + imprisonment'),
(4, 'V009', 'Reckless Driving', 'Dangerous driving behavior', 2000.00, 5000.00, 10000.00, 15000.00, '3rd Offense', '30 days', 'License suspension 3-18 months'),
(5, 'V010', 'Illegal Parking/Obstruction', 'Blocking road or illegal parking', 1000.00, 2000.00, 5000.00, 8000.00, 'Never', 'N/A', 'Vehicle towed'),
(5, 'V011', 'Involved in Accident (Unresolved)', 'Vehicle in accident, unresolved liability', 12000.00, 15000.00, 20000.00, 25000.00, 'Immediate', 'Until court resolution', 'License disqualification');

-- =============================================
-- Traffic Violation Receipts (TVRs)
-- =============================================
CREATE TABLE TrafficViolationReceipts (
    TVRID INT PRIMARY KEY IDENTITY(1,1),
    TVRNumber NVARCHAR(30) NOT NULL UNIQUE,
    VehicleID INT NOT NULL,
    ViolationTypeID INT NOT NULL,
    EnforcerUserID INT NOT NULL,
    EnforcerEntity NVARCHAR(20) NOT NULL,
    DriverName NVARCHAR(100),
    DriverLicenseNumber NVARCHAR(30),
    ViolationDate DATETIME NOT NULL DEFAULT GETDATE(),
    ViolationLocation NVARCHAR(200) NOT NULL, -- Barangay, City
    OffenseNumber INT NOT NULL CHECK (OffenseNumber BETWEEN 1 AND 10), -- 1st, 2nd, 3rd offense, etc.
    FineAmount DECIMAL(10,2) NOT NULL,
    ImpoundNotice NVARCHAR(500),
    IsImpoundable BIT NOT NULL DEFAULT 0,
    VehicleImmobilized BIT DEFAULT 0,
    Status NVARCHAR(20) CHECK (Status IN ('Issued', 'Pending Payment', 'Paid', 'Contested', 'Cancelled')),
    Notes NVARCHAR(500),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedDate DATETIME,
    FOREIGN KEY (VehicleID) REFERENCES Vehicles(VehicleID),
    FOREIGN KEY (ViolationTypeID) REFERENCES ViolationTypes(ViolationTypeID),
    FOREIGN KEY (EnforcerUserID) REFERENCES Users(UserID)
);

-- =============================================
-- Impound Yards
-- =============================================
CREATE TABLE ImpoundYards (
    ImpoundYardID INT PRIMARY KEY IDENTITY(1,1),
    YardName NVARCHAR(100) NOT NULL,
    YardCode NVARCHAR(20) NOT NULL UNIQUE,
    Address NVARCHAR(200) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    Barangay NVARCHAR(50),
    ContactNumber NVARCHAR(20),
    ManagingEntity NVARCHAR(20) CHECK (ManagingEntity IN ('LTO', 'MMDA', 'LGU', 'PRIVATE')),
    Capacity INT DEFAULT 50,
    CurrentOccupancy INT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);

-- Insert sample impound yards
INSERT INTO ImpoundYards (YardName, YardCode, Address, City, Barangay, ManagingEntity, Capacity) VALUES
('LTO Main Impound Yard - Caloocan', 'LTO-CAL-001', 'Deparo Road', 'Caloocan City', 'Deparo', 'LTO', 100),
('MMDA Central Impound - Quezon City', 'MMDA-QC-001', 'Commonwealth Avenue', 'Quezon City', 'Batasan Hills', 'MMDA', 150),
('LGU Towing Facility - Malabon', 'LGU-MAL-001', 'F. Sevilla Blvd', 'Malabon City', 'Longos', 'LGU', 50);

-- =============================================
-- Impoundment Records
-- =============================================
CREATE TABLE Impoundments (
    ImpoundmentID INT PRIMARY KEY IDENTITY(1,1),
    ImpoundNumber NVARCHAR(30) NOT NULL UNIQUE,
    TVRID INT NOT NULL,
    VehicleID INT NOT NULL,
    ImpoundYardID INT NOT NULL,
    TowingCompanyUserID INT,
    TowDate DATETIME NOT NULL DEFAULT GETDATE(),
    TowLocation NVARCHAR(200),
    TowingFee DECIMAL(10,2) NOT NULL,
    StorageFeePerDay DECIMAL(10,2) NOT NULL DEFAULT 100.00,
    VehicleConditionOnTow NVARCHAR(500), -- Inventory notes
    PhotosPath NVARCHAR(200), -- Path to vehicle photos
    ImpoundReason NVARCHAR(500),
    ExpectedReleaseDate DATE,
    ActualReleaseDate DATETIME,
    Status NVARCHAR(20) CHECK (Status IN ('Active', 'Released', 'Abandoned', 'Auctioned', 'Disposed')),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedDate DATETIME,
    FOREIGN KEY (TVRID) REFERENCES TrafficViolationReceipts(TVRID),
    FOREIGN KEY (VehicleID) REFERENCES Vehicles(VehicleID),
    FOREIGN KEY (ImpoundYardID) REFERENCES ImpoundYards(ImpoundYardID),
    FOREIGN KEY (TowingCompanyUserID) REFERENCES Users(UserID)
);

-- =============================================
-- Notifications
-- =============================================
CREATE TABLE Notifications (
    NotificationID INT PRIMARY KEY IDENTITY(1,1),
    NotificationNumber NVARCHAR(30) NOT NULL UNIQUE,
    ImpoundmentID INT NOT NULL,
    OwnerID INT NOT NULL,
    NotificationType NVARCHAR(30) CHECK (NotificationType IN ('SMS', 'Email', 'Registered Mail', 'Personal')),
    NotificationDate DATETIME NOT NULL DEFAULT GETDATE(),
    MessageContent NVARCHAR(1000),
    DeliveryStatus NVARCHAR(20) CHECK (DeliveryStatus IN ('Sent', 'Delivered', 'Failed', 'Pending')),
    ResponseReceived BIT DEFAULT 0,
    ResponseDate DATETIME,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (ImpoundmentID) REFERENCES Impoundments(ImpoundmentID),
    FOREIGN KEY (OwnerID) REFERENCES Owners(OwnerID)
);

-- =============================================
-- Settlements (Fine Payments)
-- =============================================
CREATE TABLE Settlements (
    SettlementID INT PRIMARY KEY IDENTITY(1,1),
    SettlementNumber NVARCHAR(30) NOT NULL UNIQUE,
    TVRID INT NOT NULL,
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE(),
    FineAmount DECIMAL(10,2) NOT NULL,
    PaymentAmount DECIMAL(10,2) NOT NULL,
    BalanceDue DECIMAL(10,2) DEFAULT 0,
    PaymentMethod NVARCHAR(30) CHECK (PaymentMethod IN ('Cash', 'Check', 'Credit Card', 'Debit Card', 'Bank Transfer', 'GCash', 'PayMaya')),
    ReceiptNumber NVARCHAR(30) NOT NULL UNIQUE,
    ProcessedByUserID INT NOT NULL,
    ProcessingOffice NVARCHAR(50), -- LTO Regional Office, LGU Traffic Office
    ReleaseOrderIssued BIT DEFAULT 0,
    ReleaseOrderNumber NVARCHAR(30),
    Status NVARCHAR(20) CHECK (Status IN ('Full Payment', 'Partial Payment', 'Overpaid', 'Refunded')),
    Notes NVARCHAR(500),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (TVRID) REFERENCES TrafficViolationReceipts(TVRID),
    FOREIGN KEY (ProcessedByUserID) REFERENCES Users(UserID)
);

-- =============================================
-- Vehicle Inspections (During Retrieval)
-- =============================================
CREATE TABLE VehicleInspections (
    InspectionID INT PRIMARY KEY IDENTITY(1,1),
    ImpoundmentID INT NOT NULL,
    InspectionDate DATETIME NOT NULL DEFAULT GETDATE(),
    InspectorUserID INT NOT NULL,
    HasDefects BIT DEFAULT 0,
    DefectsFound NVARCHAR(500),
    RepairsRequired NVARCHAR(500),
    RepairsCompleted BIT DEFAULT 0,
    RepairCompletionDate DATETIME,
    InspectionStatus NVARCHAR(20) CHECK (InspectionStatus IN ('Passed', 'Failed', 'Conditional Pass', 'Pending Repairs')),
    Notes NVARCHAR(500),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (ImpoundmentID) REFERENCES Impoundments(ImpoundmentID),
    FOREIGN KEY (InspectorUserID) REFERENCES Users(UserID)
);

-- =============================================
-- Retrieval Documents
-- =============================================
CREATE TABLE RetrievalDocuments (
    DocumentID INT PRIMARY KEY IDENTITY(1,1),
    ImpoundmentID INT NOT NULL,
    DocumentType NVARCHAR(50) CHECK (DocumentType IN ('Release Order', 'Government ID', 'OR/CR', 'SPA', 'Company Authorization', 'Payment Receipt', 'Inspection Certificate')),
    DocumentPath NVARCHAR(200),
    UploadedDate DATETIME NOT NULL DEFAULT GETDATE(),
    UploadedByUserID INT NOT NULL,
    IsVerified BIT DEFAULT 0,
    VerifiedByUserID INT,
    VerificationDate DATETIME,
    Notes NVARCHAR(500),
    FOREIGN KEY (ImpoundmentID) REFERENCES Impoundments(ImpoundmentID),
    FOREIGN KEY (UploadedByUserID) REFERENCES Users(UserID),
    FOREIGN KEY (VerifiedByUserID) REFERENCES Users(UserID)
);

-- =============================================
-- Retrievals
-- =============================================
CREATE TABLE Retrievals (
    RetrievalID INT PRIMARY KEY IDENTITY(1,1),
    RetrievalNumber NVARCHAR(30) NOT NULL UNIQUE,
    ImpoundmentID INT NOT NULL,
    SettlementID INT NOT NULL,
    RetrievalDate DATETIME NOT NULL DEFAULT GETDATE(),
    RetrieverName NVARCHAR(100) NOT NULL,
    RelationshipToOwner NVARCHAR(50), -- Owner, Authorized Representative
    GovernmentIDType NVARCHAR(50),
    GovernmentIDNumber NVARCHAR(50),
    TotalTowingFee DECIMAL(10,2) NOT NULL,
    TotalStorageFee DECIMAL(10,2) NOT NULL,
    TotalFeesCollected DECIMAL(10,2) NOT NULL,
    DaysImpounded INT NOT NULL,
    InspectionID INT,
    InventorySigned BIT DEFAULT 0,
    InventorySignDate DATETIME,
    ProcessedByUserID INT NOT NULL,
    VehicleConditionOnRelease NVARCHAR(500),
    Status NVARCHAR(20) CHECK (Status IN ('Released', 'Pending Documents', 'Pending Payment', 'Pending Repairs')),
    Notes NVARCHAR(500),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (ImpoundmentID) REFERENCES Impoundments(ImpoundmentID),
    FOREIGN KEY (SettlementID) REFERENCES Settlements(SettlementID),
    FOREIGN KEY (InspectionID) REFERENCES VehicleInspections(InspectionID),
    FOREIGN KEY (ProcessedByUserID) REFERENCES Users(UserID)
);

-- =============================================
-- Post-Retrieval Compliance Tracking
-- =============================================
CREATE TABLE PostRetrievalCompliance (
    ComplianceID INT PRIMARY KEY IDENTITY(1,1),
    RetrievalID INT NOT NULL,
    ComplianceType NVARCHAR(50) CHECK (ComplianceType IN ('Vehicle Registration', 'License Renewal', 'Defect Repair', 'Franchise Acquisition', 'Other')),
    ComplianceDeadline DATE NOT NULL,
    ComplianceStatus NVARCHAR(20) CHECK (ComplianceStatus IN ('Pending', 'Completed', 'Overdue', 'Non-Compliant')),
    CompletionDate DATETIME,
    Notes NVARCHAR(500),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedDate DATETIME,
    FOREIGN KEY (RetrievalID) REFERENCES Retrievals(RetrievalID)
);

-- =============================================
-- Audit Log
-- =============================================
CREATE TABLE AuditLog (
    AuditID INT PRIMARY KEY IDENTITY(1,1),
    TableName NVARCHAR(50) NOT NULL,
    RecordID INT NOT NULL,
    Action NVARCHAR(20) CHECK (Action IN ('INSERT', 'UPDATE', 'DELETE', 'VIEW')),
    UserID INT NOT NULL,
    UserEntityType NVARCHAR(20),
    ActionDate DATETIME NOT NULL DEFAULT GETDATE(),
    OldValue NVARCHAR(MAX),
    NewValue NVARCHAR(MAX),
    IPAddress NVARCHAR(50),
    MachineName NVARCHAR(100),
    FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- =============================================
-- Create Indexes for Performance
-- =============================================
CREATE INDEX IX_Vehicles_PlateNumber ON Vehicles(PlateNumber);
CREATE INDEX IX_TVR_VehicleID ON TrafficViolationReceipts(VehicleID);
CREATE INDEX IX_TVR_Status ON TrafficViolationReceipts(Status);
CREATE INDEX IX_Impoundments_Status ON Impoundments(Status);
CREATE INDEX IX_Impoundments_VehicleID ON Impoundments(VehicleID);
CREATE INDEX IX_Settlements_TVRID ON Settlements(TVRID);
CREATE INDEX IX_Retrievals_ImpoundmentID ON Retrievals(ImpoundmentID);
CREATE INDEX IX_AuditLog_TableRecordDate ON AuditLog(TableName, RecordID, ActionDate);

-- =============================================
-- Create Views for Common Queries
-- =============================================
CREATE VIEW vw_ActiveImpoundments AS
SELECT 
    i.ImpoundmentID,
    i.ImpoundNumber,
    v.PlateNumber,
    v.Make,
    v.Model,
    o.FullName AS OwnerName,
    o.ContactNumber,
    tvr.TVRNumber,
    vt.ViolationName,
    i.TowDate,
    DATEDIFF(DAY, i.TowDate, GETDATE()) AS DaysImpounded,
    i.TowingFee,
    i.StorageFeePerDay,
    (i.TowingFee + (DATEDIFF(DAY, i.TowDate, GETDATE()) * i.StorageFeePerDay)) AS TotalFees,
    iy.YardName,
    i.Status
FROM Impoundments i
INNER JOIN Vehicles v ON i.VehicleID = v.VehicleID
INNER JOIN Owners o ON v.VehicleID = o.VehicleID AND o.IsPrimaryOwner = 1
INNER JOIN TrafficViolationReceipts tvr ON i.TVRID = tvr.TVRID
INNER JOIN ViolationTypes vt ON tvr.ViolationTypeID = vt.ViolationTypeID
INNER JOIN ImpoundYards iy ON i.ImpoundYardID = iy.ImpoundYardID
WHERE i.Status = 'Active';
GO

CREATE VIEW vw_PendingPayments AS
SELECT 
    tvr.TVRID,
    tvr.TVRNumber,
    v.PlateNumber,
    vt.ViolationName,
    tvr.ViolationDate,
    tvr.FineAmount,
    ISNULL(s.PaymentAmount, 0) AS PaidAmount,
    (tvr.FineAmount - ISNULL(s.PaymentAmount, 0)) AS BalanceDue,
    tvr.Status,
    o.FullName AS OwnerName,
    o.ContactNumber
FROM TrafficViolationReceipts tvr
INNER JOIN Vehicles v ON tvr.VehicleID = v.VehicleID
INNER JOIN ViolationTypes vt ON tvr.ViolationTypeID = vt.ViolationTypeID
LEFT JOIN Owners o ON v.VehicleID = o.VehicleID AND o.IsPrimaryOwner = 1
LEFT JOIN Settlements s ON tvr.TVRID = s.TVRID
WHERE tvr.Status IN ('Issued', 'Pending Payment');
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- SP: Get Violation History for a Vehicle (for graduated penalties)
CREATE PROCEDURE sp_GetViolationHistory
    @PlateNumber NVARCHAR(20),
    @ViolationCode NVARCHAR(20)
AS
BEGIN
    SELECT 
        tvr.TVRID,
        tvr.TVRNumber,
        tvr.ViolationDate,
        tvr.OffenseNumber,
        tvr.FineAmount,
        tvr.Status
    FROM TrafficViolationReceipts tvr
    INNER JOIN Vehicles v ON tvr.VehicleID = v.VehicleID
    INNER JOIN ViolationTypes vt ON tvr.ViolationTypeID = vt.ViolationTypeID
    WHERE v.PlateNumber = @PlateNumber 
    AND vt.ViolationCode = @ViolationCode
    ORDER BY tvr.ViolationDate DESC;
END
GO

-- SP: Calculate Retrieval Fees
CREATE PROCEDURE sp_CalculateRetrievalFees
    @ImpoundmentID INT,
    @TotalFees DECIMAL(10,2) OUTPUT,
    @DaysImpounded INT OUTPUT
AS
BEGIN
    SELECT 
        @TotalFees = TowingFee + (DATEDIFF(DAY, TowDate, GETDATE()) * StorageFeePerDay),
        @DaysImpounded = DATEDIFF(DAY, TowDate, GETDATE())
    FROM Impoundments
    WHERE ImpoundmentID = @ImpoundmentID;
END
GO

-- SP: Get Dashboard Statistics
CREATE PROCEDURE sp_GetDashboardStatistics
    @StartDate DATE = NULL,
    @EndDate DATE = NULL
AS
BEGIN
    IF @StartDate IS NULL SET @StartDate = DATEADD(MONTH, -1, GETDATE());
    IF @EndDate IS NULL SET @EndDate = GETDATE();

    -- TVRs Issued
    SELECT 
        COUNT(*) AS TotalTVRs,
        SUM(FineAmount) AS TotalFines,
        EnforcerEntity,
        Status
    FROM TrafficViolationReceipts
    WHERE ViolationDate BETWEEN @StartDate AND @EndDate
    GROUP BY EnforcerEntity, Status;

    -- Active Impoundments
    SELECT 
        COUNT(*) AS TotalActiveImpoundments,
        AVG(DATEDIFF(DAY, TowDate, GETDATE())) AS AvgDaysImpounded
    FROM Impoundments
    WHERE Status = 'Active';

    -- Revenue Collection
    SELECT 
        SUM(PaymentAmount) AS TotalRevenueCollected,
        PaymentMethod,
        COUNT(*) AS TransactionCount
    FROM Settlements
    WHERE PaymentDate BETWEEN @StartDate AND @EndDate
    GROUP BY PaymentMethod;

    -- Top Violations
    SELECT TOP 10
        vt.ViolationName,
        COUNT(*) AS ViolationCount,
        SUM(tvr.FineAmount) AS TotalFines
    FROM TrafficViolationReceipts tvr
    INNER JOIN ViolationTypes vt ON tvr.ViolationTypeID = vt.ViolationTypeID
    WHERE tvr.ViolationDate BETWEEN @StartDate AND @EndDate
    GROUP BY vt.ViolationName
    ORDER BY ViolationCount DESC;
END
GO

-- =============================================
-- Insert Default Admin User
-- =============================================
-- Password: Admin123! (Hashed - In production use proper hashing like BCrypt)
INSERT INTO Users (Username, PasswordHash, FullName, Email, EntityType, IsActive) VALUES
('admin', 'AQAAAAEAACcQAAAAEOVWy8jGnYc8Q3q7MwYFvbLXgZZ9YJqvM9XKj2L8pQwRnHxT5kFsNw==', 'System Administrator', 'admin@lto.gov.ph', 'ADMIN', 1),
('lto.officer', 'LTO123Pass', 'Juan Dela Cruz', 'juan@lto.gov.ph', 'LTO', 1),
('pnp.enforcer', 'PNP123Pass', 'Pedro Santos', 'pedro@pnp.gov.ph', 'PNP', 1),
('lgu.enforcer', 'LGU123Pass', 'Maria Garcia', 'maria@caloocan.gov.ph', 'LGU', 1),
('mmda.enforcer', 'MMDA123Pass', 'Jose Reyes', 'jose@mmda.gov.ph', 'MMDA', 1);

GO

PRINT 'LTO Impounding Database Schema Created Successfully!';
PRINT 'Database: LTOImpoundingDB';
PRINT 'Default Users Created. Please change passwords immediately.';
