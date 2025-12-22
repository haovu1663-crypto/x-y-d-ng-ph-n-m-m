using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace DangKiTaiKhoan
{
    public partial class QuanlyNhanVien : UserControl
    {
        
        private string connectionString = @"Data Source=chip1810\SQLEXPRESS;Initial Catalog=QuanlyBanSach;Integrated Security=True;Trust Server Certificate=True";
        private List<NhanVien> employeeList = new List<NhanVien>();
        private bool isEditMode = false;
        private string currentEditId = "";

        public QuanlyNhanVien()
        {
            InitializeComponent();
            this.Loaded += QuanlyNhanVien_Loaded;
        }

        private void QuanlyNhanVien_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
            ClearForm();
        }

      
        private void LoadData()
        {
            try
            {
                ShowLoading(true);
                employeeList.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                        [MaNhanVien],
                                        [TenNhanVien],
                                        [SDT],
                                        [DiaChi],
                                        [TenDangNhap],
                                        [MatKhau],
                                        [ChucVu]
                                    FROM [dbo].[NhanVien]
                                    WHERE Chucvu = 'Nhân viên'
                                    ORDER BY [MaNhanVien]
                                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employeeList.Add(new NhanVien
                            {
                                MaNhanVien = reader["MaNhanVien"].ToString(),
                                TenNhanVien = reader["TenNhanVien"].ToString(),
                                SDT = reader["SDT"].ToString(),
                                DiaChi = reader["DiaChi"].ToString(),
                                TenDangNhap = reader["TenDangNhap"].ToString(),
                                MatKhau = reader["MatKhau"].ToString(),
                                ChucVu = reader["ChucVu"].ToString()
                            });
                        }
                    }
                }

                dataGrid.ItemsSource = null;
                dataGrid.ItemsSource = employeeList;
                txtTotalRecords.Text = $"Tổng: {employeeList.Count} nhân viên";
                ShowLoading(false);
            }
            catch (Exception ex)
            {
                ShowLoading(false);
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}\n\nVui lòng kiểm tra:\n- Connection string\n- Database tồn tại\n- Bảng NhanVien có dữ liệu",
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

       
        private void ShowLoading(bool show)
        {
            loadingPanel.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ClearForm()
        {
            isEditMode = false;
            currentEditId = "";

            txtMaNhanVien.Clear();
            txtTenNhanVien.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboChucVu.SelectedIndex = 0;

            
            txtTenNhanVien.IsEnabled = true;
            txtSDT.IsEnabled = true;
            txtDiaChi.IsEnabled = true;
            txtTenDangNhap.IsEnabled = true;
            txtMatKhau.IsEnabled = true;
            cboChucVu.IsEnabled = true;

            
            txtTenNhanVien.Focus();
        }

        
        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedEmployee = dataGrid.SelectedItem as NhanVien;
            if (selectedEmployee != null && !isEditMode)
            {
                
                txtMaNhanVien.Text = selectedEmployee.MaNhanVien;
                txtTenNhanVien.Text = selectedEmployee.TenNhanVien;
                txtSDT.Text = selectedEmployee.SDT;
                txtDiaChi.Text = selectedEmployee.DiaChi;
                txtTenDangNhap.Text = selectedEmployee.TenDangNhap;
                txtMatKhau.Password = selectedEmployee.MatKhau;

                
                foreach (ComboBoxItem item in cboChucVu.Items)
                {
                    if (item.Content.ToString() == selectedEmployee.ChucVu)
                    {
                        cboChucVu.SelectedItem = item;
                        break;
                    }
                }

                
                txtTenNhanVien.IsEnabled = false;
                txtSDT.IsEnabled = false;
                txtDiaChi.IsEnabled = false;
                txtTenDangNhap.IsEnabled = false;
                txtMatKhau.IsEnabled = false;
                cboChucVu.IsEnabled = false;
            }
        }

        
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedEmployee = dataGrid.SelectedItem as NhanVien;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để sửa!",
                    "Cảnh báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            
            isEditMode = true;
            currentEditId = selectedEmployee.MaNhanVien;

            
            txtMaNhanVien.Text = selectedEmployee.MaNhanVien;
            txtTenNhanVien.Text = selectedEmployee.TenNhanVien;
            txtSDT.Text = selectedEmployee.SDT;
            txtDiaChi.Text = selectedEmployee.DiaChi;
            txtTenDangNhap.Text = selectedEmployee.TenDangNhap;
            txtMatKhau.Password = selectedEmployee.MatKhau;

            foreach (ComboBoxItem item in cboChucVu.Items)
            {
                if (item.Content.ToString() == selectedEmployee.ChucVu)
                {
                    cboChucVu.SelectedItem = item;
                    break;
                }
            }

            txtTenNhanVien.IsEnabled = true;
            txtSDT.IsEnabled = true;
            txtDiaChi.IsEnabled = true;
            txtTenDangNhap.IsEnabled = true;
            txtMatKhau.IsEnabled = true;
            cboChucVu.IsEnabled = true;

            txtTenNhanVien.Focus();

            MessageBox.Show("Đã bật chế độ sửa! Vui lòng chỉnh sửa thông tin và nhấn nút Lưu.",
                "Thông báo",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        
        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtTenNhanVien.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên!",
                    "Cảnh báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtTenNhanVien.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!",
                    "Cảnh báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtSDT.Focus();
                return false;
            }

            if (txtSDT.Text.Length < 10)
            {
                MessageBox.Show("Số điện thoại phải có ít nhất 10 số!",
                    "Cảnh báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtSDT.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!",
                    "Cảnh báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtTenDangNhap.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMatKhau.Password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!",
                    "Cảnh báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                txtMatKhau.Focus();
                return false;
            }

            if (cboChucVu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn chức vụ!",
                    "Cảnh báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                cboChucVu.Focus();
                return false;
            }

            return true;
        }

       
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateData())
                return;

            try
            {
                ShowLoading(true);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query;

                    if (isEditMode)
                    {
                        query = @"UPDATE [dbo].[NhanVien] 
                                 SET [TenNhanVien] = @TenNhanVien,
                                     [SDT] = @SDT,
                                     [DiaChi] = @DiaChi,
                                     [TenDangNhap] = @TenDangNhap,
                                     [MatKhau] = @MatKhau,
                                     [ChucVu] = @ChucVu
                                 WHERE [MaNhanVien] = @MaNhanVien";
                    }
                    else
                    {
                        query = @"INSERT INTO [dbo].[NhanVien] 
                                 ([TenNhanVien], [SDT], [DiaChi], 
                                  [TenDangNhap], [MatKhau], [ChucVu])
                                 VALUES 
                                 (@TenNhanVien, @SDT, @DiaChi, 
                                  @TenDangNhap, @MatKhau, @ChucVu)";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (isEditMode)
                        {
                            cmd.Parameters.AddWithValue("@MaNhanVien", currentEditId);
                        }

                        cmd.Parameters.AddWithValue("@TenNhanVien", txtTenNhanVien.Text.Trim());
                        cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                        cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text?.Trim() ?? "");
                        cmd.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text.Trim());
                        cmd.Parameters.AddWithValue("@MatKhau", txtMatKhau.Password.Trim());
                        cmd.Parameters.AddWithValue("@ChucVu",
                            ((ComboBoxItem)cboChucVu.SelectedItem).Content.ToString());

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowLoading(false);
                            string message = isEditMode ? "Cập nhật nhân viên thành công!" : "Thêm nhân viên thành công!";
                            MessageBox.Show(message,
                                "Thông báo",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                            LoadData();
                            ClearForm();
                            dataGrid.SelectedItem = null;
                        }
                        else
                        {
                            ShowLoading(false);
                            MessageBox.Show("Không thể lưu dữ liệu!",
                                "Lỗi",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                ShowLoading(false);
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!",
                        "Lỗi",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show($"Lỗi SQL: {sqlEx.Message}",
                        "Lỗi",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                ShowLoading(false);
                MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}",
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedEmployee = dataGrid.SelectedItem as NhanVien;
            if (selectedEmployee == null)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để xóa!",
                    "Cảnh báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa nhân viên:\n\n{selectedEmployee.TenNhanVien} ({selectedEmployee.MaNhanVien})?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    ShowLoading(true);

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM [dbo].[NhanVien] WHERE MaNhanVien = @MaNhanVien";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@MaNhanVien", selectedEmployee.MaNhanVien);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                ShowLoading(false);
                                MessageBox.Show("Xóa nhân viên thành công!",
                                    "Thông báo",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);

                                LoadData();
                                ClearForm();
                                dataGrid.SelectedItem = null;
                            }
                            else
                            {
                                ShowLoading(false);
                                MessageBox.Show("Không tìm thấy nhân viên để xóa!",
                                    "Cảnh báo",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning);
                            }
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    ShowLoading(false);
                    if (sqlEx.Number == 547)
                    {
                        MessageBox.Show("Không thể xóa nhân viên này vì có dữ liệu liên quan trong hệ thống!",
                            "Lỗi",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                    else
                    {
                        MessageBox.Show($"Lỗi SQL: {sqlEx.Message}",
                            "Lỗi",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    ShowLoading(false);
                    MessageBox.Show($"Lỗi khi xóa nhân viên: {ex.Message}",
                        "Lỗi",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            LoadData();
            ClearForm();
            dataGrid.SelectedItem = null;
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (employeeList == null || employeeList.Count == 0) return;

            string searchText = txtSearch.Text?.Trim().ToLower() ?? "";

            if (string.IsNullOrEmpty(searchText))
            {
                dataGrid.ItemsSource = null;
                dataGrid.ItemsSource = employeeList;
                txtTotalRecords.Text = $"Tổng: {employeeList.Count} nhân viên";
            }
            else
            {
                var filtered = employeeList.Where(emp =>
                    emp.TenNhanVien.ToLower().Contains(searchText) ||
                    emp.MaNhanVien.ToLower().Contains(searchText) ||
                    emp.SDT.Contains(searchText) ||
                    (emp.DiaChi != null && emp.DiaChi.ToLower().Contains(searchText)) ||
                    emp.TenDangNhap.ToLower().Contains(searchText) ||
                    emp.ChucVu.ToLower().Contains(searchText)
                ).ToList();

                dataGrid.ItemsSource = null;
                dataGrid.ItemsSource = filtered;
                txtTotalRecords.Text = $"Tìm thấy: {filtered.Count} / {employeeList.Count} nhân viên";
            }
        }

        public void ReloadData()
        {
            LoadData();
            ClearForm();
        }
    }

    public class NhanVien
    {
        public string MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string ChucVu { get; set; }
    }
}