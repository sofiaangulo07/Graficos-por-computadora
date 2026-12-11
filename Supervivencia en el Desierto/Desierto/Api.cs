using System.Net.Http.Json;
using System.Text.Json;

public static class Api
{
    static HttpClient cliente = new HttpClient();

    public static async Task<Respuesta> Simular(Variables v)
    {
        string url = Environment.GetEnvironmentVariable("API_URL") ?? "";

        if (url == "")
            return SimularLocal(v);

        Solicitud datos = new Solicitud();
        datos.variables = v;

        HttpResponseMessage respuesta =
            await cliente.PostAsJsonAsync(
                url.TrimEnd('/') + "/api/simular", datos);

        respuesta.EnsureSuccessStatusCode();

        return await respuesta.Content.ReadFromJsonAsync<Respuesta>()
            ?? throw new Exception("Respuesta vacia");
    }

    public static Respuesta SimularLocal(Variables v)
    {
        float estres = (v.temperatura + v.radiacion_solar)
            - (v.agua + v.sombra + v.resistencia);

        estres = Math.Clamp(estres, 0, 100);

        float supervivencia = 100 - estres;

        float actividad = Math.Clamp(v.energia - estres, 0, 100);

        string color = "verde";

        if (estres > 40)
            color = "amarillo";

        if (estres > 70)
            color = "rojo";

        float velocidad = Math.Clamp(actividad / 10f, 1, 10);

        return new Respuesta
        {
            estado = "ok",

            resultado = new Resultado
            {
                estres = estres,
                supervivencia = supervivencia,
                actividad = actividad
            },

            visual = new Visual
            {
                color = color,
                velocidad = velocidad,
                cantidad = v.agua / 5f,
                intensidad = estres / 100f
            }
        };
    }

    public static Respuesta CargarMock()
    {
        string texto = File.ReadAllText("datos/mock.json");

        return JsonSerializer.Deserialize<Respuesta>(texto)
            ?? throw new Exception("JSON incorrecto");
    }
}
