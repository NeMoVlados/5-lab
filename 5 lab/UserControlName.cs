using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using _5_lab.FolderforModel;

namespace _5_lab
{
    public partial class UserControlName : UserControl
    {
        public UserControlName()
        {
            InitializeComponent();
        }
        public void Fill (Table_Motobike Motorbike)
        {
            label7.Text = Motorbike.ID.ToString();
            label8.Text = Motorbike.Model;
            label9.Text = Motorbike.Brand;
            label10.Text = Motorbike.Price.ToString();
            label11.Text = Motorbike.Horsepower.ToString();
            label12.Text = Motorbike.Mileage.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{Motorbike.Picture}");



        }
        private void UserControlName_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
