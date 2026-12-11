using System.Numerics;

namespace LaboratorioSistemasVivos;

internal static class Matematicas2D
{
    public static float[,] Identidad() => new float[,]
    {
        { 1, 0, 0 },
        { 0, 1, 0 },
        { 0, 0, 1 }
    };

    public static float[,] Traslacion(float tx, float ty) => new float[,]
    {
        { 1, 0, tx },
        { 0, 1, ty },
        { 0, 0, 1 }
    };

    public static float[,] Escala(float sx, float sy) => new float[,]
    {
        { sx, 0, 0 },
        { 0, sy, 0 },
        { 0, 0, 1 }
    };

    public static float[,] Rotacion(float anguloGrados)
    {
        float theta = anguloGrados * MathF.PI / 180f;
        float c = MathF.Cos(theta);
        float s = MathF.Sin(theta);

        return new float[,]
        {
            { c, -s, 0 },
            { s, c, 0 },
            { 0, 0, 1 }
        };
    }

    public static Vector2 AplicarPunto(float[,] m, Vector2 p)
    {
        float x = m[0, 0] * p.X + m[0, 1] * p.Y + m[0, 2];
        float y = m[1, 0] * p.X + m[1, 1] * p.Y + m[1, 2];

        return new Vector2(x, y);
    }

    public static float EscalaPorEnergia(float energia)
    {
        return 0.6f + 0.8f * Math.Clamp(energia / 100f, 0, 1);
    }
}
