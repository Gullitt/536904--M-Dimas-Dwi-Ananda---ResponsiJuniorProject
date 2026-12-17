# Developer Team Performance Tracker

Junior Project practical exam (Responsi): a C# Windows Forms app with a PostgreSQL database for tracking developers, their projects, contract status, completed features and bugs found.

## Features
- Insert, update and delete developers
- Click a row in the table to load it into the form
- Project list loaded from the database
- Input validation (name required, features and bugs must be 0 or more)

## Score and salary (Part B)
Each contract status calculates score and salary in its own way (polymorphism). Score never goes below 0.

| Contract | Score | Salary |
| --- | --- | --- |
| Permanent | features x 10 - bugs x 5 | Rp 8.000.000 + score x Rp 20.000 |
| Contract | features x 12 - bugs x 6 | Rp 6.000.000 + score x Rp 25.000 |
| Freelance | features x 15 - bugs x 8 | score x Rp 60.000 |
| Intern | features x 8 - bugs x 2 | Rp 2.500.000 + score x Rp 10.000 |

The results appear as the `score` and `salary` columns in the table, and below the buttons when a row is clicked.

OOP concepts:
- **Abstraction**: `Person` is an abstract class with abstract `CalculateScore()` and `CalculateSalary()`.
- **Inheritance**: `Developer : Person`, and `PermanentDeveloper`, `ContractDeveloper`, `FreelanceDeveloper`, `InternDeveloper` : `Developer`.
- **Polymorphism**: each child class overrides `CalculateScore()` and `CalculateSalary()`; `Developer.Create()` picks the right class.
- **Encapsulation**: private fields with validated properties (`Name`, `FeaturesCompleted`, `BugsFound`).
- **Error handling**: negative values, empty names and unknown contract statuses throw `ArgumentException`, which the form catches and shows.

## Project structure
```
Responsi.sln
schema.sql              tables, sample data and PostgreSQL functions
Responsi/
  Form1.cs              form logic and CRUD button handlers
  Form1.Designer.cs     form layout
  Database.cs           database access (Npgsql)
  Person.cs             abstract base class (abstraction)
  Developer.cs          Developer model (inherits Person)
  DeveloperTypes.cs     one class per contract status (polymorphism)
  Program.cs            entry point
```

## Database
- `proyek` (id_proyek, nama_proyek)
- `developer` (id, nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek → proyek)

## How to run
1. In pgAdmin, create a database named `developer`, open its Query Tool and run `schema.sql`.
2. Open `Responsi/Database.cs` and replace `YOUR_PASSWORD` with your PostgreSQL password.
3. Open a Command Prompt in the `Responsi` folder and run:
   ```
   dotnet run
   ```
   The project targets `net11.0-windows`. Change `TargetFramework` in `Responsi.csproj` if your `dotnet --version` is different.
