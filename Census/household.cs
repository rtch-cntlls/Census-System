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
    public partial class household : Form
    {
        public household()
        {
            InitializeComponent();
        }

        private void submit_Click(object sender, EventArgs e)
        {
            string sql = "Insert into newTotal Values ('"+name.Text+"','"+member.Text+"')";
            database db = new database();
            if (db.CMD(sql) > 0)
            {
                MessageBox.Show("Successfully submitted please fill out the next form.");
                this.Hide();
                Form4 form4 = new Form4();
                form4.Show();
            }
            else
            {
                MessageBox.Show("Error submit");
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 form3 = new Form3();
            form3.Show();
        }
    }
}
