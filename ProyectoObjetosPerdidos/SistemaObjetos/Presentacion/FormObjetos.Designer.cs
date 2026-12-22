namespace SistemaObjetos.Presentacion
{
    partial class FormObjetos
    {
        /// <summary>Variable del diseñador necesaria.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Limpiar los recursos que se estén usando.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            tlpRaiz = new System.Windows.Forms.TableLayoutPanel();
            flpFiltros = new System.Windows.Forms.FlowLayoutPanel();
            lblBuscar = new System.Windows.Forms.Label();
            txtBuscar = new System.Windows.Forms.TextBox();
            lblFiltroCat = new System.Windows.Forms.Label();
            cmbFiltroCat = new System.Windows.Forms.ComboBox();
            lblFiltroEstado = new System.Windows.Forms.Label();
            cmbFiltroEstado = new System.Windows.Forms.ComboBox();
            lblDesde = new System.Windows.Forms.Label();
            dtpDesde = new System.Windows.Forms.DateTimePicker();
            lblHasta = new System.Windows.Forms.Label();
            dtpHasta = new System.Windows.Forms.DateTimePicker();
            grid = new System.Windows.Forms.DataGridView();
            colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colCat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colMarca = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colLugar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colProp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            grpDetalle = new System.Windows.Forms.GroupBox();
            tlpDetalle = new System.Windows.Forms.TableLayoutPanel();
            lblDesc = new System.Windows.Forms.Label();
            txtDesc = new System.Windows.Forms.TextBox();
            lblCat = new System.Windows.Forms.Label();
            cmbCat = new System.Windows.Forms.ComboBox();
            lblColor = new System.Windows.Forms.Label();
            cmbColor = new System.Windows.Forms.ComboBox();
            lblMarca = new System.Windows.Forms.Label();
            txtMarca = new System.Windows.Forms.TextBox();
            lblLugar = new System.Windows.Forms.Label();
            txtLugar = new System.Windows.Forms.TextBox();
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblProp = new System.Windows.Forms.Label();
            cmbProp = new System.Windows.Forms.ComboBox();
            lblEstado = new System.Windows.Forms.Label();
            cmbEstado = new System.Windows.Forms.ComboBox();
            lblFoto = new System.Windows.Forms.Label();
            pnlFoto = new System.Windows.Forms.Panel();
            txtFoto = new System.Windows.Forms.TextBox();
            btnFoto = new System.Windows.Forms.Button();
            picFoto = new System.Windows.Forms.PictureBox();
            flpBotones = new System.Windows.Forms.FlowLayoutPanel();
            btnNuevo = new System.Windows.Forms.Button();
            btnGuardar = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            tlpRaiz.SuspendLayout();
            flpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            grpDetalle.SuspendLayout();
            tlpDetalle.SuspendLayout();
            pnlFoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            flpBotones.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRaiz
            // 
            tlpRaiz.ColumnCount = 1;
            tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRaiz.Controls.Add(flpFiltros, 0, 0);
            tlpRaiz.Controls.Add(grid, 0, 1);
            tlpRaiz.Controls.Add(grpDetalle, 0, 2);
            tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpRaiz.Location = new System.Drawing.Point(0, 0);
            tlpRaiz.Name = "tlpRaiz";
            tlpRaiz.Padding = new System.Windows.Forms.Padding(12);
            tlpRaiz.RowCount = 3;
            tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            tlpRaiz.Size = new System.Drawing.Size(1084, 721);
            tlpRaiz.TabIndex = 0;
            // 
            // flpFiltros
            // 
            flpFiltros.Controls.Add(lblBuscar);
            flpFiltros.Controls.Add(txtBuscar);
            flpFiltros.Controls.Add(lblFiltroCat);
            flpFiltros.Controls.Add(cmbFiltroCat);
            flpFiltros.Controls.Add(lblFiltroEstado);
            flpFiltros.Controls.Add(cmbFiltroEstado);
            flpFiltros.Controls.Add(lblDesde);
            flpFiltros.Controls.Add(dtpDesde);
            flpFiltros.Controls.Add(lblHasta);
            flpFiltros.Controls.Add(dtpHasta);
            flpFiltros.Dock = System.Windows.Forms.DockStyle.Fill;
            flpFiltros.Location = new System.Drawing.Point(15, 15);
            flpFiltros.Name = "flpFiltros";
            flpFiltros.Size = new System.Drawing.Size(1054, 42);
            flpFiltros.TabIndex = 0;
            flpFiltros.WrapContents = false;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new System.Drawing.Point(8, 8);
            lblBuscar.Margin = new System.Windows.Forms.Padding(8, 8, 2, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new System.Drawing.Size(52, 19);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new System.Drawing.Point(65, 3);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new System.Drawing.Size(200, 25);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += Filtros_Changed;
            // 
            // lblFiltroCat
            // 
            lblFiltroCat.AutoSize = true;
            lblFiltroCat.Location = new System.Drawing.Point(276, 8);
            lblFiltroCat.Margin = new System.Windows.Forms.Padding(8, 8, 2, 0);
            lblFiltroCat.Name = "lblFiltroCat";
            lblFiltroCat.Size = new System.Drawing.Size(71, 19);
            lblFiltroCat.TabIndex = 2;
            lblFiltroCat.Text = "Categoría:";
            // 
            // cmbFiltroCat
            // 
            cmbFiltroCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbFiltroCat.FormattingEnabled = true;
            cmbFiltroCat.Items.AddRange(new object[] { "(Todas)", "Electrónico", "Documento", "Billetera", "Llaves", "Mochila o bolso", "Ropa", "Útiles", "Botella", "Otro" });
            cmbFiltroCat.Location = new System.Drawing.Point(352, 3);
            cmbFiltroCat.Name = "cmbFiltroCat";
            cmbFiltroCat.Size = new System.Drawing.Size(140, 25);
            cmbFiltroCat.TabIndex = 3;
            cmbFiltroCat.SelectedIndexChanged += Filtros_Changed;
            // 
            // lblFiltroEstado
            // 
            lblFiltroEstado.AutoSize = true;
            lblFiltroEstado.Location = new System.Drawing.Point(503, 8);
            lblFiltroEstado.Margin = new System.Windows.Forms.Padding(8, 8, 2, 0);
            lblFiltroEstado.Name = "lblFiltroEstado";
            lblFiltroEstado.Size = new System.Drawing.Size(53, 19);
            lblFiltroEstado.TabIndex = 4;
            lblFiltroEstado.Text = "Estado:";
            // 
            // cmbFiltroEstado
            // 
            cmbFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbFiltroEstado.FormattingEnabled = true;
            cmbFiltroEstado.Items.AddRange(new object[] { "(Todos)", "Encontrado", "En custodia", "Entregado" });
            cmbFiltroEstado.Location = new System.Drawing.Point(561, 3);
            cmbFiltroEstado.Name = "cmbFiltroEstado";
            cmbFiltroEstado.Size = new System.Drawing.Size(120, 25);
            cmbFiltroEstado.TabIndex = 5;
            cmbFiltroEstado.SelectedIndexChanged += Filtros_Changed;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new System.Drawing.Point(692, 8);
            lblDesde.Margin = new System.Windows.Forms.Padding(8, 8, 2, 0);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new System.Drawing.Size(50, 19);
            lblDesde.TabIndex = 6;
            lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.Checked = false;
            dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDesde.Location = new System.Drawing.Point(747, 3);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.ShowCheckBox = true;
            dtpDesde.Size = new System.Drawing.Size(120, 25);
            dtpDesde.TabIndex = 7;
            dtpDesde.ValueChanged += Filtros_Changed;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new System.Drawing.Point(878, 8);
            lblHasta.Margin = new System.Windows.Forms.Padding(8, 8, 2, 0);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new System.Drawing.Size(47, 19);
            lblHasta.TabIndex = 8;
            lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.Checked = false;
            dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpHasta.Location = new System.Drawing.Point(930, 3);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.ShowCheckBox = true;
            dtpHasta.Size = new System.Drawing.Size(120, 25);
            dtpHasta.TabIndex = 9;
            dtpHasta.ValueChanged += Filtros_Changed;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(242, 244, 247);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(214, 224, 245);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(27, 63, 148);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(27, 63, 148);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colDesc, colCat, colColor, colMarca, colLugar, colFecha, colEstado, colProp });
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(214, 224, 245);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            grid.DefaultCellStyle = dataGridViewCellStyle3;
            grid.Dock = System.Windows.Forms.DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            grid.Location = new System.Drawing.Point(15, 63);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new System.Drawing.Size(1054, 303);
            grid.TabIndex = 1;
            grid.SelectionChanged += grid_SelectionChanged;
            // 
            // colId
            // 
            colId.FillWeight = 30F;
            colId.HeaderText = "N°";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colDesc
            // 
            colDesc.FillWeight = 150F;
            colDesc.HeaderText = "Descripción";
            colDesc.Name = "colDesc";
            colDesc.ReadOnly = true;
            // 
            // colCat
            // 
            colCat.HeaderText = "Categoría";
            colCat.Name = "colCat";
            colCat.ReadOnly = true;
            // 
            // colColor
            // 
            colColor.HeaderText = "Color";
            colColor.Name = "colColor";
            colColor.ReadOnly = true;
            // 
            // colMarca
            // 
            colMarca.HeaderText = "Marca";
            colMarca.Name = "colMarca";
            colMarca.ReadOnly = true;
            // 
            // colLugar
            // 
            colLugar.HeaderText = "Lugar";
            colLugar.Name = "colLugar";
            colLugar.ReadOnly = true;
            // 
            // colFecha
            // 
            colFecha.HeaderText = "Fecha";
            colFecha.Name = "colFecha";
            colFecha.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            // 
            // colProp
            // 
            colProp.HeaderText = "Propietario";
            colProp.Name = "colProp";
            colProp.ReadOnly = true;
            // 
            // grpDetalle
            // 
            grpDetalle.Controls.Add(tlpDetalle);
            grpDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            grpDetalle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            grpDetalle.Location = new System.Drawing.Point(15, 372);
            grpDetalle.Name = "grpDetalle";
            grpDetalle.Size = new System.Drawing.Size(1054, 334);
            grpDetalle.TabIndex = 2;
            grpDetalle.TabStop = false;
            grpDetalle.Text = "Datos del objeto";
            // 
            // tlpDetalle
            // 
            tlpDetalle.ColumnCount = 4;
            tlpDetalle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            tlpDetalle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpDetalle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            tlpDetalle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlpDetalle.Controls.Add(lblDesc, 0, 0);
            tlpDetalle.Controls.Add(txtDesc, 1, 0);
            tlpDetalle.Controls.Add(lblCat, 2, 0);
            tlpDetalle.Controls.Add(cmbCat, 3, 0);
            tlpDetalle.Controls.Add(lblColor, 0, 1);
            tlpDetalle.Controls.Add(cmbColor, 1, 1);
            tlpDetalle.Controls.Add(lblMarca, 2, 1);
            tlpDetalle.Controls.Add(txtMarca, 3, 1);
            tlpDetalle.Controls.Add(lblLugar, 0, 2);
            tlpDetalle.Controls.Add(txtLugar, 1, 2);
            tlpDetalle.Controls.Add(lblFecha, 2, 2);
            tlpDetalle.Controls.Add(dtpFecha, 3, 2);
            tlpDetalle.Controls.Add(lblProp, 0, 3);
            tlpDetalle.Controls.Add(cmbProp, 1, 3);
            tlpDetalle.Controls.Add(lblEstado, 2, 3);
            tlpDetalle.Controls.Add(cmbEstado, 3, 3);
            tlpDetalle.Controls.Add(lblFoto, 0, 4);
            tlpDetalle.Controls.Add(pnlFoto, 1, 4);
            tlpDetalle.Controls.Add(flpBotones, 0, 5);
            tlpDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpDetalle.Location = new System.Drawing.Point(3, 21);
            tlpDetalle.Name = "tlpDetalle";
            tlpDetalle.Padding = new System.Windows.Forms.Padding(8);
            tlpDetalle.RowCount = 6;
            tlpDetalle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            tlpDetalle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            tlpDetalle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            tlpDetalle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            tlpDetalle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            tlpDetalle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpDetalle.Size = new System.Drawing.Size(1048, 310);
            tlpDetalle.TabIndex = 0;
            // 
            // lblDesc
            // 
            lblDesc.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblDesc.AutoSize = true;
            lblDesc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblDesc.Location = new System.Drawing.Point(11, 15);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new System.Drawing.Size(89, 19);
            lblDesc.TabIndex = 0;
            lblDesc.Text = "Descripción *";
            // 
            // txtDesc
            // 
            txtDesc.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtDesc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtDesc.Location = new System.Drawing.Point(121, 12);
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new System.Drawing.Size(400, 25);
            txtDesc.TabIndex = 1;
            // 
            // lblCat
            // 
            lblCat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblCat.AutoSize = true;
            lblCat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblCat.Location = new System.Drawing.Point(527, 15);
            lblCat.Name = "lblCat";
            lblCat.Size = new System.Drawing.Size(78, 19);
            lblCat.TabIndex = 2;
            lblCat.Text = "Categoría *";
            // 
            // cmbCat
            // 
            cmbCat.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cmbCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbCat.FormattingEnabled = true;
            cmbCat.Items.AddRange(new object[] { "Electrónico", "Documento", "Billetera", "Llaves", "Mochila o bolso", "Ropa", "Útiles", "Botella", "Otro" });
            cmbCat.Location = new System.Drawing.Point(637, 11);
            cmbCat.Name = "cmbCat";
            cmbCat.Size = new System.Drawing.Size(400, 25);
            cmbCat.TabIndex = 3;
            // 
            // lblColor
            // 
            lblColor.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblColor.AutoSize = true;
            lblColor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblColor.Location = new System.Drawing.Point(11, 49);
            lblColor.Name = "lblColor";
            lblColor.Size = new System.Drawing.Size(42, 19);
            lblColor.TabIndex = 4;
            lblColor.Text = "Color";
            // 
            // cmbColor
            // 
            cmbColor.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cmbColor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbColor.FormattingEnabled = true;
            cmbColor.Items.AddRange(new object[] { "Negro", "Blanco", "Gris", "Azul", "Rojo", "Verde", "Amarillo", "Café", "Otro" });
            cmbColor.Location = new System.Drawing.Point(121, 45);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new System.Drawing.Size(400, 25);
            cmbColor.TabIndex = 5;
            // 
            // lblMarca
            // 
            lblMarca.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblMarca.AutoSize = true;
            lblMarca.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblMarca.Location = new System.Drawing.Point(527, 49);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new System.Drawing.Size(47, 19);
            lblMarca.TabIndex = 6;
            lblMarca.Text = "Marca";
            // 
            // txtMarca
            // 
            txtMarca.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtMarca.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtMarca.Location = new System.Drawing.Point(637, 46);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new System.Drawing.Size(400, 25);
            txtMarca.TabIndex = 7;
            // 
            // lblLugar
            // 
            lblLugar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblLugar.AutoSize = true;
            lblLugar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblLugar.Location = new System.Drawing.Point(11, 83);
            lblLugar.Name = "lblLugar";
            lblLugar.Size = new System.Drawing.Size(54, 19);
            lblLugar.TabIndex = 8;
            lblLugar.Text = "Lugar *";
            // 
            // txtLugar
            // 
            txtLugar.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtLugar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtLugar.Location = new System.Drawing.Point(121, 80);
            txtLugar.Name = "txtLugar";
            txtLugar.Size = new System.Drawing.Size(400, 25);
            txtLugar.TabIndex = 9;
            // 
            // lblFecha
            // 
            lblFecha.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblFecha.AutoSize = true;
            lblFecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblFecha.Location = new System.Drawing.Point(527, 83);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new System.Drawing.Size(44, 19);
            lblFecha.TabIndex = 10;
            lblFecha.Text = "Fecha";
            // 
            // dtpFecha
            // 
            dtpFecha.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dtpFecha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpFecha.Location = new System.Drawing.Point(637, 80);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new System.Drawing.Size(400, 25);
            dtpFecha.TabIndex = 11;
            // 
            // lblProp
            // 
            lblProp.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblProp.AutoSize = true;
            lblProp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblProp.Location = new System.Drawing.Point(11, 117);
            lblProp.Name = "lblProp";
            lblProp.Size = new System.Drawing.Size(86, 19);
            lblProp.TabIndex = 12;
            lblProp.Text = "Propietario *";
            // 
            // cmbProp
            // 
            cmbProp.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cmbProp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbProp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbProp.FormattingEnabled = true;
            cmbProp.Location = new System.Drawing.Point(121, 113);
            cmbProp.Name = "cmbProp";
            cmbProp.Size = new System.Drawing.Size(400, 25);
            cmbProp.TabIndex = 13;
            // 
            // lblEstado
            // 
            lblEstado.Anchor = System.Windows.Forms.AnchorStyles.Left;
            lblEstado.AutoSize = true;
            lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblEstado.Location = new System.Drawing.Point(527, 117);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new System.Drawing.Size(50, 19);
            lblEstado.TabIndex = 14;
            lblEstado.Text = "Estado";
            // 
            // cmbEstado
            // 
            cmbEstado.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Encontrado", "En custodia" });
            cmbEstado.Location = new System.Drawing.Point(637, 113);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new System.Drawing.Size(400, 25);
            cmbEstado.TabIndex = 15;
            // 
            // lblFoto
            // 
            lblFoto.AutoSize = true;
            lblFoto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblFoto.Location = new System.Drawing.Point(11, 144);
            lblFoto.Name = "lblFoto";
            lblFoto.Size = new System.Drawing.Size(37, 19);
            lblFoto.TabIndex = 16;
            lblFoto.Text = "Foto";
            // 
            // pnlFoto
            // 
            pnlFoto.Controls.Add(txtFoto);
            pnlFoto.Controls.Add(btnFoto);
            pnlFoto.Controls.Add(picFoto);
            pnlFoto.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlFoto.Location = new System.Drawing.Point(121, 147);
            pnlFoto.Name = "pnlFoto";
            pnlFoto.Size = new System.Drawing.Size(400, 104);
            pnlFoto.TabIndex = 17;
            // 
            // txtFoto
            // 
            txtFoto.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtFoto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            txtFoto.Location = new System.Drawing.Point(0, 0);
            txtFoto.Name = "txtFoto";
            txtFoto.ReadOnly = true;
            txtFoto.Size = new System.Drawing.Size(530, 25);
            txtFoto.TabIndex = 0;
            // 
            // btnFoto
            // 
            btnFoto.BackColor = System.Drawing.Color.White;
            btnFoto.Cursor = System.Windows.Forms.Cursors.Hand;
            btnFoto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 63, 148);
            btnFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnFoto.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnFoto.ForeColor = System.Drawing.Color.FromArgb(27, 63, 148);
            btnFoto.Location = new System.Drawing.Point(0, 36);
            btnFoto.Name = "btnFoto";
            btnFoto.Size = new System.Drawing.Size(110, 28);
            btnFoto.TabIndex = 1;
            btnFoto.Text = "Examinar...";
            btnFoto.UseVisualStyleBackColor = false;
            btnFoto.Click += btnFoto_Click;
            // 
            // picFoto
            // 
            picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picFoto.Location = new System.Drawing.Point(120, 34);
            picFoto.Name = "picFoto";
            picFoto.Size = new System.Drawing.Size(150, 70);
            picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picFoto.TabIndex = 2;
            picFoto.TabStop = false;
            // 
            // flpBotones
            // 
            tlpDetalle.SetColumnSpan(flpBotones, 4);
            flpBotones.Controls.Add(btnNuevo);
            flpBotones.Controls.Add(btnGuardar);
            flpBotones.Controls.Add(btnEliminar);
            flpBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            flpBotones.Location = new System.Drawing.Point(11, 257);
            flpBotones.Name = "flpBotones";
            flpBotones.Size = new System.Drawing.Size(1026, 42);
            flpBotones.TabIndex = 18;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = System.Drawing.Color.FromArgb(27, 63, 148);
            btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 63, 148);
            btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnNuevo.ForeColor = System.Drawing.Color.White;
            btnNuevo.Location = new System.Drawing.Point(3, 3);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new System.Drawing.Size(130, 36);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(46, 158, 79);
            btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 63, 148);
            btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = System.Drawing.Color.White;
            btnGuardar.Location = new System.Drawing.Point(139, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new System.Drawing.Size(130, 36);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(211, 47, 47);
            btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(27, 63, 148);
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = System.Drawing.Color.White;
            btnEliminar.Location = new System.Drawing.Point(275, 3);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(130, 36);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FormObjetos
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(1084, 721);
            Controls.Add(tlpRaiz);
            Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            MinimumSize = new System.Drawing.Size(1000, 700);
            Name = "FormObjetos";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Objetos";
            FormClosed += FormObjetos_FormClosed;
            tlpRaiz.ResumeLayout(false);
            flpFiltros.ResumeLayout(false);
            flpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            grpDetalle.ResumeLayout(false);
            tlpDetalle.ResumeLayout(false);
            tlpDetalle.PerformLayout();
            pnlFoto.ResumeLayout(false);
            pnlFoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            flpBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRaiz;
        private System.Windows.Forms.FlowLayoutPanel flpFiltros;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblFiltroCat;
        private System.Windows.Forms.ComboBox cmbFiltroCat;
        private System.Windows.Forms.Label lblFiltroEstado;
        private System.Windows.Forms.ComboBox cmbFiltroEstado;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.GroupBox grpDetalle;
        private System.Windows.Forms.TableLayoutPanel tlpDetalle;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Label lblCat;
        private System.Windows.Forms.ComboBox cmbCat;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.ComboBox cmbColor;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblLugar;
        private System.Windows.Forms.TextBox txtLugar;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblProp;
        private System.Windows.Forms.ComboBox cmbProp;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblFoto;
        private System.Windows.Forms.Panel pnlFoto;
        private System.Windows.Forms.TextBox txtFoto;
        private System.Windows.Forms.Button btnFoto;
        private System.Windows.Forms.PictureBox picFoto;
        private System.Windows.Forms.FlowLayoutPanel flpBotones;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMarca;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLugar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProp;
    }
}
