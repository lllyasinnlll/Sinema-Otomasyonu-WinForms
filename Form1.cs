namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
        int kasatutar = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            int mısır, su, çay, bilet, toplam;
            mısır = Convert.ToInt16(textBox1.Text);
            su = Convert.ToInt16(textBox2.Text);
            çay = Convert.ToInt16(textBox3.Text);
            bilet = Convert.ToInt16(textBox4.Text);
            toplam = (mısır * 4) + (su * 1) + (çay * 2) + (bilet * 8);
            label10.Text = Convert.ToString(toplam);
            kasatutar = kasatutar + toplam;
            label12.Text = Convert.ToString(kasatutar);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            textBox4.Text = " ";
            textBox1.Focus();
        }
    }
}
