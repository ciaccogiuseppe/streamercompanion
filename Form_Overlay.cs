using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace streamerCompanion
{
    public partial class Form_Overlay : Form
    {
        public List<OverlayEvent> OverlayEvents = new List<OverlayEvent>();  
        public Form_Overlay()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            ControlBox = false;
            this.Text = "streamerCompanion";

            this.BackColor = Color.Magenta;
            this.TransparencyKey = Color.Magenta;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
