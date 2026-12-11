
using System.Numerics;
using System.Text.Json;
using Raylib_cs;

namespace LaboratorioSistemasVivos;

internal static class Program
{
    private const float PxPorUnidad = 40;
    private static readonly Vector2 OrigenPantalla = new(80, 620);

    private static Vector2 flor1 = new(2, 2);
    private static Vector2 flor2 = new(5, 6);

    private static Vector2 posicion = new(2, 2);
    private static Vector2 objetivo = new(5, 6);

    private static float rapidez = 2;
    private static bool pausa = false;

    [STAThread]
    private static void Main()
    {
        Raylib.InitWindow(1100, 700, "Vectores y movimiento");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            float dt = Raylib.GetFrameTime();

            LeerEntrada(dt);

            if (!pausa)
                posicion = Matematicas2D.MoverHacia(
                    posicion, objetivo, rapidez, dt);

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.RayWhite);

            DibujarPlano();
            DibujarMovimiento();

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }

    private static void LeerEntrada(float dt)
    {
        if (Raylib.IsKeyPressed(KeyboardKey.P))
            pausa = !pausa;

        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            posicion = flor1;
            objetivo = flor2;
            rapidez = 2;
            pausa = false;
        }

        if (Raylib.IsKeyDown(KeyboardKey.Left))
            rapidez -= dt;

        if (Raylib.IsKeyDown(KeyboardKey.Right))
            rapidez += dt;

        rapidez = Math.Clamp(rapidez, 0, 10);

        Vector2 mouse = Raylib.GetMousePosition();

        if (Raylib.IsMouseButtonPressed(MouseButton.Left) &&
            mouse.X >= 80 && mouse.X <= 800 &&
            mouse.Y >= 140 && mouse.Y <= 620)
        {
            objetivo = PantallaAMundo(mouse);
        }

        if (Raylib.IsKeyPressed(KeyboardKey.One))
            objetivo = flor1;

        if (Raylib.IsKeyPressed(KeyboardKey.Two))
            objetivo = flor2;

        if (Raylib.IsKeyPressed(KeyboardKey.Three))
            objetivo = new(12, posicion.Y);

        if (Raylib.IsKeyPressed(KeyboardKey.Four))
            objetivo = posicion;

        if (Raylib.IsKeyPressed(KeyboardKey.J))
            CargarDatos();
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

    private static void Punto(Vector2 p, Color color, string etiqueta)
    {
        Vector2 pantalla = MundoAPantalla(p);

        Raylib.DrawCircleV(pantalla, 6, color);

        Raylib.DrawText(etiqueta,
            (int)pantalla.X + 10,
            (int)pantalla.Y - 19, 17, color);
    }

    private static void DibujarMovimiento()
    {
        Raylib.DrawText("Vectores y movimiento",
            40, 24, 30, Color.DarkBlue);

        Punto(flor1, Color.DarkGreen, "F1");
        Punto(flor2, Color.DarkGreen, "F2");

        Raylib.DrawLineEx(
            MundoAPantalla(posicion),
            MundoAPantalla(objetivo),
            2, Color.Gray);

        Punto(objetivo, Color.Orange, "Objetivo");
        Punto(posicion, Color.DarkBlue, "Agente");

        Raylib.DrawText(
            $"P = ({posicion.X:F2}, {posicion.Y:F2})",
            830, 190, 19, Color.DarkBlue);

        Raylib.DrawText(
            $"Q = ({objetivo.X:F2}, {objetivo.Y:F2})",
            830, 222, 19, Color.DarkBlue);

        Raylib.DrawText(
            $"Rapidez = {rapidez:F2} u/s",
            830, 254, 19, Color.DarkBlue);

        Raylib.DrawText(
            $"Distancia = {Vector2.Distance(posicion, objetivo):F3}",
            830, 286, 19, Color.DarkBlue);

        Raylib.DrawText(
            pausa ? "Pausa" : "Activo",
            830, 318, 19, Color.DarkBlue);
    }

    private static void CargarDatos()
    {
        if (!File.Exists("datos/mock-request.json") ||
            !File.Exists("datos/mock-response.json"))
            return;

        using JsonDocument peticion = JsonDocument.Parse(
            File.ReadAllText("datos/mock-request.json"));

        using JsonDocument respuesta = JsonDocument.Parse(
            File.ReadAllText("datos/mock-response.json"));

        var flores = peticion.RootElement
            .GetProperty("variables").GetProperty("flores");

        var ruta = respuesta.RootElement
            .GetProperty("resultado").GetProperty("ruta");

        rapidez = respuesta.RootElement
            .GetProperty("visual").GetProperty("velocidad").GetSingle();

        foreach (var flor in flores.EnumerateArray())
        {
            int id = flor.GetProperty("id").GetInt32();

            Vector2 punto = new Vector2(
                flor.GetProperty("x").GetSingle(),
                flor.GetProperty("y").GetSingle());

            if (id == ruta[0].GetInt32())
                posicion = punto;

            if (id == ruta[1].GetInt32())
                objetivo = punto;
        }
    }
}
