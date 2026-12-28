namespace YTA.Views
{
    partial class MainView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ytUserPanel = new Panel();
            labelChannelName = new Label();
            joinsCount = new Label();
            channelViewCount = new Label();
            videoCount = new Label();
            subCount = new Label();
            label3 = new Label();
            label4 = new Label();
            label2 = new Label();
            label5 = new Label();
            channelTitleBig = new Label();
            label1 = new Label();
            pictureBoxYT = new PictureBox();
            label6 = new Label();
            instagramUserPanel = new Panel();
            accountNameBig = new Label();
            label7 = new Label();
            accountViewCount = new Label();
            reelsCount = new Label();
            followCount = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            pictureBoxInstagram = new PictureBox();
            ytUserPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxYT).BeginInit();
            instagramUserPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInstagram).BeginInit();
            SuspendLayout();
            // 
            // ytUserPanel
            // 
            ytUserPanel.BackColor = SystemColors.ActiveCaption;
            ytUserPanel.Controls.Add(labelChannelName);
            ytUserPanel.Controls.Add(joinsCount);
            ytUserPanel.Controls.Add(channelViewCount);
            ytUserPanel.Controls.Add(videoCount);
            ytUserPanel.Controls.Add(subCount);
            ytUserPanel.Controls.Add(label3);
            ytUserPanel.Controls.Add(label4);
            ytUserPanel.Controls.Add(label2);
            ytUserPanel.Controls.Add(label5);
            ytUserPanel.Controls.Add(channelTitleBig);
            ytUserPanel.Controls.Add(label1);
            ytUserPanel.Controls.Add(pictureBoxYT);
            ytUserPanel.Location = new Point(0, 0);
            ytUserPanel.Name = "ytUserPanel";
            ytUserPanel.Size = new Size(776, 103);
            ytUserPanel.TabIndex = 0;
            ytUserPanel.Paint += ytUserPanel_Paint;
            // 
            // labelChannelName
            // 
            labelChannelName.AutoSize = true;
            labelChannelName.Location = new Point(3, 85);
            labelChannelName.Name = "labelChannelName";
            labelChannelName.Size = new Size(10, 15);
            labelChannelName.TabIndex = 17;
            labelChannelName.Text = ".";
            // 
            // joinsCount
            // 
            joinsCount.AutoSize = true;
            joinsCount.BackColor = Color.Transparent;
            joinsCount.Location = new Point(632, 55);
            joinsCount.Name = "joinsCount";
            joinsCount.Size = new Size(38, 15);
            joinsCount.TabIndex = 16;
            joinsCount.Text = "count";
            joinsCount.TextAlign = ContentAlignment.TopRight;
            // 
            // channelViewCount
            // 
            channelViewCount.AutoSize = true;
            channelViewCount.BackColor = Color.Transparent;
            channelViewCount.Location = new Point(632, 70);
            channelViewCount.Name = "channelViewCount";
            channelViewCount.Size = new Size(38, 15);
            channelViewCount.TabIndex = 15;
            channelViewCount.Text = "count";
            channelViewCount.TextAlign = ContentAlignment.TopRight;
            // 
            // videoCount
            // 
            videoCount.AutoSize = true;
            videoCount.BackColor = Color.Transparent;
            videoCount.Location = new Point(632, 85);
            videoCount.Name = "videoCount";
            videoCount.Size = new Size(38, 15);
            videoCount.TabIndex = 14;
            videoCount.Text = "count";
            videoCount.TextAlign = ContentAlignment.TopRight;
            // 
            // subCount
            // 
            subCount.AutoSize = true;
            subCount.BackColor = Color.Transparent;
            subCount.Location = new Point(632, 40);
            subCount.Name = "subCount";
            subCount.Size = new Size(38, 15);
            subCount.TabIndex = 11;
            subCount.Text = "count";
            subCount.TextAlign = ContentAlignment.TopRight;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Location = new Point(504, 55);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 10;
            label3.Text = "Joins";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Location = new Point(504, 40);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 9;
            label4.Text = "Subscribers";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(504, 85);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 8;
            label2.Text = "Videos";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Location = new Point(504, 70);
            label5.Name = "label5";
            label5.Size = new Size(84, 15);
            label5.TabIndex = 7;
            label5.Text = "Channel Views";
            // 
            // channelTitleBig
            // 
            channelTitleBig.AutoEllipsis = true;
            channelTitleBig.BackColor = Color.Transparent;
            channelTitleBig.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 186);
            channelTitleBig.Location = new Point(85, 3);
            channelTitleBig.Name = "channelTitleBig";
            channelTitleBig.RightToLeft = RightToLeft.No;
            channelTitleBig.Size = new Size(585, 37);
            channelTitleBig.TabIndex = 6;
            channelTitleBig.Text = "-";
            channelTitleBig.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(76, 21);
            label1.TabIndex = 0;
            label1.Text = "YouTube";
            // 
            // pictureBoxYT
            // 
            pictureBoxYT.BackColor = SystemColors.ActiveCaptionText;
            pictureBoxYT.Location = new Point(676, 3);
            pictureBoxYT.Name = "pictureBoxYT";
            pictureBoxYT.Size = new Size(97, 97);
            pictureBoxYT.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxYT.TabIndex = 0;
            pictureBoxYT.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(3, 0);
            label6.Name = "label6";
            label6.Size = new Size(87, 21);
            label6.TabIndex = 0;
            label6.Text = "Instagram";
            // 
            // instagramUserPanel
            // 
            instagramUserPanel.BackColor = Color.PaleGoldenrod;
            instagramUserPanel.Controls.Add(accountNameBig);
            instagramUserPanel.Controls.Add(label7);
            instagramUserPanel.Controls.Add(accountViewCount);
            instagramUserPanel.Controls.Add(reelsCount);
            instagramUserPanel.Controls.Add(followCount);
            instagramUserPanel.Controls.Add(label11);
            instagramUserPanel.Controls.Add(label12);
            instagramUserPanel.Controls.Add(label13);
            instagramUserPanel.Controls.Add(label14);
            instagramUserPanel.Controls.Add(label15);
            instagramUserPanel.Controls.Add(label6);
            instagramUserPanel.Controls.Add(pictureBoxInstagram);
            instagramUserPanel.Location = new Point(0, 109);
            instagramUserPanel.Name = "instagramUserPanel";
            instagramUserPanel.Size = new Size(776, 103);
            instagramUserPanel.TabIndex = 1;
            instagramUserPanel.Paint += instagramUserPanel_Paint;
            // 
            // accountNameBig
            // 
            accountNameBig.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            accountNameBig.AutoSize = true;
            accountNameBig.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 186);
            accountNameBig.Location = new Point(642, 3);
            accountNameBig.Name = "accountNameBig";
            accountNameBig.Size = new Size(28, 37);
            accountNameBig.TabIndex = 17;
            accountNameBig.Text = "-";
            accountNameBig.TextAlign = ContentAlignment.TopRight;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(632, 55);
            label7.Name = "label7";
            label7.Size = new Size(32, 15);
            label7.TabIndex = 16;
            label7.Text = "-----";
            label7.TextAlign = ContentAlignment.TopRight;
            // 
            // accountViewCount
            // 
            accountViewCount.AutoSize = true;
            accountViewCount.Location = new Point(632, 70);
            accountViewCount.Name = "accountViewCount";
            accountViewCount.Size = new Size(38, 15);
            accountViewCount.TabIndex = 15;
            accountViewCount.Text = "count";
            accountViewCount.TextAlign = ContentAlignment.TopRight;
            // 
            // reelsCount
            // 
            reelsCount.AutoSize = true;
            reelsCount.Location = new Point(632, 85);
            reelsCount.Name = "reelsCount";
            reelsCount.Size = new Size(38, 15);
            reelsCount.TabIndex = 14;
            reelsCount.Text = "count";
            reelsCount.TextAlign = ContentAlignment.TopRight;
            // 
            // followCount
            // 
            followCount.AutoSize = true;
            followCount.Location = new Point(632, 40);
            followCount.Name = "followCount";
            followCount.Size = new Size(38, 15);
            followCount.TabIndex = 11;
            followCount.Text = "count";
            followCount.TextAlign = ContentAlignment.TopRight;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(504, 55);
            label11.Name = "label11";
            label11.Size = new Size(103, 15);
            label11.TabIndex = 10;
            label11.Text = "Paid subscriptions";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(504, 40);
            label12.Name = "label12";
            label12.Size = new Size(57, 15);
            label12.TabIndex = 9;
            label12.Text = "Followers";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(504, 85);
            label13.Name = "label13";
            label13.Size = new Size(34, 15);
            label13.TabIndex = 8;
            label13.Text = "Reels";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(504, 70);
            label14.Name = "label14";
            label14.Size = new Size(85, 15);
            label14.TabIndex = 7;
            label14.Text = "Account Views";
            // 
            // label15
            // 
            label15.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 186);
            label15.Location = new Point(1218, 3);
            label15.Name = "label15";
            label15.Size = new Size(28, 37);
            label15.TabIndex = 6;
            label15.Text = "-";
            label15.TextAlign = ContentAlignment.TopRight;
            // 
            // pictureBoxInstagram
            // 
            pictureBoxInstagram.BackColor = SystemColors.ActiveCaptionText;
            pictureBoxInstagram.Location = new Point(676, 3);
            pictureBoxInstagram.Name = "pictureBoxInstagram";
            pictureBoxInstagram.Size = new Size(97, 97);
            pictureBoxInstagram.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxInstagram.TabIndex = 0;
            pictureBoxInstagram.TabStop = false;
            // 
            // MainView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(instagramUserPanel);
            Controls.Add(ytUserPanel);
            Name = "MainView";
            Size = new Size(776, 602);
            Load += MainView_Load;
            ytUserPanel.ResumeLayout(false);
            ytUserPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxYT).EndInit();
            instagramUserPanel.ResumeLayout(false);
            instagramUserPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxInstagram).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel ytUserPanel;
        private Label label1;
        public PictureBox pictureBox1;
        private Label label5;
        private Label label3;
        private Label label4;
        private Label label2;
        private Label label6;
        private Panel instagramUserPanel;
        private Label label7;
        private Label accountViewCount;
        private Label reelsCount;
        private Label followCount;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private PictureBox pictureBoxInstagram;
        private Label accountNameBig;
        public Label subCount;
        public Label videoCount;
        public Label joinsCount;
        public Label channelViewCount;
        public PictureBox pictureBoxYT;
        public Label labelChannelName;
        public Label channelTitleBig;
    }
}
