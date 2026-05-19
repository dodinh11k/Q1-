using System.Net.Sockets;
using System.Net;
using System.Text.Json;
using System.Text;

namespace Q1
{
    public class Employee
    {
        public required string employeeId { get; set; }
        public string fullName { get; set; } = "";
        public string department { get; set; } = "";
        public decimal salary { get; set; }
    }

    public class Program
    {
        private static List<Employee> _employees = new List<Employee>();

        public static async Task Main(string[] args)
        {
            InitializeSampleData();

            TcpListener server = new TcpListener(IPAddress.Parse("127.0.0.1"), 5000);
            server.Start();

            Console.WriteLine("Employee Server is running on 127.0.0.1:5000");
            Console.WriteLine("Waiting for client connections...");

            while (true)
            {
                try
                {
                    TcpClient client = await server.AcceptTcpClientAsync();
                    _ = Task.Run(() => HandleClient(client));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error accepting client: {ex.Message}");
                }
            }
        }

        private static async Task HandleClient(TcpClient client)
        {
            var remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
            string clientInfo = $"{remoteEndPoint?.Address}:{remoteEndPoint?.Port}";

            Console.WriteLine($"Client connected from {clientInfo}");

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                {
                    // Đọc dữ liệu từ client
                    byte[] buffer = new byte[1024];
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead <= 0) return;

                    string command = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                    // GỌI HÀM XỬ LÝ LOGIC ĐÃ TÁCH RIÊNG
                    string jsonResponse = ProcessRequest(command);

                    // Gửi phản hồi về client
                    byte[] responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                    await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                    await stream.FlushAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling {clientInfo}: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"Client from {clientInfo} disconnected");
            }
        }

        private static string ProcessRequest(string command)
        {
            // 1. Kiểm tra lệnh "ALL" (Case-sensitive)
            if (command == "ALL")
            {
                var result = _employees.OrderBy(e => e.employeeId).ToList();
                Console.WriteLine($"Query: ALL; Returning {result.Count} employees");
                return JsonSerializer.Serialize(result);
            }

            // 2. Tìm kiếm theo Department/Category
            var filtered = _employees
                .Where(e => e.department == command) // Case-sensitive theo đề
                .OrderBy(e => e.employeeId)
                .ToList();

            if (filtered.Any())
            {
                Console.WriteLine($"Query: {command}; Found {filtered.Count} employees");
                return JsonSerializer.Serialize(filtered);
            }
            else
            {
                // 3. Trả về JSON lỗi nếu không tìm thấy
                Console.WriteLine($"Query: {command}; Not Found");
                var errorObj = new
                {
                    category = command, // Giữ tên field theo mẫu của đề
                    status = "not found",
                    message = "No records found matching the criteria"
                };
                return JsonSerializer.Serialize(errorObj);
            }
        }

        private static void InitializeSampleData()
        {
            // Sample Readers
            _employees.AddRange(new[]
            {
                new Employee { employeeId = "E001", fullName = "Nguyen Van An", department = "Engineering", salary = 5000},
                new Employee { employeeId = "E002", fullName = "Tran Thi Bich", department = "Marketing", salary = 4500},
                new Employee { employeeId = "E003", fullName = "Le Van Cuong", department = "Finance", salary = 4800},
                new Employee { employeeId = "E004", fullName = "Pham Thi Dung", department = "Engineering", salary = 5200},
                new Employee { employeeId = "E005", fullName = "Hoang Minh Duc", department = "HR", salary = 4300}
            });

            Console.WriteLine("Sample data initialized successfully!");
        }
    }
}


