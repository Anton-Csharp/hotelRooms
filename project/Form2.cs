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
    public partial class Form2 : Form
    {
        public int count;
        public Form2()
        {
            InitializeComponent();
            if (User.Name != "admin")
            {
                tabControl1.TabPages.Remove(tabPage2);
            }
               
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (count==0)
            {
                
                BD.createOrder(Convert.ToInt32(textBox1.Text), Convert.ToInt32(textBox2.Text), comboBox1.SelectedItem.ToString(), textBox3.Text, User.Id);
                UserControl1 cntrl = new UserControl1();
                cntrl.nick = User.Name;
                cntrl.num = Convert.ToInt32(textBox1.Text);
                cntrl.count = Convert.ToInt32(textBox2.Text);
                cntrl.classnum = comboBox1.SelectedItem.ToString();
                cntrl.date = textBox3.Text;
                flowLayoutPanel1.Controls.Add(cntrl);
                count++;
                label1.Visible = true;

            }
            else
            {
                MessageBox.Show("вы можете отправить только 1 заявку");
            }
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BD.updOrder();
            if (User.apr == true)
            {
                label1.Text = "Ваша заявка одобрена";
                count = 0;
            }
        }
    }
}
