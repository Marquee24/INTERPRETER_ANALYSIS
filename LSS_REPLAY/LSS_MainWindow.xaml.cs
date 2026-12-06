using Microsoft.Win32;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LSS_REPLAY
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class LSS_MainWindow : Window
    {
        public static string DownloadedDataFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LSS_Replay_Files\\Downloaded_Data");
        public static string analysisLogFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Analysis_Folder\\");
        public static string LSS_fileName = "LSS_V37";
        public static string analysisLogFilePath = null;
        public static string analysis_UerName = "";
        public static string analysisUserNamesFileName = "";
        public static Dictionary<string, string> userNamesDict_AnalysisLog = new Dictionary<string, string>();
        public static List<string> enteredUserNames = new List<string>();
        public static List<AnalysisLogEntry_LSS> AnalysisLogs { get; set; } = new List<AnalysisLogEntry_LSS>();
        public static string analysisUserNamesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AnalysisLog_UserNames\\");

        public LSS_MainWindow()
        {
            InitializeComponent();
        }

        private void Type1Data_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = DownloadedDataFolder,
                //Filter = "Csv files",
                Title = "Select CSV File"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                Select_LSSReplayFile.Type1_File = openFileDialog.FileName;
            }
        }

        private void Type2Data_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = DownloadedDataFolder,
                //Filter = "Csv files",
                Title = "Select CSV File"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                Select_LSSReplayFile.Type2_File = openFileDialog.FileName;
            }
        }

        private void ReplayLSS_Click(object sender, RoutedEventArgs e)
        {

        }
    }

    public class Select_LSSReplayFile
    {
        public static string Type1_File { get; set; }
        public static string Type2_File { get; set; }
    }
    public class AnalysisLogEntry_LSS
    {
        public string analysisLog_File { get; set; }
        public string analysisLog { get; set; }

        public AnalysisLogEntry_LSS(string analysisFile, string analysisLog)
        {
            this.analysisLog_File = analysisFile;
            this.analysisLog = analysisLog;
        }
    }
}