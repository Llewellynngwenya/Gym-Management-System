# Gym Management System (C# · Windows Forms · ADO.NET · SQL Server)

A desktop application for a campus gym, built as a Belgium Campus programming project. Staff can register, update and delete **training programmes** and **gym members**, with all data stored in SQL Server.

## Features

| Screen | What it does |
|---|---|
| Program Registration | Add, update and delete training programmes; browse them in a grid with First / Previous / Next buttons; click a row to load it into the form |
| Member Registration | Register and delete members (personal details, training programme, membership dates); members are listed in a table and load into the form when selected |
| Data access | One `DataHandler` class handles all SQL with **parameterised queries** (protects against SQL injection) |
| Validation | Numbers and dates are checked before saving, and the end date must come after the start date |

## Tech

C#, .NET Framework 4.7.2, Windows Forms, ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`), SQL Server Express, object-oriented design (`Member`, `TrainProgram`, `DataHandler` classes).

## How to run it

1. Install SQL Server Express (instance name `SQLEXPRESS`) and Visual Studio with the .NET desktop workload.
2. Run [`database/schema.sql`](database/schema.sql) to create the `BelgiumCampusGym` database, its tables and some sample data.
3. Open `Gym Management System.sln` in Visual Studio and press **F5**.

If your SQL Server instance has a different name, change `BelgiumCampusGymConnectionString` in `Gym Management System/App.config`.

## Project structure

```
Gym Management System.sln
Gym Management System/
  Form1.cs         Program registration screen
  Form2.cs         Member registration screen
  DataHandler.cs   All database access (CRUD)
  Member.cs        Member model
  TrainProgram.cs  Training programme model
  App.config       Connection string
database/
  schema.sql       Creates the database and tables
```

Built by Llewellyn Ngwenya.
