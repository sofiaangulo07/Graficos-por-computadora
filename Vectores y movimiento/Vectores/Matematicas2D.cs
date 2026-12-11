
using System.Numerics;

namespace LaboratorioSistemasVivos;

internal static class Matematicas2D
{
    public static Vector2 MoverHacia(
        Vector2 posicion, Vector2 objetivo, float rapidez, float dt)
    {
        Vector2 d = objetivo - posicion;
        float distancia = d.Length();

        if (distancia <= 0.0001f) return objetivo;

        Vector2 direccion = d / distancia;

        float paso = MathF.Min(
            MathF.Max(0, rapidez) * MathF.Max(0, dt), distancia);

        return posicion + direccion * paso;
    }
}
