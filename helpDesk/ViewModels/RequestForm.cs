using System.ComponentModel.DataAnnotations;
using helpDesk.Models;
namespace helpDesk.ViewModels;

public class RequestForm
{
    [Required, StringLength(120), Display(Name = "Full name")] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = "";
    [Required, StringLength(100)] public string Department { get; set; } = "";
    [EnumDataType(typeof(TicketCategory))] public TicketCategory Category { get; set; }
    [Required, StringLength(160)] public string Subject { get; set; } = "";
    [Required, StringLength(4000)] public string Description { get; set; } = "";
    public string? Website { get; set; } // honeypot: humans leave it empty
}