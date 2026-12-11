using System.Numerics;
using System.Text.Json;
using Raylib_cs;
using static LaboratorioSistemasVivos.Matematicas2D;

namespace LaboratorioSistemasVivos;

internal static class Program
{
    private const float PxPorUnidad = 40;
    private static readonly Vector2 OrigenPantalla = new(80, 700);
    private static readonly Vector2 AnclaVisual = new(8, 5);

    private static readonly Vector2[] geometriaOriginal =
    {
        new(1, 0),
        new(-1, 1),
        new(-1, -1)
    };

    private static float angulo = 90;
    private static float sx = 2;
    private static float sy = 1;

    private static int orden = 1;
    private static bool pausa = true;
    private static bool verPivote = false;

    [STAThread]
    private static void Main()
    {
        Raylib.InitWindow(1200, 800, "Composicion");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();

            LeerEntrada();

            if (!pausa)
                angulo = (angulo + 30 * dt) % 360;

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.RayWhite);

            DibujarPlano();
            DibujarComposicion();

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }

    private static void LeerEntrada()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.One))
            orden = 1;

        if (Raylib.IsKeyPressed(KeyboardKey.Two))
            orden = 2;

        if (Raylib.IsKeyPressed(KeyboardKey.Three))
            orden = 3;

        if (Raylib.IsKeyPressed(KeyboardKey.V))
            verPivote = !verPivote;

        if (Raylib.IsKeyPressed(KeyboardKey.P))
            pausa = !pausa;

        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            angulo = 90;
            sx = 2;
            sy = 1;
            orden = 1;
            pausa = true;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.J))
            CargarDatos();
    }

    private static Vector2 MundoAPantalla(Vector2 p)
    {
        return new Vector2(
            OrigenPantalla.X + PxPorUnidad * p.X,
            OrigenPantalla.Y - PxPorUnidad * p.Y);
    }

    private static void DibujarPlano()
    {
        for (int x = 0; x <= 18; x++)
        {
            Vector2 a = MundoAPantalla(new(x, 0));
            Vector2 b = MundoAPantalla(new(x, 16));

            Raylib.DrawLineV(a, b, Color.LightGray);

            Raylib.DrawText(x.ToString(),
                (int)a.X - 5, (int)a.Y + 9, 15, Color.Gray);
        }

        for (int y = 0; y <= 16; y++)
        {
            Vector2 a = MundoAPantalla(new(0, y));
            Vector2 b = MundoAPantalla(new(18, y));

            Raylib.DrawLineV(a, b, Color.LightGray);

            Raylib.DrawText(y.ToString(),
                (int)a.X - 28, (int)a.Y - 6, 15, Color.Gray);
        }
    }

    private static void Poligono(
        Vector2[] originales, float[,] matriz, Color color)
    {
        Vector2[] transformados = new Vector2[originales.Length];

        for (int i = 0; i < originales.Length; i++)
        {
            transformados[i] =
                AplicarPunto(matriz, originales[i]) + AnclaVisual;
        }

        for (int i = 0; i < transformados.Length; i++)
        {
            Raylib.DrawLineEx(
                MundoAPantalla(transformados[i]),
                MundoAPantalla(transformados[(i + 1) % transformados.Length]),
                3, color);
        }
    }

    private static void Punto(Vector2 p, Color color, string etiqueta)
    {
        Vector2 pantalla = MundoAPantalla(p);

        Raylib.DrawCircleV(pantalla, 6, color);

        Raylib.DrawText(etiqueta,
            (int)pantalla.X + 10,
            (int)pantalla.Y - 19, 17, color);
    }

    private static void DibujarComposicion()
    {
        Raylib.DrawText("Composicion",
            40, 24, 30, Color.DarkBlue);

        if (verPivote)
        {
            Vector2 centro = new(2, 2);
            Vector2 original = new(3, 2);

            Vector2 nuevo = AplicarPunto(
                RotarEnPivote(centro, angulo), original);

            Punto(centro, Color.Orange, "C");
            Punto(original, Color.Gray, "P");
            Punto(nuevo, Color.DarkBlue, "P nueva");

            Raylib.DrawLineEx(
                MundoAPantalla(centro),
                MundoAPantalla(nuevo),
                2, Color.DarkBlue);

            Raylib.DrawText("Pivote",
                850, 150, 24, Color.DarkBlue);

            Raylib.DrawText($"Angulo = {angulo:F1}",
                850, 200, 20, Color.Black);

            Raylib.DrawText("C = (2, 2)",
                850, 235, 20, Color.Black);

            Raylib.DrawText("P = (3, 2)",
                850, 270, 20, Color.Black);

            Raylib.DrawText(
                $"P nueva = ({nuevo.X:F2}, {nuevo.Y:F2})",
                850, 305, 20, Color.DarkBlue);

            return;
        }

        float[,] t = Traslacion(4, 1);
        float[,] r = Rotacion(angulo);
        float[,] s = Escala(sx, sy);

        float[,] modelo = orden switch
        {
            1 => Multiplicar(t, Multiplicar(r, s)),
            2 => Multiplicar(r, Multiplicar(t, s)),
            _ => Multiplicar(t, Multiplicar(s, r))
        };

        Poligono(geometriaOriginal, Identidad(), Color.Gray);
        Poligono(geometriaOriginal, modelo, Color.DarkBlue);

        Vector2 calculado = AplicarPunto(modelo, new(1, 0));

        string nombre = orden == 1 ? "TRS" :
                        orden == 2 ? "RTS" : "TSR";

        Raylib.DrawText(nombre,
            850, 150, 24, Color.DarkBlue);

        Raylib.DrawText("T = (4, 1)",
            850, 200, 20, Color.Black);

        Raylib.DrawText($"S = ({sx:F2}, {sy:F2})",
            850, 235, 20, Color.Black);

        Raylib.DrawText($"R = {angulo:F1}",
            850, 270, 20, Color.Black);

        Raylib.DrawText("P = (1, 0)",
            850, 320, 20, Color.Black);

        Raylib.DrawText(
            $"P nueva = ({calculado.X:F2}, {calculado.Y:F2})",
            850, 355, 20, Color.DarkBlue);

        Raylib.DrawText("Ancla = (8, 5)",
            850, 390, 20, Color.Gray);
    }

    private static void CargarDatos()
    {
        if (!File.Exists("datos/mock-response.json"))
            return;

        using JsonDocument json = JsonDocument.Parse(
            File.ReadAllText("datos/mock-response.json"));

        float energia = json.RootElement
            .GetProperty("resultado")
            .GetProperty("energiaFinal").GetSingle();

        var direccion = json.RootElement
            .GetProperty("visual")
            .GetProperty("direccion");

        Vector2 dir = new Vector2(
            direccion.GetProperty("x").GetSingle(),
            direccion.GetProperty("y").GetSingle());

        sx = sy = EscalaPorEnergia(energia);

        if (dir.LengthSquared() > 0.0001f)
            angulo = MathF.Atan2(dir.Y, dir.X) * 180 / MathF.PI;

        pausa = true;
    }
}
