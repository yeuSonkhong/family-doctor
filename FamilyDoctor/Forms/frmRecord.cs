using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BLL;
using DTO;
using GUI.Reports;
using GUI.global;

namespace GUI.Forms
{
    public partial class frmRecord : Form
    {
        private Patient_DTO patient;
        private List<Record_DTO> lstRecord;

        public frmRecord(Patient_DTO patient)
        {
            InitializeComponent();
            this.patient = patient;
        }

        private void frmRecord_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "Xem hồ sơ bệnh án số " + patient.Pat_id;

            // Kích thước cột (giữ nguyên như bạn đang dùng)
            grvLstRecord.Columns[0].Width = 150;
            grvLstRecord.Columns[1].Width = 250;
            grvLstRecord.Columns[2].Width = 250;

            lblName.Text = patient.Pat_fullname;
            lblAge.Text = GetAge(patient.Pat_dob).ToString();
            lblPhone.Text = patient.Pat_phone1;

            // Lấy danh sách bệnh án
            lstRecord = Record_BLL.getRecordByPatId(patient.Pat_id);
            grvLstRecord.Rows.Clear();

            if (lstRecord != null && lstRecord.Count > 0)
            {
                foreach (Record_DTO r in lstRecord)
                {
                    // VẪN sử dụng layout cột hiện có của bạn,
                    // nhưng gắn nguyên DTO vào Tag để lấy lại Rec_id/Rec_date chuẩn kiểu dữ liệu
                    int idx = grvLstRecord.Rows.Add(r.ToArrayString());
                    grvLstRecord.Rows[idx].Tag = r;
                }

                // Chọn dòng đầu
                grvLstRecord.Rows[0].Selected = true;
                grvLstRecord_CellClick(sender, new DataGridViewCellEventArgs(0, 0));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnThemBenhAn_Click(object sender, EventArgs e)
        {
            Hide();
            var f = new frmAddRecord(patient);
            f.ShowDialog();
            Close();
        }

        private void grvLstRecord_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= grvLstRecord.Rows.Count) return;

            // Lấy từ danh sách DTO gốc (như code cũ của bạn)
            string exa_result = lstRecord[e.RowIndex].Exa_result;
            if (exa_result == null)
                lblExa_result.Text = "Không yêu cầu xét nghiệm";
            else
                lblExa_result.Text = string.IsNullOrWhiteSpace(exa_result)
                    ? "Đang đợi kết quả xét nghiệm"
                    : exa_result;
        }

        private void lblExa_result_DoubleClick(object sender, EventArgs e)
        {
            // Chặn trường hợp không có yêu cầu xét nghiệm
            if (lblExa_result.Text == "Không yêu cầu xét nghiệm")
            {
                new frmAlert().showAlert("Không yêu cầu xét nghiệm.", frmAlert.enmType.Warning);
                return;
            }

            if (grvLstRecord.CurrentRow == null) return;

            // LẤY rec_id từ DTO đã gắn ở Tag (không Substring)
            var rec = grvLstRecord.CurrentRow.Tag as Record_DTO;
            if (rec == null) return;

            string rec_id = rec.Rec_id.ToString();

            var f2 = new frmExaminationResult(rec_id);
            f2.ShowDialog();

            var e1 = Examination_BLL.getExaminationDetailById(rec_id);
            lblExa_result.Text = (e1 == null || string.IsNullOrWhiteSpace(e1.Exa_result))
                ? "Đang đợi kết quả xét nghiệm"
                : e1.Exa_result;
        }

        private void grvLstRecord_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= grvLstRecord.Rows.Count) return;

            var row = grvLstRecord.Rows[e.RowIndex];
            var rec = row.Tag as Record_DTO;
            if (rec == null) return;

            string Rec_id = rec.Rec_id.ToString();       // KHÔNG dùng Substring
            DateTime d = rec.Rec_date;                // KHÔNG Parse chuỗi

            List<Prescription_DTO> lstPrescription = Prescription_BLL.getPrescriptionByRecId(Rec_id);

            if (lstPrescription != null && lstPrescription.Count > 0)
            {
                // Giữ nguyên 2 giá trị bạn đang lấy từ lưới (theo layout cũ)
                string someValueForReport = row.Cells[3].Value?.ToString() ?? ""; // tham số thứ 3 của report
                string doctorUpper = (row.Cells[2].Value?.ToString() ?? "").ToUpper();

                var f = new frmReportPrescription(
                    Rec_id,
                    Function.getDatetime(d),
                    someValueForReport,
                    lblName.Text,
                    lblAge.Text,
                    patient.Pat_address,
                    patient.Pat_gender ? "Nam" : "Nữ",
                    "BS CKII. " + doctorUpper,
                    lstPrescription
                );
                f.ShowDialog();
            }
            else
            {
                new frmAlert().showAlert("Không có đơn thuốc.", frmAlert.enmType.Warning);
            }
        }

        // ---- Helpers ----
        private static int GetAge(DateTime dob)
        {
            var today = DateTime.Today;
            int age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
