using DevExpress.Xpf.Core;
using System;
using System.Linq;
using Microsoft.Win32;
using System.IO;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Windows;
using System.Windows.Controls;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace profile
{

    public partial class Profile : Page
    {

        private string currentAvatarPath = "";
        private string connectionString = @"Data Source=LAPTOP-6IV99D0R\SQLEXPRESS;
                                        Initial Catalog=BĐDL;
                                        Integrated Security=True;Encrypt=True;
                                        Trust Server Certificate=True";
        public Profile()
        {
            InitializeComponent();
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            try
            {
                if (CurrentUser.MaNhanVien == 0)
                {
                    DXMessageBox.Show("Vui lòng đăng nhập!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT MaNhanVien, TenNhanVien, SDT, DiaChi, ChucVu, Avatar
                                    FROM NhanVien 
                                    WHERE MaNhanVien = @MaNhanVien";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaNhanVien", CurrentUser.MaNhanVien);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Hiển thị thông tin lên các control
                        TenNhanVien.Text = reader["TenNhanVien"].ToString();
                        SoDienThoai.Text = reader["SDT"].ToString();
                        DiaChi.Text = reader["DiaChi"].ToString();

                        // Set ComboBox ChucVu
                        string chucVu = reader["ChucVu"].ToString();
                        foreach (ComboBoxItem item in ChucVu.Items)
                        {
                            if (item.Content.ToString() == chucVu)
                            {
                                ChucVu.SelectedItem = item;
                                break;
                            }
                        }

                        // Load avatar nếu có
                        string avatarPath = reader["Avatar"].ToString();
                        if (!string.IsNullOrEmpty(avatarPath))
                        {
                            LoadAvatar(avatarPath);
                            currentAvatarPath = avatarPath;
                        }

                        // Phân quyền chỉnh sửa
                        SetPermissions();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                DXMessageBox.Show("Lỗi load thông tin: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Phân quyền theo chức vụ
        private void SetPermissions()
        {
            // Tất cả nhân viên đều CHỈ XEM - không được sửa
            TenNhanVien.IsReadOnly = true;
            SoDienThoai.IsReadOnly = true;
            DiaChi.IsReadOnly = true;
            ChucVu.IsEnabled = false;

            // Nếu có button Save thì ẩn đi
            // btnSave.Visibility = Visibility.Collapsed;
        }

        private void Anh_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.png)|*.jpg;*.png"
            };

            if (dialog.ShowDialog() == true)
            {
                currentAvatarPath = dialog.FileName;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(currentAvatarPath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                ProfileImage.ImageSource = bitmap;
            }
        }
        private string SaveAvatar(string sourcePath)
        {
            string folder = "Avatars";
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + Path.GetExtension(sourcePath);
            string destPath = Path.Combine(folder, fileName);

            File.Copy(sourcePath, destPath, true);
            return destPath;
        }

        private void LoadAvatar(string avatarPath)
        {
            if (!string.IsNullOrEmpty(avatarPath) && File.Exists(avatarPath))
            {
                ProfileImage.ImageSource =
                    new BitmapImage(new Uri(avatarPath, UriKind.RelativeOrAbsolute));
            }
        }

        private void TenNhanVien_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void SoDienThoai_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void DiaChi_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void ChucVu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            
        }



        public static class CurrentUser
        {
            public static int MaNhanVien { get; set; }
            public static string TenNhanVien { get; set; }
            public static string SoDienThoai { get; set; }
            public static string DiaChi { get; set; }
            public static string ChucVu { get; set; }
            public static string TenDangNhap { get; set; }
            public static string AvatarPath { get; set; }

            public static void Clear()
            {
                MaNhanVien = 0;
                TenNhanVien = string.Empty;
                
            }

            public static bool IsLoggedIn()
            {
                return MaNhanVien > 0;
            }
        }

    }
}
