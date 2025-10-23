using Services;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;


namespace Front_WPF.Logics.Classes.Extensions.MVVM
{
    /// <summary>
    /// Class used to encapsulate the function of a class for a viewmodel.
    /// </summary>
    public class ViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        // Gestion des opération asynchrones
        private CancellationTokenSource cancelTokenSource = new CancellationTokenSource();
        protected CancellationTokenSource CancelTokenSource => cancelTokenSource;

        private bool is_asynchronous_process_executing = false;
        public bool IS_ASYNCHRONOUS_PROCESS_EXECUTING
        {
            get => is_asynchronous_process_executing;
            set
            {
                SetProperty(ref is_asynchronous_process_executing, value);

                // We start the timer
                if (is_asynchronous_process_executing)
                {
                    timer.Start();
                }
                else
                {
                    timer.Stop();
                }
            }
        }
        private string waitLoadingText;
        public string WaitLoadingText
        {
            get => waitLoadingText;
            set => SetProperty(ref waitLoadingText, value);
        }
        private int dotCount = 0;
        private readonly DispatcherTimer timer;

        public ViewModel()
        {
            // We subscribe to the events
            Translator.OnLanguageModifiedEvent += OnTranslationUpdatedFunction;
            SharedDataBetweenWindows.OnTabChangedEvent += OnTabChanged;
            SharedDataBetweenWindows.OnMainWindowClosedEvent += OnMainWindowClosed;

            // We create an annulation token
            cancelTokenSource = new CancellationTokenSource();

            // We set the timer for the text animation
            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(350)
            };
            timer.Tick += OnTimerTick;
        }

        /// <summary>
        /// Function called each "tick" to change the loading text.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnTimerTick(object sender, EventArgs e)
        {
            // 0 to 3 points cycle
            dotCount = (dotCount + 1) % 4;
            WaitLoadingText = Translator.GetWordFromTranslation("loading-text") + new string('.', dotCount);
        }

        #region Navigation
        protected virtual void OnTabChanged(TabIndexMap tabIndex) { }

        protected virtual void CloseWindows() { }
        protected void OnMainWindowClosed()
        {
            // We cancel every operations.
            CancelTokenSource.Cancel();
            
            // We close all the windows
            CloseWindows();

            // We unsubscribe to the events
            Translator.OnLanguageModifiedEvent -= OnTranslationUpdatedFunction;
            SharedDataBetweenWindows.OnTabChangedEvent -= OnTabChanged;
            SharedDataBetweenWindows.OnMainWindowClosedEvent -= OnMainWindowClosed;
        }
        #endregion

        #region UI Update
        /// <summary>
        /// Function used to set a property and notify whether or not the value has been changed.
        /// </summary>
        /// <typeparam name="T">The type of the property.</typeparam>
        /// <param name="field">The reference to the field which contain the property.</param>
        /// <param name="value">New value to assign.</param>
        /// <param name="propertyName">Name of the property (automatically assigned)</param>
        /// <returns>Returns true if the value has changed.</returns>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
            {
                return false;
            }

            field = value;
            OnPropertyChanged(propertyName);

            // If the new value is an ObservableCollection, subscribe to the changes
            if (value is ObservableCollection<T> newCollection)
            {
                newCollection.CollectionChanged += OnCollectionChanged;
            }

            // If the old value is an ObservableCollection, unsubscribe to the changes
            if (field is ObservableCollection<T> oldCollection)
            {
                oldCollection.CollectionChanged -= OnCollectionChanged;
            }

            return true;
        }

        /// <summary>
        /// Function used to launch the PropertyChanged event manually.
        /// </summary>
        /// <param name="propertyName">Name of the property that changed.</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            CommandManager.InvalidateRequerySuggested();
        }

        /// <summary>
        /// Function used to handle the changes in an observable collection.
        /// </summary>
        /// <param name="sender">The collection that has changed.</param>
        /// <param name="e">Details of the changes.</param>
        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(sender));
        }
        #endregion

        #region Translation Update
        /// <summary>
        /// Function overrided by the class so that it's called normally when the translation has been updated.
        /// </summary>
        protected virtual void OnTranslationUpdatedFunction()
        {

        }
        #endregion
    }
}
