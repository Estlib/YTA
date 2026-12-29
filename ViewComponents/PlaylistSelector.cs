using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YTA.ViewComponents
{
    public partial class PlaylistSelector : UserControl
    {
        public PlaylistSelector()
        {
            InitializeComponent();
        }

        private void PlaylistSelector_Paint(object sender, PaintEventArgs e)
        {
            //define box
            Rectangle rectangle1 = new Rectangle(0, 0, 176, 16);
            Rectangle rectangle2 = new Rectangle(0, 84, 176, 16);
            //color the box
            using SolidBrush fill1 = new SolidBrush(Color.FromArgb(102, 0, 0, 0));
            //use it
            e.Graphics.FillRectangle(fill1, rectangle1);
            e.Graphics.FillRectangle(fill1, rectangle2);
        }
    }
}
