namespace YTA.Views
{
    partial class EntryToolView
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
            label1 = new Label();
            cboxWhichPrefab = new ComboBox();
            label2 = new Label();
            cboxMediaType = new ComboBox();
            label3 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label4 = new Label();
            btnFileBrowser = new Button();
            tboxVideopath = new TextBox();
            tboxImagepath = new TextBox();
            btnImageBrowser = new Button();
            label5 = new Label();
            label6 = new Label();
            radioPrivate = new RadioButton();
            radioUnlisted = new RadioButton();
            radioPublic = new RadioButton();
            label7 = new Label();
            tickProduct = new CheckBox();
            tickRobot = new CheckBox();
            tickChild = new CheckBox();
            cboxCategory = new ComboBox();
            label8 = new Label();
            label9 = new Label();
            tboxTitle = new TextBox();
            label10 = new Label();
            charCount = new Label();
            label11 = new Label();
            tboxDescription = new TextBox();
            descCount = new Label();
            label13 = new Label();
            tboxTags = new TextBox();
            label12 = new Label();
            label14 = new Label();
            label15 = new Label();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            fboxPlaylists = new FlowLayoutPanel();
            label16 = new Label();
            btnAddEntry = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 3);
            label1.Name = "label1";
            label1.Size = new Size(82, 15);
            label1.TabIndex = 0;
            label1.Text = "Load a prefab:";
            // 
            // cboxWhichPrefab
            // 
            cboxWhichPrefab.FormattingEnabled = true;
            cboxWhichPrefab.Location = new Point(91, 0);
            cboxWhichPrefab.Name = "cboxWhichPrefab";
            cboxWhichPrefab.Size = new Size(272, 23);
            cboxWhichPrefab.TabIndex = 23;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(369, 3);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 24;
            label2.Text = "Set media type:";
            // 
            // cboxMediaType
            // 
            cboxMediaType.FormattingEnabled = true;
            cboxMediaType.Location = new Point(463, 0);
            cboxMediaType.Name = "cboxMediaType";
            cboxMediaType.Size = new Size(78, 23);
            cboxMediaType.TabIndex = 25;
            cboxMediaType.SelectedIndexChanged += cboxMediaType_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(354, 41);
            label3.Name = "label3";
            label3.Size = new Size(103, 15);
            label3.TabIndex = 26;
            label3.Text = "Set media privacy:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm";
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(649, 0);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(124, 23);
            dateTimePicker1.TabIndex = 28;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(550, 3);
            label4.Name = "label4";
            label4.Size = new Size(93, 15);
            label4.TabIndex = 29;
            label4.Text = "Set upload time:";
            // 
            // btnFileBrowser
            // 
            btnFileBrowser.BackColor = Color.Transparent;
            btnFileBrowser.FlatAppearance.BorderColor = Color.White;
            btnFileBrowser.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnFileBrowser.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnFileBrowser.FlatStyle = FlatStyle.Flat;
            btnFileBrowser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFileBrowser.ForeColor = Color.White;
            btnFileBrowser.Location = new Point(3, 59);
            btnFileBrowser.Name = "btnFileBrowser";
            btnFileBrowser.Size = new Size(160, 90);
            btnFileBrowser.TabIndex = 31;
            btnFileBrowser.Text = "Browse...";
            btnFileBrowser.UseVisualStyleBackColor = false;
            btnFileBrowser.Click += btnFileBrowser_Click;
            btnFileBrowser.Paint += btnFileBrowser_Paint;
            // 
            // tboxVideopath
            // 
            tboxVideopath.Location = new Point(3, 155);
            tboxVideopath.Name = "tboxVideopath";
            tboxVideopath.PlaceholderText = "Video location on disk";
            tboxVideopath.Size = new Size(160, 23);
            tboxVideopath.TabIndex = 30;
            // 
            // tboxImagepath
            // 
            tboxImagepath.Location = new Point(168, 155);
            tboxImagepath.Name = "tboxImagepath";
            tboxImagepath.PlaceholderText = "Thumbnail location on disk";
            tboxImagepath.Size = new Size(160, 23);
            tboxImagepath.TabIndex = 32;
            // 
            // btnImageBrowser
            // 
            btnImageBrowser.FlatAppearance.BorderColor = Color.White;
            btnImageBrowser.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnImageBrowser.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnImageBrowser.FlatStyle = FlatStyle.Flat;
            btnImageBrowser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnImageBrowser.ForeColor = Color.White;
            btnImageBrowser.Location = new Point(168, 59);
            btnImageBrowser.Name = "btnImageBrowser";
            btnImageBrowser.Size = new Size(160, 90);
            btnImageBrowser.TabIndex = 33;
            btnImageBrowser.Text = "Browse...";
            btnImageBrowser.UseVisualStyleBackColor = true;
            btnImageBrowser.Click += btnImageBrowser_Click;
            btnImageBrowser.Paint += btnImageBrowser_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(3, 41);
            label5.Name = "label5";
            label5.Size = new Size(92, 15);
            label5.TabIndex = 34;
            label5.Text = "Select video file:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(168, 41);
            label6.Name = "label6";
            label6.Size = new Size(135, 15);
            label6.TabIndex = 35;
            label6.Text = "Select thumbnail image:";
            // 
            // radioPrivate
            // 
            radioPrivate.AutoSize = true;
            radioPrivate.ForeColor = Color.White;
            radioPrivate.Location = new Point(354, 59);
            radioPrivate.Name = "radioPrivate";
            radioPrivate.Size = new Size(61, 19);
            radioPrivate.TabIndex = 36;
            radioPrivate.TabStop = true;
            radioPrivate.Text = "Private";
            radioPrivate.UseVisualStyleBackColor = true;
            // 
            // radioUnlisted
            // 
            radioUnlisted.AutoSize = true;
            radioUnlisted.ForeColor = Color.White;
            radioUnlisted.Location = new Point(354, 79);
            radioUnlisted.Name = "radioUnlisted";
            radioUnlisted.Size = new Size(68, 19);
            radioUnlisted.TabIndex = 37;
            radioUnlisted.TabStop = true;
            radioUnlisted.Text = "Unlisted";
            radioUnlisted.UseVisualStyleBackColor = true;
            // 
            // radioPublic
            // 
            radioPublic.AutoSize = true;
            radioPublic.ForeColor = Color.White;
            radioPublic.Location = new Point(354, 99);
            radioPublic.Name = "radioPublic";
            radioPublic.Size = new Size(58, 19);
            radioPublic.TabIndex = 38;
            radioPublic.TabStop = true;
            radioPublic.Text = "Public";
            radioPublic.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(479, 41);
            label7.Name = "label7";
            label7.Size = new Size(149, 15);
            label7.TabIndex = 39;
            label7.Text = "Set media content options:";
            // 
            // tickProduct
            // 
            tickProduct.AutoSize = true;
            tickProduct.ForeColor = Color.White;
            tickProduct.Location = new Point(479, 98);
            tickProduct.Name = "tickProduct";
            tickProduct.Size = new Size(143, 19);
            tickProduct.TabIndex = 42;
            tickProduct.Text = "Is product placement?";
            tickProduct.UseVisualStyleBackColor = true;
            // 
            // tickRobot
            // 
            tickRobot.AutoSize = true;
            tickRobot.ForeColor = Color.White;
            tickRobot.Location = new Point(479, 79);
            tickRobot.Name = "tickRobot";
            tickRobot.Size = new Size(112, 19);
            tickRobot.TabIndex = 41;
            tickRobot.Text = "Is made with AI?";
            tickRobot.UseVisualStyleBackColor = true;
            // 
            // tickChild
            // 
            tickChild.AutoSize = true;
            tickChild.ForeColor = Color.White;
            tickChild.Location = new Point(479, 60);
            tickChild.Name = "tickChild";
            tickChild.Size = new Size(81, 19);
            tickChild.TabIndex = 40;
            tickChild.Text = "Is for kids?";
            tickChild.UseVisualStyleBackColor = true;
            // 
            // cboxCategory
            // 
            cboxCategory.FormattingEnabled = true;
            cboxCategory.Location = new Point(354, 155);
            cboxCategory.Name = "cboxCategory";
            cboxCategory.Size = new Size(419, 23);
            cboxCategory.TabIndex = 43;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(354, 134);
            label8.Name = "label8";
            label8.Size = new Size(90, 15);
            label8.TabIndex = 44;
            label8.Text = "Select category:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.White;
            label9.Location = new Point(0, 198);
            label9.Name = "label9";
            label9.Size = new Size(32, 15);
            label9.TabIndex = 45;
            label9.Text = "Title:";
            // 
            // tboxTitle
            // 
            tboxTitle.Location = new Point(38, 195);
            tboxTitle.Name = "tboxTitle";
            tboxTitle.PlaceholderText = "Video title";
            tboxTitle.Size = new Size(590, 23);
            tboxTitle.TabIndex = 46;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.White;
            label10.Location = new Point(634, 198);
            label10.Name = "label10";
            label10.Size = new Size(66, 15);
            label10.TabIndex = 47;
            label10.Text = "Characters:";
            // 
            // charCount
            // 
            charCount.AutoSize = true;
            charCount.ForeColor = Color.White;
            charCount.Location = new Point(737, 198);
            charCount.Name = "charCount";
            charCount.Size = new Size(36, 15);
            charCount.TabIndex = 48;
            charCount.Text = "0/100";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.White;
            label11.Location = new Point(0, 228);
            label11.Name = "label11";
            label11.Size = new Size(70, 15);
            label11.TabIndex = 49;
            label11.Text = "Description:";
            // 
            // tboxDescription
            // 
            tboxDescription.AcceptsReturn = true;
            tboxDescription.Location = new Point(3, 246);
            tboxDescription.Multiline = true;
            tboxDescription.Name = "tboxDescription";
            tboxDescription.PlaceholderText = "explain what you've done";
            tboxDescription.ScrollBars = ScrollBars.Both;
            tboxDescription.Size = new Size(490, 95);
            tboxDescription.TabIndex = 50;
            // 
            // descCount
            // 
            descCount.AutoSize = true;
            descCount.ForeColor = Color.White;
            descCount.Location = new Point(451, 228);
            descCount.Name = "descCount";
            descCount.Size = new Size(42, 15);
            descCount.TabIndex = 52;
            descCount.Text = "0/5000";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.ForeColor = Color.White;
            label13.Location = new Point(354, 228);
            label13.Name = "label13";
            label13.Size = new Size(66, 15);
            label13.TabIndex = 51;
            label13.Text = "Characters:";
            // 
            // tboxTags
            // 
            tboxTags.Location = new Point(499, 246);
            tboxTags.Multiline = true;
            tboxTags.Name = "tboxTags";
            tboxTags.PlaceholderText = "video tags, separate with comma, space is not a separator";
            tboxTags.ScrollBars = ScrollBars.Vertical;
            tboxTags.Size = new Size(274, 95);
            tboxTags.TabIndex = 53;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.ForeColor = Color.White;
            label12.Location = new Point(737, 228);
            label12.Name = "label12";
            label12.Size = new Size(36, 15);
            label12.TabIndex = 56;
            label12.Text = "0/500";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.ForeColor = Color.White;
            label14.Location = new Point(634, 228);
            label14.Name = "label14";
            label14.Size = new Size(66, 15);
            label14.TabIndex = 55;
            label14.Text = "Characters:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.ForeColor = Color.White;
            label15.Location = new Point(499, 228);
            label15.Name = "label15";
            label15.Size = new Size(66, 15);
            label15.TabIndex = 54;
            label15.Text = "Video Tags:";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.ForeColor = Color.White;
            checkBox1.Location = new Point(628, 60);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(125, 19);
            checkBox1.TabIndex = 57;
            checkBox1.Text = "Allow embedding?";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.ForeColor = Color.White;
            checkBox2.Location = new Point(628, 79);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(126, 19);
            checkBox2.TabIndex = 58;
            checkBox2.Text = "Notify subscribers?";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // fboxPlaylists
            // 
            fboxPlaylists.AutoScroll = true;
            fboxPlaylists.Location = new Point(3, 372);
            fboxPlaylists.Name = "fboxPlaylists";
            fboxPlaylists.Size = new Size(770, 198);
            fboxPlaylists.TabIndex = 59;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.ForeColor = Color.White;
            label16.Location = new Point(0, 354);
            label16.Name = "label16";
            label16.Size = new Size(86, 15);
            label16.TabIndex = 60;
            label16.Text = "Select Playlists:";
            // 
            // btnAddEntry
            // 
            btnAddEntry.Location = new Point(698, 576);
            btnAddEntry.Name = "btnAddEntry";
            btnAddEntry.Size = new Size(75, 23);
            btnAddEntry.TabIndex = 61;
            btnAddEntry.Text = "Add Entry";
            btnAddEntry.UseVisualStyleBackColor = true;
            // 
            // EntryToolView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(btnAddEntry);
            Controls.Add(label16);
            Controls.Add(fboxPlaylists);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(label12);
            Controls.Add(label14);
            Controls.Add(label15);
            Controls.Add(tboxTags);
            Controls.Add(descCount);
            Controls.Add(label13);
            Controls.Add(tboxDescription);
            Controls.Add(label11);
            Controls.Add(charCount);
            Controls.Add(label10);
            Controls.Add(tboxTitle);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(cboxCategory);
            Controls.Add(tickProduct);
            Controls.Add(tickRobot);
            Controls.Add(tickChild);
            Controls.Add(label7);
            Controls.Add(radioPublic);
            Controls.Add(radioUnlisted);
            Controls.Add(radioPrivate);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnImageBrowser);
            Controls.Add(tboxImagepath);
            Controls.Add(btnFileBrowser);
            Controls.Add(tboxVideopath);
            Controls.Add(label4);
            Controls.Add(dateTimePicker1);
            Controls.Add(label3);
            Controls.Add(cboxMediaType);
            Controls.Add(label2);
            Controls.Add(cboxWhichPrefab);
            Controls.Add(label1);
            Name = "EntryToolView";
            Size = new Size(776, 602);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboxWhichPrefab;
        private Label label2;
        private ComboBox cboxMediaType;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private Label label4;
        private Button btnFileBrowser;
        private TextBox tboxVideopath;
        private TextBox tboxImagepath;
        private Button btnImageBrowser;
        private Label label5;
        private Label label6;
        private RadioButton radioPrivate;
        private RadioButton radioUnlisted;
        private RadioButton radioPublic;
        private Label label7;
        private CheckBox tickProduct;
        private CheckBox tickRobot;
        private CheckBox tickChild;
        private Label label8;
        private Label label9;
        private TextBox tboxTitle;
        private Label label10;
        private Label charCount;
        private Label label11;
        private TextBox tboxDescription;
        private Label descCount;
        private Label label13;
        private TextBox tboxTags;
        private Label label12;
        private Label label14;
        private Label label15;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private Label label16;
        private Button btnAddEntry;
        public ComboBox cboxCategory;
        public FlowLayoutPanel fboxPlaylists;
    }
}
