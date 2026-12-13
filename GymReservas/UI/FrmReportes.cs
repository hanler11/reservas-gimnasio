using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GymReservas.BL;
using GymReservas.Entities;

namespace GymReservas.UI
{
    public class FrmReportes : Form
    {
        private readonly ReservaBL _bl = new ReservaBL();
        private readonly UsuarioBL _usuarios = new UsuarioBL();

        private DateTimePicker dtpDesde, dtpHasta;
        private ComboBox cmbUsuario, cmbEstado, cmbGrafico;
        private Label lblTotal, lblCanceladas, lblIngresos;
        private DataGridView grid;
        private BarChart grafico;
        private DataTable _datos;

        public FrmReportes()
        {
            if (!Sesion.Instancia.EsAdministrador)
                throw new UnauthorizedAccessException("Solo el administrador puede acceder a Reportes.");

            Estilo.Formulario(this);

            // ----- filtros -----
            var filtros = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Color.White };
            filtros.Controls.Add(Estilo.Etiqueta("Desde", 16, 10, true));
            dtpDesde = new DateTimePicker { Location = new Point(16, 34), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            filtros.Controls.Add(dtpDesde);

            filtros.Controls.Add(Estilo.Etiqueta("Hasta", 160, 10, true));
            dtpHasta = new DateTimePicker { Location = new Point(160, 34), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(1) };
            filtros.Controls.Add(dtpHasta);

            filtros.Controls.Add(Estilo.Etiqueta("Usuario", 304, 10, true));
            cmbUsuario = new ComboBox { Location = new Point(304, 34), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            filtros.Controls.Add(cmbUsuario);

            filtros.Controls.Add(Estilo.Etiqueta("Estado", 538, 10, true));
            cmbEstado = new ComboBox { Location = new Point(538, 34), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstado.Items.AddRange(new object[] { "Todos", "Confirmada", "Cancelada", "Completada" });
            cmbEstado.SelectedIndex = 0;
            filtros.Controls.Add(cmbEstado);

            var btn = Estilo.Boton("Consultar", Estilo.PrimarioClaro, 120);
            btn.Location = new Point(696, 32);
            btn.Click += (s, e) => Consultar();
            filtros.Controls.Add(btn);

            // ----- indicadores -----
            var indicadores = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(0, 8, 0, 0) };
            lblTotal = Tarjeta("Total de reservas", "0", Estilo.PrimarioClaro);
            lblCanceladas = Tarjeta("Cancelaciones", "0 (0%)", Estilo.Peligro);
            lblIngresos = Tarjeta("Ingresos estimados", "RD$ 0.00", Estilo.Exito);
            indicadores.Controls.Add(lblTotal.Parent);
            indicadores.Controls.Add(lblCanceladas.Parent);
            indicadores.Controls.Add(lblIngresos.Parent);

            // ----- grafico (derecha) + tabla (izquierda) -----
            var cuerpo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            cuerpo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            grid = new DataGridView { Dock = DockStyle.Fill };
            Estilo.Grid(grid);
            cuerpo.Controls.Add(grid, 0, 0);

            var panelGraf = new Panel { Dock = DockStyle.Fill, Margin = new Padding(12, 3, 3, 3) };
            cmbGrafico = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGrafico.Items.AddRange(new object[] { "Reservas por servicio", "Reservas por estado" });
            cmbGrafico.SelectedIndex = 0;
            cmbGrafico.SelectedIndexChanged += (s, e) => ActualizarGrafico();
            grafico = new BarChart { Dock = DockStyle.Fill };
            panelGraf.Controls.Add(grafico);
            panelGraf.Controls.Add(cmbGrafico);
            cuerpo.Controls.Add(panelGraf, 1, 0);

            Controls.Add(cuerpo);
            Controls.Add(indicadores);
            Controls.Add(filtros);

            CargarUsuarios();
            Consultar();
        }

        private Label Tarjeta(string titulo, string valor, Color color)
        {
            var p = new Panel { Width = 250, Height = 56, BackColor = Color.White, Margin = new Padding(0, 0, 12, 0) };
            var lbl = new Label { Text = valor, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = color, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 14, 0, 0) };
            var t = new Label { Text = titulo, Dock = DockStyle.Top, Height = 22, ForeColor = Estilo.Neutro, Padding = new Padding(10, 4, 0, 0) };
            var barra = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = color };
            // El control Fill se agrega primero para que WinForms lo acomode al final.
            p.Controls.Add(lbl);
            p.Controls.Add(t);
            p.Controls.Add(barra);
            return lbl;
        }

        private void CargarUsuarios()
        {
            try
            {
                var lista = new List<Usuario> { new Usuario { IdUsuario = 0, Nombre = "(Todos)" } };
                lista.AddRange(_usuarios.Listar());
                cmbUsuario.DataSource = lista;
                cmbUsuario.DisplayMember = "Nombre";
                cmbUsuario.ValueMember = "IdUsuario";
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }

        private void Consultar()
        {
            try
            {
                int idU = cmbUsuario.SelectedValue == null ? 0 : Convert.ToInt32(cmbUsuario.SelectedValue);
                string estado = cmbEstado.SelectedIndex <= 0 ? null : Convert.ToString(cmbEstado.SelectedItem);

                _datos = _bl.Reporte(idU == 0 ? (int?)null : idU, dtpDesde.Value, dtpHasta.Value, estado);
                grid.DataSource = _datos;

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

                // ----- indicadores resumidos -----
                int total = _datos.Rows.Count;
                int canceladas = _datos.AsEnumerable().Count(r => r.Field<string>("Estado") == "Cancelada");
                decimal ingresos = _datos.AsEnumerable()
                    .Where(r => r.Field<string>("Estado") != "Cancelada")
                    .Sum(r => r.Field<decimal>("Precio"));
                double pct = total == 0 ? 0 : canceladas * 100.0 / total;

                lblTotal.Text = total.ToString();
                lblCanceladas.Text = string.Format("{0} ({1:0.#}%)", canceladas, pct);
                lblIngresos.Text = ingresos.ToString("C2");

                ActualizarGrafico();
            }
            catch (Exception ex) { Estilo.MostrarError(ex); }
        }

        private void ActualizarGrafico()
        {
            if (_datos == null) return;
            IEnumerable<KeyValuePair<string, double>> datos;
            string titulo;
            if (cmbGrafico.SelectedIndex == 0)
            {
                titulo = "Reservas por servicio";
                datos = _datos.AsEnumerable()
                    .GroupBy(r => r.Field<string>("Servicio"))
                    .Select(g => new KeyValuePair<string, double>(g.Key, g.Count()));
            }
            else
            {
                titulo = "Confirmadas vs canceladas vs completadas";
                datos = new[] { "Confirmada", "Cancelada", "Completada" }
                    .Select(e => new KeyValuePair<string, double>(e, _datos.AsEnumerable().Count(r => r.Field<string>("Estado") == e)));
            }
            grafico.Establecer(titulo, datos);
        }
    }
}
