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
        public Form2()
        {
            InitializeComponent();
            if (User.Name != "Admin")
            {
                tabControl1.TabPages.Remove(tabPage2);
            }
               
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
