namespace StoreWinFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvCustomers;

        private System.Windows.Forms.GroupBox grpCustomer;
        private System.Windows.Forms.GroupBox grpActions;

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhone;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.ComboBox cbDatabase;
        private System.Windows.Forms.Label lblDatabase;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvCustomers = new System.Windows.Forms.DataGridView();

            this.grpCustomer = new System.Windows.Forms.GroupBox();
            this.grpActions = new System.Windows.Forms.GroupBox();

            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();

            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();

            this.btnLoad = new System.Windows.Forms.Button();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            this.cbDatabase = new System.Windows.Forms.ComboBox();
            this.lblDatabase = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.grpCustomer.SuspendLayout();
            this.grpActions.SuspendLayout();
            this.SuspendLayout();

            // DATABASE
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(20, 20);
            this.lblDatabase.Text = "Database";

            this.cbDatabase.Location = new System.Drawing.Point(100, 18);
            this.cbDatabase.Size = new System.Drawing.Size(180, 23);
            this.cbDatabase.DropDownStyle = ComboBoxStyle.DropDownList;

            // GROUP CUSTOMER
            this.grpCustomer.Text = "Customer Information";
            this.grpCustomer.Location = new System.Drawing.Point(20, 60);
            this.grpCustomer.Size = new System.Drawing.Size(360, 140);

            // Name
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(20, 30);
            this.lblName.Text = "Name";

            this.txtName.Location = new System.Drawing.Point(100, 27);
            this.txtName.Size = new System.Drawing.Size(220, 23);

            // Email
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 65);
            this.lblEmail.Text = "Email";

            this.txtEmail.Location = new System.Drawing.Point(100, 62);
            this.txtEmail.Size = new System.Drawing.Size(220, 23);

            // Phone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(20, 100);
            this.lblPhone.Text = "Phone";

            this.txtPhone.Location = new System.Drawing.Point(100, 97);
            this.txtPhone.Size = new System.Drawing.Size(220, 23);

            this.grpCustomer.Controls.Add(this.lblName);
            this.grpCustomer.Controls.Add(this.txtName);
            this.grpCustomer.Controls.Add(this.lblEmail);
            this.grpCustomer.Controls.Add(this.txtEmail);
            this.grpCustomer.Controls.Add(this.lblPhone);
            this.grpCustomer.Controls.Add(this.txtPhone);

            // GROUP ACTIONS
            this.grpActions.Text = "Actions";
            this.grpActions.Location = new System.Drawing.Point(400, 60);
            this.grpActions.Size = new System.Drawing.Size(420, 140);

            // Buttons
            this.btnLoad.Text = "Load";
            this.btnLoad.Size = new System.Drawing.Size(90, 35);
            this.btnLoad.Location = new System.Drawing.Point(20, 40);
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            this.btnInsert.Text = "Insert";
            this.btnInsert.Size = new System.Drawing.Size(90, 35);
            this.btnInsert.Location = new System.Drawing.Point(120, 40);
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);

            this.btnUpdate.Text = "Update";
            this.btnUpdate.Size = new System.Drawing.Size(90, 35);
            this.btnUpdate.Location = new System.Drawing.Point(220, 40);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Text = "Delete";
            this.btnDelete.Size = new System.Drawing.Size(90, 35);
            this.btnDelete.Location = new System.Drawing.Point(320, 40);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.grpActions.Controls.Add(this.btnLoad);
            this.grpActions.Controls.Add(this.btnInsert);
            this.grpActions.Controls.Add(this.btnUpdate);
            this.grpActions.Controls.Add(this.btnDelete);

            // DATAGRIDVIEW
            this.dgvCustomers.Location = new System.Drawing.Point(20, 220);
            this.dgvCustomers.Size = new System.Drawing.Size(800, 260);
            this.dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.MultiSelect = false;
            this.dgvCustomers.CellClick += new DataGridViewCellEventHandler(this.dgvCustomers_CellClick);

            // FORM
            this.ClientSize = new System.Drawing.Size(850, 500);
            this.Controls.Add(this.lblDatabase);
            this.Controls.Add(this.cbDatabase);

            this.Controls.Add(this.grpCustomer);
            this.Controls.Add(this.grpActions);

            this.Controls.Add(this.dgvCustomers);

            this.Text = "Customer Management System";

            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.grpCustomer.ResumeLayout(false);
            this.grpCustomer.PerformLayout();
            this.grpActions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}