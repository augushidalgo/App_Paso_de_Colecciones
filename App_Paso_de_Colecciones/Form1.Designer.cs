namespace App_Paso_de_Colecciones
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            lstProductos = new ListBox();
            btnAgregar = new FontAwesome.Sharp.IconButton();
            btnListarProductos = new FontAwesome.Sharp.IconButton();
            btnSalir = new FontAwesome.Sharp.IconButton();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(262, 28);
            label1.TabIndex = 0;
            label1.Text = "Agregar nuevos productos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(19, 72);
            label2.Name = "label2";
            label2.Size = new Size(164, 20);
            label2.TabIndex = 1;
            label2.Text = "Nombre del producto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Color.SteelBlue;
            label3.Location = new Point(34, 125);
            label3.Name = "label3";
            label3.Size = new Size(149, 20);
            label3.TabIndex = 2;
            label3.Text = "Precio del producto:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Color.SteelBlue;
            label4.Location = new Point(12, 181);
            label4.Name = "label4";
            label4.Size = new Size(171, 20);
            label4.TabIndex = 3;
            label4.Text = "Productos por agregar:";
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Location = new Point(189, 69);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(256, 27);
            txtNombre.TabIndex = 4;
            // 
            // txtPrecio
            // 
            txtPrecio.BorderStyle = BorderStyle.FixedSingle;
            txtPrecio.Location = new Point(189, 122);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(85, 27);
            txtPrecio.TabIndex = 5;
            // 
            // lstProductos
            // 
            lstProductos.FormattingEnabled = true;
            lstProductos.Location = new Point(12, 220);
            lstProductos.Name = "lstProductos";
            lstProductos.Size = new Size(433, 204);
            lstProductos.TabIndex = 6;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.SteelBlue;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.IconChar = FontAwesome.Sharp.IconChar.CartShopping;
            btnAgregar.IconColor = Color.White;
            btnAgregar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnAgregar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAgregar.Location = new Point(504, 69);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(191, 61);
            btnAgregar.TabIndex = 7;
            btnAgregar.Text = "Agregar a la lista";
            btnAgregar.TextAlign = ContentAlignment.MiddleRight;
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // btnListarProductos
            // 
            btnListarProductos.BackColor = Color.SteelBlue;
            btnListarProductos.FlatStyle = FlatStyle.Flat;
            btnListarProductos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnListarProductos.ForeColor = Color.White;
            btnListarProductos.IconChar = FontAwesome.Sharp.IconChar.ListAlt;
            btnListarProductos.IconColor = Color.White;
            btnListarProductos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnListarProductos.ImageAlign = ContentAlignment.MiddleLeft;
            btnListarProductos.Location = new Point(504, 163);
            btnListarProductos.Name = "btnListarProductos";
            btnListarProductos.Size = new Size(191, 61);
            btnListarProductos.TabIndex = 8;
            btnListarProductos.Text = "Listar productos";
            btnListarProductos.TextAlign = ContentAlignment.MiddleRight;
            btnListarProductos.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.SteelBlue;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalir.ForeColor = Color.White;
            btnSalir.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnSalir.IconColor = Color.White;
            btnSalir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSalir.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalir.Location = new Point(504, 264);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(191, 61);
            btnSalir.TabIndex = 9;
            btnSalir.Text = "Salir de la app";
            btnSalir.TextAlign = ContentAlignment.MiddleRight;
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(709, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnListarProductos);
            Controls.Add(btnAgregar);
            Controls.Add(lstProductos);
            Controls.Add(txtPrecio);
            Controls.Add(txtNombre);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private ListBox lstProductos;
        private FontAwesome.Sharp.IconButton btnAgregar;
        private FontAwesome.Sharp.IconButton btnListarProductos;
        private FontAwesome.Sharp.IconButton btnSalir;
    }
}
