namespace SistemaObjetos.Presentacion
{
    partial class FormPrincipal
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
            this.components = new System.ComponentModel.Container();
            this.tlpRaiz = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.tlpMedio = new System.Windows.Forms.TableLayoutPanel();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.btnPerdidos = new System.Windows.Forms.Button();
            this.btnEncontrados = new System.Windows.Forms.Button();
            this.btnPropietarios = new System.Windows.Forms.Button();
            this.btnEntregas = new System.Windows.Forms.Button();
            this.btnCoincidencias = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.tlpContenido = new System.Windows.Forms.TableLayoutPanel();
            this.tlpTarjetas = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPerdidos = new System.Windows.Forms.Panel();
            this.lblPerdidos = new System.Windows.Forms.Label();
            this.lblTitPerdidos = new System.Windows.Forms.Label();
            this.pnlEncontrados = new System.Windows.Forms.Panel();
            this.lblEncontrados = new System.Windows.Forms.Label();
            this.lblTitEncontrados = new System.Windows.Forms.Label();
            this.pnlCoincidencias = new System.Windows.Forms.Panel();
            this.lblCoincidencias = new System.Windows.Forms.Label();
            this.lblTitCoincidencias = new System.Windows.Forms.Label();
            this.pnlEntregas = new System.Windows.Forms.Panel();
            this.lblEntregas = new System.Windows.Forms.Label();
            this.lblTitEntregas = new System.Windows.Forms.Label();
            this.lblMovimientos = new System.Windows.Forms.Label();
            this.gridMov = new System.Windows.Forms.DataGridView();
            this.lblAlerta = new System.Windows.Forms.Label();
            this.timerInactividad = new System.Windows.Forms.Timer(this.components);
            this.colObjeto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridMov)).BeginInit();
            this.tlpRaiz.SuspendLayout();
            this.pnlTitulo.SuspendLayout();
            this.tlpMedio.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.tlpContenido.SuspendLayout();
            this.tlpTarjetas.SuspendLayout();
            this.pnlPerdidos.SuspendLayout();
            this.pnlEncontrados.SuspendLayout();
            this.pnlCoincidencias.SuspendLayout();
            this.pnlEntregas.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRaiz
            // 
            this.tlpRaiz.ColumnCount = 1;
            this.tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRaiz.RowCount = 3;
            this.tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpRaiz.Controls.Add(this.pnlTitulo, 0, 0);
            this.tlpRaiz.Controls.Add(this.tlpMedio, 0, 1);
            this.tlpRaiz.Controls.Add(this.lblAlerta, 0, 2);
            this.tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRaiz.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRaiz.Name = "tlpRaiz";
            this.tlpRaiz.TabIndex = 0;
            // 
            // pnlTitulo
            // 
            this.pnlTitulo.Controls.Add(this.lblTitulo);
            this.pnlTitulo.Controls.Add(this.lblUsuario);
            this.pnlTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.pnlTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTitulo.Name = "pnlTitulo";
            this.pnlTitulo.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(16, 18);
            this.lblTitulo.Text = "SISTEMA INTELIGENTE DE OBJETOS PERDIDOS Y ENCONTRADOS";
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            // 
            // lblUsuario
            // 
            this.lblUsuario.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblUsuario.ForeColor = System.Drawing.Color.White;
            this.lblUsuario.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblUsuario.Size = new System.Drawing.Size(300, 64);
            this.lblUsuario.Text = "Usuario (Rol)";
            this.lblUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.TabIndex = 1;
            // 
            // tlpMedio
            // 
            this.tlpMedio.ColumnCount = 2;
            this.tlpMedio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.tlpMedio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMedio.RowCount = 1;
            this.tlpMedio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMedio.Controls.Add(this.flpMenu, 0, 0);
            this.tlpMedio.Controls.Add(this.tlpContenido, 1, 0);
            this.tlpMedio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMedio.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMedio.Name = "tlpMedio";
            this.tlpMedio.TabIndex = 1;
            // 
            // flpMenu
            // 
            this.flpMenu.Controls.Add(this.picLogo);
            this.flpMenu.Controls.Add(this.btnPerdidos);
            this.flpMenu.Controls.Add(this.btnEncontrados);
            this.flpMenu.Controls.Add(this.btnPropietarios);
            this.flpMenu.Controls.Add(this.btnEntregas);
            this.flpMenu.Controls.Add(this.btnCoincidencias);
            this.flpMenu.Controls.Add(this.btnReportes);
            this.flpMenu.Controls.Add(this.btnSalir);
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Margin = new System.Windows.Forms.Padding(0);
            this.flpMenu.Padding = new System.Windows.Forms.Padding(12);
            this.flpMenu.WrapContents = false;
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.TabIndex = 0;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.White;
            this.picLogo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.picLogo.Size = new System.Drawing.Size(214, 120);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.Name = "picLogo";
            this.picLogo.TabStop = false;
            this.picLogo.TabIndex = 0;
            // 
            // btnPerdidos
            // 
            this.btnPerdidos.BackColor = System.Drawing.Color.White;
            this.btnPerdidos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPerdidos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnPerdidos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPerdidos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPerdidos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnPerdidos.Size = new System.Drawing.Size(214, 46);
            this.btnPerdidos.Text = "🔎  OBJETOS PERDIDOS";
            this.btnPerdidos.UseVisualStyleBackColor = false;
            this.btnPerdidos.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnPerdidos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPerdidos.Name = "btnPerdidos";
            this.btnPerdidos.TabIndex = 1;
            this.btnPerdidos.Click += new System.EventHandler(this.btnPerdidos_Click);
            // 
            // btnEncontrados
            // 
            this.btnEncontrados.BackColor = System.Drawing.Color.White;
            this.btnEncontrados.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEncontrados.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnEncontrados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEncontrados.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEncontrados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnEncontrados.Size = new System.Drawing.Size(214, 46);
            this.btnEncontrados.Text = "📦  OBJETOS ENCONTRADOS";
            this.btnEncontrados.UseVisualStyleBackColor = false;
            this.btnEncontrados.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnEncontrados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEncontrados.Name = "btnEncontrados";
            this.btnEncontrados.TabIndex = 2;
            this.btnEncontrados.Click += new System.EventHandler(this.btnEncontrados_Click);
            // 
            // btnPropietarios
            // 
            this.btnPropietarios.BackColor = System.Drawing.Color.White;
            this.btnPropietarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPropietarios.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnPropietarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPropietarios.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPropietarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnPropietarios.Size = new System.Drawing.Size(214, 46);
            this.btnPropietarios.Text = "👤  PROPIETARIOS";
            this.btnPropietarios.UseVisualStyleBackColor = false;
            this.btnPropietarios.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnPropietarios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPropietarios.Name = "btnPropietarios";
            this.btnPropietarios.TabIndex = 3;
            this.btnPropietarios.Click += new System.EventHandler(this.btnPropietarios_Click);
            // 
            // btnEntregas
            // 
            this.btnEntregas.BackColor = System.Drawing.Color.White;
            this.btnEntregas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEntregas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnEntregas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntregas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntregas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnEntregas.Size = new System.Drawing.Size(214, 46);
            this.btnEntregas.Text = "🤝  ENTREGAS";
            this.btnEntregas.UseVisualStyleBackColor = false;
            this.btnEntregas.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnEntregas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEntregas.Name = "btnEntregas";
            this.btnEntregas.TabIndex = 4;
            this.btnEntregas.Click += new System.EventHandler(this.btnEntregas_Click);
            // 
            // btnCoincidencias
            // 
            this.btnCoincidencias.BackColor = System.Drawing.Color.White;
            this.btnCoincidencias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCoincidencias.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnCoincidencias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCoincidencias.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCoincidencias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnCoincidencias.Size = new System.Drawing.Size(214, 46);
            this.btnCoincidencias.Text = "⚡  COINCIDENCIAS";
            this.btnCoincidencias.UseVisualStyleBackColor = false;
            this.btnCoincidencias.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnCoincidencias.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCoincidencias.Name = "btnCoincidencias";
            this.btnCoincidencias.TabIndex = 5;
            this.btnCoincidencias.Click += new System.EventHandler(this.btnCoincidencias_Click);
            // 
            // btnReportes
            // 
            this.btnReportes.BackColor = System.Drawing.Color.White;
            this.btnReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReportes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReportes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnReportes.Size = new System.Drawing.Size(214, 46);
            this.btnReportes.Text = "📊  REPORTES";
            this.btnReportes.UseVisualStyleBackColor = false;
            this.btnReportes.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnReportes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.TabIndex = 6;
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.White;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnSalir.Size = new System.Drawing.Size(214, 46);
            this.btnSalir.Text = "⏻  SALIR";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnSalir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.TabIndex = 7;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // tlpContenido
            // 
            this.tlpContenido.ColumnCount = 1;
            this.tlpContenido.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContenido.RowCount = 3;
            this.tlpContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tlpContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContenido.Controls.Add(this.tlpTarjetas, 0, 0);
            this.tlpContenido.Controls.Add(this.lblMovimientos, 0, 1);
            this.tlpContenido.Controls.Add(this.gridMov, 0, 2);
            this.tlpContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContenido.Margin = new System.Windows.Forms.Padding(0);
            this.tlpContenido.Padding = new System.Windows.Forms.Padding(16);
            this.tlpContenido.Name = "tlpContenido";
            this.tlpContenido.TabIndex = 1;
            // 
            // tlpTarjetas
            // 
            this.tlpTarjetas.ColumnCount = 2;
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTarjetas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTarjetas.RowCount = 2;
            this.tlpTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTarjetas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTarjetas.Controls.Add(this.pnlPerdidos, 0, 0);
            this.tlpTarjetas.Controls.Add(this.pnlEncontrados, 1, 0);
            this.tlpTarjetas.Controls.Add(this.pnlCoincidencias, 0, 1);
            this.tlpTarjetas.Controls.Add(this.pnlEntregas, 1, 1);
            this.tlpTarjetas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTarjetas.Margin = new System.Windows.Forms.Padding(0);
            this.tlpTarjetas.Name = "tlpTarjetas";
            this.tlpTarjetas.TabIndex = 0;
            // 
            // pnlPerdidos
            // 
            this.pnlPerdidos.Controls.Add(this.lblPerdidos);
            this.pnlPerdidos.Controls.Add(this.lblTitPerdidos);
            this.pnlPerdidos.BackColor = System.Drawing.Color.White;
            this.pnlPerdidos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPerdidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPerdidos.Margin = new System.Windows.Forms.Padding(6);
            this.pnlPerdidos.Name = "pnlPerdidos";
            this.pnlPerdidos.TabIndex = 0;
            // 
            // lblPerdidos
            // 
            this.lblPerdidos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPerdidos.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPerdidos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.lblPerdidos.Text = "0";
            this.lblPerdidos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPerdidos.Name = "lblPerdidos";
            this.lblPerdidos.TabIndex = 0;
            // 
            // lblTitPerdidos
            // 
            this.lblTitPerdidos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitPerdidos.Size = new System.Drawing.Size(100, 34);
            this.lblTitPerdidos.Text = "Objetos perdidos";
            this.lblTitPerdidos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitPerdidos.Name = "lblTitPerdidos";
            this.lblTitPerdidos.TabIndex = 1;
            // 
            // pnlEncontrados
            // 
            this.pnlEncontrados.Controls.Add(this.lblEncontrados);
            this.pnlEncontrados.Controls.Add(this.lblTitEncontrados);
            this.pnlEncontrados.BackColor = System.Drawing.Color.White;
            this.pnlEncontrados.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEncontrados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEncontrados.Margin = new System.Windows.Forms.Padding(6);
            this.pnlEncontrados.Name = "pnlEncontrados";
            this.pnlEncontrados.TabIndex = 1;
            // 
            // lblEncontrados
            // 
            this.lblEncontrados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEncontrados.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEncontrados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.lblEncontrados.Text = "0";
            this.lblEncontrados.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEncontrados.Name = "lblEncontrados";
            this.lblEncontrados.TabIndex = 0;
            // 
            // lblTitEncontrados
            // 
            this.lblTitEncontrados.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitEncontrados.Size = new System.Drawing.Size(100, 34);
            this.lblTitEncontrados.Text = "Objetos encontrados";
            this.lblTitEncontrados.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitEncontrados.Name = "lblTitEncontrados";
            this.lblTitEncontrados.TabIndex = 1;
            // 
            // pnlCoincidencias
            // 
            this.pnlCoincidencias.Controls.Add(this.lblCoincidencias);
            this.pnlCoincidencias.Controls.Add(this.lblTitCoincidencias);
            this.pnlCoincidencias.BackColor = System.Drawing.Color.White;
            this.pnlCoincidencias.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCoincidencias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCoincidencias.Margin = new System.Windows.Forms.Padding(6);
            this.pnlCoincidencias.Name = "pnlCoincidencias";
            this.pnlCoincidencias.TabIndex = 2;
            // 
            // lblCoincidencias
            // 
            this.lblCoincidencias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCoincidencias.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCoincidencias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.lblCoincidencias.Text = "0";
            this.lblCoincidencias.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCoincidencias.Name = "lblCoincidencias";
            this.lblCoincidencias.TabIndex = 0;
            // 
            // lblTitCoincidencias
            // 
            this.lblTitCoincidencias.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitCoincidencias.Size = new System.Drawing.Size(100, 34);
            this.lblTitCoincidencias.Text = "Coincidencias sugeridas";
            this.lblTitCoincidencias.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitCoincidencias.Name = "lblTitCoincidencias";
            this.lblTitCoincidencias.TabIndex = 1;
            // 
            // pnlEntregas
            // 
            this.pnlEntregas.Controls.Add(this.lblEntregas);
            this.pnlEntregas.Controls.Add(this.lblTitEntregas);
            this.pnlEntregas.BackColor = System.Drawing.Color.White;
            this.pnlEntregas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEntregas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEntregas.Margin = new System.Windows.Forms.Padding(6);
            this.pnlEntregas.Name = "pnlEntregas";
            this.pnlEntregas.TabIndex = 3;
            // 
            // lblEntregas
            // 
            this.lblEntregas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEntregas.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEntregas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.lblEntregas.Text = "0";
            this.lblEntregas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEntregas.Name = "lblEntregas";
            this.lblEntregas.TabIndex = 0;
            // 
            // lblTitEntregas
            // 
            this.lblTitEntregas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitEntregas.Size = new System.Drawing.Size(100, 34);
            this.lblTitEntregas.Text = "Entregas del mes";
            this.lblTitEntregas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitEntregas.Name = "lblTitEntregas";
            this.lblTitEntregas.TabIndex = 1;
            // 
            // lblMovimientos
            // 
            this.lblMovimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMovimientos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMovimientos.Text = "ÚLTIMOS MOVIMIENTOS";
            this.lblMovimientos.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblMovimientos.Name = "lblMovimientos";
            this.lblMovimientos.TabIndex = 1;
            // 
            // gridMov
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMov.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMov.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMov.DefaultCellStyle = dataGridViewCellStyle3;
            this.gridMov.AllowUserToAddRows = false;
            this.gridMov.AllowUserToDeleteRows = false;
            this.gridMov.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridMov.BackgroundColor = System.Drawing.Color.White;
            this.gridMov.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridMov.ColumnHeadersHeight = 34;
            this.gridMov.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridMov.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMov.EnableHeadersVisualStyles = false;
            this.gridMov.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridMov.MultiSelect = false;
            this.gridMov.ReadOnly = true;
            this.gridMov.RowHeadersVisible = false;
            this.gridMov.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMov.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colObjeto,
                this.colTipo,
                this.colFecha,
                this.colEstado});
            this.gridMov.Name = "gridMov";
            this.gridMov.TabIndex = 2;
            // 
            // lblAlerta
            // 
            this.lblAlerta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.lblAlerta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAlerta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlerta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(158)))), ((int)(((byte)(79)))));
            this.lblAlerta.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblAlerta.Text = "✔  No hay objetos esperando demasiado tiempo.";
            this.lblAlerta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAlerta.Name = "lblAlerta";
            this.lblAlerta.TabIndex = 2;
            // 
            // timerInactividad
            // 
            this.timerInactividad.Enabled = true;
            this.timerInactividad.Interval = 30000;
            this.timerInactividad.Tick += new System.EventHandler(this.timerInactividad_Tick);
            // 
            // colObjeto
            // 
            this.colObjeto.FillWeight = 100F;
            this.colObjeto.HeaderText = "Objeto";
            this.colObjeto.Name = "colObjeto";
            // 
            // colTipo
            // 
            this.colTipo.FillWeight = 100F;
            this.colTipo.HeaderText = "Tipo";
            this.colTipo.Name = "colTipo";
            // 
            // colFecha
            // 
            this.colFecha.FillWeight = 100F;
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.Name = "colFecha";
            // 
            // colEstado
            // 
            this.colEstado.FillWeight = 100F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1084, 661);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema Inteligente de Objetos Perdidos y Encontrados";
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.tlpRaiz);
            this.Name = "FormPrincipal";
            ((System.ComponentModel.ISupportInitialize)(this.gridMov)).EndInit();
            this.pnlEntregas.ResumeLayout(false);
            this.pnlEntregas.PerformLayout();
            this.pnlCoincidencias.ResumeLayout(false);
            this.pnlCoincidencias.PerformLayout();
            this.pnlEncontrados.ResumeLayout(false);
            this.pnlEncontrados.PerformLayout();
            this.pnlPerdidos.ResumeLayout(false);
            this.pnlPerdidos.PerformLayout();
            this.tlpTarjetas.ResumeLayout(false);
            this.tlpTarjetas.PerformLayout();
            this.tlpContenido.ResumeLayout(false);
            this.tlpContenido.PerformLayout();
            this.flpMenu.ResumeLayout(false);
            this.flpMenu.PerformLayout();
            this.tlpMedio.ResumeLayout(false);
            this.tlpMedio.PerformLayout();
            this.pnlTitulo.ResumeLayout(false);
            this.pnlTitulo.PerformLayout();
            this.tlpRaiz.ResumeLayout(false);
            this.tlpRaiz.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRaiz;
        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TableLayoutPanel tlpMedio;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Button btnPerdidos;
        private System.Windows.Forms.Button btnEncontrados;
        private System.Windows.Forms.Button btnPropietarios;
        private System.Windows.Forms.Button btnEntregas;
        private System.Windows.Forms.Button btnCoincidencias;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.TableLayoutPanel tlpContenido;
        private System.Windows.Forms.TableLayoutPanel tlpTarjetas;
        private System.Windows.Forms.Panel pnlPerdidos;
        private System.Windows.Forms.Label lblPerdidos;
        private System.Windows.Forms.Label lblTitPerdidos;
        private System.Windows.Forms.Panel pnlEncontrados;
        private System.Windows.Forms.Label lblEncontrados;
        private System.Windows.Forms.Label lblTitEncontrados;
        private System.Windows.Forms.Panel pnlCoincidencias;
        private System.Windows.Forms.Label lblCoincidencias;
        private System.Windows.Forms.Label lblTitCoincidencias;
        private System.Windows.Forms.Panel pnlEntregas;
        private System.Windows.Forms.Label lblEntregas;
        private System.Windows.Forms.Label lblTitEntregas;
        private System.Windows.Forms.Label lblMovimientos;
        private System.Windows.Forms.DataGridView gridMov;
        private System.Windows.Forms.Label lblAlerta;
        private System.Windows.Forms.Timer timerInactividad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colObjeto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
    }
}
