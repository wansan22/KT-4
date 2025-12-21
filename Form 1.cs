using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace awdasasdasdsasasadasd
{
    public partial class Form1 : Form
    {
        private ListBox listBoxPassengers;
        private Label label;
        private Button btnLoadTickets;

        public Form1()
        {
            InitializeComponent();
            CreateControls();
        }

        private void CreateControls()
        {
            this.Text = "Чтение данных авиабилетов";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            label = new Label();
            label.Location = new Point(20, 20);
            label.Size = new Size(550, 30);
            label.Text = "Чтение файлов tickets1.txt и tickets2.txt";
            label.Font = new Font("Arial", 10F);

            listBoxPassengers = new ListBox();
            listBoxPassengers.Location = new Point(20, 60);
            listBoxPassengers.Size = new Size(550, 350);
            listBoxPassengers.Font = new Font("Consolas", 9F);

            btnLoadTickets = new Button();
            btnLoadTickets.Location = new Point(20, 430);
            btnLoadTickets.Size = new Size(140, 35);
            btnLoadTickets.Text = "Загрузить файлы";
            btnLoadTickets.Click += BtnLoadTickets_Click;

            this.Controls.AddRange(new Control[] { label, listBoxPassengers, btnLoadTickets });
        }

        private void BtnLoadTickets_Click(object sender, EventArgs e)
        {
            listBoxPassengers.Items.Clear();
            int totalCount = 0;

         
            string[] ticketFiles = { "tickets1.txt", "tickets2.txt" };

            foreach (string fileName in ticketFiles)
            {
                try
                {
                    if (File.Exists(fileName))
                    {
                        string[] lines = File.ReadAllLines(fileName);
                        int fileCount = 0;

                        foreach (string line in lines)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                string[] parts = line.Split(';');
                                if (parts.Length >= 2)
                                {
                                    string passengerInfo = $"Пассажир: {parts[0].Trim()} | Рейс: {parts[1].Trim()}";
                                    listBoxPassengers.Items.Add(passengerInfo);
                                    fileCount++;
                                    totalCount++;
                                }
                            }
                        }

                        listBoxPassengers.Items.Add($"--- {fileCount} записей из {fileName} ---");
                    }
                    else
                    {
                        listBoxPassengers.Items.Add($" Файл {fileName} не найден!");
                    }
                }
                catch (Exception ex)
                {
                    listBoxPassengers.Items.Add($" Ошибка {fileName}: {ex.Message}");
                }
            }

            label.Text = $"Загружено {totalCount} билетов из 2 файлов";
           
        }
    }
}
