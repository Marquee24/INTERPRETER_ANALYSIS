using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.IO;

namespace INTERPRETER_ANALYSIS
{
   
    public class PDFGenerator
    {
        public static string ConvertHTML_PDF(string htmlContent, string pdfFolder)
        {
            string tempHtml = Path.Combine(Path.GetTempPath(), "Log" + Guid.NewGuid().ToString("N") + ".html");
            string reportFileName = "";
            if (Start_Analysis_Page.milFileLoaded || Start_Analysis_Page.arincFileLoaded)
            {
                reportFileName = Start_Analysis_Page.getPDFFileName(Start_Analysis_Page.eventLogFileName_Mil, Start_Analysis_Page.eventLogFileName_Arinc);
            }
            else if (Configure_Analysis.NvRamDataLoaded)
            {
                reportFileName = Start_Analysis_Page.getPDFFileName(Start_Analysis_Page.eventLogFileName_NvRam, Start_Analysis_Page.eventLogFileName_Arinc);
            }
            string pdfFileName = $"{Start_Analysis_Page.time}_{reportFileName}";
            string pdfPath = Path.Combine(pdfFolder, pdfFileName);
            SelectFileFromFolder.pdfReportFilePath = pdfPath;

            try
            {
                File.WriteAllText(tempHtml, htmlContent);
                string edgePath = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";

                if (File.Exists(edgePath))
                {
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = edgePath,
                        Arguments =
                        $" --headless --disable-gpu" +
                        $" --no-sandbox" +
                        $" --print-to-pdf=\"{pdfPath}\" " +
                        $"\" {tempHtml}\"",
                        UseShellExecute = false,
                        CreateNoWindow = true

                    };

                    using (var process = Process.Start(startInfo))
                    {
                        process.WaitForExit();
                    }
                    return pdfPath;
                }
                else
                {
                    return null;
                }
            }
            finally
            {
                if (File.Exists(tempHtml))
                {
                    File.Delete(tempHtml);
                }
            }
        }
    }
}
