using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class EventRegistrationInput
{
    [Required(ErrorMessage = "Your name is required.")]
    [StringLength(80, ErrorMessage = "Your name must be 80 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "An email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(160, ErrorMessage = "Email must be 160 characters or fewer.")]
    public string Email { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "Attendee count must be between 1 and 10.")]
    public int AttendeeCount { get; set; } = 1;
}