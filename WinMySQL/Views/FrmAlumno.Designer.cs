namespace WinMySQL.Views
{
    partial class FrmAlumno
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
            txtNumControl = new TextBox();
            label1 = new Label();
            btnAceptar = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtPApellido = new TextBox();
            txtSApellido = new TextBox();
            txtNombre = new TextBox();
            SuspendLayout();
            // 
            // txtNumControl
            // 
            txtNumControl.Location = new Point(14, 47);
            txtNumControl.Name = "txtNumControl";
            txtNumControl.Size = new Size(125, 27);
            txtNumControl.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 9);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 1;
            label1.Text = "No. Control";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(199, 45);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(94, 29);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 90);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 3;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 171);
            label3.Name = "label3";
            label3.Size = new Size(113, 20);
            label3.TabIndex = 4;
            label3.Text = "Primer Apellido";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 255);
            label4.Name = "label4";
            label4.Size = new Size(129, 20);
            label4.TabIndex = 5;
            label4.Text = "Segundo Apellido";
            // 
            // txtPApellido
            // 
            txtPApellido.Location = new Point(14, 205);
            txtPApellido.Name = "txtPApellido";
            txtPApellido.Size = new Size(226, 27);
            txtPApellido.TabIndex = 6;
            // 
            // txtSApellido
            // 
            txtSApellido.Location = new Point(14, 296);
            txtSApellido.Name = "txtSApellido";
            txtSApellido.Size = new Size(226, 27);
            txtSApellido.TabIndex = 7;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(14, 121);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(226, 27);
            txtNombre.TabIndex = 8;
            // 
            // FrmAlumno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(337, 338);
            Controls.Add(txtNombre);
            Controls.Add(txtSApellido);
            Controls.Add(txtPApellido);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnAceptar);
            Controls.Add(label1);
            Controls.Add(txtNumControl);
            Name = "FrmAlumno";
            Text = "Agregar Alumno";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumControl;
        private Label label1;
        private Button btnAceptar;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtPApellido;
        private TextBox txtSApellido;
        private TextBox txtNombre;
    }
}