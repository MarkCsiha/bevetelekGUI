namespace bevetelekGUI
{
    partial class frmstatisztika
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
            this.dgadatok = new System.Windows.Forms.DataGridView();
            this.datum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.osszeg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbhonap = new System.Windows.Forms.Label();
            this.cbhonap = new System.Windows.Forms.ComboBox();
            this.rbhavi = new System.Windows.Forms.RadioButton();
            this.rbosszes = new System.Windows.Forms.RadioButton();
            this.lbtetelszam = new System.Windows.Forms.Label();
            this.lbosszeg = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgadatok)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgadatok
            // 
            this.dgadatok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgadatok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.datum,
            this.osszeg});
            this.dgadatok.Location = new System.Drawing.Point(12, 12);
            this.dgadatok.Name = "dgadatok";
            this.dgadatok.RowHeadersWidth = 51;
            this.dgadatok.RowTemplate.Height = 24;
            this.dgadatok.Size = new System.Drawing.Size(334, 426);
            this.dgadatok.TabIndex = 0;
            // 
            // datum
            // 
            this.datum.HeaderText = "Dátum";
            this.datum.MinimumWidth = 6;
            this.datum.Name = "datum";
            this.datum.ReadOnly = true;
            this.datum.Width = 125;
            // 
            // osszeg
            // 
            this.osszeg.HeaderText = "Összeg";
            this.osszeg.MinimumWidth = 6;
            this.osszeg.Name = "osszeg";
            this.osszeg.ReadOnly = true;
            this.osszeg.Width = 125;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbhonap);
            this.groupBox1.Controls.Add(this.cbhonap);
            this.groupBox1.Controls.Add(this.rbhavi);
            this.groupBox1.Controls.Add(this.rbosszes);
            this.groupBox1.Location = new System.Drawing.Point(392, 33);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(314, 165);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // lbhonap
            // 
            this.lbhonap.AutoSize = true;
            this.lbhonap.Location = new System.Drawing.Point(74, 110);
            this.lbhonap.Name = "lbhonap";
            this.lbhonap.Size = new System.Drawing.Size(48, 13);
            this.lbhonap.TabIndex = 3;
            this.lbhonap.Text = "Hónap:";
            // 
            // cbhonap
            // 
            this.cbhonap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbhonap.FormattingEnabled = true;
            this.cbhonap.Location = new System.Drawing.Point(137, 102);
            this.cbhonap.Name = "cbhonap";
            this.cbhonap.Size = new System.Drawing.Size(121, 21);
            this.cbhonap.TabIndex = 2;
            // 
            // rbhavi
            // 
            this.rbhavi.AutoSize = true;
            this.rbhavi.Location = new System.Drawing.Point(27, 67);
            this.rbhavi.Name = "rbhavi";
            this.rbhavi.Size = new System.Drawing.Size(51, 17);
            this.rbhavi.TabIndex = 1;
            this.rbhavi.TabStop = true;
            this.rbhavi.Text = "Havi";
            this.rbhavi.UseVisualStyleBackColor = true;
            this.rbhavi.CheckedChanged += new System.EventHandler(this.rbhavi_CheckedChanged);
            // 
            // rbosszes
            // 
            this.rbosszes.AutoSize = true;
            this.rbosszes.Location = new System.Drawing.Point(27, 27);
            this.rbosszes.Name = "rbosszes";
            this.rbosszes.Size = new System.Drawing.Size(65, 17);
            this.rbosszes.TabIndex = 0;
            this.rbosszes.TabStop = true;
            this.rbosszes.Text = "Összes";
            this.rbosszes.UseVisualStyleBackColor = true;
            // 
            // lbtetelszam
            // 
            this.lbtetelszam.AutoSize = true;
            this.lbtetelszam.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lbtetelszam.ForeColor = System.Drawing.Color.Red;
            this.lbtetelszam.Location = new System.Drawing.Point(387, 215);
            this.lbtetelszam.Name = "lbtetelszam";
            this.lbtetelszam.Size = new System.Drawing.Size(130, 20);
            this.lbtetelszam.TabIndex = 2;
            this.lbtetelszam.Text = "Tételek száma:";
            // 
            // lbosszeg
            // 
            this.lbosszeg.AutoSize = true;
            this.lbosszeg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lbosszeg.ForeColor = System.Drawing.Color.Red;
            this.lbosszeg.Location = new System.Drawing.Point(387, 258);
            this.lbosszeg.Name = "lbosszeg";
            this.lbosszeg.Size = new System.Drawing.Size(112, 20);
            this.lbosszeg.TabIndex = 3;
            this.lbosszeg.Text = "Összbevétel:";
            // 
            // frmstatisztika
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(748, 450);
            this.Controls.Add(this.lbosszeg);
            this.Controls.Add(this.lbtetelszam);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgadatok);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Name = "frmstatisztika";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Statisztika";
            this.Load += new System.EventHandler(this.frmstatisztika_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgadatok)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgadatok;
        private System.Windows.Forms.DataGridViewTextBoxColumn datum;
        private System.Windows.Forms.DataGridViewTextBoxColumn osszeg;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbhavi;
        private System.Windows.Forms.RadioButton rbosszes;
        private System.Windows.Forms.Label lbhonap;
        private System.Windows.Forms.ComboBox cbhonap;
        private System.Windows.Forms.Label lbtetelszam;
        private System.Windows.Forms.Label lbosszeg;
    }
}