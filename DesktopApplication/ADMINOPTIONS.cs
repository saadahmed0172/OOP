using OOP_PROJECT.ADMIN;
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


    public partial class ADMINOPTIONS : Form
    {
        REPOSITORY r = new REPOSITORY();
        public ADMINOPTIONS()
        {
            InitializeComponent();
            loaddata();
            loaddataT();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel2.BringToFront();
        }



        private void button3_Click(object sender, EventArgs e)
        {
            MAIN M  = new MAIN();
            M.Show();


        }

        private void button4_Click(object sender, EventArgs e)
        {
            MODEL m = new MODEL(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
            r.Create(m);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            MODEL p = new MODEL(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
            r.Update(p);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            panel3.Visible = true;
            panel3.BringToFront();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            r.Delete(textBox5.Text);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void loaddata()
        {
            AdminGridView.Rows.Clear();
            List<MODEL> models = r.GetAll();
            foreach (MODEL model in models)
            {



                AdminGridView.Rows.Add(model.name, model.address, model.phone, model.cnic);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel4.Visible = true;
            panel4.BringToFront();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            panel5.Visible = true;
            panel5.Dock = DockStyle.Right;
            panel5.BringToFront();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            TrainModel TM = new TrainModel(textBox6.Text, textBox7.Text, textBox8.Text, int.Parse(textBox9.Text), int.Parse(textBox10.Text));
            TrainRepository tr = new TrainRepository();
            tr.AddTrain(TM);


        }

        private void button11_Click(object sender, EventArgs e)
        {
            TrainModel TM = new TrainModel(textBox6.Text, textBox7.Text, textBox8.Text, int.Parse(textBox9.Text), int.Parse(textBox10.Text));
            TrainRepository tr = new TrainRepository();
            tr.UpdateTrain(TM);

        }



        private void button9_Click(object sender, EventArgs e)
        {
            panel6.Visible = true;
            panel6.BringToFront();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            TrainRepository tr = new TrainRepository();
            tr.DeleteTrain(textBox11.Text);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            panel7.Visible = true;
            panel7.BringToFront();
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

        private void button13_Click(object sender, EventArgs e)
        {
            panel8.Visible = true;
            panel8.BringToFront();
            USERREPOSITORY UR = new USERREPOSITORY();
            UR.ReadAllUsers();
            dataGridView2.Rows.Clear();
            foreach (USERMODEL model in UR.ReadAllUsers())
            {
                dataGridView2.Rows.Add(model.name, model.address, model.phone, model.cnic);

            }
        }

        private void ADMINOPTIONS_Load(object sender, EventArgs e)
        {

        }
    }
}
