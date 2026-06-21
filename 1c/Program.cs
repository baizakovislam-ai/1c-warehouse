using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1c
{

    // реализована:
    // Создание БД
    // Создание таблиц
    // регистрация

    // осталось реализовать:
    // умных помощников
    // Добавление/удаление(перемещение) товара
    // Редактирование информации о товаре


    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string serverName = "localhost\\SQLEXPRESS"; 
            Class_DBHelper.EnsureWarehouseDatabaseExists(serverName);

            string connection = $"Data Source={serverName};Initial Catalog=warehouse;Integrated Security=True;";

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form_StartMenu(connection));
        }
    }
}
