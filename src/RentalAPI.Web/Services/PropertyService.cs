using System.Net.Http.Json;
using System.Text.Json;
using RentalAPI.Web.Models;

namespace RentalAPI.Web.Services;

public class PropertyService(HttpClient http) : IPropertyService
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    public async Task<List<PropertySearchItemDto>> SearchAsync(string? city, DateTime? checkIn, DateTime? checkOut)
    {
        var url = "api/properties";
        var qs = new List<string>();
        if (!string.IsNullOrEmpty(city)) qs.Add($"city={Uri.EscapeDataString(city)}");
        if (checkIn.HasValue)  qs.Add($"checkIn={checkIn:yyyy-MM-dd}");
        if (checkOut.HasValue) qs.Add($"checkOut={checkOut:yyyy-MM-dd}");
        if (qs.Count > 0) url += "?" + string.Join("&", qs);

        var resp = await http.GetAsync(url);
        if (!resp.IsSuccessStatusCode) return [];
        return await resp.Content.ReadFromJsonAsync<List<PropertySearchItemDto>>(JsonOpts) ?? [];
    }

    public async Task<PropertyDto?> GetAsync(Guid id)
    {
        var resp = await http.GetAsync($"api/properties/{id}");
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<PropertyDto>(JsonOpts);
    }

    public async Task<PropertyDto?> GetOwnerPropertyAsync(Guid id)
    {
        // Uses /api/properties/mine/{id} — owner endpoint that doesn't filter by IsActive
        var resp = await http.GetAsync($"api/properties/mine/{id}");
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<PropertyDto>(JsonOpts);
    }

    public async Task<List<PropertyDto>> GetMyPropertiesAsync(Guid ownerId)
    {
        var resp = await http.GetAsync($"api/properties/owner/{ownerId}");
        if (!resp.IsSuccessStatusCode) return [];
        return await resp.Content.ReadFromJsonAsync<List<PropertyDto>>(JsonOpts) ?? [];
    }

    public async Task<(bool Success, string? Error, PropertyDto? Created)> CreateAsync(
        CreatePropertyRequestDto req, Stream? imageStream, string? imageFileName, string? imageContentType)
    {
        using var form = BuildForm(req, imageStream, imageFileName, imageContentType);
        var resp = await http.PostAsync("api/properties", form);
        if (!resp.IsSuccessStatusCode) return (false, await resp.Content.ReadAsStringAsync(), null);
        var created = await resp.Content.ReadFromJsonAsync<PropertyDto>(JsonOpts);
        return (true, null, created);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(
        Guid id, CreatePropertyRequestDto req, Stream? imageStream, string? imageFileName, string? imageContentType)
    {
        using var form = BuildForm(req, imageStream, imageFileName, imageContentType);
        var resp = await http.PutAsync($"api/properties/{id}", form);
        if (!resp.IsSuccessStatusCode) return (false, await resp.Content.ReadAsStringAsync());
        return (true, null);
    }

    public async Task<(bool HasActiveReservations, int Count, bool Success)> DeleteAsync(Guid id)
    {
        var resp = await http.DeleteAsync($"api/properties/{id}");
        if (!resp.IsSuccessStatusCode) return (false, 0, false);
        var result = await resp.Content.ReadFromJsonAsync<DeletePropertyResultDto>(JsonOpts);
        return (result?.HasActiveReservations ?? false, result?.Count ?? 0, true);
    }

    private static MultipartFormDataContent BuildForm(
        CreatePropertyRequestDto req, Stream? imageStream, string? imageFileName, string? imageContentType)
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(req.Title), "Title" },
            { new StringContent(req.Description), "Description" },
            { new StringContent(req.City), "City" },
            { new StringContent(req.Address), "Address" },
            { new StringContent(req.PricePerNight.ToString()), "PricePerNight" },
            { new StringContent(req.MaxGuests.ToString()), "MaxGuests" },
            { new StringContent(req.Bedrooms.ToString()), "Bedrooms" },
            { new StringContent(req.Bathrooms.ToString()), "Bathrooms" }
        };

        if (imageStream != null && imageFileName != null)
        {
            var imageContent = new StreamContent(imageStream);
            imageContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue(imageContentType ?? "image/jpeg");
            form.Add(imageContent, "Image", imageFileName);
        }

        return form;
    }
}
