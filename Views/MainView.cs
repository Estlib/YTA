using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YTA.Views
{
    public partial class MainView : UserControl
    {
        public MainView()
        {
            InitializeComponent();
        }

        private void ytUserPanel_Paint(object sender, PaintEventArgs e)
        {
            //logged out:
            using LinearGradientBrush background = new LinearGradientBrush
                (
                    ytUserPanel.ClientRectangle,
                    Color.DarkGray,
                    Color.FromArgb(64, 64, 64),
                    LinearGradientMode.Horizontal
                );
            e.Graphics.FillRectangle(background, ytUserPanel.ClientRectangle);
        }

        private void MainView_Load(object sender, EventArgs e)
        {

        }

        private void instagramUserPanel_Paint(object sender, PaintEventArgs e)
        {
            //logged out:
            using LinearGradientBrush background = new LinearGradientBrush
                (
                    ytUserPanel.ClientRectangle,
                    Color.DarkGray,
                    Color.FromArgb(64, 64, 64),
                    LinearGradientMode.Horizontal
                );
            e.Graphics.FillRectangle(background, ytUserPanel.ClientRectangle);
        }
    }
}
