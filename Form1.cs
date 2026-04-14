using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Microsoft.Msagl.Drawing;
using Microsoft.Msagl.GraphViewerGdi;

namespace CodeGraphAIOps
{
    public partial class Form1 : Form
    {
        // 1. CẤU HÌNH HỆ THỐNG
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CodeGraphSystem;Integrated Security=True;Encrypt=False;";
        private static readonly HttpClient httpClient = new HttpClient();

        // Thay bằng Key thực tế của bạn sau này
        private string grapucoApiKey = "gyc_sk_faf2a9d50cb237b3f2af079dcbf5b5f8e65680978cd651dd10bd25c1e9902414";

        public Form1()
        {
            InitializeComponent();
        }

        // ==========================================
        // SỰ KIỆN 1: QUÉT TỪ FILE ZIP (TAB 1)
        // ==========================================
        private async void btnScanZip_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Zip Files|*.zip", Title = "Chọn source code nén (.zip)" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string zipPath = ofd.FileName;
                    string projectName = Path.GetFileNameWithoutExtension(zipPath);

                    lstFiles.Items.Clear();
                    lstFiles.Items.Add($"[ZIP] Đang đẩy dự án '{projectName}' lên hệ thống...");

                    btnScanZip.Enabled = false; // Khóa nút tránh bấm 2 lần

                    // Gọi API gửi File
                    AiGraphResponse graphData = await CallApi_UploadZip(zipPath);

                    // Xử lý chung: Lưu SQL và Vẽ
                    ProcessAndDrawGraph(projectName, graphData);

                    btnScanZip.Enabled = true;
                }
            }
        }

        // ==========================================
        // SỰ KIỆN 2: QUÉT TỪ LINK GITHUB (TAB 2)
        // ==========================================
        private async void btnScanUrl_Click(object sender, EventArgs e)
        {
            string repoUrl = txtGithubUrl.Text.Trim();
            if (string.IsNullOrEmpty(repoUrl) || !repoUrl.StartsWith("http"))
            {
                MessageBox.Show("Vui lòng nhập Link GitHub hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string projectName = repoUrl.Split('/').Last(); // Lấy tên đuôi của link làm tên dự án

            lstFiles.Items.Clear();
            lstFiles.Items.Add($"[URL] Đang phân tích link '{projectName}'...");

            btnScanUrl.Enabled = false;

            // Gọi API gửi URL
            AiGraphResponse graphData = await CallApi_SendUrl(repoUrl);

            // Xử lý chung: Lưu SQL và Vẽ
            ProcessAndDrawGraph(projectName, graphData);

            btnScanUrl.Enabled = true;
        }

        // ==========================================
        // HÀM XỬ LÝ CHUNG (LƯU DB & VẼ ĐỒ THỊ)
        // ==========================================
        private void ProcessAndDrawGraph(string projectName, AiGraphResponse graphData)
        {
            if (graphData != null && graphData.Nodes != null && graphData.Nodes.Count > 0)
            {
                lstFiles.Items.Add(">> Phân tích xong! Đang lưu Cache vào Database...");

                // 1. Lưu vào SQL
                int projId = GetOrInsertProject(projectName, projectName);
                SaveGraphSnapshot(projId, JsonConvert.SerializeObject(graphData));

                lstFiles.Items.Add(">> Đang vẽ đồ thị...");

                // 2. Vẽ MSAGL
                DrawGraph(graphData);

                MessageBox.Show("Hoàn tất xử lý dự án!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Phân tích thất bại. API không trả về dữ liệu hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lstFiles.Items.Add("[!] LỖI: Không có dữ liệu để vẽ.");
            }
        }

        // ==========================================
        // MẠNG & API (CÁC HÀM GỌI RA BÊN NGOÀI)
        // ==========================================
        private async Task<AiGraphResponse> CallApi_UploadZip(string zipFilePath)
        {
            try
            {
                // URL thực tế của Grapuco (Bạn cần thay đổi theo tài liệu của họ)
                string apiUrl = "https://api.grapuco.com/v1/analyze/zip";

                using (var request = new HttpRequestMessage(HttpMethod.Post, apiUrl))
                {
                    // Gắn API Key vào Header
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", grapucoApiKey);

                    // Đọc file ZIP và đóng gói vào form data
                    using (var content = new MultipartFormDataContent())
                    {
                        var fileContent = new ByteArrayContent(File.ReadAllBytes(zipFilePath));
                        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/zip");
                        content.Add(fileContent, "file", Path.GetFileName(zipFilePath));

                        request.Content = content;

                        // Gửi Request và chờ phản hồi
                        var response = await httpClient.SendAsync(request);
                        response.EnsureSuccessStatusCode();

                        // Đọc kết quả JSON trả về từ Grapuco
                        string responseBody = await response.Content.ReadAsStringAsync();

                        // Ép kiểu JSON về Class AiGraphResponse của chúng ta
                        return JsonConvert.DeserializeObject<AiGraphResponse>(responseBody);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kết nối tới Grapuco API (ZIP): " + ex.Message, "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private async Task<AiGraphResponse> CallApi_SendUrl(string repoUrl)
        {
            try
            {
                // URL thực tế của Grapuco (Bạn cần thay đổi theo tài liệu của họ)
                string apiUrl = "https://api.grapuco.com/v1/analyze/github";

                using (var request = new HttpRequestMessage(HttpMethod.Post, apiUrl))
                {
                    // Gắn API Key vào Header
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", grapucoApiKey);

                    // Tạo dữ liệu JSON để gửi đi
                    var payload = new { github_url = repoUrl };
                    string jsonPayload = JsonConvert.SerializeObject(payload);
                    request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                    // Gửi Request và chờ phản hồi
                    var response = await httpClient.SendAsync(request);
                    response.EnsureSuccessStatusCode();

                    // Đọc kết quả JSON và chuyển đổi
                    string responseBody = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<AiGraphResponse>(responseBody);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi kết nối tới Grapuco API (URL): " + ex.Message, "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private AiGraphResponse GetMockData(string n1, string n2, string n3)
        {
            return new AiGraphResponse
            {
                Nodes = new List<string> { n1, n2, n3, "Database" },
                Edges = new List<Dependency> {
                    new Dependency { From = n1, To = n2 },
                    new Dependency { From = n2, To = n3 },
                    new Dependency { From = n3, To = "Database" }
                }
            };
        }

        // ==========================================
        // HÀM VẼ ĐỒ THỊ MSAGL (Đã FIX chống lỗi)
        // ==========================================
        private void DrawGraph(AiGraphResponse data)
        {
            if (pnlGraph == null) return;
            if (pnlGraph.InvokeRequired) { pnlGraph.Invoke(new Action(() => DrawGraph(data))); return; }

            pnlGraph.Controls.Clear();
            Graph g = new Graph("CodeGraph");

            // Vẽ Nodes
            foreach (var node in data.Nodes.Where(n => !string.IsNullOrEmpty(n)).Distinct())
            {
                var n = g.AddNode(node);
                n.Attr.FillColor = Microsoft.Msagl.Drawing.Color.LightCyan;
                n.Attr.Shape = Shape.Box;
            }

            // Vẽ Edges
            foreach (var e in data.Edges.GroupBy(x => new { x.From, x.To }).Select(gx => gx.First()))
            {
                if (!string.IsNullOrEmpty(e.From) && !string.IsNullOrEmpty(e.To))
                {
                    var edge = g.AddEdge(e.From, e.To);
                    edge.Attr.Color = Microsoft.Msagl.Drawing.Color.DimGray;
                }
            }

            GViewer v = new GViewer { Graph = g, Dock = DockStyle.Fill };
            pnlGraph.Controls.Add(v);
        }

        // ==========================================
        // CƠ SỞ DỮ LIỆU SQL
        // ==========================================
        private int GetOrInsertProject(string name, string path)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    IF NOT EXISTS (SELECT 1 FROM Projects WHERE ProjectPath=@p) 
                        INSERT INTO Projects (ProjectName, ProjectPath) OUTPUT INSERTED.ProjectId VALUES (@n, @p) 
                    ELSE 
                        SELECT ProjectId FROM Projects WHERE ProjectPath=@p", conn);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@p", path);
                return (int)cmd.ExecuteScalar();
            }
        }

        private void SaveGraphSnapshot(int projectId, string jsonGraph)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO GraphSnapshots (ProjectId, FullGraphJson) VALUES (@id, @json)", conn);
                cmd.Parameters.AddWithValue("@id", projectId);
                cmd.Parameters.AddWithValue("@json", jsonGraph);
                cmd.ExecuteNonQuery();
            }
        }
        private void btnAIToiUu_Click(object sender, EventArgs e)
        {
            if (lstFiles.Items.Count == 0)
            {
                MessageBox.Show("Vui lòng quét dự án trước khi tối ưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Chức năng AI Tối Ưu đang được kết nối lại...", "Thông báo");
            // TODO: Sau này bạn sẽ viết code gọi AI để phân tích code rác/tối ưu tại đây
        }
    }

    // --- CÁC CLASS MODEL DỮ LIỆU ---
    public class AiGraphResponse
    {
        public List<string> Nodes { get; set; } = new List<string>();
        public List<Dependency> Edges { get; set; } = new List<Dependency>();
    }
    public class Dependency { public string From { get; set; } public string To { get; set; } }
}