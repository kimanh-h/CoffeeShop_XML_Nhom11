using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Xsl;

namespace ShopCafeXML.Class
{
    public static class XmlService
    {
        private static readonly Dictionary<string, string> Keys = new Dictionary<string, string>
        {
            {"Mon","ID_Mon"}, {"NhanVien","ID_NhanVien"}, {"KhachHang","ID_KhachHang"},
            {"HoaDon","ID_HoaDon"}, {"ChiTietHoaDon","ID_CTHD"}
        };
        public static string DataFolder
        {
            get { var p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"); Directory.CreateDirectory(p); return p; }
        }
        public static string PathFor(string table) { EnsureTable(table); return Path.Combine(DataFolder, table + ".xml"); }
        public static void Export(DataTable source, string tableName)
        {
            EnsureTable(tableName);
            var dt = source.Copy(); dt.TableName = "Record";
            var ds = new DataSet("ShopCafe"); ds.Tables.Add(dt);
            ds.WriteXmlSchema(Path.Combine(DataFolder, tableName + ".xsd"));
            ds.WriteXml(PathFor(tableName), XmlWriteMode.IgnoreSchema);
        }
        public static DataTable Read(string tableName)
        {
            EnsureTable(tableName);
            var xml = PathFor(tableName); var xsd = Path.Combine(DataFolder, tableName + ".xsd");
            if (!File.Exists(xml) || !File.Exists(xsd)) throw new FileNotFoundException("Chưa có đủ cặp XML/XSD. Hãy xuất dữ liệu từ SQL Server trước.");
            var ds = new DataSet("ShopCafe"); ds.ReadXmlSchema(xsd); ds.ReadXml(xml);
            if (ds.Tables.Count == 0) return new DataTable("Record");
            return ds.Tables[0];
        }
        public static bool Validate(string tableName, out string result)
        {
            try
            {
                var xml = PathFor(tableName); var xsd = Path.Combine(DataFolder, tableName + ".xsd");
                if (!File.Exists(xml) || !File.Exists(xsd)) throw new FileNotFoundException("Chưa có đủ cặp tệp XML và XSD.");
                var schemas = new XmlSchemaSet(); schemas.Add(null, xsd);
                var settings = new XmlReaderSettings { ValidationType = ValidationType.Schema, Schemas = schemas, DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
                var errors = new List<string>();
                settings.ValidationEventHandler += (s, e) => errors.Add(e.Message);
                using (var reader = XmlReader.Create(xml, settings)) while (reader.Read()) { }
                if (errors.Count > 0) throw new XmlSchemaValidationException(string.Join(Environment.NewLine, errors));
                result = tableName + ".xml hợp lệ theo lược đồ " + tableName + ".xsd."; return true;
            }
            catch (Exception ex) { result = "XML chưa hợp lệ: " + ex.Message; return false; }
        }
        public static string TransformToHtml(string tableName)
        {
            EnsureTable(tableName);
            var xml = PathFor(tableName); if (!File.Exists(xml)) throw new FileNotFoundException("Không tìm thấy XML. Hãy xuất dữ liệu trước.", xml);
            string xslPath = Path.Combine(DataFolder, tableName + ".xslt");
            File.WriteAllText(xslPath, BuildXslt(tableName, Read(tableName)), new UTF8Encoding(true));
            string output = Path.Combine(DataFolder, "BaoCao_" + tableName + ".html");
            var transform = new XslCompiledTransform(); transform.Load(xslPath); transform.Transform(xml, output); return output;
        }
        private static string BuildXslt(string tableName, DataTable dt)
        {
            var headers = string.Join("", dt.Columns.Cast<DataColumn>().Select(c => "<th>" + SecurityElement.Escape(c.ColumnName) + "</th>"));
            var cells = string.Join("", dt.Columns.Cast<DataColumn>().Select(c => "<td><xsl:value-of select=\"" + SecurityElement.Escape(c.ColumnName) + "\"/></td>"));
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                "<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\"><xsl:output method=\"html\" encoding=\"utf-8\"/>" +
                "<xsl:template match=\"/\"><html><head><meta charset=\"utf-8\"/><title>Báo cáo Mộc Coffee</title><style>body{font-family:Segoe UI,Arial;background:#f5f1eb;padding:36px;color:#30251f}h1{color:#67432f}p{color:#76675b}table{border-collapse:collapse;width:100%;background:white;box-shadow:0 4px 18px #ddd}th{background:#67432f;color:white}td,th{padding:12px;border:1px solid #e6ddd4;text-align:left}tr:nth-child(even){background:#faf7f3}</style></head><body><h1>MỘC COFFEE · BÁO CÁO " + SecurityElement.Escape(tableName) + "</h1><p>Dữ liệu được chuyển đổi từ XML bằng XSLT 1.0 · Thời gian tạo: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "</p><table><thead><tr>" + headers + "</tr></thead><tbody><xsl:for-each select=\"ShopCafe/Record\"><tr>" + cells + "</tr></xsl:for-each></tbody></table></body></html></xsl:template></xsl:stylesheet>";
        }
        public static int ImportToDatabase(string tableName)
        {
            EnsureTable(tableName);
            string validation; if (!Validate(tableName, out validation)) throw new InvalidDataException(validation);
            var dt = Read(tableName); string key = Keys[tableName];
            if (!dt.Columns.Contains(key)) throw new InvalidDataException("XML không có khóa chính " + key + ".");
            int count = 0;
            using (var c = Db.Open()) using (var tx = c.BeginTransaction())
            {
                try
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        var cols = dt.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToList();
                        string updateCols = string.Join(",", cols.Where(x => x != key).Select(x => "[" + x + "]=@" + x));
                        using (var cmd = new SqlCommand("UPDATE dbo.[" + tableName + "] SET " + updateCols + " WHERE [" + key + "]=@" + key, c, tx))
                        {
                            AddRowParameters(cmd, dt, row); int changed = cmd.ExecuteNonQuery();
                            if (changed == 0)
                            {
                                string colList = string.Join(",", cols.Select(x => "[" + x + "]"));
                                string paramList = string.Join(",", cols.Select(x => "@" + x));
                                using (var ins = new SqlCommand("SET IDENTITY_INSERT dbo.[" + tableName + "] ON; INSERT dbo.[" + tableName + "](" + colList + ") VALUES(" + paramList + "); SET IDENTITY_INSERT dbo.[" + tableName + "] OFF;", c, tx))
                                { AddRowParameters(ins, dt, row); ins.ExecuteNonQuery(); }
                            }
                            count++;
                        }
                    }
                    tx.Commit();
                }
                catch { tx.Rollback(); throw; }
            }
            return count;
        }
        private static void AddRowParameters(SqlCommand cmd, DataTable dt, DataRow row)
        {
            foreach (DataColumn col in dt.Columns) cmd.Parameters.AddWithValue("@" + col.ColumnName, row.IsNull(col) ? DBNull.Value : row[col]);
        }
        public static string CreateRssFeed()
        {
            var dt = Db.Query("SELECT TOP 20 h.ID_HoaDon,h.NgayLap,h.TongTien,ISNULL(n.TenNhanVien,N'') AS NhanVien FROM HoaDon h LEFT JOIN NhanVien n ON h.ID_NhanVien=n.ID_NhanVien ORDER BY h.NgayLap DESC");
            string path = Path.Combine(DataFolder, "MocCoffee_RSS.xml");
            var settings = new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) };
            using (var w = XmlWriter.Create(path, settings))
            {
                w.WriteStartDocument(); w.WriteStartElement("rss"); w.WriteAttributeString("version", "2.0"); w.WriteStartElement("channel");
                w.WriteElementString("title", "Mộc Coffee - Tin hoạt động"); w.WriteElementString("link", "https://example.com/moc-coffee"); w.WriteElementString("description", "Bản tin cập nhật hóa đơn mới của hệ thống Mộc Coffee.");
                foreach (DataRow r in dt.Rows)
                {
                    w.WriteStartElement("item"); w.WriteElementString("title", "Hóa đơn #" + r["ID_HoaDon"] + " - " + Convert.ToDecimal(r["TongTien"]).ToString("N0") + " VNĐ");
                    w.WriteElementString("description", "Nhân viên: " + r["NhanVien"] + "; Tổng tiền: " + Convert.ToDecimal(r["TongTien"]).ToString("N0") + " VNĐ");
                    w.WriteElementString("pubDate", Convert.ToDateTime(r["NgayLap"]).ToUniversalTime().ToString("r")); w.WriteElementString("guid", "MOC-HOADON-" + r["ID_HoaDon"]); w.WriteEndElement();
                }
                w.WriteEndElement(); w.WriteEndElement(); w.WriteEndDocument();
            }
            return path;
        }
        private static void EnsureTable(string table) { if (!Keys.ContainsKey(table)) throw new ArgumentException("Bảng không được hỗ trợ: " + table); }
    }
}
