using Raylib_cs;


int[,] dibujo =
//   0  1  2  3  4  5  6  7  8  9 10 11 12 13 14 15 
{   
    {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
    {0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0}, 
    {0, 0, 0, 0, 1, 2, 2, 2, 2, 2, 2, 1, 0, 0, 0, 0},
    {0, 0, 0, 1, 2, 2, 3, 3, 3, 3, 3, 3, 1, 0, 0, 0},
    {0, 0, 1, 2, 2, 4, 4, 4, 4, 4, 3, 3, 3, 1, 0, 0},
    {0, 0, 1, 2, 4, 0, 0, 0, 0, 0, 0, 3, 3, 3, 1, 0},
    {0, 0, 1, 0, 0, 1, 0, 0, 0, 1, 0, 3, 3, 3, 1, 0},
    {0, 0, 1, 0, 0, 1, 0, 0, 0, 1, 0, 3, 3, 3, 1, 0},
    {0, 1, 5, 5, 5, 5, 0, 0, 1, 1, 0, 3, 3, 3, 1, 0},
    {0, 0, 1, 4, 0, 0, 0, 0, 0, 0, 0, 3, 2, 3, 1, 0},
    {0, 1, 3, 4, 0, 0, 0, 0, 0, 0, 0, 3, 2, 3, 1, 0},
    {1, 3, 3, 4, 0, 0, 0, 0, 0, 0, 2, 2, 2, 3, 1, 0},
    {1, 3, 3, 4, 0, 0, 0, 0, 0, 2, 2, 2, 3, 3, 1, 0},
    {0, 1, 1, 4, 0, 0, 0, 0, 0, 0, 0, 3, 3, 3, 1, 0},
    {0, 0, 1, 4, 0, 0, 0, 0, 0, 0, 0, 3, 3, 3, 1, 0},
    {0, 0, 0, 1, 5, 5, 5, 1, 5, 5, 5, 1, 1, 1, 0, 0},
    {0, 0, 0, 1, 1, 1, 1, 0, 1, 1, 1, 1, 0, 0, 0, 0}
};


int escala = 40;
int X1 = 100;
int Y1 = 100;

Raylib.InitWindow(800, 800, "Pingüino ;)");

Color crema = new Color(255, 253, 208, 255);
Color amarillo = new Color(255, 210, 20, 255);

while(!Raylib.WindowShouldClose()){
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.White);
    for(int fila=0;fila<17;fila++){
        for(int columna=0;columna<16;columna++){
            int x=X1+columna*escala; int y=Y1+fila*escala;
            if(dibujo[fila,columna]==1) 
            Raylib.DrawRectangle(x,y,escala,escala,Color.Black);
            if(dibujo[fila,columna]==2) 
            Raylib.DrawRectangle(x,y,escala,escala,Color.DarkGray);
            if(dibujo[fila,columna]==3)
            Raylib.DrawRectangle(x,y,escala,escala,Color.Gray);
            if(dibujo[fila,columna]==4) 
            Raylib.DrawRectangle(x,y,escala,escala,crema);
            if(dibujo[fila,columna]==5)
            Raylib.DrawRectangle(x,y,escala,escala,amarillo);
            Raylib.DrawRectangleLines(x,y,escala,escala,Color.LightGray);
        }
    }
    Raylib.EndDrawing();
}
Raylib.CloseWindow();