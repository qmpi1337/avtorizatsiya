using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AUT_BD.Aut;
namespace AUT_BD
{
    public partial class FormAuthorization : Form
    {
        public FormAuthorization()
        {
            InitializeComponent();
        }

        private void FormAuthorization_Load(object sender, EventArgs e)
        {

        }
        public static Users Enter_User;
        private void EnterButton_Click(object sender, EventArgs e)
        {
            Enter_User = null;
            Model1 model1 = new Model1(); 
            //nowcx пользователя по логину и паролю
            Enter_User = model1.Users.FirstOrDefault(x => x.Login == LoginTextBox.Text && x.Password == PasswordTextBox.Text);
            if (Enter_User != null) 
            {
                switch (Enter_User.RoleID)//переход по формам в зависимости от роли
                {
                    case 1:
                        FormManager formManager = new FormManager();
                        formManager.ShowDialog();
                        break;
                    case 2:
                        FormSeller formSelter = new FormSeller();
                        formSelter.ShowDialog();
                        break;
                    case 3:
                        FormDirector formDirector = new FormDirector();
                        formDirector.ShowDialog();
                        break;
                        default: throw new Exception("Роль не найдена!");
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LoginTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void PasswordTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
