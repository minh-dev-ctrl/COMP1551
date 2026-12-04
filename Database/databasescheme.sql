USE master;
GO

-- Drop the old database if it exists, so the script can be re-run safely
IF DB_ID(N'FestivalDB') IS NOT NULL
BEGIN
    ALTER DATABASE FestivalDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FestivalDB;
END
GO

CREATE DATABASE FestivalDB;
GO

USE FestivalDB;
GO

/*Table: Person (common fields for all roles)*/
CREATE TABLE Person (
    PersonID  INT IDENTITY(1,1) NOT NULL,        -- auto-increment primary key
    Name      NVARCHAR(100)     NOT NULL,
    Telephone VARCHAR(20)       NOT NULL,
    Email     NVARCHAR(150)     NOT NULL,
    Role      VARCHAR(10)       NOT NULL,

    CONSTRAINT PK_Person PRIMARY KEY (PersonID),
    -- Rule: cannot add a person if the email already exists
    CONSTRAINT UQ_Person_Email UNIQUE (Email),
    CONSTRAINT CK_Person_Role CHECK (Role IN ('Performer', 'Crew', 'Vendor')),
    -- Name must not be empty or only spaces
    CONSTRAINT CK_Person_Name CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);
GO

/*Performer (1-to-1 with Person)*/
CREATE TABLE Performer (
    PersonID INT           NOT NULL,              -- PK and FK at the same time
    Fee      DECIMAL(10,2) NOT NULL,

    CONSTRAINT PK_Performer PRIMARY KEY (PersonID),
    CONSTRAINT FK_Performer_Person FOREIGN KEY (PersonID)
        REFERENCES Person(PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Performer_Fee CHECK (Fee >= 0)
);
GO

/*Genre + link table (many-to-many)*/
CREATE TABLE Genre (
    GenreID   INT IDENTITY(1,1) NOT NULL,
    GenreName NVARCHAR(50)      NOT NULL,

    CONSTRAINT PK_Genre PRIMARY KEY (GenreID),
    CONSTRAINT UQ_Genre_Name UNIQUE (GenreName)
);
GO

CREATE TABLE PerformerGenre (
    PersonID INT NOT NULL,
    GenreID  INT NOT NULL,

    -- Composite PK prevents the same genre being added twice to one performer
    CONSTRAINT PK_PerformerGenre PRIMARY KEY (PersonID, GenreID),
    CONSTRAINT FK_PerformerGenre_Performer FOREIGN KEY (PersonID)
        REFERENCES Performer(PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_PerformerGenre_Genre FOREIGN KEY (GenreID)
        REFERENCES Genre(GenreID)
);
GO

/*Crew (1-to-1 with Person)*/
CREATE TABLE Crew (
    PersonID       INT           NOT NULL,
    HourlyRate     DECIMAL(8,2)  NOT NULL,
    EmploymentType VARCHAR(8)    NOT NULL,
    WeeklyHours    INT           NOT NULL,

    CONSTRAINT PK_Crew PRIMARY KEY (PersonID),
    CONSTRAINT FK_Crew_Person FOREIGN KEY (PersonID)
        REFERENCES Person(PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Crew_Rate CHECK (HourlyRate > 0),
    CONSTRAINT CK_Crew_Type CHECK (EmploymentType IN ('FullTime', 'PartTime')),
    -- FullTime: 25-40 hours, PartTime: 1-24 hours
    CONSTRAINT CK_Crew_Hours CHECK (
        (EmploymentType = 'FullTime' AND WeeklyHours BETWEEN 25 AND 40) OR
        (EmploymentType = 'PartTime' AND WeeklyHours BETWEEN 1 AND 24)
    )
);
GO

/*Vendor (1-to-1 with Person)*/
CREATE TABLE Vendor (
    PersonID     INT           NOT NULL,
    BusinessName NVARCHAR(100) NOT NULL,          -- stall / company name

    CONSTRAINT PK_Vendor PRIMARY KEY (PersonID),
    CONSTRAINT FK_Vendor_Person FOREIGN KEY (PersonID)
        REFERENCES Person(PersonID) ON DELETE CASCADE,
    CONSTRAINT CK_Vendor_BusinessName CHECK (LEN(LTRIM(RTRIM(BusinessName))) > 0)
);
GO

/*ProductCategory + link table (many-to-many)*/
CREATE TABLE ProductCategory (
    CategoryID   INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(50)      NOT NULL,

    CONSTRAINT PK_ProductCategory PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_ProductCategory_Name UNIQUE (CategoryName)
);
GO

CREATE TABLE VendorCategory (
    PersonID   INT NOT NULL,
    CategoryID INT NOT NULL,

    CONSTRAINT PK_VendorCategory PRIMARY KEY (PersonID, CategoryID),
    CONSTRAINT FK_VendorCategory_Vendor FOREIGN KEY (PersonID)
        REFERENCES Vendor(PersonID) ON DELETE CASCADE,
    CONSTRAINT FK_VendorCategory_Category FOREIGN KEY (CategoryID)
        REFERENCES ProductCategory(CategoryID)
);
GO