namespace _uni2T1
{
    partial class FrmProductos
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
            lblNombre = new Label();
            lblCantidad = new Label();
            lblPrecio = new Label();
            txtCantidad = new TextBox();
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            button1 = new Button();
            rtbVistsaPrevia = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            dgvProductos = new DataGridView();
            richTextBox1 = new RichTextBox();
            lblId = new Label();
            txtId = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(22, 76);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(22, 137);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(22, 108);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(95, 129);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(95, 68);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 6;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(95, 100);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(100, 23);
            txtPrecio.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(12, 202);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 8;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // rtbVistsaPrevia
            // 
            rtbVistsaPrevia.Location = new Point(176, 231);
            rtbVistsaPrevia.Name = "rtbVistsaPrevia";
            rtbVistsaPrevia.Size = new Size(75, 23);
            rtbVistsaPrevia.TabIndex = 9;
            rtbVistsaPrevia.Text = "Vista Previa";
            rtbVistsaPrevia.UseVisualStyleBackColor = true;
            rtbVistsaPrevia.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(95, 231);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 10;
            button3.Text = "Binario";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(12, 231);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 11;
            button4.Text = "Exportar";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(176, 202);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 12;
            button5.Text = "Eliminar";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(95, 202);
            button6.Name = "button6";
            button6.Size = new Size(75, 23);
            button6.TabIndex = 13;
            button6.Text = "Editar";
            button6.UseVisualStyleBackColor = true;
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(480, 5);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.Size = new Size(240, 220);
            dgvProductos.TabIndex = 14;
            dgvProductos.CellContentClick += dgvProductos_CellContentClick;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(309, 25);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(121, 122);
            richTextBox1.TabIndex = 15;
            richTextBox1.Text = "";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(24, 43);
            lblId.Name = "lblId";
            lblId.Size = new Size(18, 15);
            lblId.TabIndex = 16;
            lblId.Text = "ID";
            // 
            // txtId
            // 
            txtId.Location = new Point(95, 35);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 17;
            // 
            // FrmProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(richTextBox1);
            Controls.Add(dgvProductos);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(rtbVistsaPrevia);
            Controls.Add(button1);
            Controls.Add(txtPrecio);
            Controls.Add(txtNombre);
            Controls.Add(txtCantidad);
            Controls.Add(lblPrecio);
            Controls.Add(lblCantidad);
            Controls.Add(lblNombre);
            Name = "FrmProductos";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblNombre;
        private Label lblCantidad;
        private Label lblPrecio;
        private TextBox txtCantidad;
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private Button button1;
        private Button rtbVistsaPrevia;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private DataGridView dgvProductos;
        private RichTextBox richTextBox1;
        private Label lblId;
        private TextBox txtId;
    }
}
