namespace GuessANumber
{
    partial class Form1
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
            this.btn = new System.Windows.Forms.Button();
            this.numUP = new System.Windows.Forms.NumericUpDown();
            this.lbl = new System.Windows.Forms.Label();
            this.rtxt = new System.Windows.Forms.RichTextBox();
            this.lblG = new System.Windows.Forms.Label();
            this.numGG = new System.Windows.Forms.Label();
            this.btnr = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numUP)).BeginInit();
            this.SuspendLayout();
            // 
            // btn
            // 
            this.btn.Location = new System.Drawing.Point(216, 137);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(75, 23);
            this.btn.TabIndex = 0;
            this.btn.Text = "Check";
            this.btn.UseVisualStyleBackColor = true;
            this.btn.Click += new System.EventHandler(this.btn_Click);
            // 
            // numUP
            // 
            this.numUP.Location = new System.Drawing.Point(60, 137);
            this.numUP.Name = "numUP";
            this.numUP.Size = new System.Drawing.Size(120, 20);
            this.numUP.TabIndex = 1;
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Location = new System.Drawing.Point(57, 87);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(149, 13);
            this.lbl.TabIndex = 3;
            this.lbl.Text = "Guess a number between 0-9:";
            // 
            // rtxt
            // 
            this.rtxt.Location = new System.Drawing.Point(372, 56);
            this.rtxt.Name = "rtxt";
            this.rtxt.Size = new System.Drawing.Size(203, 262);
            this.rtxt.TabIndex = 4;
            this.rtxt.Text = "";
            // 
            // lblG
            // 
            this.lblG.AutoSize = true;
            this.lblG.Location = new System.Drawing.Point(60, 238);
            this.lblG.Name = "lblG";
            this.lblG.Size = new System.Drawing.Size(106, 13);
            this.lblG.TabIndex = 5;
            this.lblG.Text = "Number of Guesses: ";
            // 
            // numGG
            // 
            this.numGG.AutoSize = true;
            this.numGG.Location = new System.Drawing.Point(167, 238);
            this.numGG.Name = "numGG";
            this.numGG.Size = new System.Drawing.Size(13, 13);
            this.numGG.TabIndex = 6;
            this.numGG.Text = "0";
            // 
            // btnr
            // 
            this.btnr.Location = new System.Drawing.Point(251, 228);
            this.btnr.Name = "btnr";
            this.btnr.Size = new System.Drawing.Size(75, 23);
            this.btnr.TabIndex = 7;
            this.btnr.Text = "Reset";
            this.btnr.UseVisualStyleBackColor = true;
            this.btnr.Click += new System.EventHandler(this.btnr_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(633, 403);
            this.Controls.Add(this.btnr);
            this.Controls.Add(this.numGG);
            this.Controls.Add(this.lblG);
            this.Controls.Add(this.rtxt);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.numUP);
            this.Controls.Add(this.btn);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numUP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn;
        private System.Windows.Forms.NumericUpDown numUP;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.RichTextBox rtxt;
        private System.Windows.Forms.Label lblG;
        private System.Windows.Forms.Label numGG;
        private System.Windows.Forms.Button btnr;
    }
}

