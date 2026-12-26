using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Census
{
    public partial class s : System.Windows.Forms.Form
    {
        public s()
        {
            InitializeComponent();

            string a = "Select Count (*) From newTotal";
            database db = new database();
            var count = db.selectCMD(a);
            int totalhousehold = Convert.ToInt32(count.Rows[0][0]);
            numhousehold.Text = totalhousehold.ToString();

            

            String totalage = "Select Count(*) FROM NewData";
            var totalRecordsCount = db.selectCMD(totalage);
            int totalrecords = Convert.ToInt32(totalRecordsCount.Rows[0][0]);
            tt.Text = totalrecords.ToString();

            String Children = "Select Count(*) FROM NewData WHERE (Age >= 0 AND Age <= 14)";
            var count1 = db.selectCMD(Children);
            int childrencount = Convert.ToInt32(count1.Rows[0][0]);
            childrenpopulation.Text = childrencount.ToString();

            if (totalrecords != 0)
            {
                double childrenPercentage = ((double)childrencount / totalrecords) * 100;
                childrenp.Text = childrenPercentage.ToString("F2") + "%";
            }

            String Youth = "Select Count(*) FROM NewData WHERE (Age >= 15 AND Age <= 24)";
            var count2 = db.selectCMD(Youth);
            int youthcount = Convert.ToInt32(count2.Rows[0][0]);
            youthpopulation.Text = youthcount.ToString();

            if (totalrecords != 0)
            {
                double youthPercentage = ((double)youthcount / totalrecords) * 100;
                youthp.Text = youthPercentage.ToString("F2") + "%";
            }

            String Adult = "Select Count(*) FROM NewData WHERE (Age >= 24 AND Age <= 64)";
            var count3 = db.selectCMD(Adult);
            int adultcount = Convert.ToInt32(count3.Rows[0][0]);
            adultpopulation.Text = adultcount.ToString();

            if (totalrecords != 0)
            {
                double adultPercentage = ((double)adultcount / totalrecords) * 100;
                adultp.Text = adultPercentage.ToString("F2") + "%";
            }

            String Senior = "Select Count(*) FROM NewData WHERE (Age >= 65)";
            var count4 = db.selectCMD(Senior);
            int seniorcount = Convert.ToInt32(count4.Rows[0][0]);
            seniorpopulation.Text = seniorcount.ToString();

            if (totalrecords != 0)
            {
                double seniorPercentage = ((double)seniorcount / totalrecords) * 100;
                seniorp.Text = seniorPercentage.ToString("F2") + "%";
            }
            double totalPercentage = ((double)(childrencount + youthcount + adultcount + seniorcount) / totalrecords) * 100;
            totalp.Text = totalPercentage.ToString("F2") + "%";
        }

        private void locationpage_Click(object sender, EventArgs e)
        {
            locationpic.Show();
            locationtxt1.Show();
            locationtxt2.Show();
            locationtxt3.Show();
            locationtxt4.Show();
            locationtxt5.Show();
            locationtxt6.Show();
            personaldata.Hide();
            lst.Hide();
            summaryContent.Hide();
            
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseDataSet7.NewData' table. You can move, or remove it, as needed.
            this.newDataTableAdapter.Fill(this.databaseDataSet7.NewData);
            // TODO: This line of code loads data into the 'databaseDataSet6.newTotal' table. You can move, or remove it, as needed.
            this.newTotalTableAdapter.Fill(this.databaseDataSet6.newTotal);
        }

        private void datapage_Click(object sender, EventArgs e)
        {
            personaldata.Refresh();
            personaldata.Show();
            locationpic.Hide();
            locationtxt1.Hide();
            locationtxt2.Hide();
            locationtxt3.Hide();
            locationtxt4.Hide();
            locationtxt5.Hide();
            locationtxt6.Hide();
            lst.Hide();
            summaryContent.Hide();
            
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
            exit.BackColor = Color.White;
        }

        private void locationpage_MouseEnter(object sender, EventArgs e)
        {
            locationpage.ForeColor = Color.Tomato;
        }

        private void locationpage_MouseLeave(object sender, EventArgs e)
        {
            locationpage.ForeColor = Color.White;
        }

        private void datapage_MouseEnter(object sender, EventArgs e)
        {
            datapage.ForeColor = Color.Tomato;
        }

        private void datapage_MouseLeave(object sender, EventArgs e)
        {
            datapage.ForeColor = Color.White;
        }

        private void list_Click(object sender, EventArgs e)
        {
            lst.Show();
            personaldata.Hide();
            locationpic.Hide();
            locationtxt1.Hide();
            locationtxt2.Hide();
            locationtxt3.Hide();
            locationtxt4.Hide();
            locationtxt5.Hide();
            locationtxt6.Hide();
            summaryContent.Hide();
            
        }

        private void summary_Click(object sender, EventArgs e)
        {
            summaryContent.Show();
            Content.Show();
            lst.Hide();
            personaldata.Hide();
            locationpic.Hide();
            locationtxt1.Hide();
            locationtxt2.Hide();
            locationtxt3.Hide();
            locationtxt4.Hide();
            locationtxt5.Hide();
            locationtxt6.Hide();
            

            database db = new database();
            string b = "Select Count (*) From NewData";
            var Count = db.selectCMD(b);
            int totalpopulation = Convert.ToInt32(Count.Rows[0][0]);
            householdpp.Text = totalpopulation.ToString();

            string fetchQuery = "SELECT [Total Member of Household] FROM newTotal";
            var memberData = db.selectCMD(fetchQuery);

            if (memberData.Rows.Count > 0)
            {
                int totalMembers = 0;

                foreach (DataRow row in memberData.Rows)
                {
                    int membersInHousehold = Convert.ToInt32(row["Total Member of Household"]);
                    totalMembers += membersInHousehold;
                }

                double averageHouseholdSize = (double)totalMembers / memberData.Rows.Count;
                average.Text = averageHouseholdSize.ToString("F2");
            }

        }

        private void age_Click(object sender, EventArgs e)
        {

        }

        private void summary_MouseEnter(object sender, EventArgs e)
        {
            summary.ForeColor = Color.Tomato;
        }

        private void summary_MouseLeave(object sender, EventArgs e)
        {
            summary.ForeColor = Color.White;
        }

        private void list_MouseEnter(object sender, EventArgs e)
        {
            list.ForeColor = Color.Tomato;
        }

        private void list_MouseLeave(object sender, EventArgs e)
        {
            list.ForeColor = Color.White;
        }
    }
}
