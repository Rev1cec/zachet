using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FirebirdSql.Data.FirebirdClient;

namespace ToolRentalView
{
    public partial class MainForm : Form
    {
        private DataGridView dataGridView;
        private Button btnRefresh;
        private Button btnStatistics;
        private Button btnExit;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Label labelTitle;

        private readonly string connectionString =
            "User=SYSDBA;" +
            "Password=masterkey;" +
            "Database=C:\\BASE\\Иванов_ИИ_zachet\\TOOL_RENTAL.FDB;" +
            "DataSource=localhost;" +
            "Port=3050;" +
            "Dialect=3;" +
            "Charset=WIN1251;";

        public MainForm()
        {
            InitializeForm();
            LoadToolEarnings();
        }

        private void InitializeForm()
        {
            this.Text = "Система аренды электроинструментов";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Microsoft Sans Serif", 9F);

            labelTitle = new Label();
            labelTitle.Text = "Заработанная сумма по каждому электроинструменту";
            labelTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            labelTitle.Location = new Point(20, 20);
            labelTitle.Size = new Size(500, 25);
            this.Controls.Add(labelTitle);

            dataGridView = new DataGridView();
            dataGridView.Location = new Point(20, 60);
            dataGridView.Size = new Size(940, 400);
            dataGridView.ReadOnly = true;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BackgroundColor = SystemColors.Window;
            this.Controls.Add(dataGridView);

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(20, 480);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.Click += BtnRefresh_Click;
            this.Controls.Add(btnRefresh);

            btnStatistics = new Button();
            btnStatistics.Text = "Статистика";
            btnStatistics.Location = new Point(130, 480);
            btnStatistics.Size = new Size(100, 30);
            btnStatistics.Click += BtnStatistics_Click;
            this.Controls.Add(btnStatistics);

            btnExit = new Button();
            btnExit.Text = "Выход";
            btnExit.Location = new Point(240, 480);
            btnExit.Size = new Size(100, 30);
            btnExit.Click += BtnExit_Click;
            this.Controls.Add(btnExit);

            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusLabel.Spring = true;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusStrip.Items.Add(statusLabel);
            statusStrip.Location = new Point(0, 550);
            statusStrip.Size = new Size(1000, 22);
            this.Controls.Add(statusStrip);

            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
        }

        private void LoadToolEarnings()
        {
            try
            {
                UpdateStatus("Подключение к базе данных...");

                using (var connection = new FbConnection(connectionString))
                {
                    connection.Open();
                    UpdateStatus("Подключение установлено. Загрузка данных...");

                    string query = @"
                        SELECT 
                            TOOL_ID,
                            TOOL_NAME,
                            TOOL_TYPE,
                            DAILY_RENTAL_RATE,
                            RENTAL_COUNT,
                            TOTAL_EARNINGS,
                            TOTAL_RENTAL_DAYS
                        FROM TOOL_EARNINGS
                        ORDER BY TOTAL_EARNINGS DESC";

                    using (var adapter = new FbDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dataGridView.DataSource = dataTable;
                        ConfigureDataGridViewColumns();

                        UpdateStatus($"Данные загружены. Записей: {dataTable.Rows.Count}");
                    }
                }
            }
            catch (FbException fbEx)
            {
                MessageBox.Show($"Ошибка базы данных: {fbEx.Message}", "Ошибка БД",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка базы данных");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Общая ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка загрузки данных");
            }
        }

        private void ConfigureDataGridViewColumns()
        {
            if (dataGridView.Columns.Count == 0) return;

            try
            {
                dataGridView.Columns["TOOL_ID"].HeaderText = "ID";
                dataGridView.Columns["TOOL_ID"].Width = 60;

                dataGridView.Columns["TOOL_NAME"].HeaderText = "Название инструмента";
                dataGridView.Columns["TOOL_NAME"].Width = 250;

                dataGridView.Columns["TOOL_TYPE"].HeaderText = "Тип инструмента";
                dataGridView.Columns["TOOL_TYPE"].Width = 150;

                dataGridView.Columns["DAILY_RENTAL_RATE"].HeaderText = "Ставка за день";
                dataGridView.Columns["DAILY_RENTAL_RATE"].Width = 120;
                dataGridView.Columns["DAILY_RENTAL_RATE"].DefaultCellStyle.Format = "C2";

                dataGridView.Columns["RENTAL_COUNT"].HeaderText = "Кол-во аренд";
                dataGridView.Columns["RENTAL_COUNT"].Width = 100;

                dataGridView.Columns["TOTAL_EARNINGS"].HeaderText = "Общий доход";
                dataGridView.Columns["TOTAL_EARNINGS"].Width = 150;
                dataGridView.Columns["TOTAL_EARNINGS"].DefaultCellStyle.Format = "C2";
                dataGridView.Columns["TOTAL_EARNINGS"].DefaultCellStyle.Font =
                    new Font(dataGridView.Font, FontStyle.Bold);

                dataGridView.Columns["TOTAL_RENTAL_DAYS"].HeaderText = "Всего дней";
                dataGridView.Columns["TOTAL_RENTAL_DAYS"].Width = 100;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка настройки столбцов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowStatistics()
        {
            try
            {
                using (var connection = new FbConnection(connectionString))
                {
                    connection.Open();

                    string totalIncomeQuery = "SELECT SUM(TOTAL_EARNINGS) FROM TOOL_EARNINGS";
                    string avgRentalQuery = "SELECT AVG(TOTAL_EARNINGS) FROM TOOL_EARNINGS WHERE RENTAL_COUNT > 0";
                    string popularToolQuery = "SELECT FIRST 1 TOOL_NAME FROM TOOL_EARNINGS ORDER BY RENTAL_COUNT DESC";
                    string totalRentalsQuery = "SELECT SUM(RENTAL_COUNT) FROM TOOL_EARNINGS";

                    using (var totalIncomeCmd = new FbCommand(totalIncomeQuery, connection))
                    using (var avgRentalCmd = new FbCommand(avgRentalQuery, connection))
                    using (var popularToolCmd = new FbCommand(popularToolQuery, connection))
                    using (var totalRentalsCmd = new FbCommand(totalRentalsQuery, connection))
                    {
                        var totalIncome = totalIncomeCmd.ExecuteScalar() as decimal? ?? 0;
                        var avgRental = avgRentalCmd.ExecuteScalar() as decimal? ?? 0;
                        var popularTool = popularToolCmd.ExecuteScalar() as string ?? "нет данных";
                        var totalRentals = totalRentalsCmd.ExecuteScalar() as int? ?? 0;

                        string stats = $"СТАТИСТИКА СИСТЕМЫ:\n\n" +
                                     $"• Общий доход: {totalIncome:C2}\n" +
                                     $"• Средний доход за аренду: {avgRental:C2}\n" +
                                     $"• Всего аренд: {totalRentals}\n" +
                                     $"• Самый популярный инструмент: {popularTool}";

                        MessageBox.Show(stats, "Статистика системы",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения статистики: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatus(string message)
        {
            if (statusLabel != null && !statusLabel.IsDisposed)
            {
                statusLabel.Text = $"{DateTime.Now:HH:mm:ss} - {message}";
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadToolEarnings();
        }

        private void BtnStatistics_Click(object sender, EventArgs e)
        {
            ShowStatistics();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}