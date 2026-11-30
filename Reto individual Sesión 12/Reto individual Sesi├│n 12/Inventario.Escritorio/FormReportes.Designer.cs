namespace Inventario.Escritorio
{
    partial class FormReportes
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMasValiosos = new Label();
            dgvMasValiosos = new DataGridView();
            lblStockBajo = new Label();
            dgvStockBajo = new DataGridView();
            lblPorCategoria = new Label();
            dgvPorCategoria = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvMasValiosos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStockBajo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPorCategoria).BeginInit();
            SuspendLayout();
            // 
            // lblMasValiosos
            // 
            lblMasValiosos.AutoSize = true;
            lblMasValiosos.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMasValiosos.Location = new Point(12, 12);
            lblMasValiosos.Name = "lblMasValiosos";
            lblMasValiosos.Size = new Size(278, 19);
            lblMasValiosos.TabIndex = 0;
            lblMasValiosos.Text = "Productos más valiosos (precio × stock)";
            // 
            // dgvMasValiosos
            // 
            dgvMasValiosos.AllowUserToAddRows = false;
            dgvMasValiosos.AllowUserToDeleteRows = false;
            dgvMasValiosos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvMasValiosos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMasValiosos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMasValiosos.Location = new Point(12, 38);
            dgvMasValiosos.Name = "dgvMasValiosos";
            dgvMasValiosos.ReadOnly = true;
            dgvMasValiosos.RowHeadersVisible = false;
            dgvMasValiosos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMasValiosos.Size = new Size(676, 150);
            dgvMasValiosos.TabIndex = 1;
            // 
            // lblStockBajo
            // 
            lblStockBajo.AutoSize = true;
            lblStockBajo.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStockBajo.Location = new Point(12, 204);
            lblStockBajo.Name = "lblStockBajo";
            lblStockBajo.Size = new Size(110, 19);
            lblStockBajo.TabIndex = 2;
            lblStockBajo.Text = "Productos con stock bajo";
            // 
            // dgvStockBajo
            // 
            dgvStockBajo.AllowUserToAddRows = false;
            dgvStockBajo.AllowUserToDeleteRows = false;
            dgvStockBajo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvStockBajo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStockBajo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStockBajo.Location = new Point(12, 230);
            dgvStockBajo.Name = "dgvStockBajo";
            dgvStockBajo.ReadOnly = true;
            dgvStockBajo.RowHeadersVisible = false;
            dgvStockBajo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStockBajo.Size = new Size(676, 150);
            dgvStockBajo.TabIndex = 3;
            // 
            // lblPorCategoria
            // 
            lblPorCategoria.AutoSize = true;
            lblPorCategoria.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPorCategoria.Location = new Point(12, 396);
            lblPorCategoria.Name = "lblPorCategoria";
            lblPorCategoria.Size = new Size(150, 19);
            lblPorCategoria.TabIndex = 4;
            lblPorCategoria.Text = "Resumen por categoría";
            // 
            // dgvPorCategoria
            // 
            dgvPorCategoria.AllowUserToAddRows = false;
            dgvPorCategoria.AllowUserToDeleteRows = false;
            dgvPorCategoria.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPorCategoria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPorCategoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPorCategoria.Location = new Point(12, 422);
            dgvPorCategoria.Name = "dgvPorCategoria";
            dgvPorCategoria.ReadOnly = true;
            dgvPorCategoria.RowHeadersVisible = false;
            dgvPorCategoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPorCategoria.Size = new Size(676, 150);
            dgvPorCategoria.TabIndex = 5;
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 584);
            Controls.Add(dgvPorCategoria);
            Controls.Add(lblPorCategoria);
            Controls.Add(dgvStockBajo);
            Controls.Add(lblStockBajo);
            Controls.Add(dgvMasValiosos);
            Controls.Add(lblMasValiosos);
            MinimumSize = new Size(500, 584);
            Name = "FormReportes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reportes";
            ((System.ComponentModel.ISupportInitialize)dgvMasValiosos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStockBajo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPorCategoria).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMasValiosos;
        private DataGridView dgvMasValiosos;
        private Label lblStockBajo;
        private DataGridView dgvStockBajo;
        private Label lblPorCategoria;
        private DataGridView dgvPorCategoria;
    }
}
