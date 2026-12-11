namespace scacchi_speciali
{
    partial class scacchiera
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(scacchiera));
            this.btn_dado = new System.Windows.Forms.Button();
            this.pcb_dado = new System.Windows.Forms.PictureBox();
            this.lbl_dado = new System.Windows.Forms.Label();
            this.btn_indietro = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pcb_dado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_dado
            // 
            this.btn_dado.Location = new System.Drawing.Point(25, 322);
            this.btn_dado.Name = "btn_dado";
            this.btn_dado.Size = new System.Drawing.Size(75, 23);
            this.btn_dado.TabIndex = 1;
            this.btn_dado.Text = "Tira";
            this.btn_dado.UseVisualStyleBackColor = true;
            this.btn_dado.Click += new System.EventHandler(this.btn_dado_Click);
            // 
            // pcb_dado
            // 
            this.pcb_dado.Image = global::scacchi_speciali.Properties.Resources.dice1;
            this.pcb_dado.Location = new System.Drawing.Point(12, 165);
            this.pcb_dado.Name = "pcb_dado";
            this.pcb_dado.Size = new System.Drawing.Size(100, 100);
            this.pcb_dado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcb_dado.TabIndex = 2;
            this.pcb_dado.TabStop = false;
            // 
            // lbl_dado
            // 
            this.lbl_dado.AutoSize = true;
            this.lbl_dado.Location = new System.Drawing.Point(45, 279);
            this.lbl_dado.Name = "lbl_dado";
            this.lbl_dado.Size = new System.Drawing.Size(35, 13);
            this.lbl_dado.TabIndex = 3;
            this.lbl_dado.Text = "label1";
            // 
            // btn_indietro
            // 
            this.btn_indietro.Location = new System.Drawing.Point(12, 12);
            this.btn_indietro.Name = "btn_indietro";
            this.btn_indietro.Size = new System.Drawing.Size(59, 57);
            this.btn_indietro.TabIndex = 4;
            this.btn_indietro.Text = "Torna indietro";
            this.btn_indietro.UseVisualStyleBackColor = true;
            this.btn_indietro.Click += new System.EventHandler(this.btn_indietro_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(118, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(450, 450);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // scacchiera
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(568, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_indietro);
            this.Controls.Add(this.lbl_dado);
            this.Controls.Add(this.pcb_dado);
            this.Controls.Add(this.btn_dado);
            this.Name = "scacchiera";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pcb_dado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_dado;
        private System.Windows.Forms.PictureBox pcb_dado;
        private System.Windows.Forms.Label lbl_dado;
        private System.Windows.Forms.Button btn_indietro;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

