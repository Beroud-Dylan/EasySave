using Front_WPF.Logics.Classes.Extensions.MVVM;
using System.Windows.Input;

namespace Front_WPF.Pages.Parameters
{
    public class EncryptedExtentionDisplayClass : ViewModel, IEquatable<EncryptedExtentionDisplayClass>
    {
        private string extention = "";
        public string Extention
        {
            get => extention;
            set
            {
                SetProperty(ref extention, value);
            }
        }

        public ICommand DeleteCommand { get; set; }

        public EncryptedExtentionDisplayClass(Action<EncryptedExtentionDisplayClass> deleteAction)
        {
            DeleteCommand = new RelayCommand(_ => deleteAction(this));
        }

        public EncryptedExtentionDisplayClass(string extention, Action<EncryptedExtentionDisplayClass> deleteAction)
        {
            Extention = extention;
            DeleteCommand = new RelayCommand(_ => deleteAction(this));
        }

        public bool Equals(EncryptedExtentionDisplayClass other) => other != null && extention == other.extention;

        public override bool Equals(object obj) => Equals(obj as EncryptedExtentionDisplayClass);

        public override int GetHashCode() => extention?.GetHashCode() ?? 0;
    }
}
