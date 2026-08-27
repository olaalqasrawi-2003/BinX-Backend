# Week 06 - Sprint 1: Data Modeling, EF Core & API Development

## Overview

During Week 06, I worked on Sprint 1 of the **Cardiac Patient Monitoring System**, an ASP.NET Core Web API for managing cardiac patients, vital signs, medications, and appointments.

Throughout the week, I focused on improving the project data model, working with Entity Framework Core, implementing efficient API queries, handling multi-step database operations, reviewing the Sprint work, and testing the API using Postman.

---

## Day 01 - Data Modeling & ERD

On Day 01, I focused on reviewing and improving the database design of the Cardiac Patient Monitoring System.

### What I Did

- Reviewed the main project entities.
- Worked with:
  - Patients
  - Vital Signs
  - Medications
  - Appointments
- Reviewed the relationships between the entities.
- Created an ERD to represent the project database structure.
- Prepared the project data model for Sprint 1.

### Result

The project had a clear database structure and ERD showing the relationships between the main entities.

---

## Day 02 - EF Core Migrations & Database Setup

On Day 02, I worked with Entity Framework Core and the project database.

### What I Did

- Reviewed the EF Core data model.
- Worked with `AppDbContext`.
- Created and applied the Sprint 1 database migration.
- Worked with database seed data.
- Verified the database structure after applying the migration.

### Migration

The Sprint 1 migration created during this work was:

`20260824133329_Sprint1DataModel`

### Result

The project database was synchronized with the Sprint 1 data model successfully.

---

## Day 03 - Pagination, Filtering, Sorting & DTO Projection

On Day 03, I improved the Patients API query functionality.

### What I Did

- Implemented pagination.
- Implemented filtering.
- Implemented sorting.
- Used DTO projection to return only the required patient information.
- Worked with EF Core queries to retrieve data efficiently.

### Concepts Applied

- `Skip()`
- `Take()`
- `Where()`
- `OrderBy()`
- `Select()`
- DTO Projection

### Result

The Patients API became more flexible and efficient when retrieving patient data.

---

## Day 04 - Multi-Step Write Operation & Transaction

On Day 04, I worked on a multi-step database operation.

### What I Did

- Created an operation that creates:
  - An Appointment
  - A Vital Sign
- Used one request to perform both operations.
- Used an EF Core database transaction.
- Used `CommitAsync()` when the complete operation succeeded.
- Used `RollbackAsync()` if an exception occurred.
- Created a Pull Request for mentor code review.

### Result

The appointment and vital sign could be created together safely as one database operation.

---

## Day 05 - Sprint Review, Postman Demo & Retrospective

On Day 05, I reviewed the completed Sprint 1 work and tested the API using Postman.

### Postman Demo

I tested:

- Successful JWT authentication.
- Retrieving all patients.
- Creating an appointment and vital sign in one operation.
- Verifying that the appointment was saved.
- Verifying that the vital sign was saved.
- An error case using a patient that does not exist.

### API Results

Successful multi-step operation:

`200 OK`

Invalid patient:

`400 Bad Request`

Response:

`Patient does not exist`

### Sprint Review

I reviewed the Sprint 1 implementation and confirmed the main functionality completed during the week.

### Sprint 2 Backlog

An improvement was identified for the next Sprint:

- Add automated tests for the multi-step transaction behavior.

### Sprint Retrospective

#### What Went Well

- The Sprint 1 API functionality was implemented successfully.
- EF Core queries worked correctly.
- The multi-step transaction worked successfully.
- The API was verified using Postman.

#### What Could Improve

- The multi-step endpoint structure required an adjustment to use a single request DTO.
- More automated tests can be added for transaction behavior.

#### Action Item for Sprint 2

- Add automated tests for successful commit and rollback scenarios.

---

## Sprint 1 Migration History

The project currently contains the following migrations:

- `20260811213922_InitialCreate`
- `20260816212803_SyncCurrentModels`
- `20260817090049_AddIdentity`
- `20260824133329_Sprint1DataModel`

---

## Technologies & Tools Used

- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- LINQ
- DTOs
- JWT Authentication
- EF Core Transactions
- Postman
- Git
- GitHub

---

## Week 06 Summary

During Week 06, I completed Sprint 1 work on the Cardiac Patient Monitoring System.

I designed and reviewed the project data model, worked with EF Core migrations and database setup, implemented pagination, filtering, sorting, and DTO projection, and created a multi-step database operation using transactions.

I also tested the Sprint functionality using Postman, reviewed successful and error scenarios, documented the Sprint results, identified improvements for Sprint 2, and created a Pull Request for mentor code review.
