using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalAPI.Web.Models;
using RentalAPI.Web.Services;
using RentalAPI.Web.ViewModels;

namespace RentalAPI.Web.Controllers;

[Authorize(Roles = "Owner,Admin")]
public class OwnerPropertiesController(IPropertyService propertyService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var properties = await propertyService.GetMyPropertiesAsync(User.GetUserId());
        return View(properties);
    }

    public IActionResult Create() => View(new PropertyFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PropertyFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        Stream? imgStream = null;
        string? imgName   = null;
        string? imgType   = null;

        if (vm.Image is { Length: > 0 })
        {
            imgStream = vm.Image.OpenReadStream();
            imgName   = vm.Image.FileName;
            imgType   = vm.Image.ContentType;
        }

        var (success, error, _) = await propertyService.CreateAsync(
            new CreatePropertyRequestDto(vm.Title, vm.Description, vm.City, vm.Address,
                vm.PricePerNight, vm.MaxGuests, vm.Bedrooms, vm.Bathrooms),
            imgStream, imgName, imgType);

        imgStream?.Dispose();

        if (!success)
        {
            ModelState.AddModelError("", error ?? "No se pudo crear la propiedad.");
            return View(vm);
        }

        TempData["Success"] = "Propiedad creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        // ✅ Usar GetOwnerPropertyAsync que no filtra por IsActive
        var property = await propertyService.GetOwnerPropertyAsync(id);
        if (property is null || property.OwnerId != User.GetUserId()) return NotFound();

        return View(new PropertyFormViewModel
        {
            Id              = property.Id,
            Title           = property.Title,
            Description     = property.Description,
            City            = property.City,
            Address         = property.Address,
            PricePerNight   = property.PricePerNight,
            MaxGuests       = property.MaxGuests,
            Bedrooms        = property.Bedrooms,
            Bathrooms       = property.Bathrooms,
            CurrentImageUrl = property.ImageUrl
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PropertyFormViewModel vm)
    {
        if (vm.Id is null || !ModelState.IsValid) return View(vm);

        Stream? imgStream = null;
        string? imgName   = null;
        string? imgType   = null;

        if (vm.Image is { Length: > 0 })
        {
            imgStream = vm.Image.OpenReadStream();
            imgName   = vm.Image.FileName;
            imgType   = vm.Image.ContentType;
        }

        var (success, error) = await propertyService.UpdateAsync(vm.Id.Value,
            new CreatePropertyRequestDto(vm.Title, vm.Description, vm.City, vm.Address,
                vm.PricePerNight, vm.MaxGuests, vm.Bedrooms, vm.Bathrooms),
            imgStream, imgName, imgType);

        imgStream?.Dispose();

        if (!success)
        {
            ModelState.AddModelError("", error ?? "No se pudo actualizar la propiedad.");
            return View(vm);
        }

        TempData["Success"] = "Propiedad actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (hasActive, count, success) = await propertyService.DeleteAsync(id);

        if (!success)
        {
            TempData["Error"] = "No se pudo eliminar la propiedad.";
            return RedirectToAction(nameof(Index));
        }

        if (hasActive)
            TempData["Warning"] = $"Propiedad desactivada. Tenía {count} reserva(s) activa(s). Los clientes han sido notificados por correo.";
        else
            TempData["Success"] = "Propiedad eliminada correctamente.";

        return RedirectToAction(nameof(Index));
    }
}
