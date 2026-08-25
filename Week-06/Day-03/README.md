# Week 06 - Day 03

## Implementing Core Routes: Read Operations

### Learning Objectives

- Implement paginated list endpoints.
- Support filtering and sorting through query parameters.
- Project entities into DTOs instead of returning entities directly.
- Avoid over-fetching unnecessary data.

### Pagination

Updated the GET Patients endpoint to support pagination using `page` and `pageSize` query parameters.

The endpoint uses `Skip()` and `Take()` and returns the total count with the paginated results.

### Filtering

Added optional filtering to the Patients endpoint using:

- `name`
- `gender`

The filters are applied only when the query parameters are provided.

### Sorting

Added sorting through the `sort` query parameter.

The supported sorting options are:

- `name_asc`
- `name_desc`

### DTO Projection

Used the existing `PatientBasicInfoDto` to project patient data instead of returning the full Patient entity.

The response includes:

- Id
- FullName
- Email

This avoids returning unnecessary patient fields.

### Postman Testing

The Patients endpoint was tested in Postman with different combinations of pagination, filtering, and sorting.

Tests completed:

- Pagination
- Filtering
- Sorting
- Combined pagination, filtering, and sorting

### Test Screenshots

- `Day03-Pagination-Test.png`
- `Day03-Filtering-Test.png`
- `Day03-Sorting-Test.png`
- `Day03-Combined-Test.png`

### Tools Used

- ASP.NET Core
- Entity Framework Core
- Postman