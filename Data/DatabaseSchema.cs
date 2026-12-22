using Microsoft.EntityFrameworkCore;

namespace GoTrip.Data
{
    // Adds the Users table and user columns when the database was created before login existed.
    public static class DatabaseSchema
    {
        public static void Upgrade(GoTripContext db)
        {
            // Each command runs on its own, because SQL Server checks column names
            // before a batch starts.
            db.Database.ExecuteSqlRaw(@"
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        FullName nvarchar(50) NOT NULL,
        Email nvarchar(80) NOT NULL,
        PasswordHash nvarchar(500) NOT NULL,
        CreatedAt datetime2 NOT NULL
    );
    CREATE UNIQUE INDEX IX_Users_Email ON dbo.Users(Email);
END");

            db.Database.ExecuteSqlRaw(@"
IF COL_LENGTH('dbo.Favorites', 'UserId') IS NULL
    ALTER TABLE dbo.Favorites ADD UserId int NULL;");

            db.Database.ExecuteSqlRaw(@"
IF COL_LENGTH('dbo.Favorites', 'GuestId') IS NOT NULL
    ALTER TABLE dbo.Favorites ALTER COLUMN GuestId nvarchar(80) NULL;");

            db.Database.ExecuteSqlRaw(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Favorites_GuestId_DestinationId' AND object_id = OBJECT_ID('dbo.Favorites'))
    DROP INDEX IX_Favorites_GuestId_DestinationId ON dbo.Favorites;");

            db.Database.ExecuteSqlRaw(@"
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Favorites_UserId_DestinationId' AND object_id = OBJECT_ID('dbo.Favorites'))
    CREATE UNIQUE INDEX IX_Favorites_UserId_DestinationId ON dbo.Favorites(UserId, DestinationId) WHERE UserId IS NOT NULL;");

            db.Database.ExecuteSqlRaw(@"
IF COL_LENGTH('dbo.Trips', 'UserId') IS NULL
    ALTER TABLE dbo.Trips ADD UserId int NULL;");

            db.Database.ExecuteSqlRaw(@"
IF COL_LENGTH('dbo.Trips', 'GuestId') IS NOT NULL
    ALTER TABLE dbo.Trips ALTER COLUMN GuestId nvarchar(80) NULL;");
        }
    }
}
