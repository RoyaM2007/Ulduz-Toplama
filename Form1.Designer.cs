namespace Ukduz_Toplama
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnBasla = new Button();
            lblXal = new Label();
            lblVaxt = new Label();
            btnUlduz = new Button();
            timerVaxt = new System.Windows.Forms.Timer(components);
            timerUlduz = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // btnBasla
            // 
            btnBasla.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBasla.Location = new Point(12, 22);
            btnBasla.Name = "btnBasla";
            btnBasla.Size = new Size(94, 39);
            btnBasla.TabIndex = 0;
            btnBasla.Text = "Basla";
            btnBasla.UseVisualStyleBackColor = true;
            btnBasla.Click += btnBasla_Click;
            // 
            // lblXal
            // 
            lblXal.AutoSize = true;
            lblXal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblXal.Location = new Point(143, 29);
            lblXal.Name = "lblXal";
            lblXal.Size = new Size(59, 25);
            lblXal.TabIndex = 1;
            lblXal.Text = "Xal: 0";
            // 
            // lblVaxt
            // 
            lblVaxt.AutoSize = true;
            lblVaxt.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVaxt.Location = new Point(543, 29);
            lblVaxt.Name = "lblVaxt";
            lblVaxt.Size = new Size(80, 25);
            lblVaxt.TabIndex = 2;
            lblVaxt.Text = "Vaxt: 30";
            // 
            // btnUlduz
            // 
            btnUlduz.Font = new Font("Segoe UI", 25.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUlduz.ForeColor = Color.Goldenrod;
            btnUlduz.Location = new Point(271, 206);
            btnUlduz.Name = "btnUlduz";
            btnUlduz.Size = new Size(85, 85);
            btnUlduz.TabIndex = 3;
            btnUlduz.Text = "★";
            btnUlduz.UseVisualStyleBackColor = true;
            btnUlduz.Click += btnUlduz_Click;
            // 
            // timerVaxt
            // 
            timerVaxt.Tick += timerVaxt_Tick;
            // 
            // timerUlduz
            // 
            timerUlduz.Tick += timerUlduz_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(706, 624);
            Controls.Add(btnUlduz);
            Controls.Add(lblVaxt);
            Controls.Add(lblXal);
            Controls.Add(btnBasla);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ulduz Toplama";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBasla;
        private Label lblXal;
        private Label lblVaxt;
        private Button btnUlduz;
        private System.Windows.Forms.Timer timerVaxt;
        private System.Windows.Forms.Timer timerUlduz;
    }
}
