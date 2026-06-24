using System.ComponentModel.DataAnnotations;
using RentalAPI.Web.Models;

namespace RentalAPI.Web.ViewModels;

public class PropertySearchViewModel
{
    public string? City { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public List<PropertySearchItemDto> Results { get; set; } = [];
}

public class PropertyFormViewModel
{
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "El título es requerido")]
    [Display(Name = "Título")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "La descripción es requerida")]
    [Display(Name = "Descripción")]
    public string Description { get; set; } = "";

    [Required(ErrorMessage = "La ciudad es requerida")]
    [Display(Name = "Ciudad")]
    public string City { get; set; } = "";

    [Required(ErrorMessage = "La dirección es requerida")]
    [Display(Name = "Dirección")]
    public string Address { get; set; } = "";

    [Required, Range(1, 999999)]
    [Display(Name = "Precio por noche")]
    public decimal PricePerNight { get; set; }

    [Required, Range(1, 50)]
    [Display(Name = "Huéspedes máximos")]
    public int MaxGuests { get; set; }

    [Required, Range(0, 20)]
    [Display(Name = "Habitaciones")]
    public int Bedrooms { get; set; }

    [Required, Range(0, 20)]
    [Display(Name = "Baños")]
    public int Bathrooms { get; set; }

    [Display(Name = "Imagen de la propiedad")]
    public IFormFile? Image { get; set; }

    public string? CurrentImageUrl { get; set; }
}
