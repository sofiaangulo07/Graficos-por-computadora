using System.Numerics;

public static class Mov
{
    public static Vector2 MoverHacia(
        Vector2 posicion,
        Vector2 objetivo,
        float rapidez,
        float dt)
    {
        Vector2 d = objetivo - posicion;

        float distancia = d.Length();

        if (distancia <= 0.0001f)
            return objetivo;

        Vector2 direccion = d / distancia;

        float paso = MathF.Min(rapidez * dt, distancia);

        return posicion + direccion * paso;
    }

    public static Vector2 Rotar(Vector2 punto, float grados)
    {
        float angulo = grados * MathF.PI / 180;

        float x = punto.X * MathF.Cos(angulo)
                - punto.Y * MathF.Sin(angulo);

        float y = punto.X * MathF.Sin(angulo)
                + punto.Y * MathF.Cos(angulo);

        return new Vector2(x, y);
    }

}
