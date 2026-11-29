PRAGMA foreign_keys = ON;
BEGIN IMMEDIATE;

CREATE TABLE IF NOT EXISTS Rooms (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Number TEXT NOT NULL UNIQUE,
    Capacity INTEGER NOT NULL CHECK (Capacity > 0),
    Equipment TEXT NOT NULL
);

INSERT OR IGNORE INTO Rooms (Id, Number, Capacity, Equipment) VALUES
    (1, '101', 24, 'Доска, телевизор'),
    (2, '102', 30, 'Проектор, доска'),
    (3, '201', 60, 'Проектор, микрофон, доска'),
    (4, '202', 20, 'Компьютеры, проектор'),
    (5, '301', 90, 'Проектор, микрофон'),
    (6, '305', 40, 'Интерактивная доска, проектор');

COMMIT;
