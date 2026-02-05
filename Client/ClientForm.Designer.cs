namespace Client
{
    partial class ClientForm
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
            label1 = new Label();
            uxProducts = new ListBox();
            uxBid = new Button();
            uxDate = new Label();
            uxStatus = new Label();
            uxNumBids = new Label();
            uxMinBids = new Label();
            uxStatusBox = new Panel();
            UxUserBid = new TextBox();
            UxTopBidder = new Label();
            uxProduceName = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(306, 13);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 0;
            label1.Text = "Listings";
            // 
            // uxProducts
            // 
            uxProducts.FormattingEnabled = true;
            uxProducts.ItemHeight = 15;
            uxProducts.Location = new Point(247, 45);
            uxProducts.Name = "uxProducts";
            uxProducts.Size = new Size(170, 244);
            uxProducts.TabIndex = 1;
            uxProducts.SelectedIndexChanged += uxProducts_SelectedIndexChanged;
            // 
            // uxBid
            // 
            uxBid.Location = new Point(48, 243);
            uxBid.Name = "uxBid";
            uxBid.Size = new Size(115, 23);
            uxBid.TabIndex = 2;
            uxBid.Text = "Open Listing";
            uxBid.UseVisualStyleBackColor = true;
            uxBid.Click += uxBid_Click;
            // 
            // uxDate
            // 
            uxDate.AutoSize = true;
            uxDate.Location = new Point(29, 72);
            uxDate.Name = "uxDate";
            uxDate.Size = new Size(31, 15);
            uxDate.TabIndex = 4;
            uxDate.Text = "Date";
            // 
            // uxStatus
            // 
            uxStatus.AutoSize = true;
            uxStatus.Location = new Point(29, 101);
            uxStatus.Name = "uxStatus";
            uxStatus.Size = new Size(45, 15);
            uxStatus.TabIndex = 5;
            uxStatus.Text = "Status: ";
            // 
            // uxNumBids
            // 
            uxNumBids.AutoSize = true;
            uxNumBids.Location = new Point(107, 143);
            uxNumBids.Name = "uxNumBids";
            uxNumBids.Size = new Size(56, 15);
            uxNumBids.TabIndex = 6;
            uxNumBids.Text = "NumBids";
            // 
            // uxMinBids
            // 
            uxMinBids.AutoSize = true;
            uxMinBids.Location = new Point(29, 186);
            uxMinBids.Name = "uxMinBids";
            uxMinBids.Size = new Size(113, 15);
            uxMinBids.TabIndex = 7;
            uxMinBids.Text = "Minimum bid $#.##";
            // 
            // uxStatusBox
            // 
            uxStatusBox.BackColor = Color.Lime;
            uxStatusBox.Location = new Point(96, 101);
            uxStatusBox.Name = "uxStatusBox";
            uxStatusBox.Size = new Size(27, 15);
            uxStatusBox.TabIndex = 8;
            // 
            // UxUserBid
            // 
            UxUserBid.Location = new Point(29, 140);
            UxUserBid.Name = "UxUserBid";
            UxUserBid.Size = new Size(72, 23);
            UxUserBid.TabIndex = 10;
            // 
            // UxTopBidder
            // 
            UxTopBidder.AutoSize = true;
            UxTopBidder.Location = new Point(132, 45);
            UxTopBidder.Name = "UxTopBidder";
            UxTopBidder.Size = new Size(69, 15);
            UxTopBidder.TabIndex = 11;
            UxTopBidder.Text = "Top Bidder: ";
            // 
            // uxProduceName
            // 
            uxProduceName.AutoSize = true;
            uxProduceName.Location = new Point(29, 45);
            uxProduceName.Name = "uxProduceName";
            uxProduceName.Size = new Size(83, 15);
            uxProduceName.TabIndex = 3;
            uxProduceName.Text = "ProduceName";
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(431, 313);
            Controls.Add(UxTopBidder);
            Controls.Add(UxUserBid);
            Controls.Add(uxStatusBox);
            Controls.Add(uxMinBids);
            Controls.Add(uxNumBids);
            Controls.Add(uxStatus);
            Controls.Add(uxDate);
            Controls.Add(uxProduceName);
            Controls.Add(uxBid);
            Controls.Add(uxProducts);
            Controls.Add(label1);
            Name = "ClientForm";
            Text = "ClientForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox uxProducts;
        private Button uxBid;
        private Label uxDate;
        private Label uxStatus;
        private Label uxNumBids;
        private Label uxMinBids;
        private Panel uxStatusBox;
        private TextBox UxUserBid;
        private Label UxTopBidder;
        private Label uxProduceName;
    }
}