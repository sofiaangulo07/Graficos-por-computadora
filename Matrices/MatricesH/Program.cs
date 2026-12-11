
using System.Numerics;
using Raylib_cs;
using static LaboratorioSistemasVivos.Matematicas2D;

namespace LaboratorioSistemasVivos;

internal static class Program
{
    private const float PxPorUnidad = 40;
    private static readonly Vector2 OrigenPantalla = new(80, 700);
    private static readonly Vector2 AnclaVisual = new(8, 5);

    private static bool identidad = true;

    [STAThread]
    private static void Main()
    {
        Raylib.InitWindow(1200, 800, "Matrices");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            if (Raylib.IsKeyPressed(KeyboardKey.I))
                identidad = true;

            if (Raylib.IsKeyPressed(KeyboardKey.E))
                identidad = false;

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.RayWhite);

            DibujarPlano();
            DibujarMatrices();

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }

    private static Vector2 MundoAPantalla(Vector2 p)
    {
        return new Vector2(
            OrigenPantalla.X + PxPorUnidad * p.X,
            OrigenPantalla.Y - PxPorUnidad * p.Y);
    }

    private static Vector2 PantallaAMundo(Vector2 p)
    {
        return new Vector2(
            (p.X - OrigenPantalla.X) / PxPorUnidad,
            (OrigenPantalla.Y - p.Y) / PxPorUnidad);
    }

    private static void DibujarPlano()
    {
        for (int x = 0; x <= 18; x++)
        {
            Vector2 a = MundoAPantalla(new(x, 0));
            Vector2 b = MundoAPantalla(new(x, 12));

            Raylib.DrawLineV(a, b, Color.LightGray);

            Raylib.DrawText(x.ToString(),
                (int)a.X - 5, (int)a.Y + 9, 15, Color.Gray);
        }

        for (int y = 0; y <= 12; y++)
        {
            Vector2 a = MundoAPantalla(new(0, y));
            Vector2 b = MundoAPantalla(new(18, y));

            Raylib.DrawLineV(a, b, Color.LightGray);

            Raylib.DrawText(y.ToString(),
                (int)a.X - 28, (int)a.Y - 6, 15, Color.Gray);
        }
    }

    private static void Poligono(
        Vector2[] originales, float[,] matriz,
        Vector2 ancla, Color color)
    {
        Vector2[] transformados = new Vector2[originales.Length];

        for (int i = 0; i < originales.Length; i++)
        {
            transformados[i] =
                AplicarPunto(matriz, originales[i]) + ancla;
        }

        for (int i = 0; i < transformados.Length; i++)
        {
            Raylib.DrawLineEx(
                MundoAPantalla(transformados[i]),
                MundoAPantalla(transformados[(i + 1) % transformados.Length]),
                3, color);
        }
    }

    private static void DibujarMatrices()
    {
        Vector2[] originales =
        {
            new(1, 2),
            new(0, 0),
            new(-1, 2)
        };

        float[,] matriz = identidad ? Identidad() : new float[,]
        {
            { 2, 0, 3 },
            { 0, 1, -1 },
            { 0, 0, 1 }
        };

        Poligono(originales, Identidad(), AnclaVisual, Color.Gray);
        Poligono(originales, matriz, AnclaVisual, Color.DarkBlue);

        Vector2 nuevo = AplicarPunto(matriz, originales[0]);
        Vector2 nuevoB = AplicarPunto(matriz, originales[1]);
        Vector2 nuevoC = AplicarPunto(matriz, originales[2]);

        Vector2 mouse = Raylib.GetMousePosition();
        Vector2 mouseMundo = PantallaAMundo(mouse);

        Raylib.DrawText("Matrices", 40, 24, 30, Color.DarkBlue);

        Raylib.DrawText(
            identidad ? "Identidad" : "Ejemplo",
            850, 190, 22, Color.DarkBlue);

        Raylib.DrawText(
            $"(1, 2) -> ({nuevo.X:F2}, {nuevo.Y:F2})",
            850, 245, 19, Color.DarkBlue);

        Raylib.DrawText(
            $"(0, 0) -> ({nuevoB.X:F2}, {nuevoB.Y:F2})",
            850, 280, 19, Color.DarkBlue);

        Raylib.DrawText(
            $"(-1, 2) -> ({nuevoC.X:F2}, {nuevoC.Y:F2})",
            850, 315, 19, Color.DarkBlue);

        Raylib.DrawText(
            $"Mouse: ({mouse.X:F0}, {mouse.Y:F0})",
            850, 385, 19, Color.DarkGray);

        Raylib.DrawText(
            $"Mundo: ({mouseMundo.X:F2}, {mouseMundo.Y:F2})",
            850, 420, 19, Color.DarkGray);

        Raylib.DrawText("Ancla: (8, 5)",
            850, 455, 19, Color.Gray);
    }
}
