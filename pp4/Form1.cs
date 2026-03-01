using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pp4
{
    public partial class Form1 : Form
    {
        double GrossIncome;
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double Brate, Bhour, Bincome;
            double Hrate, Hhour, Hincome;
            double Orate, Ohour, Oincome;

            double.TryParse(bb.Text, out Brate);
            double.TryParse(bbb.Text, out Bhour);
            double.TryParse(hh.Text, out Hrate);
            double.TryParse(hhh.Text, out Hhour);
            double.TryParse(oo.Text, out Orate);
            double.TryParse(ooo.Text, out Ohour);

            Bincome = Brate * Bhour;
            Hincome = Hrate * Hhour;
            Orate = Hrate * Ohour;

            oooo.Text = Orate.ToString();
            hhhh.Text = Hincome.ToString();
            bbbb.Text = Bincome.ToString();

            GrossIncome = Bincome + Hincome + Orate;

            double SSS, Phil, Pagibig, IncomeT, NetIncome, TotalDeduct, TaxIncome;
            double msc = Math.Max(5000, Math.Min(GrossIncome, 35000));

            SSS = msc * 0.05;

            if (GrossIncome <= 10000) Phil = 250;
            else if (GrossIncome >= 100000) Phil = 2500;
            else Phil = GrossIncome * 0.025;

            Pagibig = 200.00;

            TaxIncome = GrossIncome - (SSS + Phil + Pagibig);

            double sloa, ploa, fdepo, floa, other, slod;
            double.TryParse(sloan.Text, out sloa);
            double.TryParse(ploan.Text, out ploa);
            double.TryParse(fdeposit.Text, out fdepo);
            double.TryParse(floan.Text, out floa);
            double.TryParse(otherl.Text, out other);
            double.TryParse(sload.Text, out slod);



            if (TaxIncome <= 20833) IncomeT = 0;
            else if (TaxIncome <= 33333) IncomeT = (TaxIncome - 20833) * 0.15;
            else if (TaxIncome <= 66667) IncomeT = 1875 + (TaxIncome - 33333) * 0.20;
            else if (TaxIncome <= 166667) IncomeT = 8541.80 + (TaxIncome - 66667) * 0.25;
            else if (TaxIncome <= 666667) IncomeT = 33541.80 + (TaxIncome - 166667) * 0.30;
            else IncomeT = 183541.80 + (TaxIncome - 666667) * 0.35;

            TotalDeduct = SSS + Phil + Pagibig + IncomeT + sloa + ploa + fdepo + floa + other + slod;
            NetIncome = GrossIncome - TotalDeduct;

            Total.Text = TotalDeduct.ToString();
            ss.Text = SSS.ToString();
            ph.Text = Phil.ToString();
            pg.Text = Pagibig.ToString();
            it.Text = IncomeT.ToString();
            ntinc.Text = NetIncome.ToString();
            gross.Text = GrossIncome.ToString();



        }

        private void button3_Click(object sender, EventArgs e)
        {
            bb.Clear();
            bbb.Clear();
            bbbb.Clear();
            oo.Clear();
            ooo.Clear();
            oooo.Clear();
            hh.Clear();
            hhh.Clear();
            hhhh.Clear();
            Total.Clear();
            ss.Clear();
            ph.Clear();
            pg.Clear();
            it.Clear();
            ntinc.Clear();
            sloan.Clear();
            ploan.Clear();
            fdeposit.Clear();
            floan.Clear();
            otherl.Clear();
            sload.Clear();
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                $"Gross income: {gross.Text}\nNet Income:  {ntinc.Text}\nTotal Deductions: {Total.Text}",

                "Save Confirmation",

                MessageBoxButtons.OK

            );

            if (result == DialogResult.OK)
            {
            }
        }
        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                $"Gross income: {gross.Text}\nNet Income:  {ntinc.Text}\nTotal Deductions: {Total.Text}",

                "Save Confirmation",

                MessageBoxButtons.OK

            );

            if (result == DialogResult.OK)
            {
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog findDialog = new OpenFileDialog())
            {
                findDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                DialogResult result = findDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(findDialog.FileName);
                }
            }
        }
    }
}
