using System.Numerics;

namespace LaboratorioSistemasVivos;

internal static class Matematicas2D
{
    public static float[,] Identidad()
    {
        return new float[,]
        {
            { 1, 0, 0 },
            { 0, 1, 0 },
            { 0, 0, 1 }
        };
    }

    public static Vector2 AplicarPunto(float[,] m, Vector2 p)
    {
        float x = m[0, 0] * p.X + m[0, 1] * p.Y + m[0, 2];
        float y = m[1, 0] * p.X + m[1, 1] * p.Y + m[1, 2];

        return new Vector2(x, y);
    }
}