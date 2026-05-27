namespace App_Paso_de_Colecciones
{
    partial class FormListado
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dgvProductos = new DataGridView();
            btnMostrar = new FontAwesome.Sharp.IconButton();
            btnProductosCostosos = new FontAwesome.Sharp.IconButton();
            btnRegresar = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(194, 28);
            label1.TabIndex = 0;
            label1.Text = "Stock de Productos";
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(12, 51);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(505, 296);
            dgvProductos.TabIndex = 1;
            // 
            // btnMostrar
            // 
            btnMostrar.BackColor = Color.SteelBlue;
            btnMostrar.FlatStyle = FlatStyle.Flat;
            btnMostrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnMostrar.ForeColor = Color.White;
            btnMostrar.IconChar = FontAwesome.Sharp.IconChar.Eye;
            btnMostrar.IconColor = Color.White;
            btnMostrar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnMostrar.ImageAlign = ContentAlignment.MiddleLeft;
            btnMostrar.Location = new Point(567, 51);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(191, 61);
            btnMostrar.TabIndex = 2;
            btnMostrar.Text = "Mostrar todos los productos";
            btnMostrar.TextAlign = ContentAlignment.MiddleRight;
            btnMostrar.UseVisualStyleBackColor = false;
            // 
            // btnProductosCostosos
            // 
            btnProductosCostosos.BackColor = Color.SteelBlue;
            btnProductosCostosos.FlatStyle = FlatStyle.Flat;
            btnProductosCostosos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnProductosCostosos.ForeColor = Color.White;
            btnProductosCostosos.IconChar = FontAwesome.Sharp.IconChar.MoneyCheckDollar;
            btnProductosCostosos.IconColor = Color.White;
            btnProductosCostosos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnProductosCostosos.ImageAlign = ContentAlignment.MiddleLeft;
            btnProductosCostosos.Location = new Point(567, 139);
            btnProductosCostosos.Name = "btnProductosCostosos";
            btnProductosCostosos.Size = new Size(191, 61);
            btnProductosCostosos.TabIndex = 3;
            btnProductosCostosos.Text = "Filtrar Productos costosos";
            btnProductosCostosos.TextAlign = ContentAlignment.MiddleRight;
            btnProductosCostosos.UseVisualStyleBackColor = false;
            // 
            // btnRegresar
            // 
            btnRegresar.BackColor = Color.SteelBlue;
            btnRegresar.FlatStyle = FlatStyle.Flat;
            btnRegresar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRegresar.ForeColor = Color.White;
            btnRegresar.IconChar = FontAwesome.Sharp.IconChar.CartPlus;
            btnRegresar.IconColor = Color.White;
            btnRegresar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRegresar.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegresar.Location = new Point(567, 228);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(191, 61);
            btnRegresar.TabIndex = 4;
            btnRegresar.Text = "Seguir agregando productos";
            btnRegresar.TextAlign = ContentAlignment.MiddleRight;
            btnRegresar.UseVisualStyleBackColor = false;
            // 
            // FormListado
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 372);
            Controls.Add(btnRegresar);
            Controls.Add(btnProductosCostosos);
            Controls.Add(btnMostrar);
            Controls.Add(dgvProductos);
            Controls.Add(label1);
            Name = "FormListado";
            Text = "FormListado";
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvProductos;
        private FontAwesome.Sharp.IconButton btnMostrar;
        private FontAwesome.Sharp.IconButton btnProductosCostosos;
        private FontAwesome.Sharp.IconButton btnRegresar;
    }
}