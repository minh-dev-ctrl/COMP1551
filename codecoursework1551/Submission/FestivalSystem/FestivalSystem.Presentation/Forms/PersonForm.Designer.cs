#nullable disable
namespace FestivalSystem.Views
{
    partial class PersonForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblRole = new Label();
            cboRole = new ComboBox();
            lblName = new Label();
            txtName = new TextBox();
            lblTelephone = new Label();
            txtTelephone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            pnlPerformer = new Panel();
            lblFee = new Label();
            txtFee = new TextBox();
            lblGenres = new Label();
            txtGenres = new TextBox();
            lblGenresHint = new Label();
            pnlCrew = new Panel();
            lblHourlyRate = new Label();
            txtHourlyRate = new TextBox();
            lblEmploymentType = new Label();
            cboEmploymentType = new ComboBox();
            lblWeeklyHours = new Label();
            txtWeeklyHours = new TextBox();
            lblHoursHint = new Label();
            pnlVendor = new Panel();
            lblBusinessName = new Label();
            txtBusinessName = new TextBox();
            lblCategories = new Label();
            txtCategories = new TextBox();
            lblCategoriesHint = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            pnlPerformer.SuspendLayout();
            pnlCrew.SuspendLayout();
            pnlVendor.SuspendLayout();
            SuspendLayout();
            //
            // lblRole
            //
            lblRole.AutoSize = true;
            lblRole.Location = new Point(20, 23);
            lblRole.Name = "lblRole";
            lblRole.Text = "Role:";
            //
            // cboRole
            //
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Items.AddRange(new object[] { "Performer", "Crew", "Vendor" });
            cboRole.Location = new Point(140, 20);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(270, 23);
            cboRole.TabIndex = 0;
            cboRole.SelectedIndexChanged += cboRole_SelectedIndexChanged;
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 63);
            lblName.Name = "lblName";
            lblName.Text = "Name:";
            //
            // txtName
            //
            txtName.Location = new Point(140, 60);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.Size = new Size(270, 23);
            txtName.TabIndex = 1;
            //
            // lblTelephone
            //
            lblTelephone.AutoSize = true;
            lblTelephone.Location = new Point(20, 103);
            lblTelephone.Name = "lblTelephone";
            lblTelephone.Text = "Telephone:";
            //
            // txtTelephone
            //
            txtTelephone.Location = new Point(140, 100);
            txtTelephone.MaxLength = 20;
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(270, 23);
            txtTelephone.TabIndex = 2;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 143);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email:";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(140, 140);
            txtEmail.MaxLength = 150;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(270, 23);
            txtEmail.TabIndex = 3;
            //
            // pnlPerformer
            //
            pnlPerformer.Controls.Add(lblFee);
            pnlPerformer.Controls.Add(txtFee);
            pnlPerformer.Controls.Add(lblGenres);
            pnlPerformer.Controls.Add(txtGenres);
            pnlPerformer.Controls.Add(lblGenresHint);
            pnlPerformer.Location = new Point(20, 185);
            pnlPerformer.Name = "pnlPerformer";
            pnlPerformer.Size = new Size(400, 150);
            pnlPerformer.TabIndex = 4;
            //
            // lblFee
            //
            lblFee.AutoSize = true;
            lblFee.Location = new Point(0, 13);
            lblFee.Name = "lblFee";
            lblFee.Text = "Fee:";
            //
            // txtFee
            //
            txtFee.Location = new Point(120, 10);
            txtFee.Name = "txtFee";
            txtFee.Size = new Size(270, 23);
            txtFee.TabIndex = 0;
            //
            // lblGenres
            //
            lblGenres.AutoSize = true;
            lblGenres.Location = new Point(0, 53);
            lblGenres.Name = "lblGenres";
            lblGenres.Text = "Genres:";
            //
            // txtGenres
            //
            txtGenres.Location = new Point(120, 50);
            txtGenres.Name = "txtGenres";
            txtGenres.Size = new Size(270, 23);
            txtGenres.TabIndex = 1;
            //
            // lblGenresHint
            //
            lblGenresHint.ForeColor = SystemColors.GrayText;
            lblGenresHint.Location = new Point(120, 78);
            lblGenresHint.Name = "lblGenresHint";
            lblGenresHint.Size = new Size(270, 36);
            //
            // pnlCrew
            //
            pnlCrew.Controls.Add(lblHourlyRate);
            pnlCrew.Controls.Add(txtHourlyRate);
            pnlCrew.Controls.Add(lblEmploymentType);
            pnlCrew.Controls.Add(cboEmploymentType);
            pnlCrew.Controls.Add(lblWeeklyHours);
            pnlCrew.Controls.Add(txtWeeklyHours);
            pnlCrew.Controls.Add(lblHoursHint);
            pnlCrew.Location = new Point(20, 185);
            pnlCrew.Name = "pnlCrew";
            pnlCrew.Size = new Size(400, 150);
            pnlCrew.TabIndex = 5;
            pnlCrew.Visible = false;
            //
            // lblHourlyRate
            //
            lblHourlyRate.AutoSize = true;
            lblHourlyRate.Location = new Point(0, 13);
            lblHourlyRate.Name = "lblHourlyRate";
            lblHourlyRate.Text = "Hourly rate:";
            //
            // txtHourlyRate
            //
            txtHourlyRate.Location = new Point(120, 10);
            txtHourlyRate.Name = "txtHourlyRate";
            txtHourlyRate.Size = new Size(270, 23);
            txtHourlyRate.TabIndex = 0;
            //
            // lblEmploymentType
            //
            lblEmploymentType.AutoSize = true;
            lblEmploymentType.Location = new Point(0, 53);
            lblEmploymentType.Name = "lblEmploymentType";
            lblEmploymentType.Text = "Employment:";
            //
            // cboEmploymentType
            //
            cboEmploymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmploymentType.Items.AddRange(new object[] { "FullTime", "PartTime" });
            cboEmploymentType.Location = new Point(120, 50);
            cboEmploymentType.Name = "cboEmploymentType";
            cboEmploymentType.Size = new Size(270, 23);
            cboEmploymentType.TabIndex = 1;
            //
            // lblWeeklyHours
            //
            lblWeeklyHours.AutoSize = true;
            lblWeeklyHours.Location = new Point(0, 93);
            lblWeeklyHours.Name = "lblWeeklyHours";
            lblWeeklyHours.Text = "Weekly hours:";
            //
            // txtWeeklyHours
            //
            txtWeeklyHours.Location = new Point(120, 90);
            txtWeeklyHours.Name = "txtWeeklyHours";
            txtWeeklyHours.Size = new Size(270, 23);
            txtWeeklyHours.TabIndex = 2;
            //
            // lblHoursHint
            //
            lblHoursHint.ForeColor = SystemColors.GrayText;
            lblHoursHint.Location = new Point(120, 118);
            lblHoursHint.Name = "lblHoursHint";
            lblHoursHint.Size = new Size(270, 20);
            lblHoursHint.Text = "FullTime: 25-40 hours, PartTime: 1-24 hours";
            //
            // pnlVendor
            //
            pnlVendor.Controls.Add(lblBusinessName);
            pnlVendor.Controls.Add(txtBusinessName);
            pnlVendor.Controls.Add(lblCategories);
            pnlVendor.Controls.Add(txtCategories);
            pnlVendor.Controls.Add(lblCategoriesHint);
            pnlVendor.Location = new Point(20, 185);
            pnlVendor.Name = "pnlVendor";
            pnlVendor.Size = new Size(400, 150);
            pnlVendor.TabIndex = 6;
            pnlVendor.Visible = false;
            //
            // lblBusinessName
            //
            lblBusinessName.AutoSize = true;
            lblBusinessName.Location = new Point(0, 13);
            lblBusinessName.Name = "lblBusinessName";
            lblBusinessName.Text = "Business name:";
            //
            // txtBusinessName
            //
            txtBusinessName.Location = new Point(120, 10);
            txtBusinessName.MaxLength = 100;
            txtBusinessName.Name = "txtBusinessName";
            txtBusinessName.Size = new Size(270, 23);
            txtBusinessName.TabIndex = 0;
            //
            // lblCategories
            //
            lblCategories.AutoSize = true;
            lblCategories.Location = new Point(0, 53);
            lblCategories.Name = "lblCategories";
            lblCategories.Text = "Categories:";
            //
            // txtCategories
            //
            txtCategories.Location = new Point(120, 50);
            txtCategories.Name = "txtCategories";
            txtCategories.Size = new Size(270, 23);
            txtCategories.TabIndex = 1;
            //
            // lblCategoriesHint
            //
            lblCategoriesHint.ForeColor = SystemColors.GrayText;
            lblCategoriesHint.Location = new Point(120, 78);
            lblCategoriesHint.Name = "lblCategoriesHint";
            lblCategoriesHint.Size = new Size(270, 36);
            //
            // btnSave
            //
            btnSave.Location = new Point(230, 360);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 30);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(330, 360);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // AddPersonForm
            //
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(440, 410);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(pnlVendor);
            Controls.Add(pnlCrew);
            Controls.Add(pnlPerformer);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtTelephone);
            Controls.Add(lblTelephone);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(cboRole);
            Controls.Add(lblRole);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PersonForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add new person";
            pnlPerformer.ResumeLayout(false);
            pnlPerformer.PerformLayout();
            pnlCrew.ResumeLayout(false);
            pnlCrew.PerformLayout();
            pnlVendor.ResumeLayout(false);
            pnlVendor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRole;
        private ComboBox cboRole;
        private Label lblName;
        private TextBox txtName;
        private Label lblTelephone;
        private TextBox txtTelephone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Panel pnlPerformer;
        private Label lblFee;
        private TextBox txtFee;
        private Label lblGenres;
        private TextBox txtGenres;
        private Label lblGenresHint;
        private Panel pnlCrew;
        private Label lblHourlyRate;
        private TextBox txtHourlyRate;
        private Label lblEmploymentType;
        private ComboBox cboEmploymentType;
        private Label lblWeeklyHours;
        private TextBox txtWeeklyHours;
        private Label lblHoursHint;
        private Panel pnlVendor;
        private Label lblBusinessName;
        private TextBox txtBusinessName;
        private Label lblCategories;
        private TextBox txtCategories;
        private Label lblCategoriesHint;
        private Button btnSave;
        private Button btnCancel;
    }
}