namespace YTA.ViewComponents
{
    partial class PlaylistSelector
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
            tickPlaylist = new CheckBox();
            labelVideoCount = new Label();
            SuspendLayout();
            // 
            // tickPlaylist
            // 
            tickPlaylist.AutoSize = true;
            tickPlaylist.ForeColor = Color.White;
            tickPlaylist.Location = new Point(3, 0);
            tickPlaylist.Name = "tickPlaylist";
            tickPlaylist.Size = new Size(88, 19);
            tickPlaylist.TabIndex = 0;
            tickPlaylist.Tag = "playlist";
            tickPlaylist.Text = "name of list";
            tickPlaylist.UseVisualStyleBackColor = true;
            // 
            // labelVideoCount
            // 
            labelVideoCount.AutoSize = true;
            labelVideoCount.ForeColor = Color.White;
            labelVideoCount.Location = new Point(3, 85);
            labelVideoCount.Name = "labelVideoCount";
            labelVideoCount.Size = new Size(50, 15);
            labelVideoCount.TabIndex = 1;
            labelVideoCount.Tag = "playlist";
            labelVideoCount.Text = "0 videos";
            labelVideoCount.TextAlign = ContentAlignment.BottomRight;
            // 
            // PlaylistSelector
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(labelVideoCount);
            Controls.Add(tickPlaylist);
            Name = "PlaylistSelector";
            Size = new Size(176, 100);
            Tag = "playlist";
            Paint += PlaylistSelector_Paint;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public CheckBox tickPlaylist;
        public Label labelVideoCount;
    }
}
