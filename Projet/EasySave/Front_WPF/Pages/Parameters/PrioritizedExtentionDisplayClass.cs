using System;
using System.Collections.Generic;
using System.Linq;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using System.Windows.Input;

namespace Front_WPF.Pages.Parameters
{
    public class PrioritizedExtentionDisplayClass : ViewModel, IEquatable<PrioritizedExtentionDisplayClass>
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

        public PrioritizedExtentionDisplayClass(Action<PrioritizedExtentionDisplayClass> deleteAction)
        {
            DeleteCommand = new RelayCommand(_ => deleteAction(this));
        }

        public PrioritizedExtentionDisplayClass(string extention, Action<PrioritizedExtentionDisplayClass> deleteAction)
        {
            Extention = extention;
            DeleteCommand = new RelayCommand(_ => deleteAction(this));
        }

        public bool Equals(PrioritizedExtentionDisplayClass other) => other != null && extention == other.extention;
        public override bool Equals(object obj) => Equals(obj as PrioritizedExtentionDisplayClass);
        public override int GetHashCode() => extention?.GetHashCode() ?? 0;
    }
}
