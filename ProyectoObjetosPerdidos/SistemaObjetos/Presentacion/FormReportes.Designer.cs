namespace SistemaObjetos.Presentacion
{
    partial class FormReportes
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDatos = new System.Windows.Forms.Label();
            this.btnObjetos = new System.Windows.Forms.Button();
            this.btnEntregas = new System.Windows.Forms.Button();
            this.lblNota = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.lblTitulo.Location = new System.Drawing.Point(24, 20);
            this.lblTitulo.Text = "Resumen general";
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            // 
            // lblDatos
            // 
            this.lblDatos.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatos.Location = new System.Drawing.Point(28, 70);
            this.lblDatos.Size = new System.Drawing.Size(490, 150);
            this.lblDatos.Text = "Total de objetos registrados:  0\nObjetos perdidos sin resolver:  0\nObjetos encontrados en custodia:  0\nObjetos devueltos a su dueño:  0\nPorcentaje de objetos devueltos:  0 %\nObjetos con más de 30 días sin reclamar:  0";
            this.lblDatos.Name = "lblDatos";
            this.lblDatos.TabIndex = 1;
            // 
            // btnObjetos
            // 
            this.btnObjetos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnObjetos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObjetos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnObjetos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObjetos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnObjetos.ForeColor = System.Drawing.Color.White;
            this.btnObjetos.Size = new System.Drawing.Size(220, 36);
            this.btnObjetos.Text = "Exportar objetos";
            this.btnObjetos.UseVisualStyleBackColor = false;
            this.btnObjetos.Location = new System.Drawing.Point(28, 250);
            this.btnObjetos.Name = "btnObjetos";
            this.btnObjetos.TabIndex = 2;
            this.btnObjetos.Click += new System.EventHandler(this.btnObjetos_Click);
            // 
            // btnEntregas
            // 
            this.btnEntregas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnEntregas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEntregas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(63)))), ((int)(((byte)(148)))));
            this.btnEntregas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntregas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntregas.ForeColor = System.Drawing.Color.White;
            this.btnEntregas.Size = new System.Drawing.Size(220, 36);
            this.btnEntregas.Text = "Exportar entregas";
            this.btnEntregas.UseVisualStyleBackColor = false;
            this.btnEntregas.Location = new System.Drawing.Point(270, 250);
            this.btnEntregas.Name = "btnEntregas";
            this.btnEntregas.TabIndex = 3;
            this.btnEntregas.Click += new System.EventHandler(this.btnEntregas_Click);
            // 
            // lblNota
            // 
            this.lblNota.ForeColor = System.Drawing.Color.Gray;
            this.lblNota.Location = new System.Drawing.Point(28, 310);
            this.lblNota.Size = new System.Drawing.Size(490, 50);
            this.lblNota.Text = "Los reportes se guardan como archivo CSV, que se abre con Excel. La exportación a PDF se agregará en la siguiente etapa.";
            this.lblNota.Name = "lblNota";
            this.lblNota.TabIndex = 4;
            // 
            // FormReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(544, 381);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reportes";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblDatos);
            this.Controls.Add(this.btnObjetos);
            this.Controls.Add(this.btnEntregas);
            this.Controls.Add(this.lblNota);
            this.Name = "FormReportes";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDatos;
        private System.Windows.Forms.Button btnObjetos;
        private System.Windows.Forms.Button btnEntregas;
        private System.Windows.Forms.Label lblNota;
    }
}
