using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data;

namespace DAL
{
    public class Record_DAL
    {
        /// <summary>
        /// Lấy toàn bộ bản ghi khám bệnh
        /// </summary>
        public static List<Record_DTO> getRecord()
        {
            string query = "select a.*, exa_result from RECORD a inner join EXAMINATION b on a.rec_id = b.rec_id";
            DataTable table = DataProvider.Execute(query);

            List<Record_DTO> lst = new List<Record_DTO>();
            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    DateTime recDate;
                    DateTime.TryParse(row["rec_date"].ToString(), out recDate);

                    var l = new Record_DTO(
                        Int32.Parse(row["rec_id"].ToString()),
                        recDate,
                        Int32.Parse(row["pat_id"].ToString()),
                        row["doc_usr"].ToString(),
                        row["rec_diagnostic"].ToString(),
                        row["hospital"].ToString(),
                        Int32.Parse(row["exam_type_id"].ToString()),
                        row["rec_note"].ToString()
                    );
                    l.Exa_result = row["exa_result"].ToString();
                    lst.Add(l);
                }
            }
            return lst;
        }

        /// <summary>
        /// Lấy hồ sơ bệnh án theo mã bệnh nhân
        /// </summary>
        public static List<Record_DTO> getRecordByPatId(int pat_id)
        {
            string query = "select a.rec_id, rec_date, doc_fullname, rec_diagnostic, exa_result " +
                           "from record a inner join doctor b on a.doc_usr = b.doc_usr " +
                           "left join EXAMINATION c on a.rec_id = c.rec_id " +
                           "where pat_id = " + pat_id;
            DataTable table = DataProvider.Execute(query);

            List<Record_DTO> lst = new List<Record_DTO>();
            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    DateTime recDate;
                    DateTime.TryParse(row["rec_date"].ToString(), out recDate);

                    var l = new Record_DTO(
                        Int32.Parse(row["rec_id"].ToString()),
                        recDate,
                        row["doc_fullname"].ToString(),
                        row["rec_diagnostic"].ToString()
                    );

                    if (DBNull.Value.Equals(row["exa_result"]))
                        l.Exa_result = null;
                    else
                        l.Exa_result = row["exa_result"].ToString();

                    lst.Add(l);
                }
            }
            return lst;
        }

        /// <summary>
        /// Thêm dữ liệu vào bảng Record (id auto)
        /// </summary>
        public static string addRecord(Record_DTO r)
        {
            string query = string.Format(
                "INSERT INTO RECORD(rec_date, pat_id, doc_usr, rec_diagnostic, hospital, exam_type_id, rec_note) " +
                "OUTPUT Inserted.rec_id VALUES('{0}', {1}, '{2}', N'{3}', N'{4}', {5}, N'{6}')",
                r.Rec_date, r.Pat_id, r.Doc_usr, r.Rec_diagnostic, r.Hospital, r.Exam_type_id, r.Rec_note);

            DataTable table = DataProvider.Execute(query);
            return table.Rows[0]["rec_id"].ToString();
        }

        /// <summary>
        /// Lấy các kết quả dùng cho form nhập viện
        /// </summary>
        public static List<Record_DTO> getRecordHospital()
        {
            string query = "select a.rec_id, rec_date, pat_fullname, hospital " +
                           "from record a inner join PATIENT d on a.pat_id=d.pat_id " +
                           "where hospital is not null and (hospital != '')";
            DataTable table = DataProvider.Execute(query);

            List<Record_DTO> lst = new List<Record_DTO>();
            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    DateTime recDate;
                    DateTime.TryParse(row["rec_date"].ToString(), out recDate);

                    Record_DTO l = new Record_DTO();
                    l.Rec_id = Int32.Parse(row["rec_id"].ToString());
                    l.Rec_date = recDate;
                    l.Pat_fullname = row["pat_fullname"].ToString();
                    l.Hospital = row["hospital"].ToString();

                    lst.Add(l);
                }
            }
            return lst;
        }

        /// <summary>
        /// Lấy các kết quả giữa 2 ngày, dùng trong form Analytic 
        /// </summary>
        public static List<Analytic_DTO> getRecordByDate(string doc_usr, string start, string end)
        {
            string query = string.Format(
                "select rec_id, pat_fullname, CONVERT(VARCHAR(10), rec_date, 103) rec_date, exam_type_price " +
                "from RECORD a inner join PATIENT b on a.pat_id = b.pat_id " +
                "inner join EXAM_TYPE c on a.exam_type_id = c.exam_type_id " +
                "where (doc_usr = '{0}') and (rec_date between '{1}' and '{2} 23:59:59.999')",
                doc_usr, start, end);

            DataTable table = DataProvider.Execute(query);

            List<Analytic_DTO> lst = new List<Analytic_DTO>();
            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    int price = 0;
                    Int32.TryParse(row["exam_type_price"].ToString(), out price);

                    lst.Add(new Analytic_DTO(
                        row["rec_id"].ToString(),
                        row["pat_fullname"].ToString(),
                        row["rec_date"].ToString(),
                        price
                    ));
                }
            }
            return lst;
        }
    }
}
