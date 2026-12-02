# Week 06 - Day 05: Sprint Review, Postman Demo & Retrospective

## Sprint Review

During Sprint 1, I worked on the Cardiac Patient Monitoring System API.

The completed Sprint 1 work includes:

- Created and configured the EF Core data model.
- Applied the initial database migration and seed data.
- Implemented pagination, filtering, sorting, and DTO projection.
- Implemented a multi-step write operation to create an appointment and a vital sign in one request.
- Used an EF Core database transaction to ensure the multi-step operation is completed safely.
- Created a Pull Request for mentor code review.

## Postman Demo

The Sprint 1 API was tested using Postman.

The demo included:

- Successful authentication using JWT.
- Retrieving the patients list.
- Successfully creating an appointment and vital sign in one operation.
- Verifying that the appointment was saved.
- Verifying that the vital sign was saved.
- Testing an error case using a patient that does not exist.

The successful multi-step request returned `200 OK`.

The invalid patient request returned `400 Bad Request` with:

`Patient does not exist`

## Sprint 2 Backlog

- Review and improve the multi-step write endpoint structure and add automated tests for the transaction behavior.

## Sprint 1 Retrospective

### What Went Well

- The Sprint 1 API features were implemented and tested successfully.
- Pagination, filtering, sorting, and DTO projection worked correctly.
- The multi-step write operation successfully created an appointment and a vital sign.
- Postman testing confirmed the expected successful and error responses.

### What Could Improve

- The multi-step endpoint structure needed an adjustment to use a single request DTO.
- More automated tests can be added for transaction behavior.

### Action Item for Sprint 2

- Add automated tests for the multi-step transaction, including successful commit and rollback scenarios.

## Sprint 1 Summary

### Migration History

The project currently contains the following EF Core migrations:

- `20260811213922_InitialCreate`
- `20260816212803_SyncCurrentModels`
- `20260817090049_AddIdentity`
- `20260824133329_Sprint1DataModel`

### ERD

The Sprint 1 ERD documents the main relationships between:

- Patients
- Vital Signs
- Medications
- Appointments

![Cardiac Patient Monitoring System ERD](CardiacPatientMonitoringSystem-ERD.png)

### Pull Request

Sprint 1 Pull Request was created for mentor code review and is currently open:

https://github.com/olaalqasrawi-2003/BinX-Backend/pull/2