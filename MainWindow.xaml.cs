using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Dashboard
{
    public partial class MainWindow : Window
    {


        // Скрыть все страницы
        private void HideAllViews()
        {
            ViewDashboard.Visibility = Visibility.Collapsed;
            ViewGrafiki.Visibility = Visibility.Collapsed;
            ViewTrevogi.Visibility = Visibility.Collapsed;
            ViewOtoplenie.Visibility = Visibility.Collapsed;
            ViewGVS.Visibility = Visibility.Collapsed;
            ViewDavlenie.Visibility = Visibility.Collapsed;
            ViewNastroyki.Visibility = Visibility.Collapsed;
            ViewJurnal.Visibility = Visibility.Collapsed;
        }

        // Дашборд
        private void Nav_Dashboard(object sender, RoutedEventArgs e)
        {
            HideAllViews();

            ViewDashboard.Visibility = Visibility.Visible;

            PageTitle.Text = "Статус системы";
            PageSub.Text = "Обновляется каждые 2 секунды";
        }

        // Графики
        private void Nav_Grafiki(object sender, RoutedEventArgs e)
        {
            HideAllViews();

            ViewGrafiki.Visibility = Visibility.Visible;

            PageTitle.Text = "Графики";
            PageSub.Text = "Мониторинг параметров";
        }

        // Тревоги
        private void Nav_Trevogi(object sender, RoutedEventArgs e)
        {
            HideAllViews();

            ViewTrevogi.Visibility = Visibility.Visible;

            PageTitle.Text = "Тревоги";
            PageSub.Text = "Состояние системы";
        }

        // Отопление
        private void Nav_Otoplenie(object sender, RoutedEventArgs e)
        {
            HideAllViews();

            ViewOtoplenie.Visibility = Visibility.Visible;

            PageTitle.Text = "Отопление";
            PageSub.Text = "Контур отопления";
        }

        // ГВС
        private void Nav_GVS(object sender, RoutedEventArgs e)
        {
            HideAllViews();

            ViewGVS.Visibility = Visibility.Visible;

            PageTitle.Text = "ГВС";
            PageSub.Text = "Горячее водоснабжение";
        }

        // Давление
        private void Nav_Davlenie(object sender, RoutedEventArgs e)
        {
            HideAllViews();

            ViewDavlenie.Visibility = Visibility.Visible;

            PageTitle.Text = "Давление";
            PageSub.Text = "Контроль давления";
        }

        // Настройки
        private void Nav_Nastroyki(object sender, RoutedEventArgs e)
        {
            HideAllViews();

            ViewNastroyki.Visibility = Visibility.Visible;

            PageTitle.Text = "Настройки";
            PageSub.Text = "Параметры системы";
        }

        // Журнал
        private void Nav_Jurnal(object sender, RoutedEventArgs e)
        {
            HideAllViews();

            ViewJurnal.Visibility = Visibility.Visible;

            PageTitle.Text = "Журнал";
            PageSub.Text = "История событий";
        }
    }
}




namespace Dashboard
{
    public partial class MainWindow : Window
    {
        private MainViewModel vm = new MainViewModel();
        private SensorSimulator sensor = new SensorSimulator();
        private Analyzer analyzer = new Analyzer();
        private Predictor predictor = new Predictor();
        private RecommendationEngine recommender = new RecommendationEngine();
        private List<SensorData> history = new List<SensorData>();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = vm;
            StartSystem();
        }
        private async void StartSystem()
        {
            while (true)
            {
                var data = sensor.Generate();
                history.Add(data);
                var analysis = analyzer.Analyze(data);
                var risk = predictor.IsRiskIncreasing(history);
                var recs = recommender.GetRecommendations(analysis, risk);
                vm.Data = data;
                vm.Status = analysis.Message;
                vm.Recommendations = recs;
                await Task.Delay(2000);
            }
        }
        private void ListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
        }
    }
}