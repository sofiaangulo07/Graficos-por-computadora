
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/health", () => new
{
    estado = "ok",
    mensaje = "Servidor activo"
});

app.MapGet("/api/escenario", () => new
{
    escenario = "desierto",
    descripcion = "Ecosistema arido con calor extremo y poca agua",
    variables = new
    {
        temperatura = 35,
        humedad = 20,
        agua = 50,
        sombra = 30,
        radiacion_solar = 60,
        energia = 80,
        resistencia = 50
    }
});

app.MapPost("/api/simular", (Solicitud solicitud) =>
{
    if (solicitud.escenario != "desierto")
        return Results.NotFound();

    if (solicitud.variables == null)
        return Results.BadRequest();

    var v = solicitud.variables;

    int?[] valores =
    {
        v.temperatura,
        v.humedad,
        v.agua,
        v.sombra,
        v.radiacion_solar,
        v.energia,
        v.resistencia
    };

    foreach (var valor in valores)
    {
        if (valor == null || valor < 0 || valor > 100)
            return Results.BadRequest();
    }

    int estres = Math.Clamp(
        (v.temperatura!.Value + v.radiacion_solar!.Value)
        - (v.agua!.Value + v.sombra!.Value
        + v.resistencia!.Value), 0, 100);

    int supervivencia = 100 - estres;

    int actividad = Math.Clamp(
        v.energia!.Value - estres, 0, 100);

    string color;

    if (estres <= 40)
        color = "verde";
    else if (estres <= 70)
        color = "amarillo";
    else
        color = "rojo";

    double velocidad = Math.Clamp(
        actividad / 10.0, 1, 10);

    double cantidad = v.agua.Value / 5.0;

    double intensidad = estres / 100.0;

    return Results.Ok(new
    {
        estado = "ok",
        resultado = new
        {
            estres,
            supervivencia,
            actividad
        },
        visual = new
        {
            color,
            velocidad,
            cantidad,
            intensidad
        }
    });
});

app.Run("http://localhost:5000");

class Solicitud
{
    public string escenario { get; set; } = "";
    public Variables? variables { get; set; }
}

class Variables
{
    public int? temperatura { get; set; }
    public int? humedad { get; set; }
    public int? agua { get; set; }
    public int? sombra { get; set; }
    public int? radiacion_solar { get; set; }
    public int? energia { get; set; }
    public int? resistencia { get; set; }
}
