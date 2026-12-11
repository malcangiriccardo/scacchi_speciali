namespace scacchi_speciali
{
    partial class Scelta_giocatori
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
            this.txt_giocatore_1 = new System.Windows.Forms.TextBox();
            this.txt_giocatore_2 = new System.Windows.Forms.TextBox();
            this.lbl_giocatore_1 = new System.Windows.Forms.Label();
            this.lbl_giocatore_2 = new System.Windows.Forms.Label();
            this.btn_inizia = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_giocatore_1
            // 
            this.txt_giocatore_1.Location = new System.Drawing.Point(114, 157);
            this.txt_giocatore_1.Name = "txt_giocatore_1";
            this.txt_giocatore_1.Size = new System.Drawing.Size(100, 20);
            this.txt_giocatore_1.TabIndex = 0;
            this.txt_giocatore_1.TextChanged += new System.EventHandler(this.txt_giocatore_1_TextChanged);
            // 
            // txt_giocatore_2
            // 
            this.txt_giocatore_2.Location = new System.Drawing.Point(607, 157);
            this.txt_giocatore_2.Name = "txt_giocatore_2";
            this.txt_giocatore_2.Size = new System.Drawing.Size(100, 20);
            this.txt_giocatore_2.TabIndex = 1;
            this.txt_giocatore_2.TextChanged += new System.EventHandler(this.txt_giocatore_2_TextChanged);
            // 
            // lbl_giocatore_1
            // 
            this.lbl_giocatore_1.AutoSize = true;
            this.lbl_giocatore_1.Location = new System.Drawing.Point(133, 107);
            this.lbl_giocatore_1.Name = "lbl_giocatore_1";
            this.lbl_giocatore_1.Size = new System.Drawing.Size(44, 13);
            this.lbl_giocatore_1.TabIndex = 2;
            this.lbl_giocatore_1.Text = "Nome 1";
            // 
            // lbl_giocatore_2
            // 
            this.lbl_giocatore_2.AutoSize = true;
            this.lbl_giocatore_2.Location = new System.Drawing.Point(630, 95);
            this.lbl_giocatore_2.Name = "lbl_giocatore_2";
            this.lbl_giocatore_2.Size = new System.Drawing.Size(44, 13);
            this.lbl_giocatore_2.TabIndex = 3;
            this.lbl_giocatore_2.Text = "Nome 2";
            // 
            // btn_inizia
            // 
            this.btn_inizia.Location = new System.Drawing.Point(367, 270);
            this.btn_inizia.Name = "btn_inizia";
            this.btn_inizia.Size = new System.Drawing.Size(75, 23);
            this.btn_inizia.TabIndex = 4;
            this.btn_inizia.Text = "Inizia";
            this.btn_inizia.UseVisualStyleBackColor = true;
            this.btn_inizia.Click += new System.EventHandler(this.btn_inizia_Click);
            // 
            // Scelta_giocatori
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_inizia);
            this.Controls.Add(this.lbl_giocatore_2);
            this.Controls.Add(this.lbl_giocatore_1);
            this.Controls.Add(this.txt_giocatore_2);
            this.Controls.Add(this.txt_giocatore_1);
            this.Name = "Scelta_giocatori";
            this.Text = "Scelta_giocatori";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_giocatore_1;
        private System.Windows.Forms.TextBox txt_giocatore_2;
        private System.Windows.Forms.Label lbl_giocatore_1;
        private System.Windows.Forms.Label lbl_giocatore_2;
        private System.Windows.Forms.Button btn_inizia;
    }
}