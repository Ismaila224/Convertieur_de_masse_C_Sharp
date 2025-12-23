namespace Convertieur_d_unité
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbValeur1 = new System.Windows.Forms.ComboBox();
            this.cmbValeur2 = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSaisie = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.txtResultat = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbValeur1
            // 
            this.cmbValeur1.FormattingEnabled = true;
            this.cmbValeur1.Location = new System.Drawing.Point(325, 133);
            this.cmbValeur1.Name = "cmbValeur1";
            this.cmbValeur1.Size = new System.Drawing.Size(49, 24);
            this.cmbValeur1.TabIndex = 0;
            this.cmbValeur1.SelectedIndexChanged += new System.EventHandler(this.cmbValeur1_SelectedIndexChanged);
            // 
            // cmbValeur2
            // 
            this.cmbValeur2.FormattingEnabled = true;
            this.cmbValeur2.Location = new System.Drawing.Point(325, 100);
            this.cmbValeur2.Name = "cmbValeur2";
            this.cmbValeur2.Size = new System.Drawing.Size(54, 24);
            this.cmbValeur2.TabIndex = 1;
            this.cmbValeur2.SelectedIndexChanged += new System.EventHandler(this.cmbValeur2_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.HotTrack;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtSaisie);
            this.panel1.Controls.Add(this.cmbValeur1);
            this.panel1.Location = new System.Drawing.Point(0, -5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(449, 390);
            this.panel1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(54, 168);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Saisir la valeur à convertir";
            // 
            // txtSaisie
            // 
            this.txtSaisie.Location = new System.Drawing.Point(54, 190);
            this.txtSaisie.Multiline = true;
            this.txtSaisie.Name = "txtSaisie";
            this.txtSaisie.Size = new System.Drawing.Size(320, 136);
            this.txtSaisie.TabIndex = 1;
            this.txtSaisie.Text = "0";
            this.txtSaisie.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSaisie.TextChanged += new System.EventHandler(this.txtSaisie_TextChanged);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel2.Controls.Add(this.btnQuitter);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.txtResultat);
            this.panel2.Controls.Add(this.cmbValeur2);
            this.panel2.Location = new System.Drawing.Point(0, 385);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(449, 400);
            this.panel2.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(54, 142);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Resulat de la conversion";
            // 
            // txtResultat
            // 
            this.txtResultat.Location = new System.Drawing.Point(54, 161);
            this.txtResultat.Multiline = true;
            this.txtResultat.Name = "txtResultat";
            this.txtResultat.ReadOnly = true;
            this.txtResultat.Size = new System.Drawing.Size(320, 136);
            this.txtResultat.TabIndex = 3;
            this.txtResultat.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(37, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(355, 36);
            this.label3.TabIndex = 3;
            this.label3.Text = "Convertisseur de masse";
            // 
            // btnQuitter
            // 
            this.btnQuitter.Location = new System.Drawing.Point(57, 332);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(113, 31);
            this.btnQuitter.TabIndex = 4;
            this.btnQuitter.Text = "&Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(448, 778);
            this.ControlBox = false;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Convertisseur de masse";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbValeur1;
        private System.Windows.Forms.ComboBox cmbValeur2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtSaisie;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtResultat;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnQuitter;
    }
}

