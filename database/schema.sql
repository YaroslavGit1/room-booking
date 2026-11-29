PRAGMA foreign_keys = ON;
BEGIN IMMEDIATE;

CREATE TABLE IF NOT EXISTS Rooms (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Number TEXT NOT NULL UNIQUE,
    Capacity INTEGER NOT NULL CHECK (Capacity > 0),
    Equipment TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Bookings (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    RoomId INTEGER NOT NULL REFERENCES Rooms(Id),
    TeacherName TEXT NOT NULL CHECK (length(trim(TeacherName)) BETWEEN 1 AND 100),
    Date TEXT NOT NULL,
    StartTime TEXT NOT NULL,
    EndTime TEXT NOT NULL,
    CHECK (StartTime < EndTime)
);

CREATE INDEX IF NOT EXISTS IX_Bookings_Room_Date ON Bookings (RoomId, Date);

CREATE TRIGGER IF NOT EXISTS PreventOverlappingBookings
BEFORE INSERT ON Bookings
WHEN EXISTS (
    SELECT 1 FROM Bookings
    WHERE RoomId = NEW.RoomId AND Date = NEW.Date
      AND NEW.StartTime < EndTime AND NEW.EndTime > StartTime
)
BEGIN
    SELECT RAISE(ABORT, 'BOOKING_CONFLICT');
END;

INSERT OR IGNORE INTO Rooms (Id, Number, Capacity, Equipment) VALUES
    (1, '101', 24, 'Доска, телевизор'),
    (2, '102', 30, 'Проектор, доска'),
    (3, '201', 60, 'Проектор, микрофон, доска'),
    (4, '202', 20, 'Компьютеры, проектор'),
    (5, '301', 90, 'Проектор, микрофон'),
    (6, '305', 40, 'Интерактивная доска, проектор');

COMMIT;
