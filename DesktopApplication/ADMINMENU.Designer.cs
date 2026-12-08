namespace DesktopApplication
{
    partial class ADMINMENU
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ADMINMENU));
            usernamelab = new Label();
            passlab = new Label();
            log = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // usernamelab
            // 
            usernamelab.AutoSize = true;
            usernamelab.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            usernamelab.Location = new Point(140, 130);
            usernamelab.Name = "usernamelab";
            usernamelab.Size = new Size(115, 28);
            usernamelab.TabIndex = 0;
            usernamelab.Text = "USERNAME";
            // 
            // passlab
            // 
            passlab.AutoSize = true;
            passlab.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            passlab.Location = new Point(140, 197);
            passlab.Name = "passlab";
            passlab.Size = new Size(118, 28);
            passlab.TabIndex = 1;
            passlab.Text = "PASSWORD";
            // 
            // log
            // 
            log.AutoSize = true;
            log.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            log.Location = new Point(298, 42);
            log.Name = "log";
            log.Size = new Size(145, 54);
            log.TabIndex = 2;
            log.Text = "LOGIN";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(318, 130);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(318, 201);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(538, 201);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "ENTER";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(591, 373);
            button2.Name = "button2";
            button2.Size = new Size(170, 41);
            button2.TabIndex = 6;
            button2.Text = "BACK";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // ADMINMENU
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(log);
            Controls.Add(passlab);
            Controls.Add(usernamelab);
            Name = "ADMINMENU";
            Text = "ADMINMENU";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label usernamelab
       ;
        private Label passlab;
        private Label log;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private Button button2;
    }
}