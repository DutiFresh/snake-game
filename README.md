# Snake — C# Windows Forms

A classic Snake game built in C# with Windows Forms. It has user accounts and a persistent leaderboard stored in a SQL Server LocalDB database.

I originally made it as my highschool final certification project (*atestat*). Later I went back and hardened the account system: passwords are now stored as salted hashes instead of plain text.

<img width="400" height="268" alt="image" src="https://github.com/user-attachments/assets/5c2d27b3-0b40-46e2-9ece-f8104f0492b3" />
<br>
<img width="400" height="410" alt="game_screenshot" src="https://github.com/user-attachments/assets/183b0da6-2493-490b-bbe1-76a2562d6990" />

## Features

- **Accounts**: register and log in. Usernames are checked for uniqueness.
- **Gameplay**: snake with directional head, body and tail pieces, a crash animation, and sound effects.
- **Leaderboard**: after a game over you can submit your score. The leaderboard can be sorted by score or date, or filtered by player.

## Security

- **Password hashing**: passwords are hashed with PBKDF2-SHA256, a random 16-byte salt per user and 100,000 iterations (`PasswordHasher.cs`). The hash is checked with a constant time comparison, and no plain text password is ever stored.
- **SQL injection**: every database query uses parameterized `SqlCommand`s. User input is never concatenated into SQL.
- **Login errors**: a wrong username and a wrong password show the same message, so the login form can't be used to find out which usernames exist.

## Tech stack

- C# / .NET Framework 4.7.2
- Windows Forms (GDI+ rendering)
- SQL Server Express LocalDB, accessed through ADO.NET (`System.Data.SqlClient`)

## Getting started

**Requirements:** Windows, and Visual Studio with the *.NET desktop development* workload. SQL Server Express LocalDB is installed with that workload.

1. Clone the repository.
2. Open `attestatt.sln` in Visual Studio.
3. Press **F5** to build and run.
4. Register an account on the login screen, then log in.

The database (`UserInfo.mdf`) is included and starts empty. It is copied next to the executable on every build. `schema.sql` documents the table structure.


## Project structure

| File | Purpose |
| --- | --- |
| `Login.cs` | Registration and login |
| `MainScreen.cs` | Main menu |
| `MainGame.cs` | Game loop, rendering, input, score saving |
| `FailForm.cs` | Game-over dialog |
| `LeaderBoard.cs` | Leaderboard view with sorting and filtering |
| `PasswordHasher.cs` | Salted PBKDF2 password hashing |
| `Resources/` | Game sprites and sound effects (embedded at build time) |
| `schema.sql` | Database schema |
