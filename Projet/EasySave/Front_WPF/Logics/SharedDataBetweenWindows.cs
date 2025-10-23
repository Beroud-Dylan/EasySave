namespace Front_WPF.Logics
{
    public enum TabIndexMap
    {
        Overview = 0,
        SaveWorkHandler = 1,
        SaveLauncher = 2,
        Parameters = 3,
    }

    public static class SharedDataBetweenWindows
    {
        // Windows handling
        public delegate void OnMainWindowClosed();
        public static event OnMainWindowClosed OnMainWindowClosedEvent;

        // Tab Handling
        public delegate void OnTabChanged(TabIndexMap tabID);
        public static event OnTabChanged OnTabChangedEvent;

        /// <summary>
        /// Function used to reset information shared between windows.
        /// </summary>
        public static void Reset()
        {

        }

        /// <summary>
        /// Function called when the main window is being closed.
        /// </summary>
        public static void CloseMainWindow()
        {
            Reset();
            OnMainWindowClosedEvent?.Invoke();
        }

        /// <summary>
        /// Function used to change the current tab in the main menu.
        /// </summary>
        /// <param name="index">Index of the tap to which we're going.</param>
        public static void ChangeTab(int index)
        {
            OnTabChangedEvent?.Invoke((TabIndexMap)index);
        }
        /// <summary>
        /// Function used to change the current tab in the main menu.
        /// </summary>
        /// <param name="index">Index of the tap to which we're going.</param>
        public static void ChangeTab(TabIndexMap index)
        {
            OnTabChangedEvent?.Invoke(index);
        }
    }
}
