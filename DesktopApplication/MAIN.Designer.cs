namespace DesktopApplication
{
    partial class MAIN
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MAIN));
            label1 = new Label();
            label2 = new Label();
            adminopt = new Button();
            useropt = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            label1.Location = new Point(73, 49);
            label1.Name = "label1";
            label1.Size = new Size(654, 38);
            label1.TabIndex = 0;
            label1.Text = "WELCOME TO RAILWAY MANAGEMENT SYSTEM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 16.8F, FontStyle.Bold);
            label2.Location = new Point(56, 131);
            label2.Name = "label2";
            label2.Size = new Size(266, 38);
            label2.TabIndex = 1;
            label2.Text = "SELECT AN OPTION";
            // 
            // adminopt
            // 
            adminopt.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            adminopt.Location = new Point(73, 218);
            adminopt.Name = "adminopt";
            adminopt.Size = new Size(212, 60);
            adminopt.TabIndex = 3;
            adminopt.Text = "ADMIN";
            adminopt.UseVisualStyleBackColor = true;
            adminopt.Click += adminopt_Click;
            // 
            // useropt
            // 
            useropt.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            useropt.Location = new Point(454, 218);
            useropt.Name = "useropt";
            useropt.Size = new Size(190, 60);
            useropt.TabIndex = 4;
            useropt.Text = "USER";
            useropt.UseVisualStyleBackColor = true;
            useropt.Click += useropt_Click;
            // 
            // MAIN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(800, 450);
            Controls.Add(useropt);
            Controls.Add(adminopt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "MAIN";
            Text = "MAIN";
            Load += MAIN_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button adminopt;
        private Button useropt;
    }
}