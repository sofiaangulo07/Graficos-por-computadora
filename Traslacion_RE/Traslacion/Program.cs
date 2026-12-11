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

    private static readonly Vector2[] originales =
    {
        new(1, 0),
        new(-1, 1),
        new(-1, -1)
    };

    private static Vector2 traslacion = new(3, 2);
    private static float sx = 2;
    private static float sy = 0.5f;
    private static float angulo = 90;
    private static char operacion = 'T';

    [STAThread]
    private static void Main()
    {
        Raylib.InitWindow(1200, 800, "Transformaciones");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();

            LeerEntrada(dt);

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.RayWhite);

            DibujarPlano();
            DibujarTransformacion();

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }

    private static void LeerEntrada(float dt)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.T))
            operacion = 'T';

        if (Raylib.IsKeyPressed(KeyboardKey.S))
            operacion = 'S';

        if (Raylib.IsKeyPressed(KeyboardKey.O))
            operacion = 'O';

        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            traslacion = new(3, 2);
            sx = 2;
            sy = 0.5f;
            angulo = 90;
            operacion = 'T';
        }

        float dx = (Raylib.IsKeyDown(KeyboardKey.Right) ? 1 : 0)
                 - (Raylib.IsKeyDown(KeyboardKey.Left) ? 1 : 0);

        float dy = (Raylib.IsKeyDown(KeyboardKey.Up) ? 1 : 0)
                 - (Raylib.IsKeyDown(KeyboardKey.Down) ? 1 : 0);

        if (operacion == 'T')
            traslacion += new Vector2(dx, dy) * 2 * dt;

        if (operacion == 'S')
        {
            sx = Math.Clamp(sx + dx * dt, 0.1f, 3);
            sy = Math.Clamp(sy + dy * dt, 0.1f, 3);
        }

        if (operacion == 'O')
            angulo += dx * 60 * dt;

        if (operacion == 'S' &&
            Raylib.IsKeyPressed(KeyboardKey.J))
        {
            CargarEnergia();
        }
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
        Vector2[] puntos, float[,] matriz, Color color)
    {
        Vector2[] transformados = new Vector2[puntos.Length];

        for (int i = 0; i < puntos.Length; i++)
        {
            transformados[i] =
                AplicarPunto(matriz, puntos[i]) + AnclaVisual;
        }

        for (int i = 0; i < transformados.Length; i++)
        {
            Raylib.DrawLineEx(
                MundoAPantalla(transformados[i]),
                MundoAPantalla(transformados[(i + 1) % transformados.Length]),
                3, color);
        }
    }

    private static void DibujarTransformacion()
    {
        float[,] matriz = operacion switch
        {
            'T' => Traslacion(traslacion.X, traslacion.Y),
            'S' => Escala(sx, sy),
            _ => Rotacion(angulo)
        };

        Poligono(originales, Identidad(), Color.Gray);
        Poligono(originales, matriz, Color.DarkBlue);

        Raylib.DrawCircleV(
            MundoAPantalla(AnclaVisual), 4, Color.Orange);

        Raylib.DrawText("Transformaciones",
            40, 24, 30, Color.DarkBlue);

        if (operacion == 'T')
        {
            Raylib.DrawText("Traslacion",
                850, 150, 24, Color.DarkBlue);

            Raylib.DrawText($"tx = {traslacion.X:F2}",
                850, 200, 20, Color.Black);

            Raylib.DrawText($"ty = {traslacion.Y:F2}",
                850, 235, 20, Color.Black);
        }

        if (operacion == 'S')
        {
            Raylib.DrawText("Escala",
                850, 150, 24, Color.DarkBlue);

            Raylib.DrawText($"sx = {sx:F2}",
                850, 200, 20, Color.Black);

            Raylib.DrawText($"sy = {sy:F2}",
                850, 235, 20, Color.Black);
        }

        if (operacion == 'O')
        {
            Raylib.DrawText("Rotacion",
                850, 150, 24, Color.DarkBlue);

            Raylib.DrawText($"Angulo = {angulo:F1}",
                850, 200, 20, Color.Black);
        }

        string[] nombres = { "A", "B", "C" };

        for (int i = 0; i < originales.Length; i++)
        {
            Vector2 p = AplicarPunto(matriz, originales[i]);

            Raylib.DrawText(
                $"{nombres[i]} = ({p.X:F2}, {p.Y:F2})",
                850, 320 + i * 35, 20, Color.DarkBlue);
        }
    }

    private static void CargarEnergia()
    {
        if (!File.Exists("datos/mock-response.json"))
            return;

        using JsonDocument json = JsonDocument.Parse(
            File.ReadAllText("datos/mock-response.json"));

        float energia = json.RootElement
            .GetProperty("resultado")
            .GetProperty("energiaFinal").GetSingle();

        sx = sy = EscalaPorEnergia(energia);
    }
}
