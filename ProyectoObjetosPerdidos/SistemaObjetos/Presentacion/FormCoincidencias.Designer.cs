namespace SistemaObjetos.Presentacion
{
    partial class FormCoincidencias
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
            this.tlpRaiz = new System.Windows.Forms.TableLayoutPanel();
            this.flpBarra = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMostrar = new System.Windows.Forms.Label();
            this.numMinimo = new System.Windows.Forms.NumericUpDown();
            this.lblPorcentaje = new System.Windows.Forms.Label();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.lblInfo = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.flpPie = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPreparar = new System.Windows.Forms.Button();
            this.colPct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPerdido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDueno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEncontrado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLugar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.numMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.tlpRaiz.SuspendLayout();
            this.flpBarra.SuspendLayout();
            this.flpPie.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRaiz
            // 
            this.tlpRaiz.ColumnCount = 1;
            this.tlpRaiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRaiz.RowCount = 3;
            this.tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRaiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpRaiz.Controls.Add(this.flpBarra, 0, 0);
            this.tlpRaiz.Controls.Add(this.grid, 0, 1);
            this.tlpRaiz.Controls.Add(this.flpPie, 0, 2);
            this.tlpRaiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRaiz.Padding = new System.Windows.Forms.Padding(12);
            this.tlpRaiz.Name = "tlpRaiz";
            this.tlpRaiz.TabIndex = 0;
            // 
            // flpBarra
            // 
            this.flpBarra.Controls.Add(this.lblMostrar);
            this.flpBarra.Controls.Add(this.numMinimo);
            this.flpBarra.Controls.Add(this.lblPorcentaje);
            this.flpBarra.Controls.Add(this.btnBuscar);
            this.flpBarra.Controls.Add(this.lblInfo);
            this.flpBarra.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBarra.Name = "flpBarra";
            this.flpBarra.TabIndex = 0;
            // 
            // lblMostrar
            // 
            this.lblMostrar.AutoSize = true;
            this.lblMostrar.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.lblMostrar.Text = "Mostrar desde el";
            this.lblMostrar.Name = "lblMostrar";
            this.lblMostrar.TabIndex = 0;
            // 
            // numMinimo
            // 
            this.numMinimo.Increment = new decimal(new int[] { 5, 0, 0, 0});
            this.numMinimo.Minimum = new decimal(new int[] { 10, 0, 0, 0});
            this.numMinimo.Size = new System.Drawing.Size(60, 27);
            this.numMinimo.Value = new decimal(new int[] { 40, 0, 0, 0});
            this.numMinimo.Name = "numMinimo";
            this.numMinimo.TabIndex = 1;
            // 
            // lblPorcentaje
            // 
            this.lblPorcentaje.AutoSize = true;
            this.lblPorcentaje.Margin = new System.Windows.Forms.Padding(4, 8, 14, 0);
            this.lblPorcentaje.Text = "% de parecido";
            this.lblPorcentaje.Name = "lblPorcentaje";
            this.lblPorcentaje.TabIndex = 2;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Size = new System.Drawing.Size(130, 36);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.TabIndex = 3;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Margin = new System.Windows.Forms.Padding(14, 8, 0, 0);
            this.lblInfo.Text = "";
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.TabIndex = 4;
            // 
            // grid
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle3;
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid.ColumnHeadersHeight = 34;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grid.MultiSelect = false;
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colPct,
                this.colPerdido,
                this.colDueno,
                this.colEncontrado,
                this.colLugar,
                this.colFecha});
            this.grid.Name = "grid";
            this.grid.TabIndex = 1;
            // 
            // flpPie
            // 
            this.flpPie.Controls.Add(this.btnPreparar);
            this.flpPie.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpPie.Name = "flpPie";
            this.flpPie.TabIndex = 2;
            // 
            // btnPreparar
            // 
            this.btnPreparar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(158)))), ((int)(((byte)(79)))));
            this.btnPreparar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreparar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnPreparar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreparar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreparar.ForeColor = System.Drawing.Color.White;
            this.btnPreparar.Size = new System.Drawing.Size(170, 36);
            this.btnPreparar.Text = "Preparar entrega";
            this.btnPreparar.UseVisualStyleBackColor = false;
            this.btnPreparar.Name = "btnPreparar";
            this.btnPreparar.TabIndex = 0;
            this.btnPreparar.Click += new System.EventHandler(this.btnPreparar_Click);
            // 
            // colPct
            // 
            this.colPct.FillWeight = 40F;
            this.colPct.HeaderText = "Parecido";
            this.colPct.Name = "colPct";
            // 
            // colPerdido
            // 
            this.colPerdido.FillWeight = 100F;
            this.colPerdido.HeaderText = "Objeto perdido";
            this.colPerdido.Name = "colPerdido";
            // 
            // colDueno
            // 
            this.colDueno.FillWeight = 100F;
            this.colDueno.HeaderText = "Propietario";
            this.colDueno.Name = "colDueno";
            // 
            // colEncontrado
            // 
            this.colEncontrado.FillWeight = 100F;
            this.colEncontrado.HeaderText = "Objeto encontrado";
            this.colEncontrado.Name = "colEncontrado";
            // 
            // colLugar
            // 
            this.colLugar.FillWeight = 100F;
            this.colLugar.HeaderText = "Lugar hallazgo";
            this.colLugar.Name = "colLugar";
            // 
            // colFecha
            // 
            this.colFecha.FillWeight = 100F;
            this.colFecha.HeaderText = "Fecha hallazgo";
            this.colFecha.Name = "colFecha";
            // 
            // FormCoincidencias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1084, 561);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Coincidencias sugeridas";
            this.Controls.Add(this.tlpRaiz);
            this.Name = "FormCoincidencias";
            ((System.ComponentModel.ISupportInitialize)(this.numMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.flpPie.ResumeLayout(false);
            this.flpPie.PerformLayout();
            this.flpBarra.ResumeLayout(false);
            this.flpBarra.PerformLayout();
            this.tlpRaiz.ResumeLayout(false);
            this.tlpRaiz.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRaiz;
        private System.Windows.Forms.FlowLayoutPanel flpBarra;
        private System.Windows.Forms.Label lblMostrar;
        private System.Windows.Forms.NumericUpDown numMinimo;
        private System.Windows.Forms.Label lblPorcentaje;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.FlowLayoutPanel flpPie;
        private System.Windows.Forms.Button btnPreparar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPerdido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDueno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEncontrado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLugar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
    }
}
