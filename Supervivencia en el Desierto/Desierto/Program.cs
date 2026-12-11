using Raylib_cs;
using System.Numerics;

internal static class Program
{
    static Color fondo = new Color(32, 32, 32, 255);
    static Color panel = new Color(42, 42, 42, 255);

    static Variables datos = new Variables();
    static Variables aplicados = new Variables();
    static Variables pendientes = new Variables();

    static Respuesta respuesta = new Respuesta();

    static Vector2 inicio = new Vector2(160, 180);
    static Vector2 posicion = inicio;
    static Vector2 direccion = new Vector2(1, 0);
    static Vector2 objetivo = inicio;

    static Vector2 destinoSombra;
    static Vector2 puntoRegreso;

    static Vector2[] ruta =
    {
        new Vector2(160, 280),
        new Vector2(600, 260),
        new Vector2(850, 260),
        new Vector2(1200, 320),
        new Vector2(1350, 320),
        new Vector2(1720, 420)
    };

    static int puntoRuta = 0;
    static int choques = 0;

    static bool juego = false;
    static bool superior = false;
    static bool pausa = true;
    static bool muerto = false;
    static bool victoria = false;
    static bool activo = false;
    static bool descanso = false;
    static bool aguaConsumida = false;
    static bool cambios = false;
    static bool buscandoSombra = false;
    static bool regresando = false;

    static float tiempo = 0;
    static float duracion = 0;
    static float distanciaTotal = 0;
    static float consumo = 0;
    static float recuperacion = 0;
    static float golpe = 0;
    static float esperaBusqueda = 0;

    static string mensaje = "Presiona Simular";

    static Task<Respuesta>? consulta;

    [STAThread]
    public static void Main()
    {
        Raylib.InitWindow(
            1280, 800, "Supervivencia en el Desierto");

        Raylib.SetTargetFPS(60);

        while (!Raylib.WindowShouldClose())
        {
            Entrada();
            RevisarRespuesta();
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
                aguaConsumida,
                tiempo);

            DibujarEventos();
            Interfaz();

            if (muerto || victoria)
                DibujarFinal();

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }

    static Variables Copiar(Variables v)
    {
        return new Variables
        {
            temperatura = v.temperatura,
            humedad = v.humedad,
            agua = v.agua,
            sombra = v.sombra,
            radiacion_solar = v.radiacion_solar,
            energia = v.energia,
            resistencia = v.resistencia
        };
    }

    static bool Clic(int x, int y, int w, int h)
    {
        Rectangle r = new Rectangle(x, y, w, h);

        return Raylib.IsMouseButtonPressed(MouseButton.Left)
            && Raylib.CheckCollisionPointRec(
                Raylib.GetMousePosition(), r);
    }

    static int Cambiar(int valor, int y)
    {
        int anterior = valor;

        if (Clic(1085, y, 35, 30))
            valor -= 5;

        if (Clic(1210, y, 35, 30))
            valor += 5;

        valor = Math.Clamp(valor, 0, 100);

        if (valor != anterior)
        {
            cambios = true;
            pausa = true;
            mensaje = "Presiona Simular para aplicar cambios";
        }

        return valor;
    }

    static void Entrada()
    {
        if (consulta != null)
            return;

        if (muerto || victoria)
        {
            if (Clic(475, 500, 330, 45))
                Reiniciar();

            return;
        }

        if (Clic(720, 15, 155, 35))
        {
            if (juego)
            {
                juego = false;
                Reiniciar();
            }

            return;
        }

        if (Clic(885, 15, 175, 35))
        {
            if (!juego)
            {
                juego = true;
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

        datos.temperatura =
            Cambiar(datos.temperatura, 115);

        datos.humedad =
            Cambiar(datos.humedad, 155);

        datos.agua =
            Cambiar(datos.agua, 195);

        datos.sombra =
            Cambiar(datos.sombra, 235);

        datos.radiacion_solar =
            Cambiar(datos.radiacion_solar, 275);

        datos.energia =
            Cambiar(datos.energia, 315);

        datos.resistencia =
            Cambiar(datos.resistencia, 355);

        if (Clic(905, 670, 110, 40))
        {
            Simular();
            return;
        }

        if (Clic(1025, 670, 110, 40))
        {
            if (activo && !cambios)
                pausa = !pausa;
        }

        if (Clic(1145, 670, 110, 40))
        {
            Reiniciar();
            return;
        }

        if (!activo || cambios || !juego)
            return;

        if (Raylib.IsKeyPressed(KeyboardKey.R)
            || Clic(905, 625, 345, 32))
        {
            if (descanso)
                TerminarDescanso();
            else
                IniciarDescanso();
        }

        if (superior && Clic(15, 115, 860, 615))
        {
            Vector2 raton = Raylib.GetMousePosition();

            objetivo = new Vector2(
                raton.X - 15 + Escenario.Camara(posicion),
                690 - raton.Y);

            objetivo.X =
                Math.Clamp(objetivo.X, 40, 1800);

            objetivo.Y =
                Math.Clamp(objetivo.Y, 40, 550);

            descanso = false;
            pausa = false;
        }
    }

    static void Simular()
    {
        if (!activo)
        {
            posicion = inicio;
            direccion = new Vector2(1, 0);
            objetivo = inicio;
            puntoRuta = 0;
        }

        pausa = false;

        if (!juego && buscandoSombra &&
            !Escenario.EnSombra(destinoSombra, datos.sombra))
        {
            buscandoSombra = false;
            regresando = true;
        }

        if (!juego && descanso &&
            !Escenario.EnSombra(posicion, datos.sombra))
        {
            TerminarDescanso();
        }

        Solicitar("Calculando resultados");
    }

    static void Solicitar(string texto)
    {
        mensaje = texto;

        pendientes = Copiar(datos);

        consulta = Api.Simular(Copiar(pendientes));
    }

    static void RevisarRespuesta()
    {
        if (consulta == null || !consulta.IsCompleted)
            return;

        try
        {
            Respuesta nueva =
                consulta.GetAwaiter().GetResult();

            if (nueva.estado != "ok")
                throw new Exception("Respuesta incorrecta");

            respuesta = nueva;
            aplicados = Copiar(pendientes);

            cambios = false;
            activo = true;

            muerto =
                respuesta.resultado.supervivencia <= 0;

            if (muerto)
            {
                pausa = true;
                descanso = false;
                buscandoSombra = false;
                regresando = false;

                mensaje = "Supervivencia agotada";
            }
            else if (mensaje == "Calculando resultados")
            {
                mensaje = juego
                    ? "En curso"
                    : "Simulacion activa";
            }
        }
        catch (Exception ex)
        {
            pausa = true;
            cambios = true;

            mensaje = "Error al calcular resultados";

            Console.WriteLine(ex.Message);
        }

        consulta = null;
    }

    static void Actualizar()
    {
        if (!activo || pausa || muerto || victoria
            || consulta != null || cambios)
            return;

        float dt = Raylib.GetFrameTime();

        duracion += dt;

        if (golpe > 0)
            golpe -= dt;

        if (esperaBusqueda > 0)
            esperaBusqueda -= dt;

        if (descanso)
        {
            Recuperar(dt);
            return;
        }

        Vector2 anterior = posicion;

        float rapidez =
            MathF.Max(0, respuesta.visual.velocidad) * 45;

        if (juego)
            MovimientoManual(rapidez, dt);
        else
            MovimientoAutomatico(rapidez, dt);

        LimitarPosicion();

        float distancia =
            Vector2.Distance(anterior, posicion);

        if (distancia > 0.001f)
        {
            distanciaTotal += distancia;
            tiempo += dt;
            consumo += dt;
        }

        RevisarCactus();

        if (consulta != null)
            return;

        RevisarAgua();

        if (consulta != null)
            return;

        ConsumirRecursos();

        if (consulta != null)
            return;

        RevisarRefugio();
    }

    static void MovimientoAutomatico(
        float rapidez, float dt)
    {
        if (buscandoSombra)
        {
            if (!Escenario.EnSombra(
                destinoSombra, aplicados.sombra))
            {
                buscandoSombra = false;
                regresando = true;
                return;
            }

            Mover(destinoSombra, rapidez, dt);

            if (Vector2.Distance(
                posicion, destinoSombra) <= 2)
            {
                buscandoSombra = false;

                if (Escenario.EnSombra(
                    posicion, aplicados.sombra))
                {
                    IniciarDescanso();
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
            Mover(puntoRegreso, rapidez, dt);

            if (Vector2.Distance(
                posicion, puntoRegreso) <= 2)
            {
                regresando = false;
            }

            return;
        }

        if (aplicados.energia <= 30 &&
            aplicados.sombra > 0 &&
            esperaBusqueda <= 0)
        {
            esperaBusqueda = 2;

            if (BuscarSombra())
                return;
        }

        if (puntoRuta >= ruta.Length)
            return;

        objetivo = ruta[puntoRuta];

        if (Vector2.Distance(posicion, objetivo) < 2)
        {
            puntoRuta++;

            if (puntoRuta >= ruta.Length)
                return;

            objetivo = ruta[puntoRuta];
        }

        Mover(objetivo, rapidez, dt);
    }

    static bool BuscarSombra()
    {
        if (Escenario.EnSombra(
            posicion, aplicados.sombra)
            && CaminoLibre(posicion, posicion))
        {
            puntoRegreso = posicion;

            IniciarDescanso();

            return true;
        }

        float menor = float.MaxValue;

        Vector2 mejor = posicion;

        bool encontrada = false;

        for (int i = 0; i < Escenario.rocas.Length; i++)
        {
            Vector2 roca = Escenario.rocas[i];

            RevisarSombra(
                roca,
                Escenario.Escala(i),
                ref menor,
                ref mejor,
                ref encontrada);
        }

        for (int i = 0; i < Escenario.plantas.Length; i++)
        {
            Vector2 planta = Escenario.plantas[i];

            RevisarSombra(
                planta,
                Escenario.Escala(i),
                ref menor,
                ref mejor,
                ref encontrada);
        }

        if (!encontrada)
            return false;

        puntoRegreso = posicion;

        destinoSombra = mejor;

        buscandoSombra = true;

        return true;
    }

    static void RevisarSombra(
        Vector2 objeto,
        float escala,
        ref float menor,
        ref Vector2 mejor,
        ref bool encontrada)
    {
        float sombra = aplicados.sombra;

        Vector2 centro = objeto + new Vector2(
            -sombra * 0.35f * escala,
            -sombra * 0.20f * escala);

        float radio = sombra * 0.9f * escala;

        for (int i = 0; i < 9; i++)
        {
            Vector2 candidato = centro;

            if (i > 0)
            {
                Vector2 desplazamiento =
                    Matematicas.Rotar(
                        new Vector2(radio * 0.8f, 0),
                        (i - 1) * 45);

                candidato += desplazamiento;
            }

            if (candidato.X < 40 || candidato.X > 1800
                || candidato.Y < 40 || candidato.Y > 550)
                continue;

            if (!Escenario.EnSombra(
                candidato, aplicados.sombra))
                continue;

            if (!CaminoLibre(posicion, candidato))
                continue;

            float distancia =
                Vector2.Distance(posicion, candidato);

            if (distancia < menor)
            {
                menor = distancia;
                mejor = candidato;
                encontrada = true;
            }
        }
    }

    static bool CaminoLibre(Vector2 a, Vector2 b)
    {
        Vector2 d = b - a;

        float longitud = d.LengthSquared();

        for (int i = 0; i < Escenario.plantas.Length; i++)
        {
            Vector2 planta = Escenario.plantas[i];

            float t = 0;

            if (longitud > 0.001f)
            {
                t = Vector2.Dot(planta - a, d) / longitud;

                t = Math.Clamp(t, 0, 1);
            }

            Vector2 cercano = a + d * t;

            float radio =
                35 * Escenario.Escala(i) + 15;

            if (Vector2.Distance(cercano, planta) < radio)
                return false;
        }

        return true;
    }

    static void MovimientoManual(
        float rapidez, float dt)
    {
        Vector2 movimiento = Vector2.Zero;

        if (Raylib.IsKeyDown(KeyboardKey.Right))
            movimiento.X += 1;

        if (Raylib.IsKeyDown(KeyboardKey.Left))
            movimiento.X -= 1;

        if (Raylib.IsKeyDown(KeyboardKey.Up))
            movimiento.Y += 1;

        if (Raylib.IsKeyDown(KeyboardKey.Down))
            movimiento.Y -= 1;

        if (movimiento.Length() > 0)
        {
            direccion =
                movimiento / movimiento.Length();

            posicion += direccion * rapidez * dt;

            objetivo = posicion;
        }
        else
        {
            Mover(objetivo, rapidez, dt);
        }
    }

    static void Mover(
        Vector2 destino, float rapidez, float dt)
    {
        Vector2 d = destino - posicion;

        if (d.Length() <= 0.001f)
            return;

        direccion = d / d.Length();

        posicion = Matematicas.MoverHacia(
            posicion, destino, rapidez, dt);
    }

    static void LimitarPosicion()
    {
        posicion.X =
            Math.Clamp(posicion.X, 40, 1800);

        posicion.Y =
            Math.Clamp(posicion.Y, 40, 550);
    }

    static void ConsumirRecursos()
    {
        if (consumo < 4)
            return;

        consumo = 0;

        datos = Copiar(aplicados);

        datos.agua =
            Math.Clamp(datos.agua - 1, 0, 100);

        datos.energia =
            Math.Clamp(datos.energia - 2, 0, 100);

        Solicitar("Simulacion activa");
    }

    static void RevisarCactus()
    {
        if (golpe > 0)
            return;

        for (int i = 0; i < Escenario.plantas.Length; i++)
        {
            Vector2 cactus = Escenario.plantas[i];

            float radio =
                35 * Escenario.Escala(i) + 12;

            if (Vector2.Distance(posicion, cactus) < radio)
            {
                choques++;

                datos = Copiar(aplicados);

                datos.resistencia = Math.Clamp(
                    datos.resistencia - 10, 0, 100);

                datos.energia = Math.Clamp(
                    datos.energia - 5, 0, 100);

                Vector2 retroceso = posicion - cactus;

                if (retroceso.Length() > 0)
                    retroceso /= retroceso.Length();
                else
                    retroceso = -direccion;

                posicion =
                    cactus + retroceso * (radio + 18);

                LimitarPosicion();

                if (juego)
                    objetivo = posicion;

                if (buscandoSombra)
                {
                    buscandoSombra = false;
                    regresando = true;
                }

                golpe = 2;

                Solicitar(
                    "Cactus: -10 resistencia, -5 energia");

                return;
            }
        }
    }

    static void RevisarAgua()
    {
        if (aguaConsumida || aplicados.agua <= 0)
            return;

        if (Vector2.Distance(
            posicion, Escenario.agua) <= 50)
        {
            aguaConsumida = true;

            datos = Copiar(aplicados);

            datos.agua =
                Math.Clamp(datos.agua + 20, 0, 100);

            Solicitar("Agua recuperada: +20");
        }
    }

    static void IniciarDescanso()
    {
        descanso = true;
        pausa = false;

        recuperacion = 0;

        objetivo = posicion;

        mensaje = "Descansando";
    }

    static void TerminarDescanso()
    {
        descanso = false;

        recuperacion = 0;

        objetivo = posicion;

        if (!juego)
        {
            regresando =
                Vector2.Distance(
                    posicion, puntoRegreso) > 2;

            esperaBusqueda = 5;
        }

        mensaje = "En curso";
    }

    static void Recuperar(float dt)
    {
        bool sombra = Escenario.EnSombra(
            posicion, aplicados.sombra);

        if (!juego && !sombra)
        {
            TerminarDescanso();
            return;
        }

        int limite = juego ? 100 : 60;

        if (aplicados.energia >= limite)
        {
            TerminarDescanso();
            return;
        }

        recuperacion += dt;

        if (recuperacion < 2)
            return;

        recuperacion = 0;

        datos = Copiar(aplicados);

        int energiaAnterior = datos.energia;

        datos.energia = Math.Clamp(
            datos.energia + (sombra ? 6 : 4),
            0, 100);

        if (datos.energia != energiaAnterior)
            Solicitar("Descansando");
    }

    static void RevisarRefugio()
    {
        if (Vector2.Distance(
            posicion, Escenario.refugio) <= 40
            && respuesta.resultado.supervivencia > 0)
        {
            victoria = true;
            pausa = true;
            descanso = false;
            buscandoSombra = false;
            regresando = false;

            mensaje = "Refugio alcanzado";
        }
    }

    static void Reiniciar()
    {
        datos = new Variables();
        aplicados = new Variables();
        pendientes = new Variables();

        respuesta = new Respuesta();

        posicion = inicio;
        direccion = new Vector2(1, 0);
        objetivo = inicio;

        destinoSombra = inicio;
        puntoRegreso = inicio;

        puntoRuta = 0;
        choques = 0;

        tiempo = 0;
        duracion = 0;
        distanciaTotal = 0;
        consumo = 0;
        recuperacion = 0;
        golpe = 0;
        esperaBusqueda = 0;

        pausa = true;
        muerto = false;
        victoria = false;
        activo = false;
        descanso = false;
        aguaConsumida = false;
        cambios = false;
        buscandoSombra = false;
        regresando = false;

        mensaje = "Presiona Simular";
    }

    static void DibujarEventos()
    {
        Vector2 p = Escenario.Pantalla(
            posicion,
            Escenario.Camara(posicion),
            superior);

        Raylib.BeginScissorMode(15, 65, 860, 665);

        if (golpe > 1.3f)
        {
            Raylib.DrawText(
                "!",
                (int)p.X + 25,
                (int)p.Y - 85,
                30, Color.Red);
        }

        if (activo && !muerto &&
            Escenario.EnSombra(posicion, aplicados.sombra))
        {
            Raylib.DrawText(
                "Bajo sombra",
                (int)p.X - 45,
                (int)p.Y + 45,
                15, Color.DarkGreen);
        }

        Raylib.EndScissorMode();
    }

    static void Boton(
        string texto, int x, int y,
        int w, int h, Color color)
    {
        Raylib.DrawRectangle(x, y, w, h, color);

        Raylib.DrawRectangleLines(
            x, y, w, h, Color.Gray);

        int tamano = 17;

        int medida =
            Raylib.MeasureText(texto, tamano);

        Raylib.DrawText(
            texto,
            x + (w - medida) / 2,
            y + (h - tamano) / 2,
            tamano, Color.White);
    }

    static void Valor(
        string nombre, int valor, int y)
    {
        Raylib.DrawText(
            nombre, 905, y + 6, 18, Color.White);

        Boton("-", 1085, y, 35, 30, Color.DarkGray);

        Raylib.DrawText(
            valor.ToString(),
            1150, y + 6, 18, Color.White);

        Boton("+", 1210, y, 35, 30, Color.DarkGray);
    }

    static string FormatoTiempo()
    {
        int segundos = (int)duracion;

        return $"{segundos / 60:00}:{segundos % 60:00}";
    }

    static void Interfaz()
    {
        Raylib.DrawText(
            "Supervivencia en el Desierto",
            20, 20, 28, Color.White);

        Boton("Simulador", 720, 15, 155, 35,
            juego ? Color.DarkGray : Color.DarkGreen);

        Boton("Supervivencia", 885, 15, 175, 35,
            juego ? Color.DarkGreen : Color.DarkGray);

        Raylib.DrawText(
            FormatoTiempo(), 1160, 25, 22, Color.White);

        Raylib.DrawRectangleLines(
            15, 65, 860, 665, Color.Gray);

        Boton("Lateral", 30, 78, 115, 30,
            superior ? Color.DarkGray : Color.DarkGreen);

        Boton("Superior", 155, 78, 115, 30,
            superior ? Color.DarkGreen : Color.DarkGray);

        Raylib.DrawRectangle(
            890, 65, 375, 665, panel);

        Raylib.DrawRectangleLines(
            890, 65, 375, 665, Color.Gray);

        Raylib.DrawText(
            "Condiciones", 905, 80, 24, Color.White);

        Valor("Temperatura", datos.temperatura, 115);
        Valor("Humedad", datos.humedad, 155);
        Valor("Agua", datos.agua, 195);
        Valor("Sombra", datos.sombra, 235);
        Valor("Radiacion solar", datos.radiacion_solar, 275);
        Valor("Energia", datos.energia, 315);
        Valor("Resistencia", datos.resistencia, 355);

        Raylib.DrawLine(
            905, 405, 1250, 405, Color.Gray);

        Raylib.DrawText(
            "Resultados", 905, 420, 24, Color.White);

        if (activo && !cambios)
        {
            Raylib.DrawText(
                $"Estres: {respuesta.resultado.estres:0.##}",
                905, 460, 20, Color.White);

            Raylib.DrawText(
                $"Supervivencia: {respuesta.resultado.supervivencia:0.##}",
                905, 495, 20, Color.White);

            Raylib.DrawText(
                $"Actividad: {respuesta.resultado.actividad:0.##}",
                905, 530, 20, Color.White);
        }
        else
        {
            Raylib.DrawText(
                "Estres: --", 905, 460, 20, Color.White);

            Raylib.DrawText(
                "Supervivencia: --",
                905, 495, 20, Color.White);

            Raylib.DrawText(
                "Actividad: --",
                905, 530, 20, Color.White);
        }

        DibujarEstado();

        if (juego)
        {
            Boton(
                descanso ? "Terminar descanso" : "Descansar (R)",
                905, 625, 345, 32,
                descanso ? Color.DarkGreen : Color.DarkGray);
        }

        Boton("Simular",
            905, 670, 110, 40, Color.DarkGreen);

        Boton(pausa ? "Continuar" : "Pausar",
            1025, 670, 110, 40, Color.DarkGray);

        Boton("Reiniciar",
            1145, 670, 110, 40, Color.DarkGray);

        Raylib.DrawText(
            mensaje, 20, 743, 18, Color.White);

        if (juego)
        {
            Raylib.DrawText(
                "Flechas: mover | R: descansar",
                20, 770, 16, Color.LightGray);
        }

        DibujarProgreso();
    }

    static void DibujarEstado()
    {
        string estado = "Sin simular";

        Color color = Color.Gray;

        if (activo && !cambios)
        {
            color = Escenario.ColorEstres(
                respuesta.visual.color);

            if (respuesta.visual.color == "verde")
                estado = "Bajo";

            if (respuesta.visual.color == "amarillo")
                estado = "Moderado";

            if (respuesta.visual.color == "rojo")
                estado = "Alto";
        }

        if (descanso)
            estado = "Descansando";

        if (cambios)
            estado = "Valores modificados";

        if (muerto)
        {
            estado = "Sin vida";
            color = Color.Gray;
        }

        if (victoria)
        {
            estado = "A salvo";
            color = Escenario.ColorEstres("verde");
        }

        Raylib.DrawRectangle(
            905, 575, 345, 45, color);

        Raylib.DrawText(
            "Estado: " + estado,
            920, 588, 20, Color.Black);
    }

    static void DibujarProgreso()
    {
        float total =
            Vector2.Distance(inicio, Escenario.refugio);

        float restante =
            Vector2.Distance(posicion, Escenario.refugio);

        float progreso =
            Math.Clamp(1 - restante / total, 0, 1);

        if (victoria)
            progreso = 1;

        Raylib.DrawText(
            "Avance hacia el refugio",
            690, 738, 16, Color.White);

        Raylib.DrawRectangle(
            690, 760, 430, 16, Color.DarkGray);

        Raylib.DrawRectangle(
            690, 760,
            (int)(430 * progreso), 16,
            Escenario.ColorEstres("verde"));

        Raylib.DrawRectangleLines(
            690, 760, 430, 16, Color.Gray);

        Raylib.DrawText(
            $"{progreso * 100:0}%",
            1140, 758, 18, Color.White);
    }

    static void TextoCentrado(
        string texto, int y, int tamano, Color color)
    {
        int medida =
            Raylib.MeasureText(texto, tamano);

        Raylib.DrawText(
            texto, (1280 - medida) / 2,
            y, tamano, color);
    }

    static void DibujarFinal()
    {
        Raylib.DrawRectangle(
            0, 0, 1280, 800,
            new Color(0, 0, 0, 180));

        Raylib.DrawRectangle(
            385, 195, 510, 390, panel);

        Raylib.DrawRectangleLines(
            385, 195, 510, 390, Color.Gray);

        Color color = victoria
            ? Escenario.ColorEstres("verde")
            : Escenario.ColorEstres("rojo");

        Raylib.DrawRectangle(
            385, 195, 510, 8, color);

        TextoCentrado(
            victoria ? "SOBREVIVISTE" : "NO SOBREVIVISTE",
            230, 32, color);

        TextoCentrado(
            victoria
                ? "Refugio alcanzado"
                : "Supervivencia agotada",
            280, 20, Color.White);

        Raylib.DrawLine(
            415, 320, 865, 320, Color.Gray);

        TextoCentrado(
            $"Supervivencia final: {respuesta.resultado.supervivencia:0}%",
            340, 22, Color.White);

        TextoCentrado(
            "Tiempo: " + FormatoTiempo(),
            380, 20, Color.White);

        TextoCentrado(
            $"Distancia: {distanciaTotal:0} unidades",
            415, 18, Color.White);

        TextoCentrado(
            $"Choques con cactus: {choques}",
            450, 18, Color.White);

        Boton(
            "Volver a intentar",
            475, 500, 330, 45, Color.DarkGray);
    }
}
