# Week 06 - Sprint 1: Data Modeling, EF Core & API Development

## Overview

During Week 06, I worked on Sprint 1 of the **Cardiac Patient Monitoring System**, an ASP.NET Core Web API for managing cardiac patients, vital signs, medications, and appointments.

Throughout the week, I focused on Sprint planning, database design, Entity Framework Core, efficient API read operations, multi-step database transactions, Postman testing, and the Sprint review and retrospective.

---

## Day 01 - Sprint 1 Planning & Project Database Design

On Day 01, I focused on planning Sprint 1 and designing the database structure for the Cardiac Patient Monitoring System.

### What I Did

- Defined the Sprint 1 goal.
- Prepared the Sprint 1 backlog.
- Reviewed and planned the Sprint 1 tasks.
- Reviewed the main project entities:
  - Patients
  - Vital Signs
  - Medications
  - Appointments
- Reviewed the relationships between the entities.
- Created an ERD to represent the project database structure.
- Prepared the project data model for Sprint 1.

### Result

Sprint 1 had a clear goal and backlog, and the project had a documented database structure and ERD showing the relationships between the main entities.

---

## Day 02 - EF Core Data Model & Migrations

On Day 02, I worked with Entity Framework Core and prepared the Sprint 1 database model.

### What I Did

- Reviewed the EF Core data model.
- Worked with `AppDbContext`.
- Configured entity relationships using the EF Core Fluent API.
- Worked with database seed data.
- Created and applied the Sprint 1 database migration.
- Verified the database structure after applying the migration.

### Migration

The Sprint 1 migration created during this work was:

`20260824133329_Sprint1DataModel`

### Result

The EF Core data model was configured and the project database was synchronized successfully with the Sprint 1 model.

---

## Day 03 - Pagination, Filtering, Sorting & DTO Projection

On Day 03, I improved the Patients API read functionality.

### What I Did

- Implemented pagination.
- Implemented filtering.
- Implemented sorting.
- Used DTO projection to return only the required patient information.
- Worked with EF Core queries to retrieve data efficiently.
- Tested the read functionality.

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

On Day 04, I worked on a multi-step database write operation.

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

The appointment and vital sign could be created together safely as one database operation using a transaction.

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

- Review and improve the multi-step write endpoint structure and add automated tests for the transaction behavior.

### Sprint Retrospective

#### What Went Well

- The Sprint 1 API functionality was implemented successfully.
- Pagination, filtering, sorting, and DTO projection worked correctly.
- The multi-step transaction worked successfully.
- Postman testing confirmed the expected successful and error responses.

#### What Could Improve

- The multi-step endpoint structure required an adjustment to use a single request DTO.
- More automated tests can be added for transaction behavior.

#### Action Item for Sprint 2

- Add automated tests for the multi-step transaction, including successful commit and rollback scenarios.

---

## Sprint 1 Migration History

The project currently contains the following EF Core migrations:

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

During Week 06, I completed Sprint 1 work on the **Cardiac Patient Monitoring System**.

I planned the Sprint 1 goal and backlog, designed and reviewed the project database model and ERD, configured the EF Core data model, worked with seed data and migrations, and implemented pagination, filtering, sorting, and DTO projection for the Patients API.

I also implemented a multi-step database operation that creates an appointment and a vital sign using an EF Core transaction. Finally, I tested the Sprint functionality using Postman, reviewed successful and error scenarios, documented the Sprint results, identified improvements for Sprint 2, and created a Pull Request for mentor code review.
