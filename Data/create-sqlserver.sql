-- Creates the GoTrip tables on SQL Server if they are not there yet.
-- The website also creates these tables on first run.

IF OBJECT_ID('dbo.Destinations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Destinations (
        Id nvarchar(50) NOT NULL PRIMARY KEY,
        Name nvarchar(80) NOT NULL,
        Country nvarchar(80) NOT NULL,
        Region nvarchar(40) NULL,
        Type nvarchar(40) NULL,
        Budget nvarchar(40) NULL,
        DailyBudget int NOT NULL,
        ImageKey nvarchar(200) NULL,
        Description nvarchar(400) NULL,
        Highlights nvarchar(400) NULL
    );
END

IF OBJECT_ID('dbo.Activities', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Activities (
        Id nvarchar(50) NOT NULL PRIMARY KEY,
        DestinationId nvarchar(50) NOT NULL,
        Name nvarchar(120) NOT NULL,
        Category nvarchar(40) NULL,
        Duration nvarchar(40) NULL,
        Price int NOT NULL,
        Description nvarchar(400) NULL,
        ImageKey nvarchar(250) NULL,
        CONSTRAINT FK_Activities_Destinations FOREIGN KEY (DestinationId) REFERENCES dbo.Destinations(Id)
    );
END

IF OBJECT_ID('dbo.Flights', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Flights (
        Id nvarchar(50) NOT NULL PRIMARY KEY,
        DestinationId nvarchar(50) NOT NULL,
        Airline nvarchar(80) NULL,
        Code nvarchar(40) NULL,
        FromCity nvarchar(80) NULL,
        ToCity nvarchar(80) NULL,
        Depart nvarchar(20) NULL,
        Arrive nvarchar(20) NULL,
        Duration nvarchar(20) NULL,
        Stops nvarchar(40) NULL,
        Price int NOT NULL,
        ImageUrl nvarchar(400) NULL,
        CONSTRAINT FK_Flights_Destinations FOREIGN KEY (DestinationId) REFERENCES dbo.Destinations(Id)
    );
END

IF OBJECT_ID('dbo.Hotels', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Hotels (
        Id nvarchar(50) NOT NULL PRIMARY KEY,
        DestinationId nvarchar(50) NOT NULL,
        Name nvarchar(120) NOT NULL,
        City nvarchar(80) NULL,
        Stars int NOT NULL,
        Price int NOT NULL,
        Rating float NOT NULL,
        Tag nvarchar(40) NULL,
        ImageUrl nvarchar(400) NULL,
        Features nvarchar(200) NULL,
        CONSTRAINT FK_Hotels_Destinations FOREIGN KEY (DestinationId) REFERENCES dbo.Destinations(Id)
    );
END

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName nvarchar(50) NOT NULL,
        Email nvarchar(80) NOT NULL,
        PasswordHash nvarchar(500) NOT NULL,
        CreatedAt datetime2 NOT NULL
    );
    CREATE UNIQUE INDEX IX_Users_Email ON dbo.Users(Email);
END

IF OBJECT_ID('dbo.Favorites', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Favorites (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId int NOT NULL,
        DestinationId nvarchar(50) NOT NULL,
        CONSTRAINT FK_Favorites_Destinations FOREIGN KEY (DestinationId) REFERENCES dbo.Destinations(Id)
    );
    CREATE UNIQUE INDEX IX_Favorites_UserId_DestinationId ON dbo.Favorites(UserId, DestinationId);
END

IF OBJECT_ID('dbo.ContactMessages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContactMessages (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name nvarchar(max) NOT NULL,
        Email nvarchar(max) NOT NULL,
        Phone nvarchar(max) NULL,
        Subject nvarchar(80) NOT NULL,
        Message nvarchar(max) NOT NULL,
        CreatedAt datetime2 NOT NULL
    );
END

IF OBJECT_ID('dbo.Trips', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Trips (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId int NOT NULL,
        DestinationId nvarchar(50) NOT NULL,
        FlightId nvarchar(50) NULL,
        HotelId nvarchar(50) NULL,
        StartDate datetime2 NOT NULL,
        EndDate datetime2 NOT NULL,
        Travelers int NOT NULL,
        CreatedAt datetime2 NOT NULL,
        CONSTRAINT FK_Trips_Destinations FOREIGN KEY (DestinationId) REFERENCES dbo.Destinations(Id),
        CONSTRAINT FK_Trips_Flights FOREIGN KEY (FlightId) REFERENCES dbo.Flights(Id),
        CONSTRAINT FK_Trips_Hotels FOREIGN KEY (HotelId) REFERENCES dbo.Hotels(Id)
    );
END

IF OBJECT_ID('dbo.TripActivities', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TripActivities (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TripId int NOT NULL,
        ActivityId nvarchar(50) NOT NULL,
        DayNumber int NOT NULL,
        CONSTRAINT FK_TripActivities_Trips FOREIGN KEY (TripId) REFERENCES dbo.Trips(Id),
        CONSTRAINT FK_TripActivities_Activities FOREIGN KEY (ActivityId) REFERENCES dbo.Activities(Id)
    );
END
