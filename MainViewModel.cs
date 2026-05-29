using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;















































































namespace Dashboard
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private SensorData _data;
        private string _status;
        private List<string> _recommendations;
        public SensorData Data
        {
            get => _data;
            set { _data = value; OnPropertyChanged(); }
        }
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }
        public List<string> Recommendations
        {
            get => _recommendations;
            set { _recommendations = value; OnPropertyChanged(); }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}