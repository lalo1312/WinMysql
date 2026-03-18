namespace WinMySQL.Views
{
    partial class FrmReporte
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmReporte));
            bindingSourceMySQL = new BindingSource(components);
            report1 = new FastReport.Report();
            ((System.ComponentModel.ISupportInitialize)bindingSourceMySQL).BeginInit();
            ((System.ComponentModel.ISupportInitialize)report1).BeginInit();
            SuspendLayout();
            // 
            // report1
            // 
            report1.ReportResourceString = resources.GetString("report1.ReportResourceString");
            // 
            // FrmReporte
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "FrmReporte";
            Text = "FrmReporte";
            Load += FrmReporte_Load;
            ((System.ComponentModel.ISupportInitialize)bindingSourceMySQL).EndInit();
            ((System.ComponentModel.ISupportInitialize)report1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private BindingSource bindingSourceMySQL;
        private FastReport.Report report1;
    }
}