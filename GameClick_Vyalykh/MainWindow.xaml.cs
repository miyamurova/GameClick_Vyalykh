using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;


namespace GameClick_Vyalykh
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer dispatcherTimer = new DispatcherTimer();
        Random rnd = new Random();
        public Classes.PersonInfo Player = new Classes.PersonInfo("Student", 100, 10, 1, 95, 0, 5);
        public List<Classes.PersonInfo> Enemys = new List<Classes.PersonInfo>();
        public Classes.PersonInfo Enemy;
        public MainWindow()
        {
            InitializeComponent();
            UserInfoPlayer();
            Enemys.Add(new Classes.PersonInfo("Название врага №1", 100, 20, 1, 15, 5, 20));
            Enemys.Add(new Classes.PersonInfo("Название врага №2", 20, 5, 1, 5, 2, 5));
            Enemys.Add(new Classes.PersonInfo("Название врага №3", 50, 3, 1, 10, 10, 15));
            //Задаем настройки для таймера
            dispatcherTimer.Tick += AttackPlayer;
            //Задаем интервал с которым выполняется таймер
            dispatcherTimer.Interval = new System.TimeSpan(0, 0, 10);
            //Запускаем таймер
            dispatcherTimer.Start();
            //Вызываем метод выбора случайного противника
            SelectEnemy();
        }
        /// <summary> Метод случайного противника
        public void SelectEnemy()
        {
            int Id = rnd.Next(0, Enemys.Count);
            Enemy = new Classes.PersonInfo(
                Enemys[Id].Name,
                Enemys[Id].Health,
                Enemys[Id].Armor,
                Enemys[Id].Level,
                Enemys[Id].Glasses,
                Enemys[Id].Money,
                Enemys[Id].Damage);
            emptyImage.Source = new BitmapImage(new Uri($"Image/monstr_{Id}.png", UriKind.Relative));
            emptyHealth.Content = "Жизненные показатели: " + Enemy.Health;
            emptyArmor.Content = "Броня: " + Enemy.Armor;

        }
        /// <summary> Метод который наносит периодический урон игроку
        private void AttackPlayer(object sender, EventArgs e)
        {
            //Наносим урон в процентном соотношении имеющейся брони
            Player.Health -= Convert.ToInt32(Enemy.Damage * 100f / (100f - Player.Armor));
            //Обновляем характеристики персонажа
            UserInfoPlayer();
            if (Player.Health <= 0)
            {
                dispatcherTimer.Stop();
                MessageBox.Show("Вы проиграли!");
                this.Close();
            }
        }
        /// <summary> Метод, который наносит периодический урон врагу
        public void UserInfoPlayer()
        {
            // Если уровень персонажа больше чем 100 * уровень персонажа
            if (Player.Glasses >= 100 * Player.Level)
            {
                // Увеличиваем уровень на 1
                Player.Level++;
                // Обновляем очки уровня
                Player.Glasses = 0;
                // Увеличиваем здоровье на 100
                Player.Health += 100;
                // Увеличиваем урон на 1
                Player.Damage++;
                // Увеличиваем броню на 1
                Player.Armor++;
                if (Player.Gold < 20)
                {
                    Player.Gold += 5;
                }
            }

            // выводим данные на экран
            playerHealth.Content = "Жизненные показатели: " + Player.Health;
            playerArmor.Content = "Броня: " + Player.Armor;
            playerLevel.Content = "Уровень: " + Player.Level;
            playerGlasses.Content = "Опыт: " + Player.Glasses;
            playerMoney.Content = "Монеты: " + Player.Money + " (Бонус: +" + Player.Gold + "%)";

        }

        private void AttackEnemy(object sender, MouseButtonEventArgs e)
        {
            Enemy.Health -= Convert.ToInt32(Player.Damage * 100f / (100f - Enemy.Armor));
            if (Enemy.Health <= 0)
            {
                Player.Glasses += Enemy.Glasses;
                Player.Money += Enemy.Money + (Enemy.Money * Player.Gold / 100);
                UserInfoPlayer();
                SelectEnemy();
            }
            else
            {
                emptyHealth.Content = "Жизненные показатели: " + Enemy.Health;
                emptyArmor.Content = "Броня: " + Enemy.Armor;
            }


        }

    }
}
