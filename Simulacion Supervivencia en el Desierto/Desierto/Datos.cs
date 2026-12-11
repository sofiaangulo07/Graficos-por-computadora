public class Variables
{
    public int temperatura { get; set; } = 45;
    public int humedad { get; set; } = 15;
    public int agua { get; set; } = 20;
    public int sombra { get; set; } = 10;
    public int radiacion_solar { get; set; } = 80;
    public int energia { get; set; } = 60;
    public int resistencia { get; set; } = 40;
}

public class Solicitud
{
    public string escenario { get; set; } = "desierto";
    public Variables variables { get; set; } = new Variables();
}

public class Resultado
{
    public float estres { get; set; }
    public float supervivencia { get; set; }
    public float actividad { get; set; }
}

public class Visual
{
    public string color { get; set; } = "";
    public float velocidad { get; set; }
    public float cantidad { get; set; }
    public float intensidad { get; set; }
}

public class Respuesta
{
    public string estado { get; set; } = "";
    public Resultado resultado { get; set; } = new Resultado();
    public Visual visual { get; set; } = new Visual();
}
