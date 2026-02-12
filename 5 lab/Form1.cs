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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static ModelDB DB = new ModelDB();
        List <Table_Motobike> Motorbikes = DB.Table_Motobike.ToList();
        int AccNumber = 0;
        private void Loading()
        {
            userControlName1.Fill(Motorbikes[AccNumber]);
            userControlName2.Fill(Motorbikes[AccNumber + 1]);
        }
        private void Loading(bool Incr)
        {
            if (Incr == true && Motorbikes.Count > AccNumber + 2)
                AccNumber++;
            else if (Incr == false && 0 <= AccNumber - 1)
                AccNumber--;
            else
                return;
            Loading();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Loading(false);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Loading(true);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Loading();
        }

        private void userControlName1_Load(object sender, EventArgs e)
        {

        }
    }
}
