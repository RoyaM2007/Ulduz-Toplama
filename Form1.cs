namespace Ukduz_Toplama
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int vaxt = 30;

        Random random = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void UlduzYerlestir()
        {
            int x = random.Next(0, ClientSize.Width - btnUlduz.Width);
            int y = random.Next(80, ClientSize.Height - btnUlduz.Height);

            btnUlduz.Location = new Point(x, y);
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;

            lblXal.Text = "Xal: " + xal;
            lblVaxt.Text = "Vaxt: " + vaxt;

            btnUlduz.Visible = true;

            btnBasla.Enabled = false;

            timerVaxt.Interval = 1000;
            timerUlduz.Interval = 800;

            timerVaxt.Start();
            timerUlduz.Start();
        }

        private void timerUlduz_Tick(object sender, EventArgs e)
        {
            UlduzYerlestir();
        }

        private void btnUlduz_Click(object sender, EventArgs e)
        {
            xal++;

            lblXal.Text = "Xal: " + xal;

            UlduzYerlestir();
        }

        private void timerVaxt_Tick(object sender, EventArgs e)
        {
            vaxt--;

            lblVaxt.Text = "Vaxt: " + vaxt;

            if (vaxt == 0)
            {
                timerVaxt.Stop();
                timerUlduz.Stop();

                btnUlduz.Visible = false;
                btnBasla.Enabled = true;

                MessageBox.Show("Oyun bitdi! Topladığınız xal: " + xal,
                                "Oyun bitdi");
            }
        }
    }
}
