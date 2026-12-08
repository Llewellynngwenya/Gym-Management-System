using System;
using System.Data;
using System.Windows.Forms;

namespace Gym_Management_System
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        DataHandler handler = new DataHandler();

        private void Form2_Load(object sender, EventArgs e)
        {
            Text = "Member Registration";
            label11.Text = "Member Registration";

            // Show the members as a table with one column per field.
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.Columns.Clear();
            foreach (string header in new[] { "Member ID", "First Name", "Last Name", "Date of Birth", "Gender",
                                              "Phone", "Address", "Training Program", "Start Date", "End Date" })
            {
                listView1.Columns.Add(header, 90);
            }

            LoadMembers();
        }

        private void LoadMembers()
        {
            listView1.Items.Clear();
            try
            {
                foreach (DataRow dr in handler.DisplayMember().Rows)
                {
                    // Column names match database/schema.sql
                    ListViewItem item = new ListViewItem(dr["MemberID"].ToString());
                    item.SubItems.Add(dr["FirstName"].ToString());
                    item.SubItems.Add(dr["LastName"].ToString());
                    item.SubItems.Add(FormatDate(dr["DateOfBirth"]));
                    item.SubItems.Add(dr["Gender"].ToString());
                    item.SubItems.Add(dr["Phone"].ToString());
                    item.SubItems.Add(dr["Address"].ToString());
                    item.SubItems.Add(dr["TrainingProgram"].ToString());
                    item.SubItems.Add(FormatDate(dr["StartDate"]));
                    item.SubItems.Add(FormatDate(dr["EndDate"]));

                    listView1.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load members: " + ex.Message);
            }
        }

        private static string FormatDate(object value)
        {
            return value is DateTime d ? d.ToString("yyyy-MM-dd") : value.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LoadMembers();
        }

        // "Register" button
        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int memberId))
            {
                MessageBox.Show("Member ID must be a whole number.");
                return;
            }
            if (!DateTime.TryParse(textBox4.Text, out DateTime dateOfBirth) ||
                !DateTime.TryParse(textBox9.Text, out DateTime startDate) ||
                !DateTime.TryParse(textBox10.Text, out DateTime endDate))
            {
                MessageBox.Show("Enter dates as yyyy-mm-dd.");
                return;
            }
            if (endDate < startDate)
            {
                MessageBox.Show("Membership end date must be after the start date.");
                return;
            }

            // Phone is kept as text so leading zeros (e.g. 0821234567) are not lost.
            handler.RegisterMember(memberId, textBox2.Text, textBox3.Text, dateOfBirth, textBox5.Text,
                                   textBox6.Text, textBox7.Text, textBox8.Text, startDate, endDate);
            LoadMembers();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillFromSelection();
        }

        private void listView1_MouseClick(object sender, MouseEventArgs e)
        {
            FillFromSelection();
        }

        private void FillFromSelection()
        {
            if (listView1.SelectedItems.Count == 0)
            {
                return;
            }

            ListViewItem item = listView1.SelectedItems[0];
            textBox1.Text = item.SubItems[0].Text;
            textBox2.Text = item.SubItems[1].Text;
            textBox3.Text = item.SubItems[2].Text;
            textBox4.Text = item.SubItems[3].Text;
            textBox5.Text = item.SubItems[4].Text;
            textBox6.Text = item.SubItems[5].Text;
            textBox7.Text = item.SubItems[6].Text;
            textBox8.Text = item.SubItems[7].Text;
            textBox9.Text = item.SubItems[8].Text;
            textBox10.Text = item.SubItems[9].Text;
        }

        // "Delete" button
        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int memberId))
            {
                MessageBox.Show("Select a member or enter a valid Member ID first.");
                return;
            }
            handler.DeleteMember(memberId);
            LoadMembers();
        }

        // "Clear" button: empties the input fields.
        private void button3_Click(object sender, EventArgs e)
        {
            foreach (TextBox box in new[] { textBox1, textBox2, textBox3, textBox4, textBox5,
                                            textBox6, textBox7, textBox8, textBox9, textBox10 })
            {
                box.Clear();
            }
        }

        // "Exit" button: closes this window only, not the whole app.
        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
