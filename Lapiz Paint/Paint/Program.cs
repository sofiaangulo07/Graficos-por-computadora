using Raylib_cs;
using System.Numerics;
using System.Collections.Generic;

Color verde = new Color(131, 179, 145, 255);
Color naranja = new Color(255, 151, 71, 255);
Color cafe = new Color(83, 58, 48, 255);
Color negro = new Color(20, 23, 18, 255);
Color blanco = new Color(255, 255, 255, 255);

Color[] colores = { verde, naranja, cafe, negro, blanco };
string[] nombres = { "Verde", "Naranja", "Cafe", "Negro", "Blanco" };

Color colorActual = naranja;
Color color1 = naranja;
Color color2 = cafe;

string nombre1 = "Naranja";
string nombre2 = "Cafe";

bool primero = true;

Rectangle lienzo = new Rectangle(430, 80, 670, 480);

List<Trazo> trazos = new();

Herramienta herramientaActual = Herramienta.Lapiz;
float grosorActual = 4;
Vector2 mouseAnterior = Vector2.Zero;
bool dibujando = false;

Raylib.InitWindow(1200, 800, "Paint");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    Vector2 mouseActual = Raylib.GetMousePosition();

    if (Raylib.IsKeyPressed(KeyboardKey.Up))
        grosorActual = MathF.Min(30, grosorActual + 1);

    if (Raylib.IsKeyPressed(KeyboardKey.Down))
        grosorActual = MathF.Max(1, grosorActual - 1);

    if (Raylib.IsKeyPressed(KeyboardKey.L))
        herramientaActual = Herramienta.Lapiz;

    if (Raylib.IsKeyPressed(KeyboardKey.B))
        herramientaActual = Herramienta.Borrador;

    if (Raylib.IsKeyPressed(KeyboardKey.C))
        trazos.Clear();

    if (Raylib.IsMouseButtonPressed(MouseButton.Left))
    {
        for (int i = 0; i < 5; i++)
        {
            Rectangle boton = new Rectangle(30, 140 + i * 70, 340, 60);

            if (Raylib.CheckCollisionPointRec(mouseActual, boton))
            {
                colorActual = colores[i];

                if (primero)
                {
                    color1 = colores[i];
                    nombre1 = nombres[i];
                    primero = false;
                }
                else
                {
                    color2 = colores[i];
                    nombre2 = nombres[i];
                    primero = true;
                }
            }
        }

        for (int i = 0; i < 8; i++)
        {
            Rectangle boton = new Rectangle(430 + i * 85, 630, 75, 55);

            if (Raylib.CheckCollisionPointRec(mouseActual, boton))
            {
                float t = i / 7f;
                colorActual = Mezclar(color1, color2, t);
            }
        }

        if (Raylib.CheckCollisionPointRec(mouseActual, lienzo))
        {
            dibujando = true;
            mouseAnterior = mouseActual;
        }
    }

    if (dibujando && Raylib.IsMouseButtonDown(MouseButton.Left))
    {
        if (Raylib.CheckCollisionPointRec(mouseActual, lienzo))
        {
            Color colorTrazo = herramientaActual == Herramienta.Borrador
                ? Color.RayWhite : colorActual;

            if (Vector2.Distance(mouseAnterior, mouseActual) > 0)
            {
                trazos.Add(new Trazo(
                    mouseAnterior, mouseActual, colorTrazo, grosorActual));

                mouseAnterior = mouseActual;
            }
        }
        else
        {
            dibujando = false;
        }
    }

    if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        dibujando = false;

    Raylib.BeginDrawing();

    Raylib.ClearBackground(new Color(245, 246, 250, 255));

    Raylib.DrawRectangleRec(lienzo, Color.RayWhite);

    Raylib.BeginScissorMode(
        (int)lienzo.X,
        (int)lienzo.Y,
        (int)lienzo.Width,
        (int)lienzo.Height);

    foreach (Trazo t in trazos)
    {
        Raylib.DrawLineEx(t.Desde, t.Hasta, t.Grosor, t.Color);
    }

    Raylib.EndScissorMode();

    Raylib.DrawRectangleLines(430, 80, 670, 480, Color.Black);

    Raylib.DrawText("Paint", 30, 30, 38, Color.Black);
    Raylib.DrawText("Paleta de colores", 30, 115, 22, Color.Black);

    for (int i = 0; i < 5; i++)
    {
        int y = 140 + i * 70;

        Raylib.DrawRectangle(30, y, 340, 60, Color.White);
        Raylib.DrawRectangleLines(30, y, 340, 60, Color.Black);

        Raylib.DrawRectangle(40, y + 10, 40, 40, colores[i]);
        Raylib.DrawRectangleLines(40, y + 10, 40, 40, Color.Black);

        Raylib.DrawText(nombres[i], 95, y + 7, 20, Color.Black);

        Raylib.DrawText(
            $"RGB({colores[i].R}, {colores[i].G}, {colores[i].B})  {Hex(colores[i])}",
            95, y + 34, 15, Color.DarkGray);
    }

    Raylib.DrawText(
        $"Herramienta: {herramientaActual}",
        30, 510, 20, Color.Black);

    Raylib.DrawText(
        $"Grosor: {grosorActual}",
        30, 545, 20, Color.Black);

    Raylib.DrawText("Color actual", 30, 580, 20, Color.Black);

    Raylib.DrawRectangle(30, 610, 60, 40, colorActual);
    Raylib.DrawRectangleLines(30, 610, 60, 40, Color.Black);

    Raylib.DrawText("Dibujo", 430, 45, 24, Color.Black);

    Raylib.DrawText(
        $"Degradado: {nombre1} y {nombre2}",
        430, 590, 24, Color.Black);

    for (int i = 0; i < 8; i++)
    {
        float t = i / 7f;

        Color degradado = Mezclar(color1, color2, t);

        Raylib.DrawRectangle(
            430 + i * 85, 630, 75, 55, degradado);
    }

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

string Hex(Color color)
{
    return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
}

Color Mezclar(Color color1, Color color2, float t)
{
    byte r = (byte)(color1.R + (color2.R - color1.R) * t);
    byte g = (byte)(color1.G + (color2.G - color1.G) * t);
    byte b = (byte)(color1.B + (color2.B - color1.B) * t);

    return new Color(r, g, b, (byte)255);
}

enum Herramienta
{
    Lapiz,
    Borrador
}

readonly record struct Trazo(
    Vector2 Desde,
    Vector2 Hasta,
    Color Color,
    float Grosor);
