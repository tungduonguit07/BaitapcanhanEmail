using MailKit;
using MailKit.Security;
using MimeKit;
using MailKit.Net.Smtp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaitapcanhanEmail
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThemTep_Click(object sender, EventArgs e)
        {
            using (var hop = new OpenFileDialog { Multiselect = true, Title = "Chọn tệp đính kèm" })
            {
                if (hop.ShowDialog() != DialogResult.OK) return;
                foreach (var f in hop.FileNames)
                    if (!lstTep.Items.Contains(f)) lstTep.Items.Add(f);
            }
        }

        private void btnXoaTep_Click(object sender, EventArgs e)
        {
            foreach (var muc in lstTep.SelectedItems.Cast<object>().ToList())
                lstTep.Items.Remove(muc);
        }

        private async void btnGui_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtGmail.Text.Trim();
            string matKhau = txtAppPassword.Text.Replace(" ", "");   // bỏ dấu cách trong App Password
            string nguoiNhan = txtNguoiNhan.Text.Trim();

            if (taiKhoan == "" || matKhau == "" || nguoiNhan == "")
            {
                MessageBox.Show("Vui lòng nhập Gmail, App password và Người nhận.");
                return;
            }

            btnGui.Enabled = false;
            try
            {
                var thu = new MimeMessage();
                thu.From.Add(new MailboxAddress("Nguyễn Tùng Dương", taiKhoan));
                thu.To.AddRange(InternetAddressList.Parse(nguoiNhan));
                thu.Subject = txtTieuDe.Text;                         

                var than = new BodyBuilder { TextBody = txtNoiDung.Text };   
                foreach (string duongDan in lstTep.Items)
                    than.Attachments.Add(duongDan);                   
                thu.Body = than.ToMessageBody();

                string duongDanLog = Path.Combine(Application.StartupPath, "smtp.log");
                using (var log = new ProtocolLogger(duongDanLog) { RedactSecrets = true })
                using (var may = new SmtpClient(log) { Timeout = 30000 })
                {
                    await may.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                    await may.AuthenticateAsync(taiKhoan, matKhau);
                    await may.SendAsync(thu);
                    await may.DisconnectAsync(true);
                }

                MessageBox.Show("Đã gửi email thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AuthenticationException ex)
            {
                MessageBox.Show("Đăng nhập thất bại (535). Kiểm tra lại Gmail và App password.\n\n" + ex.Message, "Lỗi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
            }
            finally
            {
                btnGui.Enabled = true;
            }
        }
    }
}
