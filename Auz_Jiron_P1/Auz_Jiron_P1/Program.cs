namespace Auz_Jiron_P1;

public class Appointment
{
    public Guid Id { get; private set; }
    public Guid PatientId { get; private set; }
    public Guid DentistId { get; private set; }
    public Guid DentalOfficeId { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public TimeInterval TimeInterval { get; private set; }

    public Appointment(
        Guid patientId,
        Guid dentistId,
        Guid dentalOfficeId,
        TimeInterval timeInterval)
    {
        if (timeInterval.Start < DateTime.UtcNow)
        {
            throw new BusinessRuleException(
                $"La fecha de inicio no puede ser anterior a la fecha actual");
        }

        PatientId = patientId;
        DentistId = dentis=
    }



}
