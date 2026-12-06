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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace LSS_REPLAY
{
    enum Rh { SessionID_Type1 = 1, SessionID_Type2 = 1, BetaTrue = 58, RecTime_Type1 = 2, RecTime_Type2 = 2, NyTrue = 59, NyTrue_min = 64, NyTrue_max = 63, AOATrue = 56, AOATrue_max = 60, AOATrue_min = 61, Vertical_AirSpeed = 51, IAS_True = 4, IAS_min = 66, IAS_max = 65, AltScaleTrue = 3, HazardousAlt = 53, RadioAlt = 54, Mach_num = 5, Pitch = 7, IAS_max_Ws = 79, IAS_min_WS = 81 };

    public partial class LSSReplay_US : UserControl
    {
        DispatcherTimer timer = new DispatcherTimer();
        public int tick = 0;
        public static List<VSO_RecordedData> recData_T2 = new List<VSO_RecordedData>();
        public static List<VSO_RecordedData> recData_T1 = new List<VSO_RecordedData>();
        public static Dictionary<int, List<Recorded_Type1>> recData_T1Dict = new Dictionary<int, List<Recorded_Type1>>();
        public static Dictionary<int, List<Recorded_Type2>> recData_T2Dict = new Dictionary<int, List<Recorded_Type2>>();
        public static List<Replay_Row> T1_T2DataCombined = new List<Replay_Row>();
        public static List<Replay_Row> T1_T2FilterDataList = new List<Replay_Row>();
        public static long tickStepsize;
        public static double threadSpeed;
        public static DataGrid row = new DataGrid();
        public static double originX = 500;
        public static double originY = 400;
        public static double innerRadius1 = 10;
        public static double innerRadius2 = 20;
        public static string path = "LSS_Replay_Files\\Downloaded_Data";
        public static int Cur_SessionID;
        public static double Cur_Tick;
        public static bool Reset = true;
        public static long MaxTick;
        public static long MinTick;
        public static long MaxSID;
        public static long MinSID;
        public static bool nextClickedFirst = false;
        public static bool previousClickedFirst = false;
        public static int selectedIndex;
        public static Dictionary<string, List<string>> checkedBoxValues = new Dictionary<string, List<string>>();
        public static bool sliderClickedFirst = false;
        //********************************AOA********************************
        public static double alphaScaleX = 175;
        public static double alphaScaleY = 500;
        public static double aoaTrueMax = 40;
        public static double aoaTrueMin = -10;
        public static double alphaScaleRadius = Math.Sqrt(((alphaScaleY - originY) * (alphaScaleY - originY)) + ((alphaScaleX - originX) * (alphaScaleX - originX)));
        public static Polygon aoaTrue = new Polygon();
        public static Polyline aoaMax = new Polyline();
        public static Polyline aoaMin = new Polyline();
        public static Label aoaNum = new Label();
        //********************************NY********************************
        public static double nyScaleX = 150;
        public static double nyScaleY = 400;
        public static double nyScaleSegLength = 23;
        public static double nyScaleTopSegCount = 9;
        public static double nyScaleBottomSegCount = 3;
        public static double nyTrueMax = 10;
        public static double nyTrueMin = -2;
        public static Polygon nyTrue = new Polygon();
        public static Line nyTrueLine = new Line();
        public static Polyline nyMin = new Polyline();
        public static Polyline nyMax = new Polyline();
        public static double nyTopScaleY;
        public static double nyBottomScaleY;
        public static Label nyNum = new Label();

        //********************************Vertical Air Speed********************************
        public static double vasOriginX = 900;
        public static double vasOriginY = 300;
        public static double vasTrueMax = 60;
        public static double vasTrueMin = -60;
        public static double vasTrueMaxUI = 15;
        public static double vasTrueMinUI = -15;
        public static double vasScaleX = 800;
        public static double vasScaleY = 300;
        public static double vasUpperTrueLimit = 16;
        public static double vasLowerTrueLimit = -16;
        public static double vasScaleRadius = Math.Sqrt(((vasScaleY - vasOriginY) * (vasScaleY - vasOriginY)) + ((vasScaleX - vasOriginX) * (vasScaleX - vasOriginX)));
        public static Label vasNum = new Label();
        public static Label vasNumUI = new Label();
        public static Polygon vasTrue = new Polygon();

        //*******************************Indicated Air Speed********************************
        public static double iasTrueMax = 1400;
        public static double iasTrueMin = 200;
        public static double iasTrue = 575;
        public static double iasScaleX = 300;
        public static double iasScaleY = 600;
        public static double iasAngle0 = 0;
        public static double iasAngle2 = 36;
        public static double iasAngle4 = 144;
        public static double iasAngle10 = 360;
        public static double iasScaleRadius = 120;
        public static Polygon iasTrueUI = new Polygon();
        public static Polyline iasTrueMaxPointer = new Polyline();
        public static Polyline iasTrueMinPointer = new Polyline();
        public static Label iasNum = new Label();
        public static double iasMaxValInnerRadius = 5;
        public static double iasMaxValOuterRadius = 5;
        public static TextBox iasRotationalCountUI = new TextBox();
        public static TextBox iasTrueValUI_in_Knots = new TextBox();
        public static TextBox iasTrueValUI = new TextBox();
        public static double iasT0Val = 0;
        public static double iasT2Val = 200;
        public static double iasT4Val = 400;
        public static double iasT10Val = 1000;
        public static int iasRotationalCount;
        public static double iasTthetaCurr;
        public static double iastrueKnotsConst = 0.540003;
        public static bool iasTruePointerVisible = false;
        public static double iasTrueValUIScaleX = 100;
        public static double iasTrueValUIScaleY = 210;

        //********************************Altitude Scale********************************
        public static double asScaleX = 750;
        public static double asScaleY = 600;
        public static double asAngle0 = 0;
        public static double asAngle10 = 360;
        public static double asScaleRadius = 120;
        public static double asScaleOuterRadius = 125;
        public static Label asNum = new Label();
        public static Polygon asTrue1UI = new Polygon();
        public static Polygon asTrue2UI = new Polygon();
        public static Polyline asTrueMinPointer = new Polyline();
        public static double asMinValInnerRadius = 5;
        public static double asMinValOuterRadius = 5;
        public static double asT0Val = 0;
        public static double asT10Val = 1000;
        public static double asT100Val = 10000;
        public static double asTthetaCurr;
        public static Line radioAltCircle = new Line();
        public static Polyline radioAltLine = new Polyline();
        public static TextBox asRotationalCountUI = new TextBox();
        public static TextBox asRadioAltitudeUI = new TextBox();
        public static TextBox asTrue2UIText = new TextBox();
        public static int asRotationalCountP1;
        public static int asRotationalCountP2;
        public static double asTthetaCurrP1;
        public static double asTthetaCurrP2;
        public static bool ktValueVisible = false;
        public static double radioAltScaleX = 825;
        public static double radioAltScaleY = 730;
        public static double asTrue2UIScaleX = 800;
        public static double asTrue2UIScaleY = 100;
        public static TextBox hazAltUI = new TextBox();
        public static double hazAltUIScaleX = 700;
        public static double hazAltUIScaleY = 750;
        public static double hazAltVal;
        //********************************Mach Number********************************
        public static double machScaleX = 150;
        public static double machScaleY = 100;
        public static TextBox machNumUI = new TextBox();
        public static double machVal = 0.35;

        //********************************Side Slip Angle(Beta) ********************************
        public static double betaScaleX = 525;
        public static double betaScaleY = 575;
        public static double betaScaleTotalLength = 90;
        public static double betaScaleLength = 35;
        public static double betaTrueMax = 15;
        public static double betaTrueMin = -15;
        public static double betaLeftScaleX;
        public static double betaRightScaleX;
        public static Polygon betaTrue = new Polygon();
        public static double betaTrueUIVal;

        //******************************** Pitch ********************************
        public static double PitchScaleX = 150;
        public static double PitchScaleY = 300;
        public static double PitchSegDistance = 80;
        public static double PitchSegWidth = 150;
        public static double PitchSegHeight = 10;
        public static Label pitchNum = new Label();
        public static double aircraftscaleLength = 50;
        public static double aircraftLeftScaleX;
        public static double aircraftRightScaleX;
        public static double aircraftScaleY = 150;
        public static double PitchMax = 90;
        public static double PitchMin = -90;
        public static double PitchMaxUI = 870;
        public static double PitchMinUI = -570;
        public static double PitchTrueUIVal;
        public static Line pitchUpperCircle = new Line();
        public static Line pitchLowerCircle = new Line();
        public static double pitchCircleRadius = 150;
        public static Polygon pitchWindow = new Polygon();

        public static int selectedValueInterfaceIndex = 0;
        public static double selectedTimeInterface = -1;
        public static string prevTransitionValInterface = null;
        public static string currTransitionValInterface = null;
        public static int currentHeighlightedRowIndex_Interface = 0;
        public static string currentHeighlightedParameter_Interface = null;
        public static string nearestTime_EventDropDown = "";
        public static string selectedEvent = "";
        public static List<EventLogEntry_LSS> EventLogs_LSS { get; set; } = new List<EventLogEntry_LSS>();
        public static string EventTextInput = "";
        public static List<string> evenLogList_IntefaceEng = new List<string>();
        public static string eventLogFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EventFolder\\");

        public static string eventLogFilePath = null;
        public static List<Dictionary<string, string>> rowData = new List<Dictionary<string, string>>();
        public static string previousEventsLogFile;

        public LSSReplay_US()
        {
            InitializeComponent();

            this.VSO_page.Children.Clear();
            previousEventsLogFile = getEventLog_FileName(LSS_MainWindow.LSS_fileName);
            LoadEventLogs(previousEventsLogFile);

            timer = new DispatcherTimer();
            // timer.Interval = TimeSpan.FromMilliseconds(threadSpeed);
            timer.Tick += (S, ev) => Run(1);
            String[] csvfiles = Directory.GetFiles(path, "*.csv");
            foreach (string file in csvfiles)
            {
                string filename = System.IO.Path.GetFileName(file);
                bool ishead = true;
                foreach (string lines in File.ReadLines(file))
                {
                    if (ishead)
                    {
                        ishead = false;
                        continue;
                    }
                    string[] recData = lines.TrimEnd(',').Split(',');
                    if (filename.Contains("Type2"))
                    {
                        VSO_RecordedData recData_Type2 = new VSO_RecordedData
                       (
                           Convert.ToInt32(recData[(int)Rh.SessionID_Type2]),
                            Convert.ToInt64(recData[(int)Rh.RecTime_Type2]),
                            Convert.ToDouble(recData[(int)Rh.NyTrue]),
                            Convert.ToDouble(recData[(int)Rh.NyTrue_max]),
                            Convert.ToDouble(recData[(int)Rh.NyTrue_min]),
                            Convert.ToDouble(recData[(int)Rh.AOATrue]),
                            Convert.ToDouble(recData[(int)Rh.AOATrue_max]),
                            Convert.ToDouble(recData[(int)Rh.AOATrue_min]),
                            Convert.ToDouble(recData[(int)Rh.IAS_True]),
                            Convert.ToDouble(recData[(int)Rh.IAS_min]),
                            Convert.ToDouble(recData[(int)Rh.IAS_max]),
                            Convert.ToDouble(recData[(int)Rh.AltScaleTrue]),
                            Convert.ToDouble(recData[(int)Rh.Mach_num]),
                            Convert.ToInt32(recData[(int)Rh.IAS_min_WS]),
                            Convert.ToInt32(recData[(int)Rh.IAS_max_Ws]),
                            Convert.ToDouble(recData[(int)Rh.BetaTrue]),
                            Convert.ToDouble(recData[(int)Rh.Pitch])
                        );
                        recData_T2.Add(recData_Type2);
                    }

                    if (filename.Contains("Type1"))
                    {
                        VSO_RecordedData recData_Type1 = new VSO_RecordedData
                        (
                            Convert.ToInt32(recData[(int)Rh.SessionID_Type1]),
                            Convert.ToInt64(recData[(int)Rh.RecTime_Type1]),
                            Convert.ToDouble(recData[(int)Rh.Vertical_AirSpeed]),
                            Convert.ToDouble(recData[(int)Rh.HazardousAlt]),
                            Convert.ToDouble(recData[(int)Rh.RadioAlt])
                        );
                        recData_T1.Add(recData_Type1);
                    }
                }
            }

            foreach (VSO_RecordedData dataT1 in recData_T1)
            {
                var temp_record = new Recorded_Type1(dataT1.Time_T1, dataT1.Vertical_AirSpeed, dataT1.Haz_Altitude, dataT1.Radio_Altitude);
                if (!recData_T1Dict.ContainsKey(dataT1.SessionID_T1))
                {
                    recData_T1Dict[dataT1.SessionID_T1] = new List<Recorded_Type1>() { temp_record };
                }
                else
                {
                    recData_T1Dict[dataT1.SessionID_T1].Add(temp_record);
                }
            }

            foreach (VSO_RecordedData dataT2 in recData_T2)
            {
                var temp_record = new Recorded_Type2(dataT2.Time_T2, dataT2.Ny_True, dataT2.Ny_Max, dataT2.Ny_Min, dataT2.AOA_True, dataT2.AOA_Max, dataT2.AOA_Min, dataT2.IAS_True, dataT2.IAS_Min, dataT2.IAS_Max, dataT2.AltScale, dataT2.Mach_Num, dataT2.IAS_Min_WS, dataT2.IAS_Max_WS, dataT2.Beta_True, dataT2.Pitch);
                if (!recData_T2Dict.ContainsKey(dataT2.SessionID_T2))
                {
                    recData_T2Dict[dataT2.SessionID_T2] = new List<Recorded_Type2>() { temp_record };
                }
                else
                {
                    recData_T2Dict[dataT2.SessionID_T2].Add(temp_record);
                }
            }

            T1_T2DataCombined = combineDataFor_DataGrid();
            LoadCombinedInterface_ParameterComboBox();
            ConvertList_Dict(T1_T2DataCombined);
            recDataGrid.AutoGeneratingColumn += DataGrid_AutoGeneratingColumn;
            recDataGrid.ItemsSource = T1_T2DataCombined;
            //writeDataToCSV
            ListCollectionView view = CollectionViewSource.GetDefaultView(recDataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            Initialize_SID();
            Line line = new Line();
            //--------------- Static ---------------
            double dTheta = 1;
            for (double angle = aoaTrueMax; angle > aoaTrueMin; angle -= dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Round;
                line.StrokeEndLineCap = PenLineCap.Round;
                line.X1 = originX - alphaScaleRadius * Math.Cos(angle * Math.PI / 180);
                line.Y1 = originY - alphaScaleRadius * Math.Sin(angle * Math.PI / 180);

                line.X2 = originX - alphaScaleRadius * Math.Cos((angle - dTheta) * Math.PI / 180);
                line.Y2 = originY - alphaScaleRadius * Math.Sin((angle - dTheta) * Math.PI / 180);
                this.VSO_page.Children.Add(line);
            }

            dTheta = 5;
            for (double angle = aoaTrueMax; angle >= aoaTrueMin; angle -= dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Square;
                line.StrokeEndLineCap = PenLineCap.Flat;
                line.X1 = originX - alphaScaleRadius * Math.Cos(angle * Math.PI / 180);
                line.Y1 = originY - alphaScaleRadius * Math.Sin(angle * Math.PI / 180);
                line.X2 = originX - (alphaScaleRadius - innerRadius1) * Math.Cos((angle) * Math.PI / 180);
                line.Y2 = originY - (alphaScaleRadius - innerRadius1) * Math.Sin((angle) * Math.PI / 180);
                if (angle % 2 == 0)
                {
                    line.X2 = originX - (alphaScaleRadius - innerRadius2) * Math.Cos((angle) * Math.PI / 180);
                    line.Y2 = originY - (alphaScaleRadius - innerRadius2) * Math.Sin((angle) * Math.PI / 180);
                }
                this.VSO_page.Children.Add(line);
                if ((angle >= 25 && angle < 35) && (angle % 2 == 0))
                {
                    aoaNum = new Label();
                    aoaNum.Content = (angle).ToString();
                    aoaNum.Foreground = Brushes.Green;
                    aoaNum.FontSize = 24;
                    aoaNum.HorizontalContentAlignment = HorizontalAlignment.Center;
                    aoaNum.VerticalContentAlignment = VerticalAlignment.Center;
                    aoaNum.FontWeight = System.Windows.FontWeights.Bold;
                    aoaNum.Height = 50;
                    aoaNum.Width = 70;
                    Canvas.SetLeft(aoaNum, originX - (alphaScaleRadius - 42) * Math.Cos((angle) * Math.PI / 180) - (aoaNum.Width / 2));
                    Canvas.SetTop(aoaNum, originY - (alphaScaleRadius - 42) * Math.Sin((angle) * Math.PI / 180) - (aoaNum.Height / 2));
                    this.VSO_page.Children.Add(aoaNum);
                }
                else if ((angle >= 0 && angle < 35) && (angle % 2 == 0))
                {
                    Label aoaNumTemp = new Label();
                    aoaNumTemp.Content = (angle).ToString();
                    aoaNumTemp.Foreground = Brushes.Green;
                    aoaNumTemp.HorizontalContentAlignment = HorizontalAlignment.Center;
                    aoaNumTemp.VerticalContentAlignment = VerticalAlignment.Center;
                    aoaNumTemp.FontWeight = System.Windows.FontWeights.Bold;
                    aoaNumTemp.FontSize = 24;
                    aoaNumTemp.Height = 50;
                    aoaNumTemp.Width = 50;
                    Canvas.SetLeft(aoaNumTemp, originX - (alphaScaleRadius - 42) * Math.Cos((angle) * Math.PI / 180) - (aoaNumTemp.Width / 2));
                    Canvas.SetTop(aoaNumTemp, originY - (alphaScaleRadius - 42) * Math.Sin((angle) * Math.PI / 180) - (aoaNumTemp.Height / 2));
                    this.VSO_page.Children.Add(aoaNumTemp);
                }
            }

            double nyScaleTopSeg = nyScaleSegLength * nyScaleTopSegCount;
            double nyScaleBottomSeg = nyScaleSegLength * nyScaleBottomSegCount;
            nyTopScaleY = nyScaleY - nyScaleTopSeg;
            nyBottomScaleY = nyScaleY + nyScaleBottomSeg;
            line = new Line();
            line.X1 = nyScaleX;
            line.Y1 = nyTopScaleY;
            line.X2 = nyScaleX;
            line.Y2 = nyBottomScaleY;
            line.Stroke = Brushes.Green;
            line.StrokeThickness = 3;
            line.StrokeStartLineCap = PenLineCap.Flat;
            line.StrokeEndLineCap = PenLineCap.Flat;
            this.VSO_page.Children.Add(line);


            double betaScaleLeftSeg = betaScaleTotalLength;
            double betaScaleRightSeg = betaScaleTotalLength;
            betaLeftScaleX = betaScaleX - betaScaleLeftSeg;
            betaRightScaleX = betaScaleX + betaScaleRightSeg;
            line = new Line();
            line.X1 = betaLeftScaleX;
            line.Y1 = betaScaleY;
            line.X2 = betaRightScaleX;
            line.Y2 = betaScaleY;
            line.Stroke = Brushes.Green;
            line.StrokeThickness = 3;
            line.StrokeStartLineCap = PenLineCap.Flat;
            line.StrokeEndLineCap = PenLineCap.Flat;
            this.VSO_page.Children.Add(line);


            dTheta = 1;
            for (double angle = vasTrueMax; angle > vasTrueMin; angle -= dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Round;
                line.StrokeEndLineCap = PenLineCap.Round;
                line.X1 = (vasOriginX) - vasScaleRadius * Math.Cos(angle * Math.PI / 180);
                line.Y1 = (vasOriginY) - vasScaleRadius * Math.Sin(angle * Math.PI / 180);

                line.X2 = (vasOriginX) - vasScaleRadius * Math.Cos((angle - dTheta) * Math.PI / 180);
                line.Y2 = (vasOriginY) - vasScaleRadius * Math.Sin((angle - dTheta) * Math.PI / 180);
                this.VSO_page.Children.Add(line);
            }

            dTheta = 1;
            for (double angle = vasTrueMaxUI; angle >= vasTrueMinUI; angle -= dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Square;
                line.StrokeEndLineCap = PenLineCap.Flat;

                if (angle == 0)
                {
                    line.X1 = vasOriginX - vasScaleRadius * Math.Cos(((angle * vasTrueMax / vasTrueMaxUI)) * Math.PI / 180);
                    line.Y1 = vasOriginY - vasScaleRadius * Math.Sin(((angle * vasTrueMax / vasTrueMaxUI)) * Math.PI / 180);
                    line.X2 = vasOriginX - (vasScaleRadius - innerRadius2) * Math.Cos(((angle * vasTrueMax / vasTrueMaxUI)) * Math.PI / 180);
                    line.Y2 = vasOriginY - (vasScaleRadius - innerRadius2) * Math.Sin(((angle * vasTrueMax / vasTrueMaxUI)) * Math.PI / 180);
                    this.VSO_page.Children.Add(line);
                }
                else if (angle >= -5 && angle <= 5)
                {
                    line.X1 = vasOriginX - vasScaleRadius * Math.Cos(((angle * vasTrueMax / vasTrueMaxUI)) * Math.PI / 180);
                    line.Y1 = vasOriginY - vasScaleRadius * Math.Sin(((angle * vasTrueMax / vasTrueMaxUI)) * Math.PI / 180);
                    line.X2 = vasOriginX - (vasScaleRadius - innerRadius1) * Math.Cos(((angle * vasTrueMax / vasTrueMaxUI)) * Math.PI / 180);
                    line.Y2 = vasOriginY - (vasScaleRadius - innerRadius1) * Math.Sin(((angle * vasTrueMax / vasTrueMaxUI)) * Math.PI / 180);
                    this.VSO_page.Children.Add(line);
                }
                else if (angle == 15 || angle == 10 || angle == -10 || angle == -15)
                {
                    line.X1 = vasOriginX - vasScaleRadius * Math.Cos((angle * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                    line.Y1 = vasOriginY - vasScaleRadius * Math.Sin((angle * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                    line.X2 = vasOriginX - (vasScaleRadius - innerRadius2) * Math.Cos((angle * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                    line.Y2 = vasOriginY - (vasScaleRadius - innerRadius2) * Math.Sin((angle * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                    this.VSO_page.Children.Add(line);

                    if (angle == 10 || angle == -10)
                    {

                        vasNum = new Label();
                        vasNum.Content = (Math.Abs(angle)).ToString();
                        vasNum.Foreground = Brushes.Green;
                        vasNum.HorizontalContentAlignment = HorizontalAlignment.Center;
                        vasNum.VerticalContentAlignment = VerticalAlignment.Center;
                        vasNum.FontWeight = System.Windows.FontWeights.Bold;
                        vasNum.FontSize = 24;
                        vasNum.Height = 50;
                        vasNum.Width = 50;

                        Canvas.SetLeft(vasNum, vasOriginX - (vasScaleRadius - 40) * Math.Cos((angle * vasTrueMax / vasTrueMaxUI) * Math.PI / 180) - (vasNum.Width / 2));
                        Canvas.SetTop(vasNum, vasOriginY - (vasScaleRadius - 40) * Math.Sin((angle * vasTrueMax / vasTrueMaxUI) * Math.PI / 180) - (vasNum.Height / 2));
                        this.VSO_page.Children.Add(vasNum);
                    }
                }

            }

            dTheta = 1;
            int iasNumUI = 0;
            for (double angle = iasAngle0; angle < iasAngle10; angle += dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Round;
                line.StrokeEndLineCap = PenLineCap.Round;
                line.X1 = iasScaleX - iasScaleRadius * Math.Cos(angle * Math.PI / 180);
                line.Y1 = iasScaleY - iasScaleRadius * Math.Sin(angle * Math.PI / 180);

                line.X2 = iasScaleX - iasScaleRadius * Math.Cos((angle - dTheta) * Math.PI / 180);
                line.Y2 = iasScaleY - iasScaleRadius * Math.Sin((angle - dTheta) * Math.PI / 180);
                this.VSO_page.Children.Add(line);


            }

            dTheta = (iasAngle2 - iasAngle0) / 4;
            for (double angle = iasAngle0 + 90; angle < iasAngle2 + 90; angle += dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Round;
                line.StrokeEndLineCap = PenLineCap.Round;
                line.X1 = iasScaleX - iasScaleRadius * Math.Cos(angle * Math.PI / 180);
                line.Y1 = iasScaleY - iasScaleRadius * Math.Sin(angle * Math.PI / 180);
                line.X2 = iasScaleX - (iasScaleRadius - innerRadius1) * Math.Cos((angle) * Math.PI / 180);
                line.Y2 = iasScaleY - (iasScaleRadius - innerRadius1) * Math.Sin((angle) * Math.PI / 180);

                if (Math.Round(angle - iasAngle0 - 90) % Math.Round(dTheta * 2) == 0)
                {
                    line.X2 = iasScaleX - (iasScaleRadius - innerRadius2) * Math.Cos((angle) * Math.PI / 180);
                    line.Y2 = iasScaleY - (iasScaleRadius - innerRadius2) * Math.Sin((angle) * Math.PI / 180);

                    iasNum = new Label();
                    iasNum.Content = (iasNumUI).ToString();
                    iasNum.Foreground = Brushes.Green;
                    iasNum.FontWeight = System.Windows.FontWeights.Bold;
                    iasNum.FontSize = 24;
                    iasNum.Height = 50;
                    iasNum.Width = 50;
                    iasNum.HorizontalContentAlignment = HorizontalAlignment.Center;
                    iasNum.VerticalContentAlignment = VerticalAlignment.Center;
                    Canvas.SetLeft(iasNum, iasScaleX - (iasScaleRadius - 30) * Math.Cos((angle) * Math.PI / 180) - (iasNum.Width / 2));
                    Canvas.SetTop(iasNum, iasScaleY - (iasScaleRadius - 30) * Math.Sin((angle) * Math.PI / 180) - (iasNum.Height / 2));
                    this.VSO_page.Children.Add(iasNum);
                    iasNumUI++;
                }
                this.VSO_page.Children.Add(line);
            }

            dTheta = (iasAngle4 - iasAngle2) / 10;
            for (double angle = iasAngle2 + 90; angle < iasAngle4 + 90; angle += dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Round;
                line.StrokeEndLineCap = PenLineCap.Round;
                line.X1 = iasScaleX - iasScaleRadius * Math.Cos(angle * Math.PI / 180);
                line.Y1 = iasScaleY - iasScaleRadius * Math.Sin(angle * Math.PI / 180);
                line.X2 = iasScaleX - (iasScaleRadius - innerRadius1) * Math.Cos((angle) * Math.PI / 180);
                line.Y2 = iasScaleY - (iasScaleRadius - innerRadius1) * Math.Sin((angle) * Math.PI / 180);

                if (Math.Round(angle - iasAngle2 - 90) % Math.Round(dTheta * 5) == 0)
                {
                    line.X2 = iasScaleX - (iasScaleRadius - innerRadius2) * Math.Cos((angle) * Math.PI / 180);
                    line.Y2 = iasScaleY - (iasScaleRadius - innerRadius2) * Math.Sin((angle) * Math.PI / 180);

                    iasNum = new Label();
                    iasNum.Content = (iasNumUI).ToString();
                    iasNum.Foreground = Brushes.Green;
                    iasNum.FontWeight = System.Windows.FontWeights.Bold;
                    iasNum.FontSize = 24;
                    iasNum.Height = 50;
                    iasNum.Width = 50;
                    iasNum.HorizontalContentAlignment = HorizontalAlignment.Center;
                    iasNum.VerticalContentAlignment = VerticalAlignment.Center;
                    Canvas.SetLeft(iasNum, iasScaleX - (iasScaleRadius - 30) * Math.Cos((angle) * Math.PI / 180) - (iasNum.Width / 2));
                    Canvas.SetTop(iasNum, iasScaleY - (iasScaleRadius - 30) * Math.Sin((angle) * Math.PI / 180) - (iasNum.Height / 2));
                    this.VSO_page.Children.Add(iasNum);
                    iasNumUI++;
                }
                this.VSO_page.Children.Add(line);
            }

            dTheta = (iasAngle10 - iasAngle4) / 12;
            for (double angle = iasAngle4 + 90; angle < iasAngle10 + 90; angle += dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Round;
                line.StrokeEndLineCap = PenLineCap.Round;
                line.X1 = iasScaleX - iasScaleRadius * Math.Cos(angle * Math.PI / 180);
                line.Y1 = iasScaleY - iasScaleRadius * Math.Sin(angle * Math.PI / 180);
                line.X2 = iasScaleX - (iasScaleRadius - innerRadius1) * Math.Cos((angle) * Math.PI / 180);
                line.Y2 = iasScaleY - (iasScaleRadius - innerRadius1) * Math.Sin((angle) * Math.PI / 180);

                if (Math.Round(angle - iasAngle4 - 90) % Math.Round(dTheta * 2) == 0)
                {
                    line.X2 = iasScaleX - (iasScaleRadius - innerRadius2) * Math.Cos((angle) * Math.PI / 180);
                    line.Y2 = iasScaleY - (iasScaleRadius - innerRadius2) * Math.Sin((angle) * Math.PI / 180);

                    iasNum = new Label();
                    iasNum.Content = (iasNumUI).ToString();
                    iasNum.Foreground = Brushes.Green;
                    iasNum.FontSize = 24;
                    iasNum.FontWeight = System.Windows.FontWeights.Bold;
                    iasNum.Height = 50;
                    iasNum.Width = 50;
                    iasNum.HorizontalContentAlignment = HorizontalAlignment.Center;
                    iasNum.VerticalContentAlignment = VerticalAlignment.Center;
                    Canvas.SetLeft(iasNum, iasScaleX - (iasScaleRadius - 30) * Math.Cos((angle) * Math.PI / 180) - (iasNum.Width / 2));
                    Canvas.SetTop(iasNum, iasScaleY - (iasScaleRadius - 30) * Math.Sin((angle) * Math.PI / 180) - (iasNum.Height / 2));
                    this.VSO_page.Children.Add(iasNum);
                    iasNumUI++;
                }
                this.VSO_page.Children.Add(line);
            }

            dTheta = 1;
            for (double angle = asAngle0; angle < asAngle10; angle += dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Round;
                line.StrokeEndLineCap = PenLineCap.Round;
                line.X1 = asScaleX - asScaleRadius * Math.Cos(angle * Math.PI / 180);
                line.Y1 = asScaleY - asScaleRadius * Math.Sin(angle * Math.PI / 180);

                line.X2 = asScaleX - asScaleRadius * Math.Cos((angle - dTheta) * Math.PI / 180);
                line.Y2 = asScaleY - asScaleRadius * Math.Sin((angle - dTheta) * Math.PI / 180);
                this.VSO_page.Children.Add(line);

            }

            dTheta = (asAngle10 - asAngle0) / 10;
            int haNumUI = 0;
            for (double angle = asAngle0 + 90; angle < asAngle10 + 90; angle += dTheta)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Round;
                line.StrokeEndLineCap = PenLineCap.Round;
                line.X1 = asScaleX - asScaleRadius * Math.Cos(angle * Math.PI / 180);
                line.Y1 = asScaleY - asScaleRadius * Math.Sin(angle * Math.PI / 180);
                line.X2 = asScaleX - (asScaleRadius - innerRadius2) * Math.Cos((angle) * Math.PI / 180);
                line.Y2 = asScaleY - (asScaleRadius - innerRadius2) * Math.Sin((angle) * Math.PI / 180);

                asNum = new Label();
                asNum.Content = (haNumUI).ToString();
                asNum.Foreground = Brushes.Green;
                asNum.FontWeight = System.Windows.FontWeights.Bold;
                asNum.FontSize = 24;
                asNum.Height = 50;
                asNum.Width = 50;
                asNum.HorizontalContentAlignment = HorizontalAlignment.Center;
                asNum.VerticalContentAlignment = VerticalAlignment.Center;
                Canvas.SetLeft(asNum, asScaleX - (asScaleRadius - 30) * Math.Cos((angle) * Math.PI / 180) - (asNum.Width / 2));
                Canvas.SetTop(asNum, asScaleY - (asScaleRadius - 30) * Math.Sin((angle) * Math.PI / 180) - (asNum.Height / 2));
                this.VSO_page.Children.Add(asNum);
                haNumUI++;

                this.VSO_page.Children.Add(line);
            }

            dTheta = 1;
            for (double angle = asAngle0; angle < asAngle10; angle += dTheta)
            {
                radioAltCircle = new Line();
                radioAltCircle.Stroke = Brushes.Transparent;
                radioAltCircle.StrokeThickness = 3;
                radioAltCircle.StrokeStartLineCap = PenLineCap.Round;
                radioAltCircle.StrokeEndLineCap = PenLineCap.Round;
                radioAltCircle.X1 = asScaleX - (asScaleOuterRadius) * Math.Cos(angle * Math.PI / 180);
                radioAltCircle.Y1 = asScaleY - (asScaleOuterRadius) * Math.Sin(angle * Math.PI / 180);

                radioAltCircle.X2 = asScaleX - (asScaleOuterRadius) * Math.Cos((angle - dTheta) * Math.PI / 180);
                radioAltCircle.Y2 = asScaleY - (asScaleOuterRadius) * Math.Sin((angle - dTheta) * Math.PI / 180);
                this.VSO_page.Children.Add(radioAltCircle);

            }

            //--------------- Static ---------------

            //--------------- Dynamic ---------------

            aoaTrue.Stroke = Brushes.White;
            aoaTrue.StrokeThickness = 2;

            this.VSO_page.Children.Add(aoaTrue);


            aoaMax.Stroke = Brushes.Red;
            aoaMax.StrokeThickness = 3;
            aoaMax.StrokeStartLineCap = PenLineCap.Round;
            aoaMax.StrokeEndLineCap = PenLineCap.Round;

            this.VSO_page.Children.Add(aoaMax);

            aoaMin.Stroke = Brushes.Red;
            aoaMin.StrokeThickness = 3;
            aoaMin.StrokeStartLineCap = PenLineCap.Round;
            aoaMin.StrokeEndLineCap = PenLineCap.Round;

            this.VSO_page.Children.Add(aoaMin);

            int offset = 5;
            for (double points = nyScaleTopSegCount; points >= -nyScaleBottomSegCount; points -= 1)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Flat;
                line.StrokeEndLineCap = PenLineCap.Flat;
                line.X1 = nyScaleX - offset;
                line.Y1 = nyScaleY - (nyScaleSegLength * points);
                line.X2 = nyScaleX + offset;
                line.Y2 = nyScaleY - (nyScaleSegLength * points);

                if (points % 2 == 0)
                {
                    line.X1 = nyScaleX - offset * 3;
                }
                else
                {
                    if (points > 0)
                    {
                        nyNum = new Label();
                        nyNum.Content = (points).ToString();
                        nyNum.Foreground = Brushes.Green;
                        nyNum.HorizontalContentAlignment = HorizontalAlignment.Center;
                        nyNum.VerticalContentAlignment = VerticalAlignment.Center;
                        nyNum.FontWeight = System.Windows.FontWeights.Bold;
                        nyNum.FontSize = 24;
                        Canvas.SetLeft(nyNum, line.X1 - 30);
                        Canvas.SetTop(nyNum, line.Y1);
                        this.VSO_page.Children.Add(nyNum);
                    }
                }

                if (points == 0)
                    line.X2 = alphaScaleX;
                this.VSO_page.Children.Add(line);
            }

            nyTrue.Stroke = Brushes.White;
            nyTrue.StrokeThickness = 3;
            nyTrue.Fill = Brushes.White;
            this.VSO_page.Children.Add(nyTrue);

            betaTrue.Stroke = Brushes.Green;
            betaTrue.StrokeThickness = 3;
            betaTrue.Fill = Brushes.Transparent;
            this.VSO_page.Children.Add(betaTrue);

            nyTrueLine.Stroke = Brushes.White;
            nyTrueLine.StrokeThickness = 3;
            this.VSO_page.Children.Add(nyTrueLine);


            nyMax.Stroke = Brushes.Red;
            nyMax.StrokeThickness = 3;
            nyMax.Fill = Brushes.Red;
            this.VSO_page.Children.Add(nyMax);

            nyMin.Stroke = Brushes.Red;
            nyMin.StrokeThickness = 3;
            nyMin.Fill = Brushes.Red;
            this.VSO_page.Children.Add(nyMin);


            vasTrue.Stroke = Brushes.White;
            vasTrue.StrokeThickness = 3;
            vasTrue.Fill = Brushes.White;
            this.VSO_page.Children.Add(vasTrue);


            vasNumUI = new Label();
            vasNumUI.Foreground = Brushes.White;
            vasNumUI.FontWeight = System.Windows.FontWeights.Bold;
            vasNumUI.HorizontalContentAlignment = HorizontalAlignment.Center;
            vasNumUI.VerticalContentAlignment = VerticalAlignment.Center;
            vasNumUI.FontSize = 24;
            Canvas.SetLeft(vasNumUI, vasOriginX);
            Canvas.SetTop(vasNumUI, vasOriginY - 30);
            this.VSO_page.Children.Add(vasNumUI);

            iasTrueMaxPointer.Stroke = Brushes.Yellow;
            iasTrueMaxPointer.StrokeThickness = 3;
            this.VSO_page.Children.Add(iasTrueMaxPointer);

            iasTrueMinPointer.Stroke = Brushes.Yellow;
            iasTrueMinPointer.StrokeThickness = 3;
            this.VSO_page.Children.Add(iasTrueMinPointer);

            iasRotationalCountUI.BorderBrush = Brushes.Green;
            iasRotationalCountUI.Background = Brushes.Transparent;
            iasRotationalCountUI.Foreground = Brushes.White;
            iasRotationalCountUI.FontWeight = System.Windows.FontWeights.Bold;
            iasRotationalCountUI.IsReadOnly = true;
            iasRotationalCountUI.FontSize = 24;
            iasRotationalCountUI.Height = 40;
            iasRotationalCountUI.Width = 40;
            iasRotationalCountUI.HorizontalContentAlignment = HorizontalAlignment.Center;
            iasRotationalCountUI.VerticalContentAlignment = VerticalAlignment.Center;
            iasRotationalCountUI.Visibility = Visibility.Collapsed;
            this.VSO_page.Children.Add(iasRotationalCountUI);


            iasTrueValUI_in_Knots.BorderBrush = Brushes.Transparent;
            iasTrueValUI_in_Knots.Foreground = Brushes.Yellow;
            iasTrueValUI_in_Knots.FontWeight = System.Windows.FontWeights.Bold;
            iasTrueValUI_in_Knots.FontSize = 24;
            iasTrueValUI_in_Knots.Height = 40;
            iasTrueValUI_in_Knots.Width = 120;
            iasTrueValUI_in_Knots.Background = Brushes.Transparent;
            iasTrueValUI_in_Knots.HorizontalContentAlignment = HorizontalAlignment.Center;
            iasTrueValUI_in_Knots.IsReadOnly = true;
            iasTrueValUI_in_Knots.VerticalContentAlignment = VerticalAlignment.Center;
            this.VSO_page.Children.Add(iasTrueValUI_in_Knots);
            Canvas.SetLeft(iasTrueValUI_in_Knots, iasScaleX - (iasScaleRadius - 70) * Math.Cos((-90) * Math.PI / 180) - (iasTrueValUI_in_Knots.Width / 2));
            Canvas.SetTop(iasTrueValUI_in_Knots, iasScaleY - (iasScaleRadius - 70) * Math.Sin((-90) * Math.PI / 180) - (iasTrueValUI_in_Knots.Height / 2));

            iasTrueValUI.BorderBrush = Brushes.Transparent;
            iasTrueValUI.Foreground = Brushes.Green;
            iasTrueValUI.FontWeight = System.Windows.FontWeights.Medium;
            iasTrueValUI.FontSize = 30;
            iasTrueValUI.Height = 80;
            iasTrueValUI.Width = 120;
            iasTrueValUI.Background = Brushes.Transparent;
            iasTrueValUI.HorizontalContentAlignment = HorizontalAlignment.Center;
            iasTrueValUI.IsReadOnly = true;
            iasTrueValUI.VerticalContentAlignment = VerticalAlignment.Center;
            this.VSO_page.Children.Add(iasTrueValUI);
            Canvas.SetLeft(iasTrueValUI, iasTrueValUIScaleX);
            Canvas.SetTop(iasTrueValUI, iasTrueValUIScaleY);


            iasTrueUI.Stroke = Brushes.White;
            iasTrueUI.StrokeThickness = 2;
            iasTrueUI.Visibility = Visibility.Collapsed;
            iasTrueUI.Fill = Brushes.White;
            this.VSO_page.Children.Add(iasTrueUI);

            asTrue1UI.Stroke = Brushes.White;
            asTrue1UI.StrokeThickness = 2;
            asTrue1UI.Fill = Brushes.White;
            this.VSO_page.Children.Add(asTrue1UI);


            asTrue2UI.Stroke = Brushes.White;
            asTrue2UI.StrokeThickness = 2;
            asTrue2UI.Fill = Brushes.White;
            this.VSO_page.Children.Add(asTrue2UI);

            asTrueMinPointer.Stroke = Brushes.Yellow;
            asTrueMinPointer.StrokeThickness = 3;
            this.VSO_page.Children.Add(asTrueMinPointer);

            radioAltLine.Stroke = Brushes.Orange;
            radioAltLine.StrokeThickness = 3;
            radioAltLine.StrokeStartLineCap = PenLineCap.Round;
            radioAltLine.StrokeEndLineCap = PenLineCap.Round;
            this.VSO_page.Children.Add(radioAltLine);


            asRotationalCountUI.BorderBrush = Brushes.Green;
            asRotationalCountUI.Background = Brushes.Transparent;
            asRotationalCountUI.Foreground = Brushes.White;
            asRotationalCountUI.FontWeight = System.Windows.FontWeights.Bold;
            asRotationalCountUI.IsReadOnly = true;
            asRotationalCountUI.FontSize = 24;
            asRotationalCountUI.Height = 40;
            asRotationalCountUI.Width = 40;
            asRotationalCountUI.HorizontalContentAlignment = HorizontalAlignment.Center;
            asRotationalCountUI.VerticalContentAlignment = VerticalAlignment.Center;
            asRotationalCountUI.Visibility = Visibility.Collapsed;
            this.VSO_page.Children.Add(asRotationalCountUI);


            asRadioAltitudeUI.BorderBrush = Brushes.Transparent;
            asRadioAltitudeUI.Background = Brushes.Black;
            asRadioAltitudeUI.Foreground = Brushes.Yellow;
            asRadioAltitudeUI.FontWeight = System.Windows.FontWeights.Bold;
            asRadioAltitudeUI.IsReadOnly = true;
            asRadioAltitudeUI.FontSize = 26;
            asRadioAltitudeUI.Height = 30;
            asRadioAltitudeUI.Width = 100;
            asRadioAltitudeUI.HorizontalContentAlignment = HorizontalAlignment.Center;
            asRadioAltitudeUI.VerticalContentAlignment = VerticalAlignment.Center;
            Canvas.SetLeft(asRadioAltitudeUI, radioAltScaleX);
            Canvas.SetTop(asRadioAltitudeUI, radioAltScaleY);
            this.VSO_page.Children.Add(asRadioAltitudeUI);

            asTrue2UIText.BorderBrush = Brushes.Transparent;
            asTrue2UIText.Background = Brushes.Black;
            asTrue2UIText.Foreground = Brushes.Green;
            asTrue2UIText.FontWeight = System.Windows.FontWeights.Bold;
            asTrue2UIText.IsReadOnly = true;
            asTrue2UIText.FontSize = 24;
            asTrue2UIText.Height = 30;
            asTrue2UIText.Width = 120;
            asTrue2UIText.HorizontalContentAlignment = HorizontalAlignment.Center;
            asTrue2UIText.VerticalContentAlignment = VerticalAlignment.Center;
            Canvas.SetLeft(asTrue2UIText, asTrue2UIScaleX);
            Canvas.SetTop(asTrue2UIText, asTrue2UIScaleY);
            this.VSO_page.Children.Add(asTrue2UIText);

            hazAltUI.BorderBrush = Brushes.Transparent;
            hazAltUI.Background = Brushes.Orange;
            hazAltUI.Foreground = Brushes.Black;
            hazAltUI.FontWeight = System.Windows.FontWeights.Bold;
            hazAltUI.IsReadOnly = true;
            hazAltUI.FontSize = 24;
            hazAltUI.Height = 30;
            hazAltUI.Width = 80;
            hazAltUI.HorizontalContentAlignment = HorizontalAlignment.Center;
            hazAltUI.VerticalContentAlignment = VerticalAlignment.Center;
            Canvas.SetLeft(hazAltUI, hazAltUIScaleX);
            Canvas.SetTop(hazAltUI, hazAltUIScaleY);
            this.VSO_page.Children.Add(hazAltUI);

            machNumUI.BorderBrush = Brushes.Transparent;
            machNumUI.Foreground = Brushes.Green;
            machNumUI.FontWeight = System.Windows.FontWeights.Medium;
            machNumUI.FontSize = 28;
            machNumUI.Height = 60;
            machNumUI.Width = 160;
            machNumUI.Background = Brushes.Transparent;
            machNumUI.HorizontalContentAlignment = HorizontalAlignment.Center;
            machNumUI.IsReadOnly = true;
            machNumUI.VerticalContentAlignment = VerticalAlignment.Center;
            this.VSO_page.Children.Add(machNumUI);
            Canvas.SetLeft(machNumUI, machScaleX);
            Canvas.SetTop(machNumUI, machScaleY);

            offset = 20;
            for (double points = 1; points >= -1; points -= 1)
            {
                line = new Line();
                line.Stroke = Brushes.Green;
                line.StrokeThickness = 3;
                line.StrokeStartLineCap = PenLineCap.Flat;
                line.StrokeEndLineCap = PenLineCap.Flat;
                if (points == 1 || points == -1)
                {
                    line.X1 = betaScaleX - (betaScaleLength * points);
                    line.Y1 = betaScaleY;
                    line.X2 = betaScaleX - (betaScaleLength * points);
                    line.Y2 = betaScaleY - offset;
                }
                this.VSO_page.Children.Add(line);
            }

            pitchWindow.Stroke = Brushes.Red;
            pitchWindow.StrokeThickness = 3;
            this.VSO_page.Children.Add(pitchWindow);

        }

        private void AoaTrueValue_Update(double aoa_theta)
        {
            //if (double.TryParse(aoaTrueValue.Text, out double aoa_theta))
            {
                if (aoa_theta < aoaTrueMin)
                {
                    aoa_theta = aoaTrueMin;
                }
                if (aoa_theta >= 35)
                {
                    aoaNum.Content = Math.Round(aoa_theta);
                    aoaNum.Foreground = Brushes.White;
                }
                else
                {
                    aoaNum.Content = "30";
                    aoaNum.Foreground = Brushes.Green;
                }
                if (aoa_theta > aoaTrueMax)
                {
                    aoa_theta = aoaTrueMax;
                }


                double aircraft_length = 50;
                double aircraft_width = 4;
                double p1, p2;
                double offSet = 5;
                aoaTrue.Points.Clear();
                p1 = originX - (alphaScaleRadius - offSet) * Math.Cos((aoa_theta) * Math.PI / 180);
                p2 = originY - (alphaScaleRadius - offSet) * Math.Sin((aoa_theta) * Math.PI / 180);
                aoaTrue.Points.Add(new Point(p1, p2));
                p1 = originX - (alphaScaleRadius - offSet - aircraft_length) * Math.Cos((aoa_theta) * Math.PI / 180);
                p2 = originY - (alphaScaleRadius - offSet - aircraft_length) * Math.Sin((aoa_theta) * Math.PI / 180);
                aoaTrue.Points.Add(new Point(p1, p2));
                p1 = originX - (alphaScaleRadius - offSet - aircraft_length) * Math.Cos((aoa_theta + aircraft_width) * Math.PI / 180);
                p2 = originY - (alphaScaleRadius - offSet - aircraft_length) * Math.Sin((aoa_theta + aircraft_width) * Math.PI / 180);
                aoaTrue.Points.Add(new Point(p1, p2));
                p1 = originX - (alphaScaleRadius - offSet - (aircraft_length * 0.9)) * Math.Cos((aoa_theta + (aircraft_width * 0.5)) * Math.PI / 180);
                p2 = originY - (alphaScaleRadius - offSet - (aircraft_length * 0.9)) * Math.Sin((aoa_theta + (aircraft_width * 0.5)) * Math.PI / 180);
                aoaTrue.Points.Add(new Point(p1, p2));
                p1 = originX - (alphaScaleRadius - offSet - (aircraft_length * 0.4)) * Math.Cos((aoa_theta + (aircraft_width * 0.4)) * Math.PI / 180);
                p2 = originY - (alphaScaleRadius - offSet - (aircraft_length * 0.4)) * Math.Sin((aoa_theta + (aircraft_width * 0.4)) * Math.PI / 180);
                aoaTrue.Points.Add(new Point(p1, p2));

            }
        }

        private void AoaMaxValue_Update(double aoaMaxCurVal)
        {
            int dTheta = 1;
            double p3, p4;
            //if (double.TryParse(aoaMaxValue.Text, out double aoaMaxCurVal))
            {
                if (aoaMaxCurVal > aoaTrueMax)
                {
                    aoaMaxCurVal = aoaTrueMax;
                }
                if (aoaMaxCurVal < aoaTrueMin)
                {
                    aoaMaxCurVal = aoaTrueMin;
                }
                aoaMax.Points.Clear();
                for (double angle = aoaTrueMax; angle >= aoaMaxCurVal; angle -= dTheta)
                {
                    p3 = originX - alphaScaleRadius * Math.Cos((angle) * Math.PI / 180);
                    p4 = originY - alphaScaleRadius * Math.Sin((angle) * Math.PI / 180);
                    aoaMax.Points.Add(new Point(p3, p4));
                }

            }
        }

        private void AoaMinValue_Update(double aoaMinCurVal)
        {
            int dTheta = 1;
            double p5, p6;
            // if (double.TryParse(aoaMinValue.Text, out double aoaMinCurVal))
            {
                if (aoaMinCurVal > aoaTrueMax)
                {
                    aoaMinCurVal = aoaTrueMax;
                }
                if (aoaMinCurVal < aoaTrueMin)
                {
                    aoaMinCurVal = aoaTrueMin;
                }
                aoaMin.Points.Clear();
                for (double angle = aoaTrueMin; angle <= aoaMinCurVal; angle += dTheta)
                {
                    p5 = originX - alphaScaleRadius * Math.Cos((angle) * Math.PI / 180);
                    p6 = originY - alphaScaleRadius * Math.Sin((angle) * Math.PI / 180);
                    aoaMin.Points.Add(new Point(p5, p6));
                }
            }
        }

        private void NyTrueValue_Update(double nyCurVal)
        {
            int offset = 2;
            int radius = 15;
            double nyTheta = 30;
            //if (double.TryParse(nyValue.Text, out double nyCurVal))
            {
                if (nyCurVal > nyTrueMax)
                {
                    nyCurVal = nyTrueMax;
                }
                if (nyCurVal < nyTrueMin)
                {
                    nyCurVal = nyTrueMin;
                }
                double px, py1, py2;
                nyTrue.Points.Clear();
                px = nyScaleX - offset;
                py1 = nyScaleY - (nyScaleSegLength * (nyCurVal - 1));
                nyTrue.Points.Add(new Point(px, py1));
                nyTrueLine.X1 = nyScaleX;
                nyTrueLine.Y1 = nyScaleY;
                nyTrueLine.X2 = nyScaleX;
                nyTrueLine.Y2 = py1;
                px = (nyScaleX - offset) - (radius * Math.Cos((nyTheta) * Math.PI / 180));
                py2 = (py1) - (radius * Math.Sin((nyTheta) * Math.PI / 180));
                nyTrue.Points.Add(new Point(px, py2));

                px = (nyScaleX - offset) - (radius * Math.Cos((-nyTheta) * Math.PI / 180));
                py2 = (py1) - (radius * Math.Sin((-nyTheta) * Math.PI / 180));
                nyTrue.Points.Add(new Point(px, py2));

            }
        }

        private void NyMinValue_Update(double nyMinCurVal)
        {
            //if (double.TryParse(nymin.Text, out double nyMinCurVal))
            {
                if (nyMinCurVal > nyTrueMax)
                {
                    nyMinCurVal = nyTrueMax;
                }
                if (nyMinCurVal < nyTrueMin)
                {
                    nyMinCurVal = nyTrueMin;
                }
                nyMin.Points.Clear();
                double p7, p8;
                p7 = nyScaleX;
                p8 = nyScaleY + (nyScaleSegLength * nyScaleBottomSegCount);
                nyMin.Points.Add(new Point(p7, p8));
                p7 = nyScaleX;
                p8 = nyScaleY - (nyScaleSegLength * (nyMinCurVal - 1));
                nyMin.Points.Add(new Point(p7, p8));

            }
        }

        private void NyMaxValue_Update(double nyMaxCurVal)
        {
            //if (double.TryParse(nymax.Text, out double nyMaxCurVal))
            {
                if (nyMaxCurVal > nyTrueMax)
                {
                    nyMaxCurVal = nyTrueMax;
                }
                if (nyMaxCurVal < nyTrueMin)
                {
                    nyMaxCurVal = nyTrueMin;
                }
                nyMax.Points.Clear();
                double p7, p8;
                //for (double points = nyScaleBottomSegCount; points <= nyMinCurVal; points++)
                {
                    p7 = nyScaleX;
                    p8 = nyScaleY - (nyScaleSegLength * nyScaleTopSegCount);
                    nyMax.Points.Add(new Point(p7, p8));
                    p7 = nyScaleX;
                    p8 = nyScaleY - (nyScaleSegLength * (nyMaxCurVal - 1));
                    nyMax.Points.Add(new Point(p7, p8));
                }
            }
        }

        private void VASTrue_Update(double vasCurVal)
        {

            //if (double.TryParse(vasVal.Text, out double vasCurVal))
            {
                vasNumUI.Content = Math.Round(vasCurVal, 2);

                if (vasCurVal < vasTrueMinUI)
                {
                    vasCurVal = vasLowerTrueLimit;
                }
                if (vasCurVal > vasTrueMaxUI)
                {
                    vasCurVal = vasUpperTrueLimit;
                }

                double vasPointer_length = 50;
                double vasPointer_width = 1;
                double p1, p2;
                double offSet = 20;
                vasTrue.Points.Clear();
                p1 = vasOriginX - (vasScaleRadius - offSet - (vasPointer_length * 0.0)) * Math.Cos(((vasCurVal + (vasPointer_width * 0.0)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                p2 = vasOriginY - (vasScaleRadius - offSet - (vasPointer_length * 0.0)) * Math.Sin(((vasCurVal + (vasPointer_width * 0.0)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                vasTrue.Points.Add(new Point(p1, p2));
                p1 = vasOriginX - (vasScaleRadius - offSet - (vasPointer_length * 0.3)) * Math.Cos(((vasCurVal + (vasPointer_width * 1.0)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                p2 = vasOriginY - (vasScaleRadius - offSet - (vasPointer_length * 0.3)) * Math.Sin(((vasCurVal + (vasPointer_width * 1.0)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                vasTrue.Points.Add(new Point(p1, p2));
                p1 = vasOriginX - (vasScaleRadius - offSet - (vasPointer_length * 0.3)) * Math.Cos(((vasCurVal + (vasPointer_width * 0.2)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                p2 = vasOriginY - (vasScaleRadius - offSet - (vasPointer_length * 0.3)) * Math.Sin(((vasCurVal + (vasPointer_width * 0.2)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                vasTrue.Points.Add(new Point(p1, p2));
                p1 = vasOriginX - (vasScaleRadius - offSet - (vasPointer_length * 1.0)) * Math.Cos(((vasCurVal + (vasPointer_width * 0.2)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                p2 = vasOriginY - (vasScaleRadius - offSet - (vasPointer_length * 1.0)) * Math.Sin(((vasCurVal + (vasPointer_width * 0.2)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                vasTrue.Points.Add(new Point(p1, p2));
                p1 = vasOriginX - (vasScaleRadius - offSet - (vasPointer_length * 1.0)) * Math.Cos(((vasCurVal + (vasPointer_width * -0.2)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                p2 = vasOriginY - (vasScaleRadius - offSet - (vasPointer_length * 1.0)) * Math.Sin(((vasCurVal + (vasPointer_width * -0.2)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                vasTrue.Points.Add(new Point(p1, p2));
                p1 = vasOriginX - (vasScaleRadius - offSet - (vasPointer_length * 0.3)) * Math.Cos(((vasCurVal + (vasPointer_width * -0.2)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                p2 = vasOriginY - (vasScaleRadius - offSet - (vasPointer_length * 0.3)) * Math.Sin(((vasCurVal + (vasPointer_width * -0.2)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                vasTrue.Points.Add(new Point(p1, p2));
                p1 = vasOriginX - (vasScaleRadius - offSet - (vasPointer_length * 0.3)) * Math.Cos(((vasCurVal + (vasPointer_width * -1.0)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                p2 = vasOriginY - (vasScaleRadius - offSet - (vasPointer_length * 0.3)) * Math.Sin(((vasCurVal + (vasPointer_width * -1.0)) * vasTrueMax / vasTrueMaxUI) * Math.PI / 180);
                vasTrue.Points.Add(new Point(p1, p2));


            }
        }

        private void IasTrue_Update(double iasTrueCurVal)
        {
            //if (double.TryParse(iasTrueVal.Text, out double iasTrueCurVal))
            {
                double iasPointer_length = 40;
                double iasPointer_width = 1;
                double p1, p2;
                double offSet = 20;
                iasTrueValUI.Text = iasTrueCurVal.ToString();
                iasTrueUI.Points.Clear();
                iasRotationalCount = (int)(iasTrueCurVal / iasT10Val);
                double tempIasTrueCurVal = (iasTrueCurVal % iasT10Val);
                if (tempIasTrueCurVal >= iasT0Val && tempIasTrueCurVal < iasT2Val)
                {
                    iasTthetaCurr = (((tempIasTrueCurVal - iasT0Val) * (iasAngle2 - iasAngle0)) / (iasT2Val - iasT0Val)) + iasAngle0;
                }
                else if (tempIasTrueCurVal >= iasT2Val && tempIasTrueCurVal < iasT4Val)
                {
                    iasTthetaCurr = (((tempIasTrueCurVal - iasT2Val) * (iasAngle4 - iasAngle2)) / (iasT4Val - iasT2Val)) + iasAngle2;
                }
                else if (tempIasTrueCurVal >= iasT4Val && tempIasTrueCurVal < iasT10Val)
                {
                    iasTthetaCurr = (((tempIasTrueCurVal - iasT4Val) * (iasAngle10 - iasAngle4)) / (iasT10Val - iasT4Val)) + iasAngle4;
                }
                p1 = iasScaleX;
                p2 = iasScaleY;
                iasTrueUI.Points.Add(new Point(p1, p2));
                p1 = iasScaleX - (iasScaleRadius - offSet - (iasPointer_length * -0.2)) * Math.Cos((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                p2 = iasScaleY - (iasScaleRadius - offSet - (iasPointer_length * -0.2)) * Math.Sin((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                iasTrueUI.Points.Add(new Point(p1, p2));

                if (iasTrueCurVal >= 5)
                {
                    iasTrueUI.Visibility = Visibility.Visible;
                    iasTruePointerVisible = true;
                }
                if (iasTruePointerVisible)
                {
                    iasTrueUI.Visibility = Visibility.Visible;
                }
                iasRotationalCountUI.Text = iasRotationalCount.ToString();
                Canvas.SetLeft(iasRotationalCountUI, iasScaleX - (iasScaleRadius - 70) * Math.Cos((360) * Math.PI / 180) - (iasRotationalCountUI.Width / 2));
                Canvas.SetTop(iasRotationalCountUI, iasScaleY - (iasScaleRadius - 70) * Math.Sin((360) * Math.PI / 180) - (iasRotationalCountUI.Height / 2));
                if (iasRotationalCount > 0)
                {
                    iasRotationalCountUI.Visibility = Visibility.Visible;
                    ktValueVisible = true;
                }
                else
                {
                    iasRotationalCountUI.Visibility = Visibility.Collapsed;
                }
                double kmToKNots = Math.Round((iasTrueCurVal * iastrueKnotsConst));
                iasTrueValUI_in_Knots.Text = kmToKNots.ToString() + "" + "kt";
                if (iasTrueCurVal >= 180)
                {
                    iasTrueValUI_in_Knots.Visibility = Visibility.Visible;
                    ktValueVisible = true;
                }
                else
                {
                    iasTrueValUI_in_Knots.Visibility = Visibility.Collapsed;
                }
                if (ktValueVisible)
                {
                    iasTrueValUI_in_Knots.Visibility = Visibility.Visible;
                }
                Canvas.SetLeft(iasTrueValUI_in_Knots, iasScaleX - (iasScaleRadius - 70) * Math.Cos((-90) * Math.PI / 180) - (iasTrueValUI_in_Knots.Width / 2));
                Canvas.SetTop(iasTrueValUI_in_Knots, iasScaleY - (iasScaleRadius - 70) * Math.Sin((-90) * Math.PI / 180) - (iasTrueValUI_in_Knots.Height / 2));
                //--------------- Dynamic ---------------
            }
        }

        private void IasTrueMaxUI_Update(double iasMaxCurVal)
        {
            //if (double.TryParse(iasTrueMaxUI.Text, out double iasMaxCurVal))
            {
                double tempIasTrueMaxCurVal = (iasMaxCurVal % iasT10Val);
                if (tempIasTrueMaxCurVal >= iasT0Val && tempIasTrueMaxCurVal < iasT2Val)
                {
                    iasTthetaCurr = (((tempIasTrueMaxCurVal - iasT0Val) * (iasAngle2 - iasAngle0)) / (iasT2Val - iasT0Val)) + iasAngle0;
                }
                else if (tempIasTrueMaxCurVal >= iasT2Val && tempIasTrueMaxCurVal < iasT4Val)
                {
                    iasTthetaCurr = (((tempIasTrueMaxCurVal - iasT2Val) * (iasAngle4 - iasAngle2)) / (iasT4Val - iasT2Val)) + iasAngle2;
                }
                else if (tempIasTrueMaxCurVal >= iasT4Val && tempIasTrueMaxCurVal < iasT10Val)
                {
                    iasTthetaCurr = (((tempIasTrueMaxCurVal - iasT4Val) * (iasAngle10 - iasAngle4)) / (iasT10Val - iasT4Val)) + iasAngle4;
                }

                double iasPointer_length = 50;
                double iasPointer_width = 1;
                double p1, p2;
                iasTrueMaxPointer.Points.Clear();
                p1 = iasScaleX - (iasScaleRadius - iasMaxValInnerRadius - (iasPointer_length * 0.3)) * Math.Cos((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                p2 = iasScaleY - (iasScaleRadius - iasMaxValInnerRadius - (iasPointer_length * 0.3)) * Math.Sin((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                iasTrueMaxPointer.Points.Add(new Point(p1, p2));
                p1 = iasScaleX - (iasScaleRadius + iasMaxValOuterRadius - (iasPointer_length * -0.1)) * Math.Cos((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                p2 = iasScaleY - (iasScaleRadius + iasMaxValOuterRadius - (iasPointer_length * -0.1)) * Math.Sin((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                iasTrueMaxPointer.Points.Add(new Point(p1, p2));
                p1 = iasScaleX - (iasScaleRadius + iasMaxValOuterRadius - (iasPointer_length * -0.1)) * Math.Cos((((iasTthetaCurr + 90) + (iasPointer_width * -5.0))) * Math.PI / 180);
                p2 = iasScaleY - (iasScaleRadius + iasMaxValOuterRadius - (iasPointer_length * -0.1)) * Math.Sin((((iasTthetaCurr + 90) + (iasPointer_width * -5.0))) * Math.PI / 180);
                iasTrueMaxPointer.Points.Add(new Point(p1, p2));

            }
        }

        private void IasTrueMinUI_Update(double iasMinCurVal)
        {
            //if (double.TryParse(iasTrueMinUI.Text, out double iasMinCurVal))
            {
                double tempIasTrueMinCurVal = (iasMinCurVal % iasT10Val);
                if (tempIasTrueMinCurVal >= iasT0Val && tempIasTrueMinCurVal < iasT2Val)
                {
                    iasTthetaCurr = (((tempIasTrueMinCurVal - iasT0Val) * (iasAngle2 - iasAngle0)) / (iasT2Val - iasT0Val)) + iasAngle0;
                }
                else if (tempIasTrueMinCurVal >= iasT2Val && tempIasTrueMinCurVal < iasT4Val)
                {
                    iasTthetaCurr = (((tempIasTrueMinCurVal - iasT2Val) * (iasAngle4 - iasAngle2)) / (iasT4Val - iasT2Val)) + iasAngle2;
                }
                else if (tempIasTrueMinCurVal >= iasT4Val && tempIasTrueMinCurVal < iasT10Val)
                {
                    iasTthetaCurr = (((tempIasTrueMinCurVal - iasT4Val) * (iasAngle10 - iasAngle4)) / (iasT10Val - iasT4Val)) + iasAngle4;
                }
                double iasPointer_length = 50;
                double iasPointer_width = 1;
                double p1, p2;
                iasTrueMinPointer.Points.Clear();
                p1 = iasScaleX - (iasScaleRadius - iasMaxValInnerRadius - (iasPointer_length * 0.3)) * Math.Cos((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                p2 = iasScaleY - (iasScaleRadius - iasMaxValInnerRadius - (iasPointer_length * 0.3)) * Math.Sin((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                iasTrueMinPointer.Points.Add(new Point(p1, p2));
                p1 = iasScaleX - (iasScaleRadius + iasMaxValOuterRadius - (iasPointer_length * -0.1)) * Math.Cos((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                p2 = iasScaleY - (iasScaleRadius + iasMaxValOuterRadius - (iasPointer_length * -0.1)) * Math.Sin((((iasTthetaCurr + 90) + (iasPointer_width * 0))) * Math.PI / 180);
                iasTrueMinPointer.Points.Add(new Point(p1, p2));
                p1 = iasScaleX - (iasScaleRadius + iasMaxValOuterRadius - (iasPointer_length * -0.1)) * Math.Cos((((iasTthetaCurr + 90) + (iasPointer_width * 5.0))) * Math.PI / 180);
                p2 = iasScaleY - (iasScaleRadius + iasMaxValOuterRadius - (iasPointer_length * -0.1)) * Math.Sin((((iasTthetaCurr + 90) + (iasPointer_width * 5.0))) * Math.PI / 180);
                iasTrueMinPointer.Points.Add(new Point(p1, p2));

            }
        }

        private void IasTrueMaxWarningSig_Update(double iasMaxWarningSigCurVal)
        {
            //if (double.TryParse(iasTrueMaxWarningSig.Text, out double iasMaxWarningSigCurVal))
            {
                if (iasMaxWarningSigCurVal == 1)
                {
                    iasTrueMaxPointer.Stroke = Brushes.Red;
                }
                else
                {
                    iasTrueMaxPointer.Stroke = Brushes.Yellow;
                }
            }
        }

        private void IasTrueMinWarningSig_Update(double iasMinWarningSigCurVal)
        {
            // if (double.TryParse(iasTrueMinWarningSig.Text, out double iasMinWarningSigCurVal))
            {
                if (iasMinWarningSigCurVal == 1)
                {
                    iasTrueMinPointer.Stroke = Brushes.Red;
                }
                else
                {
                    iasTrueMinPointer.Stroke = Brushes.Yellow;
                }
            }
        }

        double tempasTrue1CurVal = 0;
        double tempasTrue2CurVal = 0;
        double asPointer_length = 100;
        double asPointer_width = 5;
        double p1, p2, p3, p4;
        double offSet = 20;
        private void AltScaleTrue_Update(double altScaleCurVal)
        {

            //if (double.TryParse(asTrue1.Text, out double as1CurVal))
            {

                asRotationalCountP1 = (int)(altScaleCurVal / asT10Val);
                tempasTrue1CurVal = (altScaleCurVal % asT100Val);
                tempasTrue2CurVal = (altScaleCurVal % asT10Val);
                asTrue2UIText.Text = Math.Round(altScaleCurVal).ToString();
                if (tempasTrue1CurVal >= asT0Val && tempasTrue1CurVal < asT100Val)
                {
                    asTthetaCurrP1 = (((tempasTrue1CurVal - asT0Val) * (asAngle10 - asAngle0)) / (asT100Val - asT0Val)) + asAngle0;
                }
                if (tempasTrue2CurVal >= asT0Val && tempasTrue2CurVal < asT10Val)
                {

                    asTthetaCurrP2 = (((tempasTrue2CurVal - asT0Val) * (asAngle10 - asAngle0)) / (asT10Val - asT0Val)) + asAngle0;
                }
                asPointer_length = 100;
                asPointer_width = 5;
                offSet = 20;

                asTrue1UI.Points.Clear();

                // if (tempasTrue1CurVal >= 1000)
                {
                    p1 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 0.15)) * Math.Cos((((asTthetaCurrP1 + 90) + (asPointer_width * 0.0))) * Math.PI / 180);
                    p2 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 0.15)) * Math.Sin((((asTthetaCurrP1 + 90) + (asPointer_width * 0.0))) * Math.PI / 180);
                    asTrue1UI.Points.Add(new Point(p1, p2));
                    p1 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 0.3)) * Math.Cos((((asTthetaCurrP1 + 90) + (asPointer_width * 1.0))) * Math.PI / 180);
                    p2 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 0.3)) * Math.Sin((((asTthetaCurrP1 + 90) + (asPointer_width * 1.0))) * Math.PI / 180);
                    asTrue1UI.Points.Add(new Point(p1, p2));
                    p1 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 0.3)) * Math.Cos((((asTthetaCurrP1 + 90) + (asPointer_width * 0.2))) * Math.PI / 180);
                    p2 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 0.3)) * Math.Sin((((asTthetaCurrP1 + 90) + (asPointer_width * 0.2))) * Math.PI / 180);
                    asTrue1UI.Points.Add(new Point(p1, p2));
                    p1 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 1.0)) * Math.Cos((((asTthetaCurrP1 + 90) + (asPointer_width * 0.2))) * Math.PI / 180);
                    p2 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 1.0)) * Math.Sin((((asTthetaCurrP1 + 90) + (asPointer_width * 0.2))) * Math.PI / 180);
                    asTrue1UI.Points.Add(new Point(p1, p2));
                    p1 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 1.0)) * Math.Cos((((asTthetaCurrP1 + 90) + (asPointer_width * -0.2))) * Math.PI / 180);
                    p2 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 1.0)) * Math.Sin((((asTthetaCurrP1 + 90) + (asPointer_width * -0.2))) * Math.PI / 180);
                    asTrue1UI.Points.Add(new Point(p1, p2));
                    p1 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 0.3)) * Math.Cos((((asTthetaCurrP1 + 90) + (asPointer_width * -0.2))) * Math.PI / 180);
                    p2 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 0.3)) * Math.Sin((((asTthetaCurrP1 + 90) + (asPointer_width * -0.2))) * Math.PI / 180);
                    asTrue1UI.Points.Add(new Point(p1, p2));
                    p1 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 0.3)) * Math.Cos((((asTthetaCurrP1 + 90) + (asPointer_width * -1.0))) * Math.PI / 180);
                    p2 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 0.3)) * Math.Sin((((asTthetaCurrP1 + 90) + (asPointer_width * -1.0))) * Math.PI / 180);
                    asTrue1UI.Points.Add(new Point(p1, p2));
                }

                asRotationalCountUI.Text = asRotationalCountP1.ToString();
                Canvas.SetLeft(asRotationalCountUI, asScaleX - (asScaleRadius - 70) * Math.Cos((360) * Math.PI / 180) - (asRotationalCountUI.Width / 2));
                Canvas.SetTop(asRotationalCountUI, asScaleY - (asScaleRadius - 70) * Math.Sin((360) * Math.PI / 180) - (asRotationalCountUI.Height / 2));

                if (asRotationalCountP1 >= 10 && ((asRotationalCountP1 % 10) == 0))
                {
                    asRotationalCountUI.Visibility = Visibility.Visible;
                }
                else
                {
                    asRotationalCountUI.Visibility = Visibility.Collapsed;
                }
                //if (tempasTrue2CurVal <= 1000)
                asTrue2UI.Points.Clear();
                {
                    p3 = asScaleX - (asScaleRadius - offSet - (asPointer_length * -0.15)) * Math.Cos((((asTthetaCurrP2 + 90) + (asPointer_width * 0.0))) * Math.PI / 180);
                    p4 = asScaleY - (asScaleRadius - offSet - (asPointer_length * -0.15)) * Math.Sin((((asTthetaCurrP2 + 90) + (asPointer_width * 0.0))) * Math.PI / 180);
                    asTrue2UI.Points.Add(new Point(p3, p4));
                    p3 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 0.015)) * Math.Cos((((asTthetaCurrP2 + 90) + (asPointer_width * 1.0))) * Math.PI / 180);
                    p4 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 0.015)) * Math.Sin((((asTthetaCurrP2 + 90) + (asPointer_width * 1.0))) * Math.PI / 180);
                    asTrue2UI.Points.Add(new Point(p3, p4));
                    p3 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 0.015)) * Math.Cos((((asTthetaCurrP2 + 90) + (asPointer_width * 0.2))) * Math.PI / 180);
                    p4 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 0.015)) * Math.Sin((((asTthetaCurrP2 + 90) + (asPointer_width * 0.2))) * Math.PI / 180);
                    asTrue2UI.Points.Add(new Point(p3, p4));
                    p3 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 1.0)) * Math.Cos((((asTthetaCurrP2 + 90) + (asPointer_width * 0.2))) * Math.PI / 180);
                    p4 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 1.0)) * Math.Sin((((asTthetaCurrP2 + 90) + (asPointer_width * 0.2))) * Math.PI / 180);
                    asTrue2UI.Points.Add(new Point(p3, p4));
                    p3 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 1.0)) * Math.Cos((((asTthetaCurrP2 + 90) + (asPointer_width * -0.2))) * Math.PI / 180);
                    p4 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 1.0)) * Math.Sin((((asTthetaCurrP2 + 90) + (asPointer_width * -0.2))) * Math.PI / 180);
                    asTrue2UI.Points.Add(new Point(p3, p4));
                    p3 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 0.015)) * Math.Cos((((asTthetaCurrP2 + 90) + (asPointer_width * -0.2))) * Math.PI / 180);
                    p4 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 0.015)) * Math.Sin((((asTthetaCurrP2 + 90) + (asPointer_width * -0.2))) * Math.PI / 180);
                    asTrue2UI.Points.Add(new Point(p3, p4));
                    p3 = asScaleX - (asScaleRadius - offSet - (asPointer_length * 0.015)) * Math.Cos((((asTthetaCurrP2 + 90) + (asPointer_width * -1.0))) * Math.PI / 180);
                    p4 = asScaleY - (asScaleRadius - offSet - (asPointer_length * 0.015)) * Math.Sin((((asTthetaCurrP2 + 90) + (asPointer_width * -1.0))) * Math.PI / 180);
                    asTrue2UI.Points.Add(new Point(p3, p4));
                }
            }
        }

        private void RadioAlt_Update(double radioAltCurVal)
        {
            int dTheta = 1;
            double p1, p2;
            // if (double.TryParse(radioAlt.Text, out double radioAltCurVal))
            {
                asRadioAltitudeUI.Text = radioAltCurVal.ToString() + "" + "R";
                //if (radioAltCurVal > asT10Val)
                //{
                //    radioAltCurVal = asT10Val;
                //}
                double tempradioAltCurVal = (radioAltCurVal % asT10Val);
                if (tempradioAltCurVal >= asT0Val && tempradioAltCurVal < asT10Val)
                {
                    asTthetaCurr = (((tempradioAltCurVal - asT0Val) * (asAngle10 - asAngle0)) / (asT10Val - asT0Val)) + asAngle0;
                }
                radioAltLine.Points.Clear();
                double distance = 10;
                double offset = -3;
                for (double angle = asAngle0; angle <= asTthetaCurr; angle += dTheta)
                {
                    p1 = asScaleX - (asScaleOuterRadius) * Math.Cos((angle + 90) * Math.PI / 180);
                    p2 = asScaleY - (asScaleOuterRadius) * Math.Sin((angle + 90) * Math.PI / 180);
                    radioAltLine.Points.Add(new Point(p1, p2));
                }
                for (double radius = 0; radius <= distance; radius += dTheta)
                {
                    p1 = asScaleX - (asScaleOuterRadius + offset + radius) * Math.Cos((asTthetaCurr + 90) * Math.PI / 180);
                    p2 = asScaleY - (asScaleOuterRadius + offset + radius) * Math.Sin((asTthetaCurr + 90) * Math.PI / 180);
                    radioAltLine.Points.Add(new Point(p1, p2));
                }
                for (double radius = 0; radius >= -distance; radius -= dTheta)
                {
                    p1 = asScaleX - (asScaleOuterRadius + offset + radius) * Math.Cos((asTthetaCurr + 90) * Math.PI / 180);
                    p2 = asScaleY - (asScaleOuterRadius + offset + radius) * Math.Sin((asTthetaCurr + 90) * Math.PI / 180);
                    radioAltLine.Points.Add(new Point(p1, p2));
                }
            }
        }

        private void MachNum_Update(double mach_Num)
        {
            //if (double.TryParse(machNum.Text, out double mach_num))
            {
                double tempMachNum = Math.Round((mach_Num), 2);
                machNumUI.Text = tempMachNum.ToString() + "" + "M";
            }
        }

        private void BetaTrue_Update(double betaTrueCur)
        {
            int offset = 7;
            int radius = 12;
            double dTheta = 1;
            double px, py;
            betaTrue.Points.Clear();
            if (betaTrueCur > betaTrueMax)
            {
                betaTrueCur = betaTrueMax;
            }
            if (betaTrueCur < betaTrueMin)
            {
                betaTrueCur = betaTrueMin;
            }
            double betaTrueUIMaxVal = -betaScaleTotalLength;
            double betaTrueUIMinVal = betaScaleTotalLength;
            betaTrueUIVal = betaTrueUIMinVal + ((betaTrueUIMaxVal - betaTrueUIMinVal) * (betaTrueCur - betaTrueMin)) / (betaTrueMax - betaTrueMin);
            for (double angle = 0; angle < 360; angle += dTheta)
            {
                if (angle > 90 && angle <= 270)
                {
                    px = (betaScaleX - betaTrueUIVal + offset) - (radius) * Math.Cos(angle * Math.PI / 180);
                }
                else
                {
                    px = (betaScaleX - betaTrueUIVal - offset) - (radius) * Math.Cos(angle * Math.PI / 180);
                }
                py = (betaScaleY - radius) - (radius) * Math.Sin(angle * Math.PI / 180);

                betaTrue.Points.Add(new Point(px, py));
            }
        }
        private void HazTrueAlt_Update(double hazTrueAltCurVal)
        {
            //if (double.TryParse(hazTrueAlt.Text, out double hazTrueAltCurVal))
            {
                double haxVal = Math.Round(hazTrueAltCurVal);
                hazAltUI.Text = haxVal.ToString();
                double tempasTrueMinCurVal = (hazTrueAltCurVal % asT10Val);
                if (tempasTrueMinCurVal >= asT0Val && tempasTrueMinCurVal < asT10Val)
                {
                    asTthetaCurr = (((tempasTrueMinCurVal - asT0Val) * (asAngle10 - asAngle0)) / (asT10Val - asT0Val)) + asAngle0;
                }
                double haTruePointer_length = 50;
                double haTruePointer_width = 1;
                double p1, p2;
                asTrueMinPointer.Points.Clear();
                p1 = asScaleX - (asScaleRadius - asMinValInnerRadius - (haTruePointer_length * 0.3)) * Math.Cos((((asTthetaCurr + 90) + (haTruePointer_width * 0))) * Math.PI / 180);
                p2 = asScaleY - (asScaleRadius - asMinValInnerRadius - (haTruePointer_length * 0.3)) * Math.Sin((((asTthetaCurr + 90) + (haTruePointer_width * 0))) * Math.PI / 180);
                asTrueMinPointer.Points.Add(new Point(p1, p2));
                p1 = asScaleX - (asScaleRadius + asMinValOuterRadius - (haTruePointer_length * -0.1)) * Math.Cos((((asTthetaCurr + 90) + (haTruePointer_width * 0))) * Math.PI / 180);
                p2 = asScaleY - (asScaleRadius + asMinValOuterRadius - (haTruePointer_length * -0.1)) * Math.Sin((((asTthetaCurr + 90) + (haTruePointer_width * 0))) * Math.PI / 180);
                asTrueMinPointer.Points.Add(new Point(p1, p2));
                p1 = asScaleX - (asScaleRadius + asMinValOuterRadius - (haTruePointer_length * -0.1)) * Math.Cos((((asTthetaCurr + 90) + (haTruePointer_width * 5.0))) * Math.PI / 180);
                p2 = asScaleY - (asScaleRadius + asMinValOuterRadius - (haTruePointer_length * -0.1)) * Math.Sin((((asTthetaCurr + 90) + (haTruePointer_width * 5.0))) * Math.PI / 180);
                asTrueMinPointer.Points.Add(new Point(p1, p2));

            }
        }
        private void PitchScaleY_Update(double pitchScaleCurY)
        {
            Line line = new Line();
            double pa, pb;
            //if (double.TryParse(pitchScaleY_UI.Text, out double pitchScaleCurY))
            {


                if (pitchScaleCurY > PitchMaxUI)
                {
                    pitchScaleCurY = PitchMaxUI;
                }
                if (pitchScaleCurY < PitchMinUI)
                {
                    pitchScaleCurY = PitchMinUI;
                }
                PitchTrueUIVal = PitchMinUI + ((PitchMaxUI - PitchMinUI) * (pitchScaleCurY - PitchMin)) / (PitchMax - PitchMin);

                Polygon upper = new Polygon();
                upper.StrokeThickness = 5;
                upper.Stroke = Brushes.White;
                upper.Fill = Brushes.SkyBlue;
                upper.Points.Add(new Point(-5, 0));
                upper.Points.Add(new Point(302, 0));
                upper.Points.Add(new Point(302, PitchTrueUIVal));
                upper.Points.Add(new Point(-5, PitchTrueUIVal));
                this.Pitch.Children.Add(upper);

                Polygon lower = new Polygon();
                lower.StrokeThickness = 5;
                lower.Stroke = Brushes.White;
                lower.Fill = Brushes.Maroon;
                lower.Points.Add(new Point(-5, PitchTrueUIVal));
                lower.Points.Add(new Point(302, PitchTrueUIVal));
                lower.Points.Add(new Point(302, 1000));
                lower.Points.Add(new Point(-5, 1000));
                this.Pitch.Children.Add(lower);

                for (int i = -9; i <= 9; i += 1)
                {
                    Polyline curLine = new Polyline();
                    curLine.Points.Clear();
                    curLine.StrokeThickness = 5;
                    curLine.Stroke = Brushes.White;
                    double px, py;
                    int j = 0;
                    if (i > 0)
                        j = 1;
                    else if (i < 0)
                        j = -1;
                    px = PitchScaleX - PitchSegWidth / 2;
                    py = PitchTrueUIVal - ((PitchSegDistance * i) - (PitchSegHeight * j));
                    curLine.Points.Add(new Point(px, py));
                    px = PitchScaleX - PitchSegWidth / 2;
                    py = PitchTrueUIVal - (PitchSegDistance * i);
                    curLine.Points.Add(new Point(px, py));
                    px = PitchScaleX + PitchSegWidth / 2;
                    py = PitchTrueUIVal - (PitchSegDistance * i);
                    curLine.Points.Add(new Point(px, py));
                    px = PitchScaleX + PitchSegWidth / 2;
                    py = PitchTrueUIVal - ((PitchSegDistance * i) - (PitchSegHeight * j));
                    curLine.Points.Add(new Point(px, py));
                    this.Pitch.Children.Add(curLine);

                    if (i < 0)
                    {
                        pitchNum = new Label();
                        if (i == -9)
                        {
                            pitchNum.Content = ("+").ToString();
                        }
                        else
                        {
                            pitchNum.Content = (-i + "0").ToString();
                        }
                        pitchNum.Foreground = Brushes.White;
                        pitchNum.FontSize = 24;
                        pitchNum.HorizontalContentAlignment = HorizontalAlignment.Center;
                        pitchNum.VerticalContentAlignment = VerticalAlignment.Center;
                        pitchNum.FontWeight = System.Windows.FontWeights.Bold;
                        pitchNum.Height = 50;
                        pitchNum.Width = 70;
                        Canvas.SetLeft(pitchNum, px - 150);
                        Canvas.SetTop(pitchNum, py);
                        this.Pitch.Children.Add(pitchNum);

                    }
                    else if (i > 0)
                    {
                        pitchNum = new Label();
                        if (i == 9)
                        {
                            pitchNum.Content = ("+").ToString();
                        }
                        else
                        {
                            pitchNum.Content = (i + "0").ToString();
                        }
                        pitchNum.Foreground = Brushes.Black;
                        pitchNum.FontSize = 24;
                        pitchNum.HorizontalContentAlignment = HorizontalAlignment.Center;
                        pitchNum.VerticalContentAlignment = VerticalAlignment.Center;
                        pitchNum.FontWeight = System.Windows.FontWeights.Bold;
                        pitchNum.Height = 50;
                        pitchNum.Width = 70;
                        Canvas.SetLeft(pitchNum, px - 150);
                        Canvas.SetTop(pitchNum, py);
                        this.Pitch.Children.Add(pitchNum);
                    }
                }

                double aircraftScaleLeftSeg = aircraftscaleLength;
                double aircraftScaleRightSeg = aircraftscaleLength;
                aircraftLeftScaleX = PitchScaleX - aircraftScaleLeftSeg;
                aircraftRightScaleX = PitchScaleX + aircraftScaleRightSeg;
                line = new Line();
                line.X1 = aircraftLeftScaleX;
                line.Y1 = aircraftScaleY;
                line.X2 = aircraftRightScaleX;
                line.Y2 = aircraftScaleY;
                line.Stroke = Brushes.Black;
                line.StrokeThickness = 10;
                line.StrokeStartLineCap = PenLineCap.Flat;
                line.StrokeEndLineCap = PenLineCap.Flat;
                this.Pitch.Children.Add(line);
            }

            double dTheta = 1;
            for (double angle = 0; angle < 56; angle += dTheta)
            {
                //pitchUpperCircle = new Line();
                //pitchUpperCircle.Stroke = Brushes.Red;
                //pitchUpperCircle.StrokeThickness = 3;
                //pitchUpperCircle.StrokeStartLineCap = PenLineCap.Round;
                //pitchUpperCircle.StrokeEndLineCap = PenLineCap.Round;
                //pitchUpperCircle.X1 = PitchScaleX - (pitchCircleRadius) * Math.Cos((angle + 90) * Math.PI / 180);
                //pitchUpperCircle.Y1 = aircraftScaleY - (pitchCircleRadius) * Math.Sin((angle + 90) * Math.PI / 180);

                //pitchUpperCircle.X2 = PitchScaleX - (pitchCircleRadius) * Math.Cos(((angle + 90) - dTheta) * Math.PI / 180);
                //pitchUpperCircle.Y2 = aircraftScaleY - (pitchCircleRadius) * Math.Sin(((angle + 90) - dTheta) * Math.PI / 180);
                //this.Pitch.Children.Add(pitchUpperCircle);
                pitchWindow = new Polygon();
                pa = (PitchScaleX) - (pitchCircleRadius) * Math.Cos((angle + 90) * Math.PI / 180);
                pb = (aircraftScaleY) - (pitchCircleRadius) * Math.Sin((angle + 90) * Math.PI / 180);
                pitchWindow.Points.Add(new Point(pa, pb));
                //pa = (PitchScaleX) - (pitchCircleRadius) * Math.Cos(((angle + 90) - dTheta) * Math.PI / 180);
                //pb = (aircraftScaleY) - (pitchCircleRadius) * Math.Cos(((angle + 90) - dTheta) * Math.PI / 180);
                //pitchWindow.Points.Add(new Point(pa, pb));

                //this.Pitch.Children.Add(pitchWindow);
            }
            this.Pitch.Children.Add(pitchWindow);
            //for (double angle = 306; angle < 360; angle += dTheta)
            //{
            //    pitchUpperCircle = new Line();
            //    pitchUpperCircle.Stroke = Brushes.Red;
            //    pitchUpperCircle.StrokeThickness = 3;
            //    pitchUpperCircle.StrokeStartLineCap = PenLineCap.Round;
            //    pitchUpperCircle.StrokeEndLineCap = PenLineCap.Round;
            //    pitchUpperCircle.X1 = PitchScaleX - (pitchCircleRadius) * Math.Cos((angle + 90) * Math.PI / 180);
            //    pitchUpperCircle.Y1 = aircraftScaleY - (pitchCircleRadius) * Math.Sin((angle + 90) * Math.PI / 180);

            //    pitchUpperCircle.X2 = PitchScaleX - (pitchCircleRadius) * Math.Cos(((angle + 90) - dTheta) * Math.PI / 180);
            //    pitchUpperCircle.Y2 = aircraftScaleY - (pitchCircleRadius) * Math.Sin(((angle + 90) - dTheta) * Math.PI / 180);
            //    this.Pitch.Children.Add(pitchUpperCircle);
            //}

            //for (double angle = 125; angle < 239; angle += dTheta)
            //{
            //    pitchLowerCircle = new Line();
            //    pitchLowerCircle.Stroke = Brushes.Red;
            //    pitchLowerCircle.StrokeThickness = 3;
            //    pitchLowerCircle.StrokeStartLineCap = PenLineCap.Round;
            //    pitchLowerCircle.StrokeEndLineCap = PenLineCap.Round;
            //    pitchLowerCircle.X1 = PitchScaleX - (pitchCircleRadius) * Math.Cos((angle + 90) * Math.PI / 180);
            //    pitchLowerCircle.Y1 = aircraftScaleY - (pitchCircleRadius) * Math.Sin((angle + 90) * Math.PI / 180);

            //    pitchLowerCircle.X2 = PitchScaleX - (pitchCircleRadius) * Math.Cos(((angle + 90) - dTheta) * Math.PI / 180);
            //    pitchLowerCircle.Y2 = aircraftScaleY - (pitchCircleRadius) * Math.Sin(((angle + 90) - dTheta) * Math.PI / 180);
            //    this.Pitch.Children.Add(pitchLowerCircle);
            //}

            //line = new Line();
            //line.X1 = 25;
            //line.Y1 = 65;
            //line.X2 = 25;
            //line.Y2 = 228;
            //line.Stroke = Brushes.Red;
            //line.StrokeThickness = 3;
            //line.StrokeStartLineCap = PenLineCap.Flat;
            //line.StrokeEndLineCap = PenLineCap.Flat;
            //this.Pitch.Children.Add(line);

            //line = new Line();
            //line.X1 = 272;
            //line.Y1 = 65;
            //line.X2 = 272;
            //line.Y2 = 228;
            //line.Stroke = Brushes.Red;
            //line.StrokeThickness = 3;
            //line.StrokeStartLineCap = PenLineCap.Flat;
            //line.StrokeEndLineCap = PenLineCap.Flat;
            //this.Pitch.Children.Add(line);



        }

        //private void HazAltLow_Click(object sender, RoutedEventArgs e)
        //{
        //    //if (double.TryParse(hazTrueAlt.Text, out double hazLowAltCurVal))
        //    {
        //        if (hazAltVal > 200)
        //        {
        //            hazAltVal -= 5;
        //            hazAltUI.Text = hazAltVal.ToString();
        //        }
        //        else if (hazAltVal < 200)
        //        {
        //            hazAltVal -= 2;
        //            hazAltUI.Text = hazAltVal.ToString();
        //        }
        //        else if (hazAltVal == 200)
        //        {
        //            hazAltVal -= 2;
        //            hazAltUI.Text = hazAltVal.ToString();
        //        }
        //    }
        //}

        //private void HazAltHigh_Click(object sender, RoutedEventArgs e)
        //{
        //    //if (double.TryParse(hazTrueAlt.Text, out double hazHighAltCurVal))
        //    {
        //        if (hazAltVal < 200)
        //        {
        //            hazAltVal += 2;
        //            hazAltUI.Text = hazAltVal.ToString();
        //        }
        //        else if (hazAltVal > 200)
        //        {
        //            hazAltVal += 5;
        //            hazAltUI.Text = hazAltVal.ToString();
        //        }
        //        else if (hazAltVal == 200)
        //        {
        //            hazAltVal += 5;
        //            hazAltUI.Text = hazAltVal.ToString();
        //        }
        //    }
        //}

        public List<Replay_Row> combineDataFor_DataGrid()
        {
            var list = new List<Replay_Row>();
            foreach (var valT1 in recData_T1)
            {
                list.Add(new Replay_Row
                (
                    "T1",
                    valT1.SessionID_T1,
                    valT1.Time_T1,
                    Math.Round(valT1.Vertical_AirSpeed, 2).ToString(),
                    Math.Round(valT1.Haz_Altitude, 2).ToString(),
                    Math.Round(valT1.Radio_Altitude, 2).ToString()
                ));
            }
            foreach (var valT2 in recData_T2)
            {
                list.Add(new Replay_Row
                (
                     "T2",
                     valT2.SessionID_T2,
                     valT2.Time_T2,
                     Math.Round(valT2.Ny_True, 2).ToString(),
                     Math.Round(valT2.Ny_Max, 2).ToString(),
                     Math.Round(valT2.Ny_Min, 2).ToString(),
                     Math.Round(valT2.AOA_True, 2).ToString(),
                     Math.Round(valT2.AOA_Max, 2).ToString(),
                     Math.Round(valT2.AOA_Min, 2).ToString(),
                     Math.Round(valT2.IAS_True, 2).ToString(),
                     Math.Round(valT2.IAS_Max, 2).ToString(),
                     Math.Round(valT2.IAS_Min, 2).ToString(),
                     valT2.IAS_Max_WS.ToString(),
                     valT2.IAS_Min_WS.ToString(),
                     Math.Round(valT2.AltScale, 2).ToString(),
                     Math.Round(valT2.Mach_Num, 2).ToString(),
                     Math.Round(valT2.Beta_True, 2).ToString(),
                     Math.Round(valT2.Pitch, 2).ToString()
                ));
            }
            return list.OrderBy(x => x.SessionID).ThenBy(x => x.Time).ToList();
        }

        public void Initialize_SID()
        {
            var global = GetMax_Min();
            Cur_SessionID = global.Min_SessionID;
            MaxSID = global.Max_SessionID;
            MinSID = global.Min_SessionID;
            MinTick = global.Min_TimeStamp;
            MaxTick = global.Max_TimeStamp;
            Reset = true;
            //slider.Minimum = MinTick;
            //slider.Maximum = MaxTick;
        }

        private void Start_Btn_Click(object sender, RoutedEventArgs e)
        {
            start_Btn.Background = Brushes.Green;
            pause_Btn.Background = Brushes.SkyBlue;
            next_Btn.Background = Brushes.SkyBlue;
            previous_Btn.Background = Brushes.SkyBlue;

            start_Btn.Visibility = Visibility.Collapsed;
            pause_Btn.Visibility = Visibility.Visible;
            next_Btn.Visibility = Visibility.Collapsed;
            previous_Btn.Visibility = Visibility.Collapsed;

            // recDataGrid.ItemsSource = T1_T2DataCombined;
            //timer = new DispatcherTimer();
            //timer.Interval = TimeSpan.FromMilliseconds(threadSpeed);
            //timer.Tick += (S, ev) => Run(1);

            if (!timer.IsEnabled)
            {
                timer.Start();
            }

        }
        private void Pause_Btn_Click(object sender, RoutedEventArgs e)
        {
            start_Btn.Background = Brushes.SkyBlue;
            pause_Btn.Background = Brushes.Red;
            next_Btn.Background = Brushes.SkyBlue;
            previous_Btn.Background = Brushes.SkyBlue;

            start_Btn.Visibility = Visibility.Visible;
            next_Btn.Visibility = Visibility.Visible;
            previous_Btn.Visibility = Visibility.Visible;
            pause_Btn.Visibility = Visibility.Collapsed;

            timer?.Stop();
        }

        private void Next_Btn_Click(object sender, RoutedEventArgs e)
        {
            start_Btn.Background = Brushes.SkyBlue;
            pause_Btn.Background = Brushes.Red;
            previous_Btn.Background = Brushes.SkyBlue;
            next_Btn.Background = Brushes.Yellow;
            timer?.Stop();

            //if (!nextClickedFirst)
            //{
            //    Run(1);
            //    nextClickedFirst = true;
            //}
            //if (Cur_Tick <= MinTick)
            //{
            //    Cur_Tick = MinTick;
            //}
            //if (Cur_Tick <= MaxTick && Cur_Tick >= MinTick)
            {
                while (true)
                {
                    bool dataFound = Run(1);

                    if (dataFound)
                    {

                        break;
                    }
                    if (Cur_SessionID > MaxSID)
                    {

                        break;
                    }
                }
            }

        }
        private void Previous_Btn_Click(object sender, RoutedEventArgs e)
        {
            if (!previousClickedFirst)
            {
                Cur_Tick -= 2;
                previousClickedFirst = true;
            }
            start_Btn.Background = Brushes.SkyBlue;
            pause_Btn.Background = Brushes.Red;
            next_Btn.Background = Brushes.SkyBlue;
            previous_Btn.Background = Brushes.Yellow;
            if (Cur_Tick <= MaxTick && Cur_Tick >= MinTick)
            {
                while (true)
                {

                    bool dataFound = Run(-1);

                    if (dataFound)
                    {

                        break;
                    }
                    if (Cur_SessionID < MinSID)
                    {

                        break;
                    }
                }
            }

        }
        public bool Run(int direction)
        {
            if (Reset)
            {
                Reset = false;
                var ticks = GetTicksFor_CurrSessionID(Cur_SessionID);
                // Cur_Tick = ticks.minTick;

                MinTick = ticks.minTick;
                MaxTick = ticks.maxTick;

                slider.Minimum = MinTick;
                slider.Maximum = MaxTick;
                // minTimeDisplay.Text = MinTick.ToString();
                // maxTimeDisplay.Text = MaxTick.ToString();
                if (sliderClickedFirst)
                {
                    Cur_Tick = slider.Value;
                }
                else
                {
                    Cur_Tick = (direction == 1) ? MinTick : MaxTick;
                }
            }
            bool dataFound = false;


            Cur_Tick += (direction * tickStepsize);
            if (direction == 1 && Cur_Tick > MaxTick)
            {
                Cur_SessionID++;
                Reset = true;
            }
            else if (direction == -1 && Cur_Tick < MinTick)
            {
                Cur_SessionID--;
                Reset = true;
            }
            //var nearestTick = T1_T2DataCombined.Where(x => x.SessionID == Cur_SessionID).OrderBy(x => Math.Abs(x.Time - Cur_Tick)).Select(x => x.Time).FirstOrDefault();
            //Cur_Tick = nearestTick;
            var row = T1_T2DataCombined.Where(x => x.SessionID == Cur_SessionID && x.Time == Cur_Tick);

            //if(row!=null)
            //{
            //    dataFound = true;
            //    UpdateUI(row);
            //    recDataGrid.SelectedItem = row;
            //    recDataGrid.ScrollIntoView(row);
            //    slider.Value = Cur_Tick;
            //}
            if (row != null)
            {
                Setter setter = new Setter();
                foreach (var selectedRow in row)
                {
                    dataFound = true;
                    UpdateUI(selectedRow);

                    recDataGrid.SelectedItem = (selectedRow);
                    recDataGrid.ScrollIntoView(selectedRow);

                }
            }
            sessionID_Display.Text = Cur_SessionID.ToString();
            tick_Display.Text = Cur_Tick.ToString();


            return dataFound;
        }

        public void UpdateUI(Replay_Row row)
        {
            if (row.Type == "T1")
            {
                UpdateUI_T1(row);

            }
            if (row.Type == "T2")
            {
                UpdateUI_T2(row);

            }
        }

        public void UpdateUI_T1(Replay_Row row)
        {
            if (recData_T1Dict.ContainsKey(Cur_SessionID))
            {
                var data = recData_T1Dict[Cur_SessionID].FirstOrDefault(x => x.Time_T1 == Cur_Tick);

                if (data != null)
                {
                    VASTrue_Update(Convert.ToDouble(data.Vertical_AirSpeed));
                    HazTrueAlt_Update(Convert.ToDouble(data.Haz_Altitude));
                    RadioAlt_Update(Convert.ToDouble(data.Radio_Altitude));

                    hazAltVal = data.Haz_Altitude;
                    // Console.WriteLine($"[Type_1]SID:{Cur_SessionID}, Tick: {Cur_Tick}---> UI Updated");

                }
            }
        }

        public void UpdateUI_T2(Replay_Row row)
        {
            if (recData_T2Dict.ContainsKey(Cur_SessionID))
            {
                var data = recData_T2Dict[Cur_SessionID].FirstOrDefault(x => x.Time_T2 == Cur_Tick);

                if (data != null)
                {
                    AoaTrueValue_Update(Convert.ToDouble(data.AOA_True));
                    AoaMinValue_Update(Convert.ToDouble(data.AOA_Min));
                    AoaMaxValue_Update(Convert.ToDouble(data.AOA_Max));
                    NyTrueValue_Update(Convert.ToDouble(data.Ny_True));
                    NyMinValue_Update(Convert.ToDouble(data.Ny_Min));
                    NyMaxValue_Update(Convert.ToDouble(data.Ny_Max));
                    IasTrue_Update(Convert.ToDouble(data.IAS_True));
                    IasTrueMinUI_Update(Convert.ToDouble(data.IAS_Min));
                    IasTrueMaxUI_Update(Convert.ToDouble(data.IAS_Max));
                    IasTrueMinWarningSig_Update(Convert.ToDouble(data.IAS_Min_WS));
                    IasTrueMaxWarningSig_Update(Convert.ToDouble(data.IAS_Max_WS));
                    AltScaleTrue_Update(Convert.ToDouble(data.AltScale));
                    MachNum_Update(Convert.ToDouble(data.Mach_Num));
                    BetaTrue_Update(Convert.ToDouble(data.Beta_True));
                    PitchScaleY_Update(Convert.ToDouble(data.Pitch));
                    //Console.WriteLine($"[Type_2]SID:{Cur_SessionID}, Tick: {Cur_Tick}---> UI Updated");
                }
            }
        }

        public (long minTick, long maxTick) GetTicksFor_CurrSessionID(int sessionID)
        {
            List<long> ticks = new List<long>();
            if (recData_T1Dict.ContainsKey(sessionID))
            {
                ticks.AddRange(recData_T1Dict[sessionID].Select(x => x.Time_T1));
            }
            if (recData_T2Dict.ContainsKey(sessionID))
            {
                ticks.AddRange(recData_T2Dict[sessionID].Select(x => x.Time_T2));
            }
            if (ticks.Count == 0)
            {
                return (0, 0);
            }
            return (ticks.Min(), ticks.Max());
        }

        public Min_Max_Data GetMax_Min()
        {
            var allSessionIDs = recData_T1Dict.Keys.Concat(recData_T2Dict.Keys);
            int minSid = allSessionIDs.Min();
            int maxSid = allSessionIDs.Max();

            var allTimeStamps = recData_T1Dict.Values.SelectMany(x => x.Select(y => y.Time_T1)).Concat(recData_T2Dict.Values.SelectMany(x => x.Select(y => y.Time_T2)));
            long minTimeStamp = allTimeStamps.Min();
            long maxTimeStamp = allTimeStamps.Max();

            return new Min_Max_Data
            {
                Min_SessionID = minSid,
                Max_SessionID = maxSid,
                Min_TimeStamp = minTimeStamp,
                Max_TimeStamp = maxTimeStamp
            };

        }

        private void Tick_Display_TextChanged(object sender, TextChangedEventArgs e)
        {
            tick_Display.Text = Cur_Tick.ToString();
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!sliderClickedFirst)
            {
                slider.Minimum = MinTick;
                slider.Maximum = MaxTick;
                Cur_Tick = slider.Value;
                sliderClickedFirst = true;
            }
            Cur_Tick = (long)slider.Value;
            var nearestTick = T1_T2DataCombined.Where(x => x.SessionID == Cur_SessionID).OrderBy(x => Math.Abs(x.Time - Cur_Tick)).Select(x => x.Time).FirstOrDefault();
            Cur_Tick = nearestTick;
            slider.Value = nearestTick;

            var row = T1_T2DataCombined.Where(x => x.SessionID == Cur_SessionID && x.Time == Cur_Tick);
            if (row != null)
            {
                foreach (var selectedRow in row)
                {
                    UpdateUI(selectedRow);
                    recDataGrid.SelectedItem = (selectedRow);
                    recDataGrid.ScrollIntoView(selectedRow);
                }

            }
            sessionID_Display.Text = Cur_SessionID.ToString();
            tick_Display.Text = Cur_Tick.ToString();
        }

        private void RecDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            selectedIndex = recDataGrid.SelectedIndex;
            // var rows= T1_T2DataCombined[selectedIndex];
            if (recDataGrid.SelectedItem is Replay_Row selectedRow)
            {
                Cur_Tick = selectedRow.Time;
                Cur_SessionID = selectedRow.SessionID;
                slider.Value = Cur_Tick;
                var row = T1_T2DataCombined.Where(x => x.SessionID == Cur_SessionID && x.Time == Cur_Tick);
                if (row != null)
                {
                    foreach (var selrow in row)
                    {
                        UpdateUI(selrow);
                        recDataGrid.SelectedItem = (selrow);
                        recDataGrid.ScrollIntoView(selrow);
                    }
                }
                sessionID_Display.Text = Cur_SessionID.ToString();
                tick_Display.Text = Cur_Tick.ToString();

            }
        }

        private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            var columnName = e.PropertyName;
            var stack = new StackPanel { Orientation = Orientation.Horizontal };
            var text = new TextBlock { Text = columnName, Margin = new Thickness(0, 0, 5, 0) };
            var button = new Button
            {
                Content = "",
                Tag = columnName,
                Width = 10,
                Height = 10,
                Padding = new Thickness(0)
            };
            button.Click += FilterButton_Click;
            stack.Children.Add(text);
            stack.Children.Add(button);
            e.Column.Header = stack;
        }

        private string currentFilterColumn = "";
        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            var column = sender as Button;
            currentFilterColumn = column.Tag.ToString();
            FilterTitle.Text = $"Filter{currentFilterColumn}";
            var itemInfo = typeof(Replay_Row).GetProperty(currentFilterColumn);
            var items = T1_T2DataCombined.Select(r => itemInfo.GetValue(r, null)?.ToString() ?? string.Empty).Distinct().ToList();
            FilterListBox.Items.Clear();
            if (!checkedBoxValues.TryGetValue(currentFilterColumn, out List<string> oldCheckedBoxValues))
            {
                oldCheckedBoxValues = new List<string>(items);
                checkedBoxValues[currentFilterColumn] = oldCheckedBoxValues;
            }

            bool allSelected = items.All(val => oldCheckedBoxValues.Contains(val));
            var selectAllCb = new CheckBox
            {
                Content = "Select All",
                IsChecked = allSelected
            };
            selectAllCb.Checked += (s, ev) =>
            {
                foreach (var cb in FilterListBox.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = true;
                }
            };
            selectAllCb.Unchecked += (s, ev) =>
            {
                foreach (var cb in FilterListBox.Items.OfType<CheckBox>().Where(c => c.Content.ToString() != "Select All"))
                {
                    cb.IsChecked = false;
                }
            };
            FilterListBox.Items.Add(selectAllCb);
            foreach (var val in items)
            {
                bool isChecked = oldCheckedBoxValues.Contains(val);
                FilterListBox.Items.Add(new CheckBox { Content = val, IsChecked = isChecked });
            }
            FilterPopUp.IsOpen = true;
        }

        private void ApplyFilterClick(object sender, RoutedEventArgs e)
        {
            T1_T2FilterDataList.Clear();
            var selectedColumnValues = FilterListBox.Items.OfType<CheckBox>().Where(cb => cb.IsChecked == true).Select(cb => cb.Content.ToString()).ToList();
            foreach (var item in T1_T2DataCombined.Where(r => selectedColumnValues.Contains(r.GetType().GetProperty(currentFilterColumn).GetValue(r).ToString())))
            {
                T1_T2FilterDataList.Add(item);
            }
            recDataGrid.ItemsSource = T1_T2FilterDataList;
            ListCollectionView view = CollectionViewSource.GetDefaultView(recDataGrid.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
            FilterPopUp.IsOpen = false;
        }

        ContextMenu menu = new ContextMenu();
        MenuItem item = new MenuItem();
        private void RecGrid_Loaded(object sender, RoutedEventArgs e)
        {
            menu = new ContextMenu();
            item = new MenuItem();
            foreach (var column in recDataGrid.Columns)
            {
                item = new MenuItem();
                item.Header = column.SortMemberPath;
                item.IsCheckable = true;
                item.IsChecked = (column.Visibility == Visibility.Visible);
                item.Tag = column;
                item.Click += ColumnVisibility_Click;
                menu.Items.Add(item);
            }
            recDataGrid.ContextMenu = menu;
            recDataGrid.ContextMenu.IsOpen = false;
        }

        private void ColumnVisibility_Click(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            DataGridColumn col = item.Tag as DataGridColumn;
            if (item.IsChecked)
            {
                col.Visibility = Visibility.Visible;
                recDataGrid.ContextMenu.IsOpen = true;
            }
            else
            {
                col.Visibility = Visibility.Collapsed;
                recDataGrid.ContextMenu.IsOpen = true;
            }
        }

        private void Tick_StepSize_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (long.TryParse(tick_StepSize.Text, out long currtickStepSize))
            {
                tickStepsize = currtickStepSize;
            }

        }

        private void Speed_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (double.TryParse(speed.Text, out double currSpeed))
            {
                if (currSpeed >= 0)
                {
                    threadSpeed = currSpeed;
                    timer.Interval = TimeSpan.FromMilliseconds(currSpeed);
                }
            }
        }
        public void ConvertList_Dict(List<Replay_Row> T1_T2DataCombined)
        {
            Dictionary<string, string> row = new Dictionary<string, string>();
            foreach (var data in T1_T2DataCombined)
            {
                row = new Dictionary<string, string>();
                row["Time"] = Convert.ToString(data.Time);
                row["AOA_Max"] = data.AOA_Max;
                row["AOA_Min"] = data.AOA_Min;
                row["AOA_True"] = data.AOA_True;
                row["Beta_True"] = data.Beta_True;
                row["IAS_Max"] = data.IAS_Max;
                row["IAS_Max_WS"] = data.IAS_Max_WS;
                row["IAS_Min"] = data.IAS_Min;
                row["IAS_Min_WS"] = data.IAS_Min_WS;
                row["IAS_True"] = data.IAS_True;
                row["Mach_Num"] = data.Mach_Num;
                row["Ny_Max"] = data.Ny_Max;
                row["Ny_Min"] = data.Ny_Min;
                row["Ny_True"] = data.Ny_True;
                row["Pitch"] = data.Pitch;
                row["Radio_Altitude"] = data.Radio_Altitude;
                row["TrueAlt"] = data.TrueAlt;
                row["Vertical_AirSpeed"] = data.Vertical_AirSpeed;
                row["Haz_Altitude"] = data.Haz_Altitude;
                rowData.Add(row);
            }
            rowData = rowData.OrderBy(x => Convert.ToDouble(x["Time"])).ToList();
        }
        private void LoadCombinedInterface_ParameterComboBox()
        {
            comboParametersCombinedInterface.Items.Clear();
            List<string> paramsList = new List<string>();
            paramsList.Add("AOA_Max");
            paramsList.Add("AOA_Min");
            paramsList.Add("AOA_True");
            paramsList.Add("Beta_True");
            paramsList.Add("Haz_Altitude");
            paramsList.Add("IAS_Max");
            paramsList.Add("IAS_Max_WS");
            paramsList.Add("IAS_Min");
            paramsList.Add("IAS_Min_WS");
            paramsList.Add("IAS_True");
            paramsList.Add("Mach_Num");
            paramsList.Add("Ny_Max");
            paramsList.Add("Ny_Min");
            paramsList.Add("Ny_True");
            paramsList.Add("Pitch");
            paramsList.Add("Radio_Altitude");
            paramsList.Add("TrueAlt");
            paramsList.Add("Vertical_AirSpeed");

            foreach (var param in paramsList)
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

        private void NextTransitionCombinedInterface_Click(object sender, RoutedEventArgs e)
        {
            selectedValueInterfaceIndex = recDataGrid.SelectedIndex;
            if (selectedValueInterfaceIndex != -1)
            {
                if (comboParametersCombinedInterface.SelectedItem == null)
                {
                    return;
                }
                string selectedParameterCombinedInterface = comboParametersCombinedInterface.SelectedItem.ToString();

                if (selectedValueInterfaceIndex > -1)
                {
                    selectedTimeInterface = Convert.ToDouble(rowData[selectedValueInterfaceIndex]["Time"]);
                }
                else
                {
                    selectedTimeInterface = 0;
                }

                if (rowData[selectedValueInterfaceIndex].ContainsKey(selectedParameterCombinedInterface))
                {
                    prevTransitionValInterface = rowData[selectedValueInterfaceIndex][selectedParameterCombinedInterface];
                }
                else
                {
                    prevTransitionValInterface = "";
                }

                for (int i = 0; i < rowData.Count; i++)
                {
                    var row = rowData[i];
                    double currTimeCombinedInterface = Convert.ToDouble(row["Time"]);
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

                                recDataGrid.SelectedIndex = i;
                                recDataGrid.ScrollIntoView(recDataGrid.Items[i]);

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
            selectedValueInterfaceIndex = recDataGrid.SelectedIndex;
            if (selectedValueInterfaceIndex != -1)
            {
                if (comboParametersCombinedInterface.SelectedItem == null)
                {
                    return;
                }
                string selectedParameterCombinedInterface = comboParametersCombinedInterface.SelectedItem.ToString();

                if (selectedValueInterfaceIndex > -1)
                {
                    selectedTimeInterface = Convert.ToDouble(rowData[selectedValueInterfaceIndex]["Time"]);
                }
                else
                {
                    selectedTimeInterface = 0;
                }

                if (rowData[selectedValueInterfaceIndex].ContainsKey(selectedParameterCombinedInterface))
                {
                    prevTransitionValInterface = rowData[selectedValueInterfaceIndex][selectedParameterCombinedInterface];
                }
                else
                {
                    prevTransitionValInterface = "";
                }


                for (int i = rowData.Count - 1; i >= 0; i--)
                {
                    var row = rowData[i];
                    double currTimeCombinedInterface = Convert.ToDouble(row["Time"]);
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

                                recDataGrid.SelectedIndex = i;
                                recDataGrid.ScrollIntoView(recDataGrid.Items[i]);

                                break;
                            }
                        }
                    }
                }
                prevTransitionValInterface = currTransitionValInterface;
            }
        }

        private void ComboEventLogCombinedInterface_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboBox_EventLogs.SelectedIndex == -1)
            {
                comboBox_EventLogs.SelectedItem = comboBox_EventLogs.SelectionBoxItem;
            }
            if (comboBox_EventLogs.SelectedItem is EventLogEntry_LSS selectedRow)
            {
                string targetTimeString = selectedRow.TimeLog;
                string nearestTimeString = "";
                double targetTimeDouble = Convert.ToDouble(targetTimeString);
                recDataGrid.SelectedItems.Clear();
                double minTime = Convert.ToDouble(rowData[0]["Time"]);
                double maxTime = Convert.ToDouble(rowData[rowData.Count - 1]["Time"]);


                if (targetTimeDouble <= minTime)
                {
                    nearestTimeString = targetTimeString;

                    //recDataGrid.SelectedItems.Add(rowData[0]);
                    //recDataGrid.ScrollIntoView(recDataGrid.SelectedItems[0]);
                    Replay_Row row = T1_T2DataCombined.FirstOrDefault(x => x.Time == Convert.ToDouble(nearestTimeString));
                    recDataGrid.SelectedItem = row;
                    recDataGrid.ScrollIntoView(recDataGrid.SelectedItem);
                }
                else if ((targetTimeDouble >= maxTime))
                {
                    nearestTimeString = targetTimeString;
                    //recDataGrid.SelectedItems.Add(rowData[rowData.Count - 1]);
                    //recDataGrid.ScrollIntoView(recDataGrid.SelectedItems[0]);
                    Replay_Row row = T1_T2DataCombined.FirstOrDefault(x => x.Time == Convert.ToDouble(nearestTimeString));
                    recDataGrid.SelectedItem = row;
                    recDataGrid.ScrollIntoView(recDataGrid.SelectedItem);
                }
                else
                {
                    foreach (var row in rowData)
                    {
                        double time = Convert.ToDouble(row["Time"]);
                        if (time >= targetTimeDouble)
                        {
                            nearestTimeString = row["Time"];
                            Replay_Row nearestRow = T1_T2DataCombined.FirstOrDefault(x => x.Time == Convert.ToDouble(nearestTimeString));
                            recDataGrid.SelectedItem = nearestRow;
                            //recDataGrid.SelectedItems.Add(row);
                        }
                        if (recDataGrid.SelectedItems.Count > 0)
                        {
                            //recDataGrid.ScrollIntoView(recDataGrid.SelectedItems[0]);
                            recDataGrid.ScrollIntoView(recDataGrid.SelectedItem);
                            break;
                        }
                    }
                }
                nearestTime_EventDropDown = nearestTimeString;
                selectedEvent = selectedRow.EventText;
                // UpdateEventLogList(nearestTimeFromDropDown, selectedEvent);

            }

        }

        int selectedEventLogIndex;
        private void AddEventLog_Click(object sender, RoutedEventArgs e)
        {
            bool isEventTextChanged = false;
            // filteCombinedInterfaceEngValues.ContextMenu.StaysOpen = false;
            if (recDataGrid.SelectedItem == null)
                return;
            var selectedRow = recDataGrid.SelectedItem;
            selectedEventLogIndex = recDataGrid.SelectedIndex;
            Replay_Row row = (Replay_Row)recDataGrid.SelectedItems[0];

            // string time_String = ((Dictionary<string, string>)recDataGrid.SelectedItems[0])["Time"];
            string time_String = Convert.ToString(row.Time);
            // string time= selectedRow
            double time_Double = Convert.ToDouble(time_String);
            //  var eventLog = EventLogs.FirstOrDefault(e => Math.Abs(TimeStringToDouble(e.TimeLog) - TimeStringToDouble(data["Time"])) < 0.001);
            string default_input = "";

            foreach (var logs in EventLogs_LSS)
            {
                if (time_String == logs.TimeLog)
                {
                    //logs[time] = input;
                    default_input = logs.EventText;
                }
            }

            //((Dictionary<string, string>)filteCombinedInterfaceEngValues.SelectedItems[0])["Event_Log"] = EventTextinput;
            EventTextInput = Microsoft.VisualBasic.Interaction.InputBox("Enter Event log", "Add Event", default_input).Trim();
            evenLogList_IntefaceEng.Add(EventTextInput);
            //LoadCombinedInterface_EventLogComboBox();
            //if (string.IsNullOrWhiteSpace(EventTextinput))
            //    return;
            if (EventLogs_LSS.Count > 0)
            {
                foreach (var logs in EventLogs_LSS)
                {
                    if (time_String == logs.TimeLog)
                    {
                        //if(!string.IsNullOrWhiteSpace(EventTextinput))
                        {
                            logs.EventText = EventTextInput;
                        }
                        isEventTextChanged = true;
                    }
                }
            }
            if (!isEventTextChanged)
            {
                EventLogs_LSS.Add(new EventLogEntry_LSS
                (
                     time_String,
                     EventTextInput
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

            eventLogFilePath = getEventLog_FileName(LSS_MainWindow.LSS_fileName);

            Refresh_InterfaceComboBox();
            SaveEventLogs(eventLogFilePath);
        }

        public static void SaveEventLogs(string eventFilePath)
        {
            // rowsCombinedIntrfaceEng = rowsCombinedIntrfaceEng.OrderBy(x => TimeStringToDouble(x["Time"])).ToList();
            var lines = new List<string>();
            lines.Add("Time,Event");
            //foreach (var data in rowsCombinedIntrfaceEng.OrderBy(x => TimeStringToDouble(x["Time"])))
            //{
            //    var eventLog = EventLogs.FirstOrDefault(e => Math.Abs(TimeStringToDouble(e.TimeLog) - TimeStringToDouble(data["Time"])) < 0.001);
            //    string eventText = eventLog != null ? eventLog.EventLog : "";
            //    lines.Add($"{data["Time"]}, {eventText}");

            //}
            foreach (var log in EventLogs_LSS)
            {
                lines.Add($"{log.TimeLog}, {log.EventText}");

            }

            File.WriteAllLines(eventFilePath, lines);
        }

        public static string getEventLog_FileName(string fileName)
        {
            fileName = eventLogFolder + "Event_Log_" + fileName + ".csv";
            return fileName;
        }

        public void LoadEventLogs(string eventFilePath)
        {
            EventLogs_LSS.Clear();

            string path = previousEventsLogFile;
            //eventLogFolder
            if (!File.Exists(eventFilePath))
            {
                Refresh_InterfaceComboBox();
                return;
            }
            var lines = File.ReadAllLines(eventFilePath);
            foreach (var line in lines.Skip(1))
            {
                var parts = line.Split(',');
                string time = parts[0];
                string eventLogText = "";
                for (int i = 1; i < parts.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(parts[i]))
                    {
                        parts[i] = parts[i].Trim();
                        eventLogText += parts[i];
                        if (i < parts.Length - 1)
                        {
                            eventLogText += ", ";
                        }
                        else
                        {
                            if (parts[i].Substring(parts[i].Length - 1, 1) != ".")
                            {
                                eventLogText += ".";
                            }
                        }
                    }
                }
                if (!string.IsNullOrWhiteSpace(eventLogText))
                {
                    EventLogs_LSS.Add(new EventLogEntry_LSS
                        (time,
                        eventLogText));
                }
            }
            Refresh_InterfaceComboBox();
        }

        private void Refresh_InterfaceComboBox()
        {
            comboBox_EventLogs.ItemsSource = null;

            comboBox_EventLogs.ItemsSource = EventLogs_LSS.Where(x => x.EventText != "");
        }

        public class EventLogEntry_LSS
        {
            public string TimeLog { get; set; }
            public string EventText { get; set; }

            public EventLogEntry_LSS(string time, string eventLog)
            {
                this.TimeLog = time;
                this.EventText = eventLog;
            }
        }
    }

    public class VSO_RecordedData
    {
        public int SessionID_T1 { get; set; }
        public int SessionID_T2 { get; set; }
        public long Time_T1 { get; set; }
        public long Time_T2 { get; set; }
        public double Ny_True { get; set; }
        public double Ny_Max { get; set; }
        public double Ny_Min { get; set; }
        public double AOA_True { get; set; }
        public double AOA_Max { get; set; }
        public double AOA_Min { get; set; }
        public double Vertical_AirSpeed { get; set; }
        public double IAS_True { get; set; }
        public double IAS_Max { get; set; }
        public double IAS_Min { get; set; }
        public int IAS_Max_WS { get; set; }
        public int IAS_Min_WS { get; set; }
        public double AltScale { get; set; }
        public double Haz_Altitude { get; set; }
        public double Radio_Altitude { get; set; }
        public double Mach_Num { get; set; }
        public double Beta_True { get; set; }
        public double Pitch { get; set; }

        public VSO_RecordedData(int sessionID_T2, long time_T2, double nyTrue, double nyMax, double nyMin, double AoaTrue, double AoaMax, double AoaMin, double iasTrue, double iasMin, double iasMax, double AltScaleTrue, double machNum, int ias_min_Ws, int ias_max_Ws, double betaTrue, double pitch)
        {
            this.SessionID_T2 = sessionID_T2;
            this.Time_T2 = time_T2;
            this.Ny_True = nyTrue;
            this.Ny_Max = nyMax;
            this.Ny_Min = nyMin;
            this.AOA_True = AoaTrue;
            this.AOA_Min = AoaMin;
            this.AOA_Max = AoaMax;
            this.IAS_True = iasTrue;
            this.IAS_Max = iasMax;
            this.IAS_Min = iasMin;
            this.AltScale = AltScaleTrue;
            this.Mach_Num = machNum;
            this.IAS_Min_WS = ias_min_Ws;
            this.IAS_Max_WS = ias_max_Ws;
            this.Beta_True = betaTrue;
            this.Pitch = pitch;
        }

        public VSO_RecordedData(int sessionID_T1, long time_T1, double Vertical_airSpeed, double HazAlt, double radioAlt)
        {
            this.SessionID_T1 = sessionID_T1;
            this.Time_T1 = time_T1;
            this.Vertical_AirSpeed = Vertical_airSpeed;
            this.Haz_Altitude = HazAlt;
            this.Radio_Altitude = radioAlt;
        }
        public VSO_RecordedData()
        {

        }
    }
    public class Recorded_Type1
    {
        public int SessionID_T1 { get; set; }
        public long Time_T1 { get; set; }
        public double Vertical_AirSpeed { get; set; }
        public double Haz_Altitude { get; set; }
        public double Radio_Altitude { get; set; }
        public Recorded_Type1(long time_T1, double Vertical_airSpeed, double HazAlt, double radioAlt)
        {
            this.Time_T1 = time_T1;
            this.Vertical_AirSpeed = Vertical_airSpeed;
            this.Haz_Altitude = HazAlt;
            this.Radio_Altitude = radioAlt;
        }
    }
    public class Recorded_Type2
    {
        public int SessionID_T2 { get; set; }
        public long Time_T2 { get; set; }
        public double Ny_True { get; set; }
        public double Ny_Max { get; set; }
        public double Ny_Min { get; set; }
        public double AOA_True { get; set; }
        public double AOA_Max { get; set; }
        public double AOA_Min { get; set; }
        public double IAS_True { get; set; }
        public double IAS_Max { get; set; }
        public double IAS_Min { get; set; }
        public int IAS_Max_WS { get; set; }
        public int IAS_Min_WS { get; set; }
        public double AltScale { get; set; }
        public double Mach_Num { get; set; }
        public double Beta_True { get; set; }
        public double Pitch { get; set; }

        public Recorded_Type2(long time_T2, double nyTrue, double nyMax, double nyMin, double AoaTrue, double AoaMax, double AoaMin, double iasTrue, double iasMin, double iasMax, double AltScaleTrue, double machNum, int ias_min_Ws, int ias_max_Ws, double betaTrue, double pitch)
        {
            this.Time_T2 = time_T2;
            this.Ny_True = nyTrue;
            this.Ny_Max = nyMax;
            this.Ny_Min = nyMin;
            this.AOA_True = AoaTrue;
            this.AOA_Min = AoaMin;
            this.AOA_Max = AoaMax;
            this.IAS_True = iasTrue;
            this.IAS_Max = iasMax;
            this.IAS_Min = iasMin;
            this.AltScale = AltScaleTrue;
            this.Mach_Num = machNum;
            this.IAS_Min_WS = ias_min_Ws;
            this.IAS_Max_WS = ias_max_Ws;
            this.Beta_True = betaTrue;
            this.Pitch = pitch;
        }

    }

    public class Min_Max_Data
    {
        public int Min_SessionID;
        public int Max_SessionID;
        public long Min_TimeStamp;
        public long Max_TimeStamp;
    }

    public class Replay_Row
    {
        public string Type;
        public int SessionID { get; set; }
        public long Time { get; set; }
        public string AOA_Min { get; set; }
        public string AOA_True { get; set; }
        public string AOA_Max { get; set; }
        public string Ny_Min { get; set; }
        public string Ny_True { get; set; }
        public string Ny_Max { get; set; }
        public string IAS_Min_WS { get; set; }
        public string IAS_Min { get; set; }
        public string IAS_True { get; set; }
        public string IAS_Max { get; set; }
        public string IAS_Max_WS { get; set; }
        public string Beta_True { get; set; }
        public string Mach_Num { get; set; }
        public string TrueAlt { get; set; }
        public string Pitch { get; set; }

        public string Vertical_AirSpeed { get; set; }
        public string Haz_Altitude { get; set; }
        public string Radio_Altitude { get; set; }


        public Replay_Row(string Type, int SessionID, long Time, string Vertical_AirSpeed, string Haz_Altitude, string Radio_Altitude)
        {
            this.Type = Type;
            this.SessionID = SessionID;
            this.Time = Time;
            this.Vertical_AirSpeed = Vertical_AirSpeed;
            this.Haz_Altitude = Haz_Altitude;
            this.Radio_Altitude = Radio_Altitude;

            this.Ny_True = "-";
            this.Ny_Max = "-";
            this.Ny_Min = "-";
            this.AOA_True = "-";
            this.AOA_Max = "-";
            this.AOA_Min = "-";
            this.IAS_True = "-";
            this.IAS_Max = "-";
            this.IAS_Min = "-";
            this.IAS_Max_WS = "-";
            this.IAS_Min_WS = "-";
            this.TrueAlt = "-";
            this.Mach_Num = "-";
            this.Beta_True = "-";
            this.Pitch = "-";
        }
        public Replay_Row(string Type, int SessionID, long Time, string Ny_True, string Ny_Max, string Ny_Min, string AOA_True, string AOA_Max, string AOA_Min, string IAS_True, string IAS_Max, string IAS_Min, string IAS_Max_WS, string IAS_Min_WS, string AltScale, string Mach_Num, string Beta_True, string Pitch)
        {
            this.Type = Type;
            this.SessionID = SessionID;
            this.Time = Time;
            this.Ny_True = Ny_True;
            this.Ny_Max = Ny_Max;
            this.Ny_Min = Ny_Min;
            this.AOA_True = AOA_True;
            this.AOA_Max = AOA_Max;
            this.AOA_Min = AOA_Min;
            this.IAS_True = IAS_True;
            this.IAS_Max = IAS_Max;
            this.IAS_Min = IAS_Min;
            this.IAS_Max_WS = IAS_Max_WS;
            this.IAS_Min_WS = IAS_Min_WS;
            this.TrueAlt = AltScale;
            this.Mach_Num = Mach_Num;
            this.Beta_True = Beta_True;
            this.Pitch = Pitch;

            this.Vertical_AirSpeed = "-";
            this.Haz_Altitude = "-";
            this.Radio_Altitude = "-";
        }
    }
}
