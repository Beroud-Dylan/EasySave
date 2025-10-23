using System.Windows.Input;
using Front_WPF.Logics.Classes.Extensions.MVVM;

namespace Front_WPF.Pages.Parameters
{
    public class SoftwareDisplayClass : ViewModel, IEquatable<SoftwareDisplayClass>
    {
        private string name = "";
        public string Name
        {
            get => name;
            set
            {
                SetProperty(ref name, value);
            }
        }

        public ICommand DeleteCommand { get; set; }

        public SoftwareDisplayClass(Action<SoftwareDisplayClass> deleteAction)
        {
            DeleteCommand = new RelayCommand(_ => deleteAction(this));
        }

        public SoftwareDisplayClass(string name, Action<SoftwareDisplayClass> deleteAction)
        {
            Name = name;
            DeleteCommand = new RelayCommand(_ => deleteAction(this));
        }

        public bool Equals(SoftwareDisplayClass other) => other != null && Name == other.Name;

        public override bool Equals(object obj) => Equals(obj as SoftwareDisplayClass);

        public override int GetHashCode() => Name?.GetHashCode() ?? 0;
    }
}
