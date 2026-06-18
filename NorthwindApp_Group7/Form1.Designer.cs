namespace NorthwindApp_Group7
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabEmployees = new System.Windows.Forms.TabPage();
            this.tabTerritories = new System.Windows.Forms.TabPage();
            this.tabEmpTerritories = new System.Windows.Forms.TabPage();

            // ===== Tab1: Employees =====
            this.dgvEmployees = new System.Windows.Forms.DataGridView();
            this.lblEmployeeID = new System.Windows.Forms.Label();
            this.txtEmployeeID = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblCountry = new System.Windows.Forms.Label();
            this.txtCountry = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.btnAddEmployee = new System.Windows.Forms.Button();
            this.btnUpdateEmployee = new System.Windows.Forms.Button();
            this.btnClearEmployee = new System.Windows.Forms.Button();

            // ===== Tab2: Territories =====
            this.dgvTerritories = new System.Windows.Forms.DataGridView();
            this.lblTerritoryID = new System.Windows.Forms.Label();
            this.txtTerritoryID = new System.Windows.Forms.TextBox();
            this.lblTerritoryDesc = new System.Windows.Forms.Label();
            this.txtTerritoryDesc = new System.Windows.Forms.TextBox();
            this.lblRegionID = new System.Windows.Forms.Label();
            this.txtRegionID = new System.Windows.Forms.TextBox();
            this.btnAddTerritory = new System.Windows.Forms.Button();
            this.btnUpdateTerritory = new System.Windows.Forms.Button();
            this.btnClearTerritory = new System.Windows.Forms.Button();

            // ===== Tab3: EmployeeTerritories =====
            this.dgvEmpTerritories = new System.Windows.Forms.DataGridView();
            this.lblETEmployeeID = new System.Windows.Forms.Label();
            this.txtETEmployeeID = new System.Windows.Forms.TextBox();
            this.lblETTerritoryID = new System.Windows.Forms.Label();
            this.txtETTerritoryID = new System.Windows.Forms.TextBox();
            this.lblETOldTerritoryID = new System.Windows.Forms.Label();
            this.txtETOldTerritoryID = new System.Windows.Forms.TextBox();
            this.btnAddEmpTerritory = new System.Windows.Forms.Button();
            this.btnUpdateEmpTerritory = new System.Windows.Forms.Button();
            this.btnClearEmpTerritory = new System.Windows.Forms.Button();

            this.tabControl1.SuspendLayout();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabEmployees);
            this.tabControl1.Controls.Add(this.tabTerritories);
            this.tabControl1.Controls.Add(this.tabEmpTerritories);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Size = new System.Drawing.Size(1100, 650);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndex = 0;

            // ===== tabEmployees =====
            this.tabEmployees.Text = "員工管理";
            this.tabEmployees.Size = new System.Drawing.Size(1090, 615);

            this.dgvEmployees.Location = new System.Drawing.Point(10, 10);
            this.dgvEmployees.Size = new System.Drawing.Size(1060, 280);
            this.dgvEmployees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployees.ReadOnly = true;
            this.dgvEmployees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployees.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmployees_CellClick);

            // Row 1
            this.lblEmployeeID.Text = "員工編號(自動)"; this.lblEmployeeID.Location = new System.Drawing.Point(10, 305); this.lblEmployeeID.Size = new System.Drawing.Size(90, 23);
            this.txtEmployeeID.Location = new System.Drawing.Point(105, 302); this.txtEmployeeID.Size = new System.Drawing.Size(80, 23); this.txtEmployeeID.ReadOnly = true; this.txtEmployeeID.BackColor = System.Drawing.Color.LightGray;
            this.lblLastName.Text = "姓氏*"; this.lblLastName.Location = new System.Drawing.Point(200, 305); this.lblLastName.Size = new System.Drawing.Size(50, 23);
            this.txtLastName.Location = new System.Drawing.Point(255, 302); this.txtLastName.Size = new System.Drawing.Size(120, 23);
            this.lblFirstName.Text = "名字*"; this.lblFirstName.Location = new System.Drawing.Point(390, 305); this.lblFirstName.Size = new System.Drawing.Size(50, 23);
            this.txtFirstName.Location = new System.Drawing.Point(445, 302); this.txtFirstName.Size = new System.Drawing.Size(120, 23);
            this.lblTitle.Text = "職稱"; this.lblTitle.Location = new System.Drawing.Point(580, 305); this.lblTitle.Size = new System.Drawing.Size(50, 23);
            this.txtTitle.Location = new System.Drawing.Point(635, 302); this.txtTitle.Size = new System.Drawing.Size(150, 23);

            // Row 2
            this.lblCity.Text = "城市"; this.lblCity.Location = new System.Drawing.Point(10, 340); this.lblCity.Size = new System.Drawing.Size(50, 23);
            this.txtCity.Location = new System.Drawing.Point(65, 337); this.txtCity.Size = new System.Drawing.Size(120, 23);
            this.lblCountry.Text = "國家"; this.lblCountry.Location = new System.Drawing.Point(200, 340); this.lblCountry.Size = new System.Drawing.Size(50, 23);
            this.txtCountry.Location = new System.Drawing.Point(255, 337); this.txtCountry.Size = new System.Drawing.Size(120, 23);
            this.lblPhone.Text = "電話"; this.lblPhone.Location = new System.Drawing.Point(390, 340); this.lblPhone.Size = new System.Drawing.Size(50, 23);
            this.txtPhone.Location = new System.Drawing.Point(445, 337); this.txtPhone.Size = new System.Drawing.Size(150, 23);

            // Buttons
            this.btnAddEmployee.Text = "新增"; this.btnAddEmployee.Location = new System.Drawing.Point(10, 380); this.btnAddEmployee.Size = new System.Drawing.Size(100, 35); this.btnAddEmployee.BackColor = System.Drawing.Color.LightGreen; this.btnAddEmployee.Click += new System.EventHandler(this.btnAddEmployee_Click);
            this.btnUpdateEmployee.Text = "修改"; this.btnUpdateEmployee.Location = new System.Drawing.Point(120, 380); this.btnUpdateEmployee.Size = new System.Drawing.Size(100, 35); this.btnUpdateEmployee.BackColor = System.Drawing.Color.LightBlue; this.btnUpdateEmployee.Click += new System.EventHandler(this.btnUpdateEmployee_Click);
            this.btnClearEmployee.Text = "清除"; this.btnClearEmployee.Location = new System.Drawing.Point(230, 380); this.btnClearEmployee.Size = new System.Drawing.Size(100, 35); this.btnClearEmployee.Click += new System.EventHandler(this.btnClearEmployee_Click);

            this.tabEmployees.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.dgvEmployees,
                this.lblEmployeeID, this.txtEmployeeID,
                this.lblLastName, this.txtLastName,
                this.lblFirstName, this.txtFirstName,
                this.lblTitle, this.txtTitle,
                this.lblCity, this.txtCity,
                this.lblCountry, this.txtCountry,
                this.lblPhone, this.txtPhone,
                this.btnAddEmployee, this.btnUpdateEmployee, this.btnClearEmployee
            });

            // ===== tabTerritories =====
            this.tabTerritories.Text = "業務區管理";
            this.tabTerritories.Size = new System.Drawing.Size(1090, 615);

            this.dgvTerritories.Location = new System.Drawing.Point(10, 10);
            this.dgvTerritories.Size = new System.Drawing.Size(1060, 280);
            this.dgvTerritories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTerritories.ReadOnly = true;
            this.dgvTerritories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTerritories.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTerritories_CellClick);

            this.lblTerritoryID.Text = "業務區代碼*"; this.lblTerritoryID.Location = new System.Drawing.Point(10, 305); this.lblTerritoryID.Size = new System.Drawing.Size(80, 23);
            this.txtTerritoryID.Location = new System.Drawing.Point(95, 302); this.txtTerritoryID.Size = new System.Drawing.Size(120, 23);
            this.lblTerritoryDesc.Text = "業務區名稱*"; this.lblTerritoryDesc.Location = new System.Drawing.Point(230, 305); this.lblTerritoryDesc.Size = new System.Drawing.Size(80, 23);
            this.txtTerritoryDesc.Location = new System.Drawing.Point(315, 302); this.txtTerritoryDesc.Size = new System.Drawing.Size(200, 23);
            this.lblRegionID.Text = "區域編號*"; this.lblRegionID.Location = new System.Drawing.Point(530, 305); this.lblRegionID.Size = new System.Drawing.Size(70, 23);
            this.txtRegionID.Location = new System.Drawing.Point(605, 302); this.txtRegionID.Size = new System.Drawing.Size(80, 23);

            this.btnAddTerritory.Text = "新增"; this.btnAddTerritory.Location = new System.Drawing.Point(10, 345); this.btnAddTerritory.Size = new System.Drawing.Size(100, 35); this.btnAddTerritory.BackColor = System.Drawing.Color.LightGreen; this.btnAddTerritory.Click += new System.EventHandler(this.btnAddTerritory_Click);
            this.btnUpdateTerritory.Text = "修改"; this.btnUpdateTerritory.Location = new System.Drawing.Point(120, 345); this.btnUpdateTerritory.Size = new System.Drawing.Size(100, 35); this.btnUpdateTerritory.BackColor = System.Drawing.Color.LightBlue; this.btnUpdateTerritory.Click += new System.EventHandler(this.btnUpdateTerritory_Click);
            this.btnClearTerritory.Text = "清除"; this.btnClearTerritory.Location = new System.Drawing.Point(230, 345); this.btnClearTerritory.Size = new System.Drawing.Size(100, 35); this.btnClearTerritory.Click += new System.EventHandler(this.btnClearTerritory_Click);

            this.tabTerritories.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.dgvTerritories,
                this.lblTerritoryID, this.txtTerritoryID,
                this.lblTerritoryDesc, this.txtTerritoryDesc,
                this.lblRegionID, this.txtRegionID,
                this.btnAddTerritory, this.btnUpdateTerritory, this.btnClearTerritory
            });

            // ===== tabEmpTerritories =====
            this.tabEmpTerritories.Text = "員工業務區";
            this.tabEmpTerritories.Size = new System.Drawing.Size(1090, 615);

            this.dgvEmpTerritories.Location = new System.Drawing.Point(10, 10);
            this.dgvEmpTerritories.Size = new System.Drawing.Size(1060, 280);
            this.dgvEmpTerritories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmpTerritories.ReadOnly = true;
            this.dgvEmpTerritories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmpTerritories.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmpTerritories_CellClick);

            this.lblETEmployeeID.Text = "員工編號*"; this.lblETEmployeeID.Location = new System.Drawing.Point(10, 305); this.lblETEmployeeID.Size = new System.Drawing.Size(70, 23);
            this.txtETEmployeeID.Location = new System.Drawing.Point(85, 302); this.txtETEmployeeID.Size = new System.Drawing.Size(80, 23);
            this.lblETTerritoryID.Text = "業務區代碼*"; this.lblETTerritoryID.Location = new System.Drawing.Point(180, 305); this.lblETTerritoryID.Size = new System.Drawing.Size(80, 23);
            this.txtETTerritoryID.Location = new System.Drawing.Point(265, 302); this.txtETTerritoryID.Size = new System.Drawing.Size(120, 23);
            this.lblETOldTerritoryID.Text = "原業務區代碼"; this.lblETOldTerritoryID.Location = new System.Drawing.Point(400, 305); this.lblETOldTerritoryID.Size = new System.Drawing.Size(90, 23);
            this.txtETOldTerritoryID.Location = new System.Drawing.Point(495, 302); this.txtETOldTerritoryID.Size = new System.Drawing.Size(120, 23); this.txtETOldTerritoryID.ReadOnly = true; this.txtETOldTerritoryID.BackColor = System.Drawing.Color.LightGray;

            this.btnAddEmpTerritory.Text = "新增"; this.btnAddEmpTerritory.Location = new System.Drawing.Point(10, 345); this.btnAddEmpTerritory.Size = new System.Drawing.Size(100, 35); this.btnAddEmpTerritory.BackColor = System.Drawing.Color.LightGreen; this.btnAddEmpTerritory.Click += new System.EventHandler(this.btnAddEmpTerritory_Click);
            this.btnUpdateEmpTerritory.Text = "修改"; this.btnUpdateEmpTerritory.Location = new System.Drawing.Point(120, 345); this.btnUpdateEmpTerritory.Size = new System.Drawing.Size(100, 35); this.btnUpdateEmpTerritory.BackColor = System.Drawing.Color.LightBlue; this.btnUpdateEmpTerritory.Click += new System.EventHandler(this.btnUpdateEmpTerritory_Click);
            this.btnClearEmpTerritory.Text = "清除"; this.btnClearEmpTerritory.Location = new System.Drawing.Point(230, 345); this.btnClearEmpTerritory.Size = new System.Drawing.Size(100, 35); this.btnClearEmpTerritory.Click += new System.EventHandler(this.btnClearEmpTerritory_Click);

            this.tabEmpTerritories.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.dgvEmpTerritories,
                this.lblETEmployeeID, this.txtETEmployeeID,
                this.lblETTerritoryID, this.txtETTerritoryID,
                this.lblETOldTerritoryID, this.txtETOldTerritoryID,
                this.btnAddEmpTerritory, this.btnUpdateEmpTerritory, this.btnClearEmpTerritory
            });

            // ===== Form1 =====
            this.tabControl1.ResumeLayout(false);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.tabControl1);
            this.Text = "Northwind 員工管理系統 - 第7組";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
        }

        // TabControl
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabEmployees;
        private System.Windows.Forms.TabPage tabTerritories;
        private System.Windows.Forms.TabPage tabEmpTerritories;

        // Tab1 - Employees
        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.Label lblEmployeeID, lblLastName, lblFirstName, lblTitle, lblCity, lblCountry, lblPhone;
        private System.Windows.Forms.TextBox txtEmployeeID, txtLastName, txtFirstName, txtTitle, txtCity, txtCountry, txtPhone;
        private System.Windows.Forms.Button btnAddEmployee, btnUpdateEmployee, btnClearEmployee;

        // Tab2 - Territories
        private System.Windows.Forms.DataGridView dgvTerritories;
        private System.Windows.Forms.Label lblTerritoryID, lblTerritoryDesc, lblRegionID;
        private System.Windows.Forms.TextBox txtTerritoryID, txtTerritoryDesc, txtRegionID;
        private System.Windows.Forms.Button btnAddTerritory, btnUpdateTerritory, btnClearTerritory;

        // Tab3 - EmployeeTerritories
        private System.Windows.Forms.DataGridView dgvEmpTerritories;
        private System.Windows.Forms.Label lblETEmployeeID, lblETTerritoryID, lblETOldTerritoryID;
        private System.Windows.Forms.TextBox txtETEmployeeID, txtETTerritoryID, txtETOldTerritoryID;
        private System.Windows.Forms.Button btnAddEmpTerritory, btnUpdateEmpTerritory, btnClearEmpTerritory;
    }
}
