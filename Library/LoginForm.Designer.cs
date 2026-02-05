namespace Library
{
    partial class LoginForm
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
            this.UxLoginButton = new System.Windows.Forms.Button();
            this.UxUsername = new System.Windows.Forms.TextBox();
            this.UxPassword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // UxLoginButton
            // 
            this.UxLoginButton.Enabled = false;
            this.UxLoginButton.Location = new System.Drawing.Point(126, 194);
            this.UxLoginButton.Name = "UxLoginButton";
            this.UxLoginButton.Size = new System.Drawing.Size(101, 59);
            this.UxLoginButton.TabIndex = 0;
            this.UxLoginButton.Text = "Login";
            this.UxLoginButton.UseVisualStyleBackColor = true;
            this.UxLoginButton.Click += new System.EventHandler(this.EventHandlerLoginButton);
            // 
            // UxUsername
            // 
            this.UxUsername.Location = new System.Drawing.Point(127, 83);
            this.UxUsername.Name = "UxUsername";
            this.UxUsername.Size = new System.Drawing.Size(100, 20);
            this.UxUsername.TabIndex = 1;
            this.UxUsername.TextChanged += new System.EventHandler(this.HandleTextBoxTextChanged);
            // 
            // UxPassword
            // 
            this.UxPassword.Location = new System.Drawing.Point(127, 137);
            this.UxPassword.Name = "UxPassword";
            this.UxPassword.Size = new System.Drawing.Size(100, 20);
            this.UxPassword.TabIndex = 2;
            this.UxPassword.TextChanged += new System.EventHandler(this.HandleTextBoxTextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(59, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Username:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Password:";
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 297);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.UxPassword);
            this.Controls.Add(this.UxUsername);
            this.Controls.Add(this.UxLoginButton);
            this.Name = "LoginForm";
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button UxLoginButton;
        private System.Windows.Forms.TextBox UxUsername;
        private System.Windows.Forms.TextBox UxPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

