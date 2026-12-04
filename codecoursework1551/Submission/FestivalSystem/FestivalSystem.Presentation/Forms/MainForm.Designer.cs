#nullable disable
namespace FestivalSystem.Views
{
    partial class MainForm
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
            btnRefresh = new Button();
            lblPersonId = new Label();
            txtPersonId = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            dgvPeople = new DataGridView();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPeople).BeginInit();
            SuspendLayout();
            //
            // lblRole
            //
            lblRole.AutoSize = true;
            lblRole.Location = new Point(15, 18);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(78, 15);
            lblRole.TabIndex = 0;
            lblRole.Text = "Filter by role:";
            //
            // cboRole
            //
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FormattingEnabled = true;
            cboRole.Items.AddRange(new object[] { "All", "Performer", "Crew", "Vendor" });
            cboRole.Location = new Point(110, 14);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(160, 23);
            cboRole.TabIndex = 1;
            cboRole.SelectedIndexChanged += cboRole_SelectedIndexChanged;
            //
            // btnRefresh
            //
            btnRefresh.Location = new Point(285, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 27);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            //
            // lblPersonId
            //
            lblPersonId.AutoSize = true;
            lblPersonId.Location = new Point(400, 18);
            lblPersonId.Name = "lblPersonId";
            lblPersonId.Size = new Size(58, 15);
            lblPersonId.TabIndex = 3;
            lblPersonId.Text = "PersonID:";
            //
            // txtPersonId
            //
            txtPersonId.Location = new Point(465, 14);
            txtPersonId.MaxLength = 9;
            txtPersonId.Name = "txtPersonId";
            txtPersonId.Size = new Size(75, 23);
            txtPersonId.TabIndex = 4;
            //
            // btnAdd
            //
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Location = new Point(695, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 27);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.Location = new Point(795, 12);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(90, 27);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Location = new Point(895, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 27);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // dgvPeople
            //
            dgvPeople.AllowUserToAddRows = false;
            dgvPeople.AllowUserToDeleteRows = false;
            dgvPeople.AllowUserToResizeRows = false;
            dgvPeople.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPeople.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeople.Location = new Point(15, 55);
            dgvPeople.MultiSelect = false;
            dgvPeople.Name = "dgvPeople";
            dgvPeople.ReadOnly = true;
            dgvPeople.RowHeadersVisible = false;
            dgvPeople.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPeople.Size = new Size(970, 455);
            dgvPeople.TabIndex = 8;
            dgvPeople.SelectionChanged += dgvPeople_SelectionChanged;
            //
            // lblStatus
            //
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(15, 523);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(38, 15);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Ready";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 555);
            Controls.Add(lblStatus);
            Controls.Add(dgvPeople);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(txtPersonId);
            Controls.Add(lblPersonId);
            Controls.Add(btnRefresh);
            Controls.Add(cboRole);
            Controls.Add(lblRole);
            MinimumSize = new Size(900, 400);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Music Festival Operations System";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPeople).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRole;
        private ComboBox cboRole;
        private Button btnRefresh;
        private Label lblPersonId;
        private TextBox txtPersonId;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private DataGridView dgvPeople;
        private Label lblStatus;
    }
}