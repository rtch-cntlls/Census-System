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
    public partial class Form4 : System.Windows.Forms.Form
    {
        public Form4()
        {
            InitializeComponent();
            

        }

        private void clear_Click(object sender, EventArgs e)
        {
            surnametxt.Clear();
            firstnametxt.Clear();
            middlenametxt.Clear();
            agetxt.Clear();
            sextxt.Clear();
            birthdatetxt.Clear();
            placeofbirthtxt.Clear();
            civilstatustxt.Clear();
            educationalattainmenttxt.Clear();
            occupationtxt.Clear();
            yearsofstaytxt.Clear();
            votertxt.Clear();
        }

        private void submit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(surnametxt.Text))
            {
                MessageBox.Show("Please enter your Surname");
                return;
            }
            if (string.IsNullOrEmpty(firstnametxt.Text))
            {
                MessageBox.Show("Please enter your Firstname");
                return;
            }
            if (string.IsNullOrEmpty(middlenametxt.Text))
            {
                MessageBox.Show("Please enter your Middle");
                return;
            }
            if (string.IsNullOrEmpty(agetxt.Text))
            {
                MessageBox.Show("Please enter your Age");
                return;
            }
            if (string.IsNullOrEmpty(sextxt.Text))
            {
                MessageBox.Show("Please enter your Sex");
                return;
            }
            if (string.IsNullOrEmpty(birthdatetxt.Text))
            {
                MessageBox.Show("Please enter your Birthdate");
                return;
            }
            if (string.IsNullOrEmpty(placeofbirthtxt.Text))
            {
                MessageBox.Show("Please enter your Place of place");
                return;
            }
            if (string.IsNullOrEmpty(civilstatustxt.Text))
            {
                MessageBox.Show("Please enter your Civil Status");
                return;
            }
            if (string.IsNullOrEmpty(educationalattainmenttxt.Text))
            {
                MessageBox.Show("Please enter your Educational Attainment");
                return;
            }
            if (string.IsNullOrEmpty(occupationtxt.Text))
            {
                MessageBox.Show("Please enter your Occupation");
                return;
            }
            if (string.IsNullOrEmpty(monthlyTxt.Text))
            {
                MessageBox.Show("Please enter your Monthly Income");
                return;
            }
            if (string.IsNullOrEmpty(relationshiptxt.Text))
            {
                MessageBox.Show("Please enter Relationship");
                return;
            }
            if (string.IsNullOrEmpty(yearsofstaytxt.Text))
            {
                MessageBox.Show("Please enter how many years you stay");
                return;
            }
            if (string.IsNullOrEmpty(votertxt.Text))
            {
                MessageBox.Show("Please enter Yes or No in the Registered Voter field");
                return;
            }

            String sql = "Insert into NewData Values ('" + surnametxt.Text.ToString() + "','" + firstnametxt.Text.ToString() + "','" + middlenametxt.Text.ToString() + "','" + agetxt.Text.ToString() + "'," +
                "'" + sextxt.Text.ToString() + "','" + birthdatetxt.Text.ToString() + "','" + placeofbirthtxt.Text.ToString() + "','" + civilstatustxt.Text.ToString() + "','" + educationalattainmenttxt.Text.ToString() + "'," +
                "'" + occupationtxt.Text.ToString() + "','"+monthlyTxt.Text.ToString() +"','"+relationshiptxt.Text.ToString() +"','" + yearsofstaytxt.Text.ToString() + "','" + votertxt.Text.ToString() + "')";
            database db = new database();
            if (db.CMD(sql) > 0)
            {
                MessageBox.Show("Registration successful.");
            }
            else
            {
               
            }
            surnametxt.Clear();
            firstnametxt.Clear();
            middlenametxt.Clear();
            agetxt.Clear();
            sextxt.Clear();
            birthdatetxt.Clear();
            placeofbirthtxt.Clear();
            civilstatustxt.Clear();
            educationalattainmenttxt.Clear();
            occupationtxt.Clear();
            monthlyTxt.Clear();
            relationshiptxt.Clear();
            yearsofstaytxt.Clear();
            votertxt.Clear();       
        }

        private void votertxt_MouseEnter(object sender, EventArgs e)
        {
            if (votertxt.Text == "Yes or No")
            {
                votertxt.Text = "";
            }
        }

        private void votertxt_MouseLeave(object sender, EventArgs e)
        {
            if (votertxt.Text == "")
            {
                votertxt.Text = "Yes or No";
            }
        }

        private void agetxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void yearsofstaytxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void submit_MouseEnter(object sender, EventArgs e)
        {
            submit.BackColor = Color.LawnGreen;
        }

        private void submit_MouseLeave(object sender, EventArgs e)
        {
            submit.BackColor = Color.Aquamarine;
        }

        private void clear_MouseEnter(object sender, EventArgs e)
        {
            clear.BackColor = Color.Red;
        }

        private void clear_MouseLeave(object sender, EventArgs e)
        {
            clear.BackColor = Color.White;
        }

        private void exit_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void exit_MouseEnter(object sender, EventArgs e)
        {
            exit.BackColor = Color.Red;
        }

        private void exit_MouseLeave(object sender, EventArgs e)
        {
            exit.BackColor = Color.Black;
        }

        private void member_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void newForm_Click(object sender, EventArgs e)
        {
           
        }

        private void member_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
