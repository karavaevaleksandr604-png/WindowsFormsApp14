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
    public partial class FormShowJuri : Form
    {
        public FormShowJuri()
        {
            InitializeComponent();
        }

        private void FormShowJuri_Load(object sender, EventArgs e)
{
            int number = 1;
            foreach (int i in Form1.JuriList)
            {
                User user = DBConst.model.User.Find(i);
                UserControl1 userContro = new UserControl1();
                userContro.Fill(user, number);
                flowLayoutPanel1.Controls.Add(userContro);
            }
        }
    }
}
