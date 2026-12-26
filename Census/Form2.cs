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
    public partial class Form2 : System.Windows.Forms.Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void firstname_Enter(object sender, EventArgs e)
        {
            if (firstname.Text == "Firstname")
            {
                firstname.Text = "";
            }
        }

        private void firstname_Leave(object sender, EventArgs e)
        {
            if (firstname.Text == "")
            {
                firstname.Text = "Firstname";
            }
        }

        private void lastname_Enter(object sender, EventArgs e)
        {
            if (lastname.Text == "Lastname")
            {
                lastname.Text = "";
            }
        }

        private void lastname_Leave(object sender, EventArgs e)
        {
            if (lastname.Text == "")
            {
                lastname.Text = "Lastname";
            }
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

        private void comfirmpassword_Enter(object sender, EventArgs e)
        {
            if (comfirmpassword.Text == "Comfirm Password")
            {
                comfirmpassword.Text = "";
            }
        }

        private void comfirmpassword_Leave(object sender, EventArgs e)
        {
            if (comfirmpassword.Text == "")
            {
                comfirmpassword.Text = "Comfirm Password";
            }
        }

        private void backtologin_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void register_MouseEnter(object sender, EventArgs e)
        {
            register.BackColor = Color.SkyBlue;
        }

        private void register_MouseLeave(object sender, EventArgs e)
        {
            register.BackColor = Color.LawnGreen;
        }

        private void register_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(firstname.Text) || firstname.Text == "Firstname")
            {
                MessageBox.Show("Please enter a valid Firstname.");
                return;
            }

            if (string.IsNullOrEmpty(lastname.Text) || lastname.Text == "Lastname")
            {
                MessageBox.Show("Please enter a valid Lastname.");
                return;
            }

            if (string.IsNullOrEmpty(username.Text) || username.Text == "Username")
            {
                MessageBox.Show("Please enter a valid Username.");
                return;
            }

            if (string.IsNullOrEmpty(password.Text) || password.Text == "Password")
            {
                MessageBox.Show("Please enter a valid Password.");
                return;
            }

            if (string.IsNullOrEmpty(comfirmpassword.Text) || comfirmpassword.Text == "Comfirm Password")
            {
                MessageBox.Show("Please enter a valid Confirm Password.");
                return;
            }

            if (password.Text != comfirmpassword.Text)
            {
                MessageBox.Show("Passwords do not match. Please enter matching passwords.");
                return;
            }
            String sql = "Insert into LoginRegistration Values ('" + firstname.Text + "','" + lastname.Text + "','" + username.Text + "','" + password.Text + "')";
            database db = new database();
            if (db.CMD(sql) > 0)
            {
                MessageBox.Show("Registration successful.");
                this.Hide();
                Form1 form1 = new Form1();
                form1.Show();

            }
            else
            {
                MessageBox.Show("error");
            }
        }
    }
}
