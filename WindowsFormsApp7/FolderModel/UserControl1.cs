using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp7.FolderModel;

namespace WindowsFormsApp7.FolderModel
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        public void Fill(User user, int number)
        {
            label1.Text = "Жюри - " + number.ToString();
            userBindingSource.DataSource = user;
        }
        private void UserControl1_Load(object sender, EventArgs e)
        {

        }
    }
}
