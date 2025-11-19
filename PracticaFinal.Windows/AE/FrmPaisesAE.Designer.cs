namespace PracticaFinal.Windows
{
    partial class FrmPaisesAE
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
            label1 = new Label();
            btnOK = new Button();
            btnCancelar = new Button();
            textBoxPais = new TextBox();
            errorProviderPaisAe = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProviderPaisAe).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 35);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "Pais:";
            // 
            // btnOK
            // 
            btnOK.Image = Properties.Resources.OK40;
            btnOK.Location = new Point(77, 73);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(80, 80);
            btnOK.TabIndex = 1;
            btnOK.Text = "OK";
            btnOK.TextAlign = ContentAlignment.BottomCenter;
            btnOK.TextImageRelation = TextImageRelation.ImageAboveText;
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Image = Properties.Resources.CANCEL40;
            btnCancelar.Location = new Point(351, 69);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(80, 80);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.TextAlign = ContentAlignment.BottomCenter;
            btnCancelar.TextImageRelation = TextImageRelation.ImageAboveText;
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // textBoxPais
            // 
            textBoxPais.Location = new Point(97, 32);
            textBoxPais.Name = "textBoxPais";
            textBoxPais.Size = new Size(350, 23);
            textBoxPais.TabIndex = 2;
            // 
            // errorProviderPaisAe
            // 
            errorProviderPaisAe.ContainerControl = this;
            // 
            // FrmPaisesAE
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(534, 161);
            ControlBox = false;
            Controls.Add(textBoxPais);
            Controls.Add(btnCancelar);
            Controls.Add(btnOK);
            Controls.Add(label1);
            MaximumSize = new Size(550, 200);
            MinimumSize = new Size(550, 200);
            Name = "FrmPaisesAE";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmPaisesAE";
            ((System.ComponentModel.ISupportInitialize)errorProviderPaisAe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnOK;
        private Button btnCancelar;
        private TextBox textBoxPais;
        private ErrorProvider errorProviderPaisAe;
    }
}