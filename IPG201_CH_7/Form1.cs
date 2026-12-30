using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IPG201_CH_7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            Form2 a = new Form2();
            a.MdiParent = this;
            a.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 x = new Form3();
            x.MdiParent = this;
            x.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox s = (ComboBox)sender;
            switch (s.SelectedItem)
            {
                case "ArrangeIcons":
                    this.LayoutMdi(MdiLayout.ArrangeIcons);
                    break;
                case "Cascade":
                    this.LayoutMdi(MdiLayout.Cascade);
                    break;
                case "TileHorizontal":
                    this.LayoutMdi(MdiLayout.TileHorizontal);
                    break;
                case "TileVertical":
                    this.LayoutMdi(MdiLayout.TileVertical);
                    break;
            }

        }
    }
}
