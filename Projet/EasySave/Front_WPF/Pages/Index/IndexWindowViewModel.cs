using Front_WPF.Logics;
using Front_WPF.Logics.Classes.Extensions.MVVM;
using Kernel.State;
using Services;
using System.Net.Sockets;
using System.Windows.Input;
using WebSocketServerNamespace;

namespace Front_WPF.Pages.Index
{
    public class IndexWindowViewModel : ViewModel
    {
        #region Variables
        private string sidebarControllerText = "⮜";
        public string SidebarControllerText
        {
            get => sidebarControllerText;
            set => SetProperty(ref sidebarControllerText, value);
        }

        private bool shouldActivateRightFrame = true;
        private int selectedTabIndex = 0;
        public int SelectedTabIndex
        {
            get => selectedTabIndex;
            set
            {
                SetProperty(ref selectedTabIndex, value);
                if (shouldActivateRightFrame)
                {
                    ActivateRightFrame((TabIndexMap)SelectedTabIndex);
                }
            }
        }

        private bool frameOverviewVisible = false;
        public bool FrameOverviewVisible
        {
            get => frameOverviewVisible;
            set => SetProperty(ref frameOverviewVisible, value);
        }
        private string textOverviewTab;
        public string TextOverviewTab
        {
            get => textOverviewTab;
            set => SetProperty(ref textOverviewTab, value);
        }

        private bool frameSaveWorkHandlerVisible = false;
        public bool FrameSaveWorkHandlerVisible
        {
            get => frameSaveWorkHandlerVisible;
            set => SetProperty(ref frameSaveWorkHandlerVisible, value);
        }
        private string textSaveWorkHandlerTab;
        public string TextSaveWorkHandlerTab
        {
            get => textSaveWorkHandlerTab;
            set => SetProperty(ref textSaveWorkHandlerTab, value);
        }

        private bool frameSaveLauncherVisible = false;
        public bool FrameSaveLauncherVisible
        {
            get => frameSaveLauncherVisible;
            set => SetProperty(ref frameSaveLauncherVisible, value);
        }
        private string textSaveLauncherTab;
        public string TextSaveLauncherTab
        {
            get => textSaveLauncherTab;
            set => SetProperty(ref textSaveLauncherTab, value);
        }

        private bool frameParametersVisible = false;
        public bool FrameParametersVisible
        {
            get => frameParametersVisible;
            set => SetProperty(ref frameParametersVisible, value);
        }
        private string textParametersTab;
        public string TextParametersTab
        {
            get => textParametersTab;
            set => SetProperty(ref textParametersTab, value);
        }
        #endregion

        #region Commands
        public ICommand OpenSideBarCommand { get; set; }
        private bool isSidebarOpen = true;

        public delegate void OnSideBarChanged(bool isOpen);
        public event OnSideBarChanged OnSideBarChangedFunctions;
        #endregion

        public IndexWindowViewModel()
        {
            // We set the commands
            OpenSideBarCommand = new RelayCommand(OpenSideBar);
            SharedDataBetweenWindows.OnTabChangedEvent += ActivateRightFrameFromOtherTabs;

            // We initialize the values
            SelectedTabIndex = 0;
            OnTranslationUpdatedFunction();

            // We try to start the web server
            SocketProcessHandler.Init();
            SocketHandler.LaunchServer();

            // We initialize static classes
            ProcessWatcher.Init();
        }

        protected override void OnTranslationUpdatedFunction()
        {
            TextOverviewTab = Translator.GetWordFromTranslation("main-window-overview-tab-name");
            TextSaveWorkHandlerTab = Translator.GetWordFromTranslation("main-window-save-work-handler-tab-name");
            TextSaveLauncherTab = Translator.GetWordFromTranslation("main-window-save-launcher-tab-name");
            TextParametersTab = Translator.GetWordFromTranslation("main-window-parameters-tab-name");
        }
        protected override void CloseWindows()
        {
            SharedDataBetweenWindows.OnTabChangedEvent -= ActivateRightFrameFromOtherTabs;
            SocketProcessHandler.Destroy();
            ProcessWatcher.Destroy();
        }

        private void OpenSideBar(object obj)
        {
            // We set the sidebar's state
            isSidebarOpen = !isSidebarOpen;

            // We modify the texts depending on whether or not we open or close the sidebar
            SidebarControllerText = isSidebarOpen ? "⮜" : "⮞";

            // We call the event to trigger the animation
            OnSideBarChangedFunctions?.Invoke(isSidebarOpen);
        }


        private void ChangeTabCore(TabIndexMap selectedTabIndex)
        {
            // We disable every frame by default
            FrameOverviewVisible = false;
            FrameSaveWorkHandlerVisible = false;
            FrameSaveLauncherVisible = false;
            FrameParametersVisible = false;

            // Depending on the selected tab, we enable the right one
            switch (selectedTabIndex)
            {
                case TabIndexMap.Overview:
                    FrameOverviewVisible = true;
                    break;
                case TabIndexMap.SaveWorkHandler:
                    FrameSaveWorkHandlerVisible = true;
                    break;
                case TabIndexMap.SaveLauncher:
                    FrameSaveLauncherVisible = true;
                    break;
                case TabIndexMap.Parameters:
                    FrameParametersVisible = true;
                    break;
                default:
                    FrameOverviewVisible = true;
                    LogHandler.WriteInLog(string.Format(Translator.GetWordFromTranslation("main-window-change-tab-warn"), (int)selectedTabIndex));
                    break;
            }
        }
        private void ActivateRightFrameFromOtherTabs(TabIndexMap selectedTabIndex)
        {
            // We change the selection
            shouldActivateRightFrame = false;
            SelectedTabIndex = (int)selectedTabIndex;
            ChangeTabCore(selectedTabIndex);
            shouldActivateRightFrame = true;
        }
        private void ActivateRightFrame(TabIndexMap selectedTabIndex)
        {
            // We change the selection
            ChangeTabCore(selectedTabIndex);
            SharedDataBetweenWindows.ChangeTab(selectedTabIndex);
        }
    }
}
