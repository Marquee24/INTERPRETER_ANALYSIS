using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace INTERPRETER_ANALYSIS
{
    /// <summary>
    /// Interaction logic for MilBus_Decode_Window.xaml
    /// </summary>
    public partial class MilBus_Decode_Window : Window
    {
        public static int index = 0;
        public static int wordGridIndex = -1;
        public static List<MilbusICD> decodedValue = new List<MilbusICD>();
        public static List<MilbusICDParmWordsRaw> wordsGridList = new List<MilbusICDParmWordsRaw>();
        public static List<MilbusICDParmWordsRaw> wordsGridValue = new List<MilbusICDParmWordsRaw>();

        public MilBus_Decode_Window()
        {
            InitializeComponent();
            if (MilBus.SelectedIndexMilBus > -1 && Start_Analysis_Page.selectedDataList_MilBusRaw.Count > 0)
            {
                wordsDataPopUpMilBus();
                wordsGrid.ItemsSource = wordsGridValue;
                decodedWindow.ItemsSource = decodedValue;
            }
        }
        public void heighlightColumn(int index)
        {

            Style style1 = new Style(typeof(DataGridColumnHeader));
            style1.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Orange));
            style1.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Orange));
            decodedWindow.Columns[index].HeaderStyle = style1;

        }
        private void decodedWindow_SelectionChangedMilBus(object sender, SelectionChangedEventArgs e)
        {
            decodedValue = Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].decodeMilBus();
            index = decodedWindow.SelectedIndex;
            // style.Setters.Clear();
            if (index < decodedValue.Count)
            {
                if (index != -1)
                {
                    data.Text = decodedValue[index].Hexdata;
                    minVal.Text = decodedValue[index].minVal;
                    maxVal.Text = decodedValue[index].maxVal;
                    source.Text = decodedValue[index].source;
                    destination.Text = decodedValue[index].destination;
                    MSB.Text = decodedValue[index].msb;
                    Dec_Data.Text = decodedValue[index].Dec_data;
                }
                if (index > 0)
                {

                    if (decodedValue[index].bit_1 == "0" || decodedValue[index].bit_1 == "1")
                    {
                        decodedValue[0].bit_1 += " ";
                        decodedValue[index].bit_1 += " ";

                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[2].HeaderStyle = style;
                        MilFormate_Decode.Columns[2].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[2].HeaderStyle = style;
                        MilFormate_Decode.Columns[2].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_2 == "0" || decodedValue[index].bit_2 == "1")
                    {
                        decodedValue[0].bit_2 += " ";
                        decodedValue[index].bit_2 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[3].HeaderStyle = style;
                        MilFormate_Decode.Columns[3].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[3].HeaderStyle = style;
                        MilFormate_Decode.Columns[3].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_3 == "0" || decodedValue[index].bit_3 == "1")
                    {
                        decodedValue[0].bit_3 += " ";
                        decodedValue[index].bit_3 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[4].HeaderStyle = style;
                        MilFormate_Decode.Columns[4].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[4].HeaderStyle = style;
                        MilFormate_Decode.Columns[4].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_4 == "0" || decodedValue[index].bit_4 == "1")
                    {
                        decodedValue[0].bit_4 += " ";
                        decodedValue[index].bit_4 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[5].HeaderStyle = style;
                        MilFormate_Decode.Columns[5].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[5].HeaderStyle = style;
                        MilFormate_Decode.Columns[5].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_5 == "0" || decodedValue[index].bit_5 == "1")
                    {
                        decodedValue[0].bit_5 += " ";
                        decodedValue[index].bit_5 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[6].HeaderStyle = style;
                        MilFormate_Decode.Columns[6].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[6].HeaderStyle = style;
                        MilFormate_Decode.Columns[6].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_6 == "0" || decodedValue[index].bit_6 == "1")
                    {
                        decodedValue[0].bit_6 += " ";
                        decodedValue[index].bit_6 += " ";
                        Style style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[7].HeaderStyle = style;
                        MilFormate_Decode.Columns[7].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[7].HeaderStyle = style;
                        MilFormate_Decode.Columns[7].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_7 == "0" || decodedValue[index].bit_7 == "1")
                    {
                        decodedValue[0].bit_7 += " ";
                        decodedValue[index].bit_7 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[8].HeaderStyle = style;
                        MilFormate_Decode.Columns[8].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[8].HeaderStyle = style;
                        MilFormate_Decode.Columns[8].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_8 == "0" || decodedValue[index].bit_8 == "1")
                    {
                        decodedValue[0].bit_8 += " ";
                        decodedValue[index].bit_8 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[9].HeaderStyle = style;
                        MilFormate_Decode.Columns[9].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[9].HeaderStyle = style;
                        MilFormate_Decode.Columns[9].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_9 == "0" || decodedValue[index].bit_9 == "1")
                    {
                        decodedValue[0].bit_9 += " ";
                        decodedValue[index].bit_9 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[10].HeaderStyle = style;
                        MilFormate_Decode.Columns[10].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[10].HeaderStyle = style;
                        MilFormate_Decode.Columns[10].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_10 == "0" || decodedValue[index].bit_10 == "1")
                    {
                        decodedValue[0].bit_10 += " ";
                        decodedValue[index].bit_10 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[11].HeaderStyle = style;
                        MilFormate_Decode.Columns[11].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[11].HeaderStyle = style;
                        MilFormate_Decode.Columns[11].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_11 == "0" || decodedValue[index].bit_11 == "1")
                    {
                        decodedValue[0].bit_11 += " ";
                        decodedValue[index].bit_11 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[12].HeaderStyle = style;
                        MilFormate_Decode.Columns[12].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[12].HeaderStyle = style;
                        MilFormate_Decode.Columns[12].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_12 == "0" || decodedValue[index].bit_12 == "1")
                    {
                        decodedValue[0].bit_12 += " ";
                        decodedValue[index].bit_12 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[13].HeaderStyle = style;
                        MilFormate_Decode.Columns[13].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[13].HeaderStyle = style;
                        MilFormate_Decode.Columns[13].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_13 == "0" || decodedValue[index].bit_13 == "1")
                    {
                        decodedValue[0].bit_13 += " ";
                        decodedValue[index].bit_13 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[14].HeaderStyle = style;
                        MilFormate_Decode.Columns[14].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[14].HeaderStyle = style;
                        MilFormate_Decode.Columns[14].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_14 == "0" || decodedValue[index].bit_14 == "1")
                    {
                        decodedValue[0].bit_14 += " ";
                        decodedValue[index].bit_14 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[15].HeaderStyle = style;
                        MilFormate_Decode.Columns[15].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[15].HeaderStyle = style;
                        MilFormate_Decode.Columns[15].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_15 == "0" || decodedValue[index].bit_15 == "1")
                    {
                        decodedValue[0].bit_15 += " ";
                        decodedValue[index].bit_15 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[16].HeaderStyle = style;
                        MilFormate_Decode.Columns[16].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[16].HeaderStyle = style;
                        MilFormate_Decode.Columns[16].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_16 == "0" || decodedValue[index].bit_16 == "1")
                    {
                        decodedValue[0].bit_16 += " ";
                        decodedValue[index].bit_16 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[17].HeaderStyle = style;
                        MilFormate_Decode.Columns[17].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[17].HeaderStyle = style;
                        MilFormate_Decode.Columns[17].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_17 == "0" || decodedValue[index].bit_17 == "1")
                    {
                        decodedValue[0].bit_17 += " ";
                        decodedValue[index].bit_17 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[18].HeaderStyle = style;
                        MilFormate_Decode.Columns[18].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[18].HeaderStyle = style;
                        MilFormate_Decode.Columns[18].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_18 == "0" || decodedValue[index].bit_18 == "1")
                    {
                        decodedValue[0].bit_18 += " ";
                        decodedValue[index].bit_18 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[19].HeaderStyle = style;
                        MilFormate_Decode.Columns[19].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[19].HeaderStyle = style;
                        MilFormate_Decode.Columns[19].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_19 == "0" || decodedValue[index].bit_19 == "1")
                    {
                        decodedValue[0].bit_19 += " ";
                        decodedValue[index].bit_19 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[20].HeaderStyle = style;
                        MilFormate_Decode.Columns[20].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[20].HeaderStyle = style;
                        MilFormate_Decode.Columns[20].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_20 == "0" || decodedValue[index].bit_20 == "1")
                    {
                        decodedValue[0].bit_20 += " ";
                        decodedValue[index].bit_20 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[21].HeaderStyle = style;
                        MilFormate_Decode.Columns[21].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[21].HeaderStyle = style;
                        MilFormate_Decode.Columns[21].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_21 == "0" || decodedValue[index].bit_21 == "1")
                    {
                        decodedValue[0].bit_21 += " ";
                        decodedValue[index].bit_21 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[22].HeaderStyle = style;
                        MilFormate_Decode.Columns[22].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[22].HeaderStyle = style;
                        MilFormate_Decode.Columns[22].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_22 == "0" || decodedValue[index].bit_22 == "1")
                    {
                        decodedValue[0].bit_22 += " ";
                        decodedValue[index].bit_22 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[23].HeaderStyle = style;
                        MilFormate_Decode.Columns[23].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[23].HeaderStyle = style;
                        MilFormate_Decode.Columns[23].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_23 == "0" || decodedValue[index].bit_23 == "1")
                    {
                        decodedValue[0].bit_23 += " ";
                        decodedValue[index].bit_23 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[24].HeaderStyle = style;
                        MilFormate_Decode.Columns[24].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[24].HeaderStyle = style;
                        MilFormate_Decode.Columns[24].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_24 == "0" || decodedValue[index].bit_24 == "1")
                    {
                        decodedValue[0].bit_24 += " ";
                        decodedValue[index].bit_24 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[25].HeaderStyle = style;
                        MilFormate_Decode.Columns[25].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[25].HeaderStyle = style;
                        MilFormate_Decode.Columns[25].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_25 == "0" || decodedValue[index].bit_25 == "1")
                    {
                        decodedValue[0].bit_25 += " ";
                        decodedValue[index].bit_25 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[26].HeaderStyle = style;
                        MilFormate_Decode.Columns[26].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[26].HeaderStyle = style;
                        MilFormate_Decode.Columns[26].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_26 == "0" || decodedValue[index].bit_26 == "1")
                    {
                        decodedValue[0].bit_26 += " ";
                        decodedValue[index].bit_26 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[27].HeaderStyle = style;
                        MilFormate_Decode.Columns[27].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[27].HeaderStyle = style;
                        MilFormate_Decode.Columns[27].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_27 == "0" || decodedValue[index].bit_27 == "1")
                    {
                        decodedValue[0].bit_27 += " ";
                        decodedValue[index].bit_27 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[28].HeaderStyle = style;
                        MilFormate_Decode.Columns[28].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[28].HeaderStyle = style;
                        MilFormate_Decode.Columns[28].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_28 == "0" || decodedValue[index].bit_28 == "1")
                    {
                        decodedValue[0].bit_28 += " ";
                        decodedValue[index].bit_28 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[29].HeaderStyle = style;
                        MilFormate_Decode.Columns[29].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[29].HeaderStyle = style;
                        MilFormate_Decode.Columns[29].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_29 == "0" || decodedValue[index].bit_29 == "1")
                    {
                        decodedValue[0].bit_29 += " ";
                        decodedValue[index].bit_29 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[30].HeaderStyle = style;
                        MilFormate_Decode.Columns[30].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[30].HeaderStyle = style;
                        MilFormate_Decode.Columns[30].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_30 == "0" || decodedValue[index].bit_30 == "1")
                    {
                        decodedValue[0].bit_30 += " ";
                        decodedValue[index].bit_30 += " ";
                        decodedValue[index].paramName += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[31].HeaderStyle = style;
                        MilFormate_Decode.Columns[31].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[31].HeaderStyle = style;
                        MilFormate_Decode.Columns[31].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_31 == "0" || decodedValue[index].bit_31 == "1")
                    {
                        decodedValue[0].bit_31 += " ";
                        decodedValue[index].bit_31 += " ";
                        decodedValue[index].paramName += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[32].HeaderStyle = style;
                        MilFormate_Decode.Columns[32].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[32].HeaderStyle = style;
                        MilFormate_Decode.Columns[32].HeaderStyle = style;
                    }
                    if (decodedValue[index].bit_32 == "0" || decodedValue[index].bit_32 == "1")
                    {
                        decodedValue[0].bit_32 += " ";
                        decodedValue[index].bit_32 += " ";
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, Brushes.Yellow));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        //decodedWindow.Columns[index].HeaderStyle = style;
                        decodedWindow.Columns[33].HeaderStyle = style;
                        MilFormate_Decode.Columns[33].HeaderStyle = style;
                    }
                    else
                    {
                        var style = new Style(typeof(DataGridColumnHeader));
                        style.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, default));
                        style.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, Brushes.Black));
                        decodedWindow.Columns[33].HeaderStyle = style;
                        MilFormate_Decode.Columns[33].HeaderStyle = style;
                    }

                }
                else if (index == -1 && decodedValue.Count > 1)
                {
                    int coloumnIndex = decodedWindow.CurrentColumn.DisplayIndex;
                    int col = 33 - coloumnIndex;
                    index = -1;
                    int counter = 0;
                    //take one value, if that index falls between startbit and startbit-width take that index
                    foreach (var value in decodedValue)
                    {
                        if ((col <= value.startBit && col > value.startBit - value.width) && value.width > 0)
                        {
                            index = counter;
                        }
                        counter++;
                    }
                    if (index != -1)
                    {
                        data.Text = decodedValue[index].Hexdata;
                        minVal.Text = decodedValue[index].minVal;
                        maxVal.Text = decodedValue[index].maxVal;
                        source.Text = decodedValue[index].source;
                        destination.Text = decodedValue[index].destination;
                        Dec_Data.Text = decodedValue[index].Dec_data;
                        // reg_sa_label.Text = decodedValue[index].reg_sa_label;
                        // encoding.Text = decodedValue[index].encoding;
                        MSB.Text = decodedValue[index].msb;
                    }
                    if (index > -1)
                    {
                        decodedWindow.SelectedIndex = index;
                        if (decodedValue[index].bit_1 == "0" || decodedValue[index].bit_1 == "1")
                        {
                            decodedValue[0].bit_1 += " ";
                            decodedValue[index].bit_1 += " ";
                        }
                        if (decodedValue[index].bit_2 == "0" || decodedValue[index].bit_2 == "1")
                        {
                            decodedValue[0].bit_2 += " ";
                            decodedValue[index].bit_2 += " ";
                        }
                        if (decodedValue[index].bit_3 == "0" || decodedValue[index].bit_3 == "1")
                        {
                            decodedValue[0].bit_3 += " ";
                            decodedValue[index].bit_3 += " ";
                        }
                        if (decodedValue[index].bit_4 == "0" || decodedValue[index].bit_4 == "1")
                        {
                            decodedValue[0].bit_4 += " ";
                            decodedValue[index].bit_4 += " ";
                        }
                        if (decodedValue[index].bit_5 == "0" || decodedValue[index].bit_5 == "1")
                        {
                            decodedValue[0].bit_5 += " ";
                            decodedValue[index].bit_5 += " ";
                        }
                        if (decodedValue[index].bit_6 == "0" || decodedValue[index].bit_6 == "1")
                        {
                            decodedValue[0].bit_6 += " ";
                            decodedValue[index].bit_6 += " ";
                        }
                        if (decodedValue[index].bit_7 == "0" || decodedValue[index].bit_7 == "1")
                        {
                            decodedValue[0].bit_7 += " ";
                            decodedValue[index].bit_7 += " ";
                        }
                        if (decodedValue[index].bit_8 == "0" || decodedValue[index].bit_8 == "1")
                        {
                            decodedValue[0].bit_8 += " ";
                            decodedValue[index].bit_8 += " ";
                        }
                        if (decodedValue[index].bit_9 == "0" || decodedValue[index].bit_9 == "1")
                        {
                            decodedValue[0].bit_9 += " ";
                            decodedValue[index].bit_9 += " ";
                        }
                        if (decodedValue[index].bit_10 == "0" || decodedValue[index].bit_10 == "1")
                        {
                            decodedValue[0].bit_10 += " ";
                            decodedValue[index].bit_10 += " ";
                        }
                        if (decodedValue[index].bit_11 == "0" || decodedValue[index].bit_11 == "1")
                        {
                            decodedValue[0].bit_11 += " ";
                            decodedValue[index].bit_11 += " ";
                        }
                        if (decodedValue[index].bit_12 == "0" || decodedValue[index].bit_12 == "1")
                        {
                            decodedValue[0].bit_12 += " ";
                            decodedValue[index].bit_12 += " ";
                        }
                        if (decodedValue[index].bit_13 == "0" || decodedValue[index].bit_13 == "1")
                        {
                            decodedValue[0].bit_13 += " ";
                            decodedValue[index].bit_13 += " ";
                        }
                        if (decodedValue[index].bit_14 == "0" || decodedValue[index].bit_14 == "1")
                        {
                            decodedValue[0].bit_14 += " ";
                            decodedValue[index].bit_14 += " ";
                        }
                        if (decodedValue[index].bit_15 == "0" || decodedValue[index].bit_15 == "1")
                        {
                            decodedValue[0].bit_15 += " ";
                            decodedValue[index].bit_15 += " ";
                        }
                        if (decodedValue[index].bit_16 == "0" || decodedValue[index].bit_16 == "1")
                        {
                            decodedValue[0].bit_16 += " ";
                            decodedValue[index].bit_16 += " ";
                        }
                        if (decodedValue[index].bit_17 == "0" || decodedValue[index].bit_17 == "1")
                        {
                            decodedValue[0].bit_17 += " ";
                            decodedValue[index].bit_17 += " ";
                        }
                        if (decodedValue[index].bit_18 == "0" || decodedValue[index].bit_18 == "1")
                        {
                            decodedValue[0].bit_18 += " ";
                            decodedValue[index].bit_18 += " ";
                        }
                        if (decodedValue[index].bit_19 == "0" || decodedValue[index].bit_19 == "1")
                        {
                            decodedValue[0].bit_19 += " ";
                            decodedValue[index].bit_19 += " ";
                        }
                        if (decodedValue[index].bit_20 == "0" || decodedValue[index].bit_20 == "1")
                        {
                            decodedValue[0].bit_20 += " ";
                            decodedValue[index].bit_20 += " ";
                        }
                        if (decodedValue[index].bit_21 == "0" || decodedValue[index].bit_21 == "1")
                        {
                            decodedValue[0].bit_21 += " ";
                            decodedValue[index].bit_21 += " ";
                        }
                        if (decodedValue[index].bit_22 == "0" || decodedValue[index].bit_22 == "1")
                        {
                            decodedValue[0].bit_22 += " ";
                            decodedValue[index].bit_22 += " ";
                        }
                        if (decodedValue[index].bit_23 == "0" || decodedValue[index].bit_23 == "1")
                        {
                            decodedValue[0].bit_23 += " ";
                            decodedValue[index].bit_23 += " ";
                        }
                        if (decodedValue[index].bit_24 == "0" || decodedValue[index].bit_24 == "1")
                        {
                            decodedValue[0].bit_24 += " ";
                            decodedValue[index].bit_24 += " ";
                        }
                        if (decodedValue[index].bit_25 == "0" || decodedValue[index].bit_25 == "1")
                        {
                            decodedValue[0].bit_25 += " ";
                            decodedValue[index].bit_25 += " ";
                        }
                        if (decodedValue[index].bit_26 == "0" || decodedValue[index].bit_26 == "1")
                        {
                            decodedValue[0].bit_26 += " ";
                            decodedValue[index].bit_26 += " ";
                        }
                        if (decodedValue[index].bit_27 == "0" || decodedValue[index].bit_27 == "1")
                        {
                            decodedValue[0].bit_27 += " ";
                            decodedValue[index].bit_27 += " ";
                        }
                        if (decodedValue[index].bit_28 == "0" || decodedValue[index].bit_28 == "1")
                        {
                            decodedValue[0].bit_28 += " ";
                            decodedValue[index].bit_28 += " ";
                        }
                        if (decodedValue[index].bit_29 == "0" || decodedValue[index].bit_29 == "1")
                        {
                            decodedValue[0].bit_29 += " ";
                            decodedValue[index].bit_29 += " ";
                        }
                        if (decodedValue[index].bit_30 == "0" || decodedValue[index].bit_30 == "1")
                        {
                            decodedValue[0].bit_30 += " ";
                            decodedValue[index].bit_30 += " ";
                        }
                        if (decodedValue[index].bit_31 == "0" || decodedValue[index].bit_31 == "1")
                        {
                            decodedValue[0].bit_31 += " ";
                            decodedValue[index].bit_31 += " ";
                        }
                        if (decodedValue[index].bit_32 == "0" || decodedValue[index].bit_32 == "1")
                        {
                            decodedValue[0].bit_32 += " ";
                            decodedValue[index].bit_32 += " ";
                        }
                    }
                }
                ListCollectionView view = CollectionViewSource.GetDefaultView(decodedWindow.ItemsSource) as ListCollectionView;
                if (view != null)
                {
                    view.Refresh();
                }
            }


        }

        private void WordsGrid_SelectionChangedMilBus(object sender, SelectionChangedEventArgs e)
        {

            wordGridIndex = wordsGrid.SelectedIndex;
            decodedValue = Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].decodeMilBus();

            decodedWindow.ItemsSource = decodedValue;
            ListCollectionView view = CollectionViewSource.GetDefaultView(decodedWindow.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        private void Next_button_ClickMilBus(object sender, RoutedEventArgs e)
        {
            wordGridIndex = -1;
            List<MilbusICDParmWordsRaw> next_wordsListTemp = new List<MilbusICDParmWordsRaw>();
            MilBus.SelectedIndexMilBus = MilBus.SelectedIndexMilBus + 1;
            wordsDataPopUpMilBus();
            wordsGrid.ItemsSource = wordsGridValue;
            decodedWindow.ItemsSource = decodedValue;
            ListCollectionView view = CollectionViewSource.GetDefaultView(decodedWindow.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }
        }

        private void Previous_button_ClickMilBus(object sender, RoutedEventArgs e)
        {
            wordGridIndex = -1;
            List<MilbusICDParmWordsRaw> previous_wordsListTemp = new List<MilbusICDParmWordsRaw>();
            MilBus.SelectedIndexMilBus = MilBus.SelectedIndexMilBus - 1;
            if (MilBus.SelectedIndexMilBus > -1)
            {
                wordsDataPopUpMilBus();
                wordsGrid.ItemsSource = wordsGridValue;
            }
            decodedWindow.ItemsSource = decodedValue;
            ListCollectionView view = CollectionViewSource.GetDefaultView(decodedWindow.ItemsSource) as ListCollectionView;
            if (view != null)
            {
                view.Refresh();
            }

        }

        private void wordsDataPopUpMilBus()
        {
            List<MilbusICDParmWordsRaw> wordsGridListTemp = new List<MilbusICDParmWordsRaw>();
            List<MilbusICDParmWordsRaw> wordsGridValueTemp = new List<MilbusICDParmWordsRaw>();
            bool cmdword2MilBus;
            CmdID_1.Text = Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].CMD_Word_1;
            CmdID_2.Text = Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].CMD_Word_2;
            if ((!string.IsNullOrWhiteSpace(CmdID_2.Text)))
            {
                cmdword2MilBus = MilbusICD.milCmdWords.Contains(CmdID_2.Text.Substring(6, 10));
            }
            else
            {
                cmdword2MilBus = false;
            }
            for (int j = 0; j < 32; j++)
            {

                if ((MilbusICD.milCmdWords.Contains(CmdID_1.Text.Substring(5, 10)) || cmdword2MilBus))
                {
                    wordsGridValueTemp.Add(new MilbusICDParmWordsRaw($"Word{j + 1}", Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].Message_Type.Substring(0, 2) + "" + Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].Message_Type.Substring(6, 2) + "_" + "SA" + "" + Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].Sub_Address + "" + "W" + "" + $"{j + 1}", Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].words_raw[j]));
                    wordsGridListTemp.Add(new MilbusICDParmWordsRaw($"Word{j + 1}", Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].Message_Type.Substring(0, 2) + "" + Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].Message_Type.Substring(6, 2) + "_" + "SA" + "" + Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].Sub_Address + "" + "W" + "" + $"{j + 1}", Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].words_raw[j]));
                }
                else
                {
                    wordsGridValueTemp.Add(new MilbusICDParmWordsRaw($"Word{j + 1}", "-1", Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].words_raw[j]));
                    wordsGridListTemp.Add(new MilbusICDParmWordsRaw($"Word{j + 1}", "-1", Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].words_raw[j]));
                }
            }
            wordsGridList = wordsGridListTemp;
            wordsGridValue = wordsGridValueTemp;
            decodedValue = Start_Analysis_Page.selectedDataList_MilBusRaw[MilBus.SelectedIndexMilBus].decodeMilBus();
        }

        private void CloseMilBusDecodeWindow_Click(object sender, RoutedEventArgs e)
        {
            wordGridIndex = -1;
            this.Close();
        }

        private void MilFormate_Decode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }


    }
}
