using System;
using System.Numerics;
using Raylib_cs;

Vector2[] iniciales =
{
    new Vector2(180, 550),
    new Vector2(280, 150),
    new Vector2(680, 150),
    new Vector2(780, 550)
};

Vector2[] puntosControl = new Vector2[4];

for (int i = 0; i < 4; i++)
    puntosControl[i] = iniciales[i];

int puntoSeleccionado = -1;
int muestras = 50;

bool mostrarGuias = true;

float progreso = 0;
float velocidad = 0.25f;

Raylib.InitWindow(960, 680, "Bezier");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    Vector2 mouse = Raylib.GetMousePosition();

    if (Raylib.IsMouseButtonPressed(MouseButton.Left))
    {
        float menor = 12;
        puntoSeleccionado = -1;

        for (int i = 0; i < 4; i++)
        {
            float distancia = Vector2.Distance(mouse, puntosControl[i]);

            if (distancia <= menor)
            {
                menor = distancia;
                puntoSeleccionado = i;
            }
        }
    }

    if (Raylib.IsMouseButtonDown(MouseButton.Left) &&
        puntoSeleccionado >= 0)
    {
        puntosControl[puntoSeleccionado] = mouse;
    }

    if (Raylib.IsMouseButtonReleased(MouseButton.Left))
        puntoSeleccionado = -1;

    if (Raylib.IsKeyPressed(KeyboardKey.G))
        mostrarGuias = !mostrarGuias;

    int tecla = Raylib.GetCharPressed();

    while (tecla != 0)
    {
        if (tecla == '+')
            muestras++;

        if (tecla == '-')
            muestras = Math.Max(4, muestras - 1);

        tecla = Raylib.GetCharPressed();
    }

    if (Raylib.IsKeyPressed(KeyboardKey.Up))
        velocidad += 0.25f;

    if (Raylib.IsKeyPressed(KeyboardKey.Down))
        velocidad = MathF.Max(0, velocidad - 0.25f);

    if (Raylib.IsKeyPressed(KeyboardKey.R))
    {
        for (int i = 0; i < 4; i++)
            puntosControl[i] = iniciales[i];

        puntoSeleccionado = -1;
        progreso = 0;
    }

    progreso += velocidad * Raylib.GetFrameTime();

    if (progreso > 1f)
        progreso = 0f;

    Vector2 posicion = EvaluarBezier(
        puntosControl[0], puntosControl[1],
        puntosControl[2], puntosControl[3], progreso);

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.RayWhite);

    Raylib.DrawText("Bezier", 30, 25, 30, Color.DarkBlue);

    Raylib.DrawText($"Muestras: {muestras}",
        30, 75, 18, Color.DarkGray);

    Raylib.DrawText($"t: {progreso:F2}",
        300, 75, 18, Color.DarkGray);

    Raylib.DrawText($"Velocidad: {velocidad:F2}",
        550, 75, 18, Color.DarkGray);

    if (mostrarGuias)
    {
        for (int i = 0; i < 3; i++)
        {
            Raylib.DrawLineV(
                puntosControl[i],
                puntosControl[i + 1],
                Color.LightGray);
        }
    }

    DibujarBezier(puntosControl, muestras, Color.DarkBlue);

    for (int i = 0; i < 4; i++)
    {
        Color color = Color.Orange;

        if (i == 0 || i == 3)
            color = Color.DarkBlue;

        Raylib.DrawCircleV(puntosControl[i], 8, color);

        Raylib.DrawText(
            $"P{i}",
            (int)puntosControl[i].X + 12,
            (int)puntosControl[i].Y - 20,
            18, Color.DarkGray);
    }

    Raylib.DrawCircleV(posicion, 8f, Color.Red);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

static Vector2 EvaluarBezier(
    Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
{
    Vector2 a = Vector2.Lerp(p0, p1, t);
    Vector2 b = Vector2.Lerp(p1, p2, t);
    Vector2 c = Vector2.Lerp(p2, p3, t);

    Vector2 d = Vector2.Lerp(a, b, t);
    Vector2 e = Vector2.Lerp(b, c, t);

    return Vector2.Lerp(d, e, t);
}

static void DibujarBezier(Vector2[] p, int muestras, Color color)
{
    Vector2 anterior = EvaluarBezier(p[0], p[1], p[2], p[3], 0f);

    for (int i = 1; i < muestras; i++)
    {
        float t = i / (float)(muestras - 1);

        Vector2 actual = EvaluarBezier(
            p[0], p[1], p[2], p[3], t);

        Raylib.DrawLineEx(anterior, actual, 3f, color);

        anterior = actual;
    }
}
