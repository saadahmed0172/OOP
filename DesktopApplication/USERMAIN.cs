using OOP_PROJECT.COMMON;
using OOP_PROJECT.TRAIN;
using OOP_PROJECT.USER;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DesktopApplication
{
    public partial class USERMAIN : Form
    {
        public USERMAIN()
        {
            InitializeComponent();
            loaddataT();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel2.BringToFront();
        }
        public void loaddataT()
        {
            TrainRepository tr = new TrainRepository();
            dataGridView1.Rows.Clear();
            List<TrainModel> models = tr.GetAllTrains();
            foreach (TrainModel model in models)
            {



                dataGridView1.Rows.Add(model.trainName, model.startingTerminal, model.destinationterminal, model.seats, model.fare);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel3.Visible = true;
            panel3.BringToFront();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            USERSERVICE US = new USERSERVICE();
            US.Booktrain(textBox1.Text);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel4.Visible = true;
            panel4.BringToFront();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            USERSERVICE US = new USERSERVICE();
            TrainModel tm = US.search(textBox2.Text);
            dataGridView2.Rows.Clear();
            dataGridView2.Rows.Add(tm.trainName, tm.startingTerminal, tm.destinationterminal, tm.seats, tm.fare);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel5.Visible = true;
            panel5.BringToFront();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            USERREPOSITORY UR = new USERREPOSITORY();
            USERMODEL UM = new USERMODEL(textBox3.Text,textBox4.Text,textBox5.Text,textBox6.Text);
            UR.AddUser(UM);
        }
    }
}
