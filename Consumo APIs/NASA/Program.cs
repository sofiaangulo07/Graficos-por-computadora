using System;
using System.Net.Http.Json;

using HttpClient cliente = new();

string? key = Environment.GetEnvironmentVariable("NASA_API_KEY");

if (string.IsNullOrEmpty(key))
{
    Console.WriteLine("Falta API Key");
    return;
}

string url = $"https://api.nasa.gov/planetary/apod?api_key={key}";

HttpResponseMessage respuesta = await cliente.GetAsync(url);

if (respuesta.IsSuccessStatusCode)
{
    string contenido = await respuesta.Content.ReadAsStringAsync();
    Console.WriteLine(contenido);
}
else
{
    Console.WriteLine($"Error: {respuesta.StatusCode}");
}
