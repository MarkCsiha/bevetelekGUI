namespace bevetelekGUI
{
    partial class frmbevetelrogzites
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
            this.dtdatum = new System.Windows.Forms.DateTimePicker();
            this.txosszeg = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btmentes = new System.Windows.Forms.Button();
            this.btelvet = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // dtdatum
            // 
            this.dtdatum.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtdatum.Location = new System.Drawing.Point(96, 19);
            this.dtdatum.Name = "dtdatum";
            this.dtdatum.Size = new System.Drawing.Size(151, 19);
            this.dtdatum.TabIndex = 0;
            // 
            // txosszeg
            // 
            this.txosszeg.Location = new System.Drawing.Point(204, 66);
            this.txosszeg.Name = "txosszeg";
            this.txosszeg.Size = new System.Drawing.Size(100, 19);
            this.txosszeg.TabIndex = 1;
            this.txosszeg.TextChanged += new System.EventHandler(this.txosszeg_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Dátum:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(35, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Napi bevétel összege:";
            // 
            // btmentes
            // 
            this.btmentes.Location = new System.Drawing.Point(38, 114);
            this.btmentes.Name = "btmentes";
            this.btmentes.Size = new System.Drawing.Size(100, 46);
            this.btmentes.TabIndex = 4;
            this.btmentes.Text = "Mentés";
            this.btmentes.UseVisualStyleBackColor = true;
            this.btmentes.Click += new System.EventHandler(this.btmentes_Click);
            // 
            // btelvet
            // 
            this.btelvet.Location = new System.Drawing.Point(204, 114);
            this.btelvet.Name = "btelvet";
            this.btelvet.Size = new System.Drawing.Size(100, 46);
            this.btelvet.TabIndex = 5;
            this.btelvet.Text = "Elvet";
            this.btelvet.UseVisualStyleBackColor = true;
            this.btelvet.Click += new System.EventHandler(this.btelvet_Click);
            // 
            // frmbevetelrogzites
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(343, 222);
            this.Controls.Add(this.btelvet);
            this.Controls.Add(this.btmentes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txosszeg);
            this.Controls.Add(this.dtdatum);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Name = "frmbevetelrogzites";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Napi bevételek rögzítése";
            this.Load += new System.EventHandler(this.frmbevetelrogzites_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtdatum;
        private System.Windows.Forms.TextBox txosszeg;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btmentes;
        private System.Windows.Forms.Button btelvet;
    }
}

