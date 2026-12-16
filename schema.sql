-- Database schema for UserInfo.mdf (SQL Server LocalDB)
-- Passwords are never stored in plain text: the Password column holds a
-- salted PBKDF2-SHA256 hash in the format "{iterations}.{salt}.{hash}".

CREATE TABLE Users (
    Id       INT           IDENTITY (1, 1) NOT NULL PRIMARY KEY,
    Username NVARCHAR (50)  NOT NULL,
    Password NVARCHAR (256) NOT NULL
);

CREATE TABLE Scores (
    Id       INT      IDENTITY (1, 1) NOT NULL PRIMARY KEY,
    UserId   INT      NOT NULL,
    Score    INT      NULL,
    DateTime DATETIME NULL
);
