using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace InventarioProductos
{
    // ==================== FORMULARIO ====================
    public partial class Form1 : Form
    {
        private readonly RepositorioInventario servicio = new RepositorioInventario();

        private TextBox txtId, txtProducto, txtPrecio, txtStock;
        private DataGridView dgvProductos;

        public Form1()
        {
            InitializeComponent();
            CrearControles();
            Ejecutar(MostrarTodos);
        }

        // ---------- Diseño ----------
        private void CrearControles()
        {
            Text = "Inventario de Productos";
            ClientSize = new Size(715, 470);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Título
            var lblTitulo = new Label
            {
                Text = "SISTEMA DE INVENTARIO DE PRODUCTOS",
                Font = new Font("Arial", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 140),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 30),
                Size = new Size(715, 30)
            };
            Controls.Add(lblTitulo);

            // Cuadro "Datos del producto"
            var grpDatos = new GroupBox
            {
                Text = "Datos del producto",
                Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold),
                Location = new Point(20, 75),
                Size = new Size(670, 125)
            };
            Controls.Add(grpDatos);

            var normal = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular);

            grpDatos.Controls.Add(new Label { Text = "ID:", Font = normal, Location = new Point(20, 38), AutoSize = true });
            txtId = new TextBox { Font = normal, Location = new Point(85, 35), Width = 95 };
            grpDatos.Controls.Add(txtId);

            grpDatos.Controls.Add(new Label { Text = "Producto:", Font = normal, Location = new Point(200, 38), AutoSize = true });
            txtProducto = new TextBox { Font = normal, Location = new Point(270, 30), Width = 200 };
            grpDatos.Controls.Add(txtProducto);

            grpDatos.Controls.Add(new Label { Text = "Precio:", Font = normal, Location = new Point(20, 80), AutoSize = true });
            txtPrecio = new TextBox { Font = normal, Location = new Point(85, 77), Width = 95 };
            grpDatos.Controls.Add(txtPrecio);

            grpDatos.Controls.Add(new Label { Text = "Stock:", Font = normal, Location = new Point(200, 80), AutoSize = true });
            txtStock = new TextBox { Font = normal, Location = new Point(270, 74), Width = 95 };
            grpDatos.Controls.Add(txtStock);

            // Botones
            AgregarBoton("Registrar", 22, 218, 95, (s, e) => Ejecutar(Registrar));
            AgregarBoton("Buscar por ID", 125, 218, 95, (s, e) => Ejecutar(BuscarPorId));
            AgregarBoton("Actualizar precio", 228, 218, 110, (s, e) => Ejecutar(ActualizarPrecio));
            AgregarBoton("Actualizar stock", 346, 218, 110, (s, e) => Ejecutar(ActualizarStock));
            AgregarBoton("Eliminar", 464, 214, 95, (s, e) => Ejecutar(Eliminar));
            AgregarBoton("Limpiar", 570, 214, 95, (s, e) => Limpiar());
            AgregarBoton("Mostrar todos los productos", 22, 258, 197, (s, e) => Ejecutar(MostrarTodos));

            // Tabla
            dgvProductos = new DataGridView
            {
                Location = new Point(22, 290),
                Size = new Size(666, 160),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                AutoGenerateColumns = false
            };
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "id", HeaderText = "ID" });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Producto", HeaderText = "Producto" });
            var colPrecio = new DataGridViewTextBoxColumn { DataPropertyName = "Precio", HeaderText = "Precio" };
            colPrecio.DefaultCellStyle.Format = "N2";
            dgvProductos.Columns.Add(colPrecio);
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Stock", HeaderText = "Stock" });
            dgvProductos.CellClick += (s, e) => CargarFila();
            Controls.Add(dgvProductos);
        }

        private void AgregarBoton(string texto, int x, int y, int ancho, EventHandler clic)
        {
            var b = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(ancho, 28),
                Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold),
                BackColor = Color.FromArgb(200, 210, 230),
                UseVisualStyleBackColor = false
            };
            b.Click += clic;
            Controls.Add(b);
        }

        // ---------- Operaciones ----------
        private void Registrar()
        {
            string nombre = txtProducto.Text.Trim();
            decimal precio;
            int stock;

            if (nombre == "") { Aviso("Escribe el nombre del producto."); return; }
            if (!LeerPrecio(out precio)) return;
            if (!LeerStock(out stock)) return;

            var p = new Productos { Producto = nombre, Precio = precio, Stock = stock };
            servicio.Registrar(p);

            MostrarTodos();
            Limpiar();
            Aviso("Producto registrado con ID " + p.id + ".");
        }

        private void BuscarPorId()
        {
            int id;
            if (!LeerId(out id)) return;

            var p = servicio.BuscarPorId(id);
            if (p == null) { Aviso("No existe un producto con ID " + id + "."); return; }

            dgvProductos.DataSource = new List<Productos> { p };
            MostrarEnCampos(p);
        }

        private void ActualizarPrecio()
        {
            int id;
            decimal precio;
            if (!LeerId(out id)) return;
            if (!LeerPrecio(out precio)) return;

            if (!servicio.ActualizarPrecio(id, precio)) { Aviso("No existe un producto con ID " + id + "."); return; }

            MostrarTodos();
            Aviso("Precio actualizado.");
        }

        private void ActualizarStock()
        {
            int id, stock;
            if (!LeerId(out id)) return;
            if (!LeerStock(out stock)) return;

            if (!servicio.ActualizarStock(id, stock)) { Aviso("No existe un producto con ID " + id + "."); return; }

            MostrarTodos();
            Aviso("Stock actualizado.");
        }

        private void Eliminar()
        {
            int id;
            if (!LeerId(out id)) return;

            if (MessageBox.Show("¿Seguro que desea eliminar el producto con ID " + id + "?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (!servicio.Eliminar(id)) { Aviso("No existe un producto con ID " + id + "."); return; }

            MostrarTodos();
            Limpiar();
            Aviso("Producto eliminado.");
        }

        private void MostrarTodos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = servicio.MostrarTodos();
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtId.Focus();
        }

        // ---------- Ayudantes ----------
        private void CargarFila()
        {
            if (dgvProductos.CurrentRow == null) return;
            var p = dgvProductos.CurrentRow.DataBoundItem as Productos;
            if (p != null) MostrarEnCampos(p);
        }

        private void MostrarEnCampos(Productos p)
        {
            txtId.Text = p.id.ToString();
            txtProducto.Text = p.Producto;
            txtPrecio.Text = p.Precio.ToString("0.00");
            txtStock.Text = p.Stock.ToString();
        }

        private bool LeerId(out int id)
        {
            if (!int.TryParse(txtId.Text.Trim(), out id) || id <= 0)
            {
                Aviso("Escriba un ID válido.");
                return false;
            }
            return true;
        }

        private bool LeerPrecio(out decimal precio)
        {
            string t = txtPrecio.Text.Trim();
            if ((decimal.TryParse(t, NumberStyles.Number, CultureInfo.CurrentCulture, out precio) ||
                 decimal.TryParse(t, NumberStyles.Number, CultureInfo.InvariantCulture, out precio)) && precio >= 0)
                return true;

            Aviso("Escriba un precio válido.");
            return false;
        }

        private bool LeerStock(out int stock)
        {
            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0)
            {
                Aviso("Escriba un stock válido.");
                return false;
            }
            return true;
        }

        private void Ejecutar(Action accion)
        {
            try
            {
                accion();
            }
            catch (Exception ex)
            {
                while (ex.InnerException != null) ex = ex.InnerException;
                MessageBox.Show("Error con la base de datos:\n\n" + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void Aviso(string msg)
        {
            MessageBox.Show(msg, "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}