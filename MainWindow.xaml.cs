using System.Windows;
using pr9.Classes;

namespace pr9
{
    public partial class MainWindow : Window
    {
        Knight knight = new Knight();
        Knight light = new LightKnight();
        Knight heavy = new HeavyKnight();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            knight.TakeDamage(20);
            health1.Content = "Жизни: " + knight.Health;
            CheckGameOver();
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            light.TakeDamage(20);
            health2.Content = "Жизни: " + light.Health;
            CheckGameOver();
        }

        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            heavy.TakeDamage(20);
            health3.Content = "Жизни: " + heavy.Health;
            CheckGameOver();
        }

        private void CheckGameOver()
        {
            if (knight.Health == 0 && light.Health == 0 && heavy.Health == 0)
            {
                MessageBox.Show(this, "Игра окончена!", "pr9", MessageBoxButton.OK);
                Close();
            }
        }
    }
}
