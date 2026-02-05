namespace Server
{
    partial class ServerForm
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
            this.uxServerProductList = new System.Windows.Forms.ListBox();
            this.uxClientList = new System.Windows.Forms.ListBox();
            this.uxOpenAddProductBtn = new System.Windows.Forms.Button();
            this.UxAddProduct = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.uxFilter = new System.Windows.Forms.Button();
            this.uxByYear = new System.Windows.Forms.ComboBox();
            this.avgCarLabel = new System.Windows.Forms.Label();
            this.dealerSalesLabel = new System.Windows.Forms.Label();
            this.avgPriceLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // uxServerProductList
            // 
            this.uxServerProductList.FormattingEnabled = true;
            this.uxServerProductList.ItemHeight = 16;
            this.uxServerProductList.Location = new System.Drawing.Point(11, 28);
            this.uxServerProductList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.uxServerProductList.Name = "uxServerProductList";
            this.uxServerProductList.Size = new System.Drawing.Size(260, 388);
            this.uxServerProductList.TabIndex = 0;
            this.uxServerProductList.SelectedIndexChanged += new System.EventHandler(this.uxServerProductList_SelectedIndexChanged);
            // 
            // uxClientList
            // 
            this.uxClientList.FormattingEnabled = true;
            this.uxClientList.ItemHeight = 16;
            this.uxClientList.Location = new System.Drawing.Point(277, 28);
            this.uxClientList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.uxClientList.Name = "uxClientList";
            this.uxClientList.Size = new System.Drawing.Size(260, 388);
            this.uxClientList.TabIndex = 1;
            this.uxClientList.SelectedIndexChanged += new System.EventHandler(this.uxClientList_SelectedIndexChanged);
            // 
            // uxOpenAddProductBtn
            // 
            this.uxOpenAddProductBtn.Location = new System.Drawing.Point(0, 0);
            this.uxOpenAddProductBtn.Name = "uxOpenAddProductBtn";
            this.uxOpenAddProductBtn.Size = new System.Drawing.Size(75, 23);
            this.uxOpenAddProductBtn.TabIndex = 0;
            // 
            // UxAddProduct
            // 
            this.UxAddProduct.Location = new System.Drawing.Point(17, 481);
            this.UxAddProduct.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.UxAddProduct.Name = "UxAddProduct";
            this.UxAddProduct.Size = new System.Drawing.Size(100, 28);
            this.UxAddProduct.TabIndex = 2;
            this.UxAddProduct.Text = "Add Listings";
            this.UxAddProduct.UseVisualStyleBackColor = true;
            this.UxAddProduct.Click += new System.EventHandler(this.UxOpenAddProductBtn);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 6);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Dealerships";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(273, 6);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Cars";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(372, 423);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(160, 24);
            this.comboBox1.TabIndex = 6;
            // 
            // uxFilter
            // 
            this.uxFilter.Location = new System.Drawing.Point(414, 487);
            this.uxFilter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.uxFilter.Name = "uxFilter";
            this.uxFilter.Size = new System.Drawing.Size(84, 33);
            this.uxFilter.TabIndex = 7;
            this.uxFilter.Text = "Filter";
            this.uxFilter.UseVisualStyleBackColor = true;
            this.uxFilter.Click += new System.EventHandler(this.uxFilter_Click);
            // 
            // uxByYear
            // 
            this.uxByYear.FormattingEnabled = true;
            this.uxByYear.Location = new System.Drawing.Point(372, 455);
            this.uxByYear.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.uxByYear.Name = "uxByYear";
            this.uxByYear.Size = new System.Drawing.Size(160, 24);
            this.uxByYear.TabIndex = 8;
            // 
            // avgCarLabel
            // 
            this.avgCarLabel.AutoSize = true;
            this.avgCarLabel.Location = new System.Drawing.Point(411, 6);
            this.avgCarLabel.Name = "avgCarLabel";
            this.avgCarLabel.Size = new System.Drawing.Size(101, 16);
            this.avgCarLabel.TabIndex = 9;
            this.avgCarLabel.Text = "AvgCarMileage";
            // 
            // dealerSalesLabel
            // 
            this.dealerSalesLabel.AutoSize = true;
            this.dealerSalesLabel.Location = new System.Drawing.Point(14, 430);
            this.dealerSalesLabel.Name = "dealerSalesLabel";
            this.dealerSalesLabel.Size = new System.Drawing.Size(156, 16);
            this.dealerSalesLabel.TabIndex = 10;
            this.dealerSalesLabel.Text = "CurrentSalesFromDealer";
            // 
            // avgPriceLabel
            // 
            this.avgPriceLabel.AutoSize = true;
            this.avgPriceLabel.Location = new System.Drawing.Point(17, 458);
            this.avgPriceLabel.Name = "avgPriceLabel";
            this.avgPriceLabel.Size = new System.Drawing.Size(141, 16);
            this.avgPriceLabel.TabIndex = 11;
            this.avgPriceLabel.Text = "AvgPricesFromDealer";
            // 
            // ServerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(549, 522);
            this.Controls.Add(this.avgPriceLabel);
            this.Controls.Add(this.dealerSalesLabel);
            this.Controls.Add(this.avgCarLabel);
            this.Controls.Add(this.uxByYear);
            this.Controls.Add(this.uxFilter);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.UxAddProduct);
            this.Controls.Add(this.uxClientList);
            this.Controls.Add(this.uxServerProductList);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ServerForm";
            this.Text = "ServerForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox uxServerProductList;
        private System.Windows.Forms.ListBox uxClientList;
        private System.Windows.Forms.Button uxOpenAddProductBtn;
        private System.Windows.Forms.Button UxAddProduct;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button uxFilter;
        private System.Windows.Forms.ComboBox uxByYear;
        private System.Windows.Forms.Label avgCarLabel;
        private System.Windows.Forms.Label dealerSalesLabel;
        private System.Windows.Forms.Label avgPriceLabel;
    }
}

