using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Newtonsoft.Json;

namespace _21_laba
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        List<Discipline> allDisciplines = new List<Discipline>();

        public class Discipline
        {
            public string Name { get; set; }   
            public bool IsPassed { get; set; }  

            public override string ToString()
            {
                return $"{(IsPassed ? "[✅]" : "[❌]")} {Name}";
            }
        }

        private void SaveDisciplinesToFile(string filePath)
        {
            try
            {
               
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(allDisciplines);
                System.IO.File.WriteAllText(filePath, json);
                MessageBox.Show("Список дисциплин сохранен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void UpdateUI()
        {
            listBox1.Items.Clear(); 

        
            IEnumerable<Discipline> filteredList = allDisciplines;

           
            if (radioButton2.Checked)
            {
               
                filteredList = allDisciplines.Where(d => d.IsPassed == true);
            }
            else if (radioButton3.Checked)
            {
                
                filteredList = allDisciplines.Where(d => d.IsPassed == false);
            }
          
            foreach (var item in filteredList)
            {
                listBox1.Items.Add(item);
            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            var newDisc = new Discipline
            {
                Name = textBox1.Text,
                IsPassed = checkBox1.Checked
            };
            allDisciplines.Add(newDisc);
            UpdateUI(); 
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            UpdateUI();
        }

        private void button5_Click(object sender, EventArgs e)
        {
           
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите дисциплину для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            Discipline selectedDiscipline = listBox1.SelectedItem as Discipline;

          
            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить дисциплину '{selectedDiscipline.Name}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                
                allDisciplines.Remove(selectedDiscipline);

               
                UpdateUI();

                MessageBox.Show("Дисциплина успешно удалена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
        
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите дисциплину для изменения статуса.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

          
            Discipline selectedDiscipline = listBox1.SelectedItem as Discipline;


            selectedDiscipline.IsPassed = !selectedDiscipline.IsPassed;

          
            UpdateUI();

            MessageBox.Show($"Статус дисциплины '{selectedDiscipline.Name}' изменен на {(selectedDiscipline.IsPassed ? "Сдано" : "Не сдано")}.", "Статус изменен", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string filePath = "disciplines.json";
            SaveDisciplinesToFile(filePath);
        }
    }
}
