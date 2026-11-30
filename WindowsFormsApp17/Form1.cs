using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Properties.Settings.Default.Dil);
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dildegis("tr-TR");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dildegis("en-Us");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dildegis("de-DE");
        }
        public void dildegis(string secilen)
        {
            Properties.Settings.Default.Dil = secilen;
            Properties.Settings.Default.Save();
            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(Properties.Settings.Default.Dil);

            this.Controls.Clear();
            this.InitializeComponent();
        }
    }
}
