using System.Numerics;
using Raylib_cs;

namespace CirculosBresenham;

internal static class Program
{
    [STAThread]
    public static void Main()
    {
        const int ancho = 900;
        const int alto = 650;

        bool esperandoRadio = false;
        bool circuloListo = false;
        bool mostrarCuadricula = true;

        Vector2 centro = Vector2.Zero;
        int radio = 0;

        Raylib.InitWindow(ancho, alto, "Circulos con Bresenham");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            Vector2 mouse = Raylib.GetMousePosition();

            if (Raylib.IsKeyPressed(KeyboardKey.C))
            {
                esperandoRadio = false;
                circuloListo = false;
                radio = 0;
            }

            if (Raylib.IsKeyPressed(KeyboardKey.G))
            {
                mostrarCuadricula = !mostrarCuadricula;
            }

            if (Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                if (!esperandoRadio)
                {
                    centro = mouse;
                    radio = 0;
                    circuloListo = false;
                    esperandoRadio = true;
                }
                else
                {
                    radio = CalcularRadio(centro, mouse);
                    circuloListo = true;
                    esperandoRadio = false;
                }
            }

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.RayWhite);

            if (mostrarCuadricula)
            {
                DibujarCuadricula(ancho, alto, 25);
            }

            if (esperandoRadio)
            {
                int radioTemporal = CalcularRadio(centro, mouse);

                Raylib.DrawCircleLines(
                    (int)centro.X,
                    (int)centro.Y,
                    radioTemporal,
                    Color.Gray);

                Raylib.DrawText(
                    $"Radio: {radioTemporal}",
                    20, 55, 20, Color.Gray);
            }

            if (circuloListo)
            {
                DibujarCirculoBresenham(
                    (int)MathF.Round(centro.X),
                    (int)MathF.Round(centro.Y),
                    radio,
                    Color.DarkBlue);

                Raylib.DrawText(
                    $"Radio: {radio}",
                    20, 55, 20, Color.DarkBlue);
            }

            if (esperandoRadio || (circuloListo && radio > 3))
            {
                Raylib.DrawCircle(
                    (int)centro.X,
                    (int)centro.Y,
                    3,
                    Color.Orange);
            }

            Raylib.DrawText(
                "Circulos con Bresenham",
                20, 20, 28, Color.DarkBlue);

            if (esperandoRadio || circuloListo)
            {
                Raylib.DrawText(
                    $"Centro: ({centro.X}, {centro.Y})",
                    20, 85, 18, Color.Gray);
            }

            Raylib.DrawText(
                $"Mouse: ({mouse.X}, {mouse.Y})",
                20, 110, 18, Color.Gray);

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }

    static void DibujarCuadricula(int ancho, int alto, int paso)
    {
        for (int x = 0; x <= ancho; x += paso)
            Raylib.DrawLine(x, 0, x, alto, Color.LightGray);

        for (int y = 0; y <= alto; y += paso)
            Raylib.DrawLine(0, y, ancho, y, Color.LightGray);
    }

    static int CalcularRadio(Vector2 centro, Vector2 puntoBorde)
    {
        Vector2 diferencia = puntoBorde - centro;

        float distancia = MathF.Sqrt(
            diferencia.X * diferencia.X +
            diferencia.Y * diferencia.Y);

        return (int)MathF.Round(distancia);
    }

    static void DibujarOchoPuntos(
        int xc, int yc, int x, int y, Color color)
    {
        Raylib.DrawPixel(xc + x, yc + y, color);
        Raylib.DrawPixel(xc - x, yc + y, color);
        Raylib.DrawPixel(xc + x, yc - y, color);
        Raylib.DrawPixel(xc - x, yc - y, color);

        Raylib.DrawPixel(xc + y, yc + x, color);
        Raylib.DrawPixel(xc - y, yc + x, color);
        Raylib.DrawPixel(xc + y, yc - x, color);
        Raylib.DrawPixel(xc - y, yc - x, color);
    }

    static void DibujarCirculoBresenham(
        int xc, int yc, int radio, Color color)
    {
        int x = 0;
        int y = radio;
        int e = 3 - 2 * radio;

        while (x <= y)
        {
            DibujarOchoPuntos(xc, yc, x, y, color);

            if (e < 0)
            {
                e += 4 * x + 6;
            }
            else
            {
                e += 4 * (x - y) + 10;
                y--;
            }

            x++;
        }
    }
}
