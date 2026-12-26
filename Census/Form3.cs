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
    public partial class Form3 : System.Windows.Forms.Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void homeheader_Click(object sender, EventArgs e)
        {
            homeheading.Show();
            hometxt1.Show();
            hometxt2.Show();
            hometxt3.Show();
            logo.Show();
            formlink.Show();
            aboutheading.Hide();
            abouttxt.Hide();
            contactheading.Hide();
            contacttxt.Hide();
        }

        private void aboutheader_Click(object sender, EventArgs e)
        {
            aboutheading.Show();
            abouttxt.Show();
            homeheading.Hide();
            hometxt1.Hide();
            hometxt2.Hide();
            hometxt3.Hide();
            logo.Hide();
            formlink.Hide();
            contactheading.Hide();
            contacttxt.Hide();
        }

        private void formlink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
        }

        private void contactheader_Click(object sender, EventArgs e)
        {
            contactheading.Show();
            contacttxt.Show();
            homeheading.Hide();
            hometxt1.Hide();
            hometxt2.Hide();
            hometxt3.Hide();
            logo.Hide();
            formlink.Hide();
            aboutheading.Hide();
            abouttxt.Hide();

        }

        private void logout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void homeheader_MouseEnter(object sender, EventArgs e)
        {
            homeheader.ForeColor = Color.Tomato;
        }

        private void homeheader_MouseLeave(object sender, EventArgs e)
        {
            homeheader.ForeColor = Color.White;
        }

        private void dataheader_MouseEnter(object sender, EventArgs e)
        {
            dataheader.ForeColor = Color.Tomato;
        }

        private void dataheader_MouseLeave(object sender, EventArgs e)
        {
            dataheader.ForeColor = Color.White;
        }

        private void aboutheader_MouseEnter(object sender, EventArgs e)
        {
            aboutheader.ForeColor = Color.Tomato;
        }

        private void aboutheader_MouseLeave(object sender, EventArgs e)
        {
            aboutheader.ForeColor = Color.White;
        }

        private void contactheader_MouseEnter(object sender, EventArgs e)
        {
            contactheader.ForeColor = Color.Tomato;
        }

        private void contactheader_MouseLeave(object sender, EventArgs e)
        {
            contactheader.ForeColor = Color.White;
        }

        private void logout_MouseEnter(object sender, EventArgs e)
        {
            logout.ForeColor = Color.Tomato;
        }

        private void logout_MouseLeave(object sender, EventArgs e)
        {
            logout.ForeColor = Color.White;
        }

        private void aboutheading_Click(object sender, EventArgs e)
        {

        }

        private void dataheader_Click(object sender, EventArgs e)
        {
            this.Hide();
            s form5 = new s();
            form5.Show();
        }

        private void formlink_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            household HouseHold = new household();
            HouseHold.Show();
        }
    }
}
