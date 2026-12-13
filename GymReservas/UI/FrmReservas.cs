using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using GymReservas.BL;
using GymReservas.Entities;

namespace GymReservas.UI
{
    public class FrmReservas : Form
    {
        private readonly ReservaBL _bl = new ReservaBL();
        private readonly ServicioBL _servicios = new ServicioBL();
        private readonly UsuarioBL _usuarios = new UsuarioBL();

        private ComboBox cmbServicio, cmbCliente, cmbFiltroEstado;
        private DateTimePicker dtpFecha, dtpHora;
        private Button btnReservar, btnReprogramar, btnCancelar, btnCompletar;
        private TextBox txtBuscar;
        private Label lblInfo;
        private DataGridView grid;
        private DataTable _tabla;
        private DataView _vista;
        private bool _cargando;

        public FrmReservas()
        {
            Estilo.Formulario(this);
            bool admin = Sesion.Instancia.EsAdministrador;

            var panel = new Panel { Dock = DockStyle.Top, Height = 205, BackColor = Color.White };

            panel.Controls.Add(Estilo.Etiqueta("Servicio", 16, 12, true));
            cmbServicio = new ComboBox { Location = new Point(16, 36), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbServicio.SelectedIndexChanged += (s, e) => MostrarInfoServicio();
            panel.Controls.Add(cmbServicio);

            panel.Controls.Add(Estilo.Etiqueta(admin ? "Cliente" : "Cliente (usted)", 300, 12, true));
            cmbCliente = new ComboBox { Location = new Point(300, 36), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList, Enabled = admin };
            panel.Controls.Add(cmbCliente);

            panel.Controls.Add(Estilo.Etiqueta("Fecha", 564, 12, true));
            dtpFecha = new DateTimePicker { Location = new Point(564, 36), Width = 150, Format = DateTimePickerFormat.Short, MinDate = DateTime.Today };
            panel.Controls.Add(dtpFecha);

            panel.Controls.Add(Estilo.Etiqueta("Hora de inicio", 734, 12, true));
            dtpHora = new DateTimePicker { Location = new Point(734, 36), Width = 120, Format = DateTimePickerFormat.Custom, CustomFormat = "hh:mm tt", ShowUpDown = true };
            panel.Controls.Add(dtpHora);

            lblInfo = new Label { Location = new Point(16, 72), Size = new Size(840, 24), ForeColor = Estilo.Neutro };
            panel.Controls.Add(lblInfo);

            btnReservar = Estilo.Boton("Reservar", Estilo.Exito, 120);
            btnReservar.Location = new Point(16, 104);
            btnReservar.Click += (s, e) => Reservar();
            btnReprogramar = Estilo.Boton("Reprogramar", Estilo.PrimarioClaro, 130);
            btnReprogramar.Location = new Point(146, 104);
            btnReprogramar.Click += (s, e) => Reprogramar();
            btnCancelar = Estilo.Boton("Cancelar reserva", Estilo.Peligro, 150);
            btnCancelar.Location = new Point(286, 104);
            btnCancelar.Click += (s, e) => Cancelar();
            panel.Controls.AddRange(new Control[] { btnReservar, btnReprogramar, btnCancelar });

            if (admin)
            {
                btnCompletar = Estilo.Boton("Marcar completada", Estilo.Neutro, 170);
                btnCompletar.Location = new Point(446, 104);
                btnCompletar.Click += (s, e) => Completar();
                panel.Controls.Add(btnCompletar);
            }

            // ----- filtros dinamicos -----
            panel.Controls.Add(Estilo.Etiqueta("Filtrar por estado", 16, 154, true));
            cmbFiltroEstado = new ComboBox { Location = new Point(16, 174), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltroEstado.Items.AddRange(new object[] { "Todos", "Confirmada", "Cancelada", "Completada" });
            cmbFiltroEstado.SelectedIndex = 0;
            cmbFiltroEstado.SelectedIndexChanged += (s, e) => Filtrar();
            panel.Controls.Add(cmbFiltroEstado);

            panel.Controls.Add(Estilo.Etiqueta("Buscar (servicio / cliente)", 200, 154, true));
            txtBuscar = new TextBox { Location = new Point(200, 174), Width = 260 };
            txtBuscar.TextChanged += (s, e) => Filtrar();
            panel.Controls.Add(txtBuscar);

            grid = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(grid);
            grid.SelectionChanged += (s, e) => CargarSeleccion();

            Controls.Add(grid);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            Controls.Add(panel);

            CargarCombos();
            CargarReservas();
        }

        // ---------------------------------------------------------------
        private void CargarCombos()
        {
            try
            {
                _cargando = true;
                var servicios = _servicios.Listar(true);            // solo servicios ACTIVOS
                cmbServicio.DataSource = servicios;
                cmbServicio.DisplayMember = "Nombre";
                cmbServicio.ValueMember = "IdServicio";

                if (Sesion.Instancia.EsAdministrador)
                {
                    var clientes = _usuarios.Listar().FindAll(u => u.Estado);
                    cmbCliente.DataSource = clientes;
                }
                else
                {
                    cmbCliente.DataSource = new List<Usuario> { Sesion.Instancia.Usuario };
                }
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdUsuario";
                _cargando = false;
                MostrarInfoServicio();
            }
            catch (Exception ex) { _cargando = false; Estilo.MostrarError(ex); }
        }

        private void MostrarInfoServicio()
        {
            if (_cargando) return;
            var s = cmbServicio.SelectedItem as Servicio;
            lblInfo.Text = s == null ? "" :
                string.Format("Duracion: {0} min   |   Precio: {1:C2}   |   {2}", s.Duracion, s.Precio, s.Descripcion);
        }

        private void CargarReservas()
        {
            try
            {
                _tabla = _bl.Listar();
                _vista = new DataView(_tabla);
                grid.DataSource = _vista;

                grid.Columns["IdReserva"].Visible = false;
                grid.Columns["IdUsuario"].Visible = false;
                grid.Columns["IdServicio"].Visible = false;
                grid.Columns["FechaHora"].HeaderText = "Inicio";
                grid.Columns["FechaHora"].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
                grid.Columns["FechaFin"].HeaderText = "Fin";
                grid.Columns["FechaFin"].DefaultCellStyle.Format = "hh:mm tt";
                grid.Columns["Duracion"].HeaderText = "Min";
                grid.Columns["Precio"].DefaultCellStyle.Format = "C2";
                grid.Columns["Precio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                Filtrar();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }

        private void Filtrar()
        {
            if (_vista == null) return;
            try
            {
                var f = new List<string>();
                if (cmbFiltroEstado.SelectedIndex > 0)
                    f.Add("Estado = '" + cmbFiltroEstado.SelectedItem + "'");
                string t = Escapar(txtBuscar.Text.Trim());
                if (t.Length > 0)
                    f.Add("(Servicio LIKE '%" + t + "%' OR Cliente LIKE '%" + t + "%')");
                _vista.RowFilter = string.Join(" AND ", f);
            }
            catch (Exception) { _vista.RowFilter = ""; }
        }

        private static string Escapar(string s)
        {
            return s.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
        }

        private int? IdSeleccionada()
        {
            if (grid.CurrentRow == null) return null;
            var drv = grid.CurrentRow.DataBoundItem as DataRowView;
            return drv == null ? (int?)null : Convert.ToInt32(drv["IdReserva"]);
        }

        private void CargarSeleccion()
        {
            if (grid.CurrentRow == null) return;
            var drv = grid.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;
            DateTime fh = Convert.ToDateTime(drv["FechaHora"]);
            if (fh.Date >= dtpFecha.MinDate) dtpFecha.Value = fh.Date;
            dtpHora.Value = DateTime.Today.Add(fh.TimeOfDay);
        }

        private DateTime FechaSeleccionada()
        {
            return dtpFecha.Value.Date.Add(dtpHora.Value.TimeOfDay);
        }

        // ---------------------------------------------------------------
        private void Reservar()
        {
            try
            {
                var s = cmbServicio.SelectedItem as Servicio;
                var c = cmbCliente.SelectedItem as Usuario;
                if (s == null) throw new ApplicationException("No hay servicios activos disponibles.");
                if (c == null) throw new ApplicationException("Seleccione un cliente.");

                string aviso = _bl.Registrar(c.IdUsuario, s.IdServicio, FechaSeleccionada());
                Estilo.Info("Reserva confirmada correctamente.");
                if (aviso != null) Estilo.Aviso(aviso);
                CargarReservas();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }

        private void Reprogramar()
        {
            try
            {
                int? id = IdSeleccionada();
                if (id == null) throw new ApplicationException("Seleccione una reserva de la lista.");
                if (!Estilo.Confirmar("¿Mover la reserva seleccionada a " + FechaSeleccionada().ToString("dd/MM/yyyy hh:mm tt") + "?")) return;

                string aviso = _bl.Reprogramar(id.Value, FechaSeleccionada());
                Estilo.Info("Reserva reprogramada correctamente.");
                if (aviso != null) Estilo.Aviso(aviso);
                CargarReservas();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }

        private void Cancelar()
        {
            try
            {
                int? id = IdSeleccionada();
                if (id == null) throw new ApplicationException("Seleccione una reserva de la lista.");
                if (!Estilo.Confirmar("¿Cancelar la reserva seleccionada? El horario quedara libre.")) return;

                string aviso = _bl.Cancelar(id.Value);
                Estilo.Info("Reserva cancelada.");
                if (aviso != null) Estilo.Aviso(aviso);
                CargarReservas();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }

        private void Completar()
        {
            try
            {
                int? id = IdSeleccionada();
                if (id == null) throw new ApplicationException("Seleccione una reserva de la lista.");
                _bl.Completar(id.Value);
                Estilo.Info("Reserva marcada como completada.");
                CargarReservas();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }
    }
}
