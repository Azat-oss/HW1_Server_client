using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RecipeShared;

namespace RecipeServer
{
    public partial class Form1 : Form
    {
        private TcpListener server;
        private bool isRunning = false;
        private List<Recipe> recipes;

        public Form1()
        {
            InitializeComponent();
            InitializeRecipes();
            this.Text = "Сервер";
        }

        private void InitializeRecipes()
        {
            recipes = new List<Recipe>
            {
                new Recipe("Омлет", new List<string> { "яйца", "молоко", "соль" }, "Пожарить 5-10 минут"),
                new Recipe("Салат Цезарь", new List<string> { "салат", "курица", "сыр", "хлеб", "соус" }, "Нарезать и смешать все"),
                new Recipe("Паста с томатами", new List<string> { "паста", "томаты", "чеснок", "оливковое масло" }, "Варить 7-12 минут"),
                new Recipe("Бутерброд", new List<string> { "хлеб", "сыр", "колбаса" }, "Fastfood"),
                new Recipe("Тосты с сыром", new List<string> { "хлеб", "сыр" }, "Поджарьте в тостере"),
                new Recipe("Яичница", new List<string> { "яйца", "масло" }, "Пожарить 5-10 минут")
            };
        }

        private void start_Click(object sender, EventArgs e)
        {
            if (!isRunning)
            {
                try
                {
                    server = new TcpListener(IPAddress.Any, 8080);
                    server.Start();
                    isRunning = true;
                    AppendLog("Сервер запущен на порту 8080");
                    status.Text = "Статус: Работает";
                    status.ForeColor = System.Drawing.Color.Green;
                    start.Enabled = false;
                    stop.Enabled = true;

                    _ = AcceptClientsAsync(); // Асинхронно ждём клиентов
                }
                catch (Exception ex)
                {
                    AppendLog($" Ошибка запуска: {ex.Message}");
                }
            }
        }

        private void stop_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                server?.Stop();
                isRunning = false;
                AppendLog("Сервер остановлен");
                status.Text = "Статус: Остановлен";
                status.ForeColor = System.Drawing.Color.Red;
                start.Enabled = true;
                stop.Enabled = false;
            }

        }

        private async Task AcceptClientsAsync()
        {
            while (isRunning)
            {
                try
                {
                    TcpClient client = await server.AcceptTcpClientAsync();
                    _ = HandleClientAsync(client);
                }
                catch (Exception ex)
                {
                    AppendLog($" Ошибка приёма клиента: {ex.Message}");
                }
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];

                try
                {
                    // --- Приём запроса ---
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    string jsonRequest = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                    if (string.IsNullOrEmpty(jsonRequest))
                    {
                        AppendLog("Получен пустой запрос");
                        return;
                    }

                    AppendLog($"Получен JSON: {jsonRequest}");

                    var request = System.Text.Json.JsonSerializer.Deserialize<Request>(jsonRequest);
                    AppendLog($"Получен запрос: [{string.Join(", ", request.Ingredients)}]");

                    // --- Поиск рецептов ---
                    var matchingRecipes = recipes.Where(r =>
                        request.Ingredients.All(ingredient => r.Ingredients.Contains(ingredient))
                    ).ToList();

                    AppendLog($" Найдено {matchingRecipes.Count} рецептов.");

                    // --- Отправка ответа ---
                    var response = new Response { Recipes = matchingRecipes };
                    string jsonResponse = System.Text.Json.JsonSerializer.Serialize(response);
                    byte[] responseBytes = Encoding.UTF8.GetBytes(jsonResponse);
                    await stream.WriteAsync(responseBytes, 0, responseBytes.Length);

                    AppendLog($"Отправлено {matchingRecipes.Count} рецептов.");
                    AppendLog($"Отправлен JSON: {jsonResponse}");
                }
                catch (System.Text.Json.JsonException ex)
                {
                    AppendLog($"Ошибка JSON: {ex.Message}");
                }
                catch (Exception ex)
                {
                    AppendLog($" Ошибка обработки: {ex.Message}");
                }
            }
        }

        private void AppendLog(string message)
        {
            if (log.InvokeRequired)
            {
                log.Invoke(new Action<string>(AppendLog), message);
            }
            else
            {
                log.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            }
        }


        private void status_Click(object sender, EventArgs e)
        {

        }

        private void log_TextChanged(object sender, EventArgs e)
        {

        }

        private void ShowAll_Click(object sender, EventArgs e)
        {
            

        }
    }
}
