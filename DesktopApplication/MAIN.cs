using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DesktopApplication
{
    public partial class MAIN : Form
    {
        public MAIN()
        {
            InitializeComponent();
        }

        private void adminopt_Click(object sender, EventArgs e)
        {
            ADMINMENU adm = new ADMINMENU();
            adm.Show(this);
        }

        private void MAIN_Load(object sender, EventArgs e)
        {

        }

        private void useropt_Click(object sender, EventArgs e)
        {
            USERMAIN um = new USERMAIN();
            um.Show(this);
        }
    }
}
