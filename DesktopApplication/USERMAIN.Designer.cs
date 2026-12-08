namespace DesktopApplication
{
    partial class USERMAIN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(USERMAIN));
            panel1 = new Panel();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panel2 = new Panel();
            dataGridView1 = new DataGridView();
            NAME = new DataGridViewTextBoxColumn();
            START = new DataGridViewTextBoxColumn();
            DESTINATION = new DataGridViewTextBoxColumn();
            SEAT = new DataGridViewTextBoxColumn();
            FARE = new DataGridViewTextBoxColumn();
            panel3 = new Panel();
            button5 = new Button();
            textBox1 = new TextBox();
            panel4 = new Panel();
            dataGridView2 = new DataGridView();
            A = new DataGridViewTextBoxColumn();
            B = new DataGridViewTextBoxColumn();
            C = new DataGridViewTextBoxColumn();
            D = new DataGridViewTextBoxColumn();
            E = new DataGridViewTextBoxColumn();
            button6 = new Button();
            textBox2 = new TextBox();
            panel5 = new Panel();
            button7 = new Button();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(-1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(204, 458);
            panel1.TabIndex = 0;
            // 
            // button4
            // 
            button4.Location = new Point(13, 338);
            button4.Name = "button4";
            button4.Size = new Size(167, 45);
            button4.TabIndex = 3;
            button4.Text = "ADD USER INFO";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(13, 246);
            button3.Name = "button3";
            button3.Size = new Size(170, 49);
            button3.TabIndex = 2;
            button3.Text = "SEARCH TRAIN";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(13, 164);
            button2.Name = "button2";
            button2.Size = new Size(170, 47);
            button2.TabIndex = 1;
            button2.Text = "BOOK TRAIN";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(13, 69);
            button1.Name = "button1";
            button1.Size = new Size(170, 46);
            button1.TabIndex = 0;
            button1.Text = "VIEW TRAIN";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Controls.Add(dataGridView1);
            panel2.Location = new Point(209, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(594, 448);
            panel2.TabIndex = 1;
            panel2.Visible = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { NAME, START, DESTINATION, SEAT, FARE });
            dataGridView1.Location = new Point(3, 44);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(556, 344);
            dataGridView1.TabIndex = 0;
            // 
            // NAME
            // 
            NAME.HeaderText = "TRAIN NAME ";
            NAME.MinimumWidth = 6;
            NAME.Name = "NAME";
            NAME.Width = 125;
            // 
            // START
            // 
            START.HeaderText = "STARTING TERMINAL";
            START.MinimumWidth = 6;
            START.Name = "START";
            START.Width = 125;
            // 
            // DESTINATION
            // 
            DESTINATION.HeaderText = "DESTINATION TERMINAL";
            DESTINATION.MinimumWidth = 6;
            DESTINATION.Name = "DESTINATION";
            DESTINATION.Width = 125;
            // 
            // SEAT
            // 
            SEAT.HeaderText = "SEATS";
            SEAT.MinimumWidth = 6;
            SEAT.Name = "SEAT";
            SEAT.Width = 125;
            // 
            // FARE
            // 
            FARE.HeaderText = "FARE";
            FARE.MinimumWidth = 6;
            FARE.Name = "FARE";
            FARE.Width = 125;
            // 
            // panel3
            // 
            panel3.BackgroundImage = (Image)resources.GetObject("panel3.BackgroundImage");
            panel3.Controls.Add(button5);
            panel3.Controls.Add(textBox1);
            panel3.Location = new Point(209, 44);
            panel3.Name = "panel3";
            panel3.Size = new Size(579, 379);
            panel3.TabIndex = 2;
            panel3.Visible = false;
            // 
            // button5
            // 
            button5.Location = new Point(322, 38);
            button5.Name = "button5";
            button5.Size = new Size(132, 46);
            button5.TabIndex = 1;
            button5.Text = "BOOK";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(33, 48);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(199, 27);
            textBox1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BackgroundImage = (Image)resources.GetObject("panel4.BackgroundImage");
            panel4.Controls.Add(dataGridView2);
            panel4.Controls.Add(button6);
            panel4.Controls.Add(textBox2);
            panel4.Location = new Point(212, 25);
            panel4.Name = "panel4";
            panel4.Size = new Size(556, 395);
            panel4.TabIndex = 3;
            panel4.Visible = false;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { A, B, C, D, E });
            dataGridView2.Location = new Point(16, 122);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(537, 118);
            dataGridView2.TabIndex = 2;
            // 
            // A
            // 
            A.HeaderText = "TRAIN NAME";
            A.MinimumWidth = 6;
            A.Name = "A";
            A.Width = 125;
            // 
            // B
            // 
            B.HeaderText = "STARTING TERMINAL";
            B.MinimumWidth = 6;
            B.Name = "B";
            B.Width = 125;
            // 
            // C
            // 
            C.HeaderText = "DESTINATION TERMINAL";
            C.MinimumWidth = 6;
            C.Name = "C";
            C.Width = 125;
            // 
            // D
            // 
            D.HeaderText = "SEATS";
            D.MinimumWidth = 6;
            D.Name = "D";
            D.Width = 125;
            // 
            // E
            // 
            E.HeaderText = "FARE";
            E.MinimumWidth = 6;
            E.Name = "E";
            E.Width = 125;
            // 
            // button6
            // 
            button6.Location = new Point(251, 49);
            button6.Name = "button6";
            button6.Size = new Size(123, 36);
            button6.TabIndex = 1;
            button6.Text = "SEARCH";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(30, 54);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(160, 27);
            textBox2.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.BackgroundImage = (Image)resources.GetObject("panel5.BackgroundImage");
            panel5.Controls.Add(button7);
            panel5.Controls.Add(textBox6);
            panel5.Controls.Add(textBox5);
            panel5.Controls.Add(textBox4);
            panel5.Controls.Add(textBox3);
            panel5.Location = new Point(209, 45);
            panel5.Name = "panel5";
            panel5.Size = new Size(569, 344);
            panel5.TabIndex = 4;
            panel5.Visible = false;
            // 
            // button7
            // 
            button7.Location = new Point(287, 29);
            button7.Name = "button7";
            button7.Size = new Size(129, 37);
            button7.TabIndex = 4;
            button7.Text = "ADD";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(52, 226);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(141, 27);
            textBox6.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(52, 159);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(141, 27);
            textBox5.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(52, 91);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(141, 27);
            textBox4.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(52, 34);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(141, 27);
            textBox3.TabIndex = 0;
            // 
            // USERMAIN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "USERMAIN";
            Text = "USERMAIN";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Panel panel2;
        private Button button4;
        private Button button3;
        private Button button2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn NAME;
        private DataGridViewTextBoxColumn START;
        private DataGridViewTextBoxColumn DESTINATION;
        private DataGridViewTextBoxColumn SEAT;
        private DataGridViewTextBoxColumn FARE;
        private Panel panel3;
        private Button button5;
        private TextBox textBox1;
        private Panel panel4;
        private Button button6;
        private TextBox textBox2;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn A;
        private DataGridViewTextBoxColumn B;
        private DataGridViewTextBoxColumn C;
        private DataGridViewTextBoxColumn D;
        private DataGridViewTextBoxColumn E;
        private Panel panel5;
        private Button button7;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
    }
}