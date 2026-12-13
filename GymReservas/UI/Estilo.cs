using System;
using System.Drawing;
using System.Windows.Forms;

namespace GymReservas.UI
{
    /// <summary>Paleta y estilos comunes para que todos los formularios luzcan uniformes.</summary>
    public static class Estilo
    {
        public static readonly Color Primario = Color.FromArgb(31, 58, 107);
        public static readonly Color PrimarioClaro = Color.FromArgb(47, 91, 234);
        public static readonly Color Exito = Color.FromArgb(16, 150, 100);
        public static readonly Color Peligro = Color.FromArgb(200, 55, 55);
        public static readonly Color Neutro = Color.FromArgb(107, 114, 128);
        public static readonly Color Fondo = Color.FromArgb(244, 246, 251);
        public static readonly Color Texto = Color.FromArgb(31, 41, 55);
        public static readonly Font Normal = new Font("Segoe UI", 10F);
        public static readonly Font Negrita = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font Titulo = new Font("Segoe UI", 16F, FontStyle.Bold);

        public static void Formulario(Form f)
        {
            f.BackColor = Fondo;
            f.Font = Normal;
            f.ForeColor = Texto;
        }

        public static Button Boton(string texto, Color color, int ancho = 120)
        {
            var b = new Button
            {
                Text = texto, Width = ancho, Height = 36, FlatStyle = FlatStyle.Flat,
                BackColor = color, ForeColor = Color.White, Cursor = Cursors.Hand, Font = Negrita
            };
            b.FlatAppearance.BorderSize = 0;
            Color hover = ControlPaint.Dark(color, 0.1f);
            b.MouseEnter += (s, e) => { if (b.Enabled) b.BackColor = hover; };
            b.MouseLeave += (s, e) => { b.BackColor = b.Enabled ? color : Color.LightGray; };
            b.EnabledChanged += (s, e) => { b.BackColor = b.Enabled ? color : Color.LightGray; };
            return b;
        }

        public static Label Etiqueta(string texto, int x, int y, bool negrita = false)
        {
            return new Label { Text = texto, Location = new Point(x, y), AutoSize = true, Font = negrita ? Negrita : Normal };
        }

        public static void Grid(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primario;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = Negrita;
            g.ColumnHeadersHeight = 34;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.RowTemplate.Height = 30;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 228, 252);
            g.DefaultCellStyle.SelectionForeColor = Texto;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 248, 252);
            g.GridColor = Color.FromArgb(229, 231, 235);
        }

        public static void Info(string mensaje) { MessageBox.Show(mensaje, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information); }
        public static void Aviso(string mensaje) { MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        public static void Error(string mensaje) { MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        public static bool Confirmar(string mensaje)
        {
            return MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>Muestra el mensaje adecuado segun el tipo de excepcion.</summary>
        public static void MostrarError(Exception ex)
        {
            if (ex is ApplicationException) Aviso(ex.Message);
            else if (ex is UnauthorizedAccessException) Aviso(ex.Message);
            else Error("Ocurrio un error inesperado:\n" + ex.Message);
        }
    }
}
