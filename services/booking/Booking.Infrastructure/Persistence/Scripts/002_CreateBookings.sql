CREATE TABLE dbo.Bookings
(
    Id uniqueidentifier NOT NULL PRIMARY KEY,
    CustomerId uniqueidentifier NOT NULL,
    HotelId uniqueidentifier NOT NULL,
    RoomId uniqueidentifier NOT NULL,
    CheckIn date NOT NULL,
    CheckOut date NOT NULL,
    GuestsCount int NOT NULL,
    PricePerNight decimal(18, 2) NOT NULL,
    TotalPrice decimal(18, 2) NOT NULL,
    Currency char(3) NOT NULL,
    Status int NOT NULL,
    CreatedAt datetimeoffset NOT NULL,
    SubmittedAt datetimeoffset NULL,
    ReservationExpiresAt datetimeoffset NULL,

    CONSTRAINT CK_Bookings_Dates
        CHECK (CheckOut > CheckIn),

    CONSTRAINT CK_Bookings_GuestsCount
        CHECK (GuestsCount >= 1),

    CONSTRAINT CK_Bookings_Status
        CHECK (Status IN (1, 2, 3, 4)),

    CONSTRAINT CK_Bookings_Prices
        CHECK (PricePerNight > 0 AND TotalPrice > 0),

    CONSTRAINT CK_Bookings_StatusTimestamps
        CHECK (
            (
                Status IN (1, 3)
                    AND SubmittedAt IS NULL
                    AND ReservationExpiresAt IS NULL
                )
                OR
            (
                Status IN (2, 3, 4)
                    AND SubmittedAt IS NOT NULL
                    AND ReservationExpiresAt IS NOT NULL
                    AND SubmittedAt >= CreatedAt
                    AND ReservationExpiresAt > SubmittedAt
                )
            )
);