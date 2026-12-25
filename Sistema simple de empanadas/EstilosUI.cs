using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Sistema_simple_de_empanadas
{
    internal static class EstilosUI
    {
        public const string FormatoMoneda = "RD$ #,##0.00";
        public const string Tipografia = "Segoe UI";

        public static readonly Color Fondo = Color.FromArgb(0xF4, 0xF6, 0xF9);
        public static readonly Color Tarjeta = Color.FromArgb(0xFF, 0xFF, 0xFF);
        public static readonly Color Texto = Color.FromArgb(0x0F, 0x17, 0x2A);
        public static readonly Color TextoSecundario = Color.FromArgb(0x47, 0x55, 0x69);
        public static readonly Color Borde = Color.FromArgb(0xE2, 0xE8, 0xF0);
        public static readonly Color Grid = Color.FromArgb(0xE5, 0xE7, 0xEB);
        public static readonly Color FilaAlterna = Color.FromArgb(0xF8, 0xFA, 0xFC);
        public static readonly Color Encabezado = Color.FromArgb(0x1E, 0x29, 0x3B);
        public static readonly Color Seleccion = Color.FromArgb(0xDB, 0xEA, 0xFE);
        public static readonly Color Verde = Color.FromArgb(0x16, 0xA3, 0x4A);
        public static readonly Color VerdeHover = Color.FromArgb(0x15, 0x80, 0x3D);
        public static readonly Color Azul = Color.FromArgb(0x25, 0x63, 0xEB);
        public static readonly Color Gris = Color.FromArgb(0x64, 0x74, 0x8B);
        public static readonly Color GrisClaro = Color.FromArgb(0xE2, 0xE8, 0xF0);
        public static readonly Color TextoDeshabilitado = Color.FromArgb(0x94, 0xA3, 0xB8);
        public static readonly Color Rojo = Color.FromArgb(0xDC, 0x26, 0x26);
        public static readonly Color Ambar = Color.FromArgb(0xD9, 0x77, 0x06);
        public static readonly Color RojoClaro = Color.FromArgb(0xFE, 0xE2, 0xE2);
        public static readonly Color RojoClaroHover = Color.FromArgb(0xFE, 0xCA, 0xCA);
        public static readonly Color Pizarra = Color.FromArgb(0x33, 0x41, 0x55);
        public static readonly Color Destacado = Color.FromArgb(0xEF, 0xF6, 0xFF);

        public static Font Fuente(float tamano, FontStyle estilo = FontStyle.Regular) => new Font(Tipografia, tamano, estilo);

        public static string FormatearMoneda(decimal valor) => "RD$ " + valor.ToString("N2", CultureInfo.CurrentCulture);

        public static void AplicarEstilos(Control raiz)
        {
            if (raiz is Form formulario)
            {
                formulario.BackColor = Fondo;
                formulario.Font = Fuente(9F);
            }
            AplicarRecursivo(raiz.Controls);
        }

        private static void AplicarRecursivo(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                switch (control)
                {
                    case Button boton:
                        AplicarBotonPorNombre(boton);
                        break;
                    case DataGridView grid:
                        AplicarGrid(grid);
                        break;
                    case ListBox lista:
                        AplicarLista(lista);
                        break;
                    case TabPage pagina:
                        pagina.BackColor = Fondo;
                        pagina.Padding = new Padding(12);
                        break;
                    case TabControl tabControl:
                        tabControl.BackColor = Fondo;
                        break;
                    case TextBox entrada:
                        AplicarEntrada(entrada);
                        break;
                    case ComboBox combo:
                        AplicarEntrada(combo);
                        break;
                    case Label etiqueta:
                        AplicarEtiquetaPorNombre(etiqueta);
                        break;
                    case TableLayoutPanel tabla:
                        tabla.BackColor = EsTarjeta(tabla) ? Tarjeta : Fondo;
                        break;
                    case Panel panel:
                        if (panel.Name == "pnlTotal") panel.BackColor = Destacado;
                        else if (panel.Name == "pnlBotones") panel.BackColor = Fondo;
                        else panel.BackColor = Tarjeta;
                        break;
                }

                if (control.HasChildren) AplicarRecursivo(control.Controls);
            }
        }

        private static bool EsTarjeta(TableLayoutPanel tabla)
        {
            return tabla.Name is "tlpBusqueda" or "tlpCobro" or "tlpForm" or "tlpCatGestion"
                or "tlpCatBotones" or "tlpReportes" or "tlpCategorias" or "tlpProductos"
                or "tlpCatalogoContenido" or "tlpCategoriasContenido" or "tlpFiltros";
        }

        private static void AplicarEtiquetaPorNombre(Label etiqueta)
        {
            switch (etiqueta.Name)
            {
                case "lblTotal":
                    etiqueta.Font = Fuente(18F, FontStyle.Bold);
                    etiqueta.ForeColor = Texto;
                    etiqueta.TextAlign = ContentAlignment.MiddleCenter;
                    break;
                case "lblDevuelta":
                    etiqueta.Font = Fuente(9F, FontStyle.Bold);
                    etiqueta.ForeColor = TextoSecundario;
                    etiqueta.TextAlign = ContentAlignment.MiddleRight;
                    break;
                case "lblPeriodo":
                case "lblreporte":
                case "lblHintEfectivo":
                    etiqueta.Font = Fuente(8F);
                    etiqueta.ForeColor = TextoSecundario;
                    etiqueta.TextAlign = ContentAlignment.MiddleLeft;
                    break;
                case "lblFormularioTitulo":
                case "lblCatalogoTitulo":
                case "label2":
                    etiqueta.Font = Fuente(11F, FontStyle.Bold);
                    etiqueta.ForeColor = Texto;
                    etiqueta.TextAlign = ContentAlignment.MiddleLeft;
                    break;
                case "lblNombre":
                case "label1":
                case "lblPrecio":
                case "lblStock":
                    etiqueta.Font = Fuente(9F, FontStyle.Bold);
                    etiqueta.ForeColor = Texto;
                    etiqueta.TextAlign = ContentAlignment.MiddleLeft;
                    break;
                default:
                    bool titulo = etiqueta.Name.StartsWith("lbl", StringComparison.Ordinal)
                        && !etiqueta.Name.Equals("lblreporte", StringComparison.Ordinal);
                    etiqueta.Font = Fuente(titulo ? 10F : 9F, titulo ? FontStyle.Bold : FontStyle.Regular);
                    etiqueta.ForeColor = titulo ? Texto : TextoSecundario;
                    etiqueta.TextAlign = ContentAlignment.MiddleLeft;
                    break;
            }
            etiqueta.AutoSize = false;
            etiqueta.BackColor = Color.Transparent;
        }

        private static void AplicarBotonPorNombre(Button boton)
        {
            Color fondo;
            Color texto;
            float tamano = 9F;

            switch (boton.Name)
            {
                case "btnCobrar":
                    fondo = Verde;
                    texto = Tarjeta;
                    tamano = 11F;
                    break;
                case "btnGuardar":
                case "btnActualizar":
                case "btnAgregarCategoria":
                case "btnFiltrar":
                    fondo = Azul;
                    texto = Tarjeta;
                    break;
                case "btnInhabilitar":
                    fondo = Rojo;
                    texto = Tarjeta;
                    break;
                case "btnVaciarCarrito":
                    fondo = RojoClaro;
                    texto = Rojo;
                    break;
                case "btnTodos":
                case "btnReporteDiario":
                case "btnCerrar":
                    fondo = Pizarra;
                    texto = Tarjeta;
                    break;
                case "btnHistorial":
                    fondo = Pizarra;
                    texto = Tarjeta;
                    break;
                case "Limpiar":
                    fondo = Color.FromArgb(0xD8, 0xE0, 0xEA);
                    texto = TextoSecundario;
                    break;
                default:
                    fondo = GrisClaro;
                    texto = TextoSecundario;
                    break;
            }

            AplicarBoton(boton, fondo, texto, tamano, true);
        }

        public static void AplicarTarjeta(Panel panel, Padding? padding = null)
        {
            panel.BackColor = Tarjeta;
            panel.BorderStyle = BorderStyle.None;
            panel.Padding = padding ?? new Padding(12);
        }

        public static void AplicarEntrada(TextBox entrada)
        {
            entrada.BackColor = Tarjeta;
            entrada.ForeColor = Texto;
            entrada.Font = Fuente(10F);
            entrada.BorderStyle = BorderStyle.FixedSingle;
        }

        public static void AplicarEntrada(ComboBox entrada)
        {
            entrada.BackColor = Tarjeta;
            entrada.ForeColor = Texto;
            entrada.Font = Fuente(10F);
            entrada.FlatStyle = FlatStyle.Standard;
        }

        public static void AplicarLista(ListBox lista)
        {
            lista.BackColor = Tarjeta;
            lista.ForeColor = Texto;
            lista.Font = Fuente(10F);
            lista.BorderStyle = BorderStyle.None;
            lista.IntegralHeight = false;
            lista.ItemHeight = 24;
            lista.SelectionMode = SelectionMode.One;
            lista.DrawMode = DrawMode.OwnerDrawFixed;
            lista.DrawItem -= DibujarItemLista;
            lista.DrawItem += DibujarItemLista;
        }

        private static void DibujarItemLista(object? sender, DrawItemEventArgs e)
        {
            if (sender is not ListBox lista || e.Index < 0) return;
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;
            using (Brush fondo = new SolidBrush(seleccionado ? Seleccion : Tarjeta))
            {
                e.Graphics.FillRectangle(fondo, e.Bounds);
            }
            TextRenderer.DrawText(
                e.Graphics,
                lista.Items[e.Index]?.ToString() ?? string.Empty,
                Fuente(10F, seleccionado ? FontStyle.Bold : FontStyle.Regular),
                e.Bounds,
                seleccionado ? Texto : TextoSecundario,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.EndEllipsis);
        }

        private sealed class PaletaBoton
        {
            public Color Fondo;
            public Color Texto;
            public PaletaBoton(Color fondo, Color texto)
            {
                Fondo = fondo;
                Texto = texto;
            }
        }

        public static void AplicarBoton(Button boton, Color fondo, Color? texto = null, float tamano = 9F, bool negrita = false)
        {
            Color colorTexto = texto ?? Tarjeta;
            boton.Tag = new PaletaBoton(fondo, colorTexto);
            boton.UseVisualStyleBackColor = false;
            boton.FlatStyle = FlatStyle.Flat;
            if (boton.Name == "Limpiar")
            {
                boton.FlatAppearance.BorderSize = 1;
                boton.FlatAppearance.BorderColor = Color.FromArgb(0xCB, 0xD5, 0xE1);
            }
            else
            {
                boton.FlatAppearance.BorderSize = 0;
            }
            boton.BackColor = fondo;
            boton.ForeColor = colorTexto;
            boton.Font = Fuente(tamano, negrita ? FontStyle.Bold : FontStyle.Regular);
            boton.Cursor = boton.Enabled ? Cursors.Hand : Cursors.Default;
            boton.TextAlign = ContentAlignment.MiddleCenter;
            boton.AutoEllipsis = false;

            boton.EnabledChanged -= Boton_EnabledChanged;
            boton.EnabledChanged += Boton_EnabledChanged;
            boton.MouseEnter -= Boton_MouseEnter;
            boton.MouseEnter += Boton_MouseEnter;
            boton.MouseLeave -= Boton_MouseLeave;
            boton.MouseLeave += Boton_MouseLeave;
            if (!boton.Enabled) Boton_EnabledChanged(boton, EventArgs.Empty);
        }

        public static void ActualizarPaletaBoton(Button boton, Color fondo, Color? texto = null)
        {
            Color colorTexto = texto ?? Tarjeta;
            boton.Tag = new PaletaBoton(fondo, colorTexto);
            if (boton.Enabled)
            {
                boton.BackColor = fondo;
                boton.ForeColor = colorTexto;
                boton.Cursor = Cursors.Hand;
            }
            else
            {
                boton.BackColor = GrisClaro;
                boton.ForeColor = TextoDeshabilitado;
                boton.Cursor = Cursors.Default;
            }
        }

        private static PaletaBoton? ObtenerPaleta(Button boton) => boton.Tag as PaletaBoton;

        private static void Boton_EnabledChanged(object? sender, EventArgs e)
        {
            if (sender is not Button boton) return;
            PaletaBoton? paleta = ObtenerPaleta(boton);
            if (paleta == null) return;
            if (boton.Enabled)
            {
                boton.BackColor = paleta.Fondo;
                boton.ForeColor = paleta.Texto;
                boton.Cursor = Cursors.Hand;
            }
            else
            {
                boton.BackColor = GrisClaro;
                boton.ForeColor = TextoDeshabilitado;
                boton.Cursor = Cursors.Default;
            }
        }

        private static void Boton_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is not Button boton || !boton.Enabled) return;
            PaletaBoton? paleta = ObtenerPaleta(boton);
            if (paleta == null) return;
            boton.BackColor = ControlPaint.Dark(paleta.Fondo, 0.08F);
        }

        private static void Boton_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is not Button boton) return;
            PaletaBoton? paleta = ObtenerPaleta(boton);
            if (paleta == null) return;
            boton.BackColor = boton.Enabled ? paleta.Fondo : GrisClaro;
        }

        public static void AplicarGrid(DataGridView grid)
        {
            grid.BackgroundColor = Tarjeta;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Grid;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Encabezado;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Tarjeta;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Encabezado;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Tarjeta;
            grid.ColumnHeadersDefaultCellStyle.Font = Fuente(9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.DefaultCellStyle.BackColor = Tarjeta;
            grid.DefaultCellStyle.ForeColor = Texto;
            grid.DefaultCellStyle.SelectionBackColor = Seleccion;
            grid.DefaultCellStyle.SelectionForeColor = Texto;
            grid.DefaultCellStyle.Font = Fuente(9F);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Seleccion;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Texto;

            foreach (DataGridViewColumn columna in grid.Columns)
            {
                if (columna is DataGridViewButtonColumn botonColumna)
                {
                    if (botonColumna.Name == "btnAgregarCol")
                        AplicarBotonCelda(botonColumna, Verde, Tarjeta, "Vender", 92);
                    else if (botonColumna.Name == "btnEliminarCol")
                        AplicarBotonCelda(botonColumna, RojoClaro, Rojo, "−", 58);
                }
            }

            ConectarEventosBotonCelda(grid);
            grid.CellFormatting -= CeldasStock_CellFormatting;
            grid.CellFormatting += CeldasStock_CellFormatting;
        }

        private static (DataGridView Grid, int Fila, int Columna)? _celdaBotonHover;

        private static void ConectarEventosBotonCelda(DataGridView grid)
        {
            grid.CellFormatting -= CeldasBoton_CellFormatting;
            grid.CellFormatting += CeldasBoton_CellFormatting;
            grid.CellMouseEnter -= GridBotonCell_MouseEnter;
            grid.CellMouseEnter += GridBotonCell_MouseEnter;
            grid.CellMouseLeave -= GridBotonCell_MouseLeave;
            grid.CellMouseLeave += GridBotonCell_MouseLeave;
            grid.MouseLeave -= Grid_MouseLeave;
            grid.MouseLeave += Grid_MouseLeave;
        }

        private static void GridBotonCell_MouseEnter(object? sender, DataGridViewCellEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (grid.Columns[e.ColumnIndex] is not DataGridViewButtonColumn) return;
            if (!EsBotonGestion(grid.Columns[e.ColumnIndex].Name)) return;
            _celdaBotonHover = (grid, e.RowIndex, e.ColumnIndex);
            grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
        }

        private static void GridBotonCell_MouseLeave(object? sender, DataGridViewCellEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (_celdaBotonHover.HasValue
                && _celdaBotonHover.Value.Grid == grid
                && _celdaBotonHover.Value.Fila == e.RowIndex
                && _celdaBotonHover.Value.Columna == e.ColumnIndex)
            {
                _celdaBotonHover = null;
            }
            grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
        }

        private static void Grid_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is not DataGridView grid || !_celdaBotonHover.HasValue) return;
            if (_celdaBotonHover.Value.Grid != grid) return;
            (int fila, int columna) = (_celdaBotonHover.Value.Fila, _celdaBotonHover.Value.Columna);
            _celdaBotonHover = null;
            if (fila >= 0 && fila < grid.Rows.Count && columna >= 0 && columna < grid.Columns.Count)
                grid.InvalidateCell(columna, fila);
        }

        private static bool EsBotonGestion(string nombre) => nombre is "btnAgregarCol" or "btnEliminarCol";

        private static void CeldasStock_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (grid.Columns[e.ColumnIndex].DataPropertyName != "Stock") return;

            DataGridViewCellStyle? estilo = e.CellStyle;
            if (estilo == null) return;

            estilo.Alignment = DataGridViewContentAlignment.MiddleCenter;
            bool tieneControlaStock = false;
            for (int i = 0; i < grid.Columns.Count; i++)
            {
                if (grid.Columns[i].DataPropertyName == "ControlaStock")
                {
                    tieneControlaStock = true;
                    break;
                }
            }

            if (tieneControlaStock && e.RowIndex < grid.Rows.Count)
            {
                DataGridViewRow fila = grid.Rows[e.RowIndex];
                int controlaStock = 0;
                if (fila.DataBoundItem is DataRowView vista && vista.Row.Table.Columns.Contains("ControlaStock"))
                {
                    object valor = vista.Row["ControlaStock"];
                    if (valor != null && valor != DBNull.Value)
                        int.TryParse(Convert.ToString(valor, CultureInfo.InvariantCulture), out controlaStock);
                }
                else
                {
                    for (int i = 0; i < fila.Cells.Count; i++)
                    {
                        DataGridViewCell celda = fila.Cells[i];
                        if (celda.OwningColumn?.DataPropertyName != "ControlaStock") continue;
                        if (celda.Value != null && celda.Value != DBNull.Value)
                            int.TryParse(Convert.ToString(celda.Value, CultureInfo.InvariantCulture), out controlaStock);
                        break;
                    }
                }

                if (controlaStock == 0)
                {
                    e.Value = "—";
                    e.FormattingApplied = true;
                    estilo.ForeColor = Texto;
                    estilo.SelectionForeColor = Texto;
                    return;
                }
            }

            if (e.Value == null || e.Value == DBNull.Value) return;
            if (!int.TryParse(Convert.ToString(e.Value, CultureInfo.InvariantCulture), out int stock)) return;

            Color color = Texto;
            if (stock <= 0) color = Rojo;
            else if (stock <= 5) color = Ambar;

            estilo.ForeColor = color;
            estilo.SelectionForeColor = color;
        }

        public static void AplicarBotonCelda(DataGridViewButtonColumn columna, Color fondo, Color texto, string simbolo, int ancho)
        {
            columna.FlatStyle = FlatStyle.Flat;
            columna.UseColumnTextForButtonValue = true;
            columna.Text = simbolo;
            columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            columna.Width = ancho >= 2 ? ancho : 2;
            columna.DefaultCellStyle.BackColor = fondo;
            columna.DefaultCellStyle.SelectionBackColor = fondo;
            columna.DefaultCellStyle.ForeColor = texto;
            columna.DefaultCellStyle.SelectionForeColor = texto;
            columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            columna.DefaultCellStyle.Font = Fuente(9F, FontStyle.Bold);
            columna.DefaultCellStyle.Padding = new Padding(2);

            if (columna.DataGridView is DataGridView grid)
                ConectarEventosBotonCelda(grid);
        }

        private static void CeldasBoton_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (grid.Columns[e.ColumnIndex] is not DataGridViewButtonColumn boton) return;
            if (!EsBotonGestion(boton.Name)) return;

            DataGridViewCellStyle? estilo = e.CellStyle;
            if (estilo == null) return;

            bool hover = _celdaBotonHover.HasValue
                && _celdaBotonHover.Value.Grid == grid
                && _celdaBotonHover.Value.Fila == e.RowIndex
                && _celdaBotonHover.Value.Columna == e.ColumnIndex;

            Color fondo;
            Color texto;
            if (boton.Name == "btnAgregarCol")
            {
                fondo = hover ? VerdeHover : Verde;
                texto = Tarjeta;
            }
            else
            {
                fondo = hover ? RojoClaroHover : RojoClaro;
                texto = Rojo;
            }

            estilo.BackColor = fondo;
            estilo.SelectionBackColor = fondo;
            estilo.ForeColor = texto;
            estilo.SelectionForeColor = texto;
            estilo.Alignment = DataGridViewContentAlignment.MiddleCenter;
            estilo.Font = Fuente(9F, FontStyle.Bold);
        }
    }
}
