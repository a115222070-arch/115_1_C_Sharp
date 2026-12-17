namespace PassByValueDemo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblOriginalValue;
        private System.Windows.Forms.TextBox txtOriginalValue;
        private System.Windows.Forms.Label lblModifiedValueLabel;
        private System.Windows.Forms.Label lblModifiedValue;
        private System.Windows.Forms.Label lblEditingValueLabel;
        private System.Windows.Forms.Label lblEditingValue;
        private System.Windows.Forms.Button btnStart;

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
            this.lblOriginalValue = new System.Windows.Forms.Label();
            this.txtOriginalValue = new System.Windows.Forms.TextBox();
            this.lblModifiedValueLabel = new System.Windows.Forms.Label();
            this.lblModifiedValue = new System.Windows.Forms.Label();
            this.lblEditingValueLabel = new System.Windows.Forms.Label();
            this.lblEditingValue = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblOriginalValue.AutoSize = true;
            this.lblOriginalValue.Location = new System.Drawing.Point(40, 35);
            this.lblOriginalValue.Name = "lblOriginalValue";
            this.lblOriginalValue.Size = new System.Drawing.Size(100, 15);
            this.lblOriginalValue.TabIndex = 0;
            this.lblOriginalValue.Text = "原本的值 : ";

            this.txtOriginalValue.Location = new System.Drawing.Point(160, 32);
            this.txtOriginalValue.Name = "txtOriginalValue";
            this.txtOriginalValue.Size = new System.Drawing.Size(250, 23);
            this.txtOriginalValue.TabIndex = 1;

            this.lblEditingValueLabel.AutoSize = true;
            this.lblEditingValueLabel.Location = new System.Drawing.Point(40, 80);
            this.lblEditingValueLabel.Name = "lblEditingValueLabel";
            this.lblEditingValueLabel.Size = new System.Drawing.Size(100, 15);
            this.lblEditingValueLabel.TabIndex = 2;
            this.lblEditingValueLabel.Text = "修改中的值 : ";

            this.lblEditingValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEditingValue.Location = new System.Drawing.Point(160, 77);
            this.lblEditingValue.Name = "lblEditingValue";
            this.lblEditingValue.Size = new System.Drawing.Size(250, 23);
            this.lblEditingValue.TabIndex = 3;

            this.lblModifiedValueLabel.AutoSize = true;
            this.lblModifiedValueLabel.Location = new System.Drawing.Point(40, 125);
            this.lblModifiedValueLabel.Name = "lblModifiedValueLabel";
            this.lblModifiedValueLabel.Size = new System.Drawing.Size(100, 15);
            this.lblModifiedValueLabel.TabIndex = 4;
            this.lblModifiedValueLabel.Text = "修改過後的值 : ";

            this.lblModifiedValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblModifiedValue.Location = new System.Drawing.Point(160, 122);
            this.lblModifiedValue.Name = "lblModifiedValue";
            this.lblModifiedValue.Size = new System.Drawing.Size(250, 23);
            this.lblModifiedValue.TabIndex = 5;

            this.btnStart.Location = new System.Drawing.Point(160, 170);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(100, 30);
            this.btnStart.TabIndex = 6;
            this.btnStart.Text = "開始";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 235);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblModifiedValue);
            this.Controls.Add(this.lblModifiedValueLabel);
            this.Controls.Add(this.lblEditingValue);
            this.Controls.Add(this.lblEditingValueLabel);
            this.Controls.Add(this.txtOriginalValue);
            this.Controls.Add(this.lblOriginalValue);
            this.Name = "Form1";
            this.Text = "Pass By Ref Demo";
            this.ResumeLayout(false);
            this.PerformLayout();
        }


    }
}
