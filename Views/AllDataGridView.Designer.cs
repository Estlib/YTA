namespace YTA.Views
{
    partial class AllDataGridView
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            btnUploadNow = new Button();
            button2 = new Button();
            button3 = new Button();
            btnOpenLink = new Button();
            btnCopyLink = new Button();
            dataEntryDisplay = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataEntryDisplay).BeginInit();
            SuspendLayout();
            // 
            // btnUploadNow
            // 
            btnUploadNow.BackColor = Color.DimGray;
            btnUploadNow.FlatAppearance.BorderColor = Color.DimGray;
            btnUploadNow.FlatAppearance.MouseOverBackColor = Color.Tomato;
            btnUploadNow.FlatStyle = FlatStyle.Flat;
            btnUploadNow.ForeColor = Color.White;
            btnUploadNow.Location = new Point(676, 576);
            btnUploadNow.Name = "btnUploadNow";
            btnUploadNow.Size = new Size(97, 23);
            btnUploadNow.TabIndex = 0;
            btnUploadNow.Text = "Upload Entry";
            btnUploadNow.UseVisualStyleBackColor = false;
            btnUploadNow.Click += btnUploadNow_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DimGray;
            button2.FlatAppearance.BorderColor = Color.DimGray;
            button2.FlatAppearance.MouseOverBackColor = Color.Tomato;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.White;
            button2.Location = new Point(572, 576);
            button2.Name = "button2";
            button2.Size = new Size(98, 23);
            button2.TabIndex = 1;
            button2.Text = "Delete Entry";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.DimGray;
            button3.FlatAppearance.BorderColor = Color.DimGray;
            button3.FlatAppearance.MouseOverBackColor = Color.Tomato;
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.White;
            button3.Location = new Point(491, 576);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 2;
            button3.Text = "Edit Entry";
            button3.UseVisualStyleBackColor = false;
            // 
            // btnOpenLink
            // 
            btnOpenLink.BackColor = Color.DimGray;
            btnOpenLink.FlatAppearance.BorderColor = Color.DimGray;
            btnOpenLink.FlatAppearance.MouseOverBackColor = Color.Tomato;
            btnOpenLink.FlatStyle = FlatStyle.Flat;
            btnOpenLink.ForeColor = Color.White;
            btnOpenLink.Location = new Point(3, 576);
            btnOpenLink.Name = "btnOpenLink";
            btnOpenLink.Size = new Size(75, 23);
            btnOpenLink.TabIndex = 3;
            btnOpenLink.Text = "Open Link";
            btnOpenLink.UseVisualStyleBackColor = false;
            btnOpenLink.Click += btnOpenLink_Click;
            // 
            // btnCopyLink
            // 
            btnCopyLink.BackColor = Color.DimGray;
            btnCopyLink.FlatAppearance.BorderColor = Color.DimGray;
            btnCopyLink.FlatAppearance.MouseOverBackColor = Color.Tomato;
            btnCopyLink.FlatStyle = FlatStyle.Flat;
            btnCopyLink.ForeColor = Color.White;
            btnCopyLink.Location = new Point(84, 576);
            btnCopyLink.Name = "btnCopyLink";
            btnCopyLink.Size = new Size(75, 23);
            btnCopyLink.TabIndex = 4;
            btnCopyLink.Text = "Copy Link";
            btnCopyLink.UseVisualStyleBackColor = false;
            btnCopyLink.Click += btnCopyLink_Click;
            // 
            // dataEntryDisplay
            // 
            dataEntryDisplay.AllowUserToAddRows = false;
            dataEntryDisplay.AllowUserToDeleteRows = false;
            dataEntryDisplay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            dataEntryDisplay.BackgroundColor = Color.FromArgb(64, 64, 64);
            dataEntryDisplay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(64, 64, 64);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.LightGray;
            dataGridViewCellStyle2.SelectionBackColor = Color.Tomato;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataEntryDisplay.DefaultCellStyle = dataGridViewCellStyle2;
            dataEntryDisplay.Location = new Point(0, 0);
            dataEntryDisplay.MultiSelect = false;
            dataEntryDisplay.Name = "dataEntryDisplay";
            dataEntryDisplay.ReadOnly = true;
            dataEntryDisplay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataEntryDisplay.Size = new Size(776, 570);
            dataEntryDisplay.TabIndex = 5;
            // 
            // button1
            // 
            button1.BackColor = Color.DimGray;
            button1.FlatAppearance.BorderColor = Color.DimGray;
            button1.FlatAppearance.MouseOverBackColor = Color.Tomato;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(410, 576);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "See Details";
            button1.UseVisualStyleBackColor = false;
            // 
            // AllDataGridView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(button1);
            Controls.Add(dataEntryDisplay);
            Controls.Add(btnCopyLink);
            Controls.Add(btnOpenLink);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnUploadNow);
            Name = "AllDataGridView";
            Size = new Size(776, 602);
            ((System.ComponentModel.ISupportInitialize)dataEntryDisplay).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button button2;
        private Button button3;
        private Button btnOpenLink;
        private Button btnCopyLink;
        public DataGridView dataEntryDisplay;
        public Button btnUploadNow;
        private Button button1;
    }
}
