namespace CardiacPatientMonitoringSystem.DTOs;

public class CreateAppointmentWithVitalSignDto
{
    public CreateAppointmentDto Appointment { get; set; } = new();
    public CreateVitalSignDto VitalSign { get; set; } = new();
}