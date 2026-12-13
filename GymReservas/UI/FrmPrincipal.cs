using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GymReservas.Entities;

namespace GymReservas.UI
{
    public class FrmPrincipal : Form
    {
        private Panel contenido;
        private Label lblTitulo;
        private Form _actual;
        private readonly List<Button> _botones = new List<Button>();

        public bool CerrarSesionSolicitada { get; private set; }

        public FrmPrincipal()
        {
            Text = "Gimnasio - Sistema de reservas";
            Size = new Size(1180, 720);
            MinimumSize = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Estilo.Formulario(this);

            Usuario u = Sesion.Instancia.Usuario;

            // ----- menu lateral -----
            var menu = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Estilo.Primario };
            var perfil = new Label
            {
                Text = u.Nombre + "\n" + u.Rol, ForeColor = Color.White, Font = Estilo.Negrita,
                Dock = DockStyle.Top, Height = 80, TextAlign = ContentAlignment.MiddleCenter
            };

            var cerrar = BotonMenu("Cerrar sesion");
            cerrar.Dock = DockStyle.Bottom;
            cerrar.Click += (s, e) =>
            {
                if (Estilo.Confirmar("¿Desea cerrar la sesion?"))
                {
                    Sesion.Instancia.Cerrar();
                    CerrarSesionSolicitada = true;
                    Close();
                }
            };

            // Los botones se agregan en orden inverso porque Dock=Top apila de abajo hacia arriba.
            var items = new List<KeyValuePair<string, Func<Form>>>();
            items.Add(new KeyValuePair<string, Func<Form>>("Reservas", () => new FrmReservas()));
            if (u.EsAdministrador)
            {
                items.Add(new KeyValuePair<string, Func<Form>>("Servicios", () => new FrmServicios()));
                items.Add(new KeyValuePair<string, Func<Form>>("Usuarios", () => new FrmUsuarios()));
                items.Add(new KeyValuePair<string, Func<Form>>("Reportes", () => new FrmReportes()));
            }
            for (int i = items.Count - 1; i >= 0; i--)
            {
                var item = items[i];
                var b = BotonMenu(item.Key);
                b.Dock = DockStyle.Top;
                b.Click += (s, e) => Abrir(item.Key, item.Value, (Button)s);
                _botones.Insert(0, b);
                menu.Controls.Add(b);
            }
            menu.Controls.Add(cerrar);
            menu.Controls.Add(perfil);

            // ----- cabecera + contenido -----
            var cab = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.White };
            lblTitulo = new Label { Dock = DockStyle.Fill, Font = Estilo.Titulo, ForeColor = Estilo.Primario, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(20, 0, 0, 0) };
            cab.Controls.Add(lblTitulo);

            contenido = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            Controls.Add(contenido);
            Controls.Add(cab);
            Controls.Add(menu);

            Abrir("Reservas", items[0].Value, _botones[0]);
        }

        private Button BotonMenu(string texto)
        {
            var b = new Button
            {
                Text = "   " + texto, Height = 52, FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
                BackColor = Estilo.Primario, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 11F),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Estilo.PrimarioClaro;
            return b;
        }

        private void Abrir(string titulo, Func<Form> crear, Button boton)
        {
            try
            {
                if (_actual != null) { contenido.Controls.Remove(_actual); _actual.Dispose(); }
                foreach (var b in _botones) b.BackColor = Estilo.Primario;
                boton.BackColor = Estilo.PrimarioClaro;

                lblTitulo.Text = titulo;
                _actual = crear();
                _actual.TopLevel = false;
                _actual.FormBorderStyle = FormBorderStyle.None;
                _actual.Dock = DockStyle.Fill;
                contenido.Controls.Add(_actual);
                _actual.Show();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }
    }
}
