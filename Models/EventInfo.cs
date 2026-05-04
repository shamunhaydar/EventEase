namespace GroovEcoBlazor.Models;

public class EventInfo
{
    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue, ErrorMessage = "Event id must be greater than zero.")]
    public int Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Event name is required.")]
    [System.ComponentModel.DataAnnotations.StringLength(120, ErrorMessage = "Event name must be 120 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Event date is required.")]
    public DateTime Date { get; set; } = DateTime.Today;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Location is required.")]
    [System.ComponentModel.DataAnnotations.StringLength(120, ErrorMessage = "Location must be 120 characters or fewer.")]
    public string Location { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(500, ErrorMessage = "Description must be 500 characters or fewer.")]
    public string Description { get; set; } = string.Empty;
}