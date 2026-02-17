using CommunityToolkit.Mvvm.ComponentModel;
using MyExam.Desktop.Repos;


namespace MyExam.Desktop.ViewModels
{
    public partial class StatisticsViewModel : ObservableObject
    {
       
        private readonly RestaurantsRepo _repos = new RestaurantsRepo();

        [ObservableProperty]
        private string countText;

        [ObservableProperty]
        private string countAboveText;

        [ObservableProperty]
        private string countBelowText;

        [ObservableProperty]
        private string countAnnaText;

        [ObservableProperty]
        private string countGaborText;

        [ObservableProperty]
        private string countKozottiText;

        [ObservableProperty]
        private string countLaszloText;

        public StatisticsViewModel()
        {
            CountText = $"{_repos.Count()} darab étterem van az adatbázisban.";
            CountAboveText = $"{_repos.CountAbove()} darab étteremnek nagyobb a bevétele 25000-nél.";
            CountBelowText = $"{_repos.CountBelow()} a teljes bevétele azoknak az éttermeknek, amelyek 20000-nél kevesebbet teljesítettek.";
            CountAnnaText = $"Nagy Anna legjobb bevétele: {_repos.CountAnna()}";
            CountGaborText = $"Kiss Gábor legrosszabb bevétele: {_repos.CountGabor()}";
            CountKozottiText = $"20000 és 40000 közötti bevételű éttermek száma: {_repos.CountKozotti()}";
            CountLaszloText = $"Szabó László összbevétele: {_repos.CountLaszlo()}";
        }
    }
}
