using Raylib_cs;
using System.Numerics;
using System;

internal static class Program
{
    static Color fondo = new Color(32, 32, 32, 255);
    static Color panel = new Color(42, 42, 42, 255);

    static Variables datos = Api.CargarVariables();
    static Variables valores = Copiar(datos);

    static Respuesta respuesta = new Respuesta();

    static Vector2 inicio = new Vector2(160, 180);
    static Vector2 posicion = inicio;
    static Vector2 direccion = new Vector2(1, 0);
    static Vector2 objetivo = inicio;
    static Vector2 lugarSombra;
    static Vector2 regreso;
    static Vector2 cactusCerca;

    static Vector2[] ruta =
    {
        new Vector2(160, 280),
        new Vector2(600, 260),
        new Vector2(850, 260),
        new Vector2(1200, 320),
        new Vector2(1350, 320),
        new Vector2(1720, 420)
    };

    static int punto = 0;
    static int choques = 0;
    static int choquesExtra = 0;

    static bool superior = false;
    static bool pausa = true;
    static bool muerto = false;
    static bool ganaste = false;
    static bool activo = false;
    static bool descanso = false;
    static bool tomoAgua = false;
    static bool cambios = false;
    static bool buscando = false;
    static bool regresando = false;
    static bool chocar = false;

    static float tiempo = 0;
    static float duracion = 0;
    static float distanciaTot = 0;
    static float consumo = 0;
    static float recuperar = 0;
    static float golpe = 0;
    static float espera = 0;

    static string mensaje = "Presiona Simular";

    public static void Main()
    {
        Raylib.InitWindow(1280, 800, "Supervivencia en el Desierto");
        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            Entrada();
            Actualizar();

            Raylib.BeginDrawing();
            Raylib.ClearBackground(fondo);

            Escenario.Dibujar(
                datos,
                respuesta,
                posicion,
                direccion,
                superior,
                muerto,
                descanso,
                tomoAgua,
                tiempo
            );

            Avisos();
            Interfaz();

            if (muerto || ganaste)
            {
                Final();
            }

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }

    static Variables Copiar(Variables v)
    {
        Variables copia = new Variables();

        copia.temperatura = v.temperatura;
        copia.humedad = v.humedad;
        copia.agua = v.agua;
        copia.sombra = v.sombra;
        copia.radiacion_solar = v.radiacion_solar;
        copia.energia = v.energia;
        copia.resistencia = v.resistencia;

        return copia;
    }

    static int Limite(int valor)
    {
        if (valor < 0)
        {
            valor = 0;
        }

        if (valor > 100)
        {
            valor = 100;
        }

        return valor;
    }

    static bool Clic(int x, int y, int w, int h)
    {
        Rectangle r = new Rectangle(x, y, w, h);
        Vector2 raton = Raylib.GetMousePosition();

        return Raylib.IsMouseButtonPressed(MouseButton.Left)
            && Raylib.CheckCollisionPointRec(raton, r);
    }

    static int Cambiar(int valor, int y)
    {
        int anterior = valor;

        if (Clic(1085, y, 35, 30))
        {
            valor -= 5;
        }

        if (Clic(1210, y, 35, 30))
        {
            valor += 5;
        }

        valor = Limite(valor);

        if (valor != anterior)
        {
            cambios = true;
            pausa = true;
            mensaje = "Presiona Simular";
        }

        return valor;
    }

    static void Entrada()
    {
        if (muerto || ganaste)
        {
            if (Clic(475, 500, 330, 45))
            {
                Reiniciar();
            }

            return;
        }

        if (Clic(30, 78, 115, 30))
        {
            superior = false;
            return;
        }

        if (Clic(155, 78, 115, 30))
        {
            superior = true;
            return;
        }

        datos.temperatura = Cambiar(datos.temperatura, 115);
        datos.humedad = Cambiar(datos.humedad, 155);
        datos.agua = Cambiar(datos.agua, 195);
        datos.sombra = Cambiar(datos.sombra, 235);
        datos.radiacion_solar = Cambiar(datos.radiacion_solar, 275);
        datos.energia = Cambiar(datos.energia, 315);
        datos.resistencia = Cambiar(datos.resistencia, 355);

        if (Clic(1085, 625, 35, 30))
        {
            if (choquesExtra > 0)
            {
                choquesExtra--;
                cambios = true;
                pausa = true;
                mensaje = "Presiona Simular";
            }
        }

        if (Clic(1210, 625, 35, 30))
        {
            choquesExtra++;
            cambios = true;
            pausa = true;
            mensaje = "Presiona Simular";
        }

        if (Clic(905, 670, 110, 40))
        {
            Simular();
            return;
        }

        if (Clic(1025, 670, 110, 40))
        {
            if (activo && !cambios)
            {
                pausa = !pausa;
            }
        }

        if (Clic(1145, 670, 110, 40))
        {
            Reiniciar();
        }
    }

    static void Simular()
    {
        if (!activo)
        {
            posicion = inicio;
            direccion = new Vector2(1, 0);
            objetivo = inicio;
            punto = 0;
        }

        pausa = false;

        if (!Calcular("En movimiento"))
        {
            return;
        }

        if (muerto)
        {
            return;
        }

        if (choquesExtra > 0 && !chocar)
        {
            if (!buscando && !regresando && !descanso)
            {
                regreso = posicion;
            }

            buscando = false;
            regresando = false;
            descanso = false;
            recuperar = 0;

            chocar = true;

            BuscarCactus();
        }

        if (buscando)
        {
            if (!Escenario.EnSombra(lugarSombra, datos.sombra))
            {
                buscando = false;
                regresando = true;
            }
        }

        if (descanso)
        {
            if (!Escenario.EnSombra(posicion, datos.sombra))
            {
                Continuar();
            }
        }
    }

    static bool Calcular(string texto)
    {
        try
        {
            Respuesta nueva = Api.Simular(datos);

            if (nueva.estado != "ok")
            {
                pausa = true;
                cambios = true;
                mensaje = "Error en la respuesta";
                return false;
            }

            respuesta = nueva;
            valores = Copiar(datos);

            cambios = false;
            activo = true;
            mensaje = texto;

            if (respuesta.resultado.supervivencia <= 0)
            {
                muerto = true;
                pausa = true;
                descanso = false;
                buscando = false;
                regresando = false;
                chocar = false;

                mensaje = "Moriste";
            }

            return true;
        }
        catch (Exception error)
        {
            pausa = true;
            cambios = true;
            mensaje = "Error al calcular";

            Console.WriteLine(error.Message);

            return false;
        }
    }

    static void Actualizar()
    {
        if (!activo || pausa || muerto || ganaste || cambios)
        {
            return;
        }

        float dt = Raylib.GetFrameTime();

        duracion += dt;

        if (golpe > 0)
        {
            golpe -= dt;
        }

        if (espera > 0)
        {
            espera -= dt;
        }

        if (descanso)
        {
            Recuperar(dt);
            return;
        }

        Vector2 anterior = posicion;

        float velocidad = respuesta.visual.velocidad * 45;

        if (velocidad < 0)
        {
            velocidad = 0;
        }

        MoverSim(velocidad, dt);

        Limites();

        float distancia = Vector2.Distance(anterior, posicion);

        if (distancia > 0.001f)
        {
            distanciaTot += distancia;
            tiempo += dt;
            consumo += dt;
        }

        ChoqueCactus();

        if (muerto || cambios)
        {
            return;
        }

        TomarAgua();

        if (muerto || cambios)
        {
            return;
        }

        Gastar();

        if (muerto || cambios)
        {
            return;
        }

        if (!chocar)
        {
            Ganar();
        }
    }

    static void BuscarCactus()
    {
        float menor = float.MaxValue;

        for (int i = 0; i < Escenario.plantas.Length; i++)
        {
            float distancia = Vector2.Distance(
                posicion,
                Escenario.plantas[i]
            );

            if (distancia < menor)
            {
                menor = distancia;
                cactusCerca = Escenario.plantas[i];
            }
        }
    }

    static void MoverSim(float velocidad, float dt)
    {
        if (chocar)
        {
            if (golpe > 0)
            {
                return;
            }

            if (choquesExtra > 0)
            {
                BuscarCactus();

                mensaje = "Acercandose al cactus";

                Mover(cactusCerca, velocidad, dt);

                return;
            }

            chocar = false;
            regresando = true;
            mensaje = "Regresando al recorrido";

            return;
        }

        if (buscando)
        {
            if (!Escenario.EnSombra(lugarSombra, valores.sombra))
            {
                buscando = false;
                regresando = true;
                return;
            }

            Mover(lugarSombra, velocidad, dt);

            if (Vector2.Distance(posicion, lugarSombra) <= 2)
            {
                buscando = false;

                if (Escenario.EnSombra(posicion, valores.sombra))
                {
                    Descansar();
                }
                else
                {
                    regresando = true;
                }
            }

            return;
        }

        if (regresando)
        {
            Mover(regreso, velocidad, dt);

            if (Vector2.Distance(posicion, regreso) <= 2)
            {
                regresando = false;
                mensaje = "En movimiento";
            }

            return;
        }

        if (valores.energia <= 30 &&
            valores.sombra > 0 &&
            espera <= 0)
        {
            espera = 2;

            if (BuscarSombra())
            {
                return;
            }
        }

        if (punto >= ruta.Length)
        {
            return;
        }

        objetivo = ruta[punto];

        if (Vector2.Distance(posicion, objetivo) < 2)
        {
            punto++;

            if (punto >= ruta.Length)
            {
                return;
            }

            objetivo = ruta[punto];
        }

        Mover(objetivo, velocidad, dt);
    }

    static bool BuscarSombra()
    {
        if (Escenario.EnSombra(posicion, valores.sombra) &&
            CaminoLibre(posicion, posicion))
        {
            regreso = posicion;
            Descansar();

            return true;
        }

        float menor = float.MaxValue;
        Vector2 mejor = posicion;

        for (int i = 0; i < Escenario.rocas.Length; i++)
        {
            Vector2 lugar = PuntoSombra(
                Escenario.rocas[i],
                Escenario.Escala(i)
            );

            float distancia = Vector2.Distance(posicion, lugar);

            if (LugarValido(lugar) && distancia < menor)
            {
                menor = distancia;
                mejor = lugar;
            }
        }

        for (int i = 0; i < Escenario.plantas.Length; i++)
        {
            Vector2 lugar = PuntoSombra(
                Escenario.plantas[i],
                Escenario.Escala(i)
            );

            float distancia = Vector2.Distance(posicion, lugar);

            if (LugarValido(lugar) && distancia < menor)
            {
                menor = distancia;
                mejor = lugar;
            }
        }

        if (menor == float.MaxValue)
        {
            return false;
        }

        regreso = posicion;
        lugarSombra = mejor;
        buscando = true;

        return true;
    }

    static Vector2 PuntoSombra(Vector2 objeto, float escala)
    {
        float sombra = valores.sombra;

        Vector2 centro = objeto + new Vector2(
            -sombra * 0.35f * escala,
            -sombra * 0.20f * escala
        );

        float radio = sombra * 0.9f * escala;

        Vector2 mejor = new Vector2(-1, -1);

        float menor = float.MaxValue;

        for (int i = 0; i < 9; i++)
        {
            Vector2 lugar = centro;

            if (i > 0)
            {
                lugar = centro + Mov.Rotar(
                    new Vector2(radio * 0.8f, 0),
                    (i - 1) * 45
                );
            }

            if (LugarValido(lugar))
            {
                float distancia = Vector2.Distance(posicion, lugar);

                if (distancia < menor)
                {
                    menor = distancia;
                    mejor = lugar;
                }
            }
        }

        return mejor;
    }

    static bool LugarValido(Vector2 lugar)
    {
        if (lugar.X < 40 || lugar.X > 1800 ||
            lugar.Y < 40 || lugar.Y > 550)
        {
            return false;
        }

        if (!Escenario.EnSombra(lugar, valores.sombra))
        {
            return false;
        }

        return CaminoLibre(posicion, lugar);
    }

    static bool CaminoLibre(Vector2 a, Vector2 b)
    {
        Vector2 d = b - a;

        float distancia = d.Length();

        int pasos = (int)(distancia / 10) + 1;

        for (int i = 0; i <= pasos; i++)
        {
            float parte = (float)i / pasos;

            Vector2 p = a + d * parte;

            for (int j = 0; j < Escenario.plantas.Length; j++)
            {
                float radio = 35 * Escenario.Escala(j) + 15;

                if (Vector2.Distance(p, Escenario.plantas[j]) < radio)
                {
                    return false;
                }
            }
        }

        return true;
    }

    static void Mover(Vector2 destino, float velocidad, float dt)
    {
        Vector2 d = destino - posicion;

        if (d.Length() <= 0.001f)
        {
            return;
        }

        direccion = d / d.Length();

        posicion = Mov.MoverHacia(
            posicion,
            destino,
            velocidad,
            dt
        );
    }

    static void Limites()
    {
        if (posicion.X < 40)
        {
            posicion.X = 40;
        }

        if (posicion.X > 1800)
        {
            posicion.X = 1800;
        }

        if (posicion.Y < 40)
        {
            posicion.Y = 40;
        }

        if (posicion.Y > 550)
        {
            posicion.Y = 550;
        }
    }

    static void Gastar()
    {
        if (consumo < 4)
        {
            return;
        }

        consumo = 0;

        datos = Copiar(valores);

        datos.agua = Limite(datos.agua - 1);
        datos.energia = Limite(datos.energia - 2);

        Calcular("En movimiento");
    }

    static void ChoqueCactus()
    {
        if (golpe > 0)
        {
            return;
        }

        for (int i = 0; i < Escenario.plantas.Length; i++)
        {
            Vector2 cactus = Escenario.plantas[i];

            float radio = 35 * Escenario.Escala(i) + 12;

            if (Vector2.Distance(posicion, cactus) < radio)
            {
                choques++;

                if (chocar && choquesExtra > 0)
                {
                    choquesExtra--;
                }

                datos = Copiar(valores);

                datos.resistencia = Limite(datos.resistencia - 10);
                datos.energia = Limite(datos.energia - 5);

                Vector2 d = posicion - cactus;

                if (d.Length() > 0)
                {
                    d = d / d.Length();
                }
                else
                {
                    d = -direccion;
                }

                posicion = cactus + d * (radio + 18);

                Limites();

                if (buscando)
                {
                    buscando = false;
                    regresando = true;
                }

                golpe = 2;

                Calcular("Cactus: -10 resistencia, -5 energia");

                return;
            }
        }
    }

    static void TomarAgua()
    {
        if (tomoAgua || valores.agua <= 0)
        {
            return;
        }

        if (Vector2.Distance(posicion, Escenario.agua) <= 50)
        {
            tomoAgua = true;

            datos = Copiar(valores);

            datos.agua = Limite(datos.agua + 20);

            Calcular("Agua +20");
        }
    }

    static void Descansar()
    {
        descanso = true;
        pausa = false;
        recuperar = 0;
        objetivo = posicion;

        mensaje = "Descansando";
    }

    static void Continuar()
    {
        descanso = false;
        recuperar = 0;
        objetivo = posicion;

        regresando = Vector2.Distance(posicion, regreso) > 2;

        espera = 5;

        mensaje = "En movimiento";
    }

    static void Recuperar(float dt)
    {
        bool sombra = Escenario.EnSombra(posicion, valores.sombra);

        if (!sombra)
        {
            Continuar();
            return;
        }

        if (valores.energia >= 60)
        {
            Continuar();
            return;
        }

        recuperar += dt;

        if (recuperar < 2)
        {
            return;
        }

        recuperar = 0;

        datos = Copiar(valores);

        datos.energia = Limite(datos.energia + 6);

        Calcular("Descansando");
    }

    static void Ganar()
    {
        float distancia = Vector2.Distance(
            posicion,
            Escenario.refugio
        );

        if (distancia <= 40 &&
            respuesta.resultado.supervivencia > 0)
        {
            ganaste = true;
            pausa = true;
            descanso = false;
            buscando = false;
            regresando = false;
            chocar = false;

            mensaje = "Llegaste al refugio";
        }
    }

    static void Reiniciar()
    {
        datos = Api.CargarVariables();
        valores = Copiar(datos);

        respuesta = new Respuesta();

        posicion = inicio;
        direccion = new Vector2(1, 0);
        objetivo = inicio;

        lugarSombra = inicio;
        regreso = inicio;
        cactusCerca = inicio;

        punto = 0;
        choques = 0;
        choquesExtra = 0;

        tiempo = 0;
        duracion = 0;
        distanciaTot = 0;
        consumo = 0;
        recuperar = 0;
        golpe = 0;
        espera = 0;

        pausa = true;
        muerto = false;
        ganaste = false;
        activo = false;
        descanso = false;
        tomoAgua = false;
        cambios = false;
        buscando = false;
        regresando = false;
        chocar = false;

        mensaje = "Presiona Simular";
    }

    static void Avisos()
    {
        Vector2 p = Escenario.Pantalla(
            posicion,
            Escenario.Camara(posicion),
            superior
        );

        Raylib.BeginScissorMode(15, 65, 860, 665);

        if (golpe > 1.3f)
        {
            Raylib.DrawText(
                "!",
                (int)p.X + 25,
                (int)p.Y - 85,
                30,
                Color.Red
            );
        }

        if (chocar && golpe > 0)
        {
            Raylib.DrawText(
                "-10 resistencia",
                (int)p.X - 65,
                (int)p.Y - 110,
                17,
                Color.Red
            );

            Raylib.DrawText(
                "-5 energia",
                (int)p.X - 45,
                (int)p.Y - 90,
                17,
                Color.Red
            );
        }

        if (activo && !muerto &&
            Escenario.EnSombra(posicion, valores.sombra))
        {
            Raylib.DrawText(
                "Bajo sombra",
                (int)p.X - 45,
                (int)p.Y + 45,
                15,
                Color.DarkGreen
            );
        }

        Raylib.EndScissorMode();
    }

    static void Boton(
        string texto,
        int x,
        int y,
        int w,
        int h,
        Color color)
    {
        Raylib.DrawRectangle(x, y, w, h, color);

        Raylib.DrawRectangleLines(x, y, w, h, Color.Gray);

        int tam = 17;

        int ancho = Raylib.MeasureText(texto, tam);

        Raylib.DrawText(
            texto,
            x + (w - ancho) / 2,
            y + (h - tam) / 2,
            tam,
            Color.White
        );
    }

    static void Valor(string nombre, int valor, int y)
    {
        Raylib.DrawText(
            nombre,
            905,
            y + 6,
            18,
            Color.White
        );

        Boton("-", 1085, y, 35, 30, Color.DarkGray);

        Raylib.DrawText(
            valor.ToString(),
            1150,
            y + 6,
            18,
            Color.White
        );

        Boton("+", 1210, y, 35, 30, Color.DarkGray);
    }

    static string Cronometro()
    {
        int segundos = (int)duracion;

        int min = segundos / 60;
        int seg = segundos % 60;

        return $"{min:00}:{seg:00}";
    }

    static void Interfaz()
    {
        Raylib.DrawText(
            "Supervivencia en el Desierto",
            20,
            20,
            28,
            Color.White
        );

        Raylib.DrawText(
            "Simulacion",
            925, 25, 22,
            Color.White
        );

        Raylib.DrawText(
            Cronometro(),
            1160, 25, 22,
            Color.White
        );

        Raylib.DrawRectangleLines(
            15, 65, 860, 665,
            Color.Gray
        );

        Color lateral = Color.DarkGreen;
        Color arriba = Color.DarkGray;

        if (superior)
        {
            lateral = Color.DarkGray;
            arriba = Color.DarkGreen;
        }

        Boton(
            "Lateral",
            30, 78, 115, 30,
            lateral
        );

        Boton(
            "Superior",
            155, 78, 115, 30,
            arriba
        );

        Raylib.DrawRectangle(
            890, 65, 375, 665,
            panel
        );

        Raylib.DrawRectangleLines(
            890, 65, 375, 665,
            Color.Gray
        );

        Raylib.DrawText(
            "Condiciones",
            905, 80, 24,
            Color.White
        );

        Valor("Temperatura", datos.temperatura, 115);
        Valor("Humedad", datos.humedad, 155);
        Valor("Agua", datos.agua, 195);
        Valor("Sombra", datos.sombra, 235);
        Valor("Radiacion solar", datos.radiacion_solar, 275);
        Valor("Energia", datos.energia, 315);
        Valor("Resistencia", datos.resistencia, 355);

        Raylib.DrawLine(
            905, 405, 1250, 405,
            Color.Gray
        );

        Raylib.DrawText(
            "Resultados",
            905, 420, 24,
            Color.White
        );

        if (activo && !cambios)
        {
            Raylib.DrawText(
                $"Estres: {respuesta.resultado.estres:0.##}",
                905, 460, 20,
                Color.White
            );

            Raylib.DrawText(
                $"Supervivencia: {respuesta.resultado.supervivencia:0.##}",
                905, 495, 20,
                Color.White
            );

            Raylib.DrawText(
                $"Actividad: {respuesta.resultado.actividad:0.##}",
                905, 530, 20,
                Color.White
            );
        }
        else
        {
            Raylib.DrawText(
                "Estres: --",
                905, 460, 20,
                Color.White
            );

            Raylib.DrawText(
                "Supervivencia: --",
                905, 495, 20,
                Color.White
            );

            Raylib.DrawText(
                "Actividad: --",
                905, 530, 20,
                Color.White
            );
        }

        Estado();

        Valor("Choques cactus", choquesExtra, 625);

        Boton(
            "Simular",
            905, 670, 110, 40,
            Color.DarkGreen
        );

        if (pausa)
        {
            Boton(
                "Continuar",
                1025, 670, 110, 40,
                Color.DarkGray
            );
        }
        else
        {
            Boton(
                "Pausar",
                1025, 670, 110, 40,
                Color.DarkGray
            );
        }

        Boton(
            "Reiniciar",
            1145, 670, 110, 40,
            Color.DarkGray
        );

        Raylib.DrawText(
            mensaje,
            20, 743, 18,
            Color.White
        );

        Avance();
    }

    static void Estado()
    {
        string estres = "--";
        string estado = "Sin simular";

        Color color = Color.Gray;

        if (activo && !cambios)
        {
            color = Escenario.ColorEstres(respuesta.visual.color);

            if (respuesta.visual.color == "verde")
            {
                estres = "bajo";
            }

            if (respuesta.visual.color == "amarillo")
            {
                estres = "moderado";
            }

            if (respuesta.visual.color == "rojo")
            {
                estres = "alto";
            }

            estado = "en movimiento";

            if (respuesta.visual.velocidad <= 0)
            {
                estado = "detenido";
            }
        }

        if (chocar && golpe > 0)
        {
            estado = "colision";
        }

        if (descanso)
        {
            estado = "descansando";
        }

        if (pausa && activo)
        {
            estado = "en pausa";
        }

        if (cambios)
        {
            estado = "valores modificados";
        }

        if (muerto)
        {
            estado = "muerto";
            color = Color.Gray;
        }

        if (ganaste)
        {
            estado = "ganaste";
        }

        Raylib.DrawRectangle(
            905, 565, 345, 55,
            color
        );

        Raylib.DrawText(
            "Estres: " + estres,
            920, 573, 18,
            Color.Black
        );

        Raylib.DrawText(
            "Estado: " + estado,
            920, 596, 18,
            Color.Black
        );
    }

    static void Avance()
    {
        float total = Vector2.Distance(
            inicio,
            Escenario.refugio
        );

        float falta = Vector2.Distance(
            posicion,
            Escenario.refugio
        );

        float progreso = 0;

        if (total > 0)
        {
            progreso = 1 - falta / total;
        }

        if (progreso < 0)
        {
            progreso = 0;
        }

        if (progreso > 1)
        {
            progreso = 1;
        }

        if (ganaste)
        {
            progreso = 1;
        }

        Raylib.DrawText(
            "Avance al refugio",
            690, 738, 16,
            Color.White
        );

        Raylib.DrawRectangle(
            690, 760, 430, 16,
            Color.DarkGray
        );

        Raylib.DrawRectangle(
            690, 760,
            (int)(430 * progreso),
            16,
            Escenario.ColorEstres("verde")
        );

        Raylib.DrawRectangleLines(
            690, 760, 430, 16,
            Color.Gray
        );

        Raylib.DrawText(
            $"{progreso * 100:0}%",
            1140, 758, 18,
            Color.White
        );
    }

    static void Centrar(
        string texto,
        int y,
        int tam,
        Color color)
    {
        int ancho = Raylib.MeasureText(texto, tam);

        Raylib.DrawText(
            texto,
            (1280 - ancho) / 2,
            y,
            tam,
            color
        );
    }

    static void Final()
    {
        Raylib.DrawRectangle(
            0, 0, 1280, 800,
            new Color(0, 0, 0, 180)
        );

        Raylib.DrawRectangle(
            385, 195, 510, 390,
            panel
        );

        Raylib.DrawRectangleLines(
            385, 195, 510, 390,
            Color.Gray
        );

        Color color;

        string titulo;
        string texto;

        if (ganaste)
        {
            color = Escenario.ColorEstres("verde");
            titulo = "GANASTE";
            texto = "Llegaste al refugio";
        }
        else
        {
            color = Escenario.ColorEstres("rojo");
            titulo = "PERDISTE";
            texto = "Moriste";
        }

        Raylib.DrawRectangle(
            385, 195, 510, 8,
            color
        );

        Centrar(titulo, 230, 32, color);

        Centrar(texto, 280, 20, Color.White);

        Raylib.DrawLine(
            415, 320, 865, 320,
            Color.Gray
        );

        Centrar(
            $"Supervivencia final: {respuesta.resultado.supervivencia:0}%",
            340, 22,
            Color.White
        );

        Centrar(
            "Tiempo: " + Cronometro(),
            380, 20,
            Color.White
        );

        Centrar(
            $"Distancia: {distanciaTot:0} unidades",
            415, 18,
            Color.White
        );

        Centrar(
            $"Choques con cactus: {choques}",
            450, 18,
            Color.White
        );

        Boton(
            "Simular otra vez",
            475, 500, 330, 45,
            Color.DarkGray
        );
    }
}