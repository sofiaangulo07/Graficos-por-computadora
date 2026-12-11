using System;
using System.Net.Http.Json;

using HttpClient cliente = new();

string? key = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

if (string.IsNullOrEmpty(key))
{
    Console.WriteLine("Falta API Key");
    return;
}

string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent";

cliente.DefaultRequestHeaders.Add("x-goog-api-key", key);

var datos = new
{
    contents = new[]
    {
        new
        {
            parts = new[]
            {
                new { text = "Que es una API?" }
            }
        }
    }
};

HttpResponseMessage respuesta = await cliente.PostAsJsonAsync(url, datos);

if (respuesta.IsSuccessStatusCode)
{
    string contenido = await respuesta.Content.ReadAsStringAsync();
    Console.WriteLine(contenido);
}
else
{
    Console.WriteLine($"Error: {respuesta.StatusCode}");
}
