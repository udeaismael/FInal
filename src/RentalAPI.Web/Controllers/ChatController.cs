using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RentalAPI.Web.Controllers;

[Authorize]
[Route("Chat")]
public class ChatController(IConfiguration config, IHttpClientFactory httpClientFactory) : Controller
{
    [HttpPost("Message")]
    public async Task<IActionResult> Message([FromBody] ChatMessageRequest req)
    {
        var apiKey = config["OpenAI:ApiKey"] ?? "";
        if (string.IsNullOrEmpty(apiKey))
            return Json(new { reply = "El chatbot no está configurado actualmente." });

        try
        {
            using var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var payload = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new {
                        role = "system",
                        content = @"Eres el asistente de RentaKey, una plataforma de alquiler de propiedades en Colombia.
SOLO responde preguntas sobre el uso de la aplicación RentaKey. Responde siempre en español.
Puedes ayudar con:
- Cómo buscar y filtrar propiedades
- Cómo hacer una reserva
- Qué es el KYC y cómo verificar identidad
- Cómo cancelar una reserva
- Cómo ver favoritos
- Cómo contactar al propietario
- Horarios de check-in (14:00) y check-out (12:00)
- Cómo publicar una propiedad (para owners)
Si la pregunta no es sobre la app, responde: 'Solo puedo ayudarte con preguntas sobre RentaKey.'
Sé amigable, breve y conciso (máximo 3 líneas)."
                    },
                    new { role = "user", content = req.Message }
                },
                max_tokens = 200,
                temperature = 0.7
            };

            var resp = await client.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", payload);
            if (!resp.IsSuccessStatusCode)
                return Json(new { reply = "Hubo un problema al procesar tu pregunta. Intenta de nuevo." });

            var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
            var reply = json.GetProperty("choices")[0]
                            .GetProperty("message")
                            .GetProperty("content")
                            .GetString();

            return Json(new { reply = reply ?? "No pude generar una respuesta." });
        }
        catch
        {
            return Json(new { reply = "Error al conectar con el asistente." });
        }
    }
}

public record ChatMessageRequest(string Message);
