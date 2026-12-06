using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Threading;

namespace INTERPRETER_ANALYSIS
{
    /// <summary>
    /// Interaction logic for ReplayWindowAEMCU.xaml
    /// </summary>
    public partial class ReplayWindowAEMCU : Window
    {
        DispatcherTimer timer = new DispatcherTimer();
        public static double minTime;
        public static double maxTime;
        public static int minTick;
        public static int maxTick;
        public static long Tick;
        public static string CurEventTime = "";
        public static bool canAddEvent = false;
        public static List<Dictionary<string, string>> replayParams = new List<Dictionary<string, string>>();
        public static List<Dictionary<string, string>> replayCombinedIntrface = new List<Dictionary<string, string>>();
        public static bool nextBtnClicked = false;
        public static bool previousBtnClicked = false;

        public ReplayWindowAEMCU()
        {
            InitializeComponent();
            replayCombinedIntrface = Start_Analysis_Page.rowData_Eng;
            maxTick = replayCombinedIntrface.Count();
            minTick = 0;


            minTime = Start_Analysis_Page.TimeStringToDouble(replayCombinedIntrface[0]["Time"]);
            maxTime = Start_Analysis_Page.TimeStringToDouble(replayCombinedIntrface[replayCombinedIntrface.Count - 1]["Time"]);
            minTimeDisplay.Text = replayCombinedIntrface[0]["Time"];
            maxTimeDisplay.Text = replayCombinedIntrface[replayCombinedIntrface.Count - 1]["Time"];
            slider.Minimum = minTick;
            slider.Maximum = maxTick;
            replayDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Parameters",
                Binding = new Binding("[Parameters]"),
                Width = 650,
                FontSize = 20
            });
            replayDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Data",
                Binding = new Binding("[Data]"),
                Width = 200,
                FontSize = 20
            });
        }
        private void Start_Click(object sender, RoutedEventArgs e)
        {
            start_Btn.Background = Brushes.Green;
            pause_Btn.Background = Brushes.SkyBlue;
            next_Btn.Background = Brushes.SkyBlue;
            previous_Btn.Background = Brushes.SkyBlue;

            pause_Btn.Visibility = Visibility.Visible;
            next_Btn.Visibility = Visibility.Collapsed;
            previous_Btn.Visibility = Visibility.Collapsed;
            start_Btn.Visibility = Visibility.Collapsed;

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(500);
            timer.Tick += (S, ev) => Run(1);

            if (!timer.IsEnabled)
            {
                timer.Start();
            }
        }

        public void Run(int direction)
        {
            int dataChanged = 0;
            while (dataChanged <= 1)
            {
                replayDataGrid.ItemsSource = null;
                if (Tick > 0 && Tick < replayCombinedIntrface.Count - 1)
                {
                    dataChanged = 0;
                    int i = 0;
                    Dictionary<string, string> dataPrev = new Dictionary<string, string>();
                    Dictionary<string, string> dataCur = new Dictionary<string, string>();
                    //if (previousBtnClicked)
                    //{
                    //    dataPrev = replayCombinedIntrface[(int)Tick];
                    //    dataCur = replayCombinedIntrface[(int)Tick + direction];
                    //    previousBtnClicked = false;
                    //}
                    //if (nextBtnClicked)
                    {
                        dataPrev = replayCombinedIntrface[(int)Tick - direction];
                        dataCur = replayCombinedIntrface[(int)Tick];
                        nextBtnClicked = false;
                    }
                    replayParams.Clear();
                    foreach (var key in dataPrev.Keys)
                    {
                        Dictionary<string, string> row = new Dictionary<string, string>();
                        i = 0;
                        if (i++ >= 0)
                        {
                            if (i == 1)
                            {
                                if (key == "Time")
                                {
                                    row["Parameters"] = key;
                                    row["Data"] = dataCur[key];
                                    replayParams.Add(row);
                                    CurEventTime = dataCur[key];
                                }
                            }
                            if (dataPrev[key] != dataCur[key])
                            {
                                //if (i == 1)
                                //{
                                //    CurEventTime = dataCur[key];
                                //}
                                if (key != "Time")
                                {
                                    row["Parameters"] = key;
                                    row["Data"] = dataCur[key];
                                    dataChanged++;
                                    // replayDataGrid.ItemsSource = dataCur;
                                    //Console.WriteLine(key,dataCur[key])
                                    replayParams.Add(row);
                                }
                            }
                        }
                    }
                    i = 0;
                    replayDataGrid.ItemsSource = replayParams;
                    foreach (var data in replayParams)
                    {
                        var Values = data.ToList();
                        if (Values[1].Value.Contains("INVALID"))
                        {
                            replayDataGrid.SelectedItems.Add(data);
                            replayDataGrid.ScrollIntoView(replayDataGrid.SelectedItems[0]);
                        }
                    }
                    ListCollectionView view = CollectionViewSource.GetDefaultView(replayDataGrid.ItemsSource) as ListCollectionView;
                    if (view != null)
                    {
                        view.Refresh();
                    }
                }
                else
                {
                    Tick += direction;
                    slider.Value = Tick;
                    break;
                }
                Tick += direction;
                slider.Value = Tick;
            }
        }

        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {
            canAddEvent = true;
            start_Btn.Background = Brushes.SkyBlue;
            pause_Btn.Background = Brushes.Red;
            next_Btn.Background = Brushes.SkyBlue;
            previous_Btn.Background = Brushes.SkyBlue;

            start_Btn.Visibility = Visibility.Visible;
            next_Btn.Visibility = Visibility.Visible;
            previous_Btn.Visibility = Visibility.Visible;
            pause_Btn.Visibility = Visibility.Collapsed;
            //Run(1);
            timer?.Stop();
        }

        private void Next_Btn_Click(object sender, RoutedEventArgs e)
        {
            start_Btn.Background = Brushes.SkyBlue;
            pause_Btn.Background = Brushes.Red;
            previous_Btn.Background = Brushes.SkyBlue;
            next_Btn.Background = Brushes.Yellow;
            timer?.Stop();
            nextBtnClicked = true;
            Run(1);

        }

        private void Previous_Btn_Click(object sender, RoutedEventArgs e)
        {
            Tick = Tick - 1;
            start_Btn.Background = Brushes.SkyBlue;
            pause_Btn.Background = Brushes.Red;
            next_Btn.Background = Brushes.SkyBlue;
            previous_Btn.Background = Brushes.Yellow;
            previousBtnClicked = true;
            Run(-1);
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Tick = (long)slider.Value;
            //Run(1);
        }

        private void AddEvent_Click(object sender, RoutedEventArgs e)
        {
            if (canAddEvent)
            {
                bool eventTextChanged = false;
                // filteCombinedInterfaceEngValues.ContextMenu.StaysOpen = false;
                //if (Configure_Analysis.filteCombinedInterfaceEngValues.SelectedItem == null)
                //    return;
                //var selectedRow = filteCombinedInterfaceEngValues.SelectedItem;
                //selectedEventLogIndex = filteCombinedInterfaceEngValues.SelectedIndex;
                string timeString = CurEventTime;
                double timeDouble = Start_Analysis_Page.TimeStringToDouble(CurEventTime);
                //  var eventLog = EventLogs.FirstOrDefault(e => Math.Abs(TimeStringToDouble(e.TimeLog) - TimeStringToDouble(data["Time"])) < 0.001);
                string default_input = "";
                foreach (var logs in Start_Analysis_Page.EventLogs)
                {
                    if (timeString == logs.TimeLog)
                    {
                        //logs[time] = input;
                        default_input = logs.EventText;
                    }
                }
                //((Dictionary<string, string>)filteCombinedInterfaceEngValues.SelectedItems[0])["Event_Log"] = EventTextinput;
                Start_Analysis_Page.EventTextInput = Microsoft.VisualBasic.Interaction.InputBox("Enter Event log", "Add Event", default_input);
                Start_Analysis_Page.evenLogList_IntefaceEng.Add(Start_Analysis_Page.EventTextInput);
                // LoadCombinedInterface_EventLogComboBox();
                if (string.IsNullOrWhiteSpace(Start_Analysis_Page.EventTextInput))
                    return;
                if (Start_Analysis_Page.EventLogs.Count > 0)
                {
                    foreach (var logs in Start_Analysis_Page.EventLogs)
                    {
                        if (timeString == logs.TimeLog)
                        {
                            //logs[time] = input;
                            logs.EventText = Start_Analysis_Page.EventTextInput;
                            eventTextChanged = true;
                        }
                    }
                }
                if (!eventTextChanged)
                {
                    Start_Analysis_Page.EventLogs.Add(new EventLogEntry
                    (
                         timeString,
                         Start_Analysis_Page.EventTextInput
                    ));
                }

                //if (existingEvent!=null) 
                //{
                //    existingEvent.EventText = EventTextinput;
                //}
                //else
                //{
                //    EventLogs.Add(new EventLogEntry
                //    (
                //         timeString,
                //         EventTextinput
                //    ));
                //}`

                Start_Analysis_Page.eventLogFilePath = Start_Analysis_Page.getEventLog_FileName(Start_Analysis_Page.eventLogFileName_Mil, Start_Analysis_Page.eventLogFileName_Arinc, Start_Analysis_Page.eventLogFileName_Discrete, Start_Analysis_Page.eventLogFileName_Analog, Start_Analysis_Page.eventLogSessionId);

                Start_Analysis_Page.SaveEventLogs(Start_Analysis_Page.eventLogFilePath);
            }
            else
            {
                MessageBox.Show("Pause the Session");
            }
        }

        private void CloseReplayWindow_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


    }
}
