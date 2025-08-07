# E-Government System Database Design

CREATE TABLE Users (
    Id NVARCHAR(450) PRIMARY KEY,
    UserName NVARCHAR(256) NOT NULL,
    Email NVARCHAR(256) NOT NULL,
    EmailConfirmed BIT NOT NULL,
    PhoneNumber NVARCHAR(MAX) NULL,
    PhoneNumberConfirmed BIT NOT NULL,
    TwoFactorEnabled BIT NOT NULL,
    LockoutEnd DATETIMEOFFSET NULL,
    LockoutEnabled BIT NOT NULL,
    AccessFailedCount INT NOT NULL,
    FirstName NVARCHAR(100) NULL,
    LastName NVARCHAR(100) NULL,
    DateOfBirth DATE NULL,
    NationalId NVARCHAR(50) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastModifiedAt DATETIME2 NULL
);
GO


CREATE TABLE Roles (
    Id NVARCHAR(450) PRIMARY KEY,
    Name NVARCHAR(256) NOT NULL,
    NormalizedName NVARCHAR(256) NULL,
    Description NVARCHAR(MAX) NULL
);
GO

CREATE TABLE UserRoles (
    UserId NVARCHAR(450) NOT NULL,
    RoleId NVARCHAR(450) NOT NULL,
    PRIMARY KEY (UserId, RoleId),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE
);
GO


CREATE TABLE ServiceCategories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    ParentCategoryId INT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastModifiedAt DATETIME2 NULL,
    FOREIGN KEY (ParentCategoryId) REFERENCES ServiceCategories(Id)
);
GO

CREATE TABLE Services (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    CategoryId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    RequiresDocumentation BIT NOT NULL DEFAULT 0,
    RequiresPayment BIT NOT NULL DEFAULT 0,
    EstimatedProcessingDays INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastModifiedAt DATETIME2 NULL,
    FOREIGN KEY (CategoryId) REFERENCES ServiceCategories(Id)
);
GO

CREATE TABLE Applications (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId NVARCHAR(450) NOT NULL,
    ServiceId INT NOT NULL,
    Status NVARCHAR(50) NOT NULL, -- Draft, Submitted, InReview, Approved, Rejected, Completed
    ReferenceNumber NVARCHAR(50) NOT NULL,
    SubmissionDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    CompletionDate DATETIME2 NULL,
    Notes NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastModifiedAt DATETIME2 NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (ServiceId) REFERENCES Services(Id)
);
GO


CREATE TABLE ApplicationDocuments (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    ApplicationId UNIQUEIDENTIFIER NOT NULL,
    DocumentType NVARCHAR(100) NOT NULL,
    FileName NVARCHAR(255) NOT NULL,
    FilePath NVARCHAR(MAX) NOT NULL,
    FileSize BIGINT NOT NULL,
    ContentType NVARCHAR(100) NOT NULL,
    UploadDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(50) NOT NULL, -- Pending, Verified, Rejected
    VerificationNotes NVARCHAR(MAX) NULL,
    VerifiedBy NVARCHAR(450) NULL,
    VerifiedAt DATETIME2 NULL,
    FOREIGN KEY (ApplicationId) REFERENCES Applications(Id) ON DELETE CASCADE,
    FOREIGN KEY (VerifiedBy) REFERENCES Users(Id)
);
GO

CREATE TABLE Payments (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    ApplicationId UNIQUEIDENTIFIER NOT NULL,
    Amount DECIMAL(18, 2) NOT NULL,
    Currency NVARCHAR(3) NOT NULL DEFAULT 'USD',
    PaymentMethod NVARCHAR(50) NOT NULL,
    Status NVARCHAR(50) NOT NULL, -- Pending, Completed, Failed, Refunded
    TransactionId NVARCHAR(100) NULL,
    PaymentDate DATETIME2 NULL,
    PaymentDetails NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastModifiedAt DATETIME2 NULL,
    FOREIGN KEY (ApplicationId) REFERENCES Applications(Id)
);
GO

INSERT INTO Roles (Id, Name, NormalizedName, Description) VALUES
(NEWID(), 'Admin', 'ADMIN', 'System Administrator with full access'),
(NEWID(), 'Employee', 'EMPLOYEE', 'Government employee processing applications'),
(NEWID(), 'Citizen', 'CITIZEN', 'Regular citizen user'),
(NEWID(), 'Business', 'BUSINESS', 'Business account');

GO

-- First insert parent categories
INSERT INTO ServiceCategories (Name, Description, ParentCategoryId, IsActive) VALUES
('Civil Services', 'Government services for citizens', NULL, 1),
('Business Services', 'Services for businesses and organizations', NULL, 1),
('Property', 'Property and real estate services', NULL, 1);

-- Then insert subcategories
DECLARE @civilId INT, @businessId INT, @propertyId INT;
SELECT @civilId = SCOPE_IDENTITY() - 2;
SELECT @businessId = SCOPE_IDENTITY() - 1;
SELECT @propertyId = SCOPE_IDENTITY();

-- Civil subcategories
INSERT INTO ServiceCategories (Name, Description, ParentCategoryId, IsActive) VALUES
('Identity Documents', 'Passports, ID cards, etc.', @civilId, 1),
('Marriage & Family', 'Marriage, birth, death certificates', @civilId, 1),
('Social Services', 'Social benefits and support', @civilId, 1);

-- Business subcategories
INSERT INTO ServiceCategories (Name, Description, ParentCategoryId, IsActive) VALUES
('Business Registration', 'New business registration', @businessId, 1),
('Licenses', 'Business licenses and permits', @businessId, 1),
('Tax Services', 'Business tax services', @businessId, 1);

-- Property subcategories
INSERT INTO ServiceCategories (Name, Description, ParentCategoryId, IsActive) VALUES
('Property Registration', 'Register new properties', @propertyId, 1),
('Land Records', 'Land ownership records', @propertyId, 1),
('Building Permits', 'Construction and renovation permits', @propertyId, 1);
GO

-- User indexes
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_NationalId ON Users(NationalId);
GO

-- Application indexes
CREATE INDEX IX_Applications_UserId ON Applications(UserId);
CREATE INDEX IX_Applications_ServiceId ON Applications(ServiceId);
CREATE INDEX IX_Applications_Status ON Applications(Status);
CREATE INDEX IX_Applications_ReferenceNumber ON Applications(ReferenceNumber);

-- Document indexes
CREATE INDEX IX_ApplicationDocuments_ApplicationId ON ApplicationDocuments(ApplicationId);

-- Payment indexes
CREATE INDEX IX_Payments_ApplicationId ON Payments(ApplicationId);
CREATE INDEX IX_Payments_Status ON Payments(Status);

GO

CREATE OR ALTER PROCEDURE sp_GetUserApplications
    @UserId NVARCHAR(450),
    @Status NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.Id, 
        a.ReferenceNumber,
        s.Name AS ServiceName,
        sc.Name AS CategoryName,
        a.Status,
        a.SubmissionDate,
        a.CompletionDate
    FROM 
        Applications a
        INNER JOIN Services s ON a.ServiceId = s.Id
        INNER JOIN ServiceCategories sc ON s.CategoryId = sc.Id
    WHERE 
        a.UserId = @UserId
        AND (@Status IS NULL OR a.Status = @Status)
    ORDER BY 
        a.SubmissionDate DESC;
END
GO

CREATE OR ALTER PROCEDURE sp_GetApplicationDetails
    @ApplicationId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Application details
    SELECT 
        a.*,
        s.Name AS ServiceName,
        s.Description AS ServiceDescription,
        sc.Name AS CategoryName,
        u.Email,
        u.PhoneNumber,
        u.FirstName + ' ' + u.LastName AS UserFullName
    FROM 
        Applications a
        INNER JOIN Services s ON a.ServiceId = s.Id
        INNER JOIN ServiceCategories sc ON s.CategoryId = sc.Id
        INNER JOIN Users u ON a.UserId = u.Id
    WHERE 
        a.Id = @ApplicationId;
        
    -- Application documents
    SELECT 
        Id, 
        DocumentType, 
        FileName, 
        FileSize, 
        UploadDate, 
        Status,
        VerificationNotes
    FROM 
        ApplicationDocuments
    WHERE 
        ApplicationId = @ApplicationId
    ORDER BY 
        UploadDate DESC;
        
    -- Payment information
    SELECT * 
    FROM 
        Payments
    WHERE 
        ApplicationId = @ApplicationId
    ORDER BY 
        CreatedAt DESC;
END
GO

-- Create database roles
CREATE ROLE db_egov_read;
CREATE ROLE db_egov_write;
CREATE ROLE db_egov_admin;

-- Grant read permissions
GRANT SELECT ON SCHEMA::dbo TO db_egov_read;

-- Grant write permissions
GRANT INSERT, UPDATE, DELETE ON SCHEMA::dbo TO db_egov_write;

-- Grant admin permissions (includes DDL operations)
GRANT CONTROL ON DATABASE::[E-Gov-DB] TO db_egov_admin;

-- Create application user
CREATE LOGIN egov_app WITH PASSWORD = 'YourStrong@Passw0rd';
CREATE USER egov_app FOR LOGIN egov_app;

-- Add user to roles
ALTER ROLE db_egov_read ADD MEMBER egov_app;
ALTER ROLE db_egov_write ADD MEMBER egov_app;

