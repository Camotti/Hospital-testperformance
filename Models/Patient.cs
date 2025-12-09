using System.ComponentModel.DataAnnotations;

namespace medical_appointments.Models;

public class Patient
{
    
    public int Id { get; set; }

    [Required]
    [MaxLength(80)]
    public string Name { get; set; }

    [Required]
    [MaxLength(80)]
    public string LastName { get; set; }

    [Required]
    [MaxLength(20)]
    public string Document { get; set; }  // Único

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; }

    [EmailAddress]
    [MaxLength(120)]
    public string Email { get; set; }

    // Relación: un paciente tiene muchas citas
    public ICollection<Appointment>? Appointments { get; set; }

}