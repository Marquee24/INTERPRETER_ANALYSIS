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
using LSS_REPLAY;

namespace INTERPRETER_ANALYSIS
{
    
    public partial class MainWindow : Window
    {
        public static string ConfigureSchemaFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configure_ICD_Headers\\");

        public MainWindow()
        {
            InitializeComponent();
        }

        private void InterpreterSoftware_Click(object sender, RoutedEventArgs e)
        {
            Analysis_Tool analysisToolWin = new Analysis_Tool();
            analysisToolWin.Show();

            this.Close();
        }

        private void ReplayLSS_Click(object sender, RoutedEventArgs e)
        {
            //LSS_Replay_UC.previousEventsLogFile = LSS_Replay_UC.getEventLog_FileName(LSS_MainWindow.LSS_fileName);

            LSS_MainWindow lssReplayWin = new LSS_MainWindow();
            lssReplayWin.Show();
            //LSS_Replay lssReplayWin = new LSS_Replay();
            //lssReplayWin.Show();
        }
    }
}