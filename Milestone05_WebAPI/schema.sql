CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY,
    Username     TEXT NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash TEXT NOT NULL,
    Salt         TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Tournaments (
    Id      INTEGER PRIMARY KEY,
    OwnerId INTEGER NOT NULL,
    Name    TEXT NOT NULL COLLATE NOCASE,
    Sport   TEXT NOT NULL,
    UNIQUE (OwnerId, Name),
    FOREIGN KEY (OwnerId) REFERENCES Users(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Teams (
    TournamentId INTEGER NOT NULL,
    Id           INTEGER NOT NULL,
    Name         TEXT NOT NULL COLLATE NOCASE,
    PRIMARY KEY (TournamentId, Id),
    UNIQUE (TournamentId, Name),
    FOREIGN KEY (TournamentId) REFERENCES Tournaments(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Matches (
    TournamentId INTEGER NOT NULL,
    Id           INTEGER NOT NULL,
    HomeTeamId   INTEGER NOT NULL,
    AwayTeamId   INTEGER NOT NULL,
    HomeScore    INTEGER NOT NULL CHECK (HomeScore >= 0),
    AwayScore    INTEGER NOT NULL CHECK (AwayScore >= 0),
    PlayedOn     TEXT NOT NULL,
    PRIMARY KEY (TournamentId, Id),
    CHECK (HomeTeamId <> AwayTeamId),
    FOREIGN KEY (TournamentId, HomeTeamId) REFERENCES Teams(TournamentId, Id) ON DELETE CASCADE,
    FOREIGN KEY (TournamentId, AwayTeamId) REFERENCES Teams(TournamentId, Id) ON DELETE CASCADE
);