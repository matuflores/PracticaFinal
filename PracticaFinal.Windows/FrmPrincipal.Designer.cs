namespace PracticaFinal.Windows
{
    partial class FrmPrincipal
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
            btnPais = new Button();
            btnOFF = new Button();
            SuspendLayout();
            // 
            // btnPais
            // 
            btnPais.Location = new Point(60, 45);
            btnPais.Name = "btnPais";
            btnPais.Size = new Size(99, 71);
            btnPais.TabIndex = 0;
            btnPais.Text = "Paises";
            btnPais.TextImageRelation = TextImageRelation.ImageAboveText;
            btnPais.UseVisualStyleBackColor = true;
            btnPais.Click += btnPais_Click;
            // 
            // btnOFF
            // 
            btnOFF.FlatStyle = FlatStyle.Flat;
            btnOFF.Image = Properties.Resources.OFF30;
            btnOFF.Location = new Point(311, 277);
            btnOFF.MaximumSize = new Size(43, 43);
            btnOFF.MinimumSize = new Size(43, 43);
            btnOFF.Name = "btnOFF";
            btnOFF.Size = new Size(43, 43);
            btnOFF.TabIndex = 1;
            btnOFF.UseVisualStyleBackColor = true;
            btnOFF.Click += btnOFF_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 361);
            ControlBox = false;
            Controls.Add(btnOFF);
            Controls.Add(btnPais);
            MaximumSize = new Size(430, 400);
            MinimumSize = new Size(430, 400);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Principal";
            Load += FrmPrincipal_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnPais;
        private Button btnOFF;
    }
}