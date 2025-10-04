using RecipeShared;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RecipeClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadIngredients();
        }

        private void LoadIngredients()
        {
            foreach (string ing in availableIngredients)
                Ingredients.Items.Add(ing);  /// ing ?????
        }

        private List<string> availableIngredients = new List<string>
        {
            "яйца", "молоко", "соль", "сахар", "мука", "сыр", "хлеб", "курица", "паста",
            "томаты", "чеснок", "оливковое масло", "соус", "салат", "колбаса", "масло"
        };


        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Клиент";

        }

        private async void send_Click(object sender, EventArgs e)
        {
            string message = Message.Text.Trim();
            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Введите сообщение!");
                return;
            }

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync("127.0.0.1", 8080);
                    status.Text = "Статус: Подключён";
                    status.ForeColor = System.Drawing.Color.Lime;

                    NetworkStream stream = client.GetStream();

                    // Отправляем
                    byte[] sendBytes = Encoding.UTF8.GetBytes(message);
                    await stream.WriteAsync(sendBytes, 0, sendBytes.Length);
                    AppendResponse($"Отправлено: {message}");

                    // Ждём ответ
                    byte[] buffer = new byte[1024];
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    string response = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                    AppendResponse($"Получено: {response}");
                }
            }
            catch (Exception ex)
            {
                AppendResponse($" Ошибка: {ex.Message}");
                status.Text = "Статус: Не подключён";
                status.ForeColor = System.Drawing.Color.Red;
            }

        }

        private void AppendResponse(string message)
        {
            if (Response.InvokeRequired)
            {
                Response.Invoke(new Action<string>(AppendResponse), message);
            }
            else
            {
                Response.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            }
        }

        private void Response_TextChanged(object sender, EventArgs e)
        {

        }

        private void status_Click(object sender, EventArgs e)
        {

        }

        private void Message_TextChanged(object sender, EventArgs e)
        {

        }

        private void Ingredients_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void Search_Click(object sender, EventArgs e)
        {
            var ingredients = new List<string>();

            // Из списка
            foreach (var item in Ingredients.SelectedItems)
                ingredients.Add(item.ToString());

            // Из текстового поля
            string manualInput = Ingredients.Text.Trim();
            if (!string.IsNullOrEmpty(manualInput))
            {
                foreach (var ing in manualInput.Split(',', ';', '|', ' '))
                {
                    string clean = ing.Trim();
                    if (!string.IsNullOrEmpty(clean) && !ingredients.Contains(clean))
                        ingredients.Add(clean);
                }
            }

            if (ingredients.Count == 0)
            {
                MessageBox.Show("Выберите или введите хотя бы один ингредиент!");
                return;
            }

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    status.Text = "Подключение...";
                    status.ForeColor = Color.Orange;

                    await client.ConnectAsync(IPAddress.Loopback, 8080);

                    status.Text = "Отправка запроса...";
                    listBoxRecipes.Items.Clear();

                    // --- Отправка запроса ---
                    var request = new Request { Ingredients = ingredients };
                    string json = System.Text.Json.JsonSerializer.Serialize(request);
                    byte[] buffer = Encoding.UTF8.GetBytes(json);
                    await client.GetStream().WriteAsync(buffer, 0, buffer.Length);

                    AppendLog($"Отправлен JSON: {json}");

                    // --- Приём ответа ---
                    byte[] recvBuffer = new byte[1024];
                    int bytesRead = await client.GetStream().ReadAsync(recvBuffer, 0, recvBuffer.Length);
                    string jsonResponse = Encoding.UTF8.GetString(recvBuffer, 0, bytesRead).Trim();

                    AppendLog($"Получен JSON: {jsonResponse}");

                    var response = System.Text.Json.JsonSerializer.Deserialize<Response>(jsonResponse);

                    if (response.Recipes.Count == 0)
                    {
                        listBoxRecipes.Items.Add("Рецептов не найдено.");
                        status.Text = "Статус: Рецептов не найдено";
                        status.ForeColor = Color.Red;
                    }
                    else
                    {
                        foreach (var recipe in response.Recipes)
                        {
                            string item = $"{recipe.Name}\n   Состав: {string.Join(", ", recipe.Ingredients)}\n   {recipe.Instructions}\n";
                            listBoxRecipes.Items.Add(item);
                            //string ingredientsList = string.Join(" - ", recipe.Ingredients);
                            //string item = $" {recipe.Name}\n   Ингредиенты:\n  {ingredientsList}\n   {recipe.Instructions}\n";
                            //listBoxRecipes.Items.Add(item);

                        }

                        status.Text = $" Найдено {response.Recipes.Count} рецептов";
                        status.ForeColor = Color.Green;
                    }
                }
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionRefused)
            {
                MessageBox.Show("Сервер не запущен. Запустите RecipeServer первым!");
                status.Text = "Статус: Не подключён";
                status.ForeColor = Color.Red;
            }
            catch (System.Text.Json.JsonException ex)
            {
                MessageBox.Show($"Ошибка JSON: {ex.Message}");
                status.Text = "Статус: Ошибка JSON";
                status.ForeColor = Color.Red;
            }
            catch (Exception ex)
            {
                MessageBox.Show($" Ошибка: {ex.Message}");
                status.Text = "Статус: Ошибка";
                status.ForeColor = Color.Red;
            }
        }

        private void AppendLog(string message)
        {
           
        }

        private void listBoxRecipes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

}
