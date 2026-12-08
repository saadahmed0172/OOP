using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DesktopApplication
{
    public partial class ADMINMENU : Form
    {
        public ADMINMENU()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "saad" && textBox2.Text == "1234")
            {
                ADMINOPTIONS ad = new ADMINOPTIONS();
                ad.Show();


            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MAIN M = new MAIN();
            M.Show();

        }
    }
}
