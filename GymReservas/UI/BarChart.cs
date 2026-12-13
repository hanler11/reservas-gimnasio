using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace GymReservas.UI
{
    /// <summary>Grafico de barras dibujado con GDI+ (sin librerias externas).</summary>
    public class BarChart : Panel
    {
        private static readonly Color[] Colores =
        {
            Color.FromArgb(47, 91, 234), Color.FromArgb(16, 150, 100), Color.FromArgb(245, 158, 11),
            Color.FromArgb(139, 92, 246), Color.FromArgb(200, 55, 55), Color.FromArgb(14, 165, 233)
        };

        public string Titulo { get; set; }
        public List<KeyValuePair<string, double>> Datos { get; private set; }

        public BarChart()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            Datos = new List<KeyValuePair<string, double>>();
            Titulo = "";
        }

        public void Establecer(string titulo, IEnumerable<KeyValuePair<string, double>> datos)
        {
            Titulo = titulo;
            Datos = datos.ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var fTit = new Font("Segoe UI", 11F, FontStyle.Bold))
                g.DrawString(Titulo, fTit, Brushes.Black, 12, 8);

            if (Datos.Count == 0)
            {
                g.DrawString("Sin datos para mostrar", Font, Brushes.Gray, 12, 40);
                return;
            }

            var area = new Rectangle(50, 44, Width - 70, Height - 44 - 52);
            double max = Datos.Max(d => d.Value);
            if (max <= 0) max = 1;
            int maxEntero = (int)Math.Ceiling(max);

            using (var lapiz = new Pen(Color.FromArgb(229, 231, 235)))
            using (var fEje = new Font("Segoe UI", 8.5F))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float y = area.Bottom - (area.Height * i / 4f);
                    g.DrawLine(lapiz, area.Left, y, area.Right, y);
                    string et = (maxEntero * i / 4.0).ToString("0.#");
                    g.DrawString(et, fEje, Brushes.Gray, 8, y - 8);
                }

                float ancho = area.Width / (float)Datos.Count;
                float barra = Math.Min(70f, ancho * 0.6f);
                var fmt = new StringFormat { Alignment = StringAlignment.Center };
                for (int i = 0; i < Datos.Count; i++)
                {
                    float alto = (float)(Datos[i].Value / maxEntero) * area.Height;
                    float x = area.Left + i * ancho + (ancho - barra) / 2;
                    var rect = new RectangleF(x, area.Bottom - alto, barra, alto);
                    using (var pincel = new SolidBrush(Colores[i % Colores.Length]))
                        g.FillRectangle(pincel, rect);
                    g.DrawString(Datos[i].Value.ToString("0.#"), fEje, Brushes.Black,
                        new RectangleF(x - 10, area.Bottom - alto - 18, barra + 20, 16), fmt);
                    g.DrawString(Datos[i].Key, fEje, Brushes.Black,
                        new RectangleF(area.Left + i * ancho, area.Bottom + 6, ancho, 40), fmt);
                }
            }
        }
    }
}
