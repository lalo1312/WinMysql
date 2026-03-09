namespace WinMySQL.Views
{
    partial class FrmProfesor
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtIdProfesor = new TextBox();
            txtNombre = new TextBox();
            txtpApellido = new TextBox();
            txtsApellido = new TextBox();
            txtMateria = new TextBox();
            btnAceptar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 19);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Clave";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 98);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(246, 19);
            label3.Name = "label3";
            label3.Size = new Size(113, 20);
            label3.TabIndex = 2;
            label3.Text = "Primer Apellido";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(242, 98);
            label4.Name = "label4";
            label4.Size = new Size(129, 20);
            label4.TabIndex = 3;
            label4.Text = "Segundo Apellido";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(466, 19);
            label5.Name = "label5";
            label5.Size = new Size(129, 20);
            label5.TabIndex = 4;
            label5.Text = "Materia Impartida";
            // 
            // txtIdProfesor
            // 
            txtIdProfesor.Location = new Point(8, 53);
            txtIdProfesor.Name = "txtIdProfesor";
            txtIdProfesor.Size = new Size(217, 27);
            txtIdProfesor.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(8, 134);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(217, 27);
            txtNombre.TabIndex = 6;
            // 
            // txtpApellido
            // 
            txtpApellido.Location = new Point(246, 53);
            txtpApellido.Name = "txtpApellido";
            txtpApellido.Size = new Size(200, 27);
            txtpApellido.TabIndex = 7;
            // 
            // txtsApellido
            // 
            txtsApellido.Location = new Point(246, 134);
            txtsApellido.Name = "txtsApellido";
            txtsApellido.Size = new Size(200, 27);
            txtsApellido.TabIndex = 8;
            // 
            // txtMateria
            // 
            txtMateria.Location = new Point(466, 53);
            txtMateria.Name = "txtMateria";
            txtMateria.Size = new Size(165, 27);
            txtMateria.TabIndex = 9;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(501, 132);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(94, 29);
            btnAceptar.TabIndex = 10;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // FrmProfesor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(665, 180);
            Controls.Add(btnAceptar);
            Controls.Add(txtMateria);
            Controls.Add(txtsApellido);
            Controls.Add(txtpApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtIdProfesor);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmProfesor";
            Text = "Profesor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtIdProfesor;
        private TextBox txtNombre;
        private TextBox txtpApellido;
        private TextBox txtsApellido;
        private TextBox txtMateria;
        private Button btnAceptar;
    }
}