using System.Text.Json;

public static class Api
{
    public static Variables CargarVariables()
    {
        string texto = File.ReadAllText("datos/mock-request.json");

        Solicitud solicitud = JsonSerializer.Deserialize<Solicitud>(texto)
            ?? throw new Exception("JSON incorrecto");

        return solicitud.variables;
    }

    public static Respuesta Simular(Variables v)
    {
        Solicitud solicitud = new Solicitud();
        solicitud.variables = v;

        JsonSerializerOptions opciones = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        File.WriteAllText("datos/solicitud.json",
            JsonSerializer.Serialize(solicitud, opciones));

        string entrada = File.ReadAllText("datos/solicitud.json");

        Solicitud datos = JsonSerializer.Deserialize<Solicitud>(entrada)
            ?? throw new Exception("JSON incorrecto");

        Respuesta resultado = SimularLocal(datos.variables);

        File.WriteAllText("datos/respuesta.json",
            JsonSerializer.Serialize(resultado, opciones));

        string salida = File.ReadAllText("datos/respuesta.json");

        return JsonSerializer.Deserialize<Respuesta>(salida)
            ?? throw new Exception("JSON incorrecto");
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
}