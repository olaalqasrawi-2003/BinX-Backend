# Week 06 - Day 01
## Sprint 1 Planning & Project Database Design

### Sprint 1 Goal

Finalize the database design for the Cardiac Patient Monitoring System, document all entities and relationships, create the ERD, and prepare a realistic backlog for Sprint 1.

### Sprint 1 Planning Board

Trello was used to organize and manage the Sprint 1 backlog tasks.

**Trello Board:** [Cardiac Patient Monitoring System - Sprint 1](https://trello.com/invite/b/6a8afae941bc883b1f720684/ATTIf8fa0ec9a8dba2e397e8c7c2d033730bCEA05B94/cardiac-patient-monitoring-system-sprint-1)

### Sprint 1 Backlog

- Review the existing database schema and current entities.
- Identify all entities required for the complete Cardiac Patient Monitoring System.
- Define primary keys, foreign keys, and relationships between entities.
- Review the database design and apply normalization principles.
- Create and document the final ERD.
- Break Sprint 1 implementation work into small, realistic tasks.

### Project Entities

The main entities in the Cardiac Patient Monitoring System are:

- Patient
- VitalSign
- Medication
- Appointment

### Relationships

- One Patient can have many Vital Signs.
- One Patient can have many Medications.
- One Patient can have many Appointments.

### Database Schema

#### Patient
- Id - Primary Key
- FullName
- DateOfBirth
- Gender
- PhoneNumber
- Email
- EmergencyContact

#### VitalSign
- Id - Primary Key
- PatientId - Foreign Key
- SystolicBloodPressure
- DiastolicBloodPressure
- HeartRate
- Notes
- RecordedAt

#### Medication
- Id - Primary Key
- PatientId - Foreign Key
- Name
- Dosage
- Frequency
- StartDate
- EndDate

#### Appointment
- Id - Primary Key
- PatientId - Foreign Key
- AppointmentDate
- Reason
- Status

### Normalization

The database design follows normalization principles by separating patients, vital signs, medications, and appointments into different tables.

Each table stores data related to one main entity, and relationships are created using foreign keys.

This reduces data duplication and keeps the database structure organized.

### ERD

The following ERD represents the finalized database schema and relationships for the Cardiac Patient Monitoring System.

![Cardiac Patient Monitoring System ERD](CardiacPatientMonitoringSystem-ERD.png)

### Sprint 1 Sized Tasks

The Sprint 1 backlog was organized using Trello.

The following tasks were added to the backlog and estimated based on their expected effort:

- Finalize Cardiac Patient Monitoring System database schema — Half Day
- Document all entities and relationships — Half Day
- Create and finalize the ERD — Half Day
- Prepare and size Sprint 1 backlog tasks — Half Day