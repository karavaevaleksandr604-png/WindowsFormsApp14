using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Text.Json;
using WindowsFormsApp7.FolderModel;


namespace WindowsFormsApp7.FolderModel
{
    public partial class FormAddActivity : Form
    {
        public FormAddActivity()
        {
            InitializeComponent();
        }
        private List<int> Id_Juri = new List<int>();
        private void FormAddActivity_Load(object sender, EventArgs e)
        {
            eventBindingSource.DataSource = DBConst.model.Event.ToList();
            userBindingSource.DataSource = DBConst.model.User.Where(x => x.RoleID == 1).ToList();
            userBindingSource1.DataSource = DBConst.model.User.Where(x => x.RoleID == 2).ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Заполните поле Название!");
                return;
            }
            try
            {
                Convert.ToInt32(textBox2.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле день должно стоять целочисленное значение!");
                return ;
            }
            if (Id_Juri.Count > 0)
            {
                MessageBox.Show("Добавте одного члена жюри ");
                return;
            }
            Activity activity = new Activity();
            activity.Title = textBox1.Text;
            activity.EventPlanID = (int)comboBox1.SelectedValue;
            activity.Day = Convert.ToInt32(textBox2.Text);
            activity.StartedAt = dateTimePicker1.Value.TimeOfDay;
            activity.ModeratorID = (int)comboBox2.SelectedValue;
            activity.GroupsJury = JsonSerializer.Serialize(Id_Juri);

            DBConst.model.Activity.Add(activity);
            try
            {
                DBConst.model.SaveChanges();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return ;
            }
            Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = (int)comboBox3.SelectedValue;
            if (!Id_Juri.Contains(id))
            {
                Id_Juri.Add(id);
                MessageBox.Show($"Пользователь с ID - {comboBox3.SelectedValue} добавлен!");
                return ;
            }
            MessageBox.Show("Нельзя добовлять одного того же жюри");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
