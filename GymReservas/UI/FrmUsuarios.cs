using System;
using System.Drawing;
using System.Windows.Forms;
using GymReservas.BL;
using GymReservas.Entities;

namespace GymReservas.UI
{
    public class FrmUsuarios : Form
    {
        private readonly UsuarioBL _bl = new UsuarioBL();
        private DataGridView grid;
        private TextBox txtNombre, txtCorreo, txtClave;
        private ComboBox cmbRol;
        private CheckBox chkActivo;
        private Button btnNuevo, btnGuardar;
        private int _idSel;

        public FrmUsuarios()
        {
            if (!Sesion.Instancia.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el administrador puede acceder a Usuarios.");

            Estilo.Formulario(this);

            var panel = new Panel { Dock = DockStyle.Top, Height = 190, BackColor = Color.White };
            panel.Controls.Add(Estilo.Etiqueta("Nombre", 16, 14, true));
            txtNombre = new TextBox { Location = new Point(16, 38), Width = 260, MaxLength = 100 };
            panel.Controls.Add(txtNombre);

            panel.Controls.Add(Estilo.Etiqueta("Correo", 300, 14, true));
            txtCorreo = new TextBox { Location = new Point(300, 38), Width = 280, MaxLength = 120 };
            panel.Controls.Add(txtCorreo);

            panel.Controls.Add(Estilo.Etiqueta("Contrasena (vacia = conservar)", 600, 14, true));
            txtClave = new TextBox { Location = new Point(600, 38), Width = 220, UseSystemPasswordChar = true };
            panel.Controls.Add(txtClave);

            panel.Controls.Add(Estilo.Etiqueta("Rol", 16, 76, true));
            cmbRol = new ComboBox { Location = new Point(16, 100), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRol.Items.AddRange(new object[] { "Administrador", "Cliente" });
            cmbRol.SelectedIndex = 1;
            panel.Controls.Add(cmbRol);

            chkActivo = new CheckBox { Text = "Usuario activo", Location = new Point(230, 102), AutoSize = true, Checked = true };
            panel.Controls.Add(chkActivo);

            btnNuevo = Estilo.Boton("Nuevo", Estilo.Neutro, 110);
            btnNuevo.Location = new Point(16, 140);
            btnNuevo.Click += (s, e) => Limpiar();
            btnGuardar = Estilo.Boton("Guardar", Estilo.Exito, 110);
            btnGuardar.Location = new Point(136, 140);
            btnGuardar.Click += (s, e) => Guardar();
            panel.Controls.AddRange(new Control[] { btnNuevo, btnGuardar });

            grid = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(grid);
            grid.SelectionChanged += (s, e) => CargarSeleccion();

            Controls.Add(grid);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            Controls.Add(panel);

            Cargar();
        }

        private void Cargar()
        {
            try
            {
                grid.DataSource = null;
                grid.DataSource = _bl.Listar();
                grid.Columns["IdUsuario"].Visible = false;
                grid.Columns["Contrasena"].Visible = false;      // nunca mostrar el hash
                grid.Columns["EsAdministrador"].Visible = false;
                grid.Columns["Estado"].HeaderText = "Activo";
                Limpiar();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }

        private void CargarSeleccion()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) return;
            var u = (Usuario)grid.CurrentRow.DataBoundItem;
            _idSel = u.IdUsuario;
            txtNombre.Text = u.Nombre;
            txtCorreo.Text = u.Correo;
            txtClave.Clear();
            cmbRol.SelectedItem = u.Rol;
            chkActivo.Checked = u.Estado;
        }

        private void Limpiar()
        {
            _idSel = 0;
            txtNombre.Clear(); txtCorreo.Clear(); txtClave.Clear();
            cmbRol.SelectedItem = "Cliente"; chkActivo.Checked = true;
            grid.ClearSelection();
            txtNombre.Focus();
        }

        private void Guardar()
        {
            try
            {
                var u = new Usuario
                {
                    IdUsuario = _idSel, Nombre = txtNombre.Text, Correo = txtCorreo.Text,
                    Rol = Convert.ToString(cmbRol.SelectedItem), Estado = chkActivo.Checked
                };

                // Evita que el administrador se desactive o se quite el rol a si mismo.
                var actual = Sesion.Instancia.Usuario;
                if (u.IdUsuario == actual.IdUsuario && (!u.Estado || u.Rol != "Administrador"))
                    throw new ApplicationException("No puede desactivarse ni quitarse el rol de administrador a si mismo.");

                _bl.GuardarAdmin(u, txtClave.Text);
                Estilo.Info(_idSel == 0 ? "Usuario creado correctamente." : "Usuario actualizado correctamente.");
                Cargar();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }
    }
}
