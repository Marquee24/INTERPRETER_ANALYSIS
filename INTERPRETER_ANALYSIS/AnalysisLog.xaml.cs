using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace INTERPRETER_ANALYSIS
{
    /// <summary>
    /// Interaction logic for AnalysisLog.xaml
    /// </summary>
    public partial class AnalysisLog : Window
    {
        public static string deleteUsername = "";

        public AnalysisLog()
        {
            InitializeComponent();
            analysisLogText.Text = "";
            foreach (var log in Start_Analysis_Page.AnalysisLogs)
            {
                analysisLogText.Text += log.analysisLog + "\n";
            }
            analysisLogUserName.Text = Start_Analysis_Page.analysis_UerName;
            if (Start_Analysis_Page.milFileLoaded)
            {
                analysisLogFileName.Text = Start_Analysis_Page.eventLogFileName_Mil;
            }
            else if (Start_Analysis_Page.arincFileLoaded)
            {
                analysisLogFileName.Text = Start_Analysis_Page.eventLogFileName_Arinc;
            }
            else if ((Configure_Analysis.NvRamDataLoaded))
            {
                analysisLogFileName.Text = Start_Analysis_Page.eventLogFileName_NvRam;
            }
        }

        private void AnalysisLog_CLick(object sender, RoutedEventArgs e)
        {
            Start_Analysis_Page.AnalysisLogs.Clear();
            Start_Analysis_Page.AnalysisLogs.Add(new AnalysisLogEntry
            (
                Start_Analysis_Page.analysisLogFilePath,
                analysisLogText.Text
            ));
            {
                var lines = new List<string>();
                //lines.Add(Configure_Analysis.eventLogFileName_Mil + "_Analysis_Log");

                foreach (var log in Start_Analysis_Page.AnalysisLogs)
                {
                    lines.Add($"{log.analysisLog}");
                }

                File.WriteAllLines(Start_Analysis_Page.analysisLogFilePath, lines);
            }
            this.Close();
        }
        private void AnalysisLogText_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            //bool analysisTextChanged = false;
            //string analysisFile = Configure_Analysis.previousAnalysisLogFile;
            //string default_input = "";

            //foreach (var logs in Configure_Analysis.AnalysisLogs)
            //{
            //    if (analysisFile == logs.analysisLog_File)
            //    {
            //        //logs[time] = input;
            //        default_input = logs.analysisLog;
            //    }
            //}

            //previousValue = default_input;
            //analysisLogInput = analysisLogText.Text;
            //if (Configure_Analysis.AnalysisLogs.Count > 0)
            //{

            //    foreach (var logs in Configure_Analysis.AnalysisLogs)
            //    {
            //        if (analysisFile == logs.analysisLog_File)
            //        {
            //            //logs[time] = input;
            //            if (analysisLogInput == "")
            //            {
            //                logs.analysisLog = previousValue;
            //            }
            //            else
            //            {

            //                logs.analysisLog = analysisLogInput;
            //            }
            //            analysisTextChanged = true;
            //        }
            //    }
            //}
            //if (!analysisTextChanged)
            //{
            //    Configure_Analysis.AnalysisLogs.Add(new AnalysisLogEntry
            //    (
            //         Configure_Analysis.previousAnalysisLogFile,
            //         analysisLogInput
            //    ));
            //}

        }

        private void AnalysisLog_Click1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void AnalysisLogUserName_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }

        private void Remove_CLick(object sender, RoutedEventArgs e)
        {
            Start_Analysis_Page.userNamesDict_AnalysisLog.Clear();
            deleteUsername = analysisLogUserName.Text.ToString();
            Start_Analysis_Page.enteredUserNames = Start_Analysis_Page.AnalysisLogs_UserNames(Start_Analysis_Page.analysisUserNamesFileName);
            for (int i = 0; i < Start_Analysis_Page.enteredUserNames.Count; i++)
            {
                if (Start_Analysis_Page.enteredUserNames[i] == deleteUsername)
                {
                    Start_Analysis_Page.enteredUserNames.RemoveAt(i);
                }
            }
            if (Start_Analysis_Page.enteredUserNames.Count == 0)
            {
                Start_Analysis_Page.enteredUserNames.Add("");
            }
            for (int i = 0; i < Start_Analysis_Page.enteredUserNames.Count; i++)
            {
                //if (!string.IsNullOrWhiteSpace(Configure_Analysis.enteredUserNames[i]))
                {
                    if (!Start_Analysis_Page.userNamesDict_AnalysisLog.ContainsKey(Start_Analysis_Page.enteredUserNames[i]))
                    {
                        Start_Analysis_Page.userNamesDict_AnalysisLog[Start_Analysis_Page.enteredUserNames[i]] = Start_Analysis_Page.enteredUserNames[i];
                        using (StreamWriter writer = new StreamWriter(Start_Analysis_Page.analysisUserNamesFileName))
                        {
                            writer.WriteLine($"{Start_Analysis_Page.enteredUserNames[i]}");
                        }
                    }
                }
            }
            this.Close();
        }

    }
}
