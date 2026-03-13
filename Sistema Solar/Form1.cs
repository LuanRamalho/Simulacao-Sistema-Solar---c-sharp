using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SolarSystemSim
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        private float angleBase = 0; // Referência para o tempo passar
        
        // Definição da estrutura do planeta
        private class Planet
        {
            public string Name { get; set; }
            public float Distance { get; set; }     // Distância do Sol
            public float OrbitalSpeed { get; set; }  // Velocidade relativa (1.0 = Terra)
            public float Size { get; set; }          // Tamanho visual
            public Color Color { get; set; }
        }

        private List<Planet> planets;

        public Form1()
        {
            this.DoubleBuffered = true;
            this.Text = "Simulação Sistema Solar Realista";
            this.Size = new Size(1000, 1000);
            this.BackColor = Color.Black;

            InitializePlanets();

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 16; // ~60 FPS para suavidade total
            timer.Tick += (s, e) => {
                angleBase += 0.01f; // Controle da passagem do tempo
                this.Invalidate();
            };
            timer.Start();
        }

        private void InitializePlanets()
        {
            // OrbitalSpeed baseado no período orbital real (quanto maior o período, menor a velocidade angular)
            // Velocidade = 1 / (Período em anos)
            planets = new List<Planet>
            {
                new Planet { Name = "Mercúrio", Distance = 60,  OrbitalSpeed = 6.00f,  Size = 6,  Color = Color.Gray },
                new Planet { Name = "Vênus",    Distance = 90,  OrbitalSpeed = 5.00f,  Size = 12, Color = Color.Orange },
                new Planet { Name = "Terra",    Distance = 140, OrbitalSpeed = 4.50f,  Size = 13, Color = Color.DeepSkyBlue },
                new Planet { Name = "Marte",    Distance = 190, OrbitalSpeed = 3.25f,  Size = 10, Color = Color.Red },
                new Planet { Name = "Júpiter",  Distance = 270, OrbitalSpeed = 2.55f, Size = 30, Color = Color.SandyBrown },
                new Planet { Name = "Saturno",  Distance = 350, OrbitalSpeed = 1.62f, Size = 26, Color = Color.Khaki },
                new Planet { Name = "Urano",    Distance = 420, OrbitalSpeed = 1.00f, Size = 18, Color = Color.LightCyan },
                new Planet { Name = "Netuno",   Distance = 480, OrbitalSpeed = 0.53f, Size = 18, Color = Color.RoyalBlue }
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int centerX = this.Width / 2;
            int centerY = this.Height / 2;

            // Desenhar o Sol
            DrawBody(g, Color.Yellow, centerX, centerY, 50);

            foreach (var p in planets)
            {
                // Calcular posição do planeta
                float angle = angleBase * p.OrbitalSpeed;
                float x = centerX + (float)Math.Cos(angle) * p.Distance;
                float y = centerY + (float)Math.Sin(angle) * p.Distance;

                // Desenhar Órbita (Rastro)
                g.DrawEllipse(Pens.DimGray, centerX - p.Distance, centerY - p.Distance, p.Distance * 2, p.Distance * 2);

                // Desenhar Planeta
                DrawBody(g, p.Color, x, y, p.Size);

                // Caso especial: Lua na Terra
                if (p.Name == "Terra")
                {
                    float moonAngle = angleBase * 12.0f; // A lua gira ~12x mais rápido que a terra
                    float moonX = x + (float)Math.Cos(moonAngle) * 20;
                    float moonY = y + (float)Math.Sin(moonAngle) * 20;
                    DrawBody(g, Color.White, moonX, moonY, 4);
                }
            }
        }

        private void DrawBody(Graphics g, Color color, float x, float y, float size)
        {
            using (Brush b = new SolidBrush(color))
            {
                g.FillEllipse(b, x - size / 2, y - size / 2, size, size);
            }
        }
    }
}