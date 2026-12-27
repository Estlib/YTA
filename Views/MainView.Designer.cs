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
            SuspendLayout();
            // 
            // ytUserPanel
            // 
            ytUserPanel.BackColor = SystemColors.Control;
            ytUserPanel.Location = new Point(3, 3);
            ytUserPanel.Name = "ytUserPanel";
            ytUserPanel.Size = new Size(773, 100);
            ytUserPanel.TabIndex = 0;
            ytUserPanel.Paint += ytUserPanel_Paint;
            // 
            // MainView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(ytUserPanel);
            Name = "MainView";
            Size = new Size(776, 602);
            ResumeLayout(false);
        }

        #endregion

        private Panel ytUserPanel;
    }
}
