using System;
using System.Drawing;
using System.Windows.Forms;
using GymReservas.BL;
using GymReservas.Entities;

namespace GymReservas.UI
{
    public class FrmLogin : Form
    {
        private readonly UsuarioBL _bl = new UsuarioBL();
        private TextBox txtCorreo, txtClave;
        private Button btnIngresar;
        private LinkLabel lnkRegistro;

        public FrmLogin()
        {
            Text = "Gimnasio - Iniciar sesion";
            ClientSize = new Size(420, 470);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Estilo.Formulario(this);

            var cabecera = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = Estilo.Primario };
            cabecera.Controls.Add(new Label
            {
                Text = "GIMNASIO", ForeColor = Color.White, Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                AutoSize = false, Dock = DockStyle.Top, Height = 70, TextAlign = ContentAlignment.BottomCenter
            });
            cabecera.Controls.Add(new Label
            {
                Text = "Sistema de reservas", ForeColor = Color.FromArgb(200, 215, 245), Font = new Font("Segoe UI", 11F),
                AutoSize = false, Dock = DockStyle.Bottom, Height = 50, TextAlign = ContentAlignment.TopCenter
            });
            Controls.Add(cabecera);

            Controls.Add(Estilo.Etiqueta("Correo electronico", 50, 165, true));
            txtCorreo = new TextBox { Location = new Point(50, 190), Width = 320, Font = new Font("Segoe UI", 11F) };
            Controls.Add(txtCorreo);

            Controls.Add(Estilo.Etiqueta("Contrasena", 50, 240, true));
            txtClave = new TextBox { Location = new Point(50, 265), Width = 320, Font = new Font("Segoe UI", 11F), UseSystemPasswordChar = true };
            Controls.Add(txtClave);

            btnIngresar = Estilo.Boton("Ingresar", Estilo.PrimarioClaro, 320);
            btnIngresar.Location = new Point(50, 325);
            btnIngresar.Click += (s, e) => Ingresar();
            Controls.Add(btnIngresar);

            lnkRegistro = new LinkLabel { Text = "¿Eres nuevo? Registrate como cliente", AutoSize = true, Location = new Point(105, 385) };
            lnkRegistro.LinkClicked += (s, e) => AbrirRegistro();
            Controls.Add(lnkRegistro);

            AcceptButton = btnIngresar;
        }

        private void Ingresar()
        {
            try
            {
                Usuario u = _bl.Autenticar(txtCorreo.Text, txtClave.Text);
                Sesion.Instancia.Iniciar(u);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Estilo.MostrarError(ex);
                txtClave.Clear();
                txtClave.Focus();
            }
        }

        private void AbrirRegistro()
        {
            using (var f = new Form())
            {
                f.Text = "Registro de cliente";
                f.ClientSize = new Size(380, 330);
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false; f.MinimizeBox = false;
                f.StartPosition = FormStartPosition.CenterParent;
                Estilo.Formulario(f);

                f.Controls.Add(Estilo.Etiqueta("Nombre completo", 30, 20, true));
                var txtN = new TextBox { Location = new Point(30, 45), Width = 320 };
                f.Controls.Add(txtN);
                f.Controls.Add(Estilo.Etiqueta("Correo electronico", 30, 90, true));
                var txtC = new TextBox { Location = new Point(30, 115), Width = 320 };
                f.Controls.Add(txtC);
                f.Controls.Add(Estilo.Etiqueta("Contrasena (minimo 6 caracteres)", 30, 160, true));
                var txtP = new TextBox { Location = new Point(30, 185), Width = 320, UseSystemPasswordChar = true };
                f.Controls.Add(txtP);

                var btn = Estilo.Boton("Crear cuenta", Estilo.Exito, 320);
                btn.Location = new Point(30, 245);
                btn.Click += (s, e) =>
                {
                    try
                    {
                        _bl.RegistrarCliente(txtN.Text, txtC.Text, txtP.Text);
                        Estilo.Info("Cuenta creada. Ya puede iniciar sesion.");
                        txtCorreo.Text = txtC.Text.Trim();
                        f.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex) { Estilo.MostrarError(ex); }
                };
                f.Controls.Add(btn);
                f.AcceptButton = btn;
                f.ShowDialog(this);
            }
        }
    }
}
