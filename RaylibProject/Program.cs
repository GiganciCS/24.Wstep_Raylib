using Raylib_cs;

namespace RaylibStart
{
    class Program
    {
        static void Main(string[] args)
        {
           Raylib.InitWindow(600, 400, "Pierwszy program w Raylibie!");

           Raylib.SetTargetFPS(60);

           while(!Raylib.WindowShouldClose())
            {
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.Black);
                Raylib.DrawText("Witaj w Raylibie!",150,150,20,Color.Green);
                Raylib.EndDrawing();

            } 
            Raylib.CloseWindow();
        }
    }
}