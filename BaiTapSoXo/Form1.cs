using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiTapSoXo
{
    public partial class Form1 : Form
    {
        private SoXoService soXoService;

        public Form1()
        {
            InitializeComponent();

            DateTime now = DateTime.Now;
            dtpNgay.MinDate = now.AddDays(-6);
            dtpNgay.MaxDate = now;

            soXoService = new SoXoService();
            rdMienBac.Checked = true;

            this.Load += Form1_Load;
            rdMienBac.CheckedChanged += Rd_CheckedChanged;
            rdMienTrung.CheckedChanged += Rd_CheckedChanged;
            rdMienNam.CheckedChanged += Rd_CheckedChanged;
            dtpNgay.ValueChanged += DtpNgay_ValueChanged;

            btnTim.Click += BtnTim_Click; // sự kiện dò số
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadKetQua();
        }

        private void Rd_CheckedChanged(object sender, EventArgs e)
        {
            LoadKetQua();
        }

        private void DtpNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadKetQua();
        }

        private void LoadKetQua()
        {
            try
            {
                string mien = GetMien();
                List<KetQua> ketQuaList = soXoService.LayKetQua(mien, dtpNgay.Value);

                dataGridView1.DataSource = null;

                if (ketQuaList.Count > 0)
                    dataGridView1.DataSource = ketQuaList;
                else
                    MessageBox.Show("Không có dữ liệu ngày này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetMien()
        {
            if (rdMienTrung.Checked) return "trung";
            if (rdMienNam.Checked) return "nam";
            return "bac";
        }

        // ================== XỬ LÝ NÚT TÌM SỐ ==================
        private void BtnTim_Click(object sender, EventArgs e)
        {
            string mien = GetMien();
            List<KetQua> ketQuaList = soXoService.LayKetQua(mien, dtpNgay.Value);

            string soCanDo = txtSoCanDo.Text.Trim();
            if (string.IsNullOrEmpty(soCanDo))
            {
                MessageBox.Show("Vui lòng nhập số cần dò.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lọc kết quả chứa số nhập vào
            List<KetQua> ketQuaTim = new List<KetQua>();
            foreach (var kq in ketQuaList)
            {
                if (kq.SoTrung.Contains(soCanDo))
                    ketQuaTim.Add(kq);
            }

            dataGridView1.DataSource = null;

            if (ketQuaTim.Count > 0)
                dataGridView1.DataSource = ketQuaTim;
            else
                MessageBox.Show("Không tìm thấy kết quả chứa số " + soCanDo, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
