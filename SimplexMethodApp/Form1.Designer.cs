namespace SimplexMethodApp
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtC1 = new System.Windows.Forms.TextBox();
            this.txtC2 = new System.Windows.Forms.TextBox();
            this.txtA11 = new System.Windows.Forms.TextBox();
            this.txtA12 = new System.Windows.Forms.TextBox();
            this.txtB1 = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.panelResults = new System.Windows.Forms.FlowLayoutPanel();
            this.lblResultText = new System.Windows.Forms.Label();
            this.txtA21 = new System.Windows.Forms.TextBox();
            this.txtA22 = new System.Windows.Forms.TextBox();
            this.txtB2 = new System.Windows.Forms.TextBox();
            this.txtA31 = new System.Windows.Forms.TextBox();
            this.txtB3 = new System.Windows.Forms.TextBox();
            this.txtA32 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(212, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Цільова функція (C1, C2)";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(12, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Обмеження 1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(12, 208);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Обмеження 2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(12, 289);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Обмеження 3";
            // 
            // txtC1
            // 
            this.txtC1.Location = new System.Drawing.Point(15, 49);
            this.txtC1.Name = "txtC1";
            this.txtC1.Size = new System.Drawing.Size(167, 22);
            this.txtC1.TabIndex = 4;
            // 
            // txtC2
            // 
            this.txtC2.Location = new System.Drawing.Point(236, 49);
            this.txtC2.Name = "txtC2";
            this.txtC2.Size = new System.Drawing.Size(167, 22);
            this.txtC2.TabIndex = 5;
            // 
            // txtA11
            // 
            this.txtA11.Location = new System.Drawing.Point(12, 165);
            this.txtA11.Name = "txtA11";
            this.txtA11.Size = new System.Drawing.Size(167, 22);
            this.txtA11.TabIndex = 6;
            // 
            // txtA12
            // 
            this.txtA12.Location = new System.Drawing.Point(224, 165);
            this.txtA12.Name = "txtA12";
            this.txtA12.Size = new System.Drawing.Size(167, 22);
            this.txtA12.TabIndex = 7;
            // 
            // txtB1
            // 
            this.txtB1.Location = new System.Drawing.Point(447, 165);
            this.txtB1.Name = "txtB1";
            this.txtB1.Size = new System.Drawing.Size(167, 22);
            this.txtB1.TabIndex = 8;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(188, 411);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(239, 47);
            this.btnCalculate.TabIndex = 9;
            this.btnCalculate.Text = "ОБРАХУВАТИ";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // panelResults
            // 
            this.panelResults.AutoScroll = true;
            this.panelResults.Location = new System.Drawing.Point(644, 86);
            this.panelResults.Name = "panelResults";
            this.panelResults.Size = new System.Drawing.Size(683, 228);
            this.panelResults.TabIndex = 10;
            // 
            // lblResultText
            // 
            this.lblResultText.AutoSize = true;
            this.lblResultText.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblResultText.Location = new System.Drawing.Point(639, 333);
            this.lblResultText.Name = "lblResultText";
            this.lblResultText.Size = new System.Drawing.Size(204, 25);
            this.lblResultText.TabIndex = 11;
            this.lblResultText.Text = "Результати розрахунків";
            // 
            // txtA21
            // 
            this.txtA21.Location = new System.Drawing.Point(12, 246);
            this.txtA21.Name = "txtA21";
            this.txtA21.Size = new System.Drawing.Size(167, 22);
            this.txtA21.TabIndex = 12;
            // 
            // txtA22
            // 
            this.txtA22.Location = new System.Drawing.Point(224, 249);
            this.txtA22.Name = "txtA22";
            this.txtA22.Size = new System.Drawing.Size(167, 22);
            this.txtA22.TabIndex = 13;
            // 
            // txtB2
            // 
            this.txtB2.Location = new System.Drawing.Point(447, 252);
            this.txtB2.Name = "txtB2";
            this.txtB2.Size = new System.Drawing.Size(167, 22);
            this.txtB2.TabIndex = 14;
            // 
            // txtA31
            // 
            this.txtA31.Location = new System.Drawing.Point(12, 326);
            this.txtA31.Name = "txtA31";
            this.txtA31.Size = new System.Drawing.Size(167, 22);
            this.txtA31.TabIndex = 15;
            // 
            // txtB3
            // 
            this.txtB3.Location = new System.Drawing.Point(447, 333);
            this.txtB3.Name = "txtB3";
            this.txtB3.Size = new System.Drawing.Size(167, 22);
            this.txtB3.TabIndex = 16;
            // 
            // txtA32
            // 
            this.txtA32.Location = new System.Drawing.Point(224, 329);
            this.txtA32.Name = "txtA32";
            this.txtA32.Size = new System.Drawing.Size(167, 22);
            this.txtA32.TabIndex = 17;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(183, 46);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 25);
            this.label5.TabIndex = 18;
            this.label5.Text = "x1 +";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(409, 46);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(89, 25);
            this.label6.TabIndex = 19;
            this.label6.Text = "x2 → max";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(177, 162);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 25);
            this.label7.TabIndex = 20;
            this.label7.Text = "x1 +";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(394, 162);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(47, 25);
            this.label8.TabIndex = 21;
            this.label8.Text = "x2 ≤";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(177, 245);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 25);
            this.label9.TabIndex = 22;
            this.label9.Text = "x1 +";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label10.Location = new System.Drawing.Point(394, 248);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(47, 25);
            this.label10.TabIndex = 23;
            this.label10.Text = "x2 ≤";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label11.Location = new System.Drawing.Point(177, 326);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(47, 25);
            this.label11.TabIndex = 24;
            this.label11.Text = "x1 +";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label12.Location = new System.Drawing.Point(394, 329);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 25);
            this.label12.TabIndex = 25;
            this.label12.Text = "x2 ≤";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1339, 552);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtA32);
            this.Controls.Add(this.txtB3);
            this.Controls.Add(this.txtA31);
            this.Controls.Add(this.txtB2);
            this.Controls.Add(this.txtA22);
            this.Controls.Add(this.txtA21);
            this.Controls.Add(this.lblResultText);
            this.Controls.Add(this.panelResults);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.txtB1);
            this.Controls.Add(this.txtA12);
            this.Controls.Add(this.txtA11);
            this.Controls.Add(this.txtC2);
            this.Controls.Add(this.txtC1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Розв\'язання задачі МП (Симплекс-метод)";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtC1;
        private System.Windows.Forms.TextBox txtC2;
        private System.Windows.Forms.TextBox txtA11;
        private System.Windows.Forms.TextBox txtA12;
        private System.Windows.Forms.TextBox txtB1;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.FlowLayoutPanel panelResults;
        private System.Windows.Forms.Label lblResultText;
        private System.Windows.Forms.TextBox txtA21;
        private System.Windows.Forms.TextBox txtA22;
        private System.Windows.Forms.TextBox txtB2;
        private System.Windows.Forms.TextBox txtA31;
        private System.Windows.Forms.TextBox txtB3;
        private System.Windows.Forms.TextBox txtA32;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
    }
}

