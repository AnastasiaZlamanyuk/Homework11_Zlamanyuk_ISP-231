namespace Homework11_Zlamanyuk_ISP_231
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
            this.rightLBL = new System.Windows.Forms.Label();
            this.wrongLBL = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.inputBox = new System.Windows.Forms.TextBox();
            this.wordLBL = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rightLBL
            // 
            this.rightLBL.AutoSize = true;
            this.rightLBL.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rightLBL.Location = new System.Drawing.Point(12, 9);
            this.rightLBL.Name = "rightLBL";
            this.rightLBL.Size = new System.Drawing.Size(236, 26);
            this.rightLBL.TabIndex = 0;
            this.rightLBL.Text = "Правильных слов: 0";
            // 
            // wrongLBL
            // 
            this.wrongLBL.AutoSize = true;
            this.wrongLBL.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.wrongLBL.Location = new System.Drawing.Point(410, 9);
            this.wrongLBL.Name = "wrongLBL";
            this.wrongLBL.Size = new System.Drawing.Size(262, 26);
            this.wrongLBL.TabIndex = 1;
            this.wrongLBL.Text = "Неправильных слов: 0";
            this.wrongLBL.Click += new System.EventHandler(this.wrongLBL_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(122, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(424, 26);
            this.label3.TabIndex = 2;
            this.label3.Text = "Нажмите Enter, чттобы ввести слово";
            // 
            // inputBox
            // 
            this.inputBox.Font = new System.Drawing.Font("Lucida Handwriting", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.inputBox.Location = new System.Drawing.Point(210, 207);
            this.inputBox.Name = "inputBox";
            this.inputBox.Size = new System.Drawing.Size(226, 33);
            this.inputBox.TabIndex = 4;
            this.inputBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.inputBox_KeyDown);
            // 
            // wordLBL
            // 
            this.wordLBL.AutoSize = true;
            this.wordLBL.BackColor = System.Drawing.Color.Cornsilk;
            this.wordLBL.Font = new System.Drawing.Font("Marlett", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.wordLBL.Location = new System.Drawing.Point(281, 94);
            this.wordLBL.Name = "wordLBL";
            this.wordLBL.Size = new System.Drawing.Size(0, 32);
            this.wordLBL.TabIndex = 5;
            this.wordLBL.Click += new System.EventHandler(this.wordLBL_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 261);
            this.Controls.Add(this.wordLBL);
            this.Controls.Add(this.inputBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.wrongLBL);
            this.Controls.Add(this.rightLBL);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Typing Game";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label rightLBL;
        private System.Windows.Forms.Label wrongLBL;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox inputBox;
        private System.Windows.Forms.Label wordLBL;
    }
}

