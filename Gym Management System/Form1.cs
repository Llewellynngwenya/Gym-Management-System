using System;
using System.Windows.Forms;

namespace Gym_Management_System
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
			btnExit.Click += (s, e) => Close();
		}

		DataHandler handler = new DataHandler();
		BindingSource src = new BindingSource();

		private void label4_Click(object sender, EventArgs e)
		{
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			// Show the TrainProgram table exactly as it is in the database.
			dataGridView1.Columns.Clear();
			dataGridView1.AutoGenerateColumns = true;
			LoadPrograms();
		}

		private void LoadPrograms()
		{
			try
			{
				src.DataSource = handler.DisplayProgram();
				dataGridView1.DataSource = src;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Could not load training programs: " + ex.Message);
			}
		}

		// Reads and checks the form fields. Returns false (and shows a message) if any number is invalid.
		private bool TryReadProgram(out int id, out int schedule, out int duration)
		{
			schedule = 0;
			duration = 0;
			if (!int.TryParse(txtProgramId.Text, out id))
			{
				MessageBox.Show("Program ID must be a whole number.");
				return false;
			}
			if (!int.TryParse(txtSchedule.Text, out schedule))
			{
				MessageBox.Show("Schedule must be a whole number.");
				return false;
			}
			if (!int.TryParse(txtDuration.Text, out duration))
			{
				MessageBox.Show("Duration must be a whole number.");
				return false;
			}
			return true;
		}

		private void btnRegister_Click(object sender, EventArgs e)
		{
			if (TryReadProgram(out int id, out int schedule, out int duration))
			{
				handler.Register(id, txtName.Text, txtDescription.Text, txtInstructor.Text, schedule, txtCapcity.Text, duration);
				LoadPrograms();
			}
		}

		private void txtDuration_TextChanged(object sender, EventArgs e)
		{
		}

		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0)
			{
				return;
			}

			DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
			row.Selected = true;

			txtProgramId.Text = row.Cells["ProgramID"].FormattedValue.ToString();
			txtName.Text = row.Cells["ProgramName"].FormattedValue.ToString();
			txtDescription.Text = row.Cells["Description"].FormattedValue.ToString();
			txtInstructor.Text = row.Cells["Instructor"].FormattedValue.ToString();
			txtSchedule.Text = row.Cells["Schedule"].FormattedValue.ToString();
			txtCapcity.Text = row.Cells["Capacity"].FormattedValue.ToString();
			txtDuration.Text = row.Cells["Duration"].FormattedValue.ToString();
		}

		// "Save" button: reload the grid from the database.
		private void button2_Click(object sender, EventArgs e)
		{
			LoadPrograms();
		}

		// "First" button
		private void button3_Click(object sender, EventArgs e)
		{
			src.MoveFirst();
		}

		// "Next" button
		private void button1_Click(object sender, EventArgs e)
		{
			src.MoveNext();
		}

		private void btnMember_Click(object sender, EventArgs e)
		{
			Form2 f = new Form2();
			f.Show();
		}

		// "Previous" button
		private void btnUpdate_Click(object sender, EventArgs e)
		{
			src.MovePrevious();
		}

		// "Update" button
		private void button4_Click(object sender, EventArgs e)
		{
			if (TryReadProgram(out int id, out int schedule, out int duration))
			{
				handler.Update(id, txtName.Text, txtDescription.Text, txtInstructor.Text, schedule, txtCapcity.Text, duration);
				LoadPrograms();
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(txtProgramId.Text, out int id))
			{
				MessageBox.Show("Select a program or enter a valid Program ID first.");
				return;
			}
			handler.Delete(id);
			LoadPrograms();
		}
	}
}
