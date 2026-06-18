using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace NorthwindApp_Group7
{
    public partial class Form1 : Form
    {
        // 連線字串
        private string connStr = @"Data Source=localhost\SQLEXPRESS01;Initial Catalog=Northwind;User ID=sa;Password=sa123;Encrypt=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            LoadTerritories();
            LoadEmployeeTerritories();
        }

        // ===================== EMPLOYEES =====================

        private void LoadEmployees()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    string sql = "SELECT EmployeeID, LastName, FirstName, Title, City, Country, HomePhone FROM Employees";
                    SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvEmployees.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("載入員工資料失敗：" + ex.Message);
            }
        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("姓氏和名字為必填！");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    string sql = @"INSERT INTO Employees (LastName, FirstName, Title, City, Country, HomePhone)
                                   VALUES (@LastName, @FirstName, @Title, @City, @Country, @HomePhone)";
                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@City", txtCity.Text);
                    cmd.Parameters.AddWithValue("@Country", txtCountry.Text);
                    cmd.Parameters.AddWithValue("@HomePhone", txtPhone.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("新增員工成功！");
                    LoadEmployees();
                    ClearEmployeeFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("新增失敗：" + ex.Message);
            }
        }

        private void btnUpdateEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("請先從清單選取一筆員工資料！");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    string sql = @"UPDATE Employees SET LastName=@LastName, FirstName=@FirstName,
                                   Title=@Title, City=@City, Country=@Country, HomePhone=@HomePhone
                                   WHERE EmployeeID=@EmployeeID";
                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@City", txtCity.Text);
                    cmd.Parameters.AddWithValue("@Country", txtCountry.Text);
                    cmd.Parameters.AddWithValue("@HomePhone", txtPhone.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("修改員工成功！");
                    LoadEmployees();
                    ClearEmployeeFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改失敗：" + ex.Message);
            }
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];
                txtEmployeeID.Text = row.Cells["EmployeeID"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtTitle.Text = row.Cells["Title"].Value?.ToString();
                txtCity.Text = row.Cells["City"].Value?.ToString();
                txtCountry.Text = row.Cells["Country"].Value?.ToString();
                txtPhone.Text = row.Cells["HomePhone"].Value?.ToString();
            }
        }

        private void ClearEmployeeFields()
        {
            txtEmployeeID.Text = "";
            txtLastName.Text = "";
            txtFirstName.Text = "";
            txtTitle.Text = "";
            txtCity.Text = "";
            txtCountry.Text = "";
            txtPhone.Text = "";
        }

        private void btnClearEmployee_Click(object sender, EventArgs e)
        {
            ClearEmployeeFields();
        }

        // ===================== TERRITORIES =====================

        private void LoadTerritories()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    string sql = "SELECT TerritoryID, TerritoryDescription, RegionID FROM Territories";
                    SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvTerritories.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("載入業務區資料失敗：" + ex.Message);
            }
        }

        private void btnAddTerritory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTerritoryID.Text) || string.IsNullOrWhiteSpace(txtTerritoryDesc.Text))
            {
                MessageBox.Show("業務區代碼和名稱為必填！");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    string sql = "INSERT INTO Territories (TerritoryID, TerritoryDescription, RegionID) VALUES (@TID, @TDesc, @RID)";
                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@TID", txtTerritoryID.Text);
                    cmd.Parameters.AddWithValue("@TDesc", txtTerritoryDesc.Text);
                    cmd.Parameters.AddWithValue("@RID", int.Parse(txtRegionID.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("新增業務區成功！");
                    LoadTerritories();
                    ClearTerritoryFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("新增失敗：" + ex.Message);
            }
        }

        private void btnUpdateTerritory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTerritoryID.Text))
            {
                MessageBox.Show("請先從清單選取一筆業務區資料！");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    string sql = "UPDATE Territories SET TerritoryDescription=@TDesc, RegionID=@RID WHERE TerritoryID=@TID";
                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@TID", txtTerritoryID.Text);
                    cmd.Parameters.AddWithValue("@TDesc", txtTerritoryDesc.Text);
                    cmd.Parameters.AddWithValue("@RID", int.Parse(txtRegionID.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("修改業務區成功！");
                    LoadTerritories();
                    ClearTerritoryFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改失敗：" + ex.Message);
            }
        }

        private void dgvTerritories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTerritories.Rows[e.RowIndex];
                txtTerritoryID.Text = row.Cells["TerritoryID"].Value.ToString();
                txtTerritoryDesc.Text = row.Cells["TerritoryDescription"].Value.ToString();
                txtRegionID.Text = row.Cells["RegionID"].Value.ToString();
            }
        }

        private void ClearTerritoryFields()
        {
            txtTerritoryID.Text = "";
            txtTerritoryDesc.Text = "";
            txtRegionID.Text = "";
        }

        private void btnClearTerritory_Click(object sender, EventArgs e)
        {
            ClearTerritoryFields();
        }

        // ===================== EMPLOYEE TERRITORIES =====================

        private void LoadEmployeeTerritories()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    string sql = @"SELECT et.EmployeeID, e.LastName + ' ' + e.FirstName AS EmployeeName,
                                   et.TerritoryID, t.TerritoryDescription
                                   FROM EmployeeTerritories et
                                   JOIN Employees e ON et.EmployeeID = e.EmployeeID
                                   JOIN Territories t ON et.TerritoryID = t.TerritoryID";
                    SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvEmpTerritories.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("載入員工業務區資料失敗：" + ex.Message);
            }
        }

        private void btnAddEmpTerritory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtETEmployeeID.Text) || string.IsNullOrWhiteSpace(txtETTerritoryID.Text))
            {
                MessageBox.Show("員工編號和業務區代碼為必填！");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    string sql = "INSERT INTO EmployeeTerritories (EmployeeID, TerritoryID) VALUES (@EID, @TID)";
                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@EID", int.Parse(txtETEmployeeID.Text));
                    cmd.Parameters.AddWithValue("@TID", txtETTerritoryID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("新增員工業務區成功！");
                    LoadEmployeeTerritories();
                    ClearEmpTerritoryFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("新增失敗：" + ex.Message);
            }
        }

        private void btnUpdateEmpTerritory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtETEmployeeID.Text) || string.IsNullOrWhiteSpace(txtETOldTerritoryID.Text))
            {
                MessageBox.Show("請先從清單選取一筆資料！");
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection(connStr))
                {
                    cn.Open();
                    string sql = @"UPDATE EmployeeTerritories SET TerritoryID=@NewTID
                                   WHERE EmployeeID=@EID AND TerritoryID=@OldTID";
                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@EID", int.Parse(txtETEmployeeID.Text));
                    cmd.Parameters.AddWithValue("@OldTID", txtETOldTerritoryID.Text);
                    cmd.Parameters.AddWithValue("@NewTID", txtETTerritoryID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("修改員工業務區成功！");
                    LoadEmployeeTerritories();
                    ClearEmpTerritoryFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改失敗：" + ex.Message);
            }
        }

        private void dgvEmpTerritories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmpTerritories.Rows[e.RowIndex];
                txtETEmployeeID.Text = row.Cells["EmployeeID"].Value.ToString();
                txtETTerritoryID.Text = row.Cells["TerritoryID"].Value.ToString();
                txtETOldTerritoryID.Text = row.Cells["TerritoryID"].Value.ToString();
            }
        }

        private void ClearEmpTerritoryFields()
        {
            txtETEmployeeID.Text = "";
            txtETTerritoryID.Text = "";
            txtETOldTerritoryID.Text = "";
        }

        private void btnClearEmpTerritory_Click(object sender, EventArgs e)
        {
            ClearEmpTerritoryFields();
        }
    }
}
