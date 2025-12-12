using System;
using System.Numerics;
using System.Collections.Generic;
using Raylib_cs;
namespace Pileczki
{
    class Pileczka
    {
    
        public Vector2 Pozycja {get; private set;}
        public Vector2 Predkosc {get; private set;}
        private List<Vector2> slad;
        private const float Grawitacja = 0.5f;
        private const float WspolczynnikOdbicia = -0.95f;
        private const int DlugoscSladu = 20;

        public Pileczka(Vector2 startowaPozycja)
        {
            Pozycja = startowaPozycja;
            Random generator = new Random();
            Predkosc = new Vector2((float)(generator.NextDouble() * 2 -1) * 5, (float)(generator.NextDouble() * 2 -1) * 5);

            slad = new List<Vector2>();
        }

        public void Aktualizuj()
        {
            Vector2 nowaPredkosc = Predkosc;
            nowaPredkosc.Y += Grawitacja;

            Vector2 nowaPozycja = Pozycja;
            nowaPozycja += nowaPredkosc;

            if(nowaPozycja.Y >= Raylib.GetScreenHeight())
            {
                nowaPozycja.Y = Raylib.GetScreenHeight();
                nowaPredkosc.Y *= WspolczynnikOdbicia;
            }

            Pozycja = nowaPozycja;
            Predkosc = nowaPredkosc;

            slad.Add(Pozycja);
            if(slad.Count > DlugoscSladu)
            {
                slad.RemoveAt(0);
            }
        }

        public void Rysuj()
        {
            for(int i = 0; i < slad.Count - 1; i++)
            {
                float alpha = (float)i / slad.Count;
                Color colorAlpha = Raylib.ColorAlpha(Color.Red, alpha);
                Raylib.DrawLineV(slad[i], slad[i + 1], colorAlpha);
            }

            Raylib.DrawCircleV(Pozycja, 10, Color.Green);
        }
    };
    
    class Program
    {
        static void Main(string[] args)
        {
            Raylib.InitWindow(800, 600, "Spadająca piłeczka");
            List<Pileczka> pileczki = new List<Pileczka>();
            Raylib.SetTargetFPS(60);

            while (!Raylib.WindowShouldClose())
            {
                if (Raylib.IsMouseButtonPressed(MouseButton.Left))
                {
                    Vector2 pozycja = Raylib.GetMousePosition();
                    pileczki.Add(new Pileczka(pozycja));
                }

                foreach (var pileczka in pileczki)
                {
                    pileczka.Aktualizuj();
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.White);

                foreach (var pileczka in pileczki)
                {
                    pileczka.Rysuj();
                }

                Raylib.EndDrawing();
            }
            Raylib.CloseWindow();

        }
    }

}