namespace yeng
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rbMale = new RadioButton();
            rbFemale = new RadioButton();
            btnCheck = new Button();
            txtAge = new TextBox();
            lblResult = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // rbMale
            // 
            rbMale.AutoSize = true;
            rbMale.Font = new Font("Segoe UI", 12F);
            rbMale.Location = new Point(58, 56);
            rbMale.Name = "rbMale";
            rbMale.Size = new Size(62, 25);
            rbMale.TabIndex = 0;
            rbMale.TabStop = true;
            rbMale.Text = "Male";
            rbMale.UseVisualStyleBackColor = true;
            // 
            // rbFemale
            // 
            rbFemale.AutoSize = true;
            rbFemale.Font = new Font("Segoe UI", 12F);
            rbFemale.Location = new Point(162, 56);
            rbFemale.Name = "rbFemale";
            rbFemale.Size = new Size(78, 25);
            rbFemale.TabIndex = 1;
            rbFemale.TabStop = true;
            rbFemale.Text = "Female";
            rbFemale.UseVisualStyleBackColor = true;
            rbFemale.CheckedChanged += rbFemale_CheckedChanged;
            // 
            // btnCheck
            // 
            btnCheck.Font = new Font("Segoe UI", 12F);
            btnCheck.Location = new Point(58, 96);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(210, 41);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "Check";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 12F);
            txtAge.Location = new Point(58, 21);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(210, 29);
            txtAge.TabIndex = 3;
            txtAge.Text = "18";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 12F);
            lblResult.Location = new Point(58, 149);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(56, 21);
            lblResult.TabIndex = 4;
            lblResult.Text = "Result:";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCheck);
            panel1.Controls.Add(rbMale);
            panel1.Controls.Add(rbFemale);
            panel1.Controls.Add(txtAge);
            panel1.Controls.Add(lblResult);
            panel1.Location = new Point(297, 104);
            panel1.Name = "panel1";
            panel1.Size = new Size(328, 210);
            panel1.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(973, 501);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RadioButton rbMale;
        private RadioButton rbFemale;
        private Button btnCheck;
        private TextBox txtAge;
        private Label lblResult;
        private Panel panel1;
    }
}
