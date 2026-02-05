namespace Server
{
    partial class AddProductForm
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
            this.uxProductList = new System.Windows.Forms.ListBox();
            this.uxAddProductBtn = new System.Windows.Forms.Button();
            this.UxPRoductBtn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // uxProductList
            // 
            this.uxProductList.FormattingEnabled = true;
            this.uxProductList.Location = new System.Drawing.Point(9, 0);
            this.uxProductList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.uxProductList.Name = "uxProductList";
            this.uxProductList.Size = new System.Drawing.Size(223, 316);
            this.uxProductList.TabIndex = 0;
            // 
            // uxAddProductBtn
            // 
            this.uxAddProductBtn.Location = new System.Drawing.Point(0, 0);
            this.uxAddProductBtn.Name = "uxAddProductBtn";
            this.uxAddProductBtn.Size = new System.Drawing.Size(75, 23);
            this.uxAddProductBtn.TabIndex = 0;
            // 
            // UxPRoductBtn
            // 
            this.UxPRoductBtn.Location = new System.Drawing.Point(156, 321);
            this.UxPRoductBtn.Name = "UxPRoductBtn";
            this.UxPRoductBtn.Size = new System.Drawing.Size(76, 23);
            this.UxPRoductBtn.TabIndex = 1;
            this.UxPRoductBtn.Text = "Submit";
            this.UxPRoductBtn.UseVisualStyleBackColor = true;
            this.UxPRoductBtn.Click += new System.EventHandler(this.UxPRoductBtn_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(9, 321);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Add Car";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // AddProductForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(238, 366);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.UxPRoductBtn);
            this.Controls.Add(this.uxProductList);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AddProductForm";
            this.Text = "AddProductForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox uxProductList;
        private System.Windows.Forms.Button uxAddProductBtn;
        private System.Windows.Forms.Button UxAddProduct;
        private System.Windows.Forms.Button UxPRoductBtn;
        private System.Windows.Forms.Button button1;
    }
}