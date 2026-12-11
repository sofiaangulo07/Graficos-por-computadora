using System;
using System.Net.Http.Json;

using HttpClient cliente = new();

string url = "https://pokeapi.co/api/v2/pokemon/ditto";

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
