using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
using LSS_REPLAY;

namespace INTERPRETER_ANALYSIS
{
    enum ParameterICDSchema { INTERFACE = 0, SID, SOURCE, DESTINATION, REG_SA_LABEL, PARAM, PARAMETERS, START_BIT, WIDTH, SSM_TYPE, LSB, MINVAL, MAXVAL, MSB, DEFVAL, UNIT, KGU_CARDNUM, KGU_CHNUM, UUT_CARDNUM, UUT_CHNUM, Vmin, Vmax, ENCODING_DATATYPE, OFFSET_MEM, REFERENCES, DATATYPE, DESIGNATION, SNTs, RPKM, Refresh_Rate, DESCRIPTION }

    public partial class Start_Analysis_Page : Window
    { //public static string icdKnownFilePath = "..\\..\\..\\ICD\\AEMCU_ICD.csv";
        //public static string icdUnknownFilePath = "..\\..\\..\\ICD\\AEMCU_ICD_UNKNOWN.csv";

        public static string time = DateTime.Now.ToString("yyyy-mm-dd_HH-mm-ss");
        //public static string icdKnownFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ICD\\AEMCU_ICD.csv");
        //public static string icdKnownFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ICD\\ADCU-CU_ICD.csv");
        //public static string icdKnownFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ICD\\MC-DP_ICD.csv");
        //public static string icdKnownFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ICD\\MFWS_ICD.csv");
        public static string lookupTableFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ICD\\lookupTable.csv");
        public static string icdUnknownFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ICD\\AEMCU_ICD_UNKNOWN.csv");
        public static string analysisUserNamesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AnalysisLog_UserNames\\");
        public static string eventLogFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EventFolder\\");
        public static string analysisLogFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Analysis_Folder\\");
        public static string testsetUpFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestSetUp_Folder\\");
        public static string rawFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Raw_Data_Path\\Raw_Data_Path.csv");
        public static string reportsFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports_DOC\\");
        public static string sessionDetailsFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SessionDetails\\");
        public static string pdfFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports_PDF\\");
        public static string rgvsDataPathFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RgvsData\\");
        public static string rgvsCSVPathFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RgvsCSVFile\\");
        public static string rgvsDataPath = System.IO.Path.Combine(rgvsDataPathFolder, $"RgvsData_{time}.csv");
        public static string rgvsCSVPath = System.IO.Path.Combine(rgvsCSVPathFolder, $"RgvsCSVFile_{time}.csv");
        public static string rgvsBINPath = System.IO.Path.Combine(rgvsCSVPathFolder, $"RgvsBINFile_{time}.bin");
        public static string ConsolidatedDataFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConsolidatedPath\\");
        public static string plotDataFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PlotData\\"); private CsvPlotter.Csv_MainWindow csvWin;

        public static string analysisUserNamesFileName = "";
        public static bool userNameEntered = false;
        public static string analysis_UerName = "";
        public static string EventTextInput = "";
        public static string ConsolidatedDataPath = "";
        public static string plotDataPath = "";

        public static Dictionary<string, int> SSMErrorDict { get; set; } = new Dictionary<string, int>();
        public static Dictionary<string, string> lookUpTableDict = new Dictionary<string, string>();

        public static List<EventLogEntry> EventLogs { get; set; } = new List<EventLogEntry>();
        public static List<AnalysisLogEntry> AnalysisLogs { get; set; } = new List<AnalysisLogEntry>();
        public static List<TestSetupEntry> TestSetup { get; set; } = new List<TestSetupEntry>();
        public static List<RowDataInterface> interfacePlotData = new List<RowDataInterface>();
        public static List<Dictionary<string, string>> parameterGridViewDict = new List<Dictionary<string, string>>();

        public static string eventLogFilePath = null;
        public static string analysisLogFilePath = null;
        public static string testSetUpFilePath = null;

        public static string eventLogFileName_Mil = null;
        public static string eventLogFileName_Arinc = null;
        public static string eventLogFileName_Discrete = null;
        public static string eventLogFileName_Analog = null;
        public static string eventLogFileName_NvRam = null;
        public static string eventLogSessionId = null;

        public static string previousEventsLogFile;
        private bool isExpanded = false;

        public static bool arincFileLoaded = false;
        public static bool discreteFileLoaded = false;
        public static bool analogFileLoaded = false;
        public static bool milFileLoaded = false;

        public static bool selectMilBusFolder_CLicked = false;
        public static bool selectArincFolder_CLicked = false;
        public static bool selectDiscreteFolder_CLicked = false;
        public static bool selectAnalogFolder_CLicked = false;

        public static Dictionary<string, string> userNamesDict_AnalysisLog = new Dictionary<string, string>();
        public static List<string> enteredUserNames = new List<string>();
        public static Dictionary<string, string> eventLogsList = new Dictionary<string, string>();
        public static List<string> CombinedParamList = new List<string>();

        public static List<Dictionary<string, string>> milBusEngValues = new List<Dictionary<string, string>>();
        public static List<Dictionary<string, string>> arincEngValues = new List<Dictionary<string, string>>();
        public static List<Dictionary<string, string>> discreteEngValues = new List<Dictionary<string, string>>();
        public static List<Dictionary<string, string>> analogEngValues = new List<Dictionary<string, string>>();

        public static List<string> milBusEngParametrs = new List<string>();
        public static List<string> CombinedInterfaceEngParametrs = new List<string>();
        public static List<string> evenLogList_IntefaceEng = new List<string>();
        public static List<string> arincEngParametrs = new List<string>();

        public static int selectedValueIndexMilBus = 0;
        public static int selectedValueIndexArinc = 0;
        public static int selectedValueInterfaceIndex = 0;
        public static int currentHeighlightedRowIndex_Interface = 0;
        public static string currentHeighlightedParameter_Interface = null;
        public static double selectedTimeInterface = -1;
        public static string prevTransitionValInterface = null;
        public static string currTransitionValInterface = null;
        public static int CurrentSelectedrow = 0;

        public static List<double> milBusRecordingTime_double = new List<double>();
        public static ObservableCollection<double> arincRecordingTime_double = new ObservableCollection<double>();
        public static List<double> discreteRecordingTime_double = new List<double>();
        public static List<double> analogRecordingTime_double = new List<double>();

        public static List<string> milBusRecordingTime_String = new List<string>();
        public static List<string> discreteRecordingTime_String = new List<string>();
        public static ObservableCollection<string> arincRecordingTime_String = new ObservableCollection<string>();
        public static List<string> analogRecordingTime_String = new List<string>();

        private static List<double> recordingInterfaceTime_Double = new List<double>();
        private static List<string> recordingInterfaceTime_String = new List<string>();
        public static double selectedRecordingTime;
        private static bool isSliderUpdated = false;
        private static bool isSliderValSyncing = false;

        public static bool milBusEngRecordingLoaded = false;
        public static bool arincEngRecoridngLoaded = false;
        public static bool discreteEngRecoridngLoaded = false;
        public static bool analogEngRecoridngLoaded = false;

        public static bool milBusRawRecordingLoaded = false;
        public static bool discreteRawRecordingLoaded = false;
        public static bool arincRawRecordingLoaded = false;
        public static bool analogRawRecordingLoaded = false;

        public static bool arincEngParameterDataLoaded = false;
        public static bool discreteEngParameterDataLoaded = false;
        public static bool milBusEngParameterDataLoaded = false;
        public static bool analogEngParameterDataLoaded = false;

        public static Dictionary<string, List<ArincICD>> icdDict_ArincRaw = new Dictionary<string, List<ArincICD>>();
        public static Dictionary<string, List<DiscreteICD>> icdDict_DiscreteRaw = new Dictionary<string, List<DiscreteICD>>();
        public static Dictionary<string, List<AnalogICD>> icdDict_AnalogRaw = new Dictionary<string, List<AnalogICD>>();

        public static ObservableCollection<Arinc.Arinc_Recorded_Rawdata> recDatasList_ArincRaw = new ObservableCollection<Arinc.Arinc_Recorded_Rawdata>();
        public static List<Discrete.Discrete_Recorded_Rawdata> recDatasList_DiscreteRaw = new List<Discrete.Discrete_Recorded_Rawdata>();
        public static List<Analog.Analog_Recorded_Rawdata> recDatasList_AnalogRaw = new List<Analog.Analog_Recorded_Rawdata>();

        public static ObservableCollection<Arinc.Arinc_Recorded_Rawdata> selectedDataList_ArincRaw { get; set; } = new ObservableCollection<Arinc.Arinc_Recorded_Rawdata>();
        public static List<Discrete.Discrete_Recorded_Rawdata> selectedDataList_DiscreteRaw { get; set; } = new List<Discrete.Discrete_Recorded_Rawdata>();
        public static List<Analog.Analog_Recorded_Rawdata> selectedDataList_AnalogRaw { get; set; } = new List<Analog.Analog_Recorded_Rawdata>();


        public static Dictionary<string, List<string>> checkedBoxValues_ArincRaw = new Dictionary<string, List<string>>();
        public static Dictionary<string, List<string>> checkedBoxValues_DiscreteRaw = new Dictionary<string, List<string>>();
        public static Dictionary<string, List<string>> checkedBoxValues_AnalogRaw = new Dictionary<string, List<string>>();
        public static Dictionary<string, List<string>> checkedBoxValues_MilBusRaw = new Dictionary<string, List<string>>();

        public static bool decode_ArincValue = false;
        public static bool decode_DiscreteValue = false;
        public static bool decode_AnalogValue = false;


        public static Dictionary<string, List<ArincICDEng>> icdDict_ArincEng = new Dictionary<string, List<ArincICDEng>>();
        public static Dictionary<string, List<DiscreteICDEng>> icdDict_DiscreteEng = new Dictionary<string, List<DiscreteICDEng>>();
        public static Dictionary<string, List<AnalogICDEng>> icdDict_AnalogEng = new Dictionary<string, List<AnalogICDEng>>();

        public static ObservableCollection<ArincICDEng> icdList_ArincEng = new ObservableCollection<ArincICDEng>();
        public static List<DiscreteICDEng> icdList_DiscreteEng = new List<DiscreteICDEng>();
        public static List<AnalogICDEng> icdList_AnalogEng = new List<AnalogICDEng>();

        public static ObservableCollection<ArincICDEng> icdGridList_ArincEng = new ObservableCollection<ArincICDEng>();
        public static List<DiscreteICDEng> icdGridList_DiscreteEng = new List<DiscreteICDEng>();
        public static List<AnalogICDEng> icdGridList_AnalogEng = new List<AnalogICDEng>();

        public static ObservableCollection<ArincICDEng> icdGridListFiltered_ArincEng { get; set; } = new ObservableCollection<ArincICDEng>();
        public static List<DiscreteICDEng> icdGridListFiltered_DiscreteEng { get; set; } = new List<DiscreteICDEng>();
        public static List<AnalogICDEng> icdGridListFiltered_AnalogEng { get; set; } = new List<AnalogICDEng>();

        public static List<ArincICDEng> selectedIcdGridList_ArincEng = new List<ArincICDEng>();
        public static List<DiscreteICDEng> selectedIcdGridList_DiscreteEng = new List<DiscreteICDEng>();
        public static List<AnalogICDEng> selectedIcdGridList_AnalogEng = new List<AnalogICDEng>();

        public static ObservableCollection<ArincICDEng> tempIcdList_ArincEng = new ObservableCollection<ArincICDEng>();
        public static List<DiscreteICDEng> tempIcdList_DiscreteEng = new List<DiscreteICDEng>();
        public static List<AnalogICDEng> tempIcdList_AnalogEng = new List<AnalogICDEng>();

        public static List<Arinc.Arinc_Recorded_DataEng> recList_ArincEng = new List<Arinc.Arinc_Recorded_DataEng>();
        public static List<Discrete.Discrete_Recorded_DataEng> recList_DiscreteEng = new List<Discrete.Discrete_Recorded_DataEng>();
        public static List<Analog.Analog_Recorded_DataEng> recList_AnalogEng = new List<Analog.Analog_Recorded_DataEng>();

        public static int SelectedIndex_ArincEng = 0;
        public static int SelectedIndex_DiscreteEng = 0;
        public static int SelectedIndex_AnalogEng = 0;

        public static int filteredSelectedIndex_ArincEng = 0;
        public static int filteredSelectedIndex_DiscreteEng = 0;
        public static int filteredSelectedIndex_AnalogEng = 0;


        public static List<MilbusICD> icdList_MilBusRaw = new List<MilbusICD>();
        public static List<MilBus.MilBus_Recorded_RawData> recDataList_MilBusRaw = new List<MilBus.MilBus_Recorded_RawData>();
        public static List<MilBus.MilBus_Recorded_RawData> selectedDataList_MilBusRaw { get; set; } = new List<MilBus.MilBus_Recorded_RawData>();
        public static bool decode_MilBusValue = false;


        public static List<MilBusICDEng> icdList_MilBusEng = new List<MilBusICDEng>();
        public static List<MilBusICDEng> tempIcdList_MilBusEng = new List<MilBusICDEng>();
        public static List<MilBusICDEng> icdGridList_MilBusEng = new List<MilBusICDEng>();
        public static List<string> recordedLabel_MilBusEng = new List<string>();
        public static List<MilBusICDEng> icdGridListFiltered_MilBusEng { get; set; } = new List<MilBusICDEng>();
        public static List<MilBusICDEng> selectedIcdGridList_MilBusEng = new List<MilBusICDEng>();
        public static List<MilBus.MilBus_Recorded_DataEng> recList_MilBusEng = new List<MilBus.MilBus_Recorded_DataEng>();
        public static List<MilBus.MilBus_Recorded_DataEng> recDatasList_MilBusEng = new List<MilBus.MilBus_Recorded_DataEng>();
        public static int SelectedIndex_MilBusEng = 0;
        public static int SelectedIndex_InterfaceEng = 0;
        public static string currentFormat = "Decimal";

        public static List<InterfaceEng_Entry> interfaceEng_FilterList = new List<InterfaceEng_Entry>();
        public static List<InterfaceEng_Entry> parameterGridViewList = new List<InterfaceEng_Entry>();
        public static List<Dictionary<string, string>> rowData_Interface_DecData_modify = new List<Dictionary<string, string>>();
        public static List<Dictionary<string, string>> rowData_Interface_DecData_unmodify = new List<Dictionary<string, string>>();
        public static List<Dictionary<string, string>> rowData_Raw = new List<Dictionary<string, string>>();
        public static List<Dictionary<string, string>> rowData_Eng = new List<Dictionary<string, string>>();


        public static List<TextReportEntry> textReport_Log { get; set; } = new List<TextReportEntry>();
        public static Dictionary<string, string> textReport_AnalysisLogs { get; set; } = new Dictionary<string, string>();
        public static Dictionary<string, string> textReport_EventLogs { get; set; } = new Dictionary<string, string>();
        public static List<TestSetupEntry> textReport_TestSetup { get; set; } = new List<TestSetupEntry>();

        public static List<ICDEng> interfaceSelectedParametrs = new List<ICDEng>();
        public static List<string> buttonList = new List<string>() { "SyncMilBus", "SyncArinc", "SyncDiscrete", "SyncAnalog" };

        public static string nearestTime_EventDropDown = "";
        public static string selectedEvent = "";

        public static double milLastRecordedTime = 0;
        public static double arincLastRecordedtime = 0;
        public static double discreteLastRecordedtime = 0;
        public static double analogLastRecordedtime = 0;

        public static List<string> parametersCompareString = new List<string>();
        public static List<string> parametersMilBusEng = new List<string>();
        public static List<string> parametersArincEng = new List<string>();
        public static List<string> parametersDiscreteEng = new List<string>();
        public static List<string> parametersAnalogEng = new List<string>();

        //public static List<Dictionary<string, string>> rowData_InterfaceEng = new List<Dictionary<string, string>>();



        public Start_Analysis_Page()
        {
            InitializeComponent();

            milBusMainGrid.Visibility = Visibility.Collapsed;
            arincMainGrid.Visibility = Visibility.Collapsed;
            discreteMainGrid.Visibility = Visibility.Collapsed;
            analogMainGrid.Visibility = Visibility.Collapsed;

            milBusMainEngView.Visibility = Visibility.Collapsed;
            arincMainEngView.Visibility = Visibility.Collapsed;
            analogMainEngView.Visibility = Visibility.Collapsed;
            discreteMainEngView.Visibility = Visibility.Collapsed;

            CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
            combinedInterfaceEngValuesgrid.Visibility = Visibility.Collapsed;
            //if (LRUICDList.Items.Count > 0)
            //{
            //    LRUICDList.SelectedIndex = 0;
            //}

            if (!Directory.Exists(eventLogFolder))
            {
                Directory.CreateDirectory(eventLogFolder);
            }
          

            if (!Directory.Exists(ConsolidatedDataFolder))
            {
                Directory.CreateDirectory(ConsolidatedDataFolder);
            }
           

            if (!Directory.Exists(plotDataFolder))
            {
                Directory.CreateDirectory(plotDataFolder);
            }
            if (!Directory.Exists(rgvsDataPathFolder))
            {
                Directory.CreateDirectory(rgvsDataPathFolder);
            }
            if (!Directory.Exists(rgvsCSVPathFolder))
            {
                Directory.CreateDirectory(rgvsCSVPathFolder);
            }
            if (!Directory.Exists(analysisLogFolder))
            {
                Directory.CreateDirectory(analysisLogFolder);
            }
            if (!Directory.Exists(testsetUpFolder))
            {
                Directory.CreateDirectory(testsetUpFolder);
            }
            if (!Directory.Exists(analysisUserNamesFolder))
            {
                Directory.CreateDirectory(analysisUserNamesFolder);
            }
            if (!File.Exists(analysisUserNamesFolder + "Analysis_UserNames.csv"))
            {
                analysisUserNamesFileName = analysisUserNamesFolder + "Analysis_UserNames.csv";
            }
            else
            {
                analysisUserNamesFileName = analysisUserNamesFolder + "Analysis_UserNames.csv";
            }
            enteredUserNames = AnalysisLogs_UserNames(analysisUserNamesFileName);

            foreach (string userNames in enteredUserNames)
            {
                if (!userNamesDict_AnalysisLog.ContainsKey(userNames))
                {
                    userNamesDict_AnalysisLog[userNames] = userNames;
                }
            }
            using (StreamReader reader = new StreamReader(lookupTableFilePath))
            {
                var lines = File.ReadAllLines(lookupTableFilePath);
                foreach (var line in lines.Skip(1))
                {
                    var parts = line.Split(',');
                    string decimalCode = (parts[0]);
                    var symbolCode = parts[1];
                    if (!lookUpTableDict.ContainsKey(decimalCode))
                    {
                        lookUpTableDict[decimalCode] = symbolCode;
                    }
                }
            }
        }
        int selectedEventLogIndex;

       
        private void AddEventLog_Click(object sender, RoutedEventArgs e)
        {
            if (selected_InterfaceEngValues_DataGrid.SelectedItem == null)
                return;

            selectedEventLogIndex =
                selected_InterfaceEngValues_DataGrid.SelectedIndex;

            var selectedRow =
                selected_InterfaceEngValues_DataGrid.SelectedItem
                as Dictionary<string, string>;

            if (selectedRow == null || !selectedRow.ContainsKey("Time"))
                return;

            string time_String = selectedRow["Time"];

            string default_input = "";

            foreach (var log in EventLogs)
            {
                if (log.TimeLog == time_String)
                {
                    default_input = log.EventText;
                    break;
                }
            }

            EventTextInput = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter Event log",
                "Add Event",
                default_input).Trim();

            // Cancel or empty input: do not modify the existing event.
            if (string.IsNullOrWhiteSpace(EventTextInput))
                return;

            bool eventFound = false;

            foreach (var log in EventLogs)
            {
                if (log.TimeLog == time_String)
                {
                    log.EventText = EventTextInput;
                    eventFound = true;
                    break;
                }
            }

            if (!eventFound)
            {
                EventLogs.Add(new EventLogEntry(
                    time_String,
                    EventTextInput));
            }

            evenLogList_IntefaceEng.Add(EventTextInput);

            eventLogFilePath = getEventLog_FileName(
                eventLogFileName_Mil,
                eventLogFileName_Arinc,
                eventLogFileName_Discrete,
                eventLogFileName_Analog,
                eventLogSessionId);

            if (string.IsNullOrWhiteSpace(eventLogFilePath))
            {
                MessageBox.Show("Unable to determine the event log file path.");
                return;
            }

            SaveEventLogs(eventLogFilePath);
            Refresh_InterfaceComboBox();
        }
        public static string getEventLog_FileName(string milFileName, string arincFileName, string discreteFileName, string analogFileName, string sessionID)
        {
            string fileName = null;
            if ((sessionID == milFileName && sessionID == arincFileName && sessionID == discreteFileName && sessionID == analogFileName) && (milFileName != null && arincFileName != null && discreteFileName != null && analogFileName != null))

            {
                fileName = eventLogFolder + "Event_Log_" + milFileName + ".csv";

            }
            else if (milBusEngRecordingLoaded || milBusRawRecordingLoaded)
            {
                fileName = eventLogFolder + "Event_Log_" + milFileName + ".csv";

            }
            else if (arincEngRecoridngLoaded || arincRawRecordingLoaded)
            {
                fileName = eventLogFolder + "Event_Log_" + arincFileName + ".csv";

            }
            else if (discreteEngRecoridngLoaded || discreteRawRecordingLoaded || discreteFileLoaded)
            {
                fileName = eventLogFolder + "Event_Log_" + discreteFileName + ".csv";

            }
            else if (analogEngRecoridngLoaded || analogRawRecordingLoaded || analogFileLoaded)
            {
                fileName = eventLogFolder + "Event_Log_" + analogFileName + ".csv";

            }
            return fileName;
        }

        public static void SaveEventLogs(string eventFilePath)
        {
            if (string.IsNullOrWhiteSpace(eventFilePath))
                return;

            string directory = System.IO.Path.GetDirectoryName(eventFilePath);

            if (!string.IsNullOrWhiteSpace(directory) &&
                !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var lines = new List<string>();
            lines.Add("Time,Event");

            foreach (var log in EventLogs)
            {
                string eventText = log.EventText ?? "";

                // Escape quotes and preserve commas in descriptions.
                eventText = "\"" + eventText.Replace("\"", "\"\"") + "\"";

                lines.Add(log.TimeLog + "," + eventText);
            }

            File.WriteAllLines(eventFilePath, lines);
        }


        public void LoadEventLogs(string eventFilePath)
        {
            EventLogs.Clear();

            if (string.IsNullOrWhiteSpace(eventFilePath) ||
                !File.Exists(eventFilePath))
            {
                Refresh_InterfaceComboBox();
                return;
            }

            var lines = File.ReadAllLines(eventFilePath);

            foreach (string line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                int commaIndex = line.IndexOf(',');

                if (commaIndex < 0)
                    continue;

                string eventTime = line.Substring(0, commaIndex).Trim();

                string eventText =
                    line.Substring(commaIndex + 1).Trim();

                // Remove CSV quotes and unescape embedded quotes.
                if (eventText.Length >= 2 &&
                    eventText.StartsWith("\"") &&
                    eventText.EndsWith("\""))
                {
                    eventText = eventText.Substring(
                        1, eventText.Length - 2);

                    eventText = eventText.Replace("\"\"", "\"");
                }

                if (!string.IsNullOrWhiteSpace(eventTime) &&
                    !string.IsNullOrWhiteSpace(eventText))
                {
                    EventLogs.Add(new EventLogEntry(
                        eventTime,
                        eventText));
                }
            }

            Refresh_InterfaceComboBox();
        }


        private void Refresh_InterfaceComboBox()
        {
            comboBox_EventLogs.ItemsSource = null;

            comboBox_EventLogs.ItemsSource =
                EventLogs.Where(x =>
                    !string.IsNullOrWhiteSpace(x.EventText));
        }


        private void setSliderValue()
        {

            if (milBusRecordingTime_double.Count > 0 || arincRecordingTime_double.Count > 0 || discreteRecordingTime_double.Count > 0 || analogRecordingTime_double.Count > 0)
            {
                recordingInterfaceTime_String = arincRecordingTime_String.Select(x => x).Union(milBusRecordingTime_String.Select(x => x)).Union(discreteRecordingTime_String.Select(x => x)).Union(analogRecordingTime_String.Select(x => x)).Distinct().OrderBy(t => t).ToList();
                recordingInterfaceTime_Double = arincRecordingTime_double.Union(milBusRecordingTime_double).Union(discreteRecordingTime_double).Union(analogRecordingTime_double).Distinct().OrderBy(t => t).ToList();
                //TimeInDouble = milBusTime.Select(x => x.Time_double).Union(recDatasListArincRaw.Select(x => x.Time_double)).Distinct().OrderBy(t => t).ToList();
                if (recordingInterfaceTime_Double.Count == 0)
                {
                    timeSlider.IsEnabled = false;
                }
                timeSlider.Minimum = 0;
                timeSlider.Maximum = recordingInterfaceTime_Double.Count - 1;

                isSliderUpdated = true;
                timeSlider.Value = 0;
                isSliderUpdated = false;
                timeSlider.IsEnabled = true;

                sliderMinTime.Text = recordingInterfaceTime_String.First().ToString();
                sliderMaxTime.Text = recordingInterfaceTime_String.Last().ToString();
            }
            //else if (Configure_Analysis.KAM500_ICD_selected)
            //{

            //    if (discreteRecordingTime_double.Count > 0 || arincRecordingTime_double.Count > 0)
            //    {
            //        recordingInterfaceTime_String = discreteRecordingTime_String.Select(x => x).Union(arincRecordingTime_String.Select(x => x)).Distinct().OrderBy(t => t).ToList();
            //        recordingInterfaceTime_Double = discreteRecordingTime_double.Union(arincRecordingTime_double).Distinct().OrderBy(t => t).ToList();
            //        //TimeInDouble = milBusTime.Select(x => x.Time_double).Union(recDatasListArincRaw.Select(x => x.Time_double)).Distinct().OrderBy(t => t).ToList();
            //        if (recordingInterfaceTime_Double.Count == 0)
            //        {
            //            timeSlider.IsEnabled = false;
            //        }
            //        timeSlider.Minimum = 0;
            //        timeSlider.Maximum = recordingInterfaceTime_Double.Count - 1;

            //        isSliderUpdated = true;
            //        timeSlider.Value = 0;
            //        isSliderUpdated = false;
            //        timeSlider.IsEnabled = true;

            //        sliderMinTime.Text = recordingInterfaceTime_String.First().ToString();
            //        sliderMaxTime.Text = recordingInterfaceTime_String.Last().ToString();
            //    }
            //}

        }

        private void runSlider()
        {
            if (milBusRawRecordingLoaded || arincRawRecordingLoaded || discreteRawRecordingLoaded || analogRawRecordingLoaded
                || milBusEngRecordingLoaded || arincEngRecoridngLoaded || discreteEngRecoridngLoaded || analogEngRecoridngLoaded
                || arincEngParameterDataLoaded || milBusEngParameterDataLoaded || discreteEngParameterDataLoaded || analogEngParameterDataLoaded)
            {
                if (milBusRawRecordingLoaded)
                {
                    btn_SyncMilBus.Visibility = Visibility.Visible;
                    call_MilBusDecode.Visibility = Visibility.Visible;
                    timeSlider.Visibility = Visibility.Visible;
                    btn_SyncSlider.Visibility = Visibility.Visible;

                    sliderMinTime.Visibility = Visibility.Visible;
                    sliderMaxTime.Visibility = Visibility.Visible;
                }
                if (arincRawRecordingLoaded)
                {
                    btn_SyncArinc.Visibility = Visibility.Visible;
                    call_ArincDecode.Visibility = Visibility.Visible;
                    timeSlider.Visibility = Visibility.Visible;
                    btn_SyncSlider.Visibility = Visibility.Visible;

                    sliderMinTime.Visibility = Visibility.Visible;
                    sliderMaxTime.Visibility = Visibility.Visible;
                }
                //if (milBusRawRecordingLoaded && arincRawRecordingLoaded)
                //{
                //    timeSlider.Visibility = Visibility.Visible;
                //    btn_SyncSlider.Visibility = Visibility.Visible;

                //    sliderMinTime.Visibility = Visibility.Visible;
                //    sliderMaxTime.Visibility = Visibility.Visible;

                //    call_MilBusDecode.Visibility = Visibility.Visible;
                //    call_ArincDecode.Visibility = Visibility.Visible;
                //    btn_SyncArinc.Visibility = Visibility.Visible;
                //    btn_SyncMilBus.Visibility = Visibility.Visible;
                //}
                if (discreteRawRecordingLoaded)
                {
                    btn_SyncDiscrete.Visibility = Visibility.Visible;
                    call_DiscreteDecode.Visibility = Visibility.Visible;
                    timeSlider.Visibility = Visibility.Visible;
                    btn_SyncSlider.Visibility = Visibility.Visible;

                    sliderMinTime.Visibility = Visibility.Visible;
                    sliderMaxTime.Visibility = Visibility.Visible;
                }
                if (analogRawRecordingLoaded)
                {
                    btn_SyncAnalog.Visibility = Visibility.Visible;
                    call_AnalogDecode.Visibility = Visibility.Visible;
                    timeSlider.Visibility = Visibility.Visible;
                    btn_SyncSlider.Visibility = Visibility.Visible;

                    sliderMinTime.Visibility = Visibility.Visible;
                    sliderMaxTime.Visibility = Visibility.Visible;
                }
                //if (discreteRawRecordingLoaded && arincRawRecordingLoaded && )
                //{
                //    timeSlider.Visibility = Visibility.Visible;
                //    btn_SyncSlider.Visibility = Visibility.Visible;

                //    sliderMinTime.Visibility = Visibility.Visible;
                //    sliderMaxTime.Visibility = Visibility.Visible;

                //    call_DiscreteDecode.Visibility = Visibility.Visible;
                //    call_ArincDecode.Visibility = Visibility.Visible;
                //    btn_SyncArinc.Visibility = Visibility.Visible;
                //    btn_SyncDiscrete.Visibility = Visibility.Visible;
                //}
                setSliderValue();
            }
        }
        private void Timeslider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (isSliderUpdated)
                return;
            if (recordingInterfaceTime_Double == null || recordingInterfaceTime_Double.Count == 0)
            {
                return;
            }
            //int index = (int)timeSlider.Value;
            //double index = e.NewValue;
            // int index = (int)e.NewValue;
            int index = (int)Math.Round(e.NewValue);
            if (index < 0 || index >= recordingInterfaceTime_Double.Count)
                return;

            //this.Time_double = (Convert.ToDouble(hrs_str) * 3600000) + (Convert.ToDouble(min_str) * 60000) + (Convert.ToDouble(sec_str[0]) * 1000) + (Convert.ToDouble(sec_str[1]) / 1) + (Convert.ToDouble(sec_str[2]) / 1000);

            selectedRecordingTime = ((e.NewValue / recordingInterfaceTime_Double.Count) * (recordingInterfaceTime_Double[recordingInterfaceTime_Double.Count - 1] - recordingInterfaceTime_Double[0])) + recordingInterfaceTime_Double[0];
        }

        private void HeighLightMilBusRecord(double currentTime)
        {
            //MilBusRawGrid
            if (milBusRawRecordingLoaded)
            {
                milBusRawDataListView.SelectedItems.Clear();
                double minTime = selectedDataList_MilBusRaw[0].Time_double;
                double maxTime = selectedDataList_MilBusRaw[selectedDataList_MilBusRaw.Count - 1].Time_double;

                if (currentTime <= minTime)
                {
                    milBusRawDataListView.SelectedItems.Add(selectedDataList_MilBusRaw[0]);
                    milBusRawDataListView.ScrollIntoView(milBusRawDataListView.SelectedItems[0]);
                }
                else if ((currentTime >= maxTime))
                {
                    milBusRawDataListView.SelectedItems.Add(selectedDataList_MilBusRaw[selectedDataList_MilBusRaw.Count - 1]);
                    milBusRawDataListView.ScrollIntoView(milBusRawDataListView.SelectedItems[0]);
                }
                else
                {
                    foreach (var row in selectedDataList_MilBusRaw)
                    {
                        if (row.Time_double >= currentTime)
                        {
                            decode_MilBusValue = true;
                            milBusRawDataListView.SelectedItems.Add(row);
                        }
                        if (milBusRawDataListView.SelectedItems.Count > 0)
                        {
                            milBusRawDataListView.ScrollIntoView(milBusRawDataListView.SelectedItems[0]);
                            break;
                        }
                    }
                }
            }
        }

        private void HeighLightArincRecord(double currentTime)
        {
            if (arincRawRecordingLoaded)
            {
                arincRawDataListView.SelectedItems.Clear();

                double minTime = selectedDataList_ArincRaw[0].Time_double;
                double maxTime = selectedDataList_ArincRaw[selectedDataList_ArincRaw.Count - 1].Time_double;

                if (currentTime <= minTime)
                {
                    arincRawDataListView.SelectedItems.Add(selectedDataList_ArincRaw[0]);
                    arincRawDataListView.ScrollIntoView(arincRawDataListView.SelectedItems[0]);
                }
                else if ((currentTime >= maxTime))
                {
                    arincRawDataListView.SelectedItems.Add(selectedDataList_ArincRaw[selectedDataList_ArincRaw.Count - 1]);
                    arincRawDataListView.ScrollIntoView(arincRawDataListView.SelectedItems[0]);
                }
                else
                {
                    foreach (var row in selectedDataList_ArincRaw)
                    {
                        if (row.Time_double >= currentTime)
                        {
                            decode_ArincValue = true;
                            arincRawDataListView.SelectedItems.Add(row);
                        }
                        if (arincRawDataListView.SelectedItems.Count > 0)
                        {
                            arincRawDataListView.ScrollIntoView(arincRawDataListView.SelectedItems[0]);
                            break;
                        }
                    }
                }
            }
        }

        private void HeighLightDiscreteRecord(double currentTime)
        {
            if (discreteRawRecordingLoaded)
            {
                discreteRawDataListView.SelectedItems.Clear();

                double minTime = selectedDataList_DiscreteRaw[0].Time_double;
                double maxTime = selectedDataList_DiscreteRaw[selectedDataList_DiscreteRaw.Count - 1].Time_double;

                if (currentTime <= minTime)
                {
                    discreteRawDataListView.SelectedItems.Add(selectedDataList_DiscreteRaw[0]);
                    discreteRawDataListView.ScrollIntoView(discreteRawDataListView.SelectedItems[0]);
                }
                else if ((currentTime >= maxTime))
                {
                    discreteRawDataListView.SelectedItems.Add(selectedDataList_DiscreteRaw[selectedDataList_DiscreteRaw.Count - 1]);
                    discreteRawDataListView.ScrollIntoView(discreteRawDataListView.SelectedItems[0]);
                }
                else
                {
                    foreach (var row in selectedDataList_DiscreteRaw)
                    {
                        if (row.Time_double >= currentTime)
                        {
                            decode_DiscreteValue = true;
                            discreteRawDataListView.SelectedItems.Add(row);
                        }
                        if (discreteRawDataListView.SelectedItems.Count > 0)
                        {
                            discreteRawDataListView.ScrollIntoView(discreteRawDataListView.SelectedItems[0]);
                            break;
                        }
                    }
                }
            }
        }

        private void HeighLightAnalogRecord(double currentTime)
        {
            if (analogRawRecordingLoaded)
            {
                analogRawDataListView.SelectedItems.Clear();

                double minTime = selectedDataList_AnalogRaw[0].Time_double;
                double maxTime = selectedDataList_AnalogRaw[selectedDataList_AnalogRaw.Count - 1].Time_double;

                if (currentTime <= minTime)
                {
                    analogRawDataListView.SelectedItems.Add(selectedDataList_AnalogRaw[0]);
                    analogRawDataListView.ScrollIntoView(analogRawDataListView.SelectedItems[0]);
                }
                else if ((currentTime >= maxTime))
                {
                    analogRawDataListView.SelectedItems.Add(selectedDataList_AnalogRaw[selectedDataList_AnalogRaw.Count - 1]);
                    analogRawDataListView.ScrollIntoView(analogRawDataListView.SelectedItems[0]);
                }
                else
                {
                    foreach (var row in selectedDataList_AnalogRaw)
                    {
                        if (row.Time_double >= currentTime)
                        {
                            decode_AnalogValue = true;
                            analogRawDataListView.SelectedItems.Add(row);
                        }
                        if (analogRawDataListView.SelectedItems.Count > 0)
                        {
                            analogRawDataListView.ScrollIntoView(analogRawDataListView.SelectedItems[0]);
                            break;
                        }
                    }
                }
            }
        }

        private void HeighLightParameter(double currentTime)
        {
            if (milBusEngRecordingLoaded || arincEngRecoridngLoaded || discreteEngRecoridngLoaded || analogEngRecoridngLoaded)
            {
                selected_InterfaceEngValues_DataGrid.SelectedItems.Clear();
                if (rowData_Interface_DecData_unmodify.Count > 0)
                {
                    string Time = rowData_Interface_DecData_unmodify[0]["Time"];
                    double minTime = TimeStringToDouble(Time);
                    Time = rowData_Interface_DecData_unmodify[rowData_Interface_DecData_unmodify.Count - 1]["Time"];
                    double maxTime = TimeStringToDouble(Time);
                    if (currentTime <= minTime)
                    {
                        selected_InterfaceEngValues_DataGrid.SelectedItems.Add(milBusEngValues[0]);
                        if (milBusEngValues.Count > 0)
                        {
                            selected_InterfaceEngValues_DataGrid.SelectedItems.Add(milBusEngValues[0]);
                            selected_InterfaceEngValues_DataGrid.ScrollIntoView(selected_InterfaceEngValues_DataGrid.SelectedItems[0]);
                        }
                    }
                    else if ((currentTime >= maxTime))
                    {
                        if (milBusEngValues.Count > 0)
                        {
                            selected_InterfaceEngValues_DataGrid.SelectedItems.Add(milBusEngValues[milBusEngValues.Count - 1]);
                            selected_InterfaceEngValues_DataGrid.ScrollIntoView(selected_InterfaceEngValues_DataGrid.SelectedItems[0]);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < rowData_Interface_DecData_unmodify.Count(); i++)
                        {
                            var row = rowData_Interface_DecData_unmodify[i];
                            Time = row["Time"];
                            double Time_double = TimeStringToDouble(Time);
                            if (Time_double >= currentTime)
                            {
                                selected_InterfaceEngValues_DataGrid.SelectedItems.Add(selected_InterfaceEngValues_DataGrid.Items[i]);
                            }
                            if (selected_InterfaceEngValues_DataGrid.SelectedItems.Count > 0)
                            {
                                selected_InterfaceEngValues_DataGrid.ScrollIntoView(selected_InterfaceEngValues_DataGrid.SelectedItems[0]);
                                break;
                            }
                        }
                    }
                }
            }
        }

        private void updateSlider(double currentTime)
        {
            //if (allTimes == null || allTimes.Count == 0)
            //{
            //    setSlider();
            //}
            foreach (var row in arincRecordingTime_double)
            {
                if (row == currentTime)
                {
                    decode_ArincValue = true;
                }
            }
            foreach (var row in milBusRecordingTime_double)
            {
                if (row == currentTime)
                {
                    decode_MilBusValue = true;
                }
            }
            foreach (var row in discreteRecordingTime_double)
            {
                if (row == currentTime)
                {
                    decode_DiscreteValue = true;
                }
            }
            foreach (var row in analogRecordingTime_double)
            {
                if (row == currentTime)
                {
                    decode_AnalogValue = true;
                }
            }
            int index = recordingInterfaceTime_Double.IndexOf(currentTime);
            if (index < 0)
                return;
            isSliderUpdated = true;
            timeSlider.Value = index;
            isSliderUpdated = false;

            //if (index >= 0)
            //{
            //    timeSlider.Value = index;
            //}
        }

        //private void SyncButton_Click(object sender, RoutedEventArgs e)
        //{
        //    //SyncByTime();
        //    HeighLightMilBus(SelectedTimeValue);
        //    HeighlightArinc(SelectedTimeValue);

        //}
        private void btn_SliderSync_Click(object sender, RoutedEventArgs e)
        {
            List<double> milBusTransitionTime_double = new List<double>();
            List<double> arincTransitionTime_double = new List<double>();
            List<double> discreteTransitionTime_double = new List<double>();
            List<double> analogTransitionTime_double = new List<double>();
            if (milBusEngValues.Count > 0)
            {
                foreach (var row in milBusEngValues)
                {
                    string Time = row["Time"];
                    double Time_double = TimeStringToDouble(Time);
                    milBusTransitionTime_double.Add(Time_double);
                }
            }
            if (selectedDataList_MilBusRaw.Count > 0)
            {
                foreach (var row in selectedDataList_MilBusRaw)
                {
                    milBusTransitionTime_double.Add(row.Time_double);
                }
            }

            if (arincEngValues.Count > 0)
            {
                foreach (var row in arincEngValues)
                {
                    string Time = row["Time"];
                    double Time_double = TimeStringToDouble(Time);
                    arincTransitionTime_double.Add(Time_double);
                }
            }
            if (selectedDataList_ArincRaw.Count > 0)
            {
                foreach (var row in selectedDataList_ArincRaw)
                {
                    arincTransitionTime_double.Add(row.Time_double);
                }
            }

            if (discreteEngValues.Count > 0)
            {
                foreach (var row in discreteEngValues)
                {
                    string Time = row["Time"];
                    double Time_double = TimeStringToDouble(Time);
                    discreteTransitionTime_double.Add(Time_double);
                }
            }
            if (selectedDataList_DiscreteRaw.Count > 0)
            {
                foreach (var row in selectedDataList_DiscreteRaw)
                {
                    discreteTransitionTime_double.Add(row.Time_double);
                }
            }

            if (analogEngValues.Count > 0)
            {
                foreach (var row in analogEngValues)
                {
                    string Time = row["Time"];
                    double Time_double = TimeStringToDouble(Time);
                    analogTransitionTime_double.Add(Time_double);
                }
            }
            if (selectedDataList_AnalogRaw.Count > 0)
            {
                foreach (var row in selectedDataList_AnalogRaw)
                {
                    analogTransitionTime_double.Add(row.Time_double);
                }
            }

            if (milBusRawRecordingLoaded || milBusEngRecordingLoaded || milBusEngParameterDataLoaded)
            {
                HeighLightMilBusRecord(selectedRecordingTime);
            }
            if (arincRawRecordingLoaded || arincEngRecoridngLoaded || arincEngParameterDataLoaded)
            {
                HeighLightArincRecord(selectedRecordingTime);
            }
            if (discreteRawRecordingLoaded || discreteEngRecoridngLoaded || discreteEngParameterDataLoaded)
            {
                HeighLightDiscreteRecord(selectedRecordingTime);
            }
            if (analogRawRecordingLoaded || analogEngRecoridngLoaded || analogEngParameterDataLoaded)
            {
                HeighLightAnalogRecord(selectedRecordingTime);
            }
            if (milBusRawRecordingLoaded || milBusEngRecordingLoaded || milBusEngParameterDataLoaded
                || arincRawRecordingLoaded || arincEngRecoridngLoaded || arincEngParameterDataLoaded
                || analogRawRecordingLoaded || analogEngRecoridngLoaded || analogEngParameterDataLoaded
                || discreteRawRecordingLoaded || discreteEngRecoridngLoaded || discreteEngParameterDataLoaded
                )
            {
                HeighLightParameter(selectedRecordingTime);
            }
        }
        private void btn_ArincSync_Click(object sender, RoutedEventArgs e)
        {
            if (arincRawDataListView.SelectedItem is Arinc.Arinc_Recorded_Rawdata selectedRow)
            {
                double temparincTime = selectedRow.Time_double;
                updateSlider(temparincTime);

                HeighLightMilBusRecord(temparincTime);
                HeighLightDiscreteRecord(temparincTime);
                HeighLightAnalogRecord(temparincTime);
                HeighLightParameter(temparincTime);

            }

        }
        private void btn_MilBusSync_Click(object sender, RoutedEventArgs e)
        {
            if (milBusRawDataListView.SelectedItem is MilBus.MilBus_Recorded_RawData selectedRow)
            {
                double tempmilBusTime = selectedRow.Time_double;
                updateSlider(tempmilBusTime);

                HeighLightArincRecord(tempmilBusTime);
                HeighLightDiscreteRecord(tempmilBusTime);
                HeighLightAnalogRecord(tempmilBusTime);
                HeighLightParameter(tempmilBusTime);

            }
        }
        private void btn_SyncInterface_Click(object sender, RoutedEventArgs e)
        {
            if (!(selected_InterfaceEngValues_DataGrid.SelectedItem is null))
            {
                string Time = ((Dictionary<string, string>)selected_InterfaceEngValues_DataGrid.SelectedItems[0])["Time"];
                double Time_double = TimeStringToDouble(Time);

                double tempParamterTime = Time_double;
                updateSlider(tempParamterTime);

                HeighLightArincRecord(tempParamterTime);
                HeighLightMilBusRecord(tempParamterTime);
                HeighLightDiscreteRecord(tempParamterTime);
                HeighLightAnalogRecord(tempParamterTime);
            }

        }
        private void btn_DiscreteSync_Click(object sender, RoutedEventArgs e)
        {
            if (discreteRawDataListView.SelectedItem is Discrete.Discrete_Recorded_Rawdata selectedRow)
            {
                double tempdiscreteTime = selectedRow.Time_double;
                updateSlider(tempdiscreteTime);

                HeighLightArincRecord(tempdiscreteTime);
                HeighLightMilBusRecord(tempdiscreteTime);
                HeighLightAnalogRecord(tempdiscreteTime);
                HeighLightParameter(tempdiscreteTime);

            }

        }
        private void btn_AnalogSync_Click(object sender, RoutedEventArgs e)
        {
            if (analogRawDataListView.SelectedItem is Analog.Analog_Recorded_Rawdata selectedRow)
            {
                double tempanalogTime = selectedRow.Time_double;
                updateSlider(tempanalogTime);
                HeighLightArincRecord(tempanalogTime);
                HeighLightDiscreteRecord(tempanalogTime);
                HeighLightMilBusRecord(tempanalogTime);
                HeighLightParameter(tempanalogTime);
            }
        }




        private string currentFilterColumn_ArincRaw = "";
        private void ApplyFilterClick_ArincRaw(object sender, RoutedEventArgs e)
        {
            selectedDataList_ArincRaw.Clear();
            var selectedColumnValues = FilterListBox_ArincRaw.Items.OfType<CheckBox>().Where(cb => cb.IsChecked == true).Select(cb => cb.Content.ToString()).ToList();
            checkedBoxValues_ArincRaw[currentFilterColumn_ArincRaw] = selectedColumnValues;
            foreach (var item in recDatasList_ArincRaw.Where(r => selectedColumnValues.Contains(r.GetType().GetProperty(currentFilterColumn_ArincRaw).GetValue(r).ToString())))
            {
                selectedDataList_ArincRaw.Add(item);
            }
            arincRawDataListView.ItemsSource = selectedDataList_ArincRaw;
            ListCollectionView view = CollectionViewSource.GetDefaultView(arincRawDataListView.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            FilterPopUp_ArincRaw.IsOpen = false;
        }

        private string currentFilterColumn_DiscreteRaw = "";
        private void ApplyFilterClick_DiscreteRaw(object sender, RoutedEventArgs e)
        {
            selectedDataList_DiscreteRaw.Clear();
            var selectedColumnValues = FilterListBox_DiscreteRaw.Items.OfType<CheckBox>().Where(cb => cb.IsChecked == true).Select(cb => cb.Content.ToString()).ToList();
            checkedBoxValues_DiscreteRaw[currentFilterColumn_DiscreteRaw] = selectedColumnValues;
            foreach (var item in recDatasList_DiscreteRaw.Where(r => selectedColumnValues.Contains(r.GetType().GetProperty(currentFilterColumn_DiscreteRaw).GetValue(r).ToString())))
            {
                selectedDataList_DiscreteRaw.Add(item);
            }
            discreteRawDataListView.ItemsSource = selectedDataList_DiscreteRaw;
            ListCollectionView view = CollectionViewSource.GetDefaultView(discreteRawDataListView.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            FilterPopUp_DiscreteRaw.IsOpen = false;
        }

        private string currentFilterColumn_AnalogRaw = "";
        private void ApplyFilterClick_AnalogRaw(object sender, RoutedEventArgs e)
        {
            selectedDataList_AnalogRaw.Clear();
            var selectedColumnValues = FilterListBox_AnalogRaw.Items.OfType<CheckBox>().Where(cb => cb.IsChecked == true).Select(cb => cb.Content.ToString()).ToList();
            checkedBoxValues_AnalogRaw[currentFilterColumn_AnalogRaw] = selectedColumnValues;
            foreach (var item in recDatasList_AnalogRaw.Where(r => selectedColumnValues.Contains(r.GetType().GetProperty(currentFilterColumn_AnalogRaw).GetValue(r).ToString())))
            {
                selectedDataList_AnalogRaw.Add(item);
            }
            discreteRawDataListView.ItemsSource = selectedDataList_AnalogRaw;
            ListCollectionView view = CollectionViewSource.GetDefaultView(discreteRawDataListView.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            FilterPopUp_AnalogRaw.IsOpen = false;
        }

        private void FilterButtonClick_ArincRaw(object sender, RoutedEventArgs e)
        {
            // FilterListBoxArinc.Items.Add(filterDataList);
            var column = sender as Button;
            currentFilterColumn_ArincRaw = column.DataContext.ToString();
            FilterTitleArinc.Text = $"Filter{currentFilterColumn_ArincRaw}";
            var itemInfo = typeof(Arinc.Arinc_Recorded_Rawdata).GetProperty(currentFilterColumn_ArincRaw);
            var items = recDatasList_ArincRaw.Select(r => itemInfo.GetValue(r, null)?.ToString() ?? string.Empty).Distinct().ToList();
            FilterListBox_ArincRaw.Items.Clear();
            if (!checkedBoxValues_ArincRaw.TryGetValue(currentFilterColumn_ArincRaw, out List<string> previousCheckedBoxValues))
            {
                previousCheckedBoxValues = new List<string>(items);
                checkedBoxValues_ArincRaw[currentFilterColumn_ArincRaw] = previousCheckedBoxValues;
            }

            //FilterListBoxArinc.Items.Add(new CheckBox { Content = "SelectALL", IsChecked = true });
            bool allSelected = items.All(val => previousCheckedBoxValues.Contains(val));
            var selectAllCb = new CheckBox
            {
                Content = "Select All",
                IsChecked = allSelected
            };
            selectAllCb.Checked += (s, ev) =>
            {
                foreach (var cb in FilterListBox_ArincRaw.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = true;
                }
            };
            selectAllCb.Unchecked += (s, ev) =>
            {
                foreach (var cb in FilterListBox_ArincRaw.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = false;
                }
            };
            FilterListBox_ArincRaw.Items.Add(selectAllCb);
            foreach (var val in items)
            {
                bool isChecked = previousCheckedBoxValues.Contains(val);
                FilterListBox_ArincRaw.Items.Add(new CheckBox { Content = val, IsChecked = isChecked });
            }
            FilterPopUp_ArincRaw.IsOpen = true;
        }

        private void FilterButtonClick_DiscreteRaw(object sender, RoutedEventArgs e)
        {
            // FilterListBoxArinc.Items.Add(filterDataList);
            var column = sender as Button;
            currentFilterColumn_DiscreteRaw = column.DataContext.ToString();
            FilterTitleDiscrete.Text = $"Filter{currentFilterColumn_DiscreteRaw}";
            var itemInfo = typeof(Discrete.Discrete_Recorded_Rawdata).GetProperty(currentFilterColumn_DiscreteRaw);
            var items = recDatasList_DiscreteRaw.Select(r => itemInfo.GetValue(r, null)?.ToString() ?? string.Empty).Distinct().ToList();
            FilterListBox_DiscreteRaw.Items.Clear();
            if (!checkedBoxValues_DiscreteRaw.TryGetValue(currentFilterColumn_DiscreteRaw, out List<string> previousCheckedBoxValues))
            {
                previousCheckedBoxValues = new List<string>(items);
                checkedBoxValues_DiscreteRaw[currentFilterColumn_DiscreteRaw] = previousCheckedBoxValues;
            }

            //FilterListBoxArinc.Items.Add(new CheckBox { Content = "SelectALL", IsChecked = true });
            bool allSelected = items.All(val => previousCheckedBoxValues.Contains(val));
            var selectAllCb = new CheckBox
            {
                Content = "Select All",
                IsChecked = allSelected
            };
            selectAllCb.Checked += (s, ev) =>
            {
                foreach (var cb in FilterListBox_DiscreteRaw.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = true;
                }
            };
            selectAllCb.Unchecked += (s, ev) =>
            {
                foreach (var cb in FilterListBox_DiscreteRaw.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = false;
                }
            };
            FilterListBox_DiscreteRaw.Items.Add(selectAllCb);
            foreach (var val in items)
            {
                bool isChecked = previousCheckedBoxValues.Contains(val);
                FilterListBox_DiscreteRaw.Items.Add(new CheckBox { Content = val, IsChecked = isChecked });
            }
            FilterPopUp_DiscreteRaw.IsOpen = true;
        }

        private void FilterButtonClick_AnalogRaw(object sender, RoutedEventArgs e)
        {
            // FilterListBoxArinc.Items.Add(filterDataList);
            var column = sender as Button;
            currentFilterColumn_AnalogRaw = column.DataContext.ToString();
            FilterTitleAnalog.Text = $"Filter{currentFilterColumn_AnalogRaw}";
            var itemInfo = typeof(Analog.Analog_Recorded_Rawdata).GetProperty(currentFilterColumn_AnalogRaw);
            var items = recDatasList_AnalogRaw.Select(r => itemInfo.GetValue(r, null)?.ToString() ?? string.Empty).Distinct().ToList();
            FilterListBox_AnalogRaw.Items.Clear();
            if (!checkedBoxValues_AnalogRaw.TryGetValue(currentFilterColumn_AnalogRaw, out List<string> previousCheckedBoxValues))
            {
                previousCheckedBoxValues = new List<string>(items);
                checkedBoxValues_AnalogRaw[currentFilterColumn_AnalogRaw] = previousCheckedBoxValues;
            }

            //FilterListBoxArinc.Items.Add(new CheckBox { Content = "SelectALL", IsChecked = true });
            bool allSelected = items.All(val => previousCheckedBoxValues.Contains(val));
            var selectAllCb = new CheckBox
            {
                Content = "Select All",
                IsChecked = allSelected
            };
            selectAllCb.Checked += (s, ev) =>
            {
                foreach (var cb in FilterListBox_AnalogRaw.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = true;
                }
            };
            selectAllCb.Unchecked += (s, ev) =>
            {
                foreach (var cb in FilterListBox_AnalogRaw.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = false;
                }
            };
            FilterListBox_AnalogRaw.Items.Add(selectAllCb);
            foreach (var val in items)
            {
                bool isChecked = previousCheckedBoxValues.Contains(val);
                FilterListBox_AnalogRaw.Items.Add(new CheckBox { Content = val, IsChecked = isChecked });
            }
            FilterPopUp_AnalogRaw.IsOpen = true;
        }

        private void Grid_SelectionChanged_ArincRaw(object sender, SelectionChangedEventArgs e)
        {
            if (isSliderValSyncing)
                return;
            if (arincRawDataListView.SelectedItem is Arinc.Arinc_Recorded_Rawdata row)
            {
                CurrentSelectedrow = 0;
                selectedRecordingTime = row.Time_double;
                //updateSliderFromTime(SelectedTimeValue);
                //isSyncing = true;
                ////SyncByTime();
                //isSyncing = false;
            }
            Arinc.SelectedIndexArinc = arincRawDataListView.SelectedIndex;
            //if (recDatasListArincRaw.Count > 0)
            //{
            //    var decodeWin = new Arinc_Decode_Window();
            //    decodeWin.Show();
            //}
        }

        private void Grid_SelectionChanged_DiscreteRaw(object sender, SelectionChangedEventArgs e)
        {
            if (isSliderValSyncing)
                return;
            if (discreteRawDataListView.SelectedItem is Discrete.Discrete_Recorded_Rawdata row)
            {
                CurrentSelectedrow = 0;
                selectedRecordingTime = row.Time_double;
                //updateSliderFromTime(SelectedTimeValue);
                //isSyncing = true;
                ////SyncByTime();
                //isSyncing = false;
            }
            Discrete.SelectedIndexDiscrete = discreteRawDataListView.SelectedIndex;
            //if (recDatasListArincRaw.Count > 0)
            //{
            //    var decodeWin = new Arinc_Decode_Window();
            //    decodeWin.Show();
            //}
        }

        private void Grid_SelectionChanged_AnalogRaw(object sender, SelectionChangedEventArgs e)
        {
            if (isSliderValSyncing)
                return;
            if (analogRawDataListView.SelectedItem is Analog.Analog_Recorded_Rawdata row)
            {
                CurrentSelectedrow = 0;
                selectedRecordingTime = row.Time_double;
                //updateSliderFromTime(SelectedTimeValue);
                //isSyncing = true;
                ////SyncByTime();
                //isSyncing = false;
            }
            Analog.SelectedIndexAnalog = analogRawDataListView.SelectedIndex;
            //if (recDatasListArincRaw.Count > 0)
            //{
            //    var decodeWin = new Arinc_Decode_Window();
            //    decodeWin.Show();
            //}
        }

        private void Grid_Loaded_ArincRaw(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = new ContextMenu();
            foreach (var column in arincRawDataListView.Columns)
            {
                MenuItem item = new MenuItem();
                item.Header = column.Header;
                item.IsCheckable = true;
                item.IsChecked = (column.Visibility == Visibility.Visible);
                item.Tag = column;
                item.Click += ColumnVisibility_ClickArincRaw;
                menu.Items.Add(item);

            }
            arincRawDataListView.ContextMenu = menu;
            // myGrid.ContextMenu.IsOpen = false;
            //myGrid.ColumnHeaderContextMenu = menu;
        }

        private void Grid_Loaded_DiscreteRaw(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = new ContextMenu();
            foreach (var column in discreteRawDataListView.Columns)
            {
                MenuItem item = new MenuItem();
                item.Header = column.Header;
                item.IsCheckable = true;
                item.IsChecked = (column.Visibility == Visibility.Visible);
                item.Tag = column;
                item.Click += ColumnVisibility_ClickDiscreteRaw;
                menu.Items.Add(item);

            }
            discreteRawDataListView.ContextMenu = menu;
            // myGrid.ContextMenu.IsOpen = false;
            //myGrid.ColumnHeaderContextMenu = menu;
        }

        private void Grid_Loaded_AnalogRaw(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = new ContextMenu();
            foreach (var column in analogRawDataListView.Columns)
            {
                MenuItem item = new MenuItem();
                item.Header = column.Header;
                item.IsCheckable = true;
                item.IsChecked = (column.Visibility == Visibility.Visible);
                item.Tag = column;
                item.Click += ColumnVisibility_ClickAnalogRaw;
                menu.Items.Add(item);

            }
            analogRawDataListView.ContextMenu = menu;
            // myGrid.ContextMenu.IsOpen = false;
            //myGrid.ColumnHeaderContextMenu = menu;
        }

        private void ColumnVisibility_ClickArincRaw(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            DataGridColumn col = item.Tag as DataGridColumn;
            if (item.IsChecked)
            {
                col.Visibility = Visibility.Visible;
                //myGrid.ContextMenu.IsOpen = true;
            }
            else
            {
                col.Visibility = Visibility.Collapsed;
                //myGrid.ContextMenu.IsOpen = true;
            }
            //myGrid.ContextMenu.IsOpen = false;

        }

        private void ColumnVisibility_ClickDiscreteRaw(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            DataGridColumn col = item.Tag as DataGridColumn;
            if (item.IsChecked)
            {
                col.Visibility = Visibility.Visible;
                //myGrid.ContextMenu.IsOpen = true;
            }
            else
            {
                col.Visibility = Visibility.Collapsed;
                //myGrid.ContextMenu.IsOpen = true;
            }
            //myGrid.ContextMenu.IsOpen = false;

        }

        private void ColumnVisibility_ClickAnalogRaw(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            DataGridColumn col = item.Tag as DataGridColumn;
            if (item.IsChecked)
            {
                col.Visibility = Visibility.Visible;
                //myGrid.ContextMenu.IsOpen = true;
            }
            else
            {
                col.Visibility = Visibility.Collapsed;
                //myGrid.ContextMenu.IsOpen = true;
            }
            //myGrid.ContextMenu.IsOpen = false;

        }

        private void CallArincDecode_Click(object sender, RoutedEventArgs e)
        {
            //if (arincDecode)
            {
                if (recDatasList_ArincRaw.Count > 0 && arincRawDataListView.SelectedIndex > -1)
                {
                    var arincDecodeWin = new Arinc_Decode_Window();
                    arincDecodeWin.Show();
                    decode_ArincValue = false;
                }
            }
        }

        private void CallDiscreteDecode_Click(object sender, RoutedEventArgs e)
        {
            //if (arincDecode)
            {
                if (recDatasList_DiscreteRaw.Count > 0 && discreteRawDataListView.SelectedIndex > -1)
                {
                    var discreteDecodeWin = new Discrete_Decode_Window();
                    discreteDecodeWin.Show();
                    decode_DiscreteValue = false;
                }
            }
        }

        private void CallAnalogDecode_Click(object sender, RoutedEventArgs e)
        {
            //if (arincDecode)
            {
                if (recDatasList_AnalogRaw.Count > 0 && analogRawDataListView.SelectedIndex > -1)
                {
                    var analogDecodeWin = new Analog_Decode_Window();
                    analogDecodeWin.Show();
                    decode_AnalogValue = false;
                }
            }
        }

        private void CloseArincGrid_Click(object sender, RoutedEventArgs e)
        {
            arincRawRecordingLoaded = false;
            if (!arincRawRecordingLoaded)
            {
                arincMainGrid.Visibility = Visibility.Collapsed;
                btn_SyncArinc.Visibility = Visibility.Collapsed;
                btn_SyncSlider.Visibility = Visibility.Collapsed;
                timeSlider.Visibility = Visibility.Collapsed;
                sliderMinTime.Visibility = Visibility.Collapsed;
                sliderMaxTime.Visibility = Visibility.Collapsed;
                call_ArincDecode.Visibility = Visibility.Collapsed;
                arincFile.Visibility = Visibility.Visible;
            }
        }

        private void CloseDiscreteGrid_Click(object sender, RoutedEventArgs e)
        {
            discreteRawRecordingLoaded = false;
            if (!discreteRawRecordingLoaded)
            {
                discreteMainGrid.Visibility = Visibility.Collapsed;
                btn_SyncDiscrete.Visibility = Visibility.Collapsed;
                btn_SyncSlider.Visibility = Visibility.Collapsed;
                timeSlider.Visibility = Visibility.Collapsed;
                sliderMinTime.Visibility = Visibility.Collapsed;
                sliderMaxTime.Visibility = Visibility.Collapsed;
                call_DiscreteDecode.Visibility = Visibility.Collapsed;
                discreteFile.Visibility = Visibility.Visible;
            }
        }

        private void CloseAnalogGrid_Click(object sender, RoutedEventArgs e)
        {
            analogRawRecordingLoaded = false;
            if (!analogRawRecordingLoaded)
            {
                analogMainGrid.Visibility = Visibility.Collapsed;
                btn_SyncAnalog.Visibility = Visibility.Collapsed;
                btn_SyncSlider.Visibility = Visibility.Collapsed;
                timeSlider.Visibility = Visibility.Collapsed;
                sliderMinTime.Visibility = Visibility.Collapsed;
                sliderMaxTime.Visibility = Visibility.Collapsed;
                call_AnalogDecode.Visibility = Visibility.Collapsed;
                analogFile.Visibility = Visibility.Visible;
            }
        }

        //private void ArincEngView_Click(object sender, RoutedEventArgs e)
        //{
        //    selectedIcdGridList_ArincEng.Clear();
        //    if (SelectFileFromFolder.ArincSelectedFilePath != null)
        //    {
        //        //foreach (var record in filterIcdGridListArincEng)
        //        //{
        //        //    if ((Convert.ToInt32(record.Label)) % 2 == 0)
        //        //    {
        //        //        filterGridArincEng.ScrollIntoView(record);
        //        //        DataGrid row = (DataGrid)filterGridArincEng.ItemContainerGenerator.ContainerFromItem(record);
        //        //        if (row != null)
        //        //        {
        //        //            row.Background = Brushes.Yellow;
        //        //        }
        //        //    }
        //        //    filterGridArincEng.UpdateLayout();
        //        //}

        //        recList_ArincEng = Arinc.readArincRecordedDataEng();
        //        icdList_ArincEng = Arinc.readIcdFilterArincEng(Configure_Analysis.icdKnownFilePath);
        //        tempIcdList_ArincEng = Arinc.readIcdFilterArincEng(Configure_Analysis.icdKnownFilePath);
        //        icdDict_ArincEng = Arinc.readArincICDEng(Configure_Analysis.icdKnownFilePath);

        //        icdGridList_ArincEng = tempIcdList_ArincEng;
        //        icdGridListFiltered_ArincEng = icdGridList_ArincEng;
        //        filterGridArincEng.ItemsSource = icdGridList_ArincEng;
        //        arincFile.Visibility = Visibility.Collapsed;
        //        arincMainEngView.Visibility = Visibility.Visible;
        //        milBusMainEngView.Visibility = Visibility.Visible;
        //        call_ArincDecode.Visibility = Visibility.Collapsed;
        //        foreach (Arinc.Arinc_Recorded_DataEng time in recList_ArincEng)
        //        {
        //            arincRecordingTime_double.Add(time.Time_double);
        //            arincRecordingTime_String.Add(time.Time);
        //        }
        //        arincEngRecoridngLoaded = true;
        //        arincEngParameterDataLoaded = true;
        //        runSlider();

        //    }
        //}

        private void FilterGrid_SelectionChangedMilBusEng(object sender, SelectionChangedEventArgs e)
        {

            SelectedIndex_MilBusEng = filterGridMilBusEng.SelectedIndex;
            //addIndexList.Add(SelectedIndex);
            //decodedValue.Add(icdList[SelectedIndex]);
            if (SelectedIndex_MilBusEng < icdGridList_MilBusEng.Count)
            {
                if (SelectedIndex_MilBusEng != -1)
                {

                    selectedIcdGridList_MilBusEng.Add(new MilBusICDEng(icdGridList_MilBusEng[SelectedIndex_MilBusEng]));
                    interfaceEng_FilterList.Add(new InterfaceEng_Entry(icdGridList_MilBusEng[SelectedIndex_MilBusEng].Sl_No, icdGridList_MilBusEng[SelectedIndex_MilBusEng].Label, icdGridList_MilBusEng[SelectedIndex_MilBusEng].paramName, icdGridList_MilBusEng[SelectedIndex_MilBusEng].startBit, icdGridList_MilBusEng[SelectedIndex_MilBusEng].width));
                    parameterGridViewList.Add(new InterfaceEng_Entry(icdGridList_MilBusEng[SelectedIndex_MilBusEng].Sl_No, icdGridList_MilBusEng[SelectedIndex_MilBusEng].Label, icdGridList_MilBusEng[SelectedIndex_MilBusEng].paramName, icdGridList_MilBusEng[SelectedIndex_MilBusEng].startBit, icdGridList_MilBusEng[SelectedIndex_MilBusEng].width, icdGridList_MilBusEng[SelectedIndex_MilBusEng].Dec_data));

                    combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;

                    //labelColoumn.SortDirection = ListSortDirection.Descending;
                    ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
                    if (view != null)
                    {
                        view.Refresh();
                    }
                    ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridMilBusEng.ItemsSource) as ListCollectionView;
                    if (view1 != null)
                    {
                        view1.Refresh();
                    }
                }
                if (SelectedIndex_MilBusEng != -1)
                {
                    icdGridListFiltered_MilBusEng.RemoveAt(SelectedIndex_MilBusEng);
                }
            }


        }

        private void CombinedInterface_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int selectedIndexMilBusEng = 0;
            int milBusLabelInsetionIndex = 0;
            bool arincLabelInserted = false;
            bool milBusLabelInserted = false;
            bool discreteLabelInserted = false;
            bool analogLabelInserted = false;
            SelectedIndex_InterfaceEng = combinedInterfaceEngFilterGrid.SelectedIndex;

            if ((SelectedIndex_InterfaceEng != -1) && (interfaceEng_FilterList.Count > 0))
            {
                if (interfaceEng_FilterList[SelectedIndex_InterfaceEng].Label.Contains("SA"))
                {
                    if (selectedIcdGridList_MilBusEng.Count > 0)
                    {

                        for (int i = 0; i < selectedIcdGridList_MilBusEng.Count; i++)
                        {
                            if (selectedIcdGridList_MilBusEng[i].paramName == interfaceEng_FilterList[SelectedIndex_InterfaceEng].paramName)
                            {
                                selectedIndexMilBusEng = i;
                                break;
                            }
                        }
                        for (int i = 0; i < icdGridList_MilBusEng.Count; i++)
                        {
                            milBusLabelInsetionIndex = i;

                            if (selectedIcdGridList_MilBusEng[selectedIndexMilBusEng].Sl_No < icdGridList_MilBusEng[i].Sl_No)
                            {
                                milBusLabelInserted = true;
                                icdGridList_MilBusEng.Insert(i, selectedIcdGridList_MilBusEng[selectedIndexMilBusEng]);
                                break;
                            }
                        }
                        if (!milBusLabelInserted && icdGridList_MilBusEng.Count > 0)
                        {
                            icdGridList_MilBusEng.Insert(milBusLabelInsetionIndex + 1, selectedIcdGridList_MilBusEng[selectedIndexMilBusEng]);
                        }
                        else
                        {
                            icdGridList_MilBusEng.Insert(milBusLabelInsetionIndex, selectedIcdGridList_MilBusEng[selectedIndexMilBusEng]);
                        }
                        selectedIcdGridList_MilBusEng.RemoveAt(selectedIndexMilBusEng);
                        interfaceEng_FilterList.RemoveAt(SelectedIndex_InterfaceEng);
                    }
                    combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
                    ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
                    if (view != null)
                    {
                        view.Refresh();
                    }
                    ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridMilBusEng.ItemsSource) as ListCollectionView;
                    if (view1 != null)
                    {
                        view1.Refresh();
                    }
                }
                else
                {
                    int selectedIndexArincEng = 0;
                    int arincLabelInsetionIndex = 0;
                    filteredSelectedIndex_ArincEng = combinedInterfaceEngFilterGrid.SelectedIndex;
                    if (selectedIcdGridList_ArincEng.Count > 0)
                    {
                        if (filteredSelectedIndex_ArincEng != -1)
                        {
                            for (int i = 0; i < selectedIcdGridList_ArincEng.Count; i++)
                            {
                                if (selectedIcdGridList_ArincEng[i].paramName == interfaceEng_FilterList[filteredSelectedIndex_ArincEng].paramName)
                                {
                                    selectedIndexArincEng = i;
                                    break;
                                }
                            }
                            for (int i = 0; i < icdGridList_ArincEng.Count; i++)
                            {
                                arincLabelInsetionIndex = i;
                                if (selectedIcdGridList_ArincEng[selectedIndexArincEng].Sl_No < icdGridList_ArincEng[i].Sl_No)
                                {
                                    arincLabelInserted = true;
                                    icdGridList_ArincEng.Insert(i, selectedIcdGridList_ArincEng[selectedIndexArincEng]);
                                    break;
                                }
                            }
                            if (!arincLabelInserted && icdGridList_ArincEng.Count > 0)
                            {
                                icdGridList_ArincEng.Insert(arincLabelInsetionIndex + 1, selectedIcdGridList_ArincEng[selectedIndexArincEng]);
                            }
                            else
                            {
                                icdGridList_ArincEng.Insert(arincLabelInsetionIndex, selectedIcdGridList_ArincEng[selectedIndexArincEng]);
                            }
                            selectedIcdGridList_ArincEng.RemoveAt(selectedIndexArincEng);
                            interfaceEng_FilterList.RemoveAt(SelectedIndex_InterfaceEng);
                        }

                        combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
                        ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
                        if (view != null)
                        {
                            view.Refresh();
                        }
                        ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridArincEng.ItemsSource) as ListCollectionView;
                        if (view1 != null)
                        {
                            view1.Refresh();
                        }
                    }


                    int selectedIndexDiscreteEng = 0;
                    int discreteLabelInsetionIndex = 0;
                    filteredSelectedIndex_DiscreteEng = combinedInterfaceEngFilterGrid.SelectedIndex;
                    if (selectedIcdGridList_DiscreteEng.Count > 0)
                    {
                        if (filteredSelectedIndex_DiscreteEng != -1)
                        {
                            for (int i = 0; i < selectedIcdGridList_DiscreteEng.Count; i++)
                            {
                                if (selectedIcdGridList_DiscreteEng[i].paramName == interfaceEng_FilterList[filteredSelectedIndex_DiscreteEng].paramName)
                                {
                                    selectedIndexDiscreteEng = i;
                                    break;
                                }
                            }
                            for (int i = 0; i < icdGridList_DiscreteEng.Count; i++)
                            {
                                discreteLabelInsetionIndex = i;
                                if (selectedIcdGridList_DiscreteEng[selectedIndexDiscreteEng].Sl_No < icdGridList_DiscreteEng[i].Sl_No)
                                {
                                    discreteLabelInserted = true;
                                    icdGridList_DiscreteEng.Insert(i, selectedIcdGridList_DiscreteEng[selectedIndexDiscreteEng]);
                                    break;
                                }
                            }
                            if (!discreteLabelInserted && icdGridList_DiscreteEng.Count > 0)
                            {
                                icdGridList_DiscreteEng.Insert(discreteLabelInsetionIndex + 1, selectedIcdGridList_DiscreteEng[selectedIndexDiscreteEng]);
                            }
                            else
                            {
                                icdGridList_DiscreteEng.Insert(discreteLabelInsetionIndex, selectedIcdGridList_DiscreteEng[selectedIndexDiscreteEng]);
                            }
                            selectedIcdGridList_DiscreteEng.RemoveAt(selectedIndexDiscreteEng);
                            interfaceEng_FilterList.RemoveAt(SelectedIndex_InterfaceEng);
                        }

                        combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
                        ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
                        if (view != null)
                        {
                            view.Refresh();
                        }
                        ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridDiscreteEng.ItemsSource) as ListCollectionView;
                        if (view1 != null)
                        {
                            view1.Refresh();
                        }
                    }

                    int selectedIndexAnalogEng = 0;
                    int analogLabelInsetionIndex = 0;
                    filteredSelectedIndex_AnalogEng = combinedInterfaceEngFilterGrid.SelectedIndex;
                    if (selectedIcdGridList_AnalogEng.Count > 0)
                    {
                        if (filteredSelectedIndex_AnalogEng != -1)
                        {
                            for (int i = 0; i < selectedIcdGridList_AnalogEng.Count; i++)
                            {
                                if (selectedIcdGridList_AnalogEng[i].paramName == interfaceEng_FilterList[filteredSelectedIndex_AnalogEng].paramName)
                                {
                                    selectedIndexAnalogEng = i;
                                    break;
                                }
                            }
                            for (int i = 0; i < icdGridList_AnalogEng.Count; i++)
                            {
                                analogLabelInsetionIndex = i;
                                if (selectedIcdGridList_AnalogEng[selectedIndexAnalogEng].Sl_No < icdGridList_AnalogEng[i].Sl_No)
                                {
                                    analogLabelInserted = true;
                                    icdGridList_AnalogEng.Insert(i, selectedIcdGridList_AnalogEng[selectedIndexAnalogEng]);
                                    break;
                                }
                            }
                            if (!analogLabelInserted && icdGridList_AnalogEng.Count > 0)
                            {
                                icdGridList_AnalogEng.Insert(analogLabelInsetionIndex + 1, selectedIcdGridList_AnalogEng[selectedIndexAnalogEng]);
                            }
                            else
                            {
                                icdGridList_AnalogEng.Insert(analogLabelInsetionIndex, selectedIcdGridList_AnalogEng[selectedIndexAnalogEng]);
                            }
                            selectedIcdGridList_AnalogEng.RemoveAt(selectedIndexAnalogEng);
                            interfaceEng_FilterList.RemoveAt(SelectedIndex_InterfaceEng);
                        }

                        combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
                        ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
                        if (view != null)
                        {
                            view.Refresh();
                        }
                        ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridAnalogEng.ItemsSource) as ListCollectionView;
                        if (view1 != null)
                        {
                            view1.Refresh();
                        }
                    }
                }

            }
        }

        private void FilterGrid_SelectionChanged_ArincEng(object sender, SelectionChangedEventArgs e)
        {
            SSMErrorDict.Clear();
            SelectedIndex_ArincEng = filterGridArincEng.SelectedIndex;
            //addIndexList.Add(SelectedIndex);
            //decodedValue.Add(icdList[SelectedIndex]);
            if (SelectedIndex_ArincEng < icdGridList_ArincEng.Count && SelectedIndex_ArincEng != -1)
            {
                if (SelectedIndex_ArincEng != -1)
                {
                    selectedIcdGridList_ArincEng.Add(new ArincICDEng(icdGridList_ArincEng[SelectedIndex_ArincEng]));
                    // selectedIcdGridList_ArincEng.Add(new ArincICDEng(icdGridList_ArincEng[SelectedIndex_ArincEng].Sl_No, icdGridList_ArincEng[SelectedIndex_ArincEng].InterfaceID, icdGridList_ArincEng[SelectedIndex_ArincEng].SID, icdGridList_ArincEng[SelectedIndex_ArincEng].source, icdGridList_ArincEng[SelectedIndex_ArincEng].Label, icdGridList_ArincEng[SelectedIndex_ArincEng].paramName, icdGridList_ArincEng[SelectedIndex_ArincEng].startBit, icdGridList_ArincEng[SelectedIndex_ArincEng].width, icdGridList_ArincEng[SelectedIndex_ArincEng].DefaultVal));
                    interfaceEng_FilterList.Add(new InterfaceEng_Entry(icdGridList_ArincEng[SelectedIndex_ArincEng].Sl_No, icdGridList_ArincEng[SelectedIndex_ArincEng].Label, icdGridList_ArincEng[SelectedIndex_ArincEng].paramName, icdGridList_ArincEng[SelectedIndex_ArincEng].startBit, icdGridList_ArincEng[SelectedIndex_ArincEng].width));
                    parameterGridViewList.Add(new InterfaceEng_Entry(icdGridList_ArincEng[SelectedIndex_ArincEng].Sl_No, icdGridList_ArincEng[SelectedIndex_ArincEng].Label, icdGridList_ArincEng[SelectedIndex_ArincEng].paramName, icdGridList_ArincEng[SelectedIndex_ArincEng].startBit, icdGridList_ArincEng[SelectedIndex_ArincEng].width, icdGridList_ArincEng[SelectedIndex_ArincEng].decData));
                    combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;

                    //labelColoumn.SortDirection = ListSortDirection.Descending;
                    ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
                    if (view != null)
                    {
                        view.Refresh();
                    }
                    ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridArincEng.ItemsSource) as ListCollectionView;
                    if (view1 != null)
                    {
                        view1.Refresh();
                    }
                }
                if (SelectedIndex_ArincEng != -1)
                {
                    icdGridListFiltered_ArincEng.RemoveAt(SelectedIndex_ArincEng);
                }
            }
        }

        private void FilterGrid_SelectionChanged_DiscreteEng(object sender, SelectionChangedEventArgs e)
        {
            SelectedIndex_DiscreteEng = filterGridDiscreteEng.SelectedIndex;
            //addIndexList.Add(SelectedIndex);
            //decodedValue.Add(icdList[SelectedIndex]);
            if (SelectedIndex_DiscreteEng < icdGridList_DiscreteEng.Count && SelectedIndex_DiscreteEng != -1)
            {
                if (SelectedIndex_DiscreteEng != -1)
                {
                    selectedIcdGridList_DiscreteEng.Add(new DiscreteICDEng(icdGridList_DiscreteEng[SelectedIndex_DiscreteEng]));
                    //selectedIcdGridList_DiscreteEng.Add(new DiscreteICDEng(icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].Sl_No, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].InterfaceID, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].SID, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].source, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].Label, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].paramName, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].startBit, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].width, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].DefaultVal));
                    interfaceEng_FilterList.Add(new InterfaceEng_Entry(icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].Sl_No, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].Label, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].paramName, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].startBit, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].width));
                    parameterGridViewList.Add(new InterfaceEng_Entry(icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].Sl_No, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].Label, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].paramName, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].startBit, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].width, icdGridList_DiscreteEng[SelectedIndex_DiscreteEng].decData));
                    combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;

                    //labelColoumn.SortDirection = ListSortDirection.Descending;
                    ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
                    if (view != null)
                    {
                        view.Refresh();
                    }
                    ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridDiscreteEng.ItemsSource) as ListCollectionView;
                    if (view1 != null)
                    {
                        view1.Refresh();
                    }
                }
                if (SelectedIndex_DiscreteEng != -1)
                {
                    icdGridListFiltered_DiscreteEng.RemoveAt(SelectedIndex_DiscreteEng);
                }
            }
        }

        private void FilterGrid_SelectionChanged_AnalogEng(object sender, SelectionChangedEventArgs e)
        {
            SelectedIndex_AnalogEng = filterGridAnalogEng.SelectedIndex;
            //addIndexList.Add(SelectedIndex);
            //decodedValue.Add(icdList[SelectedIndex]);
            if (SelectedIndex_AnalogEng < icdGridList_AnalogEng.Count && SelectedIndex_AnalogEng != -1)
            {
                if (SelectedIndex_AnalogEng != -1)
                {
                    selectedIcdGridList_AnalogEng.Add(new AnalogICDEng(icdGridList_AnalogEng[SelectedIndex_AnalogEng]));
                    //selectedIcdGridList_AnalogEng.Add(new AnalogICDEng(icdGridList_AnalogEng[SelectedIndex_AnalogEng].Sl_No, icdGridList_AnalogEng[SelectedIndex_AnalogEng].InterfaceID, icdGridList_AnalogEng[SelectedIndex_AnalogEng].SID, icdGridList_AnalogEng[SelectedIndex_AnalogEng].source, icdGridList_AnalogEng[SelectedIndex_AnalogEng].Label, icdGridList_AnalogEng[SelectedIndex_AnalogEng].paramName, icdGridList_AnalogEng[SelectedIndex_AnalogEng].startBit, icdGridList_AnalogEng[SelectedIndex_AnalogEng].width, icdGridList_AnalogEng[SelectedIndex_AnalogEng].VMin, icdGridList_AnalogEng[SelectedIndex_AnalogEng].VMax, icdGridList_AnalogEng[SelectedIndex_AnalogEng].DefaultVal));
                    interfaceEng_FilterList.Add(new InterfaceEng_Entry(icdGridList_AnalogEng[SelectedIndex_AnalogEng].Sl_No, icdGridList_AnalogEng[SelectedIndex_AnalogEng].Label, icdGridList_AnalogEng[SelectedIndex_AnalogEng].paramName, icdGridList_AnalogEng[SelectedIndex_AnalogEng].startBit, icdGridList_AnalogEng[SelectedIndex_AnalogEng].width));
                    parameterGridViewList.Add(new InterfaceEng_Entry(icdGridList_AnalogEng[SelectedIndex_AnalogEng].Sl_No, icdGridList_AnalogEng[SelectedIndex_AnalogEng].Label, icdGridList_AnalogEng[SelectedIndex_AnalogEng].paramName, icdGridList_AnalogEng[SelectedIndex_AnalogEng].startBit, icdGridList_AnalogEng[SelectedIndex_AnalogEng].width, icdGridList_AnalogEng[SelectedIndex_AnalogEng].decData));
                    combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;

                    //labelColoumn.SortDirection = ListSortDirection.Descending;
                    ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
                    if (view != null)
                    {
                        view.Refresh();
                    }
                    ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridAnalogEng.ItemsSource) as ListCollectionView;
                    if (view1 != null)
                    {
                        view1.Refresh();
                    }
                }
                if (SelectedIndex_AnalogEng != -1)
                {
                    icdGridListFiltered_AnalogEng.RemoveAt(SelectedIndex_AnalogEng);
                }
            }
        }


        string lastLabelDiscreteEng = null;
        bool useAlternateColourDiscreteEng = false;
        private void filterGrid_ColoringRowDiscreteEng(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is DiscreteICDEng rowData)
            {
                if (lastLabelDiscreteEng != rowData.Label)
                {
                    useAlternateColourDiscreteEng = !useAlternateColourDiscreteEng;
                    lastLabelDiscreteEng = rowData.Label;
                }
                if (useAlternateColourDiscreteEng)
                {
                    e.Row.Background = new SolidColorBrush(Colors.Beige);
                }
                else
                {
                    e.Row.Background = new SolidColorBrush(Colors.Bisque);
                }
            }
        }

        string lastLabelAnalogEng = null;
        bool useAlternateColourAnalogEng = false;
        private void filterGrid_ColoringRowAnalogEng(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is AnalogICDEng rowData)
            {
                if (lastLabelAnalogEng != rowData.Label)
                {
                    useAlternateColourAnalogEng = !useAlternateColourAnalogEng;
                    lastLabelAnalogEng = rowData.Label;
                }
                if (useAlternateColourAnalogEng)
                {
                    e.Row.Background = new SolidColorBrush(Colors.Beige);
                }
                else
                {
                    e.Row.Background = new SolidColorBrush(Colors.Bisque);
                }
            }
        }

        string lastLabelArincEng = null;
        bool useAlternateColourArincEng = false;
        private void filterGrid_ColoringRowArincEng(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is ArincICDEng rowData)
            {
                if (lastLabelArincEng != rowData.Label)
                {
                    useAlternateColourArincEng = !useAlternateColourArincEng;
                    lastLabelArincEng = rowData.Label;
                }
                if (useAlternateColourArincEng)
                {
                    e.Row.Background = new SolidColorBrush(Colors.Beige);
                }
                else
                {
                    e.Row.Background = new SolidColorBrush(Colors.Bisque);
                }
            }
        }

        private void filterGrid1_ColoringRowArincEng(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is ArincICDEng rowData)
            {
                if ((Convert.ToInt32(rowData.Label)) % 2 == 0 || (Convert.ToInt32(rowData.Label)) % 2 != 0)
                {
                    e.Row.Background = new SolidColorBrush(Colors.Gainsboro);
                }
                //else
                //{
                //    e.Row.Background = new SolidColorBrush(Colors.Bisque);
                //}

            }
        }

        private void filterGrid1_ColoringRowDiscreteEng(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is DiscreteICDEng rowData)
            {
                if ((Convert.ToInt32(rowData.Label)) % 2 == 0 || (Convert.ToInt32(rowData.Label)) % 2 != 0)
                {
                    e.Row.Background = new SolidColorBrush(Colors.Gainsboro);
                }
                //else
                //{
                //    e.Row.Background = new SolidColorBrush(Colors.Bisque);
                //}

            }
        }

        private void filterGrid1_ColoringRowAnalogEng(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is AnalogICDEng rowData)
            {
                if ((Convert.ToInt32(rowData.Label)) % 2 == 0 || (Convert.ToInt32(rowData.Label)) % 2 != 0)
                {
                    e.Row.Background = new SolidColorBrush(Colors.Gainsboro);
                }
                //else
                //{
                //    e.Row.Background = new SolidColorBrush(Colors.Bisque);
                //}

            }
        }

        private void SelectAll_Button_ClickArincEng(object sender, RoutedEventArgs e)
        {
            foreach (ArincICDEng gridListVal in icdGridList_ArincEng)
            {
                selectedIcdGridList_ArincEng.Add(gridListVal);
            }
            combinedInterfaceEngFilterGrid.ItemsSource = selectedIcdGridList_ArincEng;
            icdGridList_ArincEng.Clear();
            filterGridArincEng.ItemsSource = null;
            ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }
        private void DeSelectAll_Button_ClickArincEng(object sender, RoutedEventArgs e)
        {
            foreach (ArincICDEng gridListVal in selectedIcdGridList_ArincEng)
            {
                icdGridList_ArincEng.Add(gridListVal);
            }
            filterGridArincEng.ItemsSource = icdGridList_ArincEng;
            selectedIcdGridList_ArincEng.Clear();
            combinedInterfaceEngFilterGrid.ItemsSource = null;
            ListCollectionView view = CollectionViewSource.GetDefaultView(filterGridArincEng.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            //filterIcdGrid1ListArincEng.Clear();
            //filterIcdGridList = filterIcdGrid1List;
            //filterGrid.ItemsSource = filterIcdGridList;
        }
        private void CloseArincGridEng_Click(object sender, RoutedEventArgs e)
        {

            combinedInterfaceEngFilterGrid.ItemsSource = null;
            arincEngRecoridngLoaded = false;
            arincEngParameterDataLoaded = false;
            if (!arincEngRecoridngLoaded)
            {
                arincMainEngView.Visibility = Visibility.Collapsed;
                milBusMainEngView.Visibility = Visibility.Collapsed;
                arincFile.Visibility = Visibility.Visible;
            }

        }

        private void SelectAll_Button_ClickDiscreteEng(object sender, RoutedEventArgs e)
        {
            foreach (DiscreteICDEng gridListVal in icdGridList_DiscreteEng)
            {
                selectedIcdGridList_DiscreteEng.Add(gridListVal);
            }
            combinedInterfaceEngFilterGrid.ItemsSource = selectedIcdGridList_DiscreteEng;
            icdGridList_DiscreteEng.Clear();
            filterGridDiscreteEng.ItemsSource = null;
            ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }
        private void DeSelectAll_Button_ClickDiscreteEng(object sender, RoutedEventArgs e)
        {
            foreach (DiscreteICDEng gridListVal in selectedIcdGridList_DiscreteEng)
            {
                icdGridList_DiscreteEng.Add(gridListVal);
            }
            filterGridDiscreteEng.ItemsSource = icdGridList_DiscreteEng;
            selectedIcdGridList_DiscreteEng.Clear();
            combinedInterfaceEngFilterGrid.ItemsSource = null;
            ListCollectionView view = CollectionViewSource.GetDefaultView(filterGridDiscreteEng.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            //filterIcdGrid1ListArincEng.Clear();
            //filterIcdGridList = filterIcdGrid1List;
            //filterGrid.ItemsSource = filterIcdGridList;
        }
        private void CloseDiscreteGridEng_Click(object sender, RoutedEventArgs e)
        {

            combinedInterfaceEngFilterGrid.ItemsSource = null;
            discreteEngRecoridngLoaded = false;
            discreteEngParameterDataLoaded = false;
            if (!discreteEngRecoridngLoaded)
            {
                discreteMainEngView.Visibility = Visibility.Collapsed;
                arincMainEngView.Visibility = Visibility.Collapsed;
                discreteFile.Visibility = Visibility.Visible;
            }

        }

        private void SelectAll_Button_ClickAnalogEng(object sender, RoutedEventArgs e)
        {
            foreach (AnalogICDEng gridListVal in icdGridList_AnalogEng)
            {
                selectedIcdGridList_AnalogEng.Add(gridListVal);
            }
            combinedInterfaceEngFilterGrid.ItemsSource = selectedIcdGridList_AnalogEng;
            icdGridList_AnalogEng.Clear();
            filterGridAnalogEng.ItemsSource = null;
            ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }
        private void DeSelectAll_Button_ClickAnalogEng(object sender, RoutedEventArgs e)
        {
            foreach (AnalogICDEng gridListVal in selectedIcdGridList_AnalogEng)
            {
                icdGridList_AnalogEng.Add(gridListVal);
            }
            filterGridAnalogEng.ItemsSource = icdGridList_AnalogEng;
            selectedIcdGridList_AnalogEng.Clear();
            combinedInterfaceEngFilterGrid.ItemsSource = null;
            ListCollectionView view = CollectionViewSource.GetDefaultView(filterGridAnalogEng.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            //filterIcdGrid1ListArincEng.Clear();
            //filterIcdGridList = filterIcdGrid1List;
            //filterGrid.ItemsSource = filterIcdGridList;
        }
        private void CloseAnalogGridEng_Click(object sender, RoutedEventArgs e)
        {

            combinedInterfaceEngFilterGrid.ItemsSource = null;
            analogEngRecoridngLoaded = false;
            analogEngParameterDataLoaded = false;
            if (!analogEngRecoridngLoaded)
            {
                analogMainEngView.Visibility = Visibility.Collapsed;
                arincMainEngView.Visibility = Visibility.Collapsed;
                analogFile.Visibility = Visibility.Visible;
            }

        }

        //private void filterGridArincEngValuesLoadingRow(object sender, DataGridRowEventArgs e)
        //{
        //    int rowIndex = e.Row.GetIndex();
        //    for (int colIndex = 0; colIndex < filteCombinedInterfaceEngValues.Columns.Count; colIndex++)
        //    {
        //        var cell = GetCellArinc(e.Row, colIndex);
        //        if (cell == null)
        //        {
        //            continue;
        //        }
        //        cell.ClearValue(DataGridCell.BackgroundProperty);
        //        if (rowIndex == currentHeighlightedRowIndexArinc)
        //        {
        //            string header = filteCombinedInterfaceEngValues.Columns[colIndex].Header.ToString();
        //            if (header == "Time" || header == currentHeighlightedParameterArinc)
        //            {
        //                cell.Background = Brushes.Yellow;
        //            }
        //        }
        //    }
        //}
        //private DataGridCell GetCellArinc(DataGridRow row, int columnIndex)
        //{
        //    if (row == null)
        //        return null;

        //    DataGridCellsPresenter presenter = FindVisualChildArinc<DataGridCellsPresenter>(row);
        //    if (presenter == null)
        //    {
        //        row.ApplyTemplate();
        //        presenter = FindVisualChildArinc<DataGridCellsPresenter>(row);

        //    }

        //    return presenter?.ItemContainerGenerator.ContainerFromIndex(columnIndex) as DataGridCell;
        //}
        //private static T FindVisualChildArinc<T>(DependencyObject parent)
        //{
        //    T retVal = default;
        //    for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        //    {

        //        DependencyObject child = VisualTreeHelper.GetChild(parent, i);
        //        if (child is T typedChild)
        //        {

        //            retVal = typedChild;
        //        }

        //        T childOfChild = FindVisualChildArinc<T>(child);
        //        if (childOfChild != null)
        //        {
        //            retVal = childOfChild;
        //        }
        //    }
        //    return retVal;
        //}


        private string currentFilterColumn = "";
        private void ApplyFilterClickMilBus(object sender, RoutedEventArgs e)
        {
            selectedDataList_MilBusRaw.Clear();
            var selectedColumnValues = FilterListBoxMilBus.Items.OfType<CheckBox>().Where(cb => cb.IsChecked == true).Select(cb => cb.Content.ToString()).ToList();
            checkedBoxValues_MilBusRaw[currentFilterColumn] = selectedColumnValues;
            foreach (var item in recDataList_MilBusRaw.Where(r => selectedColumnValues.Contains(r.GetType().GetProperty(currentFilterColumn).GetValue(r).ToString())))
            {
                selectedDataList_MilBusRaw.Add(item);
            }
            milBusRawDataListView.ItemsSource = selectedDataList_MilBusRaw;
            ListCollectionView view = CollectionViewSource.GetDefaultView(milBusRawDataListView.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            FilterPopUp.IsOpen = false;

        }

        private void FilterButtonClickMilBus(object sender, RoutedEventArgs e)
        {
            // FilterListBox.Items.Add(filterDataList);
            var column = sender as Button;
            currentFilterColumn = column.DataContext.ToString();
            FilterTitleMilBus.Text = $"Filter{currentFilterColumn}";
            var itemInfo = typeof(MilBus.MilBus_Recorded_RawData).GetProperty(currentFilterColumn);
            var items = recDataList_MilBusRaw.Select(r => itemInfo.GetValue(r, null)?.ToString() ?? string.Empty).Distinct().ToList();
            FilterListBoxMilBus.Items.Clear();
            if (!checkedBoxValues_MilBusRaw.TryGetValue(currentFilterColumn, out List<string> oldCheckedBoxValues))
            {
                oldCheckedBoxValues = new List<string>(items);
                checkedBoxValues_MilBusRaw[currentFilterColumn] = oldCheckedBoxValues;
            }

            //FilterListBox.Items.Add(new CheckBox { Content = "SelectALL", IsChecked = true });
            bool allSelected = items.All(val => oldCheckedBoxValues.Contains(val));
            var selectAllCb = new CheckBox
            {
                Content = "Select All",
                IsChecked = allSelected
            };
            selectAllCb.Checked += (s, ev) =>
            {
                foreach (var cb in FilterListBoxMilBus.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = true;
                }
            };
            selectAllCb.Unchecked += (s, ev) =>
            {
                foreach (var cb in FilterListBoxMilBus.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = false;
                }
            };
            FilterListBoxMilBus.Items.Add(selectAllCb);
            foreach (var val in items)
            {
                bool isChecked = oldCheckedBoxValues.Contains(val);
                FilterListBoxMilBus.Items.Add(new CheckBox { Content = val, IsChecked = isChecked });
            }
            FilterPopUp.IsOpen = true;

            //v
        }

        private void MyGrid_SelectionChangedMilBus(object sender, SelectionChangedEventArgs e)
        {
            if (isSliderValSyncing)
                return;
            if (milBusRawDataListView.SelectedItem is MilBus.MilBus_Recorded_RawData row)
            {
                CurrentSelectedrow = 0;
                selectedRecordingTime = row.Time_double;
                //updateSliderFromTime(SelectedTimeValue);
                //isSyncing = true;
                //SyncByTime();
                //isSyncing = false ;
            }
            MilBus.SelectedIndexMilBus = milBusRawDataListView.SelectedIndex;

            //if (recDatasListMilBusRaw.Count > 0)
            //{
            //    var decodeWin = new MilBus_Decode_Window();
            //    decodeWin.Show();
            //}
        }

        private void MyGrid_LoadedMilBus(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = new ContextMenu();
            foreach (var column in milBusRawDataListView.Columns)
            {
                MenuItem item = new MenuItem();
                item.Header = column.Header;
                item.IsCheckable = true;
                item.IsChecked = (column.Visibility == Visibility.Visible);
                item.Tag = column;
                item.Click += ColumnVisibility_ClickMilBus;
                menu.Items.Add(item);

            }
            milBusRawDataListView.ContextMenu = menu;
            milBusRawDataListView.ContextMenu.IsOpen = false;
            //myGrid.ColumnHeaderContextMenu = menu;
        }

        private void ColumnVisibility_ClickMilBus(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            DataGridColumn col = item.Tag as DataGridColumn;
            if (item.IsChecked)
            {
                col.Visibility = Visibility.Visible;
                milBusRawDataListView.ContextMenu.IsOpen = true;
            }
            else
            {
                col.Visibility = Visibility.Collapsed;
                milBusRawDataListView.ContextMenu.IsOpen = true;
            }
        }

        private void CallMilBusDecode_Click(object sender, RoutedEventArgs e)
        {
            //if (milBusDecode)
            {
                if (recDataList_MilBusRaw.Count > 0 && milBusRawDataListView.SelectedIndex > -1)
                {
                    var milDecodeWin = new MilBus_Decode_Window();
                    milDecodeWin.Show();
                    decode_MilBusValue = false;
                }
            }
        }
        private void CloseMilBusGrid_Click(object sender, RoutedEventArgs e)
        {
            milBusRawRecordingLoaded = false;
            if (!milBusRawRecordingLoaded)
            {
                milBusMainGrid.Visibility = Visibility.Collapsed;
                btn_SyncMilBus.Visibility = Visibility.Collapsed;
                btn_SyncSlider.Visibility = Visibility.Collapsed;
                timeSlider.Visibility = Visibility.Collapsed;
                sliderMinTime.Visibility = Visibility.Collapsed;
                sliderMaxTime.Visibility = Visibility.Collapsed;
                call_MilBusDecode.Visibility = Visibility.Collapsed;
                milBusFile.Visibility = Visibility.Visible;
            }

        }



        string lastLabelMilBusEng = null;
        bool useAlternateColourMilBusEng = false;
        private void filterGrid_ColoringRowMilBusEng(object sender, DataGridRowEventArgs e)
        {

            if (e.Row.Item is MilBusICDEng rowData)
            {
                if (lastLabelMilBusEng != rowData.Label.Trim())
                {
                    useAlternateColourMilBusEng = !useAlternateColourMilBusEng;
                    lastLabelMilBusEng = rowData.Label;
                }
                if (useAlternateColourMilBusEng)
                {
                    e.Row.Background = new SolidColorBrush(Colors.Beige);
                }
                else
                {
                    e.Row.Background = new SolidColorBrush(Colors.Bisque);
                }
            }
        }

        private void filterGrid1_ColoringRowMilBusEng(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is MilBusICDEng rowData)
            {
                // if (Convert.ToInt32(filterIcdGridList[i].Reg_SA_Label.Substring(7,1))%2==0 >= Convert.ToInt32(filterIcdGrid1List[SelectedIndex1].Reg_SA_Label.Substring(7, 1))  &&
                //Convert.ToInt32(filterIcdGridList[i].Reg_SA_Label.Substring(9, 1)) >= Convert.ToInt32(filterIcdGrid1List[SelectedIndex1].Reg_SA_Label.Substring(9, 1)))

                if ((Convert.ToInt32(rowData.Label.Substring(7, 1)) % 2) == 0 || (Convert.ToInt32(rowData.Label.Substring(7, 1)) % 2) != 0 &&
                    ((Convert.ToInt32(rowData.Label.Substring(9, 1)) % 2) == 0 || (Convert.ToInt32(rowData.Label.Substring(9, 1)) % 2) != 0))
                {
                    e.Row.Background = new SolidColorBrush(Colors.Gainsboro);
                }
                //else
                //{
                //    e.Row.Background = new SolidColorBrush(Colors.Bisque);
                //}

            }
        }

        private void ParameterView_Watch_Button_ClickCombinedEng(object sender, RoutedEventArgs e)
        {
            isExpanded = true;
            if (!isExpanded) return;

            currentSelectedFormat.Text = "Decimal";
            milBusMainEngView.Visibility = Visibility.Collapsed;
            arincMainEngView.Visibility = Visibility.Collapsed;
            discreteMainEngView.Visibility = Visibility.Collapsed;
            analogMainEngView.Visibility = Visibility.Collapsed;
            btn_SyncParameters.Visibility = Visibility.Visible;
            LeftCol.Width = new GridLength(3, GridUnitType.Star);
            RightCol.Width = new GridLength(3, GridUnitType.Star);

            grids_RightCol.Width = new GridLength(0, GridUnitType.Auto);


            Grid.SetRowSpan(combinedInterfaceEngValuesgrid, 3);
            isExpanded = true;


            MilBus.filterWithTimeMilBusEng = selectedIcdGridList_MilBusEng;
            Arinc.filterWithTimeArincEng = selectedIcdGridList_ArincEng;
            Discrete.filterWithTimeDiscreteEng = selectedIcdGridList_DiscreteEng;
            Analog.filterWithTimeAnalogEng = selectedIcdGridList_AnalogEng;

            ParameterValues_PopUp(MilBus.filterWithTimeMilBusEng, Arinc.filterWithTimeArincEng,
               Discrete.filterWithTimeDiscreteEng, Analog.filterWithTimeAnalogEng);
            if (milBusEngRecordingLoaded)
            {
                btn_SyncMilBus.Visibility = Visibility.Visible;
                timeSlider.Visibility = Visibility.Visible;
                btn_SyncSlider.Visibility = Visibility.Visible;
                combinedInterfaceEngValuesgridButtons.Visibility = Visibility.Visible;

                sliderMinTime.Visibility = Visibility.Visible;
                sliderMaxTime.Visibility = Visibility.Visible;
            }
            if (arincEngRecoridngLoaded)
            {
                btn_SyncArinc.Visibility = Visibility.Visible;
                timeSlider.Visibility = Visibility.Visible;
                btn_SyncSlider.Visibility = Visibility.Visible;
                combinedInterfaceEngValuesgridButtons.Visibility = Visibility.Visible;

                sliderMinTime.Visibility = Visibility.Visible;
                sliderMaxTime.Visibility = Visibility.Visible;
            }
            if (discreteEngRecoridngLoaded)
            {
                btn_SyncDiscrete.Visibility = Visibility.Visible;
                timeSlider.Visibility = Visibility.Visible;
                btn_SyncSlider.Visibility = Visibility.Visible;
                combinedInterfaceEngValuesgridButtons.Visibility = Visibility.Visible;

                sliderMinTime.Visibility = Visibility.Visible;
                sliderMaxTime.Visibility = Visibility.Visible;
            }
            CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
            //if (milBusEngLoaded)
            //{
            //    milBusMainEngView.Visibility = Visibility.Collapsed;
            //}
            //if (arincEngLoaded)
            //{
            //    arincMainEngView.Visibility = Visibility.Collapsed;
            //}

            previousEventsLogFile = getEventLog_FileName(eventLogFileName_Mil, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId);
            LoadEventLogs(previousEventsLogFile);
            LoadCombinedInterface_ParameterComboBox();

            combinedInterfaceEngValuesgrid.Visibility = Visibility.Visible;
        }

      
        private void MyGrid_SelectionChangedMilBusValues(object sender, SelectionChangedEventArgs e)
        {
            if (isSliderValSyncing)
                return;
            selectedValueIndexMilBus = selected_InterfaceEngValues_DataGrid.SelectedIndex;
            //CurrentSelectedGrid = 1;
            if (!(selected_InterfaceEngValues_DataGrid.SelectedItem is null))
            {
                string Time = ((Dictionary<string, string>)selected_InterfaceEngValues_DataGrid.SelectedItems[0])["Time"];

                double Time_double = TimeStringToDouble(Time);
                selectedRecordingTime = Time_double;
            }
        }

        private void CloseMilBusGridEng_Click(object sender, RoutedEventArgs e)
        {
            combinedInterfaceEngFilterGrid.ItemsSource = null;
            milBusEngRecordingLoaded = false;
            milBusEngParameterDataLoaded = false;
            if (!milBusEngRecordingLoaded)
            {
                CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
                milBusFile.Visibility = Visibility.Visible;
            }

        }

        private void CloseCombinedInterfaceGridValuesWindow_Click(object sender, RoutedEventArgs e)
        {
            if (!isExpanded) return;

            if (milFileLoaded)
            {
                milBusMainEngView.Visibility = Visibility.Visible;
            }
            if (arincFileLoaded)
            {
                arincMainEngView.Visibility = Visibility.Visible;
            }
            if (discreteFileLoaded)
            {
                discreteMainEngView.Visibility = Visibility.Visible;
            }
            if (analogFileLoaded)
            {
                analogMainEngView.Visibility = Visibility.Visible;
            }

            btn_SyncParameters.Visibility = Visibility.Collapsed;

            LeftCol.Width = new GridLength(7, GridUnitType.Star);
            //RightCol.Width = new GridLength(3, GridUnitType.Star);

            grids_LeftCol.Width = new GridLength(3, GridUnitType.Star);
            grids_RightCol.Width = new GridLength(3, GridUnitType.Star);

            //grids_LeftCol.Width = new GridLength(0, GridUnitType.Star);

            Grid.SetRowSpan(combinedInterfaceEngValuesgrid, 1);
            isExpanded = false;

            selected_InterfaceEngValues_DataGrid.Columns.Clear();
            CombinedInterfaceEngParametrs.Clear();
            rowData_Interface_DecData_modify.Clear();
            rowData_Interface_DecData_unmodify.Clear();
            rowData_Eng.Clear();
            rowData_Raw.Clear();
            currentSelectedFormat.Text = "";
            combinedInterfaceEngValuesgrid.Visibility = Visibility.Collapsed;
            combinedInterfaceEngValuesgridButtons.Visibility = Visibility.Collapsed;
            CombinedMainEngValuesView.Visibility = Visibility.Visible;

        }

        private void NextTransitionCombinedInterface_Click(object sender, RoutedEventArgs e)
        {
            selectedValueInterfaceIndex = selected_InterfaceEngValues_DataGrid.SelectedIndex;
            if (selectedValueInterfaceIndex != -1)
            {
                if (comboParametersCombinedInterface.SelectedItem == null)
                {
                    return;
                }
                string selectedParameterCombinedInterface = comboParametersCombinedInterface.SelectedItem.ToString();

                if (selectedValueInterfaceIndex > -1)
                {
                    selectedTimeInterface = TimeStringToDouble(rowData_Interface_DecData_modify[selectedValueInterfaceIndex]["Time"]);
                }
                else
                {
                    selectedTimeInterface = 0;
                }

                if (rowData_Interface_DecData_modify[selectedValueInterfaceIndex].ContainsKey(selectedParameterCombinedInterface))
                {
                    prevTransitionValInterface = rowData_Interface_DecData_modify[selectedValueInterfaceIndex][selectedParameterCombinedInterface];
                }
                else
                {
                    prevTransitionValInterface = "";
                }
                for (int i = 0; i < rowData_Interface_DecData_modify.Count; i++)
                {
                    var row = rowData_Interface_DecData_modify[i];
                    double currTimeCombinedInterface = TimeStringToDouble(row["Time"]);
                    if (row.ContainsKey(selectedParameterCombinedInterface))
                    {
                        if (currTimeCombinedInterface > selectedTimeInterface)
                        {

                            currTransitionValInterface = row[selectedParameterCombinedInterface];
                            if (currTransitionValInterface != prevTransitionValInterface)
                            {
                                selectedTimeInterface = currTimeCombinedInterface;
                                currentHeighlightedRowIndex_Interface = i;
                                currentHeighlightedParameter_Interface = selectedParameterCombinedInterface;

                                selected_InterfaceEngValues_DataGrid.SelectedIndex = i;
                                selected_InterfaceEngValues_DataGrid.ScrollIntoView(selected_InterfaceEngValues_DataGrid.Items[i]);

                                break;
                            }
                        }
                    }

                }
                prevTransitionValInterface = currTransitionValInterface;
            }



        }

        private void PreviousTransitioncombinedInterface_Click(object sender, RoutedEventArgs e)
        {
            selectedValueInterfaceIndex = selected_InterfaceEngValues_DataGrid.SelectedIndex;
            if (selectedValueInterfaceIndex != -1)
            {
                if (comboParametersCombinedInterface.SelectedItem == null)
                {
                    return;
                }
                string selectedParameterCombinedInterface = comboParametersCombinedInterface.SelectedItem.ToString();

                if (selectedValueInterfaceIndex > -1)
                {
                    selectedTimeInterface = TimeStringToDouble(rowData_Interface_DecData_modify[selectedValueInterfaceIndex]["Time"]);
                }
                else
                {
                    selectedTimeInterface = 0;
                }

                if (rowData_Interface_DecData_modify[selectedValueInterfaceIndex].ContainsKey(selectedParameterCombinedInterface))
                {
                    prevTransitionValInterface = rowData_Interface_DecData_modify[selectedValueInterfaceIndex][selectedParameterCombinedInterface];
                }
                else
                {
                    prevTransitionValInterface = "";
                }


                for (int i = rowData_Interface_DecData_modify.Count - 1; i >= 0; i--)
                {
                    var row = rowData_Interface_DecData_modify[i];
                    double currTimeCombinedInterface = TimeStringToDouble(row["Time"]);
                    if (row.ContainsKey(selectedParameterCombinedInterface))
                    {
                        if (currTimeCombinedInterface < selectedTimeInterface)
                        {

                            currTransitionValInterface = row[selectedParameterCombinedInterface];
                            if (currTransitionValInterface != prevTransitionValInterface)
                            {
                                selectedTimeInterface = currTimeCombinedInterface;
                                currentHeighlightedRowIndex_Interface = i;
                                currentHeighlightedParameter_Interface = selectedParameterCombinedInterface;

                                selected_InterfaceEngValues_DataGrid.SelectedIndex = i;
                                selected_InterfaceEngValues_DataGrid.ScrollIntoView(selected_InterfaceEngValues_DataGrid.Items[i]);

                                break;
                            }
                        }
                    }
                }
                prevTransitionValInterface = currTransitionValInterface;
            }
        }
        //private void filterGridMilBusEngValuesLoadingRow(object sender, DataGridRowEventArgs e)
        //{
        //    int rowIndex = e.Row.GetIndex();
        //    for (int colIndex = 0; colIndex < filteCombinedInterfaceEngValues.Columns.Count; colIndex++)
        //    {
        //        var cell = GetCellMilBus(e.Row, colIndex);
        //        if (cell == null)
        //        {
        //            continue;
        //        }
        //        cell.ClearValue(DataGridCell.BackgroundProperty);
        //        if (rowIndex == currentHeighlightedRowIndex_CombinedInterface)
        //        {
        //            string header = filteCombinedInterfaceEngValues.Columns[colIndex].Header.ToString();
        //            if (header == "Time" || header == currentHeighlightedParameter_CombinedInterface)
        //            {
        //                cell.Background = Brushes.Yellow;
        //            }
        //        }
        //    }
        //}


        //private DataGridCell GetCellMilBus(DataGridRow row, int columnIndex)
        //{
        //    if (row == null)
        //        return null;

        //    DataGridCellsPresenter presenter = FindVisualChildMilBus<DataGridCellsPresenter>(row);
        //    if (presenter == null)
        //    {
        //        row.ApplyTemplate();
        //        presenter = FindVisualChildMilBus<DataGridCellsPresenter>(row);

        //    }

        //    return presenter?.ItemContainerGenerator.ContainerFromIndex(columnIndex) as DataGridCell;
        //}

        //private static T FindVisualChildMilBus<T>(DependencyObject parent)
        //{
        //    T retVal = default;
        //    for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        //    {

        //        DependencyObject child = VisualTreeHelper.GetChild(parent, i);
        //        if (child is T typedChild)
        //        {

        //            retVal = typedChild;
        //        }

        //        T childOfChild = FindVisualChildMilBus<T>(child);
        //        if (childOfChild != null)
        //        {
        //            retVal = childOfChild;
        //        }
        //    }
        //    return retVal;
        //}
        private void LoadCombinedInterface_ParameterComboBox()
        {
            comboParametersCombinedInterface.Items.Clear();
            //foreach(var val in milBusEngValues)
            //{
            //    List<string> param =val.Keys.ToList();
            //    param.Remove("Time");
            //    param.Remove("Label");
            //    string selectedParam = param[0];
            //    comboParametersMilBusEng.Items.Add(selectedParam);
            //}
            foreach (string param in CombinedInterfaceEngParametrs)
            {
                if (!string.IsNullOrWhiteSpace(param))
                {
                    comboParametersCombinedInterface.Items.Add(param);
                }
            }
            if (comboParametersCombinedInterface.Items.Count > 0)
            {
                comboParametersCombinedInterface.SelectedIndex = 0;
            }
        }


        private void comboInterfaceParametersSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboParametersCombinedInterface.SelectedIndex == -1)
            {
                return;
            }
        }



        private void ComboEventLogCombinedInterface_SelectionChanged(
     object sender,
     SelectionChangedEventArgs e)
        {
            if (!(comboBox_EventLogs.SelectedItem is EventLogEntry selectedRow))
                return;

            if (selected_InterfaceEngValues_DataGrid.Items.Count == 0)
                return;

            double targetTimeDouble =
                TimeStringToDouble(selectedRow.TimeLog);

            Dictionary<string, string> nearestRow = null;
            double minimumDifference = double.MaxValue;

            // Find the actual row object belonging to the DataGrid.
            foreach (var item in selected_InterfaceEngValues_DataGrid.Items)
            {
                var row = item as Dictionary<string, string>;

                if (row == null || !row.ContainsKey("Time"))
                    continue;

                double rowTime = TimeStringToDouble(row["Time"]);

                double difference = Math.Abs(rowTime - targetTimeDouble);

                if (difference < minimumDifference)
                {
                    minimumDifference = difference;
                    nearestRow = row;
                }
            }

            if (nearestRow == null)
                return;

            // Clear previous selection.
            selected_InterfaceEngValues_DataGrid.SelectedItems.Clear();

            // Select the actual DataGrid item.
            selected_InterfaceEngValues_DataGrid.SelectedItem = nearestRow;

            // Scroll to the selected row.
            selected_InterfaceEngValues_DataGrid.ScrollIntoView(nearestRow);

            selected_InterfaceEngValues_DataGrid.Focus();

            nearestTime_EventDropDown = nearestRow["Time"];
            selectedEvent = selectedRow.EventText;
        }
        private void EditEventLog_Click(object sender, RoutedEventArgs e)
        {
            EventLogEntry selectedEvent =
                comboBox_EventLogs.SelectedItem as EventLogEntry;

            if (selectedEvent == null)
            {
                MessageBox.Show("Please select an event to edit.");
                return;
            }

            string newDescription =
                Microsoft.VisualBasic.Interaction.InputBox(
                    "Edit Event",
                    "Edit Event",
                    selectedEvent.EventText).Trim();

            // Empty input means cancel or no description.
            if (string.IsNullOrWhiteSpace(newDescription))
                return;

            selectedEvent.EventText = newDescription;

            SaveEventLogs(eventLogFilePath);

            Refresh_InterfaceComboBox();

            comboBox_EventLogs.SelectedItem = selectedEvent;

            RefreshPlotWindowEvents();
        }


        private void DeleteEventLog_Click(object sender, RoutedEventArgs e)
        {
            EventLogEntry selectedEvent =
                comboBox_EventLogs.SelectedItem as EventLogEntry;

            if (selectedEvent == null)
            {
                MessageBox.Show("Please select an event to delete.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to delete this event?",
                "Delete Event",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                EventLogs.Remove(selectedEvent);

                SaveEventLogs(eventLogFilePath);

                Refresh_InterfaceComboBox();

                RefreshPlotWindowEvents();
            }
        }

        public static void UpdateEventLogList(string nearestTime, string selectedEvent)
        {
            foreach (var logs in EventLogs)
            {
                if (logs.EventText == selectedEvent && logs.TimeLog != nearestTime)
                {
                    logs.TimeLog = nearestTime;
                }
            }
        }
        private void MilBusFile_Click(object sender, RoutedEventArgs e)
        {
            if (Configure_Analysis.icdKnownFilePath == null || string.IsNullOrWhiteSpace(Configure_Analysis.icdKnownFilePath))
            {
                MessageBox.Show("Select ICD");
            }
            else
            {
                //icdLabel.Visibility = Visibility.Collapsed;
                //LRUICDList.Visibility = Visibility.Collapsed;
                string dataFolderPathMilBus = "";
                dataFolderPathMilBus = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MilBus");
                using (StreamReader reader = new StreamReader(rawFilePath))
                {
                    var lines = File.ReadAllLines(rawFilePath);
                    foreach (var line in lines)
                    {
                        var parts = line.Split(',');
                        string milBusName = parts[0];
                        string defaultpath = parts[1];

                        if (milBusName == "MilBus")
                        {
                            if (defaultpath != "default")
                            {
                                dataFolderPathMilBus = System.IO.Path.Combine(defaultpath);

                            }
                            else
                            {
                                //dataFolderPathMilBus
                            }
                        }
                    }
                }

                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    InitialDirectory = dataFolderPathMilBus,
                    //Filter = "Csv files",
                    Title = "Select CSV File"
                };
                if (openFileDialog.ShowDialog() == true)
                {
                    SelectFileFromFolder.MilBusSelectedFilePath = openFileDialog.FileName;
                    eventLogFileName_Mil = openFileDialog.SafeFileName.Split('_')[2].Split('.')[0];
                }

                checkBothFileLoaded_IsSame(0);
                if (SelectFileFromFolder.MilBusSelectedFilePath != null && SelectFileFromFolder.MilBusSelectedFilePath.Contains("Arinc"))
                {
                    MessageBox.Show(" Please Select MilBus File");
                    SelectFileFromFolder.MilBusSelectedFilePath = null;
                }

                else if (SelectFileFromFolder.MilBusSelectedFilePath != null)
                {
                    fileName.Text = eventLogFileName_Mil;
                    milFileLoaded = true;
                    if (SelectFileFromFolder.MilBusSelectedFilePath != null)
                    {
                        CombinedMainEngValuesView.Visibility = Visibility.Visible;
                        sliderGridView.Visibility = Visibility.Visible;
                        btn_SyncMilBus.Visibility = Visibility.Visible;
                        call_MilBusDecode.Visibility = Visibility.Visible;
                        sliderMaxTime.Visibility = Visibility.Visible;
                        sliderMinTime.Visibility = Visibility.Visible;
                        btn_SyncSlider.Visibility = Visibility.Visible;
                        timeSlider.Visibility = Visibility.Visible;
                        if (combinedInterfaceEngValuesgrid.Visibility == Visibility.Visible)
                        {
                            milBusMainGrid.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            milBusMainGrid.Visibility = Visibility.Visible;
                            milBusMainEngView.Visibility = Visibility.Visible;
                        }
                    }
                    else
                    {
                        milBusFile.Visibility = Visibility.Visible;
                    }
                    if (selectMilBusFolder_CLicked && !selectArincFolder_CLicked)
                    {
                        milBusMainEngView.Visibility = Visibility.Visible;
                        if (arincMainEngView.Visibility == Visibility.Collapsed)
                        {
                            arincMainEngView.Visibility = Visibility.Collapsed;
                        }
                        else if (arincMainEngView.Visibility == Visibility.Visible)
                        {
                            arincMainEngView.Visibility = Visibility.Visible;
                        }
                    }
                    else if (selectMilBusFolder_CLicked && selectArincFolder_CLicked)
                    {
                        milBusMainEngView.Visibility = Visibility.Visible;
                        //CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
                        selectMilBusFolder_CLicked = false;
                        selectArincFolder_CLicked = false;
                    }
                }


                if (SelectFileFromFolder.MilBusSelectedFilePath != null)
                {
                    icdList_MilBusRaw = MilBus.readICDMilBus(Configure_Analysis.icdKnownFilePath, icdUnknownFilePath);
                    recDataList_MilBusRaw = MilBus.readMilBusRecordedData();
                    foreach (MilBus.MilBus_Recorded_RawData time in recDataList_MilBusRaw)
                    {
                        milBusRecordingTime_double.Add(time.Time_double);
                        milBusRecordingTime_String.Add(time.Time);
                    }
                    selectedDataList_MilBusRaw = MilBus.readMilBusRecordedData();

                    DataContext = this;
                    milBusRawDataListView.ItemsSource = selectedDataList_MilBusRaw;
                    milBusRawRecordingLoaded = true;
                    runSlider();
                    milBusFile.Visibility = Visibility.Collapsed;
                }

                selectedIcdGridList_MilBusEng.Clear();
                combinedInterfaceEngFilterGrid.ItemsSource = selectedIcdGridList_MilBusEng;
                if (SelectFileFromFolder.MilBusSelectedFilePath != null)
                {


                    recList_MilBusEng = MilBus.readMilBusRecordedDataEng();
                    recDatasList_MilBusEng = MilBus.readMilBusRecordedDataEng();
                    icdList_MilBusEng = MilBus.readIcdFilterMilBusEng(Configure_Analysis.icdKnownFilePath);
                    tempIcdList_MilBusEng = MilBus.readIcdFilterMilBusEng(Configure_Analysis.icdKnownFilePath);
                    recordedLabel_MilBusEng = MilBus.getArincRecLabel();

                    icdGridList_MilBusEng = tempIcdList_MilBusEng;
                    icdGridListFiltered_MilBusEng = icdGridList_MilBusEng;
                    filterGridMilBusEng.ItemsSource = icdGridList_MilBusEng;

                    foreach (MilBus.MilBus_Recorded_DataEng time in recDatasList_MilBusEng)
                    {
                        milBusRecordingTime_double.Add(time.Time_double);
                        milBusRecordingTime_String.Add(time.Time);
                    }
                    milBusEngRecordingLoaded = true;
                    milBusEngParameterDataLoaded = true;
                    runSlider();
                }
            }


        }
        private void ArincFile_Click(object sender, RoutedEventArgs e)
        {
            if (Configure_Analysis.icdKnownFilePath == null || string.IsNullOrWhiteSpace(Configure_Analysis.icdKnownFilePath))
            {
                MessageBox.Show("Select ICD");
            }
            else
            {
                //icdLabel.Visibility = Visibility.Collapsed;
                //LRUICDList.Visibility = Visibility.Collapsed;
                string dataFolderPathArinc = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Arinc");
                using (StreamReader reader = new StreamReader(rawFilePath))
                {
                    var lines = File.ReadAllLines(rawFilePath);
                    foreach (var line in lines)
                    {
                        var parts = line.Split(',');
                        string milBusName = parts[0];
                        string defaultpath = parts[1];

                        if (milBusName == "Arinc")
                        {
                            if (defaultpath != "default")
                            {
                                dataFolderPathArinc = System.IO.Path.Combine(defaultpath);

                            }
                            else
                            {
                                //dataFolderPathMilBus
                            }
                        }
                    }
                }
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    InitialDirectory = dataFolderPathArinc,
                    //Filter = "Csv files",
                    Title = "Select CSV File"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    SelectFileFromFolder.ArincSelectedFilePath = openFileDialog.FileName;
                    eventLogFileName_Arinc = openFileDialog.SafeFileName.Split('_')[2].Split('.')[0];

                    // MessageBox.Show(openFileDialog.SafeFileName + "----->" + "ARINC FILE LOADED");

                    //SelectSoftware selectSoftware_View = new SelectSoftware();
                    //selectSoftware_View.Show();
                    //this.Close();
                }
                checkBothFileLoaded_IsSame(1);
                if (SelectFileFromFolder.ArincSelectedFilePath != null && (SelectFileFromFolder.ArincSelectedFilePath.ToLower().Contains("mil553") || SelectFileFromFolder.ArincSelectedFilePath.ToLower().Contains("Discrete")))
                {
                    MessageBox.Show(" Please Select Arinc File");
                    SelectFileFromFolder.ArincSelectedFilePath = null;
                }
                else if (SelectFileFromFolder.ArincSelectedFilePath != null)
                {
                    fileName.Text = eventLogFileName_Arinc;
                    arincFileLoaded = true;
                    if (SelectFileFromFolder.ArincSelectedFilePath != null)
                    {
                        sliderGridView.Visibility = Visibility.Visible;
                        CombinedMainEngValuesView.Visibility = Visibility.Visible;
                        call_ArincDecode.Visibility = Visibility.Visible;
                        btn_SyncArinc.Visibility = Visibility.Visible;
                        sliderMaxTime.Visibility = Visibility.Visible;
                        sliderMinTime.Visibility = Visibility.Visible;
                        btn_SyncSlider.Visibility = Visibility.Visible;
                        timeSlider.Visibility = Visibility.Visible;
                        if (combinedInterfaceEngValuesgrid.Visibility == Visibility.Visible)
                        {
                            arincMainGrid.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            arincMainGrid.Visibility = Visibility.Visible;
                            arincMainEngView.Visibility = Visibility.Visible;
                        }

                    }
                    else
                    {
                        arincFile.Visibility = Visibility.Visible;
                    }

                    if (selectArincFolder_CLicked && !selectMilBusFolder_CLicked)
                    {
                        arincMainEngView.Visibility = Visibility.Visible;
                        if (milBusMainEngView.Visibility == Visibility.Collapsed || discreteMainEngView.Visibility == Visibility.Collapsed)
                        {
                            milBusMainEngView.Visibility = Visibility.Collapsed;
                            discreteMainEngView.Visibility = Visibility.Collapsed;
                        }
                        else if (milBusMainEngView.Visibility == Visibility.Visible || discreteMainEngView.Visibility == Visibility.Collapsed)
                        {
                            milBusMainEngView.Visibility = Visibility.Visible;
                            discreteMainEngView.Visibility = Visibility.Visible;
                        }
                    }
                    else if (selectMilBusFolder_CLicked && selectArincFolder_CLicked && selectDiscreteFolder_CLicked)
                    {
                        arincMainEngView.Visibility = Visibility.Visible;
                        // CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
                        selectMilBusFolder_CLicked = false;
                        selectArincFolder_CLicked = false;
                        selectDiscreteFolder_CLicked = false;

                    }
                }

                if (SelectFileFromFolder.ArincSelectedFilePath != null)
                {

                    icdDict_ArincRaw = Arinc.readICDArinc(Configure_Analysis.icdKnownFilePath, icdUnknownFilePath);
                    recDatasList_ArincRaw = Arinc.readArincRecordedData();
                    selectedDataList_ArincRaw = Arinc.readArincRecordedData();
                    foreach (Arinc.Arinc_Recorded_Rawdata time in recDatasList_ArincRaw)
                    {
                        arincRecordingTime_double.Add(time.Time_double);
                        arincRecordingTime_String.Add(time.Time);
                    }
                    DataContext = this;
                    arincRawDataListView.ItemsSource = selectedDataList_ArincRaw;
                    arincRawRecordingLoaded = true;
                    runSlider();

                }

                selectedIcdGridList_ArincEng.Clear();
                if (SelectFileFromFolder.ArincSelectedFilePath != null)
                {
                    recList_ArincEng = Arinc.readArincRecordedDataEng();
                    icdList_ArincEng = Arinc.readIcdFilterArincEng(Configure_Analysis.icdKnownFilePath);
                    tempIcdList_ArincEng = Arinc.readIcdFilterArincEng(Configure_Analysis.icdKnownFilePath);
                    icdDict_ArincEng = Arinc.readArincICDEng(Configure_Analysis.icdKnownFilePath);

                    icdGridList_ArincEng = tempIcdList_ArincEng;
                    icdGridListFiltered_ArincEng = icdGridList_ArincEng;
                    filterGridArincEng.ItemsSource = icdGridList_ArincEng;

                    arincFile.Visibility = Visibility.Collapsed;
                    foreach (Arinc.Arinc_Recorded_DataEng time in recList_ArincEng)
                    {
                        arincRecordingTime_double.Add(time.Time_double);
                        arincRecordingTime_String.Add(time.Time);
                    }
                    arincEngRecoridngLoaded = true;
                    arincEngParameterDataLoaded = true;
                    runSlider();

                }
            }
        }
        private void DiscreteFile_Click(object sender, RoutedEventArgs e)
        {
            if (Configure_Analysis.icdKnownFilePath == null || string.IsNullOrWhiteSpace(Configure_Analysis.icdKnownFilePath))
            {
                MessageBox.Show("Select ICD");
            }
            else
            {
                //icdLabel.Visibility = Visibility.Collapsed;
                //LRUICDList.Visibility = Visibility.Collapsed;
                string dataFolderPathDiscrete = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Discrete");
                using (StreamReader reader = new StreamReader(rawFilePath))
                {
                    var lines = File.ReadAllLines(rawFilePath);
                    foreach (var line in lines)
                    {
                        var parts = line.Split(',');
                        string discreteName = parts[0];
                        string defaultpath = parts[1];

                        if (discreteName == "Discrete")
                        {
                            if (defaultpath != "default")
                            {
                                dataFolderPathDiscrete = System.IO.Path.Combine(defaultpath);

                            }
                            else
                            {
                                //dataFolderPathMilBus
                            }
                        }
                    }
                }
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    InitialDirectory = dataFolderPathDiscrete,
                    //Filter = "Csv files",
                    Title = "Select CSV File"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    SelectFileFromFolder.DiscreteSelectedFilePath = openFileDialog.FileName;
                    eventLogFileName_Discrete = openFileDialog.SafeFileName.Split('_')[2].Split('.')[0];

                    // MessageBox.Show(openFileDialog.SafeFileName + "----->" + "ARINC FILE LOADED");

                    //SelectSoftware selectSoftware_View = new SelectSoftware();
                    //selectSoftware_View.Show();
                    //this.Close();
                }
                checkBothFileLoaded_IsSame(2);
                if (SelectFileFromFolder.DiscreteSelectedFilePath != null && ((SelectFileFromFolder.DiscreteSelectedFilePath.ToLower().Contains("Arinc") || SelectFileFromFolder.DiscreteSelectedFilePath.ToLower().Contains("Analog") || SelectFileFromFolder.DiscreteSelectedFilePath.ToLower().Contains("mil553"))))
                {
                    MessageBox.Show(" Please Select Discrete File");
                    SelectFileFromFolder.DiscreteSelectedFilePath = null;
                }
                else if (SelectFileFromFolder.DiscreteSelectedFilePath != null)
                {
                    fileName.Text = eventLogFileName_Discrete;
                    discreteFileLoaded = true;

                    if (SelectFileFromFolder.DiscreteSelectedFilePath != null)
                    {
                        sliderGridView.Visibility = Visibility.Visible;
                        CombinedMainEngValuesView.Visibility = Visibility.Visible;
                        call_DiscreteDecode.Visibility = Visibility.Visible;
                        btn_SyncDiscrete.Visibility = Visibility.Visible;
                        sliderMaxTime.Visibility = Visibility.Visible;
                        sliderMinTime.Visibility = Visibility.Visible;
                        btn_SyncSlider.Visibility = Visibility.Visible;
                        timeSlider.Visibility = Visibility.Visible;
                        if (combinedInterfaceEngValuesgrid.Visibility == Visibility.Visible)
                        {
                            discreteMainGrid.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            discreteMainGrid.Visibility = Visibility.Visible;
                            discreteMainEngView.Visibility = Visibility.Visible;
                        }

                    }
                    else
                    {
                        discreteFile.Visibility = Visibility.Visible;
                    }

                    if (selectDiscreteFolder_CLicked && !selectArincFolder_CLicked)
                    {
                        discreteMainEngView.Visibility = Visibility.Visible;
                        if (discreteMainEngView.Visibility == Visibility.Collapsed)
                        {
                            discreteMainEngView.Visibility = Visibility.Collapsed;
                        }
                        else if (discreteMainEngView.Visibility == Visibility.Visible)
                        {
                            discreteMainEngView.Visibility = Visibility.Visible;
                        }
                    }
                    else if (selectDiscreteFolder_CLicked && selectArincFolder_CLicked)
                    {
                        discreteMainEngView.Visibility = Visibility.Visible;
                        // CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
                        selectDiscreteFolder_CLicked = false;
                        selectArincFolder_CLicked = false;

                    }
                }


                if (SelectFileFromFolder.DiscreteSelectedFilePath != null)
                {

                    icdDict_DiscreteRaw = Discrete.readICDDiscrete(Configure_Analysis.icdKnownFilePath, icdUnknownFilePath);
                    recDatasList_DiscreteRaw = Discrete.readDiscreteRecordedData();
                    selectedDataList_DiscreteRaw = Discrete.readDiscreteRecordedData();
                    foreach (Discrete.Discrete_Recorded_Rawdata time in recDatasList_DiscreteRaw)
                    {
                        discreteRecordingTime_double.Add(time.Time_double);
                        discreteRecordingTime_String.Add(time.Time);
                    }
                    DataContext = this;
                    discreteRawDataListView.ItemsSource = selectedDataList_DiscreteRaw;
                    discreteRawRecordingLoaded = true;
                    runSlider();

                }

                selectedIcdGridList_DiscreteEng.Clear();
                if (SelectFileFromFolder.DiscreteSelectedFilePath != null)
                {

                    recList_DiscreteEng = Discrete.readDiscreteRecordedDataEng();
                    icdList_DiscreteEng = Discrete.readIcdFilterDiscreteEng(Configure_Analysis.icdKnownFilePath);
                    tempIcdList_DiscreteEng = Discrete.readIcdFilterDiscreteEng(Configure_Analysis.icdKnownFilePath);
                    icdDict_DiscreteEng = Discrete.readDiscreteICDEng(Configure_Analysis.icdKnownFilePath);

                    icdGridList_DiscreteEng = tempIcdList_DiscreteEng;
                    icdGridListFiltered_DiscreteEng = icdGridList_DiscreteEng;
                    filterGridDiscreteEng.ItemsSource = icdGridList_DiscreteEng;

                    discreteFile.Visibility = Visibility.Collapsed;
                    foreach (Discrete.Discrete_Recorded_DataEng time in recList_DiscreteEng)
                    {
                        discreteRecordingTime_double.Add(time.Time_double);
                        discreteRecordingTime_String.Add(time.Time);
                    }
                    discreteEngRecoridngLoaded = true;
                    discreteEngParameterDataLoaded = true;
                    runSlider();

                }
            }
        }

        private void AnalogFile_Click(object sender, RoutedEventArgs e)
        {
            if (Configure_Analysis.icdKnownFilePath == null || string.IsNullOrWhiteSpace(Configure_Analysis.icdKnownFilePath))
            {
                MessageBox.Show("Select ICD");
            }
            else
            {
                //icdLabel.Visibility = Visibility.Collapsed;
                //LRUICDList.Visibility = Visibility.Collapsed;
                string dataFolderPathAnalog = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Analog");
                using (StreamReader reader = new StreamReader(rawFilePath))
                {
                    var lines = File.ReadAllLines(rawFilePath);
                    foreach (var line in lines)
                    {
                        var parts = line.Split(',');
                        string analogName = parts[0];
                        string defaultpath = parts[1];

                        if (analogName == "Analog")
                        {
                            if (defaultpath != "default")
                            {
                                dataFolderPathAnalog = System.IO.Path.Combine(defaultpath);

                            }
                            else
                            {
                                //dataFolderPathMilBus
                            }
                        }
                    }
                }
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    InitialDirectory = dataFolderPathAnalog,
                    //Filter = "Csv files",
                    Title = "Select CSV File"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    SelectFileFromFolder.AnalogSelectedFilePath = openFileDialog.FileName;
                    eventLogFileName_Analog = openFileDialog.SafeFileName.Split('_')[2].Split('.')[0];

                    // MessageBox.Show(openFileDialog.SafeFileName + "----->" + "ARINC FILE LOADED");

                    //SelectSoftware selectSoftware_View = new SelectSoftware();
                    //selectSoftware_View.Show();
                    //this.Close();
                }
                checkBothFileLoaded_IsSame(3);
                if (SelectFileFromFolder.AnalogSelectedFilePath != null && ((SelectFileFromFolder.AnalogSelectedFilePath.ToLower().Contains("Arinc") || SelectFileFromFolder.AnalogSelectedFilePath.ToLower().Contains("Discrete") || SelectFileFromFolder.AnalogSelectedFilePath.ToLower().Contains("mil553"))))
                {
                    MessageBox.Show(" Please Select Analog File");
                    SelectFileFromFolder.AnalogSelectedFilePath = null;
                }
                else if (SelectFileFromFolder.AnalogSelectedFilePath != null)
                {
                    fileName.Text = eventLogFileName_Analog;
                    analogFileLoaded = true;

                    if (SelectFileFromFolder.AnalogSelectedFilePath != null)
                    {
                        sliderGridView.Visibility = Visibility.Visible;
                        CombinedMainEngValuesView.Visibility = Visibility.Visible;
                        call_AnalogDecode.Visibility = Visibility.Visible;
                        btn_SyncAnalog.Visibility = Visibility.Visible;
                        sliderMaxTime.Visibility = Visibility.Visible;
                        sliderMinTime.Visibility = Visibility.Visible;
                        btn_SyncSlider.Visibility = Visibility.Visible;
                        timeSlider.Visibility = Visibility.Visible;
                        if (combinedInterfaceEngValuesgrid.Visibility == Visibility.Visible)
                        {
                            analogMainGrid.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            analogMainGrid.Visibility = Visibility.Visible;
                            analogMainEngView.Visibility = Visibility.Visible;
                        }

                    }
                    else
                    {
                        analogFile.Visibility = Visibility.Visible;
                    }

                    if (selectAnalogFolder_CLicked && !selectArincFolder_CLicked)
                    {
                        analogMainEngView.Visibility = Visibility.Visible;
                        if (analogMainEngView.Visibility == Visibility.Collapsed)
                        {
                            analogMainEngView.Visibility = Visibility.Collapsed;
                        }
                        else if (analogMainEngView.Visibility == Visibility.Visible)
                        {
                            analogMainEngView.Visibility = Visibility.Visible;
                        }
                    }
                    else if (selectAnalogFolder_CLicked && selectArincFolder_CLicked)
                    {
                        analogMainEngView.Visibility = Visibility.Visible;
                        // CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
                        selectAnalogFolder_CLicked = false;
                        selectArincFolder_CLicked = false;

                    }
                }


                if (SelectFileFromFolder.AnalogSelectedFilePath != null)
                {

                    icdDict_AnalogRaw = Analog.readICDAnalog(Configure_Analysis.icdKnownFilePath, icdUnknownFilePath);
                    recDatasList_AnalogRaw = Analog.readAnalogRecordedData();
                    selectedDataList_AnalogRaw = Analog.readAnalogRecordedData();
                    foreach (Analog.Analog_Recorded_Rawdata time in recDatasList_AnalogRaw)
                    {
                        analogRecordingTime_double.Add(time.Time_double);
                        analogRecordingTime_String.Add(time.Time);
                    }
                    DataContext = this;
                    analogRawDataListView.ItemsSource = selectedDataList_AnalogRaw;
                    analogRawRecordingLoaded = true;
                    runSlider();

                }

                selectedIcdGridList_AnalogEng.Clear();
                if (SelectFileFromFolder.AnalogSelectedFilePath != null)
                {

                    recList_AnalogEng = Analog.readAnalogRecordedDataEng();
                    icdList_AnalogEng = Analog.readIcdFilterAnalogEng(Configure_Analysis.icdKnownFilePath);
                    tempIcdList_AnalogEng = Analog.readIcdFilterAnalogEng(Configure_Analysis.icdKnownFilePath);
                    icdDict_AnalogEng = Analog.readAnalogICDEng(Configure_Analysis.icdKnownFilePath);

                    icdGridList_AnalogEng = tempIcdList_AnalogEng;
                    icdGridListFiltered_AnalogEng = icdGridList_AnalogEng;
                    filterGridAnalogEng.ItemsSource = icdGridList_AnalogEng;

                    analogFile.Visibility = Visibility.Collapsed;
                    foreach (Analog.Analog_Recorded_DataEng time in recList_AnalogEng)
                    {
                        analogRecordingTime_double.Add(time.Time_double);
                        analogRecordingTime_String.Add(time.Time);
                    }
                    analogEngRecoridngLoaded = true;
                    analogEngParameterDataLoaded = true;
                    runSlider();

                }
            }
        }

        private void checkBothFileLoaded_IsSame(int calledFrom)
        {
            //calledFrom = 0 is MIL
            //calledFrom = 1 IS ARINC
            //calledFrom = 2 IS DISCRETE
            //calledFrom = 2 IS ANALOG
            if (Configure_Analysis.AEMCU_ICD_selected || Configure_Analysis.KAM500_ICD_selected)
            {
                if (arincFileLoaded || milFileLoaded || discreteFileLoaded || analogFileLoaded)
                {
                    if (calledFrom == 0 && (eventLogFileName_Mil != eventLogSessionId))
                    {
                        MessageBox.Show(" Please Select MilBus file from same session");
                        milFileLoaded = false;
                        SelectFileFromFolder.MilBusSelectedFilePath = null;
                    }
                    else if (calledFrom == 1 && (eventLogFileName_Arinc != eventLogSessionId))
                    {
                        MessageBox.Show(" Please Select Arinc file from same session");
                        arincFileLoaded = false;
                        SelectFileFromFolder.ArincSelectedFilePath = null;
                    }
                    else if (calledFrom == 2 && (eventLogFileName_Discrete != eventLogSessionId))
                    {
                        MessageBox.Show(" Please Select Discrete file from same session");
                        discreteFileLoaded = false;
                        SelectFileFromFolder.DiscreteSelectedFilePath = null;
                    }
                    else if (calledFrom == 3 && (eventLogFileName_Analog != eventLogSessionId))
                    {
                        MessageBox.Show(" Please Select Analog file from same session");
                        analogFileLoaded = false;
                        SelectFileFromFolder.AnalogSelectedFilePath = null;
                    }
                }
                else if (!arincFileLoaded && !milFileLoaded && !discreteFileLoaded && !analogFileLoaded)
                {
                    if (calledFrom == 0)
                    {
                        eventLogSessionId = eventLogFileName_Mil;
                    }
                    else if (calledFrom == 1)
                    {
                        eventLogSessionId = eventLogFileName_Arinc;
                    }
                    else if (calledFrom == 2)
                    {
                        eventLogSessionId = eventLogFileName_Discrete;
                    }
                    else if (calledFrom == 3)
                    {
                        eventLogSessionId = eventLogFileName_Analog;
                    }
                }
            }

        }

        private void Select_MilBusRecorded_Data_Click(object sender, RoutedEventArgs e)
        {
            //filterIcdGrid1ListMilBusEng.Clear();
            selectMilBusFolder_CLicked = true;
            selected_InterfaceEngValues_DataGrid.Columns.Clear();
            interfaceEng_FilterList.Clear();
            rowData_Interface_DecData_modify.Clear();
            rowData_Interface_DecData_unmodify.Clear();
            combinedInterfaceEngFilterGrid.ItemsSource = null;
            milBusRawRecordingLoaded = false;
            milBusEngRecordingLoaded = false;
            milFileLoaded = false;
            if (arincFileLoaded == false)
            {
                fileName.Text = "";
            }
            if (arincEngRecoridngLoaded || arincRawRecordingLoaded || milBusRawRecordingLoaded || milBusEngRecordingLoaded || arincEngParameterDataLoaded || milBusEngParameterDataLoaded)
            {
                sliderGridView.Visibility = Visibility.Visible;
            }
            else
            {
                sliderGridView.Visibility = Visibility.Collapsed;
            }
            milBusMainGrid.Visibility = Visibility.Collapsed;
            milBusMainEngView.Visibility = Visibility.Collapsed;
            CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
            combinedInterfaceEngValuesgrid.Visibility = Visibility.Collapsed;
            milBusFile.Visibility = Visibility.Visible;
            btn_SyncMilBus.Visibility = Visibility.Collapsed;
            call_MilBusDecode.Visibility = Visibility.Collapsed;

            SelectFileFromFolder.MilBusSelectedFilePath = null;

            if (selectMilBusFolder_CLicked && selectArincFolder_CLicked)
            {
                CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
                sliderMaxTime.Visibility = Visibility.Collapsed;
                sliderMinTime.Visibility = Visibility.Collapsed;
                btn_SyncSlider.Visibility = Visibility.Collapsed;
                timeSlider.Visibility = Visibility.Collapsed;
            }
            if (selectMilBusFolder_CLicked && !selectArincFolder_CLicked)
            {

                CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
            }
        }

        private void Select_ArincRecorded_Data_Click(object sender, RoutedEventArgs e)
        {
            //filterIcdGrid1ListArincEng.Clear();
            selectArincFolder_CLicked = true;
            selected_InterfaceEngValues_DataGrid.Columns.Clear();
            interfaceEng_FilterList.Clear();
            rowData_Interface_DecData_modify.Clear();
            rowData_Interface_DecData_unmodify.Clear();
            combinedInterfaceEngFilterGrid.ItemsSource = null;
            arincEngRecoridngLoaded = false;
            arincEngParameterDataLoaded = false;
            arincRawRecordingLoaded = false;
            arincFileLoaded = false;
            if (milFileLoaded == false)
            {
                fileName.Text = "";
            }
            if (arincEngRecoridngLoaded || arincRawRecordingLoaded || milBusRawRecordingLoaded || milBusEngRecordingLoaded || arincEngParameterDataLoaded || milBusEngParameterDataLoaded)
            {
                sliderGridView.Visibility = Visibility.Visible;
            }
            else
            {
                sliderGridView.Visibility = Visibility.Collapsed;
            }
            arincMainGrid.Visibility = Visibility.Collapsed;
            arincMainEngView.Visibility = Visibility.Collapsed;
            //milBusMainEngView.Visibility = Visibility.Collapsed;
            combinedInterfaceEngValuesgrid.Visibility = Visibility.Collapsed;
            arincFile.Visibility = Visibility.Visible;
            call_ArincDecode.Visibility = Visibility.Collapsed;
            btn_SyncArinc.Visibility = Visibility.Collapsed;
            SelectFileFromFolder.ArincSelectedFilePath = null;

            if (selectMilBusFolder_CLicked && selectArincFolder_CLicked)
            {
                CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
                sliderMaxTime.Visibility = Visibility.Collapsed;
                sliderMinTime.Visibility = Visibility.Collapsed;
                btn_SyncSlider.Visibility = Visibility.Collapsed;
                timeSlider.Visibility = Visibility.Collapsed;
            }
            if (!selectMilBusFolder_CLicked && selectArincFolder_CLicked)
            {
                CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
            }
        }

        private void Select_DiscreteRecorded_Data_Click(object sender, RoutedEventArgs e)
        {
            //filterIcdGrid1ListArincEng.Clear();
            selectDiscreteFolder_CLicked = true;
            selected_InterfaceEngValues_DataGrid.Columns.Clear();
            interfaceEng_FilterList.Clear();
            rowData_Interface_DecData_modify.Clear();
            rowData_Interface_DecData_unmodify.Clear();
            combinedInterfaceEngFilterGrid.ItemsSource = null;
            discreteEngRecoridngLoaded = false;
            discreteEngParameterDataLoaded = false;
            discreteRawRecordingLoaded = false;
            discreteFileLoaded = false;
            if (milFileLoaded == false)
            {
                fileName.Text = "";
            }
            if (arincEngRecoridngLoaded || arincRawRecordingLoaded || discreteRawRecordingLoaded || discreteEngRecoridngLoaded || arincEngParameterDataLoaded || discreteEngParameterDataLoaded)
            {
                sliderGridView.Visibility = Visibility.Visible;
            }
            else
            {
                sliderGridView.Visibility = Visibility.Collapsed;
            }
            discreteMainGrid.Visibility = Visibility.Collapsed;
            discreteMainEngView.Visibility = Visibility.Collapsed;
            //milBusMainEngView.Visibility = Visibility.Collapsed;
            combinedInterfaceEngValuesgrid.Visibility = Visibility.Collapsed;
            discreteFile.Visibility = Visibility.Visible;
            call_DiscreteDecode.Visibility = Visibility.Collapsed;
            btn_SyncDiscrete.Visibility = Visibility.Collapsed;
            SelectFileFromFolder.DiscreteSelectedFilePath = null;

            if (selectDiscreteFolder_CLicked && selectArincFolder_CLicked)
            {
                CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
                sliderMaxTime.Visibility = Visibility.Collapsed;
                sliderMinTime.Visibility = Visibility.Collapsed;
                btn_SyncSlider.Visibility = Visibility.Collapsed;
                timeSlider.Visibility = Visibility.Collapsed;
            }
            if (!selectDiscreteFolder_CLicked && selectArincFolder_CLicked)
            {
                CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
            }
        }

        private void Select_AnalogRecorded_Data_Click(object sender, RoutedEventArgs e)
        {
            //filterIcdGrid1ListArincEng.Clear();
            selectAnalogFolder_CLicked = true;
            selected_InterfaceEngValues_DataGrid.Columns.Clear();
            interfaceEng_FilterList.Clear();
            rowData_Interface_DecData_modify.Clear();
            rowData_Interface_DecData_unmodify.Clear();
            combinedInterfaceEngFilterGrid.ItemsSource = null;
            analogEngRecoridngLoaded = false;
            analogEngParameterDataLoaded = false;
            analogRawRecordingLoaded = false;
            analogFileLoaded = false;
            if (milFileLoaded == false)
            {
                fileName.Text = "";
            }
            if (arincEngRecoridngLoaded || arincRawRecordingLoaded || discreteRawRecordingLoaded || discreteEngRecoridngLoaded || arincEngParameterDataLoaded || discreteEngParameterDataLoaded
                || analogEngRecoridngLoaded || analogRawRecordingLoaded || analogEngParameterDataLoaded)
            {
                sliderGridView.Visibility = Visibility.Visible;
            }
            else
            {
                sliderGridView.Visibility = Visibility.Collapsed;
            }
            analogMainGrid.Visibility = Visibility.Collapsed;
            analogMainEngView.Visibility = Visibility.Collapsed;
            //milBusMainEngView.Visibility = Visibility.Collapsed;
            combinedInterfaceEngValuesgrid.Visibility = Visibility.Collapsed;
            analogFile.Visibility = Visibility.Visible;
            call_AnalogDecode.Visibility = Visibility.Collapsed;
            btn_SyncAnalog.Visibility = Visibility.Collapsed;
            SelectFileFromFolder.AnalogSelectedFilePath = null;

            if (selectAnalogFolder_CLicked && selectArincFolder_CLicked)
            {
                CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
                sliderMaxTime.Visibility = Visibility.Collapsed;
                sliderMinTime.Visibility = Visibility.Collapsed;
                btn_SyncSlider.Visibility = Visibility.Collapsed;
                timeSlider.Visibility = Visibility.Collapsed;
            }
            if (!selectAnalogFolder_CLicked && selectArincFolder_CLicked)
            {
                CombinedMainEngValuesView.Visibility = Visibility.Collapsed;
            }
        }

        private void AddArinc_MilEngValues_Click(object sender, RoutedEventArgs e)
        {
            combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
        }

        private void AddArinc_DiscreteEngValues_Click(object sender, RoutedEventArgs e)
        {
            combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
        }

        private void AddArinc_AnalogEngValues_Click(object sender, RoutedEventArgs e)
        {
            combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
        }


        public void ParameterValues_PopUp(List<MilBusICDEng> filterWithTimeMilBusEng,
            List<ArincICDEng> filterWithTimeArincEng, List<DiscreteICDEng> filterWithTimeDiscreteEng
            , List<AnalogICDEng> filterWithTimeAnalogEng)
        {
            selected_InterfaceEngValues_DataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Time",
                Binding = new Binding("[Time]")

            });


            foreach (var param in filterWithTimeMilBusEng.Select(p => p.dictKey).Distinct())
            {
                selected_InterfaceEngValues_DataGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = param,
                    Binding = new Binding("[" + param + "]"),
                    Width = 100

                });
            }
            foreach (var param in filterWithTimeArincEng.Select(p => p.dictKey).Distinct())
            {
                selected_InterfaceEngValues_DataGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = param,
                    Binding = new Binding("[" + param + "]"),
                    Width = 100

                });
            }
            foreach (var param in filterWithTimeDiscreteEng.Select(p => p.dictKey).Distinct())
            {
                selected_InterfaceEngValues_DataGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = param,
                    Binding = new Binding("[" + param + "]"),
                    Width = 100

                });
            }
            foreach (var param in filterWithTimeAnalogEng.Select(p => p.dictKey).Distinct())
            {
                selected_InterfaceEngValues_DataGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = param,
                    Binding = new Binding("[" + param + "]"),
                    Width = 100

                });
            }

            LogMB("Before Decoding all the parametrs");

            Console.WriteLine("=========================MILBUS===============================");
            Stopwatch milDecodeTime = Stopwatch.StartNew();
            LogMB("MilBus decoding started");
            //double milFileSize = GetFileSize(SelectFileFromFolder.MilBusSelectedFilePath);
            //Console.WriteLine("File Size-->" + milFileSize);
            Console.WriteLine("Total number of rows-->" + recList_MilBusEng.Count());
            getMilBusData(MilBus.filterWithTimeMilBusEng, recList_MilBusEng, icdList_MilBusEng);
            milDecodeTime.Stop();
            LogMB("MilBus decoding stopped");
            Console.WriteLine("Time Taken -->" + milDecodeTime.Elapsed.TotalSeconds);

            Console.WriteLine("=========================ARINC===============================");
            Stopwatch arincDecodeTime = Stopwatch.StartNew();
            LogMB("Arinc decoding started");
            //double arincFileSize = GetFileSize(SelectFileFromFolder.ArincSelectedFilePath);
            //Console.WriteLine("File Size-->" + arincFileSize);
            Console.WriteLine("Total number of rows-->" + recList_ArincEng.Count());
            getArincData(Arinc.filterWithTimeArincEng, recList_ArincEng, icdDict_ArincEng);
            arincDecodeTime.Stop();
            LogMB("Arinc decoding stopped");
            Console.WriteLine("Time Taken -->" + arincDecodeTime.Elapsed.TotalSeconds);

            Console.WriteLine("=========================DICERETE===============================");
            Stopwatch discreteDecodeTime = Stopwatch.StartNew();
            LogMB("Discrete decoding started");
            //double discreteFileSize = GetFileSize(SelectFileFromFolder.DiscreteSelectedFilePath);
            //Console.WriteLine("File Size-->" + discreteFileSize);
            Console.WriteLine("Total number of rows-->" + recList_DiscreteEng.Count());
            getDiscreteData(Discrete.filterWithTimeDiscreteEng, recList_DiscreteEng, icdDict_DiscreteEng);
            discreteDecodeTime.Stop();
            LogMB("Discrete decoding stopped");
            Console.WriteLine("Time Taken -->" + discreteDecodeTime.Elapsed.TotalSeconds);

            Console.WriteLine("=========================ANALOG===============================");
            Stopwatch analogDecodeTime = Stopwatch.StartNew();
            LogMB("Analog decoding started");
            //double analogFileSize = GetFileSize(SelectFileFromFolder.AnalogSelectedFilePath);
            //Console.WriteLine("File Size-->" + analogFileSize);
            Console.WriteLine("Total number of rows-->" + recList_AnalogEng.Count());
            getAnalogData(Analog.filterWithTimeAnalogEng, recList_AnalogEng, icdDict_AnalogEng);
            analogDecodeTime.Stop();
            LogMB("Analog decoding stopped");
            Console.WriteLine("Time Taken -->" + analogDecodeTime.Elapsed.TotalSeconds);

            Console.WriteLine("=========================Sorting wrt Time===============================");
            Stopwatch sortTime = Stopwatch.StartNew();
            LogMB("Sorting all interface data started");
            rowData_Interface_DecData_modify = rowData_Interface_DecData_modify.OrderBy(x => TimeStringToDouble(x["Time"])).ToList();
            rowData_Interface_DecData_unmodify = rowData_Interface_DecData_unmodify.OrderBy(x => TimeStringToDouble(x["Time"])).ToList();
            rowData_Eng = rowData_Eng.OrderBy(x => TimeStringToDouble(x["Time"])).ToList();
            rowData_Raw = rowData_Raw.OrderBy(x => TimeStringToDouble(x["Time"])).ToList();
            sortTime.Stop();
            LogMB("Sorting all interface data stopped");
            Console.WriteLine("Time Taken -->" + sortTime.Elapsed.TotalSeconds);


            Console.WriteLine("=========================Removing Duplicate TimeStamps===============================");
            Stopwatch removeDuplicateTime = Stopwatch.StartNew();
            LogMB("Removing Duplicate TimeStamps started");
            for (int j = rowData_Interface_DecData_unmodify.Count - 1; j > 1; j--)
            {
                //  Console.WriteLine("Rem -> " + Math.Round((double)((rowData_Interface_DecData_modify.Count - j - 1) * 100.0 / rowData_Interface_DecData_modify.Count), 4).ToString() + " %");

                var dataPrev = rowData_Interface_DecData_modify[j - 1];
                var dataCur = rowData_Interface_DecData_modify[j];

                var dataEngCur = rowData_Eng[j];
                var dataRawCur = rowData_Raw[j];

                if (dataPrev["Time"] == dataCur["Time"])
                {
                    foreach (var key in dataCur.Keys.ToArray())
                    {
                        if (key != "Time")
                        {
                            if (dataCur.ContainsKey(key))
                            {
                                if (!dataPrev.ContainsKey(key))
                                {
                                    rowData_Interface_DecData_modify[j - 1][key] = dataCur[key];
                                    rowData_Interface_DecData_unmodify[j - 1][key] = dataCur[key];
                                    rowData_Eng[j - 1][key] = dataEngCur[key];
                                    rowData_Raw[j - 1][key] = dataRawCur[key];
                                }
                            }
                        }
                    }
                    rowData_Interface_DecData_modify.RemoveAt(j);
                    rowData_Interface_DecData_unmodify.RemoveAt(j);
                    rowData_Eng.RemoveAt(j);
                    rowData_Raw.RemoveAt(j);
                }
            }

            //for (int j = rowData_Eng.Count - 1; j > 1; j--)
            //{
            //    //Console.WriteLine("Rem -> " + Math.Round((double)((rowData_Eng.Count - j - 1) * 100.0 / rowData_Eng.Count), 4).ToString() + " %");

            //    var dataEngPrev = rowData_Eng[j - 1];
            //    var dataEngCur = rowData_Eng[j];

            //    if (dataEngPrev["Time"] == dataEngCur["Time"])
            //    {
            //        foreach (var key in dataEngCur.Keys.ToArray())
            //        {
            //            if (key != "Time")
            //            {
            //                if (dataEngCur.ContainsKey(key))
            //                {
            //                    if (!dataEngPrev.ContainsKey(key))
            //                    {
            //                        rowData_Eng[j - 1][key] = dataEngCur[key];
            //                    }
            //                }
            //            }
            //        }
            //        rowData_Eng.RemoveAt(j);
            //    }
            //}

            //for (int j = rowData_Raw.Count - 1; j > 1; j--)
            //{
            //    // Console.WriteLine("Rem -> " + Math.Round((double)((rowData_Raw.Count - j - 1) * 100.0 / rowData_Raw.Count), 4).ToString() + " %");

            //    var dataEngPrev = rowData_Raw[j - 1];
            //    var dataEngCur = rowData_Raw[j];

            //    if (dataEngPrev["Time"] == dataEngCur["Time"])
            //    {
            //        foreach (var key in dataEngCur.Keys.ToArray())
            //        {
            //            if (key != "Time")
            //            {
            //                if (dataEngCur.ContainsKey(key))
            //                {
            //                    if (!dataEngPrev.ContainsKey(key))
            //                    {
            //                        rowData_Raw[j - 1][key] = dataEngCur[key];
            //                    }
            //                }
            //            }
            //        }
            //        rowData_Raw.RemoveAt(j);
            //    }
            //}

            removeDuplicateTime.Stop();
            LogMB("Removing Duplicate TimeStamps Stopped....\n");
            Console.WriteLine("Time Taken -->" + removeDuplicateTime.Elapsed.TotalSeconds);


            //Console.WriteLine("Duplicating Previous Data Started");
            Console.WriteLine("=========================Duplicating Previous Data===============================");
            Stopwatch duplicateDataTime = Stopwatch.StartNew();
            LogMB("Duplicating Previous Data Started");

            double currentTime = TimeStringToDouble(rowData_Interface_DecData_modify[rowData_Interface_DecData_modify.Count - 1]["Time"]);
            for (int j = 0; j < rowData_Interface_DecData_modify.Count; j++)
            {
                currentTime = TimeStringToDouble(rowData_Interface_DecData_modify[j]["Time"]);
                //Console.WriteLine("Dup -> " + Math.Round((double)((j) * 100.0 / rowData_Interface_DecData_modify.Count), 4).ToString() + " %");
                {
                    foreach (var param in interfaceSelectedParametrs)
                    {
                        if (j == 0)
                        {
                            if (!rowData_Interface_DecData_modify[j].ContainsKey(param.dictKey))
                            {
                                rowData_Interface_DecData_modify[j][param.dictKey] = "  ";
                                rowData_Interface_DecData_unmodify[j][param.dictKey] = "  ";
                                rowData_Eng[j][param.dictKey] = "  ";
                                rowData_Raw[j][param.dictKey] = "  ";
                            }
                        }
                        else
                        {
                            if (!rowData_Interface_DecData_modify[j].ContainsKey(param.dictKey))
                            {
                                if (rowData_Interface_DecData_modify[j - 1].ContainsKey(param.dictKey))
                                {
                                    if ((parametersArincEng.Contains(param.dictKey) && arincLastRecordedtime >= currentTime) ||
                                  (parametersDiscreteEng.Contains(param.dictKey) && discreteLastRecordedtime >= currentTime) ||
                                  (parametersAnalogEng.Contains(param.dictKey) && analogLastRecordedtime >= currentTime))
                                    {
                                        rowData_Interface_DecData_modify[j][param.dictKey] = rowData_Interface_DecData_modify[j - 1][param.dictKey];
                                        rowData_Interface_DecData_unmodify[j][param.dictKey] = rowData_Interface_DecData_modify[j - 1][param.dictKey];
                                        rowData_Eng[j][param.dictKey] = rowData_Interface_DecData_modify[j - 1][param.dictKey];
                                        rowData_Raw[j][param.dictKey] = rowData_Interface_DecData_modify[j - 1][param.dictKey];
                                    }
                                    else
                                    {
                                        rowData_Interface_DecData_modify[j][param.dictKey] = "  ";
                                        rowData_Interface_DecData_unmodify[j][param.dictKey] = "  ";
                                        rowData_Eng[j][param.dictKey] = "  ";
                                        rowData_Raw[j][param.dictKey] = "  ";
                                    }
                                }
                                else
                                {
                                    rowData_Interface_DecData_modify[j][param.dictKey] = "  ";
                                    rowData_Interface_DecData_unmodify[j][param.dictKey] = "  ";
                                    rowData_Eng[j][param.dictKey] = "  ";
                                    rowData_Raw[j][param.dictKey] = "  ";
                                }
                            }
                        }
                    }
                }
            }


            //currentTime = TimeStringToDouble(rowData_Eng[rowData_Eng.Count - 1]["Time"]);
            //for (int j = 0; j < rowData_Eng.Count; j++)
            //{
            //    currentTime = TimeStringToDouble(rowData_Eng[j]["Time"]);
            //    // Console.WriteLine("Dup -> " + Math.Round((double)((j) * 100.0 / rowData_Eng.Count), 4).ToString() + " %");
            //    {
            //        foreach (var param in interfaceSelectedParametrs)
            //        {
            //            if (j == 0)
            //            {
            //                if (!rowData_Eng[j].ContainsKey(param.dictKey))
            //                {
            //                    rowData_Eng[j][param.dictKey] = "  ";
            //                }
            //            }
            //            else
            //            {
            //                if (!rowData_Eng[j].ContainsKey(param.dictKey))
            //                {
            //                    if (rowData_Eng[j - 1].ContainsKey(param.dictKey))
            //                    {
            //                        if ((parametersArincEng.Contains(param.dictKey) && arincLastRecordedtime >= currentTime) ||
            //                      (parametersDiscreteEng.Contains(param.dictKey) && discreteLastRecordedtime >= currentTime) ||
            //                      (parametersAnalogEng.Contains(param.dictKey) && analogLastRecordedtime >= currentTime))
            //                        {
            //                            rowData_Eng[j][param.dictKey] = rowData_Eng[j - 1][param.dictKey];
            //                        }
            //                        else
            //                        {
            //                            rowData_Eng[j][param.dictKey] = "  ";
            //                        }
            //                    }
            //                    else
            //                    {
            //                        rowData_Eng[j][param.dictKey] = "  ";
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            //currentTime = TimeStringToDouble(rowData_Raw[rowData_Raw.Count - 1]["Time"]);
            //for (int j = 0; j < rowData_Raw.Count; j++)
            //{
            //    currentTime = TimeStringToDouble(rowData_Raw[j]["Time"]);
            //    //Console.WriteLine("Dup -> " + Math.Round((double)((j) * 100.0 / rowData_Raw.Count), 4).ToString() + " %");
            //    {
            //        foreach (var param in interfaceSelectedParametrs)
            //        {
            //            if (j == 0)
            //            {
            //                if (!rowData_Raw[j].ContainsKey(param.dictKey))
            //                {
            //                    rowData_Raw[j][param.dictKey] = "  ";
            //                }
            //            }
            //            else
            //            {
            //                if (!rowData_Raw[j].ContainsKey(param.dictKey))
            //                {
            //                    if (rowData_Raw[j - 1].ContainsKey(param.dictKey))
            //                    {
            //                        if ((parametersArincEng.Contains(param.dictKey) && arincLastRecordedtime >= currentTime) ||
            //                      (parametersDiscreteEng.Contains(param.dictKey) && discreteLastRecordedtime >= currentTime) ||
            //                      (parametersAnalogEng.Contains(param.dictKey) && analogLastRecordedtime >= currentTime))
            //                        {
            //                            rowData_Raw[j][param.dictKey] = rowData_Raw[j - 1][param.dictKey];
            //                        }
            //                        else
            //                        {
            //                            rowData_Raw[j][param.dictKey] = "  ";
            //                        }
            //                    }
            //                    else
            //                    {
            //                        rowData_Raw[j][param.dictKey] = "  ";
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            duplicateDataTime.Stop();
            LogMB("Duplicating Previous Data Stopped.\n");
            Console.WriteLine("Time Taken -->" + duplicateDataTime.Elapsed.TotalSeconds);


            Console.WriteLine("=========================Displaying in UI===============================");
            Stopwatch displayDataTime = Stopwatch.StartNew();
            LogMB("Before Loading to UI");
            (selected_InterfaceEngValues_DataGrid.ItemsSource) = new List<Dictionary<string, string>>();
            ((List<Dictionary<string, string>>)(selected_InterfaceEngValues_DataGrid.ItemsSource)).Clear();
            ((List<Dictionary<string, string>>)(selected_InterfaceEngValues_DataGrid.ItemsSource)).AddRange(rowData_Interface_DecData_unmodify);
            displayDataTime.Stop();
            LogMB("After loading to UI\n");
            Console.WriteLine("Time Taken -->" + displayDataTime.Elapsed.TotalSeconds);


            ContextMenu menu = new ContextMenu();
            foreach (var column in selected_InterfaceEngValues_DataGrid.Columns)
            {
                MenuItem item = new MenuItem();
                item.Header = column.Header;
                item.IsCheckable = true;
                item.IsChecked = (column.Visibility == Visibility.Visible);
                item.Tag = column;
                item.Click += ColumnVisibility_ClickCombinedInterface_HideColumns;
                menu.Items.Add(item);

            }
            selected_InterfaceEngValues_DataGrid.ContextMenu = menu;
            selected_InterfaceEngValues_DataGrid.ContextMenu.IsOpen = false;

        }
        public static void getMilBusData(List<MilBusICDEng> filterWithTimeMilBusEng, List<MilBus.MilBus_Recorded_DataEng> recList_MilBusEng, List<MilBusICDEng> icdList_MilBusEng)
        {
            List<string> labelsMilBusEng = new List<string>();
            if (recList_MilBusEng.Count > 0)
                milLastRecordedTime = recList_MilBusEng[recList_MilBusEng.Count - 1].Time_double;



            foreach (MilBusICDEng param in MilBus.filterWithTimeMilBusEng)
            {
                parametersCompareString.Add(param.dictKey);
                parametersMilBusEng.Add(param.dictKey);
                if (!labelsMilBusEng.Contains(param.Label))
                {
                    labelsMilBusEng.Add(param.Label);
                }
                interfaceSelectedParametrs.Add(new ICDEng(param.InterfaceID, param.SID, param.paramName, Convert.ToString(param.source), param.startBit, param.width, param.Label, param.DefaultVal, param.encoding));
            }


            for (int i = 0; i < recList_MilBusEng.Count; i++)
            {

                // Console.WriteLine("MilBus Decoding -> " + Math.Round((double)((i + 1) * 100.0 / recList_MilBusEng.Count), 4).ToString() + " %");

                Dictionary<string, string> row_decData = new Dictionary<string, string>();
                Dictionary<string, string> rowRaw = new Dictionary<string, string>();
                Dictionary<string, string> rowFullRaw = new Dictionary<string, string>();
                Dictionary<string, string> rowEng = new Dictionary<string, string>();

                row_decData["Time"] = recList_MilBusEng[i].Time;
                rowRaw["Time"] = recList_MilBusEng[i].Time;
                rowFullRaw["Time"] = recList_MilBusEng[i].Time;
                rowEng["Time"] = recList_MilBusEng[i].Time;

                Dictionary<string, MilBusICDEng> decoded_params = new Dictionary<string, MilBusICDEng>();
                decoded_params = recList_MilBusEng[i].decodeMilBusEng();

                foreach (var param in parametersMilBusEng)
                {
                    if (decoded_params.ContainsKey(param))
                    {
                        MilBusICDEng decodedParam = decoded_params[param];
                        row_decData[param] = decoded_params[param].Dec_data;
                        rowRaw[param] = decoded_params[param].Dec_data;
                        if (decoded_params[param].Dec_data != "--")
                        {
                            rowFullRaw[decoded_params[param].dictKey] = recList_MilBusEng[i].words_raw[(Convert.ToInt32((decoded_params[param].Label.ToLower().Split('w')[1])) - 1)];

                            rowEng[decoded_params[param].dictKey] = Math.Round((Convert.ToInt32(decoded_params[param].Dec_data) * Convert.ToDouble(decoded_params[param].LSB)) + Convert.ToDouble(decoded_params[param].minVal), 2).ToString();
                        }
                        else
                        {
                            rowFullRaw[decoded_params[param].dictKey] = decoded_params[param].Dec_data;
                            rowEng[decoded_params[param].dictKey] = decoded_params[param].Dec_data;
                        }
                    }
                }
                rowData_Interface_DecData_modify.Add(row_decData);
                rowData_Interface_DecData_unmodify.Add(rowRaw);
                rowData_Eng.Add(rowEng);
                rowData_Raw.Add(rowFullRaw);
            }
        }


        public static void getArincData(List<ArincICDEng> filterWithTimeArincEng, List<Arinc.Arinc_Recorded_DataEng> recList_ArincEng, Dictionary<string, List<ArincICDEng>> icdDict_ArincEng)
        {
            List<string> labelsArincEng = new List<string>();
            if (recList_ArincEng.Count > 0)
                arincLastRecordedtime = recList_ArincEng[recList_ArincEng.Count - 1].Time_double;


            foreach (ArincICDEng param in Arinc.filterWithTimeArincEng)
            {
                parametersCompareString.Add(param.dictKey);
                parametersArincEng.Add(param.dictKey);
                if (!labelsArincEng.Contains(param.Label))
                {
                    labelsArincEng.Add(param.Label);
                }
                interfaceSelectedParametrs.Add(new ICDEng(param.InterfaceID, param.SID, param.paramName, Convert.ToString(param.source), param.startBit, param.width, param.Label, param.DefaultVal, param.encoding));
            }


            for (int i = 0; i < recList_ArincEng.Count; i++)
            {
                string label = recList_ArincEng[i].Label;
                //Console.WriteLine("Arinc Decoding -> " + Math.Round((double)((i + 1) * 100.0 / recList_ArincEng.Count), 4).ToString() + " %");

                Dictionary<string, string> row_decData = new Dictionary<string, string>();
                Dictionary<string, string> rowRaw = new Dictionary<string, string>();
                Dictionary<string, string> rowFullRaw = new Dictionary<string, string>();
                Dictionary<string, string> rowEng = new Dictionary<string, string>();

                row_decData["Time"] = recList_ArincEng[i].Time;
                rowFullRaw["Time"] = recList_ArincEng[i].Time;
                rowEng["Time"] = recList_ArincEng[i].Time;
                rowRaw["Time"] = recList_ArincEng[i].Time;

                Dictionary<string, ArincICDEng> decoded_params = new Dictionary<string, ArincICDEng>();
                decoded_params = recList_ArincEng[i].decode();

                foreach (var param in parametersArincEng)
                {
                    if (decoded_params.ContainsKey(param))
                    {
                        ArincICDEng decodedParam = decoded_params[param];
                        row_decData[decoded_params[param].dictKey] = decoded_params[param].decData;
                        rowRaw[decoded_params[param].dictKey] = decoded_params[param].decData;
                        rowFullRaw[decoded_params[param].dictKey] = recList_ArincEng[i].RawData;
                        rowEng[decoded_params[param].dictKey] = getEngValue_Arinc(decodedParam);
                    }
                }
                rowData_Interface_DecData_modify.Add(row_decData);
                rowData_Interface_DecData_unmodify.Add(rowRaw);
                rowData_Eng.Add(rowEng);
                rowData_Raw.Add(rowFullRaw);
            }
        }
        public static void getDiscreteData(List<DiscreteICDEng> filterWithTimeDiscreteEng, List<Discrete.Discrete_Recorded_DataEng> recList_DiscreteEng, Dictionary<string, List<DiscreteICDEng>> icdList_DiscreteEng)
        {
            List<string> labelsDiscreteEng = new List<string>();
            if (recList_DiscreteEng.Count > 0)
                discreteLastRecordedtime = recList_DiscreteEng[recList_DiscreteEng.Count - 1].Time_double;
            foreach (DiscreteICDEng param in filterWithTimeDiscreteEng)
            {
                parametersDiscreteEng.Add(param.dictKey);
                parametersCompareString.Add(param.dictKey);
                if (!labelsDiscreteEng.Contains(Convert.ToString(param.source)))
                {
                    labelsDiscreteEng.Add(Convert.ToString(param.source));
                }
                interfaceSelectedParametrs.Add(new ICDEng(param.InterfaceID, param.SID, param.paramName, Convert.ToString(param.source), param.startBit, param.width, param.Label, param.DefaultVal, param.encoding));
            }


            for (int i = 0; i < recList_DiscreteEng.Count; i++)
            {
                string label = recList_DiscreteEng[i].Channel;
                Dictionary<string, string> row_decData = new Dictionary<string, string>();
                Dictionary<string, string> rowRaw = new Dictionary<string, string>();
                Dictionary<string, string> rowFullRaw = new Dictionary<string, string>();
                Dictionary<string, string> rowEng = new Dictionary<string, string>();

                row_decData["Time"] = recList_DiscreteEng[i].Time;
                rowFullRaw["Time"] = recList_DiscreteEng[i].Time;
                rowEng["Time"] = recList_DiscreteEng[i].Time;
                rowRaw["Time"] = recList_DiscreteEng[i].Time;


                Dictionary<string, DiscreteICDEng> decoded_params = new Dictionary<string, DiscreteICDEng>();
                decoded_params = recList_DiscreteEng[i].decode();

                foreach (var param in parametersDiscreteEng)
                {
                    if (decoded_params.ContainsKey(param))
                    {
                        DiscreteICDEng decodedParam = decoded_params[param];
                        row_decData[param] = decoded_params[param].decData;
                        rowRaw[param] = decoded_params[param].decData;
                        rowFullRaw[decoded_params[param].dictKey] = recList_DiscreteEng[i].RawData;
                        rowEng[decoded_params[param].dictKey] = ((Convert.ToInt32(decoded_params[param].decData) * Convert.ToDouble(decoded_params[param].LSB)) + Convert.ToDouble(decoded_params[param].minVal)).ToString();

                    }
                }
                rowData_Interface_DecData_modify.Add(row_decData);
                rowData_Interface_DecData_unmodify.Add(rowRaw);
                rowData_Eng.Add(rowEng);
                rowData_Raw.Add(rowFullRaw);
            }
        }

        public static void getAnalogData(List<AnalogICDEng> filterWithTimeAnalogEng, List<Analog.Analog_Recorded_DataEng> recList_AnalogEng, Dictionary<string, List<AnalogICDEng>> icdList_AnalogEng)
        {
            List<string> labelsAnalogEng = new List<string>();
            if (recList_AnalogEng.Count > 0)
                analogLastRecordedtime = recList_AnalogEng[recList_AnalogEng.Count - 1].Time_double;


            foreach (AnalogICDEng param in filterWithTimeAnalogEng)
            {
                parametersAnalogEng.Add(param.dictKey);
                parametersCompareString.Add(param.dictKey);
                if (!labelsAnalogEng.Contains(Convert.ToString(param.source)))
                {
                    labelsAnalogEng.Add(Convert.ToString(param.source));
                }
                interfaceSelectedParametrs.Add(new ICDEng(param.InterfaceID, param.SID, param.paramName, Convert.ToString(param.source), param.startBit, param.width, param.Label, param.DefaultVal, param.encoding));
            }


            for (int i = 0; i < recList_AnalogEng.Count; i++)
            {
                //Console.WriteLine("Analog Decoding -> " + Math.Round((double)((i + 1) * 100.0 / recList_AnalogEng.Count), 4).ToString() + " %");
                string label = recList_AnalogEng[i].Channel;

                Dictionary<string, string> row_decData = new Dictionary<string, string>();
                Dictionary<string, string> rowRaw = new Dictionary<string, string>();
                Dictionary<string, string> rowFullRaw = new Dictionary<string, string>();
                Dictionary<string, string> rowEng = new Dictionary<string, string>();

                row_decData["Time"] = recList_AnalogEng[i].Time;
                rowFullRaw["Time"] = recList_AnalogEng[i].Time;
                rowEng["Time"] = recList_AnalogEng[i].Time;
                rowRaw["Time"] = recList_AnalogEng[i].Time;


                Dictionary<string, AnalogICDEng> decoded_params = new Dictionary<string, AnalogICDEng>();
                decoded_params = recList_AnalogEng[i].decode();


                foreach (var param in parametersAnalogEng)
                {
                    if (decoded_params.ContainsKey(param))
                    {
                        AnalogICDEng decodedParam = decoded_params[param];
                        row_decData[param] = decoded_params[param].decData;
                        rowRaw[param] = decoded_params[param].decData;
                        rowFullRaw[decoded_params[param].dictKey] = recList_AnalogEng[i].RawData;
                        rowEng[decoded_params[param].dictKey] = ((Convert.ToInt32(decoded_params[param].decData) * Convert.ToDouble(decoded_params[param].LSB)) + Convert.ToDouble(decoded_params[param].minVal)).ToString();

                    }
                }
                rowData_Interface_DecData_modify.Add(row_decData);
                rowData_Interface_DecData_unmodify.Add(rowRaw);
                rowData_Eng.Add(rowEng);
                rowData_Raw.Add(rowFullRaw);
            }
        }

        public static string getEngValue_Arinc(ArincICDEng decoded_param)
        {
            string paramData = "";
            if (decoded_param.decData != "--")
            {
                if (decoded_param.ssm_Type == "Type_1")
                {
                    if (decoded_param.ssm_Value == "0")
                    {
                        paramData = ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                    else if (decoded_param.ssm_Value == "3")
                    {
                        paramData = ((((((~Convert.ToInt32(decoded_param.decData)) + 1) & ((1 << decoded_param.width) - 1)) * Convert.ToDouble(decoded_param.LSB)) * (-1.0)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                    else
                    {
                        paramData = "INVALID" + "_" + ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                }

                else if (decoded_param.ssm_Type == "Type_2")
                {
                    if (decoded_param.ssm_Value == "0" || decoded_param.ssm_Value == "3")
                    {
                        paramData = ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                    else
                    {
                        paramData = "INVALID" + "_" + ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                }
                else if (decoded_param.ssm_Type == "Type_3")
                {
                    if (decoded_param.ssm_Value == "0")
                    {
                        paramData = ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                    else
                    {
                        paramData = "INVALID" + "_" + ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                }

                else if (decoded_param.ssm_Type == "Type_5")
                {
                    if (decoded_param.ssm_Value == "0" || decoded_param.ssm_Value == "2")
                    {
                        paramData = ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                    else if (decoded_param.ssm_Value == "3")
                    {
                        paramData = ((((((~Convert.ToInt32(decoded_param.decData)) + 1) & ((1 << decoded_param.width) - 1)) * Convert.ToDouble(decoded_param.LSB)) * (-1.0)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                    else
                    {
                        paramData = "INVALID" + "_" + ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                }

                else if (decoded_param.ssm_Type == "Type_6")
                {
                    if (decoded_param.ssm_Value == "0" || decoded_param.ssm_Value == "1" || decoded_param.ssm_Value == "2")
                    {
                        paramData = ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                    else if (decoded_param.ssm_Value == "3")
                    {
                        paramData = ((((((~Convert.ToInt32(decoded_param.decData)) + 1) & ((1 << decoded_param.width) - 1)) * Convert.ToDouble(decoded_param.LSB)) * (-1.0)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                    }
                }
                else
                {
                    paramData = ((Convert.ToInt32(decoded_param.decData) * Convert.ToDouble(decoded_param.LSB)) + Convert.ToDouble(decoded_param.minVal)).ToString();
                }
            }
            else
            {
                paramData = decoded_param.decData;
            }
            return paramData;
        }


       
        public void GenerateCSV_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Generating File Started");
            ConsolidatedDataPath = System.IO.Path.Combine(ConsolidatedDataFolder, "ConsolidatedData_"+eventLogSessionId);
            generateConsolidatedFile(ConsolidatedDataPath,rowData_Eng, interfaceSelectedParametrs);
            Console.WriteLine("Generating File Finished");

            MessageBox.Show(".CSV and .BIN files are Generated");
        }
        public static void generateConsolidatedFile(string filePath, List<Dictionary<string, string>> selectedParamDataEng, List<ICDEng> selectedParamICD)
        {
            //Decimal Data
            //using (StreamWriter writerDecimal = new StreamWriter(ParameterDataPath))
            //{
            //    using (StreamWriter writerHexa = new StreamWriter(ParameterDataPathHexa))
            //    {
            using (StreamWriter writerEng = new StreamWriter(filePath))
            {
                // writer.WriteLine($"A0, A1={selectedParametrs.Count},86, D1={selectedParamData.Count},calculate size of D1 ");
                //writerDecimal.Write("Time,");
                writerEng.Write("Time,");
                //writerHexa.Write("Time,");
                foreach (var param in selectedParamICD)
                {
                    //writerDecimal.Write(param.paramName + ",");
                    writerEng.Write(param.paramName + ",");
                    //writerHexa.Write(param.paramName + ",");
                }
                //writerDecimal.WriteLine();
                writerEng.WriteLine();
                //writerHexa.WriteLine();
                //string Time = "";
                for (int i = 0; i < selectedParamDataEng.Count; i++)
                {
                    //Dictionary<string, string> dataDec = selectedParamData[i];
                    Dictionary<string, string> dataEng = selectedParamDataEng[i];
                    //Dictionary<string, string> dataHex = selectedParamDataHexa[i];

                    //writerDecimal.Write(dataDec["Time"] + ",");
                    writerEng.Write(dataEng["Time"] + ",");
                    //writerHexa.Write(dataHex["Time"] + ",");
                    foreach (var param in selectedParamICD)
                    {
                        try
                        {
                            //writerDecimal.Write(dataDec[param.dictKey] + ",");
                            writerEng.Write(dataEng[param.dictKey] + ",");
                            //writerHexa.Write(dataHex[param.dictKey] + ",");
                        }
                        catch
                        {
                            //writerDecimal.Write("--" + ",");
                            writerEng.Write("  " + ",");
                            //writerHexa.Write("--" + ",");
                            Console.WriteLine(i);
                            Console.WriteLine(param.dictKey);
                        }
                    }
                    //writerDecimal.WriteLine();
                    writerEng.WriteLine();
                    //writerHexa.WriteLine();
                }
            }
            //    }
            //}
        }


        private void ColumnVisibility_ClickCombinedInterface_HideColumns(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            DataGridColumn col = item.Tag as DataGridColumn;
            if (item.IsChecked)
            {
                col.Visibility = Visibility.Visible;
                selected_InterfaceEngValues_DataGrid.ContextMenu.IsOpen = true;
            }
            else
            {
                col.Visibility = Visibility.Collapsed;
                selected_InterfaceEngValues_DataGrid.ContextMenu.IsOpen = true;
            }
        }


        private void DisplayHexaDecimalValue_Click(object sender, RoutedEventArgs e)
        {
            currentSelectedFormat.Text = "HexaDecimal";
            for (int ind = 0; ind < rowData_Interface_DecData_modify.Count(); ind++)
            {
                int i = 0;
                var data = rowData_Interface_DecData_modify[ind];
                var dataRaw = rowData_Interface_DecData_unmodify[ind];
                List<string> keys = new List<string>();
                List<string> values = new List<string>();
                foreach (var key in data.Keys)
                {
                    if (i++ >= rowsToSkip)
                    {
                        keys.Add(key);
                        if (dataRaw[key] == "--")
                        {
                            values.Add(dataRaw[key]);
                        }
                        else
                        {
                            values.Add(Convert.ToString(Convert.ToUInt32(dataRaw[key], 10), 16));
                        }
                    }
                }
                i = 0;
                foreach (var key in keys)
                {
                    rowData_Interface_DecData_modify[ind][key] = values[i++];
                }
            }
            selected_InterfaceEngValues_DataGrid.ItemsSource = rowData_Interface_DecData_modify;
            ListCollectionView view = CollectionViewSource.GetDefaultView(selected_InterfaceEngValues_DataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        int rowsToSkip = 1;
        private void DisplayBinaryValue_Click(object sender, RoutedEventArgs e)
        {
            currentSelectedFormat.Text = "Binary";
            for (int ind = 0; ind < rowData_Interface_DecData_modify.Count(); ind++)
            {
                int i = 0;
                var data = rowData_Interface_DecData_modify[ind];
                var dataRaw = rowData_Interface_DecData_unmodify[ind];
                List<string> keys = new List<string>();
                List<string> values = new List<string>();
                foreach (var key in data.Keys)
                {
                    if (i++ >= rowsToSkip)
                    {
                        keys.Add(key);
                        if (dataRaw[key] == "--")
                        {
                            values.Add(dataRaw[key]);
                        }
                        else
                        {
                            values.Add(Convert.ToString(Convert.ToUInt32(dataRaw[key], 10), 2));
                        }
                    }
                }
                i = 0;
                foreach (var key in keys)
                {
                    rowData_Interface_DecData_modify[ind][key] = values[i++];
                }
            }
            selected_InterfaceEngValues_DataGrid.ItemsSource = rowData_Interface_DecData_modify;
            ListCollectionView view = CollectionViewSource.GetDefaultView(selected_InterfaceEngValues_DataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        private void DisplaydecimalValue_Click(object sender, RoutedEventArgs e)
        {
            currentSelectedFormat.Text = "Decimal";
            for (int ind = 0; ind < rowData_Interface_DecData_modify.Count(); ind++)
            {
                int i = 0;
                var data = rowData_Interface_DecData_modify[ind];
                var dataRaw = rowData_Interface_DecData_unmodify[ind];
                List<string> keys = new List<string>();
                List<string> values = new List<string>();
                foreach (var key in data.Keys)
                {
                    if (i++ >= rowsToSkip)
                    {
                        keys.Add(key);
                        if (dataRaw[key] == "--")
                        {
                            values.Add(dataRaw[key]);
                        }
                        else
                        {
                            values.Add(Convert.ToString(Convert.ToUInt32(dataRaw[key], 10), 10));
                        }
                    }
                }
                i = 0;
                foreach (var key in keys)
                {
                    rowData_Interface_DecData_modify[ind][key] = values[i++];
                }
            }
            selected_InterfaceEngValues_DataGrid.ItemsSource = rowData_Interface_DecData_modify;
            ListCollectionView view = CollectionViewSource.GetDefaultView(selected_InterfaceEngValues_DataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        private void DisplayOctalValue_Click(object sender, RoutedEventArgs e)
        {
            currentSelectedFormat.Text = "Octal";
            for (int ind = 0; ind < rowData_Interface_DecData_modify.Count(); ind++)
            {
                int i = 0;
                var data = rowData_Interface_DecData_modify[ind];
                var dataRaw = rowData_Interface_DecData_unmodify[ind];
                List<string> keys = new List<string>();
                List<string> values = new List<string>();
                foreach (var key in data.Keys)
                {
                    if (i++ >= rowsToSkip)
                    {
                        keys.Add(key);
                        if (dataRaw[key] == "--")
                        {
                            values.Add(dataRaw[key]);
                        }
                        else
                        {
                            values.Add(Convert.ToString(Convert.ToUInt32(dataRaw[key], 10), 8));
                        }
                    }
                }
                i = 0;
                foreach (var key in keys)
                {
                    rowData_Interface_DecData_modify[ind][key] = values[i++];
                }
            }
            selected_InterfaceEngValues_DataGrid.ItemsSource = rowData_Interface_DecData_modify;
            ListCollectionView view = CollectionViewSource.GetDefaultView(selected_InterfaceEngValues_DataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        private void DisplayEngineeringValue_Click(object sender, RoutedEventArgs e)
        {
            currentSelectedFormat.Text = "Engineering_Value";
            for (int ind = 0; ind < rowData_Interface_DecData_modify.Count(); ind++)
            {
                int i = 0;
                var data = rowData_Interface_DecData_modify[ind];
                var dataRaw = rowData_Eng[ind];
                List<string> keys = new List<string>();
                List<string> values = new List<string>();
                foreach (var key in data.Keys)
                {
                    if (i++ >= rowsToSkip)
                    {
                        keys.Add(key);
                        values.Add(dataRaw[key]);
                    }
                }
                i = 0;
                foreach (var key in keys)
                {
                    rowData_Interface_DecData_modify[ind][key] = values[i++];
                }
            }
            selected_InterfaceEngValues_DataGrid.ItemsSource = rowData_Interface_DecData_modify;
            ListCollectionView view = CollectionViewSource.GetDefaultView(selected_InterfaceEngValues_DataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        private void DisplayRawValue_Click(object sender, RoutedEventArgs e)
        {
            currentSelectedFormat.Text = "Raw_Value";
            for (int ind = 0; ind < rowData_Interface_DecData_modify.Count(); ind++)
            {
                int i = 0;
                var data = rowData_Interface_DecData_modify[ind];
                var dataRaw = rowData_Interface_DecData_unmodify[ind];
                List<string> keys = new List<string>();
                List<string> values = new List<string>();
                foreach (var key in data.Keys)
                {
                    if (i++ >= rowsToSkip)
                    {
                        keys.Add(key);
                        if (dataRaw[key] == "--")
                        {
                            values.Add(dataRaw[key]);
                        }
                        else
                        {
                            values.Add(Convert.ToString(((Convert.ToUInt32(dataRaw[key], 10) * Convert.ToDouble(dataRaw["LSB"])) - Convert.ToDouble(dataRaw["MinValue"]))));
                        }
                    }
                }
                i = 0;
                foreach (var key in keys)
                {
                    rowData_Interface_DecData_modify[ind][key] = values[i++];
                }
            }
            selected_InterfaceEngValues_DataGrid.ItemsSource = rowData_Interface_DecData_modify;
            ListCollectionView view = CollectionViewSource.GetDefaultView(selected_InterfaceEngValues_DataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        private void DisplayFullRawValue_Click(object sender, RoutedEventArgs e)
        {
            currentSelectedFormat.Text = "Raw_Value";

            for (int ind = 0; ind < rowData_Interface_DecData_modify.Count(); ind++)
            {
                int i = 0;
                var data = rowData_Interface_DecData_modify[ind];
                var dataRaw = rowData_Raw[ind];
                List<string> keys = new List<string>();
                List<string> values = new List<string>();
                foreach (var key in data.Keys)
                {
                    if (i++ >= rowsToSkip)
                    {
                        keys.Add(key);
                        values.Add(dataRaw[key]);
                    }
                }
                i = 0;
                foreach (var key in keys)
                {
                    rowData_Interface_DecData_modify[ind][key] = values[i++];
                }
            }
            selected_InterfaceEngValues_DataGrid.ItemsSource = rowData_Interface_DecData_modify;
            ListCollectionView view = CollectionViewSource.GetDefaultView(selected_InterfaceEngValues_DataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }
        private void LookUpTable_Click(object sender, RoutedEventArgs e)
        {
            currentSelectedFormat.Text = "LookUp_Table";

            for (int ind = 0; ind < rowData_Interface_DecData_modify.Count(); ind++)
            {
                int i = 0;
                var data = rowData_Interface_DecData_modify[ind];
                var dataRaw = rowData_Interface_DecData_unmodify[ind];
                var decimalData = "--";
                List<string> keys = new List<string>();
                List<string> values = new List<string>();
                foreach (var key in data.Keys)
                {
                    if (i++ >= rowsToSkip)
                    {
                        foreach (var lookUpdata in lookUpTableDict)
                        {

                            if (dataRaw[key] == "--")
                            {
                                decimalData = "--";
                            }
                            else
                            {
                                decimalData = Convert.ToString(Convert.ToUInt32(dataRaw[key], 10));
                            }
                            if (decimalData == Convert.ToString(lookUpdata.Key))
                            {

                                keys.Add(key);
                                values.Add(lookUpTableDict[Convert.ToString(lookUpdata.Key)]);
                            }
                        }
                    }
                }
                i = 0;
                foreach (var key in keys)
                {
                    rowData_Interface_DecData_modify[ind][key] = values[i++];
                }
            }
            selected_InterfaceEngValues_DataGrid.ItemsSource = rowData_Interface_DecData_modify;
            ListCollectionView view = CollectionViewSource.GetDefaultView(selected_InterfaceEngValues_DataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        private void Analysis_Log_Click(object sender, RoutedEventArgs e)
        {
            if (milFileLoaded || arincFileLoaded)
            {
                analysis_UerName = Microsoft.VisualBasic.Interaction.InputBox("Enter UserName performing Analysis", "Add Analysis Log Details", "").ToLower();

                analysisLogFilePath = getAnalysisLogFileName(eventLogFileName_Mil, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId, analysis_UerName);
                LoadAnalysisLogs(analysisLogFilePath);

                if (!string.IsNullOrWhiteSpace(analysis_UerName))
                {
                    if (!userNamesDict_AnalysisLog.ContainsKey(analysis_UerName))
                    {
                        userNamesDict_AnalysisLog[analysis_UerName] = analysis_UerName;
                        using (StreamWriter writer = new StreamWriter(analysisUserNamesFileName, true))
                        {
                            writer.WriteLine($"{analysis_UerName}");
                        }
                    }
                    AnalysisLog analysisLogWindow = new AnalysisLog();
                    {
                        analysisLogWindow.Show();
                    }
                }
            }
            else if (Configure_Analysis.NvRamDataLoaded)
            {
                analysis_UerName = Microsoft.VisualBasic.Interaction.InputBox("Enter UserName performing Analysis", "Add Analysis Log Details", "").ToLower();
                eventLogFileName_NvRam = LSS_MainWindow.LSS_fileName;

                analysisLogFilePath = getAnalysisLogFileName(LSS_MainWindow.LSS_fileName, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId, analysis_UerName);


                LoadAnalysisLogs(analysisLogFilePath);

                if (!string.IsNullOrWhiteSpace(analysis_UerName))
                {
                    if (!userNamesDict_AnalysisLog.ContainsKey(analysis_UerName))
                    {
                        userNamesDict_AnalysisLog[analysis_UerName] = analysis_UerName;
                        using (StreamWriter writer = new StreamWriter(analysisUserNamesFileName, true))
                        {
                            writer.WriteLine($"{analysis_UerName}");
                        }
                    }
                    AnalysisLog analysisLogWindow = new AnalysisLog();
                    {
                        analysisLogWindow.Show();
                    }
                }
            }
            else
            {
                MessageBox.Show("Select a Session before adding Analysis Log");
            }
        }
        private void Show_Analysis_Log(object sender, MouseButtonEventArgs e)
        {
            enteredUserNames = AnalysisLogs_UserNames(analysisUserNamesFileName);
            ContextMenu menu = new ContextMenu();
            foreach (var column in enteredUserNames)
            {
                MenuItem item = new MenuItem();
                item.Header = column;
                item.IsCheckable = false;
                item.Visibility = Visibility.Visible;
                item.IsChecked = false;
                item.Tag = column;
                item.Click += showAnalysisLog_UserNameList;
                menu.Items.Add(item);
            }
            Analysis_Log.ContextMenu = menu;
        }
        private void showAnalysisLog_UserNameList(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;

            analysis_UerName = Microsoft.VisualBasic.Interaction.InputBox("Enter UserName performing Analysis", "Add Analysis Log Details", item.Header.ToString()).ToLower();
            if (!string.IsNullOrWhiteSpace(analysis_UerName))
            {
                if (milFileLoaded || arincFileLoaded)
                {
                    analysisLogFilePath = getAnalysisLogFileName(eventLogFileName_Mil, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId, analysis_UerName);
                }
                else if (Configure_Analysis.NvRamDataLoaded)
                {
                    eventLogFileName_NvRam = LSS_MainWindow.LSS_fileName;
                    string nvRamFileName = eventLogFileName_NvRam;
                    analysisLogFilePath = getAnalysisLogFileName(nvRamFileName, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId, analysis_UerName);

                }

                LoadAnalysisLogs(analysisLogFilePath);
                AnalysisLog analysisLogWindow = new AnalysisLog();
                if (!string.IsNullOrWhiteSpace(analysis_UerName))
                {
                    if (!userNamesDict_AnalysisLog.ContainsKey(analysis_UerName))
                    {
                        userNamesDict_AnalysisLog[analysis_UerName] = analysis_UerName;
                        using (StreamWriter writer = new StreamWriter(analysisUserNamesFileName, true))
                        {
                            writer.WriteLine($"{analysis_UerName}");
                        }
                    }
                    analysisLogWindow.Show();
                }
            }

        }
        public string getAnalysisLogFileName(string milFileName, string arincFileName, string discreteFileName, string analogFileName, string sessionID, string Analysis_UserName)
        {
            string fileName = null;

            if ((sessionID == milFileName && sessionID == arincFileName && sessionID == discreteFileName && sessionID == analogFileName) && (milFileName != null && arincFileName != null && discreteFileName != null && analogFileName != null))

            {
                fileName = analysisLogFolder + "Analysis_Log_" + milFileName + "_" + Analysis_UserName + ".csv";

            }
            else if (milBusEngRecordingLoaded || milBusRawRecordingLoaded || milFileLoaded)
            {
                fileName = analysisLogFolder + "Analysis_Log_" + milFileName + "_" + Analysis_UserName + ".csv";

            }
            else if (arincEngRecoridngLoaded || arincRawRecordingLoaded || arincFileLoaded)
            {
                fileName = analysisLogFolder + "Analysis_Log_" + arincFileName + "_" + Analysis_UserName + ".csv";

            }
            else if (discreteEngRecoridngLoaded || discreteRawRecordingLoaded || discreteFileLoaded)
            {
                fileName = analysisLogFolder + "Analysis_Log_" + discreteFileName + "_" + Analysis_UserName + ".csv";

            }
            else if (analogEngRecoridngLoaded || analogRawRecordingLoaded || analogFileLoaded)
            {
                fileName = analysisLogFolder + "Analysis_Log_" + analogFileName + "_" + Analysis_UserName + ".csv";

            }
            else if (Configure_Analysis.NvRamDataLoaded)
            {
                string nvRamFileName = milFileName;
                fileName = analysisLogFolder + "Analysis_Log_" + nvRamFileName + "_" + Analysis_UserName + ".csv";
            }
            return fileName;
        }
        public void LoadAnalysisLogs(string filePath)
        {
            AnalysisLogs.Clear();

            if (!File.Exists(filePath))
            {
                //RefreshComboBox();
                return;
            }
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                string analysisLogs = "";
                for (int i = 0; i < parts.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(parts[i]))
                    {
                        parts[i] = parts[i].TrimEnd();
                        analysisLogs += parts[i];
                        if (i < parts.Length - 1)
                        {
                            analysisLogs += ", ";
                        }
                        else
                        {
                            if (parts[i].Substring(parts[i].Length - 1, 1) != ".")
                            {
                                analysisLogs += ".";
                            }
                        }
                    }
                }
                //if (!string.IsNullOrWhiteSpace(analysisLogs))
                {
                    AnalysisLogs.Add(new AnalysisLogEntry
                        (analysisLogFilePath, analysisLogs));
                }
            }

        }
        public static List<string> AnalysisLogs_UserNames(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            List<string> tempEnteredUserNames = new List<string>();
            foreach (var line in lines)
            {
                //var parts = line.Split(',');
                //string users= parts[0];

                if (!string.IsNullOrWhiteSpace(line))
                    tempEnteredUserNames.Add(line);
            }
            return tempEnteredUserNames;
            //RefreshComboBox();
        }

        private void Test_SetUp_Click(object sender, RoutedEventArgs e)
        {
            if (milFileLoaded || arincFileLoaded || discreteFileLoaded || analogFileLoaded)
            {
                testSetUpFilePath = getTestSetupFileName(eventLogFileName_Mil, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId);
                LoadTestSetup(testSetUpFilePath);
                TestSetUP testSetupWindow = new TestSetUP();
                testSetupWindow.Show();

            }
            else if (Configure_Analysis.NvRamDataLoaded)
            {
                testSetUpFilePath = getTestSetupFileName(LSS_MainWindow.LSS_fileName, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId);
                eventLogFileName_NvRam = LSS_MainWindow.LSS_fileName;
                LoadTestSetup(testSetUpFilePath);
                TestSetUP testSetupWindow = new TestSetUP();
                testSetupWindow.Show();
            }
            else
            {
                MessageBox.Show("Select a Session before adding TestSetup");
            }
        }
        public string getTestSetupFileName(string milFileName, string arincFileName, string discreteFileName, string analogFileName, string sessionID)
        {
            string fileName = null;

            if ((sessionID == milFileName && sessionID == arincFileName && sessionID == discreteFileName && sessionID == analogFileName) && (milFileName != null && arincFileName != null && discreteFileName != null && analogFileName != null))
            {
                fileName = testsetUpFolder + "Testsetup_" + milFileName + ".csv";

            }
            else if (milBusEngRecordingLoaded || milBusRawRecordingLoaded || milFileLoaded)
            {
                fileName = testsetUpFolder + "Testsetup_" + milFileName + ".csv";

            }
            else if (arincEngRecoridngLoaded || arincRawRecordingLoaded || arincFileLoaded)
            {
                fileName = testsetUpFolder + "Testsetup_" + arincFileName + ".csv";

            }
            else if (discreteEngRecoridngLoaded || discreteRawRecordingLoaded || discreteFileLoaded)
            {
                fileName = testsetUpFolder + "Testsetup_" + discreteFileName + ".csv";

            }
            else if (analogEngRecoridngLoaded || analogRawRecordingLoaded || analogFileLoaded)
            {
                fileName = testsetUpFolder + "Testsetup_" + analogFileName + ".csv";

            }
            else if (Configure_Analysis.NvRamDataLoaded)
            {
                string nvRamFileName = milFileName;
                fileName = testsetUpFolder + "Testsetup_" + nvRamFileName + ".csv";
            }
            return fileName;
        }
        public void LoadTestSetup(string filePath)
        {
            TestSetup.Clear();

            if (!File.Exists(filePath))
            {
                //RefreshComboBox();
                return;
            }
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                string testsetup = parts[0];
                //string testsetup = "";
                if (parts.Length > 1)
                {
                    testsetup = "";
                    for (int i = 0; i < parts.Length; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(parts[i]))
                        {
                            parts[i] = parts[i].Trim();
                            testsetup += parts[i];
                            if (i < parts.Length - 1)
                            {
                                testsetup += ", ";
                            }
                            else
                            {
                                if (parts[i].Substring(parts[i].Length - 1, 1) != ".")
                                {
                                    testsetup += ".";
                                }
                            }
                        }
                    }
                }
                //if (!string.IsNullOrWhiteSpace(testsetup))
                {
                    TestSetup.Add(new TestSetupEntry
                        (testSetUpFilePath, testsetup));
                }
            }

        }


        private void ParameterGridView_Watch_Button_ClickCombinedEng(object sender, RoutedEventArgs e)
        {
            isExpanded = true;
            if (!isExpanded) return;

            milBusMainEngView.Visibility = Visibility.Collapsed;
            arincMainEngView.Visibility = Visibility.Collapsed;
            btn_SyncParameters.Visibility = Visibility.Visible;
            parameterGrid.Visibility = Visibility.Visible;
            LeftCol.Width = new GridLength(3, GridUnitType.Star);
            RightCol.Width = new GridLength(3, GridUnitType.Star);

            grids_RightCol.Width = new GridLength(0, GridUnitType.Auto);


            Grid.SetRowSpan(parameterGrid, 3);
            isExpanded = true;

            ParameterValues_PopUp(MilBus.filterWithTimeMilBusEng, Arinc.filterWithTimeArincEng,
                Discrete.filterWithTimeDiscreteEng, Analog.filterWithTimeAnalogEng);

            CreateParamHeaders(parameterGridViewList);
            CreateParameterBinaryColumns(parameterGridViewList);
            parameterGridViewDict = GetParameterBinaryData(parameterGridViewList);
            ParamBinaryGrid.ItemsSource = parameterGridViewDict;
            ListCollectionView view = CollectionViewSource.GetDefaultView(ParamBinaryGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        private void CreateParamHeaders(List<InterfaceEng_Entry> SelectedparametersList)
        {
            ParamHeaderGrid.Columns.Clear();
            ParamHeaderGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Time",
                Binding = new Binding("Time"),
                Width = 100,
                FontSize = 20
            });
            foreach (var param in SelectedparametersList)
            {
                for (int i = 0; i < param.width; i++)
                {

                }

                ParamHeaderGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = param.paramName,
                    Binding = new Binding(param.paramName),
                    Width = 200,
                    FontSize = 20
                });

            }

        }
        private void CreateParameterBinaryColumns(List<InterfaceEng_Entry> SelectedparametersList)
        {
            ParamBinaryGrid.Columns.Clear();
            ParamBinaryGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "",
                Binding = new Binding("Time"),
                Width = 100
            });
            foreach (var param in SelectedparametersList)
            {
                for (int i = 0; i < param.width; i++)
                {
                    ParamBinaryGrid.Columns.Add(new DataGridTextColumn
                    {
                        Header = $"b{i}",
                        FontSize = 20,
                        Binding = new Binding($"{param.paramName}_b{i}"),
                        Width = 200 / param.width
                    });
                }
            }
        }
        private int Paramaterstartcolindex = 7;
        private HashSet<string> _cellHighlight = new HashSet<string>();
        public Dictionary<String, Tuple<double, double>> parametersbound = new Dictionary<string, Tuple<double, double>>();
        public Dictionary<String, Tuple<double, double>> parametersbound1 = new Dictionary<string, Tuple<double, double>>();
        private void Bounds_Click(object sender, RoutedEventArgs e)
        {
            loadparams();
            loadparams2();

            {
                for (int row = 0; row < selected_InterfaceEngValues_DataGrid.Items.Count; row++)
                {
                    for (int col = Paramaterstartcolindex; col < selected_InterfaceEngValues_DataGrid.Columns.Count; col++)
                    {

                        object HeaderObj = selected_InterfaceEngValues_DataGrid.Columns[col].Header;
                        string header = HeaderObj.ToString().Trim();
                        if (string.IsNullOrEmpty(header)) continue;
                        if (!parametersbound.ContainsKey(header))
                            continue;
                        string celltext = GetCellValue(row, col);

                        if (string.IsNullOrEmpty(header)) continue;

                        double value;
                        if (double.TryParse(celltext, out value))
                        {
                            double min = parametersbound[header].Item1;
                            double max = parametersbound[header].Item2;

                            if (value < min || value > max)

                            {
                                _cellHighlight.Add(row + "," + col);


                            }
                        }
                    }

                }

            }
            selected_InterfaceEngValues_DataGrid.Items.Refresh();
            ListCollectionView view = CollectionViewSource.GetDefaultView(selected_InterfaceEngValues_DataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }

        }

        public string GetCellValue(int rowindex, int colindex)
        {
            // DataGridCell content = (DataGridCell)content.ItemContainerGenerator.ContainerFromIndex(rowindex);

            if (rowindex < 0 || rowindex >= selected_InterfaceEngValues_DataGrid.Items.Count) return "";
            if (colindex < 0 || colindex >= selected_InterfaceEngValues_DataGrid.Columns.Count) return "";

            DataGridRow row = selected_InterfaceEngValues_DataGrid.ItemContainerGenerator.ContainerFromIndex(rowindex) as DataGridRow;

            if (row == null) return "";

            FrameworkElement content = selected_InterfaceEngValues_DataGrid.Columns[colindex].GetCellContent(row);


            if (content == null) return "";

            TextBlock tb = content as TextBlock;
            if (tb == null) return "";
            return tb.Text ?? "";
        }

        public void loadparams()
        {

            for (int i = 0; i < icdList_ArincEng.Count; i++)
            {
                string max = icdList_ArincEng[i].maxVal;

                string min = icdList_ArincEng[i].minVal;
                string parameter = icdList_ArincEng[i].dictKey;

                // combine.Add(new AllParams(parameter, max, min));

                double maxval;
                double minval;
                bool maxok = double.TryParse(max, out maxval);
                bool minok = double.TryParse(min, out minval);
                //bool maximumok = 1;

                if (minok && maxok)
                {
                    parametersbound[parameter] = new Tuple<double, double>(minval, maxval);
                }
            }
        }
        public void loadparams2()
        {
            for (int i = 0; i < icdList_MilBusEng.Count; i++)
            {

                string max = icdList_MilBusEng[i].maxVal;
                string min = icdList_MilBusEng[i].minVal;
                //this.paramName + "|" + this.Label.Substring(7, 1) + "-" + this.Label.Substring(9, 1) + "-" + this.startBit + "-" + this.width;
                string parameter = icdList_MilBusEng[i].paramName + "|" + icdList_MilBusEng[i].Label.Substring(7, 1) + "-" + icdList_MilBusEng[i].Label.Substring(9, 1) + "-" + icdList_MilBusEng[i].startBit + "-" + icdList_MilBusEng[i].width;

                //combine.Add(new AllParams(parameter, max, min));

                double maxval;
                double minval;
                bool maxok = double.TryParse(max, out maxval);
                bool minok = double.TryParse(min, out minval);
                //bool maximumok = 1;

                if (minok && maxok)
                {
                    parametersbound[parameter] = new Tuple<double, double>(minval, maxval);
                }
            }

        }

        private List<Dictionary<string, string>> GetParameterBinaryData(List<InterfaceEng_Entry> SelectedparametersList)
        {
            ParameterValues_PopUp(MilBus.filterWithTimeMilBusEng, Arinc.filterWithTimeArincEng,
                   Discrete.filterWithTimeDiscreteEng, Analog.filterWithTimeAnalogEng);

            string value = "";
            List<Dictionary<string, string>> rows = new List<Dictionary<string, string>>();
            for (int i = 0; i < rowData_Interface_DecData_modify.Count; i++)
            {
                Dictionary<string, string> row = new Dictionary<string, string>();
                row["Time"] = rowData_Interface_DecData_modify[i]["Time"];
                int j = 0;
                var data = rowData_Interface_DecData_modify[i];
                List<string> keys = new List<string>();
                foreach (var param in SelectedparametersList)
                {
                    foreach (var key in data.Keys)
                    {
                        if (j++ >= 6)
                        {
                            keys.Add(key);
                            value = (Convert.ToString(Convert.ToUInt32(data[key], 10), 2)).PadLeft(32, '0');

                            int startIndex = (param.startBit);
                            int endIndex = (param.startBit + param.width);
                            for (int k = 0; k < 32; k++)
                            {
                                if (k < endIndex && k >= startIndex)
                                {
                                    row[$"{param.paramName}_b{k}"] = (value[k]).ToString();
                                }
                                else
                                {
                                    // row[$"{param.paramName}_b{ k}"] ="";
                                }
                            }

                        }


                    }
                    j = 0;


                }

                rows.Add(row);
            }
            return rows;
        }


        private void ReplaySession_Click(object sender, RoutedEventArgs e)
        {
            if (arincFileLoaded)
            {

                foreach (ArincICDEng gridListVal in icdGridList_ArincEng)
                {
                    selectedIcdGridList_ArincEng.Add(gridListVal);
                }
            }
            else
            {
                MessageBox.Show("Select ArincFile");
            }
            combinedInterfaceEngFilterGrid.ItemsSource = selectedIcdGridList_ArincEng;
            foreach (var data in selectedIcdGridList_ArincEng)
            {
                if (!SSMErrorDict.ContainsKey(data.dictKey))
                {
                    SSMErrorDict[data.dictKey] = 0;
                }
            }
            Arinc.filterWithTimeArincEng = selectedIcdGridList_ArincEng;
            ParameterValues_PopUp(MilBus.filterWithTimeMilBusEng, Arinc.filterWithTimeArincEng,
                Discrete.filterWithTimeDiscreteEng, Analog.filterWithTimeAnalogEng);


        }

        private void Replay_Click(object sender, RoutedEventArgs e)
        {
            if (arincFileLoaded || milFileLoaded || discreteFileLoaded || analogFileLoaded)
            {
                foreach (MilBusICDEng gridListVal in icdGridList_MilBusEng)
                {
                    selectedIcdGridList_MilBusEng.Add(gridListVal);
                }
                foreach (ArincICDEng gridListVal in icdGridList_ArincEng)
                {
                    selectedIcdGridList_ArincEng.Add(gridListVal);
                }
                foreach (DiscreteICDEng gridListVal in icdGridList_DiscreteEng)
                {
                    selectedIcdGridList_DiscreteEng.Add(gridListVal);
                }
                foreach (AnalogICDEng gridListVal in icdGridList_AnalogEng)
                {
                    selectedIcdGridList_AnalogEng.Add(gridListVal);
                }

                for (int i = 0; i < icdGridList_MilBusEng.Count; i++)
                {
                    interfaceEng_FilterList.Add(new InterfaceEng_Entry(icdGridList_MilBusEng[i].Sl_No, icdGridList_MilBusEng[i].Label, icdGridList_MilBusEng[i].paramName, icdGridList_MilBusEng[i].startBit, icdGridList_MilBusEng[i].width));
                }
                icdGridList_MilBusEng.Clear();
                filterGridMilBusEng.ItemsSource = icdGridList_MilBusEng;
                ListCollectionView view = CollectionViewSource.GetDefaultView(filterGridMilBusEng.ItemsSource) as ListCollectionView;
                if (view != null)
                {
                    view.Refresh();
                }
                //foreach (MilBusICDEng gridListValMilBus in filterIcdGridListMilBusEng)
                //{
                //    combinedInterfaceEngFilterList.Add(new InterfaceEngFilterGrid(gridListValMilBus.Sl_No, gridListValMilBus.Label, gridListValMilBus.paramName, gridListValMilBus.startBit, gridListValMilBus.width));

                //}
                for (int i = 0; i < icdGridList_ArincEng.Count; i++)
                {
                    interfaceEng_FilterList.Add(new InterfaceEng_Entry(icdGridList_ArincEng[i].Sl_No, icdGridList_ArincEng[i].Label, icdGridList_ArincEng[i].paramName, icdGridList_ArincEng[i].startBit, icdGridList_ArincEng[i].width));
                }
                icdGridList_ArincEng.Clear();
                filterGridArincEng.ItemsSource = icdGridList_ArincEng;
                ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridArincEng.ItemsSource) as ListCollectionView;
                if (view1 != null)
                {
                    view1.Refresh();
                }
                //foreach (ArincICDEng gridListValArinc in filterIcdGridListArincEng)
                //{
                //    combinedInterfaceEngFilterList.Add(new InterfaceEngFilterGrid(gridListValArinc.Sl_No, gridListValArinc.Label, gridListValArinc.paramName, gridListValArinc.startBit, gridListValArinc.width));

                //}
                for (int i = 0; i < icdGridList_DiscreteEng.Count; i++)
                {
                    interfaceEng_FilterList.Add(new InterfaceEng_Entry(icdGridList_DiscreteEng[i].Sl_No, icdGridList_DiscreteEng[i].Label, icdGridList_DiscreteEng[i].paramName, icdGridList_DiscreteEng[i].startBit, icdGridList_DiscreteEng[i].width));
                }
                icdGridList_DiscreteEng.Clear();
                filterGridDiscreteEng.ItemsSource = icdGridList_DiscreteEng;
                ListCollectionView view2 = CollectionViewSource.GetDefaultView(filterGridDiscreteEng.ItemsSource) as ListCollectionView;
                if (view2 != null)
                {
                    view2.Refresh();
                }

                for (int i = 0; i < icdGridList_AnalogEng.Count; i++)
                {
                    interfaceEng_FilterList.Add(new InterfaceEng_Entry(icdGridList_AnalogEng[i].Sl_No, icdGridList_AnalogEng[i].Label, icdGridList_AnalogEng[i].paramName, icdGridList_AnalogEng[i].startBit, icdGridList_AnalogEng[i].width));
                }
                icdGridList_AnalogEng.Clear();
                filterGridAnalogEng.ItemsSource = icdGridList_AnalogEng;
                ListCollectionView view3 = CollectionViewSource.GetDefaultView(filterGridAnalogEng.ItemsSource) as ListCollectionView;
                if (view3 != null)
                {
                    view3.Refresh();
                }

            }
            else
            {
                MessageBox.Show("Select Session");
            }

            MilBus.filterWithTimeMilBusEng = selectedIcdGridList_MilBusEng;
            Arinc.filterWithTimeArincEng = selectedIcdGridList_ArincEng;
            Discrete.filterWithTimeDiscreteEng = selectedIcdGridList_DiscreteEng;
            Analog.filterWithTimeAnalogEng = selectedIcdGridList_AnalogEng;

            combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
            ParameterValues_PopUp(MilBus.filterWithTimeMilBusEng, Arinc.filterWithTimeArincEng,
               Discrete.filterWithTimeDiscreteEng, Analog.filterWithTimeAnalogEng);

            if (MilBus.filterWithTimeMilBusEng.Count > 0 || Arinc.filterWithTimeArincEng.Count > 0)
            {
                ReplayWindowAEMCU replay = new ReplayWindowAEMCU();
                replay.Show();
            }

            previousEventsLogFile = getEventLog_FileName(eventLogFileName_Mil, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId);
            LoadEventLogs(previousEventsLogFile);
            LoadCombinedInterface_ParameterComboBox();
        }

        private void ClearParametrs_Click(object sender, RoutedEventArgs e)
        {
            foreach (MilBusICDEng gridListVal in MilBus.filterWithTimeMilBusEng)
            {
                icdGridList_MilBusEng.Add(gridListVal);
            }
            filterGridMilBusEng.ItemsSource = icdGridList_MilBusEng;
            ListCollectionView view = CollectionViewSource.GetDefaultView(filterGridMilBusEng.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            foreach (ArincICDEng gridListVal in Arinc.filterWithTimeArincEng)
            {
                icdGridList_ArincEng.Add(gridListVal);
            }
            filterGridArincEng.ItemsSource = icdGridList_ArincEng;
            ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridArincEng.ItemsSource) as ListCollectionView;
            if (view1 != null)
            {
                view1.Refresh();
            }

            interfaceEng_FilterList.Clear();
            CombinedInterfaceEngParametrs.Clear();
            MilBus.filterWithTimeMilBusEng.Clear();
            Arinc.filterWithTimeArincEng.Clear();
            rowData_Interface_DecData_modify.Clear();
            rowData_Interface_DecData_unmodify.Clear();
            rowData_Eng.Clear();
            rowData_Raw.Clear();
            selected_InterfaceEngValues_DataGrid.Columns.Clear();
            combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
            ListCollectionView view2 = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
            if (view2 != null)
            {
                view2.Refresh();
            }
        }


        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            string reportFileName = "";
            textReport_Log.Clear();
            TestSetup.Clear();
            textReport_AnalysisLogs.Clear();
            textReport_TestSetup.Clear();
            string[] splitFileName = null;
            string[] sessionID = null;
            if (milFileLoaded || arincFileLoaded || discreteFileLoaded || analogFileLoaded)
            {
                reportFileName = getReportFileName(eventLogFileName_Mil, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId);
                splitFileName = reportFileName.Split('.');
                sessionID = splitFileName[0].Split('_');

                //textReport_AnalysisLogs = getAnalysisLogs(reportFileName, sessionID);
                //textReport_TestSetup = getTestSetup(reportFileName, sessionID);
                //textReport_EventLogs = getEventLogs(reportFileName, sessionID);
                //string document = generateTextreport(reportFileName, textReport_TestSetup, textReport_EventLogs, textReport_AnalysisLogs);
                //generatePDFReport(document);
                //MessageBox.Show("Report Generated");
            }
            else if (Configure_Analysis.NvRamDataLoaded)
            {
                eventLogFileName_NvRam = LSS_MainWindow.LSS_fileName;
                reportFileName = getReportFileName(eventLogFileName_NvRam, eventLogFileName_Arinc, eventLogFileName_Discrete, eventLogFileName_Analog, eventLogSessionId);
                splitFileName = reportFileName.Split('.');
                sessionID = splitFileName[0].Split('_');

                //textReport_AnalysisLogs = getAnalysisLogs(reportFileName, sessionID);
                //textReport_TestSetup = getTestSetup(reportFileName, sessionID);
                //textReport_EventLogs = getEventLogs(reportFileName, sessionID);
                //string document = generateTextreport(reportFileName, textReport_TestSetup, textReport_EventLogs, textReport_AnalysisLogs);
                //generatePDFReport(document);
                //MessageBox.Show("Report Generated");
            }
            else
            {
                MessageBox.Show("Select the Session");
            }
            textReport_AnalysisLogs = getAnalysisLogs(reportFileName, sessionID);
            textReport_TestSetup = getTestSetup(reportFileName, sessionID);
            textReport_EventLogs = getEventLogs(reportFileName, sessionID);
            string document = generateTextreport(reportFileName, textReport_TestSetup, textReport_EventLogs, textReport_AnalysisLogs);
            generatePDFReport(document);
            MessageBox.Show("Report Generated");
        }

        public Dictionary<string, string> getAnalysisLogs(string reportFileName, string[] sessionID)
        {
            Dictionary<string, string> textReport_AnalysisLogsTemp = new Dictionary<string, string>();
            string analysis_UerName_Report = "";
            var userName = "";
            String[] analysisCsvfiles = Directory.GetFiles(analysisLogFolder, "*.csv");
            foreach (var files in analysisCsvfiles)
            {
                //AnalysisLogs.Clear();
                if (files.Contains(sessionID[1]))
                {
                    var splitLocation = files.Split('\\');
                    var splitFiles = splitLocation[splitLocation.Length - 1];
                    var splitFile = splitFiles.Split('.');
                    var getUserName = splitFile[0].Split('_');
                    if (milFileLoaded || arincFileLoaded)
                    {
                        userName = getUserName[3];
                    }
                    else if (Configure_Analysis.NvRamDataLoaded && getUserName.Length > 4)
                    {
                        userName = getUserName[4];
                    }
                    analysis_UerName_Report = userName;

                    var lines = File.ReadAllLines(files);
                    //string analysisLogs = "";
                    foreach (var line in lines)
                    {
                        var parts = line.Split(',');
                        //analysisLogs = analysisLogs + parts[0] + "\n";
                        string analysisLogs = "";
                        for (int i = 0; i < parts.Length; i++)
                        {
                            // analysisLogs = "";
                            if (!string.IsNullOrWhiteSpace(parts[i]))
                            {
                                parts[i] = parts[i].TrimEnd();
                                analysisLogs = analysisLogs + parts[i];

                                if (i < parts.Length - 1)
                                {
                                    analysisLogs += ", ";
                                }
                                else
                                {
                                    if (parts[i].Substring(parts[i].Length - 1, 1) != ".")
                                    {
                                        analysisLogs += ".";
                                    }
                                }
                            }
                        }
                        if (textReport_AnalysisLogsTemp.ContainsKey(analysis_UerName_Report))
                        {
                            if (!string.IsNullOrWhiteSpace(analysisLogs) && analysisLogs != "\n" && enteredUserNames.Contains(analysis_UerName_Report))
                                textReport_AnalysisLogsTemp[analysis_UerName_Report] += analysisLogs + "\n";
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(analysisLogs) && analysisLogs != "\n" && enteredUserNames.Contains(analysis_UerName_Report))
                                textReport_AnalysisLogsTemp.Add(analysis_UerName_Report, analysisLogs + "\n");
                        }
                    }
                }
            }
            return textReport_AnalysisLogsTemp;
        }

        public List<TestSetupEntry> getTestSetup(string reportFileName, string[] sessionID)
        {
            List<TestSetupEntry> textReport_TestSetupTemp = new List<TestSetupEntry>();
            String[] testSetupCsvfiles = Directory.GetFiles(testsetUpFolder, "*.csv");
            foreach (var files in testSetupCsvfiles)
            {
                if (files.Contains(sessionID[1]))
                {
                    var lines = File.ReadAllLines(files);
                    foreach (var line in lines)
                    {
                        var parts = line.Split(',');
                        string testsetup = parts[0];
                        if (parts.Length > 1)
                        {
                            testsetup = "";
                            for (int i = 0; i < parts.Length; i++)
                            {
                                if (!string.IsNullOrWhiteSpace(parts[i]))
                                {
                                    parts[i] = parts[i].Trim();
                                    testsetup += parts[i];
                                    if (i < parts.Length - 1)
                                    {
                                        testsetup += ", ";
                                    }
                                    else
                                    {
                                        if (parts[i].Substring(parts[i].Length - 1, 1) != ".")
                                        {
                                            testsetup += ".";
                                        }
                                    }
                                }
                            }
                        }
                        //if (!string.IsNullOrWhiteSpace(analysisLogs))
                        {
                            textReport_TestSetupTemp.Add(new TestSetupEntry
                                (analysisLogFilePath, testsetup));
                        }
                    }
                }
            }
            return textReport_TestSetupTemp;
        }

        public Dictionary<string, string> getEventLogs(string reportFileName, string[] sessionID)
        {
            Dictionary<string, string> textReport_EventLogsTemp = new Dictionary<string, string>();
            String[] eventCsvfiles = Directory.GetFiles(eventLogFolder, "*.csv");
            foreach (var files in eventCsvfiles)
            {
                if (files.Contains(sessionID[1]))
                {
                    var lines = File.ReadAllLines(files).Skip(1);
                    string eventLogs = "";
                    string eventTime = "";
                    foreach (var line in lines)
                    {
                        var parts = line.TrimEnd(',').Split(',');
                        eventTime = parts[0];
                        eventLogs = "";
                        for (int i = 1; i < parts.Length; i++)
                        {
                            if (!string.IsNullOrWhiteSpace(parts[i]))
                            {
                                parts[i] = parts[i].Trim();
                                eventLogs += parts[i];
                                if (i < parts.Length - 1)
                                {
                                    eventLogs += ", ";
                                }
                                else
                                {
                                    if (parts[i].Substring(parts[i].Length - 1, 1) != ".")
                                    {
                                        eventLogs += ".";
                                    }
                                }
                            }
                        }
                        if (textReport_EventLogsTemp.ContainsKey(eventTime))
                        {
                            if (!string.IsNullOrWhiteSpace(eventLogs))
                                textReport_EventLogsTemp[eventTime] = eventLogs;
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(eventLogs))
                                textReport_EventLogsTemp.Add(eventTime, eventLogs);
                        }
                    }
                }
            }
            return textReport_EventLogsTemp;
        }

        public string generateTextreport(string reportFileName, List<TestSetupEntry> textReport_TestSetup, Dictionary<string, string> textReport_EventLogs, Dictionary<string, string> textReport_AnalysisLogs)
        {
            string testSetUpInput = "";
            string analysisLogInput = "";
            string eventLogInput = "";

            if (!Directory.Exists(reportsFolder))
            {
                Directory.CreateDirectory(reportsFolder);
            }
            foreach (var log in textReport_EventLogs)
            {
                eventLogInput += "<b>" + log.Key + " : " + "</b>" + log.Value + "\n";
            }

            foreach (var log in textReport_AnalysisLogs)
            {
                analysisLogInput += "<h3>" + log.Key.ToUpper() + "</h3>" + log.Value;
            }

            foreach (var log in textReport_TestSetup)
            {
                if (!string.IsNullOrWhiteSpace(log.testSetupLog))
                    testSetUpInput += log.testSetupLog + "\n";
            }

            textReport_Log.Add(new TextReportEntry
                   (
                       testSetUpInput,
                       eventLogInput,
                       analysisLogInput
                   ));

            /// //<p>  Analysis Done By :  " + analysis_UerName + @" <p>
            string reportPath_timestamp = System.IO.Path.Combine(reportsFolder, $"{time}_{reportFileName}");
            string reportPath_main = System.IO.Path.Combine(reportsFolder, $"Report.doc");
            SelectFileFromFolder.reportFilePathMain = reportPath_main;
            SelectFileFromFolder.reportFilePath = reportPath_timestamp;
            // < p > Analysis Done By :  " + data.UserNames + @" < p >
            string document =
            "<html><head><style>.generalText{font-family: 'Calibri',sans-serif; font-size:20;}</style></head><body><pre><p><h2>TEST_SETUP</h2>" + testSetUpInput.Replace("\n", "<br>").Replace("\t", " &#9; ") + "<h2>EVENT_LOGS</h2>" + eventLogInput.Replace("\n", "<br>").Replace("\t", " &#9; ") + "<h2>ANALYSIS BY</h2>" + analysisLogInput.Replace("\n", "<br>").Replace("\t", " &#9; ") + "</p></pre></body></html>";
            //            document =
            //                  @"<html>
            //                    <body>
            //<pre> abcd &#9ffuyhir eggrehgjr </pre>
            //   </body>
            //              </html>";
            File.WriteAllText(reportPath_timestamp, document);
            File.WriteAllText(reportPath_main, document);
            return document;
        }

        public void generatePDFReport(string document)
        {
            if (!Directory.Exists(pdfFolder))
            {
                Directory.CreateDirectory(pdfFolder);
            }
            string pdfPath = PDFGenerator.ConvertHTML_PDF(document, pdfFolder);
        }

        public static string getReportFileName(string milFileName, string arincFileName, string discreteFileName, string analogFileName, string sessionID)
        {
            string fileName = null;

            if ((sessionID == milFileName && sessionID == arincFileName && sessionID == discreteFileName && sessionID == analogFileName) && (milFileName != null && arincFileName != null && discreteFileName != null && analogFileName != null))

            {
                fileName = "Report_" + milFileName + ".doc";

            }
            else if (milBusEngRecordingLoaded || milBusRawRecordingLoaded || milFileLoaded)
            {
                fileName = "Report_" + milFileName + ".doc";

            }
            else if (arincEngRecoridngLoaded || arincRawRecordingLoaded || arincFileLoaded)
            {
                fileName = "Report_" + arincFileName + ".doc";
            }
            else if (discreteEngRecoridngLoaded || discreteRawRecordingLoaded || discreteFileLoaded)
            {
                fileName = "Report_" + discreteFileName + ".doc";

            }
            else if (analogEngRecoridngLoaded || analogRawRecordingLoaded || analogFileLoaded)
            {
                fileName = "Report_" + analogFileName + ".doc";

            }
            else if (Configure_Analysis.NvRamDataLoaded)
            {
                string nvRamFileName = milFileName;
                fileName = "Report_" + nvRamFileName + ".doc";
            }
            return fileName;
        }
        public static string getPDFFileName(string milFileName, string arincFileName)
        {
            string fileName = null;

            if (milFileName == arincFileName)
            {
                fileName = "Report_" + milFileName + ".pdf";

            }
            else if (milBusEngRecordingLoaded || milBusRawRecordingLoaded || milFileLoaded)
            {
                fileName = "Report_" + milFileName + ".pdf";

            }
            else if (arincEngRecoridngLoaded || arincRawRecordingLoaded || arincFileLoaded)
            {
                fileName = "Report_" + arincFileName + ".pdf";
            }
            else if (Configure_Analysis.NvRamDataLoaded)
            {
                string nvRamFileName = milFileName;
                fileName = "Report_" + milFileName + ".pdf";
            }
            return fileName;
        }

        public static double TimeStringToDouble(string Time)
        {
            double timeInDouble = 0;
            if (Time != null || !string.IsNullOrWhiteSpace(Time))
            {
                var temp_str = Time.Split(':');
                var hrs_str = temp_str[0];
                var min_str = temp_str[1];
                var sec_str = temp_str[2].Split('.');
                timeInDouble = (Convert.ToDouble(hrs_str) * 3600000) + (Convert.ToDouble(min_str) * 60000) + (Convert.ToDouble(sec_str[0]) * 1000) + (Convert.ToDouble(sec_str[1] + "." + sec_str[2]) / 1);
            }
            return timeInDouble;
        }

        private void SaveSession_Click(object sender, RoutedEventArgs e)
        {
            if (!Directory.Exists(sessionDetailsFolder))
            {
                Directory.CreateDirectory(sessionDetailsFolder);
            }
            string sessiobDetailsFolder = System.IO.Path.Combine(sessionDetailsFolder, $"SessionDetails_{time}");
            Directory.CreateDirectory(sessiobDetailsFolder);
            string[] requiredSourceFiles =
            {
                SelectFileFromFolder.ArincSelectedFilePath,
                SelectFileFromFolder.MilBusSelectedFilePath,
                SelectFileFromFolder.reportFilePathMain,
                SelectFileFromFolder.pdfReportFilePath,
                SelectFileFromFolder.LSSFilesPath,
            };

            foreach (string file in requiredSourceFiles)
            {
                if (File.Exists(file))
                {
                    string destinationFile = System.IO.Path.Combine(sessiobDetailsFolder, System.IO.Path.GetFileName(file));
                    File.Copy(file, destinationFile);
                }
            }
        }

        private void KAM500Replay_Click(object sender, RoutedEventArgs e)
        {

        }

        private void FileName_TextChanged(object sender, TextChangedEventArgs e)
        {

        }


        private void SelectAllParam_Click(object sender, RoutedEventArgs e)
        {
            selectAllParam.Visibility = Visibility.Collapsed;
            deSelectAllParam.Visibility = Visibility.Visible;
            foreach (MilBusICDEng gridListVal in icdGridList_MilBusEng)
            {
                selectedIcdGridList_MilBusEng.Add(gridListVal);
                interfaceEng_FilterList.Add(new InterfaceEng_Entry(gridListVal.Sl_No, gridListVal.Label, gridListVal.paramName, gridListVal.startBit, gridListVal.width));
            }
            foreach (ArincICDEng gridListVal in icdGridList_ArincEng)
            {
                selectedIcdGridList_ArincEng.Add(gridListVal);
                interfaceEng_FilterList.Add(new InterfaceEng_Entry(gridListVal.Sl_No, gridListVal.Label, gridListVal.paramName, gridListVal.startBit, gridListVal.width));
            }
            foreach (DiscreteICDEng gridListVal in icdGridList_DiscreteEng)
            {
                selectedIcdGridList_DiscreteEng.Add(gridListVal);
                interfaceEng_FilterList.Add(new InterfaceEng_Entry(gridListVal.Sl_No, gridListVal.Label, gridListVal.paramName, gridListVal.startBit, gridListVal.width));
            }
            foreach (AnalogICDEng gridListVal in icdGridList_AnalogEng)
            {
                selectedIcdGridList_AnalogEng.Add(gridListVal);
                interfaceEng_FilterList.Add(new InterfaceEng_Entry(gridListVal.Sl_No, gridListVal.Label, gridListVal.paramName, gridListVal.startBit, gridListVal.width));
            }

            combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;

            ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            icdGridList_MilBusEng.Clear();
            icdGridList_ArincEng.Clear();
            icdGridList_DiscreteEng.Clear();
            icdGridList_AnalogEng.Clear();

            ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridArincEng.ItemsSource) as ListCollectionView;
            if (view1 != null)
            {
                view1.Refresh();
            }
            ListCollectionView view2 = CollectionViewSource.GetDefaultView(filterGridDiscreteEng.ItemsSource) as ListCollectionView;
            if (view2 != null)
            {
                view2.Refresh();
            }
            ListCollectionView view3 = CollectionViewSource.GetDefaultView(filterGridMilBusEng.ItemsSource) as ListCollectionView;
            if (view3 != null)
            {
                view3.Refresh();
            }
            ListCollectionView view4 = CollectionViewSource.GetDefaultView(filterGridAnalogEng.ItemsSource) as ListCollectionView;
            if (view4 != null)
            {
                view4.Refresh();
            }
        }

        private void DeSelectAllParam_Click_1(object sender, RoutedEventArgs e)
        {
            deSelectAllParam.Visibility = Visibility.Collapsed;
            selectAllParam.Visibility = Visibility.Visible;
            foreach (MilBusICDEng gridListVal in selectedIcdGridList_MilBusEng)
            {
                icdGridList_MilBusEng.Add(gridListVal);
            }
            foreach (ArincICDEng gridListVal in selectedIcdGridList_ArincEng)
            {
                icdGridList_ArincEng.Add(gridListVal);
            }
            foreach (DiscreteICDEng gridListVal in selectedIcdGridList_DiscreteEng)
            {
                icdGridList_DiscreteEng.Add(gridListVal);
            }
            foreach (AnalogICDEng gridListVal in selectedIcdGridList_AnalogEng)
            {
                icdGridList_AnalogEng.Add(gridListVal);
            }

            interfaceEng_FilterList.Clear();
            selectedIcdGridList_MilBusEng.Clear();
            selectedIcdGridList_ArincEng.Clear();
            selectedIcdGridList_DiscreteEng.Clear();
            selectedIcdGridList_AnalogEng.Clear();
            combinedInterfaceEngFilterGrid.ItemsSource = interfaceEng_FilterList;
            filterGridArincEng.ItemsSource = icdGridList_ArincEng;
            filterGridMilBusEng.ItemsSource = icdGridList_MilBusEng;
            filterGridDiscreteEng.ItemsSource = icdGridList_DiscreteEng;
            filterGridAnalogEng.ItemsSource = icdGridList_AnalogEng;

            ListCollectionView view = CollectionViewSource.GetDefaultView(combinedInterfaceEngFilterGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }

            ListCollectionView view1 = CollectionViewSource.GetDefaultView(filterGridArincEng.ItemsSource) as ListCollectionView;
            if (view1 != null)
            {
                view1.Refresh();
            }
            ListCollectionView view2 = CollectionViewSource.GetDefaultView(filterGridDiscreteEng.ItemsSource) as ListCollectionView;
            if (view2 != null)
            {
                view2.Refresh();
            }
            ListCollectionView view3 = CollectionViewSource.GetDefaultView(filterGridMilBusEng.ItemsSource) as ListCollectionView;
            if (view3 != null)
            {
                view3.Refresh();
            }
            ListCollectionView view4 = CollectionViewSource.GetDefaultView(filterGridAnalogEng.ItemsSource) as ListCollectionView;
            if (view4 != null)
            {
                view4.Refresh();
            }
        }

        private void Btn_feature_Click(object sender, RoutedEventArgs e)
        {
            FeaturesPopUp.IsOpen = !FeaturesPopUp.IsOpen;
        }
        private void Feature_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            string buttonName = checkBox.Tag.ToString();
            Button button = this.FindName(buttonName) as Button;
            if (button != null)
            {
                button.Visibility = Visibility.Visible;
            }

        }
        private void Feature_unChecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            string buttonName = checkBox.Tag.ToString();
            Button button = this.FindName(buttonName) as Button;
            if (button != null)
            {
                button.Visibility = Visibility.Collapsed;
            }

        }

        private void LogMB(string stage)
        {
            Process process = Process.GetCurrentProcess();
            process.Refresh();

            double memoryMB = process.WorkingSet64 / (1024 * 1024);
            double privateMemoryMB = process.PrivateMemorySize64 / (1024 * 1024);
            double managedMB = GC.GetTotalMemory(false) / (1024 * 1024);

            Console.WriteLine("=========" + stage + "============");
            Console.WriteLine("Application memory       :" + memoryMB + "MB");
            Console.WriteLine("Private memory       :" + privateMemoryMB + "MB");
            Console.WriteLine("Managed memory       :" + managedMB + "MB");

        }

        public double GetFileSize(string filepath)
        {
            FileInfo file = new FileInfo(filepath);
            return file.Length / (1024 * 1024);
        }


        private void plotView_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Generating File Started");

            plotDataPath = System.IO.Path.Combine(
                plotDataFolder,
                "PlotData_" + eventLogSessionId);

            generateConsolidatedFile(
                plotDataPath,
                rowData_Eng,
                interfaceSelectedParametrs);

            Console.WriteLine("Generating File Finished");

            MessageBox.Show(".CSV and .BIN files are Generated");

            eventLogFilePath = getEventLog_FileName(
                eventLogFileName_Mil,
                eventLogFileName_Arinc,
                eventLogFileName_Discrete,
                eventLogFileName_Analog,
                eventLogSessionId);

            if (string.IsNullOrWhiteSpace(eventLogFilePath))
            {
                MessageBox.Show("Unable to determine the event log file path.");
                return;
            }

            csvWin = new CsvPlotter.Csv_MainWindow();

            // Pass the same event CSV used by Interpreter Software.
            csvWin.SharedEventFilePath = eventLogFilePath;

            // Reload Interpreter Software events whenever Plot saves changes.
            csvWin.EventListChanged += () =>
            {
                LoadEventLogs(eventLogFilePath);
            };

            // Pass the generated consolidated CSV path.
            csvWin.FilePathTextBox.Text = plotDataPath;

            csvWin.Show();
        }

        private void RefreshPlotWindowEvents()
        {
            if (csvWin != null)
            {
                csvWin.ReloadSharedEvents();
            }
        }
    }

    public class SelectFileFromFolder
    {
        public static string MilBusSelectedFilePath { get; set; }
        public static string ArincSelectedFilePath { get; set; }
        public static string DiscreteSelectedFilePath { get; set; }
        public static string AnalogSelectedFilePath { get; set; }
        public static string reportFilePathMain { get; set; }
        public static string reportFilePath { get; set; }
        public static string pdfReportFilePath { get; set; }
        public static string LSSFilesPath { get; set; }
    }

    public class InterfaceEng_Entry
    {
        public string Label { get; set; }
        public string paramName { get; set; }
        public int startBit { get; set; }
        public int width { get; set; }
        public string decData { get; set; }
        public int SlNo { get; set; }

        public InterfaceEng_Entry(int slno, string label, string paramName, int startBit, int width)
        {
            this.SlNo = slno;
            this.Label = label;
            this.paramName = paramName;
            this.startBit = startBit;
            this.width = width;
        }
        public InterfaceEng_Entry(int slno, string label, string paramName, int startBit, int width, string decData)
        {
            this.SlNo = slno;
            this.Label = label;
            this.paramName = paramName;
            this.startBit = startBit;
            this.width = width;
            this.decData = decData;
        }
    }


    public class RowDataInterface
    {
        public string Time { get; set; }
        public double Time_double { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
        public void TimeStringToDoubleInternal()
        {
            this.Time_double = Start_Analysis_Page.TimeStringToDouble(this.Time);

        }
        public RowDataInterface()
        {
            Parameters = new Dictionary<string, string>();
        }

    }

    public class EventLogEntry
    {
        public string TimeLog { get; set; }
        public string EventText { get; set; }

        public EventLogEntry(string time, string eventLog)
        {
            this.TimeLog = time;
            this.EventText = eventLog;
        }
    }

    public class AnalysisLogEntry
    {
        public string analysisLog_File { get; set; }
        public string analysisLog { get; set; }

        public AnalysisLogEntry(string analysisFile, string analysisLog)
        {
            this.analysisLog_File = analysisFile;
            this.analysisLog = analysisLog;
        }
    }
    public class TestSetupEntry
    {
        public string testSetup_File { get; set; }
        public string testSetupLog { get; set; }

        public TestSetupEntry(string testsetupFile, string testSetupLog)
        {
            this.testSetup_File = testsetupFile;
            this.testSetupLog = testSetupLog;
        }
    }

    public class TextReportEntry
    {
        public string TestSetUp { get; set; }
        public string EventLog { get; set; }
        public string Analysis { get; set; }

        public TextReportEntry(string testSetup, string eventlog, string analysis)
        {
            this.TestSetUp = testSetup;
            this.EventLog = eventlog;
            this.Analysis = analysis;
        }
    }

    public class ICDEng
    {
        public string paramName { get; set; }
        public int startBit { get; set; }
        public int width { get; set; }
        public string source { get; set; }
        public string inputParam_Size = "86";
        public int InterfaceID { get; set; }
        public string Label { get; set; }
        public string SID { get; set; }
        public string DefaultVal { get; set; }
        public string dictKey { get; set; }
        public string encoding { get; set; }
        public ICDEng()
        {

        }
        public ICDEng(int interfaceID, string sid, string paramName, string source, int fromBit, int toBit, string reg_sa_label, string defVal, string encoding)
        {
            this.InterfaceID = interfaceID;
            this.SID = sid;
            this.paramName = paramName.Trim();
            this.source = source;
            this.startBit = fromBit;
            this.width = toBit;
            this.Label = reg_sa_label;
            this.DefaultVal = defVal;
            this.encoding = encoding;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.Label + "-" + this.startBit + "-" + this.width;
        }

    }
}
