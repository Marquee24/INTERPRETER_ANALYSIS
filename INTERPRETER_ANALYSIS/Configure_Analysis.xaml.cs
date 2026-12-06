using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using LSS_REPLAY;
namespace INTERPRETER_ANALYSIS
{
    /// <summary>
    /// Interaction logic for Configure_Analysis.xaml
    /// </summary>
    public partial class Configure_Analysis : Window
    {
        public static Dictionary<string, int> ArincRawICDHeadersDict = new Dictionary<string, int>();
        public static Dictionary<string, int> MilBusRawICDHeadersDict = new Dictionary<string, int>();
        public static Dictionary<string, int> DiscreteRawICDHeadersDict = new Dictionary<string, int>();
        public static Dictionary<string, int> AnalogRawICDHeadersDict = new Dictionary<string, int>();
        public static ObservableCollection<Schema> milbusheaderIndexList = new ObservableCollection<Schema>();
        public static ObservableCollection<Schema> arincheaderIndexList = new ObservableCollection<Schema>();
        public static ObservableCollection<Schema> discreteheaderIndexList = new ObservableCollection<Schema>();
        public static ObservableCollection<Schema> analogheaderIndexList = new ObservableCollection<Schema>();
        public static string selectSchema = MainWindow.ConfigureSchemaFolder;
        public static string MilBusSchema = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configure_ICD_Headers\\MilBusSchema.csv");
        public static string ArincSchema = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configure_ICD_Headers\\ArincSchema.csv");
        public static string DiscreteSchema = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configure_ICD_Headers\\DiscreteSchema.csv");
        public static string AnalogSchema = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configure_ICD_Headers\\AnalogSchema.csv");
        public static List<string> LRUIcdList { get; set; } = new List<string>() { "AEMCU", "ADCU", "CU", "LSS", "KAM500" };
        public static string icdKnownFilePath = "";
        public static bool arincHeaderIndexChanged = false;
        public static bool milBusHeaderIndexChanged = false;
        public static bool discreteHeaderIndexChanged = false;
        public static bool analogHeaderIndexChanged = false;
        public static bool LSS_ICD_selected = false;
        public static bool AEMCU_ICD_selected = false;
        public static bool KAM500_ICD_selected = false;
        public static bool NvRamDataLoaded = false;

        public Configure_Analysis()
        {
            InitializeComponent();

            foreach (string icd in LRUIcdList)
            {
                if (!string.IsNullOrWhiteSpace(icd))
                {
                    LRUICDList.Items.Add(icd);
                }
            }
            ReadMilBusSchema(MilBusSchema);
            ReadArincSchema(ArincSchema);
            ReadDiscreteSchema(DiscreteSchema);
            ReadAnalogSchema(AnalogSchema);
        }
        public void ReadMilBusSchema(string filPath)
        {
            using (StreamReader reader = new StreamReader(MilBusSchema))
            {
                var lines = File.ReadAllLines(MilBusSchema);
                var splitheaders = lines[0].Split(',');
                var splitIndex = lines[1].Split(',');
                for (int i = 1; i < splitheaders.Length; i++)
                {
                    if (!MilBusRawICDHeadersDict.ContainsKey(splitheaders[i]) && !string.IsNullOrWhiteSpace(splitIndex[i]))
                    {
                        MilBusRawICDHeadersDict[splitheaders[i]] = Convert.ToInt32(splitIndex[i]);
                    }
                }

            }
        }
        public void ReadArincSchema(string filPath)
        {
            using (StreamReader reader = new StreamReader(ArincSchema))
            {
                var lines = File.ReadAllLines(ArincSchema);
                var splitheaders = lines[0].Split(',');
                var splitIndex = lines[1].Split(',');
                for (int i = 1; i < splitheaders.Length; i++)
                {
                    if (!ArincRawICDHeadersDict.ContainsKey(splitheaders[i]) && !string.IsNullOrWhiteSpace(splitIndex[i]))
                    {
                        ArincRawICDHeadersDict[splitheaders[i]] = Convert.ToInt32(splitIndex[i]);
                    }
                }

            }
        }
        public void ReadDiscreteSchema(string filPath)
        {
            using (StreamReader reader = new StreamReader(DiscreteSchema))
            {
                var lines = File.ReadAllLines(DiscreteSchema);
                var splitheaders = lines[0].Split(',');
                var splitIndex = lines[1].Split(',');
                for (int i = 1; i < splitheaders.Length; i++)
                {
                    if (!DiscreteRawICDHeadersDict.ContainsKey(splitheaders[i]) && !string.IsNullOrWhiteSpace(splitIndex[i]))
                    {
                        DiscreteRawICDHeadersDict[splitheaders[i]] = Convert.ToInt32(splitIndex[i]);
                    }
                }

            }
        }
        public void ReadAnalogSchema(string filPath)
        {
            using (StreamReader reader = new StreamReader(AnalogSchema))
            {
                var lines = File.ReadAllLines(AnalogSchema);
                var splitheaders = lines[0].Split(',');
                var splitIndex = lines[1].Split(',');
                for (int i = 1; i < splitheaders.Length; i++)
                {
                    if (!AnalogRawICDHeadersDict.ContainsKey(splitheaders[i]) && !string.IsNullOrWhiteSpace(splitIndex[i]))
                    {
                        AnalogRawICDHeadersDict[splitheaders[i]] = Convert.ToInt32(splitIndex[i]);
                    }
                }

            }
        }
        private void Configure_Header_Click(object sender, RoutedEventArgs e)
        {
            Configure_ICD.Visibility = Visibility.Collapsed;
            Configure_TestSetUP.Visibility = Visibility.Collapsed;
            headersGrid.Visibility = Visibility.Visible;
            ICDgrid.Visibility = Visibility.Collapsed;
            string selectedPath = "";
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = selectSchema,
                //Filter = "Csv files",
                Title = "Select CSV File"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                selectedPath = openFileDialog.FileName;
            }

            if (selectedPath != null && !string.IsNullOrWhiteSpace(selectedPath))
            {
                using (StreamReader reader = new StreamReader(selectedPath))
                {
                    var lines = File.ReadAllLines(selectedPath);
                    int i = 0;
                    foreach (var line in lines)
                    {
                        var splitheaders = line.Split(',');
                        string Name = splitheaders[0];
                        if (Name == "MilBus")
                        {
                            foreach (var data in MilBusRawICDHeadersDict)
                            {
                                milbusheaderIndexList.Add(new Schema
                                {
                                    Headers = data.Key,
                                    Index = data.Value

                                });

                            }
                            milBusDataGrid.ItemsSource = milbusheaderIndexList;
                            MilBusStatus.Text = "MilBus ICD Schema Updated";

                        }
                        else if (Name == "Arinc")
                        {
                            foreach (var data in ArincRawICDHeadersDict)
                            {
                                arincheaderIndexList.Add(new Schema
                                {
                                    Headers = data.Key,
                                    Index = data.Value

                                });

                            }
                            arincDataGrid.ItemsSource = arincheaderIndexList;

                            ArincStatus.Text = "Arinc ICD Schema Updated";

                        }
                        else if (Name == "Discrete")
                        {
                            foreach (var data in DiscreteRawICDHeadersDict)
                            {
                                discreteheaderIndexList.Add(new Schema
                                {
                                    Headers = data.Key,
                                    Index = data.Value

                                });

                            }
                            discreteDataGrid.ItemsSource = discreteheaderIndexList;

                            DiscreteStatus.Text = "Discrete ICD Schema Updated";

                        }
                        else if (Name == "Analog")
                        {
                            foreach (var data in AnalogRawICDHeadersDict)
                            {
                                analogheaderIndexList.Add(new Schema
                                {
                                    Headers = data.Key,
                                    Index = data.Value

                                });

                            }
                            analogDataGrid.ItemsSource = analogheaderIndexList;

                            AnalogStatus.Text = "Analog ICD Schema Updated";

                        }

                    }
                }

            }
            //DataContext = this;
        }
        public void updateArincHeaderDict(ObservableCollection<Schema> headerIndexList)
        {
            ArincRawICDHeadersDict.Clear();
            foreach (var item in headerIndexList)
            {
                ArincRawICDHeadersDict[item.Headers] = item.Index;
            }
        }
        public void updateMilBusHeaderDict(ObservableCollection<Schema> headerIndexList)
        {
            MilBusRawICDHeadersDict.Clear();
            foreach (var item in headerIndexList)
            {
                MilBusRawICDHeadersDict[item.Headers] = item.Index;
            }
        }
        public void updateDiscreteHeaderDict(ObservableCollection<Schema> headerIndexList)
        {
            DiscreteRawICDHeadersDict.Clear();
            foreach (var item in headerIndexList)
            {
                DiscreteRawICDHeadersDict[item.Headers] = item.Index;
            }
        }
        public void updateAnalogHeaderDict(ObservableCollection<Schema> headerIndexList)
        {
            AnalogRawICDHeadersDict.Clear();
            foreach (var item in headerIndexList)
            {
                AnalogRawICDHeadersDict[item.Headers] = item.Index;
            }
        }
        private void Configure_ICD_Click(object sender, RoutedEventArgs e)
        {
            ICDgrid.Visibility = Visibility.Visible;
            Configure_Header.Visibility = Visibility.Collapsed;
            Configure_TestSetUP.Visibility = Visibility.Collapsed;
            headersGrid.Visibility = Visibility.Collapsed;
        }
        private void LRUICDList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (LRUICDList.SelectedItem == "AEMCU")
            {
                AEMCU_ICD_selected = true;
                icdKnownFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ICD\\AEMCU_ICD.csv");
            }
            else if (LRUICDList.SelectedItem == "ADCU")
            {
                icdKnownFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ICD\\ADCU-CU_ICD.csv");
            }
            else if (LRUICDList.SelectedItem == "LSS")
            {
                LSS_ICD_selected = true;
            }
            else if (LRUICDList.SelectedItem == "KAM500")
            {
                KAM500_ICD_selected = true;
                icdKnownFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ICD\\LSS_ICD_KAM500.csv");
            }
        }

        private void Configure_TestSetUP_Click(object sender, RoutedEventArgs e)
        {
            //TestSetUP testSetupWindow = new TestSetUP();
            //testSetupWindow.Show();
        }

        private void ICDSelected_Click(object sender, RoutedEventArgs e)
        {
            ICDgrid.Visibility = Visibility.Collapsed;
            Configure_ICD.Visibility = Visibility.Visible;
            Configure_TestSetUP.Visibility = Visibility.Visible;
            Configure_Header.Visibility = Visibility.Visible;
        }

        private void HeadersUpdated_Click(object sender, RoutedEventArgs e)
        {
            headersGrid.Visibility = Visibility.Collapsed;
            Configure_ICD.Visibility = Visibility.Visible;
            Configure_TestSetUP.Visibility = Visibility.Visible;
            Configure_Header.Visibility = Visibility.Visible;
        }

        private void SelectSessions_Click(object sender, RoutedEventArgs e)
        {
            Start_Analysis_Page startAnalysisWin = new Start_Analysis_Page();


            if (LSS_ICD_selected)
            {
                NvRamDataLoaded = true;
                SelectFileFromFolder.LSSFilesPath = LSSReplay_US.path;
                startAnalysisWin.fileName.Text = LSS_REPLAY.LSS_MainWindow.LSS_fileName;
                startAnalysisWin.Replay_AEMCU.Visibility = Visibility.Collapsed;
                //startAnalysisWin.Select_ArincRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.Select_MilBusRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.Select_DiscreteRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.Select_AnalogRecorded_Data.Visibility = Visibility.Collapsed;

                //startAnalysisWin.btn_SyncSlider.Visibility = Visibility.Collapsed;
                //startAnalysisWin.btn_SyncParameters.Visibility = Visibility.Collapsed;
                //startAnalysisWin.timeSlider.Visibility = Visibility.Collapsed;
                //startAnalysisWin.sliderMaxTime.Visibility = Visibility.Collapsed;
                //startAnalysisWin.sliderMinTime.Visibility = Visibility.Collapsed;
                //startAnalysisWin.saveSession.Visibility = Visibility.Visible;
                //startAnalysisWin.Test_SetUp.Visibility = Visibility.Visible;
                //startAnalysisWin.Analysis_Log.Visibility = Visibility.Visible;
                //startAnalysisWin.fileName.Visibility = Visibility.Visible;
                startAnalysisWin.KAM500Replay.Visibility = Visibility.Collapsed;
                //startAnalysisWin.generateCSV.Visibility = Visibility.Collapsed;

                startAnalysisWin.arincFile.Visibility = Visibility.Collapsed;
                startAnalysisWin.milBusFile.Visibility = Visibility.Collapsed;
                startAnalysisWin.discreteFile.Visibility = Visibility.Collapsed;
                startAnalysisWin.analogFile.Visibility = Visibility.Collapsed;
                startAnalysisWin.Grids_row_0.Visibility = Visibility.Collapsed;
                startAnalysisWin.Grids_row_1.Visibility = Visibility.Collapsed;
                startAnalysisWin.Grids_column_0.Visibility = Visibility.Collapsed;
                startAnalysisWin.Grids_column_1.Visibility = Visibility.Collapsed;
                startAnalysisWin.Grids_column_2.Visibility = Visibility.Collapsed;
                startAnalysisWin.bottomGridSplitter.Visibility = Visibility.Collapsed;
                startAnalysisWin.lssReplayPage.Visibility = Visibility.Visible;

                //startAnalysisWin.Select_MilBusRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.call_MilBusDecode.Visibility = Visibility.Collapsed;
                //startAnalysisWin.btn_SyncMilBus.Visibility = Visibility.Collapsed;

                //startAnalysisWin.Select_ArincRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.call_ArincDecode.Visibility = Visibility.Collapsed;
                //startAnalysisWin.btn_SyncArinc.Visibility = Visibility.Collapsed;

                //startAnalysisWin.Select_AnalogRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.call_AnalogDecode.Visibility = Visibility.Collapsed;
                //startAnalysisWin.btn_SyncAnalog.Visibility = Visibility.Collapsed;

                //startAnalysisWin.Select_DiscreteRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.call_DiscreteDecode.Visibility = Visibility.Collapsed;
                //startAnalysisWin.btn_SyncDiscrete.Visibility = Visibility.Collapsed;

            }
            if (KAM500_ICD_selected)
            {
                startAnalysisWin.Replay_AEMCU.Visibility = Visibility.Collapsed;
                //startAnalysisWin.Select_MilBusRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.call_MilBusDecode.Visibility = Visibility.Collapsed;
                //startAnalysisWin.btn_SyncMilBus.Visibility = Visibility.Collapsed;
                //startAnalysisWin.Select_MilBusRecorded_Data.Visibility = Visibility.Collapsed;
                startAnalysisWin.KAM500Replay.Visibility = Visibility.Visible;
            }
            if (AEMCU_ICD_selected)
            {
                startAnalysisWin.Replay_AEMCU.Visibility = Visibility.Visible;
                startAnalysisWin.KAM500Replay.Visibility = Visibility.Collapsed;

                //startAnalysisWin.Select_MilBusRecorded_Data.Visibility = Visibility.Visible;
                //startAnalysisWin.call_MilBusDecode.Visibility = Visibility.Visible;
                //startAnalysisWin.btn_SyncMilBus.Visibility = Visibility.Visible;

                //startAnalysisWin.Select_ArincRecorded_Data.Visibility = Visibility.Visible;
                //startAnalysisWin.call_ArincDecode.Visibility = Visibility.Visible;
                //startAnalysisWin.btn_SyncArinc.Visibility = Visibility.Visible;

                //startAnalysisWin.Select_AnalogRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.call_AnalogDecode.Visibility = Visibility.Collapsed;
                //startAnalysisWin.btn_SyncAnalog.Visibility = Visibility.Collapsed;

                //startAnalysisWin.Select_DiscreteRecorded_Data.Visibility = Visibility.Collapsed;
                //startAnalysisWin.call_DiscreteDecode.Visibility = Visibility.Collapsed;
                //startAnalysisWin.btn_SyncDiscrete.Visibility = Visibility.Collapsed;
            }
            startAnalysisWin.Show();
            //this.Close();
        }

        private void SaveToDb_Click(object sender, RoutedEventArgs e)
        {
            updateArincHeaderDict(arincheaderIndexList);
            updateMilBusHeaderDict(milbusheaderIndexList);
            updateAnalogHeaderDict(analogheaderIndexList);
            updateDiscreteHeaderDict(discreteheaderIndexList);
            if (arincHeaderIndexChanged)
            {
                writeArincTocsv(ArincSchema);
            }
            if (milBusHeaderIndexChanged)
            {
                writeMilBusTocsv(MilBusSchema);
            }
            if (discreteHeaderIndexChanged)
            {
                writeDiscreteTocsv(DiscreteSchema);
            }
            if (analogHeaderIndexChanged)
            {
                writeAnalogTocsv(AnalogSchema);
            }
        }

        public void writeMilBusTocsv(string filPath)
        {
            using (StreamWriter writer = new StreamWriter(MilBusSchema))
            {
                string line = "";
                line += "MilBus,";
                foreach (var item in MilBusRawICDHeadersDict)
                {
                    line += item.Key + ",";
                }
                writer.Write(line);
                writer.WriteLine();
                writer.Write(",");
                foreach (var item in MilBusRawICDHeadersDict)
                {
                    writer.Write(item.Value + ",");
                }

            }
        }
        public void writeArincTocsv(string filPath)
        {
            using (StreamWriter writer = new StreamWriter(ArincSchema))
            {
                string line = "";
                line += "Arinc,";
                foreach (var item in ArincRawICDHeadersDict)
                {
                    line += item.Key + ",";
                }
                writer.Write(line);
                writer.WriteLine();
                writer.Write(",");
                foreach (var item in ArincRawICDHeadersDict)
                {
                    writer.Write(item.Value + ",");
                }
            }
        }

        public void writeDiscreteTocsv(string filPath)
        {
            using (StreamWriter writer = new StreamWriter(DiscreteSchema))
            {
                string line = "";
                line += "Discrete,";
                foreach (var item in DiscreteRawICDHeadersDict)
                {
                    line += item.Key + ",";
                }
                writer.Write(line);
                writer.WriteLine();
                writer.Write(",");
                foreach (var item in DiscreteRawICDHeadersDict)
                {
                    writer.Write(item.Value + ",");
                }
            }
        }

        public void writeAnalogTocsv(string filPath)
        {
            using (StreamWriter writer = new StreamWriter(AnalogSchema))
            {
                string line = "";
                line += "Analog,";
                foreach (var item in AnalogRawICDHeadersDict)
                {
                    line += item.Key + ",";
                }
                writer.Write(line);
                writer.WriteLine();
                writer.Write(",");
                foreach (var item in AnalogRawICDHeadersDict)
                {
                    writer.Write(item.Value + ",");
                }
            }
        }

        private void ArincDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            arincHeaderIndexChanged = true;
        }

        private void MilBusDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            milBusHeaderIndexChanged = true;
        }

        private void DiscreteDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            discreteHeaderIndexChanged = true;
        }

        private void AnalogDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            analogHeaderIndexChanged = true;
        }
        private void BackTo_AnalysisTool_Click(object sender, RoutedEventArgs e)
        {
            Analysis_Tool analysistoolwin = new Analysis_Tool();
            analysistoolwin.Show();

            this.Close();

        }

    }
    public class Schema
    {
        public string Headers { get; set; }
        public int Index { get; set; }
    }
}
