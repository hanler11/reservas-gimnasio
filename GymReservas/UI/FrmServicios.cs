using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GymReservas.BL;
using GymReservas.Entities;

namespace GymReservas.UI
{
    public class FrmServicios : Form
    {
        private readonly ServicioBL _bl = new ServicioBL();
        private DataGridView grid;
        private TextBox txtNombre, txtDescripcion;
        private NumericUpDown numPrecio, numDuracion;
        private CheckBox chkActivo;
        private Button btnNuevo, btnGuardar, btnEliminar;
        private int _idSel;

        public FrmServicios()
        {
            if (!Sesion.Instancia.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el administrador puede acceder a Servicios.");

            Estilo.Formulario(this);

            var panel = new Panel { Dock = DockStyle.Top, Height = 190, BackColor = Color.White, Padding = new Padding(16) };
            panel.Controls.Add(Estilo.Etiqueta("Nombre", 16, 14, true));
            txtNombre = new TextBox { Location = new Point(16, 38), Width = 260, MaxLength = 100 };
            panel.Controls.Add(txtNombre);

            panel.Controls.Add(Estilo.Etiqueta("Descripcion", 300, 14, true));
            txtDescripcion = new TextBox { Location = new Point(300, 38), Width = 380, MaxLength = 250 };
            panel.Controls.Add(txtDescripcion);

            panel.Controls.Add(Estilo.Etiqueta("Precio (RD$)", 16, 76, true));
            numPrecio = new NumericUpDown { Location = new Point(16, 100), Width = 140, DecimalPlaces = 2, Maximum = 1000000, Increment = 50 };
            panel.Controls.Add(numPrecio);

            panel.Controls.Add(Estilo.Etiqueta("Duracion (minutos)", 180, 76, true));
            numDuracion = new NumericUpDown { Location = new Point(180, 100), Width = 140, Minimum = 5, Maximum = 600, Value = 60, Increment = 5 };
            panel.Controls.Add(numDuracion);

            chkActivo = new CheckBox { Text = "Servicio activo", Location = new Point(350, 102), AutoSize = true, Checked = true };
            panel.Controls.Add(chkActivo);

            btnNuevo = Estilo.Boton("Nuevo", Estilo.Neutro, 110);
            btnNuevo.Location = new Point(16, 140);
            btnNuevo.Click += (s, e) => Limpiar();
            btnGuardar = Estilo.Boton("Guardar", Estilo.Exito, 110);
            btnGuardar.Location = new Point(136, 140);
            btnGuardar.Click += (s, e) => Guardar();
            btnEliminar = Estilo.Boton("Eliminar", Estilo.Peligro, 110);
            btnEliminar.Location = new Point(256, 140);
            btnEliminar.Click += (s, e) => Eliminar();
            panel.Controls.AddRange(new Control[] { btnNuevo, btnGuardar, btnEliminar });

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
                var lista = _bl.Listar(false);
                grid.DataSource = null;
                grid.DataSource = lista;
                Formato();
                Limpiar();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }

        private void Formato()
        {
            grid.Columns["IdServicio"].Visible = false;
            grid.Columns["Descripcion"].HeaderText = "Descripcion";
            grid.Columns["Precio"].DefaultCellStyle.Format = "C2";
            grid.Columns["Precio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns["Duracion"].HeaderText = "Duracion (min)";
            grid.Columns["Estado"].HeaderText = "Activo";
            grid.Columns["Descripcion"].FillWeight = 160;
        }

        private void CargarSeleccion()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) return;
            var s = (Servicio)grid.CurrentRow.DataBoundItem;
            _idSel = s.IdServicio;
            txtNombre.Text = s.Nombre;
            txtDescripcion.Text = s.Descripcion;
            numPrecio.Value = Math.Min(numPrecio.Maximum, s.Precio);
            numDuracion.Value = Math.Max(numDuracion.Minimum, Math.Min(numDuracion.Maximum, s.Duracion));
            chkActivo.Checked = s.Estado;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            _idSel = 0;
            txtNombre.Clear(); txtDescripcion.Clear();
            numPrecio.Value = 0; numDuracion.Value = 60; chkActivo.Checked = true;
            btnEliminar.Enabled = false;
            grid.ClearSelection();
            txtNombre.Focus();
        }

        private void Guardar()
        {
            try
            {
                var s = new Servicio
                {
                    IdServicio = _idSel, Nombre = txtNombre.Text, Descripcion = txtDescripcion.Text,
                    Precio = numPrecio.Value, Duracion = (int)numDuracion.Value, Estado = chkActivo.Checked
                };
                _bl.Guardar(s);
                Estilo.Info(_idSel == 0 ? "Servicio creado correctamente." : "Servicio actualizado correctamente.");
                Cargar();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }

        private void Eliminar()
        {
            if (_idSel == 0) return;
            if (!Estilo.Confirmar("¿Eliminar el servicio seleccionado?")) return;
            try
            {
                _bl.Eliminar(_idSel);
                Estilo.Info("Servicio eliminado.");
                Cargar();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }
    }
}
