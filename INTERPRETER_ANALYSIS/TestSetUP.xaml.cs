using System;
using System.Collections.Generic;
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
using System.IO;

namespace INTERPRETER_ANALYSIS
{
    /// <summary>
    /// Interaction logic for TestSetUP.xaml
    /// </summary>
    public partial class TestSetUP : Window
    {
        public TestSetUP()
        {
            InitializeComponent();
            if (Start_Analysis_Page.milFileLoaded)
            {
                testSetupFileName.Text = Start_Analysis_Page.eventLogFileName_Mil;
            }
            else if (Start_Analysis_Page.arincFileLoaded)
            {
                testSetupFileName.Text = Start_Analysis_Page.eventLogFileName_Arinc;
            }
            else if (Configure_Analysis.NvRamDataLoaded)
            {
                testSetupFileName.Text = Start_Analysis_Page.eventLogFileName_NvRam;
            }
            testSetupText.Text = "";
            foreach (var log in Start_Analysis_Page.TestSetup)
            {
                testSetupText.Text += log.testSetupLog + "\n";

            }
        }
        string TestSetupLogInput = "";
        private void testSetup_CLick(object sender, RoutedEventArgs e)
        {
            TestSetupLogInput = testSetupText.Text;

            Start_Analysis_Page.TestSetup.Clear();
            {
                Start_Analysis_Page.TestSetup.Add(new TestSetupEntry
                (
                     Start_Analysis_Page.testSetUpFilePath,
                     TestSetupLogInput
                ));
            }
            {
                var lines = new List<string>();
                //lines.Add(Configure_Analysis.eventLogFileName_Mil + "_TestSetup");

                foreach (var log in Start_Analysis_Page.TestSetup)
                {
                    lines.Add($"{log.testSetupLog}");
                }
                if (Start_Analysis_Page.testSetUpFilePath != null)
                    File.WriteAllLines(Start_Analysis_Page.testSetUpFilePath, lines);
            }
            this.Close();
        }



        private void testSetup_Click1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
