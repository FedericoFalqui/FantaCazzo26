using System.ComponentModel.DataAnnotations;

namespace FantaCazzo26.Models.ViewModels;

public class CreateSquadViewModel
{
    [Required(ErrorMessage = "Inserisci il nome del partecipante")]
    public string President { get; set; } = string.Empty;

    [Required(ErrorMessage = "Inserisci il nome della squadra")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Inserisci i crediti iniziali")]
    [Range(1, 10000, ErrorMessage = "Inserisci un numero di crediti valido")]
    public int Credits { get; set; } = 500;
}