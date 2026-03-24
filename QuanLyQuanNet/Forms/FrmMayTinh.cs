    using Microsoft.EntityFrameworkCore;
    using QuanLyQuanNet.Data;
    using QuanLyQuanNet.Data;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    namespace QuanLyQuanNet.Forms;
    using QuanLyQuanNet.Data;
public partial class FrmMayTinh : Form
{
    QLBHDbContext db = new QLBHDbContext();
    TaiKhoan _taiKhoanDangNhap;
    public FrmMayTinh(TaiKhoan tk)
    {
        InitializeComponent();
        _taiKhoanDangNhap = tk;
    }



    private void FrmMayTinh_Load(object sender, EventArgs e)
    {
        // Ví dụ: hiện tên người dùng
        lblWelcome.Text = "CHÀO MỪNG BẠN ĐÃ TRỞ LẠI " + _taiKhoanDangNhap.TenDangNhap;

        // Nếu là nhân viên thì ẩn nút Tài khoản
        if (_taiKhoanDangNhap.VaiTro == "NhanVien") // hoặc == 0 tùy bạn lưu kiểu gì
        {
            btnTaiKhoan.Visible = false;
        }
        LoadMayTinh();
    }

    private void LoadMayTinh()
    {
        var data = db.MayTinh
            .Select(m => new
            {
                m.MaMay,
                m.TenMay,
                m.KhuVuc,
                m.TrangThai,


            })
            .ToList();

        dgvMayTinh.DataSource = data;
    }
    private void dgvMayTinh_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }

    private void btnDangXuat_Click(object sender, EventArgs e)
    {
        var result = MessageBox.Show(
        "Bạn có chắc muốn đăng xuất không?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

        if (result == DialogResult.Yes)
        {
            // Mở lại form đăng nhập
            FrmDangNhap frm = new FrmDangNhap();
            frm.Show();

            // Đóng form hiện tại
            this.Close();
        }
    }

    private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
    {

    }

    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}
