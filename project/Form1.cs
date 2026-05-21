using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            BD.Connection();
        }
        Form current;
        public void OpenForm(Form child)
        {
            if (current != null)
            {
                current.Close();
            }
            current = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(child);
            panelContent.Tag = child;
            child.BringToFront();
            child.Show();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (BD.AuthUser(txtLogin.Text, txtPassword.Text))
            {
             
                User.Name = txtLogin.Text;
                labelTitle.Text = txtLogin.Text; 
                OpenForm(new Form2());

            }
            else
            {
                MessageBox.Show("такого пользователя нет");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
          
            if (BD.RegisterUser(txtLogin.Text, txtPassword.Text, txtName.Text, txtPhone.Text) == "OK")
            {
                OpenForm(new Form2());
                User.Name = txtLogin.Text;
                labelTitle.Text = txtLogin.Text;

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panelFields_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
