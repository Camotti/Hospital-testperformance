using System.ComponentModel.DataAnnotations;

namespace medical_appointments.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required]
    [MaxLength(80)]
    public string Name { get; set; }

    [Required]
    [MaxLength(80)]
    public string LastName { get; set; }

    [Required]
    [MaxLength(120)]
    public string Specialty { get; set; }

    // Relación: un doctor tiene muchas citas
    public ICollection<Appointment>? Appointments { get; set; }
}