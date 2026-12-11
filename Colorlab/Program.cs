using Raylib_cs;

string Hex(Color color)
{
    return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
}

Color morado = new Color(125, 106, 222, 255);
Color azul = new Color(76, 171, 255, 255);
Color verde = new Color(141, 230, 92, 255);
Color amarillo = new Color(255, 248, 113, 255);
Color rosa = new Color(255, 168, 214, 255);

Color color = morado;
Color pintado = Color.White;

Color color1 = morado;
Color color2 = azul;

string nombre1 = "Morado";
string nombre2 = "Azul";

bool primero = true;
float alpha = 1.0f;

Raylib.InitWindow(1200, 800, "Color Lab");

while (!Raylib.WindowShouldClose())
{
    int x = Raylib.GetMouseX();
    int y = Raylib.GetMouseY();

    if (Raylib.IsMouseButtonPressed(MouseButton.Left))
    {
        if (x >= 30 && x <= 370 && y >= 140 && y <= 200)
        {
            color = morado;

            if (primero)
            {
                color1 = morado;
                nombre1 = "Morado";
                primero = false;
            }
            else
            {
                color2 = morado;
                nombre2 = "Morado";
                primero = true;
            }
        }

        if (x >= 30 && x <= 370 && y >= 210 && y <= 270)
        {
            color = azul;

            if (primero)
            {
                color1 = azul;
                nombre1 = "Azul";
                primero = false;
            }
            else
            {
                color2 = azul;
                nombre2 = "Azul";
                primero = true;
            }
        }

        if (x >= 30 && x <= 370 && y >= 280 && y <= 340)
        {
            color = verde;

            if (primero)
            {
                color1 = verde;
                nombre1 = "Verde";
                primero = false;
            }
            else
            {
                color2 = verde;
                nombre2 = "Verde";
                primero = true;
            }
        }

        if (x >= 30 && x <= 370 && y >= 350 && y <= 410)
        {
            color = amarillo;

            if (primero)
            {
                color1 = amarillo;
                nombre1 = "Amarillo";
                primero = false;
            }
            else
            {
                color2 = amarillo;
                nombre2 = "Amarillo";
                primero = true;
            }
        }

        if (x >= 30 && x <= 370 && y >= 420 && y <= 480)
        {
            color = rosa;

            if (primero)
            {
                color1 = rosa;
                nombre1 = "Rosa";
                primero = false;
            }
            else
            {
                color2 = rosa;
                nombre2 = "Rosa";
                primero = true;
            }
        }

        if (y >= 630 && y <= 685)
        {
            if (x >= 430 && x <= 505)
            {
                float t = 0.00f;

                byte r = (byte)(color1.R + (color2.R - color1.R) * t);
                byte g = (byte)(color1.G + (color2.G - color1.G) * t);
                byte b = (byte)(color1.B + (color2.B - color1.B) * t);

                color = new Color(r, g, b, (byte)255);
            }

            if (x >= 515 && x <= 590)
            {
                float t = 0.14f;

                byte r = (byte)(color1.R + (color2.R - color1.R) * t);
                byte g = (byte)(color1.G + (color2.G - color1.G) * t);
                byte b = (byte)(color1.B + (color2.B - color1.B) * t);

                color = new Color(r, g, b, (byte)255);
            }

            if (x >= 600 && x <= 675)
            {
                float t = 0.29f;

                byte r = (byte)(color1.R + (color2.R - color1.R) * t);
                byte g = (byte)(color1.G + (color2.G - color1.G) * t);
                byte b = (byte)(color1.B + (color2.B - color1.B) * t);

                color = new Color(r, g, b, (byte)255);
            }

            if (x >= 685 && x <= 760)
            {
                float t = 0.43f;

                byte r = (byte)(color1.R + (color2.R - color1.R) * t);
                byte g = (byte)(color1.G + (color2.G - color1.G) * t);
                byte b = (byte)(color1.B + (color2.B - color1.B) * t);

                color = new Color(r, g, b, (byte)255);
            }

            if (x >= 770 && x <= 845)
            {
                float t = 0.57f;

                byte r = (byte)(color1.R + (color2.R - color1.R) * t);
                byte g = (byte)(color1.G + (color2.G - color1.G) * t);
                byte b = (byte)(color1.B + (color2.B - color1.B) * t);

                color = new Color(r, g, b, (byte)255);
            }

            if (x >= 855 && x <= 930)
            {
                float t = 0.71f;

                byte r = (byte)(color1.R + (color2.R - color1.R) * t);
                byte g = (byte)(color1.G + (color2.G - color1.G) * t);
                byte b = (byte)(color1.B + (color2.B - color1.B) * t);

                color = new Color(r, g, b, (byte)255);
            }

            if (x >= 940 && x <= 1015)
            {
                float t = 0.86f;

                byte r = (byte)(color1.R + (color2.R - color1.R) * t);
                byte g = (byte)(color1.G + (color2.G - color1.G) * t);
                byte b = (byte)(color1.B + (color2.B - color1.B) * t);

                color = new Color(r, g, b, (byte)255);
            }

            if (x >= 1025 && x <= 1100)
            {
                float t = 1.00f;

                byte r = (byte)(color1.R + (color2.R - color1.R) * t);
                byte g = (byte)(color1.G + (color2.G - color1.G) * t);
                byte b = (byte)(color1.B + (color2.B - color1.B) * t);

                color = new Color(r, g, b, (byte)255);
            }
        }

        if (x >= 430 && x <= 1130 && y >= 140 && y <= 420)
        {
            pintado = color;
        }
    }

    if (Raylib.IsMouseButtonDown(MouseButton.Left))
    {
        if (x >= 480 && x <= 980 && y >= 480 && y <= 515)
        {
            alpha = (x - 480) / 500f;
        }
    }

    Color transparente = Raylib.Fade(pintado, alpha);

    Raylib.BeginDrawing();

    Raylib.ClearBackground(new Color(245, 246, 250, 255));

    Raylib.DrawRectangle(30, 140, 340, 60, Color.White);
    Raylib.DrawRectangle(30, 210, 340, 60, Color.White);
    Raylib.DrawRectangle(30, 280, 340, 60, Color.White);
    Raylib.DrawRectangle(30, 350, 340, 60, Color.White);
    Raylib.DrawRectangle(30, 420, 340, 60, Color.White);

    Raylib.DrawRectangleLines(30, 140, 340, 60, Color.LightGray);
    Raylib.DrawRectangleLines(30, 210, 340, 60, Color.LightGray);
    Raylib.DrawRectangleLines(30, 280, 340, 60, Color.LightGray);
    Raylib.DrawRectangleLines(30, 350, 340, 60, Color.LightGray);
    Raylib.DrawRectangleLines(30, 420, 340, 60, Color.LightGray);

    Raylib.DrawRectangle(40, 150, 40, 40, morado);
    Raylib.DrawRectangle(40, 220, 40, 40, azul);
    Raylib.DrawRectangle(40, 290, 40, 40, verde);
    Raylib.DrawRectangle(40, 360, 40, 40, amarillo);
    Raylib.DrawRectangle(40, 430, 40, 40, rosa);

    Raylib.DrawRectangle(430, 140, 700, 280, Color.White);
    Raylib.DrawRectangle(430, 140, 700, 280, transparente);
    Raylib.DrawRectangleLines(430, 140, 700, 280, Color.Gray);

    Raylib.DrawRectangle(480, 495, 500, 6, Color.LightGray);
    Raylib.DrawCircle(480 + (int)(alpha * 500), 498, 13, color);

    float t1 = 0.00f;
    byte r1 = (byte)(color1.R + (color2.R - color1.R) * t1);
    byte g1 = (byte)(color1.G + (color2.G - color1.G) * t1);
    byte b1 = (byte)(color1.B + (color2.B - color1.B) * t1);
    Color degradado1 = new Color(r1, g1, b1, (byte)255);

    float t2 = 0.14f;
    byte r2 = (byte)(color1.R + (color2.R - color1.R) * t2);
    byte g2 = (byte)(color1.G + (color2.G - color1.G) * t2);
    byte b2 = (byte)(color1.B + (color2.B - color1.B) * t2);
    Color degradado2 = new Color(r2, g2, b2, (byte)255);

    float t3 = 0.29f;
    byte r3 = (byte)(color1.R + (color2.R - color1.R) * t3);
    byte g3 = (byte)(color1.G + (color2.G - color1.G) * t3);
    byte b3 = (byte)(color1.B + (color2.B - color1.B) * t3);
    Color degradado3 = new Color(r3, g3, b3, (byte)255);

    float t4 = 0.43f;
    byte r4 = (byte)(color1.R + (color2.R - color1.R) * t4);
    byte g4 = (byte)(color1.G + (color2.G - color1.G) * t4);
    byte b4 = (byte)(color1.B + (color2.B - color1.B) * t4);
    Color degradado4 = new Color(r4, g4, b4, (byte)255);

    float t5 = 0.57f;
    byte r5 = (byte)(color1.R + (color2.R - color1.R) * t5);
    byte g5 = (byte)(color1.G + (color2.G - color1.G) * t5);
    byte b5 = (byte)(color1.B + (color2.B - color1.B) * t5);
    Color degradado5 = new Color(r5, g5, b5, (byte)255);

    float t6 = 0.71f;
    byte r6 = (byte)(color1.R + (color2.R - color1.R) * t6);
    byte g6 = (byte)(color1.G + (color2.G - color1.G) * t6);
    byte b6 = (byte)(color1.B + (color2.B - color1.B) * t6);
    Color degradado6 = new Color(r6, g6, b6, (byte)255);

    float t7 = 0.86f;
    byte r7 = (byte)(color1.R + (color2.R - color1.R) * t7);
    byte g7 = (byte)(color1.G + (color2.G - color1.G) * t7);
    byte b7 = (byte)(color1.B + (color2.B - color1.B) * t7);
    Color degradado7 = new Color(r7, g7, b7, (byte)255);

    float t8 = 1.00f;
    byte r8 = (byte)(color1.R + (color2.R - color1.R) * t8);
    byte g8 = (byte)(color1.G + (color2.G - color1.G) * t8);
    byte b8 = (byte)(color1.B + (color2.B - color1.B) * t8);
    Color degradado8 = new Color(r8, g8, b8, (byte)255);

    Raylib.DrawRectangle(430, 630, 75, 55, degradado1);
    Raylib.DrawRectangle(515, 630, 75, 55, degradado2);
    Raylib.DrawRectangle(600, 630, 75, 55, degradado3);
    Raylib.DrawRectangle(685, 630, 75, 55, degradado4);
    Raylib.DrawRectangle(770, 630, 75, 55, degradado5);
    Raylib.DrawRectangle(855, 630, 75, 55, degradado6);
    Raylib.DrawRectangle(940, 630, 75, 55, degradado7);
    Raylib.DrawRectangle(1025, 630, 75, 55, degradado8);

    Raylib.DrawText("COLOR LAB", 30, 30, 38, Color.Black);
    Raylib.DrawText("Selecciona un color", 30, 80, 20, Color.DarkGray);
    Raylib.DrawText("Paleta de  colores", 30, 115, 22, Color.Black);

    Raylib.DrawText("Morado", 95, 147, 20, Color.Black);
    Raylib.DrawText("Azul", 95, 217, 20, Color.Black);
    Raylib.DrawText("Verde", 95, 287, 20, Color.Black);
    Raylib.DrawText("Amarillo", 95, 357, 20, Color.Black);
    Raylib.DrawText("Rosa", 95, 427, 20, Color.Black);

    Raylib.DrawText($"RGB(125, 106, 222)  {Hex(morado)}", 95, 174, 15, Color.DarkGray);
    Raylib.DrawText($"RGB(76, 171, 255)  {Hex(azul)}", 95, 244, 15, Color.DarkGray);
    Raylib.DrawText($"RGB(141, 230, 92)  {Hex(verde)}", 95, 314, 15, Color.DarkGray);
    Raylib.DrawText($"RGB(255, 248, 113)  {Hex(amarillo)}", 95, 384, 15, Color.DarkGray);
    Raylib.DrawText($"RGB(255, 168, 214)  {Hex(rosa)}", 95, 454, 15, Color.DarkGray);

    if (primero)
    {
        Raylib.DrawText("Siguiente: COLOR 1", 30, 510, 18, Color.DarkGray);
    }
    else
    {
        Raylib.DrawText("Siguiente: COLOR 2", 30, 510, 18, Color.DarkGray);
    }

    Raylib.DrawText("Rectangulo para pintar", 430, 110, 24, Color.Black);

    Raylib.DrawText("Transparencia (alpha)", 430, 450, 24, Color.Black);
    Raylib.DrawText("0", 475, 515, 16, Color.DarkGray);
    Raylib.DrawText("255", 965, 515, 16, Color.DarkGray);
    Raylib.DrawText($"Alpha: {(int)(alpha * 255)}", 680, 535, 20, Color.DarkGray);

    Raylib.DrawText($"Degradado: {nombre1} y {nombre2}", 430, 590, 24, Color.Black);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();