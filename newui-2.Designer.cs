namespace YTA
{
    partial class newui_2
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
            menuStrip1 = new MenuStrip();
            menuProgram = new ToolStripMenuItem();
            menuProgram_MainView = new ToolStripMenuItem();
            menuProgram_OpLog = new ToolStripMenuItem();
            menuProgram_About = new ToolStripMenuItem();
            menuProgram_Help = new ToolStripMenuItem();
            menuProgram_Exit = new ToolStripMenuItem();
            menuAccounts = new ToolStripMenuItem();
            menuAccounts_YTAPIKey = new ToolStripMenuItem();
            menuAccounts_YTLogin = new ToolStripMenuItem();
            menuAccounts_YTLogOut = new ToolStripMenuItem();
            menuAccounts_QuickStats = new ToolStripMenuItem();
            menuAccounts_EraseCurrentOAuth = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            menuAccounts_InstagramAPIKey = new ToolStripMenuItem();
            menuAccounts_InstagramLogIn = new ToolStripMenuItem();
            menuAccounts_InstagramLogOut = new ToolStripMenuItem();
            menuEntries = new ToolStripMenuItem();
            menuEntries_AddNewEntry = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            editEntryToolStripMenuItem = new ToolStripMenuItem();
            deleteEntryToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            calendarViewToolStripMenuItem = new ToolStripMenuItem();
            uploadedViewToolStripMenuItem1 = new ToolStripMenuItem();
            upcomingViewToolStripMenuItem1 = new ToolStripMenuItem();
            fullDatagridToolStripMenuItem = new ToolStripMenuItem();
            refreshAllViewsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            uploadImmediatelyToolStripMenuItem = new ToolStripMenuItem();
            menuPrefabs = new ToolStripMenuItem();
            managePrefabsToolStripMenuItem = new ToolStripMenuItem();
            createNewToolStripMenuItem = new ToolStripMenuItem();
            editThisOneToolStripMenuItem = new ToolStripMenuItem();
            deleteThisOneToolStripMenuItem = new ToolStripMenuItem();
            menuPlugins = new ToolStripMenuItem();
            menuPlugins_ManagePlugins = new ToolStripMenuItem();
            menuTicker = new ToolStripMenuItem();
            loadSettingsToolStripMenuItem = new ToolStripMenuItem();
            saveSettingsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            runTickerToolStripMenuItem = new ToolStripMenuItem();
            configureTickerToolStripMenuItem = new ToolStripMenuItem();
            mainPanel = new Panel();
            statusStrip1 = new StatusStrip();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuProgram, menuAccounts, menuEntries, menuPrefabs, menuPlugins, menuTicker });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuProgram
            // 
            menuProgram.DropDownItems.AddRange(new ToolStripItem[] { menuProgram_MainView, menuProgram_OpLog, menuProgram_About, menuProgram_Help, menuProgram_Exit });
            menuProgram.ForeColor = Color.Black;
            menuProgram.Name = "menuProgram";
            menuProgram.Size = new Size(65, 20);
            menuProgram.Text = "Program";
            // 
            // menuProgram_MainView
            // 
            menuProgram_MainView.Name = "menuProgram_MainView";
            menuProgram_MainView.Size = new Size(147, 22);
            menuProgram_MainView.Text = "Main View";
            menuProgram_MainView.Click += menuProgram_MainView_Click;
            // 
            // menuProgram_OpLog
            // 
            menuProgram_OpLog.Name = "menuProgram_OpLog";
            menuProgram_OpLog.Size = new Size(147, 22);
            menuProgram_OpLog.Text = "Operation log";
            menuProgram_OpLog.Click += menuProgram_OpLog_Click;
            // 
            // menuProgram_About
            // 
            menuProgram_About.Name = "menuProgram_About";
            menuProgram_About.Size = new Size(147, 22);
            menuProgram_About.Text = "About";
            menuProgram_About.Click += menuProgram_About_Click;
            // 
            // menuProgram_Help
            // 
            menuProgram_Help.Enabled = false;
            menuProgram_Help.Name = "menuProgram_Help";
            menuProgram_Help.Size = new Size(147, 22);
            menuProgram_Help.Text = "Help";
            menuProgram_Help.Click += menuProgram_Help_Click;
            // 
            // menuProgram_Exit
            // 
            menuProgram_Exit.Name = "menuProgram_Exit";
            menuProgram_Exit.Size = new Size(147, 22);
            menuProgram_Exit.Text = "Exit";
            menuProgram_Exit.Click += menuProgram_Exit_Click;
            // 
            // menuAccounts
            // 
            menuAccounts.DropDownItems.AddRange(new ToolStripItem[] { menuAccounts_YTAPIKey, menuAccounts_YTLogin, menuAccounts_YTLogOut, menuAccounts_QuickStats, menuAccounts_EraseCurrentOAuth, toolStripSeparator1, menuAccounts_InstagramAPIKey, menuAccounts_InstagramLogIn, menuAccounts_InstagramLogOut });
            menuAccounts.ForeColor = Color.Black;
            menuAccounts.Name = "menuAccounts";
            menuAccounts.Size = new Size(69, 20);
            menuAccounts.Text = "Accounts";
            // 
            // menuAccounts_YTAPIKey
            // 
            menuAccounts_YTAPIKey.Name = "menuAccounts_YTAPIKey";
            menuAccounts_YTAPIKey.Size = new Size(203, 22);
            menuAccounts_YTAPIKey.Text = "Select Youtube API key";
            menuAccounts_YTAPIKey.Click += menuAccounts_YTAPIKey_Click;
            // 
            // menuAccounts_YTLogin
            // 
            menuAccounts_YTLogin.Enabled = false;
            menuAccounts_YTLogin.Name = "menuAccounts_YTLogin";
            menuAccounts_YTLogin.Size = new Size(203, 22);
            menuAccounts_YTLogin.Text = "Log in";
            menuAccounts_YTLogin.Click += menuAccounts_YTLogin_Click;
            // 
            // menuAccounts_YTLogOut
            // 
            menuAccounts_YTLogOut.Enabled = false;
            menuAccounts_YTLogOut.Name = "menuAccounts_YTLogOut";
            menuAccounts_YTLogOut.Size = new Size(203, 22);
            menuAccounts_YTLogOut.Text = "Log out";
            menuAccounts_YTLogOut.Click += menuAccounts_YTLogOut_Click;
            // 
            // menuAccounts_QuickStats
            // 
            menuAccounts_QuickStats.Enabled = false;
            menuAccounts_QuickStats.Name = "menuAccounts_QuickStats";
            menuAccounts_QuickStats.Size = new Size(203, 22);
            menuAccounts_QuickStats.Text = "Quick Stats";
            menuAccounts_QuickStats.Click += menuAccounts_QuickStats_Click;
            // 
            // menuAccounts_EraseCurrentOAuth
            // 
            menuAccounts_EraseCurrentOAuth.Enabled = false;
            menuAccounts_EraseCurrentOAuth.Name = "menuAccounts_EraseCurrentOAuth";
            menuAccounts_EraseCurrentOAuth.Size = new Size(203, 22);
            menuAccounts_EraseCurrentOAuth.Text = "Erase current OAuth";
            menuAccounts_EraseCurrentOAuth.Click += menuAccounts_EraseCurrentOAuth_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(200, 6);
            // 
            // menuAccounts_InstagramAPIKey
            // 
            menuAccounts_InstagramAPIKey.Enabled = false;
            menuAccounts_InstagramAPIKey.Name = "menuAccounts_InstagramAPIKey";
            menuAccounts_InstagramAPIKey.Size = new Size(203, 22);
            menuAccounts_InstagramAPIKey.Text = "Select Instagram API key";
            menuAccounts_InstagramAPIKey.Click += menuAccounts_InstagramAPIKey_Click;
            // 
            // menuAccounts_InstagramLogIn
            // 
            menuAccounts_InstagramLogIn.Enabled = false;
            menuAccounts_InstagramLogIn.Name = "menuAccounts_InstagramLogIn";
            menuAccounts_InstagramLogIn.Size = new Size(203, 22);
            menuAccounts_InstagramLogIn.Text = "Log in";
            menuAccounts_InstagramLogIn.Click += menuAccounts_InstagramLogIn_Click;
            // 
            // menuAccounts_InstagramLogOut
            // 
            menuAccounts_InstagramLogOut.Enabled = false;
            menuAccounts_InstagramLogOut.Name = "menuAccounts_InstagramLogOut";
            menuAccounts_InstagramLogOut.Size = new Size(203, 22);
            menuAccounts_InstagramLogOut.Text = "Log out";
            menuAccounts_InstagramLogOut.Click += menuAccounts_InstagramLogOut_Click;
            // 
            // menuEntries
            // 
            menuEntries.DropDownItems.AddRange(new ToolStripItem[] { menuEntries_AddNewEntry, toolStripSeparator2, editEntryToolStripMenuItem, deleteEntryToolStripMenuItem, toolStripSeparator3, calendarViewToolStripMenuItem, uploadedViewToolStripMenuItem1, upcomingViewToolStripMenuItem1, fullDatagridToolStripMenuItem, refreshAllViewsToolStripMenuItem, toolStripSeparator4, uploadImmediatelyToolStripMenuItem });
            menuEntries.Enabled = false;
            menuEntries.ForeColor = Color.Black;
            menuEntries.Name = "menuEntries";
            menuEntries.Size = new Size(54, 20);
            menuEntries.Text = "Entries";
            // 
            // menuEntries_AddNewEntry
            // 
            menuEntries_AddNewEntry.Name = "menuEntries_AddNewEntry";
            menuEntries_AddNewEntry.Size = new Size(181, 22);
            menuEntries_AddNewEntry.Text = "Add Entry";
            menuEntries_AddNewEntry.Click += menuEntries_AddNewEntry_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(178, 6);
            // 
            // editEntryToolStripMenuItem
            // 
            editEntryToolStripMenuItem.Enabled = false;
            editEntryToolStripMenuItem.Name = "editEntryToolStripMenuItem";
            editEntryToolStripMenuItem.Size = new Size(181, 22);
            editEntryToolStripMenuItem.Text = "Edit Entry";
            // 
            // deleteEntryToolStripMenuItem
            // 
            deleteEntryToolStripMenuItem.Enabled = false;
            deleteEntryToolStripMenuItem.Name = "deleteEntryToolStripMenuItem";
            deleteEntryToolStripMenuItem.Size = new Size(181, 22);
            deleteEntryToolStripMenuItem.Text = "Delete entry";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(178, 6);
            // 
            // calendarViewToolStripMenuItem
            // 
            calendarViewToolStripMenuItem.Name = "calendarViewToolStripMenuItem";
            calendarViewToolStripMenuItem.Size = new Size(181, 22);
            calendarViewToolStripMenuItem.Text = "Calendar View";
            // 
            // uploadedViewToolStripMenuItem1
            // 
            uploadedViewToolStripMenuItem1.Name = "uploadedViewToolStripMenuItem1";
            uploadedViewToolStripMenuItem1.Size = new Size(181, 22);
            uploadedViewToolStripMenuItem1.Text = "Uploaded View";
            // 
            // upcomingViewToolStripMenuItem1
            // 
            upcomingViewToolStripMenuItem1.Name = "upcomingViewToolStripMenuItem1";
            upcomingViewToolStripMenuItem1.Size = new Size(181, 22);
            upcomingViewToolStripMenuItem1.Text = "Upcoming View";
            // 
            // fullDatagridToolStripMenuItem
            // 
            fullDatagridToolStripMenuItem.Name = "fullDatagridToolStripMenuItem";
            fullDatagridToolStripMenuItem.Size = new Size(181, 22);
            fullDatagridToolStripMenuItem.Text = "Full Datagrid";
            fullDatagridToolStripMenuItem.Click += fullDatagridToolStripMenuItem_Click;
            // 
            // refreshAllViewsToolStripMenuItem
            // 
            refreshAllViewsToolStripMenuItem.Name = "refreshAllViewsToolStripMenuItem";
            refreshAllViewsToolStripMenuItem.Size = new Size(181, 22);
            refreshAllViewsToolStripMenuItem.Text = "Refresh all views";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(178, 6);
            // 
            // uploadImmediatelyToolStripMenuItem
            // 
            uploadImmediatelyToolStripMenuItem.Enabled = false;
            uploadImmediatelyToolStripMenuItem.Name = "uploadImmediatelyToolStripMenuItem";
            uploadImmediatelyToolStripMenuItem.Size = new Size(181, 22);
            uploadImmediatelyToolStripMenuItem.Text = "Upload Immediately";
            uploadImmediatelyToolStripMenuItem.Click += uploadImmediatelyToolStripMenuItem_Click;
            // 
            // menuPrefabs
            // 
            menuPrefabs.DropDownItems.AddRange(new ToolStripItem[] { managePrefabsToolStripMenuItem, createNewToolStripMenuItem, editThisOneToolStripMenuItem, deleteThisOneToolStripMenuItem });
            menuPrefabs.Enabled = false;
            menuPrefabs.ForeColor = Color.Black;
            menuPrefabs.Name = "menuPrefabs";
            menuPrefabs.Size = new Size(58, 20);
            menuPrefabs.Text = "Prefabs";
            // 
            // managePrefabsToolStripMenuItem
            // 
            managePrefabsToolStripMenuItem.Name = "managePrefabsToolStripMenuItem";
            managePrefabsToolStripMenuItem.Size = new Size(159, 22);
            managePrefabsToolStripMenuItem.Text = "Manage Prefabs";
            // 
            // createNewToolStripMenuItem
            // 
            createNewToolStripMenuItem.Name = "createNewToolStripMenuItem";
            createNewToolStripMenuItem.Size = new Size(159, 22);
            createNewToolStripMenuItem.Text = "Create New";
            // 
            // editThisOneToolStripMenuItem
            // 
            editThisOneToolStripMenuItem.Enabled = false;
            editThisOneToolStripMenuItem.Name = "editThisOneToolStripMenuItem";
            editThisOneToolStripMenuItem.Size = new Size(159, 22);
            editThisOneToolStripMenuItem.Text = "Edit this one";
            // 
            // deleteThisOneToolStripMenuItem
            // 
            deleteThisOneToolStripMenuItem.Enabled = false;
            deleteThisOneToolStripMenuItem.Name = "deleteThisOneToolStripMenuItem";
            deleteThisOneToolStripMenuItem.Size = new Size(159, 22);
            deleteThisOneToolStripMenuItem.Text = "Delete this one";
            // 
            // menuPlugins
            // 
            menuPlugins.DropDownItems.AddRange(new ToolStripItem[] { menuPlugins_ManagePlugins });
            menuPlugins.Enabled = false;
            menuPlugins.Name = "menuPlugins";
            menuPlugins.Size = new Size(58, 20);
            menuPlugins.Text = "Plugins";
            // 
            // menuPlugins_ManagePlugins
            // 
            menuPlugins_ManagePlugins.Name = "menuPlugins_ManagePlugins";
            menuPlugins_ManagePlugins.Size = new Size(117, 22);
            menuPlugins_ManagePlugins.Text = "Manage";
            menuPlugins_ManagePlugins.Click += menuPlugins_ManagePlugins_Click;
            // 
            // menuTicker
            // 
            menuTicker.DropDownItems.AddRange(new ToolStripItem[] { loadSettingsToolStripMenuItem, saveSettingsToolStripMenuItem, toolStripSeparator5, runTickerToolStripMenuItem, configureTickerToolStripMenuItem });
            menuTicker.Name = "menuTicker";
            menuTicker.Size = new Size(50, 20);
            menuTicker.Text = "Ticker";
            // 
            // loadSettingsToolStripMenuItem
            // 
            loadSettingsToolStripMenuItem.Name = "loadSettingsToolStripMenuItem";
            loadSettingsToolStripMenuItem.Size = new Size(161, 22);
            loadSettingsToolStripMenuItem.Text = "Load Settings";
            // 
            // saveSettingsToolStripMenuItem
            // 
            saveSettingsToolStripMenuItem.Name = "saveSettingsToolStripMenuItem";
            saveSettingsToolStripMenuItem.Size = new Size(161, 22);
            saveSettingsToolStripMenuItem.Text = "Save Settings";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(158, 6);
            // 
            // runTickerToolStripMenuItem
            // 
            runTickerToolStripMenuItem.Name = "runTickerToolStripMenuItem";
            runTickerToolStripMenuItem.Size = new Size(161, 22);
            runTickerToolStripMenuItem.Text = "Run Ticker";
            // 
            // configureTickerToolStripMenuItem
            // 
            configureTickerToolStripMenuItem.Name = "configureTickerToolStripMenuItem";
            configureTickerToolStripMenuItem.Size = new Size(161, 22);
            configureTickerToolStripMenuItem.Text = "Configure Ticker";
            // 
            // mainPanel
            // 
            mainPanel.Location = new Point(12, 27);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(776, 602);
            mainPanel.TabIndex = 1;
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 632);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // newui_2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(800, 654);
            Controls.Add(statusStrip1);
            Controls.Add(mainPanel);
            Controls.Add(menuStrip1);
            ForeColor = Color.White;
            MainMenuStrip = menuStrip1;
            Name = "newui_2";
            Text = "newui_2";
            Load += newui_2_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuAccounts;
        private ToolStripMenuItem menuAccounts_YTAPIKey;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem menuAccounts_YTLogin;
        private ToolStripMenuItem menuAccounts_YTLogOut;
        private ToolStripTextBox toolStripTextBox1;
        private ToolStripTextBox toolStripTextBox2;
        private ToolStripMenuItem menuAccounts_InstagramAPIKey;
        private ToolStripMenuItem menuAccounts_InstagramLogIn;
        private ToolStripMenuItem menuAccounts_InstagramLogOut;
        private ToolStripMenuItem menuProgram;
        private ToolStripMenuItem menuEntries;
        private ToolStripMenuItem menuPrefabs;
        private ToolStripMenuItem menuProgram_Exit;
        private ToolStripMenuItem menuProgram_OpLog;
        private ToolStripMenuItem menuAccounts_QuickStats;
        private ToolStripMenuItem menuAccounts_EraseCurrentOAuth;
        private ToolStripMenuItem menuProgram_About;
        private ToolStripMenuItem menuProgram_Help;
        private ToolStripMenuItem managePrefabsToolStripMenuItem;
        private ToolStripMenuItem createNewToolStripMenuItem;
        private ToolStripMenuItem editThisOneToolStripMenuItem;
        private ToolStripMenuItem deleteThisOneToolStripMenuItem;
        private ToolStripMenuItem menuPlugins;
        private ToolStripMenuItem menuPlugins_ManagePlugins;
        private ToolStripMenuItem menuEntries_AddNewEntry;
        private ToolStripMenuItem menuTicker;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem calendarViewToolStripMenuItem;
        private ToolStripMenuItem uploadedViewToolStripMenuItem1;
        private ToolStripMenuItem upcomingViewToolStripMenuItem1;
        private ToolStripMenuItem fullDatagridToolStripMenuItem;
        private ToolStripMenuItem editEntryToolStripMenuItem;
        private ToolStripMenuItem deleteEntryToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem refreshAllViewsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem uploadImmediatelyToolStripMenuItem;
        private ToolStripMenuItem loadSettingsToolStripMenuItem;
        private ToolStripMenuItem saveSettingsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripMenuItem runTickerToolStripMenuItem;
        private ToolStripMenuItem configureTickerToolStripMenuItem;
        private ToolStripMenuItem menuProgram_MainView;
        private Panel mainPanel;
        private StatusStrip statusStrip1;
    }
}