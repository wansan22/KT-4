using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace fDSADFASDASs
{
    public partial class Form1 : Form
    {
        private TextBox textBox;
        private Label label;
        private Button btnSave;
        private Button btnLoad;
        private const string FilePath = "tickets.txt";

        public Form1()
        {
            InitializeComponent(); 
            CreateControls();
        }

        private void CreateControls()
        {
         
            label = new Label();
            label.Location = new Point(50, 20);
            label.Size = new Size(300, 40);
            label.Text = "Информация о билетах";
           
            

            textBox = new TextBox();
            textBox.Location = new Point(50, 70);
            textBox.Size = new Size(300, 150);
            textBox.Multiline = true;
            textBox.Text = "Введите данные билетов\nКаждый билет с новой строки\nФормат: ФИО;Номер рейса";

         
            btnSave = new Button();
            btnSave.Location = new Point(50, 240);
            btnSave.Size = new Size(140, 30);
            btnSave.Text = "Сохранить в файл";
            btnSave.Click += BtnSave_Click;

            btnLoad = new Button();
            btnLoad.Location = new Point(210, 240);
            btnLoad.Size = new Size(140, 30);
            btnLoad.Text = "Загрузить из файла";
            btnLoad.Click += BtnLoad_Click;

         
            this.Controls.AddRange(new Control[] { label!, textBox!, btnSave!, btnLoad! });
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
              
                File.WriteAllText(FilePath, textBox!.Text);
                label!.Text = $"Данные сохранены в {FilePath}";
                label!.ForeColor = Color.Green;
                MessageBox.Show("Файл успешно сохранен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(FilePath))
                {
                   
                    string fileContent = File.ReadAllText(FilePath);
                    
                 
                    textBox!.Text = fileContent;
                    
               
                    int lineCount = fileContent.Split('\n').Length;
                    label!.Text = $"Загружено {lineCount} записей из файла";
                    label!.ForeColor = Color.Blue;
                    
                    MessageBox.Show($"Загружено {lineCount} записей");
                }
                else
                {
                    MessageBox.Show("Файл не найден! Сначала сохраните данные.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

       
    }
}
