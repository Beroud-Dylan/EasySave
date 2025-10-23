using System.Collections.ObjectModel;

namespace Graphics.Logics.Classes.Extensions
{
    public static class ListExtensions
    {
        public static ObservableCollection<T> ToObservableCollection<T>(this List<T> list)
        {
            if (list == null)
            {
                return new ObservableCollection<T>();
            }

            else
            {
                return new ObservableCollection<T>(list);
            }
        }

        public static ObservableCollection<T> ToObservableCollection<T>(this IEnumerable<T> list)
        {
            if (list == null)
            {
                return new ObservableCollection<T>();
            }

            else
            {
                return new ObservableCollection<T>(list);
            }
        }
    }
}
