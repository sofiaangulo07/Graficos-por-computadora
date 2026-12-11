using Raylib_cs;
using System.Numerics;

public static class Escenario
{
    static Color arena = new Color(237, 199, 141, 255);
    static Color cielo = new Color(155, 203, 233, 255);
    static Color verde = new Color(96, 128, 71, 255);
    static Color piel = new Color(241, 212, 177, 255);
    static Color sombrero = new Color(166, 139, 93, 255);
    static Color oscuro = new Color(56, 52, 44, 255);

    public static Vector2 agua = new Vector2(1350, 320);
    public static Vector2 refugio = new Vector2(1720, 420);

    public static Vector2[] plantas =
    {
        new Vector2(90, 440),
        new Vector2(380, 180),
        new Vector2(690, 350),
        new Vector2(870, 130),
        new Vector2(1170, 470),
        new Vector2(1580, 270)
    };

    public static Vector2[] rocas =
    {
        new Vector2(45, 160),
        new Vector2(280, 350),
        new Vector2(510, 470),
        new Vector2(740, 110),
        new Vector2(1050, 260),
        new Vector2(1490, 130)
    };

    public static float Camara(Vector2 posicion)
    {
        return Math.Clamp(posicion.X - 420, 0, 1000);
    }

    public static Vector2 Pantalla(
        Vector2 punto, float camara, bool superior)
    {
        return new Vector2(
            15 + punto.X - camara,
            superior
                ? 690 - punto.Y
                : 690 - punto.Y * 0.5f);
    }

    static Color Mezclar(Color a, Color b, float t)
    {
        t = Math.Clamp(t, 0, 1);

        return new Color(
            (byte)(a.R + (b.R - a.R) * t),
            (byte)(a.G + (b.G - a.G) * t),
            (byte)(a.B + (b.B - a.B) * t),
            (byte)255);
    }

    public static Color ColorEstres(string color)
    {
        if (color == "verde")
            return new Color(88, 147, 76, 255);

        if (color == "amarillo")
            return new Color(233, 198, 59, 255);

        if (color == "rojo")
            return new Color(220, 72, 64, 255);

        return Color.Gray;
    }

    public static float Escala(int i)
    {
        return 0.7f + (i % 3) * 0.3f;
    }

    static Vector2 CentroSombra(
        Vector2 objeto, int sombra, float escala)
    {
        return objeto + new Vector2(
            -sombra * 0.35f * escala,
            -sombra * 0.20f * escala);
    }

    static float RadioSombra(int sombra, float escala)
    {
        return sombra * 0.9f * escala;
    }

    public static bool EnSombra(Vector2 posicion, int sombra)
    {
        if (sombra <= 0)
            return false;

        for (int i = 0; i < rocas.Length; i++)
        {
            Vector2 centro =
                CentroSombra(rocas[i], sombra, Escala(i));

            if (Vector2.Distance(posicion, centro)
                <= RadioSombra(sombra, Escala(i)))
                return true;
        }

        for (int i = 0; i < plantas.Length; i++)
        {
            Vector2 centro =
                CentroSombra(plantas[i], sombra, Escala(i));

            if (Vector2.Distance(posicion, centro)
                <= RadioSombra(sombra, Escala(i)))
                return true;
        }

        return false;
    }

    public static void Dibujar(
        Variables datos,
        Respuesta respuesta,
        Vector2 posicion,
        Vector2 direccion,
        bool superior,
        bool muerto,
        bool descanso,
        bool aguaConsumida,
        float tiempo)
    {
        float camara = Camara(posicion);

        float calor = datos.temperatura / 100f;

        Color suelo = Mezclar(arena,
            new Color(230, 153, 99, 255), calor);

        Color ambiente = Mezclar(cielo,
            new Color(216, 178, 154, 255), calor);

        Raylib.BeginScissorMode(15, 65, 860, 665);

        Raylib.DrawRectangle(15, 65, 860, 665, suelo);

        if (!superior)
        {
            Raylib.DrawRectangle(
                15, 65, 860, 300, ambiente);

            DibujarMontanas();

            float radiacion =
                datos.radiacion_solar / 100f;

            Color sol = Mezclar(
                Color.Yellow, Color.Orange, radiacion);

            Raylib.DrawCircle(
                770, 150, 30 + radiacion * 18, sol);
        }
        else
        {
            Color tierra = new Color(215, 177, 125, 255);

            Raylib.DrawEllipse(
                120 - (int)camara, 140,
                180, 65, tierra);

            Raylib.DrawEllipse(
                640 - (int)camara, 700,
                210, 80, tierra);

            Raylib.DrawEllipse(
                1150 - (int)camara, 160,
                200, 65, tierra);
        }

        for (int i = 0; i < 150; i++)
        {
            int x = 15 + (i * 137) % 1850
                - (int)camara;

            int y = superior
                ? 125 + (i * 73) % 580
                : 385 + (i * 73) % 320;

            Color detalle = Mezclar(
                suelo,
                new Color(170, 125, 81, 255),
                (100 - datos.humedad) / 150f);

            Raylib.DrawLine(
                x, y, x + 5 + i % 8, y, detalle);
        }

        for (int i = 0; i < plantas.Length; i++)
        {
            DibujarSombra(
                plantas[i], camara, superior,
                datos.sombra, Escala(i));
        }

        for (int i = 0; i < rocas.Length; i++)
        {
            DibujarSombra(
                rocas[i], camara, superior,
                datos.sombra, Escala(i));
        }

        Vector2 p = Pantalla(agua, camara, superior);

        DibujarAgua(
            p, datos.agua,
            respuesta.visual.cantidad,
            superior, aguaConsumida);

        DibujarRefugio(
            Pantalla(refugio, camara, superior),
            superior);

        for (int i = 0; i < plantas.Length; i++)
        {
            Vector2 punto =
                Pantalla(plantas[i], camara, superior);

            DibujarCactus(
                punto, Escala(i), superior);
        }

        for (int i = 0; i < rocas.Length; i++)
        {
            Vector2 punto =
                Pantalla(rocas[i], camara, superior);

            DibujarRoca(punto, Escala(i));
        }

        Color ropa = ColorEstres(respuesta.visual.color);

        if (muerto)
            ropa = Color.Gray;

        DibujarPersonaje(
            Pantalla(posicion, camara, superior),
            direccion, ropa, superior, muerto,
            descanso, tiempo,
            respuesta.visual.intensidad);

        Raylib.EndScissorMode();
    }

    static void DibujarSombra(
        Vector2 objeto, float camara,
        bool superior, int sombra, float escala)
    {
        if (sombra <= 0)
            return;

        Vector2 centro = Pantalla(
            CentroSombra(objeto, sombra, escala),
            camara, superior);

        float radio = RadioSombra(sombra, escala);

        Color color = new Color(
            (byte)87, (byte)74, (byte)58,
            (byte)(35 + sombra * 0.8f));

        Raylib.DrawEllipse(
            (int)centro.X,
            (int)centro.Y,
            radio,
            superior ? radio : radio * 0.5f,
            color);
    }

    static void DibujarMontanas()
    {
        Color a = new Color(182, 154, 131, 255);
        Color b = new Color(198, 164, 125, 255);

        Raylib.DrawTriangle(
            new Vector2(-60, 365),
            new Vector2(370, 365),
            new Vector2(155, 170), a);

        Raylib.DrawTriangle(
            new Vector2(100, 365),
            new Vector2(560, 365),
            new Vector2(325, 125), a);

        Raylib.DrawTriangle(
            new Vector2(440, 365),
            new Vector2(920, 365),
            new Vector2(690, 160), a);

        Raylib.DrawTriangle(
            new Vector2(-90, 365),
            new Vector2(390, 365),
            new Vector2(110, 280), b);

        Raylib.DrawTriangle(
            new Vector2(200, 365),
            new Vector2(700, 365),
            new Vector2(470, 255), b);

        Raylib.DrawTriangle(
            new Vector2(550, 365),
            new Vector2(1000, 365),
            new Vector2(790, 275), b);
    }

    static void DibujarCactus(
        Vector2 p, float escala, bool superior)
    {
        int x = (int)p.X;
        int y = (int)p.Y;

        if (superior)
        {
            Raylib.DrawCircle(
                x - (int)(20 * escala),
                y + 4, 12 * escala, verde);

            Raylib.DrawCircle(
                x + (int)(20 * escala),
                y - 6, 12 * escala, verde);

            Raylib.DrawCircle(
                x, y, 18 * escala,
                new Color(70, 109, 52, 255));

            Raylib.DrawCircle(
                x, y, 14 * escala,
                new Color(121, 151, 85, 255));

            for (int i = -1; i <= 1; i++)
            {
                Raylib.DrawLine(
                    x + i * 7, y - 9,
                    x + i * 7, y + 9, verde);
            }

            return;
        }

        float h = 80 * escala;
        float g = 16 * escala;

        Raylib.DrawLineEx(
            p, p + new Vector2(0, -h), g, verde);

        Raylib.DrawCircleV(
            p + new Vector2(0, -h), g / 2, verde);

        Raylib.DrawLineEx(
            p + new Vector2(0, -30 * escala),
            p + new Vector2(-25 * escala, -30 * escala),
            g, verde);

        Raylib.DrawLineEx(
            p + new Vector2(-25 * escala, -30 * escala),
            p + new Vector2(-25 * escala, -55 * escala),
            g, verde);

        Raylib.DrawCircleV(
            p + new Vector2(-25 * escala, -55 * escala),
            g / 2, verde);

        Raylib.DrawLineEx(
            p + new Vector2(0, -42 * escala),
            p + new Vector2(25 * escala, -42 * escala),
            g, verde);

        Raylib.DrawLineEx(
            p + new Vector2(25 * escala, -42 * escala),
            p + new Vector2(25 * escala, -65 * escala),
            g, verde);

        Raylib.DrawCircleV(
            p + new Vector2(25 * escala, -65 * escala),
            g / 2, verde);
    }

    static void DibujarRoca(Vector2 p, float escala)
    {
        Raylib.DrawPoly(
            p, 6, 29 * escala, 15,
            new Color(145, 135, 122, 255));

        Raylib.DrawPoly(
            p + new Vector2(-6, -7),
            5, 17 * escala, 30,
            new Color(176, 164, 150, 255));
    }

    static void DibujarAgua(
        Vector2 p, int nivel, float cantidad,
        bool superior, bool consumida)
    {
        int x = (int)p.X;
        int y = (int)p.Y;

        float ancho = 40 + nivel * 0.8f;
        float alto = superior
            ? ancho * 0.65f
            : ancho * 0.35f;

        if (consumida || nivel == 0)
        {
            Raylib.DrawEllipse(
                x, y, 42, superior ? 26 : 14,
                new Color(174, 141, 102, 255));

            Raylib.DrawText(
                consumida ? "Agua utilizada" : "Sin agua",
                x - 45, y + 35, 15, oscuro);

            return;
        }

        Raylib.DrawEllipse(
            x, y, ancho, alto,
            new Color(66, 138, 168, 255));

        Raylib.DrawEllipse(
            x, y, ancho - 5, alto - 4,
            new Color(91, 177, 211, 255));

        int particulas =
            (int)Math.Clamp(cantidad, 0, 100);

        for (int i = 0; i < particulas; i++)
        {
            int px = x - 25 + (i * 23) % 50;
            int py = y - 8 + (i * 11) % 16;

            Raylib.DrawLine(
                px, py, px + 7, py, Color.SkyBlue);
        }
    }

    static void DibujarRefugio(
        Vector2 p, bool superior)
    {
        int x = (int)p.X;
        int y = (int)p.Y;

        Color pared = new Color(190, 160, 113, 255);
        Color techo = new Color(119, 93, 64, 255);

        if (superior)
        {
            Raylib.DrawRectangle(
                x - 45, y - 35, 90, 70, techo);

            Raylib.DrawRectangleLines(
                x - 45, y - 35, 90, 70, oscuro);

            Raylib.DrawLine(
                x, y - 35, x, y + 35, pared);

            Raylib.DrawRectangle(
                x - 45, y - 12, 8, 24, oscuro);
        }
        else
        {
            Raylib.DrawRectangle(
                x - 45, y - 70, 90, 70, pared);

            Raylib.DrawTriangle(
                new Vector2(x - 55, y - 70),
                new Vector2(x + 55, y - 70),
                new Vector2(x, y - 110), techo);

            Raylib.DrawRectangle(
                x - 12, y - 42, 24, 42, oscuro);

            Raylib.DrawRectangle(
                x - 36, y - 49, 17, 19,
                Color.SkyBlue);
        }

        Raylib.DrawText(
            "REFUGIO", x - 35,
            superior ? y - 58 : y - 135,
            18, oscuro);
    }

    static Vector2 Punto(
        Vector2 centro, float x, float y, float angulo)
    {
        return centro + Matematicas.Rotar(
            new Vector2(x, y), angulo);
    }

    static void Linea(
        Vector2 centro,
        float x1, float y1,
        float x2, float y2,
        float angulo, float grosor, Color color)
    {
        Raylib.DrawLineEx(
            Punto(centro, x1, y1, angulo),
            Punto(centro, x2, y2, angulo),
            grosor, color);
    }

    static void DibujarPersonaje(
        Vector2 p, Vector2 direccion,
        Color ropa, bool superior,
        bool muerto, bool descanso,
        float tiempo, float intensidad)
    {
        int x = (int)p.X;
        int y = (int)p.Y;

        float paso = muerto || descanso
            ? 0
            : MathF.Sin(tiempo * 6) * 10;

        if (superior)
        {
            float angulo = MathF.Atan2(
                -direccion.Y, direccion.X)
                * 180 / MathF.PI + 90;

            Linea(p, -8, 12, -8, 29 + paso,
                angulo, 9, oscuro);

            Linea(p, 8, 12, 8, 29 - paso,
                angulo, 9, oscuro);

            Raylib.DrawRectanglePro(
                new Rectangle(x, y, 28, 29),
                new Vector2(14, 4), angulo, ropa);

            Linea(p, -14, 4, -22, 14,
                angulo, 8, piel);

            Linea(p, 14, 4, 22, 14,
                angulo, 8, piel);

            Vector2 cabeza =
                Punto(p, 0, -9, angulo);

            Raylib.DrawCircleV(
                cabeza, 22, sombrero);

            Raylib.DrawCircleV(
                cabeza, 13,
                new Color(210, 181, 130, 255));

            if (muerto)
            {
                Raylib.DrawLine(
                    x - 8, y - 8, x + 8, y + 8, oscuro);

                Raylib.DrawLine(
                    x - 8, y + 8, x + 8, y - 8, oscuro);
            }
        }
        else if (descanso && !muerto)
        {
            Raylib.DrawRectangle(
                x - 14, y - 32, 28, 32, ropa);

            Raylib.DrawCircle(
                x, y - 48, 19, piel);

            Raylib.DrawEllipse(
                x, y - 66, 24, 7, sombrero);

            Raylib.DrawLineEx(
                new Vector2(x - 8, y),
                new Vector2(x + 18, y + 8),
                7, oscuro);

            Raylib.DrawLineEx(
                new Vector2(x + 18, y + 8),
                new Vector2(x + 31, y + 8),
                7, oscuro);
        }
        else
        {
            float giro = muerto ? -90 : 0;
            int lado = direccion.X < 0 ? -1 : 1;

            Linea(p, -7, 0, -7 + paso, 27,
                giro, 7, oscuro);

            Linea(p, 7, 0, 7 - paso, 27,
                giro, 7, oscuro);

            Raylib.DrawRectanglePro(
                new Rectangle(x, y, 28, 34),
                new Vector2(14, 32), giro, ropa);

            Vector2 cara =
                Punto(p, 0, -48, giro);

            Raylib.DrawCircleV(cara, 19, piel);

            Raylib.DrawCircleV(
                Punto(p, 0, -69, giro), 13, sombrero);

            Linea(p, -25, -60, 25, -60,
                giro, 6, sombrero);

            Raylib.DrawCircleV(
                Punto(p, 9 * lado, -47, giro),
                2, oscuro);

            Linea(p, -3, -25, 12 * lado, -9,
                giro, 6, piel);

            if (muerto)
            {
                Linea(p, 4, -52, 12, -44,
                    giro, 2, oscuro);

                Linea(p, 4, -44, 12, -52,
                    giro, 2, oscuro);
            }
        }

        if (descanso)
        {
            Raylib.DrawText(
                "Z z z", x + 20,
                y - (superior ? 45 : 85),
                20, oscuro);
        }
        else if (!muerto && intensidad > 0.4f)
        {
            int gotas = 1 + (int)(
                Math.Clamp(intensidad, 0, 1) * 3);

            for (int i = 0; i < gotas; i++)
            {
                Raylib.DrawCircle(
                    x + 25 + i * 8,
                    y - (superior ? 20 : 45) + i * 9,
                    3, Color.SkyBlue);
            }
        }
    }
}
