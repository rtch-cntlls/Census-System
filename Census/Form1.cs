using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Census
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void username_Enter(object sender, EventArgs e)
        {
            if (username.Text == "Username")
            {
                username.Text = "";
            }
        }

        private void username_Leave(object sender, EventArgs e)
        {
            if (username.Text == "")
            {
                username.Text = "Username";
            }
        }

        private void password_Enter(object sender, EventArgs e)
        {
            if (password.Text == "Password")
            {
                password.Text = "";
            }
        }

        private void password_Leave(object sender, EventArgs e)
        {
            if (password.Text == "")
            {
                password.Text = "Password";
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void login_MouseEnter(object sender, EventArgs e)
        {
            login.BackColor = Color.LawnGreen;
        }

        private void login_MouseLeave(object sender, EventArgs e)
        {
            login.BackColor = Color.Aqua;
        }

        private void login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(username.Text) || username.Text == "Firstname")
            {
                MessageBox.Show("Please enter a valid Firstname.");
                return;
            }

            if (string.IsNullOrEmpty(password.Text) || password.Text == "Lastname")
            {
                MessageBox.Show("Please enter a valid Lastname.");
                return;
            }
            string query = "SELECT * FROM LoginRegistration WHERE Username = '" + username.Text + "' AND Password = '" + password.Text + "'";
            database db = new database();

            DataTable result = db.selectCMD(query);

            if (result.Rows.Count > 0)
            {
                MessageBox.Show("Login successful!");
                this.Hide();
                Form3 form3 = new Form3();
                form3.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
        }

        private void registerlink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void exit_MouseEnter(object sender, EventArgs e)
        {
            exit.BackColor = Color.Red;
        }

        private void exit_MouseLeave(object sender, EventArgs e)
        {
            exit.BackColor = Color.Black;
        }
    }
}
