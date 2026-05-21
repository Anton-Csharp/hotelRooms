using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        public string nick { get { return label1.Text; } set { label1.Text += value; } }
        public int num { get { return Convert.ToInt32(label2.Text); } set { label2.Text += value.ToString(); } }
        public string classnum { get { return label5.Text; } set { label5.Text += value; } }
        public string date { get { return label4.Text; } set { label4.Text += value; } }
        public int count { get { return Convert.ToInt32(label3.Text); } set { label3.Text += value.ToString(); } }


        private void button1_Click(object sender, EventArgs e)
        {
            BD.AprovOrder();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BD.deleteOrder();
            FlowLayoutPanel panel = this.Parent as FlowLayoutPanel;

            if (panel != null)
            {
                panel.Controls.Remove(this);
                this.Dispose();
            }
        }
    }
}
