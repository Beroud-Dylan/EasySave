using Kernel.Settings;
using Services;
using System.Diagnostics;
using System.Management;

namespace Front_WPF.Logics
{
    public static class ProcessWatcher
    {
        public static event Action OnWorkProcessDetected;
        public static event Action OnWorkProcessStopDetected;

        private static ManagementEventWatcher watcher;
        private static ManagementEventWatcher stopWatcher;

        private static bool isInit = false;
        private static bool isDestroyed = false;
        private static bool isAnyWorkProcessActive = false;

        static ProcessWatcher()
        {
            Init();
        }

        public static void Init()
        {
            try
            {
                if (!isInit && !isDestroyed)
                {
                    // We check the running processes
                    CheckRunningProcesses();

                    // We start to listen to processes
                    string queryString = "SELECT * FROM Win32_ProcessStartTrace";
                    watcher = new ManagementEventWatcher(new WqlEventQuery(queryString));
                    watcher.EventArrived += OnNewProcessCreated;
                    watcher.Start();

                    string stopQueryString = "SELECT * FROM Win32_ProcessStopTrace";
                    stopWatcher = new ManagementEventWatcher(new WqlEventQuery(stopQueryString));
                    stopWatcher.EventArrived += OnProcessStopped;
                    stopWatcher.Start();

                    isInit = true;
                }
            }
            catch (Exception ex)
            {
                LogHandler.WriteInLog(ex.Message, LogLevel.ERROR);
            }
        }

        public static void Destroy()
        {
            if (isInit && !isDestroyed)
            {
                watcher.EventArrived -= OnNewProcessCreated;
                watcher.Stop();

                stopWatcher.EventArrived -= OnProcessStopped;
                stopWatcher.Stop();

                isDestroyed = true;
            }
        }

        /// <summary>
        /// Function used to check if the running processes contain process to detect.
        /// </summary>
        private static void CheckRunningProcesses()
        {
            // We copy the list of process to watch from the settings
            List<string> processToWatch = new List<string>(AppSettings.Settings.CustomCompanySoftware);
            bool anyProcessActive = false;

            foreach (var process in Process.GetProcesses())
            {
                // If any process from the list is launched, we must trigger the event (ONCE)
                if (processToWatch.Contains(process.ProcessName.ToLower()))
                {
                    anyProcessActive = true;
                    break;
                }
            }

            // If a work process was found running and no event has been triggered, activate the event
            if (anyProcessActive && !isAnyWorkProcessActive)
            {
                isAnyWorkProcessActive = true;
                OnWorkProcessDetected?.Invoke();
            }
            // If no work process is running and an event hasn't been triggered, deactivate the event
            else if (!anyProcessActive && isAnyWorkProcessActive)
            {
                isAnyWorkProcessActive = false;
                OnWorkProcessStopDetected?.Invoke();
            }
        }

        /// <summary>
        /// Function called whenever a new process is launched.
        /// </summary>
        private static void OnNewProcessCreated(object sender, EventArrivedEventArgs e)
        {
            CheckRunningProcesses();
        }
        /// <summary>
        /// Function called whenever a process is stopped.
        /// </summary>
        private static void OnProcessStopped(object sender, EventArrivedEventArgs e)
        {
            CheckRunningProcesses();
        }
    }
}
