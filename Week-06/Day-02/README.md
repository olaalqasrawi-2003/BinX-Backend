# Week 06 - Day 02

## Building the EF Core Data Model & Migrations

### Entity Models

The existing entity models were reviewed based on the ERD created in Day 1:

- Patient
- VitalSign
- Medication
- Appointment

The entities include the required navigation properties to represent the relationships between Patient and the related entities.

### Fluent API

Two relationships were configured using Fluent API in `AppDbContext`:

- Patient has many VitalSigns.
- Patient has many Medications.

`DeleteBehavior.Cascade` was used for these relationships.

### Seed Data

Seed data was added using `HasData()`.

A sample Patient record was added as initial data.

### Migration

A new migration was created:

`Sprint1DataModel`

The generated migration file was reviewed before applying it to the database.

The migration included the inserted seed data and the corresponding delete operation in the `Down()` method.

### Apply Migration

The migration was applied to the database using:

```bash
dotnet ef database update
```

The migration was applied successfully.

### Database Verification

The database schema was checked using SQL Server Management Studio.

The following project tables were verified:

- Patients
- VitalSigns
- Medications
- Appointments

The columns, primary keys, and foreign keys were checked and matched the ERD created in Day 1.