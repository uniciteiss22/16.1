using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace _16._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                lblMessage.Text = "Введите ФИО!";
                return;
            }

            if (!IsValidEmail(email))
            {
                lblMessage.Text = "Неверный email!";
                return;
            }

            if (password != confirmPassword)
            {
                lblMessage.Text = "Пароли не совпадают!";
                return;
            }

            if (password.Length < 4)
            {
                lblMessage.Text = "Пароль слишком короткий!";
                return;
            }

            lblMessage.Text = "Регистрация успешна!";
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            lblMessage.Text = "";
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

    }
}