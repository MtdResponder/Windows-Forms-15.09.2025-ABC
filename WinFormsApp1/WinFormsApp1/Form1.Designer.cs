namespace WinFormsBasics
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Button btnHideText;
        private System.Windows.Forms.Button btnShowText;
        private System.Windows.Forms.Label lblCounter;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.ComboBox cmbOperation;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.ListBox lstHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblText = new System.Windows.Forms.Label();
            this.btnHideText = new System.Windows.Forms.Button();
            this.btnShowText = new System.Windows.Forms.Button();
            this.lblCounter = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.cmbOperation = new System.Windows.Forms.ComboBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this.lstHistory = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lblText
            // 
            this.lblText.AutoSize = true;
            this.lblText.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblText.Location = new System.Drawing.Point(16, 16);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(120, 25);
            this.lblText.TabIndex = 0;
            this.lblText.Text = "Привет, мир!";
            // 
            // btnHideText
            // 
            this.btnHideText.Location = new System.Drawing.Point(16, 52);
            this.btnHideText.Name = "btnHideText";
            this.btnHideText.Size = new System.Drawing.Size(110, 30);
            this.btnHideText.TabIndex = 1;
            this.btnHideText.Text = "Скрыть текст";
            this.btnHideText.UseVisualStyleBackColor = true;
            this.btnHideText.Click += new System.EventHandler(this.btnHideText_Click);
            // 
            // btnShowText
            // 
            this.btnShowText.Location = new System.Drawing.Point(136, 52);
            this.btnShowText.Name = "btnShowText";
            this.btnShowText.Size = new System.Drawing.Size(110, 30);
            this.btnShowText.TabIndex = 2;
            this.btnShowText.Text = "Показать текст";
            this.btnShowText.UseVisualStyleBackColor = true;
            this.btnShowText.Click += new System.EventHandler(this.btnShowText_Click);
            // 
            // lblCounter
            // 
            this.lblCounter.AutoSize = true;
            this.lblCounter.Location = new System.Drawing.Point(16, 96);
            this.lblCounter.Name = "lblCounter";
            this.lblCounter.Size = new System.Drawing.Size(74, 15);
            this.lblCounter.TabIndex = 3;
            this.lblCounter.Text = "Счётчик: 0";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(16, 124);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(70, 23);
            this.txtA.TabIndex = 4;
            // 
            // cmbOperation
            // 
            this.cmbOperation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperation.FormattingEnabled = true;
            this.cmbOperation.Location = new System.Drawing.Point(96, 124);
            this.cmbOperation.Name = "cmbOperation";
            this.cmbOperation.Size = new System.Drawing.Size(60, 23);
            this.cmbOperation.TabIndex = 5;
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(164, 124);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(70, 23);
            this.txtB.TabIndex = 6;
            // 
            // btnCalc
            // 
            this.btnCalc.Location = new System.Drawing.Point(244, 122);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(80, 26);
            this.btnCalc.TabIndex = 7;
            this.btnCalc.Text = "Посчитать";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // lstHistory
            // 
            this.lstHistory.FormattingEnabled = true;
            this.lstHistory.ItemHeight = 15;
            this.lstHistory.Location = new System.Drawing.Point(16, 160);
            this.lstHistory.Name = "lstHistory";
            this.lstHistory.Size = new System.Drawing.Size(308, 154);
            this.lstHistory.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(344, 330);
            this.Controls.Add(this.lstHistory);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.cmbOperation);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblCounter);
            this.Controls.Add(this.btnShowText);
            this.Controls.Add(this.btnHideText);
            this.Controls.Add(this.lblText);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "WinForms Basics";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
