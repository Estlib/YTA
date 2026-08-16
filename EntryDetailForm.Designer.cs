using YTA.DBDomain.Models;

namespace YTA
{
    partial class EntryDetailForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private readonly YTContent _entry;
        public bool EditRequested { get; private set; } = false;
        public Guid EntryID => _entry.ID;
        public bool DeleteRequested { get; private set; } = false;
        public EntryDetailForm(YTContent entry)
        {
            InitializeComponent();

            _entry = entry;

            LoadEntryData();
        }

        private void LoadEntryData()
        {
            lblTitle.Text = _entry.Title;
            lblMediaType.Text = _entry.ThisMediaIs.ToString();
            lblScheduledTime.Text = _entry.YTAHandleTime_PassedToYTAt.ToString("yyyy-MM-dd HH:mm");
            lblPrivacy.Text = _entry.Privacy.ToString();
            lblCategory.Text = _entry.CategoryID;

            tboxDescription.Text = _entry.Description;
            tboxTags.Text = _entry.VideoTags;

            btnOpenVideoFolder.Enabled = !string.IsNullOrWhiteSpace(_entry.LocalVideoPath)
    && File.Exists(_entry.LocalVideoPath);

            btnOpenThumbnailFolder.Enabled = !string.IsNullOrWhiteSpace(_entry.LocalImagePath)
                && File.Exists(_entry.LocalImagePath);

            btnOpenYoutube.Enabled = !string.IsNullOrWhiteSpace(_entry.VideoLink);
            btnCopyYoutubeLink.Enabled = !string.IsNullOrWhiteSpace(_entry.VideoLink);

            lblUploadStatus.Text = string.IsNullOrWhiteSpace(_entry.VideoID)
                ? "Not uploaded"
                : "Uploaded";

            tboxPlaylists.Text = string.IsNullOrWhiteSpace(_entry.ListsNames)
                ? "No playlists selected"
                : _entry.ListsNames;

            LoadThumbnail();
        }
        private void LoadThumbnail()
        {
            if (string.IsNullOrWhiteSpace(_entry.LocalImagePath))
                return;

            if (!File.Exists(_entry.LocalImagePath))
                return;

            using FileStream stream = new FileStream(_entry.LocalImagePath, FileMode.Open, FileAccess.Read);
            pictureThumbnail.Image = Image.FromStream(stream);
            pictureThumbnail.SizeMode = PictureBoxSizeMode.Zoom;
        }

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
            lblTitle = new Label();
            label1 = new Label();
            lblMediaType = new Label();
            label2 = new Label();
            lblScheduledTime = new Label();
            label3 = new Label();
            lblPrivacy = new Label();
            label4 = new Label();
            lblCategory = new Label();
            label5 = new Label();
            tboxDescription = new TextBox();
            label6 = new Label();
            tboxTags = new TextBox();
            label7 = new Label();
            tboxPlaylists = new TextBox();
            lblUploadStatus = new Label();
            label9 = new Label();
            pictureThumbnail = new PictureBox();
            label8 = new Label();
            btnOpenVideoFolder = new Button();
            groupBox1 = new GroupBox();
            btnDeleteEntry = new Button();
            btnEditEntry = new Button();
            btnCopyYoutubeLink = new Button();
            btnOpenYoutube = new Button();
            btnOpenThumbnailFolder = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureThumbnail).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(55, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "title";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(12, 41);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 1;
            label1.Text = "Media Type:";
            label1.Click += label1_Click;
            // 
            // lblMediaType
            // 
            lblMediaType.AutoSize = true;
            lblMediaType.Location = new Point(88, 41);
            lblMediaType.Name = "lblMediaType";
            lblMediaType.Size = new Size(64, 15);
            lblMediaType.TabIndex = 2;
            lblMediaType.Text = "MediaType";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(378, 41);
            label2.Name = "label2";
            label2.Size = new Size(118, 15);
            label2.TabIndex = 3;
            label2.Text = "Upload scheduled at:";
            // 
            // lblScheduledTime
            // 
            lblScheduledTime.AutoSize = true;
            lblScheduledTime.Location = new Point(502, 41);
            lblScheduledTime.Name = "lblScheduledTime";
            lblScheduledTime.Size = new Size(123, 15);
            lblScheduledTime.TabIndex = 4;
            lblScheduledTime.Text = "yyyy-MM-dd HH:mm";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(202, 41);
            label3.Name = "label3";
            label3.Size = new Size(48, 15);
            label3.TabIndex = 5;
            label3.Text = "Privacy:";
            // 
            // lblPrivacy
            // 
            lblPrivacy.AutoSize = true;
            lblPrivacy.Location = new Point(256, 41);
            lblPrivacy.Name = "lblPrivacy";
            lblPrivacy.Size = new Size(69, 15);
            lblPrivacy.TabIndex = 6;
            lblPrivacy.Text = "PrivacyType";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(12, 56);
            label4.Name = "label4";
            label4.Size = new Size(124, 15);
            label4.TabIndex = 7;
            label4.Text = "Category on YouTube:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(142, 56);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(55, 15);
            lblCategory.TabIndex = 8;
            lblCategory.Text = "Category";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 93);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 9;
            label5.Text = "Description:";
            // 
            // tboxDescription
            // 
            tboxDescription.Location = new Point(12, 112);
            tboxDescription.Multiline = true;
            tboxDescription.Name = "tboxDescription";
            tboxDescription.ReadOnly = true;
            tboxDescription.ScrollBars = ScrollBars.Vertical;
            tboxDescription.Size = new Size(512, 194);
            tboxDescription.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 309);
            label6.Name = "label6";
            label6.Size = new Size(65, 15);
            label6.TabIndex = 11;
            label6.Text = "Video tags:";
            // 
            // tboxTags
            // 
            tboxTags.Location = new Point(12, 327);
            tboxTags.Multiline = true;
            tboxTags.Name = "tboxTags";
            tboxTags.ReadOnly = true;
            tboxTags.ScrollBars = ScrollBars.Vertical;
            tboxTags.Size = new Size(185, 111);
            tboxTags.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(203, 309);
            label7.Name = "label7";
            label7.Size = new Size(52, 15);
            label7.TabIndex = 13;
            label7.Text = "Playlists:";
            // 
            // tboxPlaylists
            // 
            tboxPlaylists.Location = new Point(203, 327);
            tboxPlaylists.Multiline = true;
            tboxPlaylists.Name = "tboxPlaylists";
            tboxPlaylists.ReadOnly = true;
            tboxPlaylists.ScrollBars = ScrollBars.Vertical;
            tboxPlaylists.Size = new Size(185, 111);
            tboxPlaylists.TabIndex = 14;
            // 
            // lblUploadStatus
            // 
            lblUploadStatus.AutoSize = true;
            lblUploadStatus.Location = new Point(458, 56);
            lblUploadStatus.Name = "lblUploadStatus";
            lblUploadStatus.Size = new Size(22, 15);
            lblUploadStatus.TabIndex = 15;
            lblUploadStatus.Text = "---";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = SystemColors.ControlDarkDark;
            label9.Location = new Point(378, 56);
            label9.Name = "label9";
            label9.Size = new Size(82, 15);
            label9.TabIndex = 16;
            label9.Text = "Upload status:";
            // 
            // pictureThumbnail
            // 
            pictureThumbnail.Location = new Point(530, 112);
            pictureThumbnail.Name = "pictureThumbnail";
            pictureThumbnail.Size = new Size(258, 194);
            pictureThumbnail.TabIndex = 17;
            pictureThumbnail.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(530, 93);
            label8.Name = "label8";
            label8.Size = new Size(67, 15);
            label8.TabIndex = 18;
            label8.Text = "Thumbnail:";
            // 
            // btnOpenVideoFolder
            // 
            btnOpenVideoFolder.Location = new Point(47, 22);
            btnOpenVideoFolder.Name = "btnOpenVideoFolder";
            btnOpenVideoFolder.Size = new Size(143, 23);
            btnOpenVideoFolder.TabIndex = 19;
            btnOpenVideoFolder.Text = "Local video file";
            btnOpenVideoFolder.UseVisualStyleBackColor = true;
            btnOpenVideoFolder.Click += btnOpenVideoFolder_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnDeleteEntry);
            groupBox1.Controls.Add(btnEditEntry);
            groupBox1.Controls.Add(btnCopyYoutubeLink);
            groupBox1.Controls.Add(btnOpenYoutube);
            groupBox1.Controls.Add(btnOpenThumbnailFolder);
            groupBox1.Controls.Add(btnOpenVideoFolder);
            groupBox1.Location = new Point(397, 312);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(391, 126);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Activities:";
            // 
            // btnDeleteEntry
            // 
            btnDeleteEntry.Location = new Point(196, 80);
            btnDeleteEntry.Name = "btnDeleteEntry";
            btnDeleteEntry.Size = new Size(143, 23);
            btnDeleteEntry.TabIndex = 24;
            btnDeleteEntry.Text = "Delete entry";
            btnDeleteEntry.UseVisualStyleBackColor = true;
            btnDeleteEntry.Click += btnDeleteEntry_Click;
            // 
            // btnEditEntry
            // 
            btnEditEntry.Location = new Point(47, 80);
            btnEditEntry.Name = "btnEditEntry";
            btnEditEntry.Size = new Size(143, 23);
            btnEditEntry.TabIndex = 23;
            btnEditEntry.Text = "Edit entry";
            btnEditEntry.UseVisualStyleBackColor = true;
            btnEditEntry.Click += btnEditEntry_Click;
            // 
            // btnCopyYoutubeLink
            // 
            btnCopyYoutubeLink.Location = new Point(196, 51);
            btnCopyYoutubeLink.Name = "btnCopyYoutubeLink";
            btnCopyYoutubeLink.Size = new Size(143, 23);
            btnCopyYoutubeLink.TabIndex = 22;
            btnCopyYoutubeLink.Text = "Copy Link";
            btnCopyYoutubeLink.UseVisualStyleBackColor = true;
            btnCopyYoutubeLink.Click += btnCopyYoutubeLink_Click;
            // 
            // btnOpenYoutube
            // 
            btnOpenYoutube.Location = new Point(196, 22);
            btnOpenYoutube.Name = "btnOpenYoutube";
            btnOpenYoutube.Size = new Size(143, 23);
            btnOpenYoutube.TabIndex = 21;
            btnOpenYoutube.Text = "Open in browser";
            btnOpenYoutube.UseVisualStyleBackColor = true;
            btnOpenYoutube.Click += btnOpenYoutube_Click;
            // 
            // btnOpenThumbnailFolder
            // 
            btnOpenThumbnailFolder.Location = new Point(47, 51);
            btnOpenThumbnailFolder.Name = "btnOpenThumbnailFolder";
            btnOpenThumbnailFolder.Size = new Size(143, 23);
            btnOpenThumbnailFolder.TabIndex = 20;
            btnOpenThumbnailFolder.Text = "Local thumbnail file";
            btnOpenThumbnailFolder.UseVisualStyleBackColor = true;
            btnOpenThumbnailFolder.Click += btnOpenThumbnailFolder_Click;
            // 
            // EntryDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(label8);
            Controls.Add(pictureThumbnail);
            Controls.Add(label9);
            Controls.Add(lblUploadStatus);
            Controls.Add(tboxPlaylists);
            Controls.Add(label7);
            Controls.Add(tboxTags);
            Controls.Add(label6);
            Controls.Add(tboxDescription);
            Controls.Add(label5);
            Controls.Add(lblCategory);
            Controls.Add(label4);
            Controls.Add(lblPrivacy);
            Controls.Add(label3);
            Controls.Add(lblScheduledTime);
            Controls.Add(label2);
            Controls.Add(lblMediaType);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EntryDetailForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "EntryDetailForm";
            ((System.ComponentModel.ISupportInitialize)pictureThumbnail).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private Label lblMediaType;
        private Label label2;
        private Label lblScheduledTime;
        private Label label3;
        private Label lblPrivacy;
        private Label label4;
        private Label lblCategory;
        private Label label5;
        private TextBox tboxDescription;
        private Label label6;
        private TextBox tboxTags;
        private Label label7;
        private TextBox tboxPlaylists;
        private Label lblUploadStatus;
        private Label label9;
        private PictureBox pictureThumbnail;
        private Label label8;
        private Button btnOpenVideoFolder;
        private GroupBox groupBox1;
        private Button btnCopyYoutubeLink;
        private Button btnOpenYoutube;
        private Button btnOpenThumbnailFolder;
        private Button btnDeleteEntry;
        private Button btnEditEntry;
    }
}