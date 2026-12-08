
namespace Gym_Management_System
{
	partial class Form1
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.btnRegister = new System.Windows.Forms.Button();
			this.btnPrevious = new System.Windows.Forms.Button();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnExit = new System.Windows.Forms.Button();
			this.txtProgramId = new System.Windows.Forms.TextBox();
			this.txtName = new System.Windows.Forms.TextBox();
			this.txtDescription = new System.Windows.Forms.TextBox();
			this.txtInstructor = new System.Windows.Forms.TextBox();
			this.txtSchedule = new System.Windows.Forms.TextBox();
			this.txtCapcity = new System.Windows.Forms.TextBox();
			this.txtDuration = new System.Windows.Forms.TextBox();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.btnMember = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.programIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.programNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.descriptionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.instructorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.scheduleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.capacityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.durationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.programTableBindingSource = new System.Windows.Forms.BindingSource(this.components);
			this.training_ProgramDataSet = new Gym_Management_System.Training_ProgramDataSet();
			this.program_TableTableAdapter = new Gym_Management_System.Training_ProgramDataSetTableAdapters.Program_TableTableAdapter();
			this.trainProgramDataSet2 = new Gym_Management_System.TrainProgramDataSet2();
			this.programTableBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
			this.program_TableTableAdapter1 = new Gym_Management_System.TrainProgramDataSet2TableAdapters.Program_TableTableAdapter();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.programTableBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.training_ProgramDataSet)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.trainProgramDataSet2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.programTableBindingSource1)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(2, 122);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(77, 13);
			this.label1.TabIndex = 0;
			this.label1.Text = "Program Name";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(2, 165);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(60, 13);
			this.label2.TabIndex = 1;
			this.label2.Text = "Description";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(2, 208);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(51, 13);
			this.label3.TabIndex = 2;
			this.label3.Text = "Instructor";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(2, 255);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(52, 13);
			this.label4.TabIndex = 3;
			this.label4.Text = "Schedule";
			this.label4.Click += new System.EventHandler(this.label4_Click);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(7, 307);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(42, 13);
			this.label5.TabIndex = 4;
			this.label5.Text = "Capcity";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(7, 359);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(47, 13);
			this.label6.TabIndex = 5;
			this.label6.Text = "Duration";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(5, 83);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(57, 13);
			this.label7.TabIndex = 6;
			this.label7.Text = "ProgramID";
			// 
			// btnRegister
			// 
			this.btnRegister.Location = new System.Drawing.Point(12, 415);
			this.btnRegister.Name = "btnRegister";
			this.btnRegister.Size = new System.Drawing.Size(173, 23);
			this.btnRegister.TabIndex = 7;
			this.btnRegister.Text = "Register";
			this.btnRegister.UseVisualStyleBackColor = true;
			this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
			// 
			// btnPrevious
			// 
			this.btnPrevious.Location = new System.Drawing.Point(378, 359);
			this.btnPrevious.Name = "btnPrevious";
			this.btnPrevious.Size = new System.Drawing.Size(75, 23);
			this.btnPrevious.TabIndex = 8;
			this.btnPrevious.Text = "Previous";
			this.btnPrevious.UseVisualStyleBackColor = true;
			this.btnPrevious.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(378, 415);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(75, 23);
			this.btnDelete.TabIndex = 9;
			this.btnDelete.Text = "Delete";
			this.btnDelete.UseVisualStyleBackColor = true;
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnExit
			// 
			this.btnExit.Location = new System.Drawing.Point(696, 384);
			this.btnExit.Name = "btnExit";
			this.btnExit.Size = new System.Drawing.Size(75, 23);
			this.btnExit.TabIndex = 10;
			this.btnExit.Text = "Close";
			this.btnExit.UseVisualStyleBackColor = true;
			// 
			// txtProgramId
			// 
			this.txtProgramId.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.programTableBindingSource, "Program ID", true));
			this.txtProgramId.Location = new System.Drawing.Point(85, 76);
			this.txtProgramId.Name = "txtProgramId";
			this.txtProgramId.Size = new System.Drawing.Size(100, 20);
			this.txtProgramId.TabIndex = 11;
			// 
			// txtName
			// 
			this.txtName.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.programTableBindingSource, "Program Name", true));
			this.txtName.Location = new System.Drawing.Point(85, 119);
			this.txtName.Name = "txtName";
			this.txtName.Size = new System.Drawing.Size(100, 20);
			this.txtName.TabIndex = 12;
			// 
			// txtDescription
			// 
			this.txtDescription.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.programTableBindingSource, "Description", true));
			this.txtDescription.Location = new System.Drawing.Point(85, 165);
			this.txtDescription.Name = "txtDescription";
			this.txtDescription.Size = new System.Drawing.Size(100, 20);
			this.txtDescription.TabIndex = 13;
			// 
			// txtInstructor
			// 
			this.txtInstructor.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.programTableBindingSource, "Instructor", true));
			this.txtInstructor.Location = new System.Drawing.Point(85, 205);
			this.txtInstructor.Name = "txtInstructor";
			this.txtInstructor.Size = new System.Drawing.Size(100, 20);
			this.txtInstructor.TabIndex = 14;
			// 
			// txtSchedule
			// 
			this.txtSchedule.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.programTableBindingSource, "Schedule", true));
			this.txtSchedule.Location = new System.Drawing.Point(85, 255);
			this.txtSchedule.Name = "txtSchedule";
			this.txtSchedule.Size = new System.Drawing.Size(100, 20);
			this.txtSchedule.TabIndex = 15;
			// 
			// txtCapcity
			// 
			this.txtCapcity.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.programTableBindingSource, "Capacity", true));
			this.txtCapcity.Location = new System.Drawing.Point(85, 300);
			this.txtCapcity.Name = "txtCapcity";
			this.txtCapcity.Size = new System.Drawing.Size(100, 20);
			this.txtCapcity.TabIndex = 16;
			// 
			// txtDuration
			// 
			this.txtDuration.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.programTableBindingSource, "Duration", true));
			this.txtDuration.Location = new System.Drawing.Point(85, 352);
			this.txtDuration.Name = "txtDuration";
			this.txtDuration.Size = new System.Drawing.Size(100, 20);
			this.txtDuration.TabIndex = 17;
			this.txtDuration.TextChanged += new System.EventHandler(this.txtDuration_TextChanged);
			// 
			// dataGridView1
			// 
			this.dataGridView1.AutoGenerateColumns = false;
			this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.programIDDataGridViewTextBoxColumn,
            this.programNameDataGridViewTextBoxColumn,
            this.descriptionDataGridViewTextBoxColumn,
            this.instructorDataGridViewTextBoxColumn,
            this.scheduleDataGridViewTextBoxColumn,
            this.capacityDataGridViewTextBoxColumn,
            this.durationDataGridViewTextBoxColumn});
			this.dataGridView1.DataSource = this.programTableBindingSource1;
			this.dataGridView1.Location = new System.Drawing.Point(206, 70);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.Size = new System.Drawing.Size(565, 273);
			this.dataGridView1.TabIndex = 18;
			this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
			// 
			// btnMember
			// 
			this.btnMember.Location = new System.Drawing.Point(572, 22);
			this.btnMember.Name = "btnMember";
			this.btnMember.Size = new System.Drawing.Size(199, 23);
			this.btnMember.TabIndex = 19;
			this.btnMember.Text = "Member Registration";
			this.btnMember.UseVisualStyleBackColor = true;
			this.btnMember.Click += new System.EventHandler(this.btnMember_Click);
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(553, 359);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 20;
			this.button1.Text = "Next";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(553, 415);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(75, 23);
			this.button2.TabIndex = 21;
			this.button2.Text = "Save";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(206, 359);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(75, 23);
			this.button3.TabIndex = 22;
			this.button3.Text = "First";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			// 
			// button4
			// 
			this.button4.Location = new System.Drawing.Point(206, 415);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(75, 23);
			this.button4.TabIndex = 23;
			this.button4.Text = "Update";
			this.button4.UseVisualStyleBackColor = true;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			// 
			// programIDDataGridViewTextBoxColumn
			// 
			this.programIDDataGridViewTextBoxColumn.DataPropertyName = "Program ID";
			this.programIDDataGridViewTextBoxColumn.HeaderText = "Program ID";
			this.programIDDataGridViewTextBoxColumn.Name = "programIDDataGridViewTextBoxColumn";
			this.programIDDataGridViewTextBoxColumn.Visible = false;
			// 
			// programNameDataGridViewTextBoxColumn
			// 
			this.programNameDataGridViewTextBoxColumn.DataPropertyName = "Program Name";
			this.programNameDataGridViewTextBoxColumn.HeaderText = "Program Name";
			this.programNameDataGridViewTextBoxColumn.Name = "programNameDataGridViewTextBoxColumn";
			// 
			// descriptionDataGridViewTextBoxColumn
			// 
			this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
			this.descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
			this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
			// 
			// instructorDataGridViewTextBoxColumn
			// 
			this.instructorDataGridViewTextBoxColumn.DataPropertyName = "Instructor";
			this.instructorDataGridViewTextBoxColumn.HeaderText = "Instructor";
			this.instructorDataGridViewTextBoxColumn.Name = "instructorDataGridViewTextBoxColumn";
			// 
			// scheduleDataGridViewTextBoxColumn
			// 
			this.scheduleDataGridViewTextBoxColumn.DataPropertyName = "Schedule";
			this.scheduleDataGridViewTextBoxColumn.HeaderText = "Schedule";
			this.scheduleDataGridViewTextBoxColumn.Name = "scheduleDataGridViewTextBoxColumn";
			// 
			// capacityDataGridViewTextBoxColumn
			// 
			this.capacityDataGridViewTextBoxColumn.DataPropertyName = "Capacity";
			this.capacityDataGridViewTextBoxColumn.HeaderText = "Capacity";
			this.capacityDataGridViewTextBoxColumn.Name = "capacityDataGridViewTextBoxColumn";
			// 
			// durationDataGridViewTextBoxColumn
			// 
			this.durationDataGridViewTextBoxColumn.DataPropertyName = "Duration";
			this.durationDataGridViewTextBoxColumn.HeaderText = "Duration";
			this.durationDataGridViewTextBoxColumn.Name = "durationDataGridViewTextBoxColumn";
			// 
			// programTableBindingSource
			// 
			this.programTableBindingSource.DataMember = "Program Table";
			this.programTableBindingSource.DataSource = this.training_ProgramDataSet;
			// 
			// training_ProgramDataSet
			// 
			this.training_ProgramDataSet.DataSetName = "Training_ProgramDataSet";
			this.training_ProgramDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// program_TableTableAdapter
			// 
			this.program_TableTableAdapter.ClearBeforeFill = true;
			// 
			// trainProgramDataSet2
			// 
			this.trainProgramDataSet2.DataSetName = "TrainProgramDataSet2";
			this.trainProgramDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
			// 
			// programTableBindingSource1
			// 
			this.programTableBindingSource1.DataMember = "Program Table";
			this.programTableBindingSource1.DataSource = this.trainProgramDataSet2;
			// 
			// program_TableTableAdapter1
			// 
			this.program_TableTableAdapter1.ClearBeforeFill = true;
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.button4);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.btnMember);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.txtDuration);
			this.Controls.Add(this.txtCapcity);
			this.Controls.Add(this.txtSchedule);
			this.Controls.Add(this.txtInstructor);
			this.Controls.Add(this.txtDescription);
			this.Controls.Add(this.txtName);
			this.Controls.Add(this.txtProgramId);
			this.Controls.Add(this.btnExit);
			this.Controls.Add(this.btnDelete);
			this.Controls.Add(this.btnPrevious);
			this.Controls.Add(this.btnRegister);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "Form1";
			this.Text = "Program Registration";
			this.Load += new System.EventHandler(this.Form1_Load);
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.programTableBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.training_ProgramDataSet)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.trainProgramDataSet2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.programTableBindingSource1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Button btnRegister;
		private System.Windows.Forms.Button btnPrevious;
		private System.Windows.Forms.Button btnDelete;
		private System.Windows.Forms.Button btnExit;
		private System.Windows.Forms.TextBox txtProgramId;
		private System.Windows.Forms.TextBox txtName;
		private System.Windows.Forms.TextBox txtDescription;
		private System.Windows.Forms.TextBox txtInstructor;
		private System.Windows.Forms.TextBox txtSchedule;
		private System.Windows.Forms.TextBox txtCapcity;
		private System.Windows.Forms.TextBox txtDuration;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.Button btnMember;
		private Training_ProgramDataSet training_ProgramDataSet;
		private System.Windows.Forms.BindingSource programTableBindingSource;
		private Training_ProgramDataSetTableAdapters.Program_TableTableAdapter program_TableTableAdapter;
		private System.Windows.Forms.DataGridViewTextBoxColumn programIDDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn programNameDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn instructorDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn scheduleDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn capacityDataGridViewTextBoxColumn;
		private System.Windows.Forms.DataGridViewTextBoxColumn durationDataGridViewTextBoxColumn;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button4;
		private TrainProgramDataSet2 trainProgramDataSet2;
		private System.Windows.Forms.BindingSource programTableBindingSource1;
		private TrainProgramDataSet2TableAdapters.Program_TableTableAdapter program_TableTableAdapter1;
	}
}

