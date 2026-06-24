using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalAPI.Web.Services;
using RentalAPI.Web.ViewModels;

namespace RentalAPI.Web.Controllers;

[Authorize]
public class WishlistController(IWishlistService wishlistService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var items = await wishlistService.GetAllAsync();
        return View(new WishlistViewModel { Items = items });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Guid propertyId)
    {
        var ok = await wishlistService.AddAsync(propertyId);
        // ✅ Detectar petición AJAX por el header que envía el JS
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = ok });
        TempData[ok ? "Success" : "Error"] = ok ? "Propiedad agregada a favoritos." : "Ya estaba en favoritos.";
        return Redirect(Request.Headers.Referer.ToString() ?? "/");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(Guid propertyId)
    {
        var ok = await wishlistService.RemoveAsync(propertyId);
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = ok });
        TempData["Success"] = "Propiedad eliminada de favoritos.";
        return RedirectToAction(nameof(Index));
    }
}
