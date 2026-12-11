using Raylib_cs;

int x1 = 5;
int y1 = 4;
int x2 = 12;
int y2 = 7;

int escala = 25;
int origenX = 70;
int origenY = 570;

Raylib.InitWindow(650, 650, "Rasterizacion DDA");

while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.White);

    for (int i = 0; i <= 20; i++)
    {
        int x = origenX + i * escala;
        int y = origenY - i * escala;

        Raylib.DrawLine(x, origenY, x, origenY - 20 * escala, Color.LightGray);
        Raylib.DrawLine(origenX, y, origenX + 20 * escala, y, Color.LightGray);

        Raylib.DrawText(i.ToString(), x - 5, origenY + 10, 12, Color.Black);
        Raylib.DrawText(i.ToString(), origenX - 25, y - 6, 12, Color.Black);
    }

    Raylib.DrawLine(origenX, origenY, origenX + 20 * escala, origenY, Color.Black);
    Raylib.DrawLine(origenX, origenY, origenX, origenY - 20 * escala, Color.Black);

    DrawLineDDA(x1, y1, x2, y2, escala, origenX, origenY, Color.Red);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();


static void DrawLineDDA(int x1, int y1, int x2, int y2, int escala, int origenX, int origenY, Color color)
{
    int dx = x2 - x1;
    int dy = y2 - y1;

    int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));

    if (steps == 0)
    {
        int px = origenX + x1 * escala;
        int py = origenY - y1 * escala;

        Raylib.DrawRectangle(px - 10, py - 10, 20, 20, color);
        return;
    }

    float x = x1;
    float y = y1;

    float xInc = dx / (float)steps;
    float yInc = dy / (float)steps;

    for (int i = 0; i <= steps; i++)
    {
        int px = origenX + (int)MathF.Round(x) * escala;
        int py = origenY - (int)MathF.Round(y) * escala;

        Raylib.DrawRectangle(px - 10, py - 10, 20, 20, color);

        x = x + xInc;
        y = y + yInc;
    }
}