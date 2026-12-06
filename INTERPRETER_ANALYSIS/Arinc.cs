using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INTERPRETER_ANALYSIS
{
    enum ArincRawICDHeaders { SlNo = 0, Packet_Count, Time, Channel, Label, SSM, Parity, Data, Raw_Data, TimestampHi, TimeStampLo }
    public class Arinc
    {
        /**********************************************ARINC_RAW******************************************************/
        public static List<string> currentLabelArinc = new List<string>();
        public static List<string> currentMinValArinc = new List<string>();
        public static List<string> currentMaxValArinc = new List<string>();
        public static List<string> currrentSourceArinc = new List<string>();
        public static List<string> currentDestinationArinc = new List<string>();
        public static List<string> currentReg_SA_LabelArinc = new List<string>();
        public static List<string> currentEncodingArinc = new List<string>();
        public static List<string> currentMsbArinc = new List<string>();
        public static List<string> currentLabelDescriptionArinc = new List<string>();
        public static byte[] currentRawDataArinc;
        public static int SelectedIndexArinc = 0;
        public static int SSM_StartBit = 30;
        public static int SSM_Width = 2;
        /**********************************************ARINC_ENGINEERING******************************************************/
        public static Dictionary<string, ArincICDEng> decodedValueArincEng = new Dictionary<string, ArincICDEng>();
        public static List<ArincICDEng> filterWithTimeArincEng = new List<ArincICDEng>();
        public static List<DataRowArincEng> arincEngPlotData = new List<DataRowArincEng>();

        public class Arinc_Recorded_Rawdata
        {
            public int SLNo { get; set; }
            public int Packet_Count { get; set; }
            public string Time { get; set; }
            public double Time_double { get; set; }
            public bool hasEvent { get; set; }
            public string EventText { get; set; }
            public double TimeStringToDouble()
            {
                double timeInDouble = 0;
                if (Time.Count() > 0)
                {
                    var temp_str = this.Time.Split(':');
                    var hrs_str = temp_str[0];
                    var min_str = temp_str[1];
                    var sec_str = temp_str[2].Split('.');
                    timeInDouble = (Convert.ToDouble(hrs_str) * 3600000) + (Convert.ToDouble(min_str) * 60000) + (Convert.ToDouble(sec_str[0]) * 1000) + (Convert.ToDouble(sec_str[1] + "." + sec_str[2]) / 1);
                }
                return timeInDouble;
            }
            public string Channel { get; set; }
            public string Label { get; set; }
            public int SSM { get; set; }
            public string Parity { get; set; }
            public string Data { get; set; }
            public string RawData { get; set; }

            public string subBand_of_Auts;
            public string guidance_lockon;
            public string weapon_inUse;

            public Arinc_Recorded_Rawdata()
            {
            }
            public Arinc_Recorded_Rawdata(int slno, int packetCount, string time, string channel, string label, int ssm, string parity, string data, string rawdata)
            {
                this.SLNo = Convert.ToInt32(slno);
                this.Packet_Count = Convert.ToInt32(packetCount);
                this.Time = (time.Trim());
                this.Time_double = TimeStringToDouble();
                this.Channel = (channel.Trim());
                this.SSM = Convert.ToInt32(ssm);
                this.Parity = (parity);
                this.Data = (data.Trim());
                this.RawData = rawdata.Trim();

                if (RawData.Length < 8)
                {
                    RawData = RawData.PadLeft(8, '0');
                }
                byte[] Raw_Data = new byte[] { Convert.ToByte(RawData.Substring(0, 2), 16), Convert.ToByte(RawData.Substring(2, 2), 16), Convert.ToByte(RawData.Substring(4, 2), 16), Convert.ToByte(RawData.Substring(6, 2), 16) };
                currentRawDataArinc = Raw_Data;
                Label = (Convert.ToString(Raw_Data[3], 8));
            }

            public List<ArincICD> decodeArinc()
            {
                string consoleOutData = "";
                List<ArincICD> decodedValue = new List<ArincICD>() { new ArincICD() };
                byte[] Raw_Data = new byte[] { Convert.ToByte(RawData.Substring(0, 2), 16), Convert.ToByte(RawData.Substring(2, 2), 16), Convert.ToByte(RawData.Substring(4, 2), 16), Convert.ToByte(RawData.Substring(6, 2), 16) };
                //Convert hexa to decimal
                int tempppp = Convert.ToInt16(Raw_Data[0]) * 16777216 + Convert.ToInt16(Raw_Data[1]) * 65536 + Convert.ToInt16(Raw_Data[2]) * 256 + Convert.ToInt16(Raw_Data[3]);
                string tempLabel = Label;
                string channel = Channel;
                currentLabelArinc.Add(tempLabel);
                if (Start_Analysis_Page.icdDict_ArincRaw.ContainsKey(Label))
                {
                    if ((Start_Analysis_Page.icdDict_ArincRaw[tempLabel][0].source != channel))
                    {
                        tempLabel = "-1";
                    }
                }
                else
                {
                    tempLabel = "-1";
                }

                List<ArincICD> paramss = Start_Analysis_Page.icdDict_ArincRaw[tempLabel];
                foreach (ArincICD param in paramss)
                {
                    //if((param.source==channel) || tempLabel=="-1")
                    {
                        string t1 = Convert.ToString(Raw_Data[0], 2).PadLeft(8, '0');
                        string t2 = Convert.ToString(Raw_Data[1], 2).PadLeft(8, '0');
                        string t3 = Convert.ToString(Raw_Data[2], 2).PadLeft(8, '0');
                        string t4 = Convert.ToString(Raw_Data[3], 2).PadLeft(8, '0');
                        string bitData = t1 + t2 + t3 + t4;
                        string temp = "";
                        int startIndex = (bitData.Length - param.startBit + 1 - param.width);
                        int endIndex = (bitData.Length - param.startBit + 1);
                        string displayBitData = "";
                        for (int j = 0; j < 32; j++)
                        {
                            if (j < endIndex && j >= startIndex)
                            {
                                displayBitData += bitData[j];
                                temp += bitData[j];//30
                            }
                            else
                            {
                                displayBitData += " ";
                            }
                        }
                        param.Hexdata = Convert.ToInt32(temp, 2).ToString("X");
                        param.Dec_data = Convert.ToInt32(temp, 2).ToString();
                        currentMinValArinc.Add(param.minVal);
                        currentMaxValArinc.Add(param.maxVal);
                        currrentSourceArinc.Add(param.source);
                        currentDestinationArinc.Add(param.destination);
                        currentReg_SA_LabelArinc.Add(param.reg_sa_label);
                        currentEncodingArinc.Add(param.encoding);
                        currentMsbArinc.Add(param.msb);
                        currentLabelDescriptionArinc.Add(param.description);
                        param.bit_32 = displayBitData.Substring(0, 1);
                        param.bit_31 = displayBitData.Substring(1, 1);
                        param.bit_30 = displayBitData.Substring(2, 1);
                        param.bit_29 = displayBitData.Substring(3, 1);
                        param.bit_28 = displayBitData.Substring(4, 1);
                        param.bit_27 = displayBitData.Substring(5, 1);
                        param.bit_26 = displayBitData.Substring(6, 1);
                        param.bit_25 = displayBitData.Substring(7, 1);
                        param.bit_24 = displayBitData.Substring(8, 1);
                        param.bit_23 = displayBitData.Substring(9, 1);
                        param.bit_22 = displayBitData.Substring(10, 1);
                        param.bit_21 = displayBitData.Substring(11, 1);
                        param.bit_20 = displayBitData.Substring(12, 1);
                        param.bit_19 = displayBitData.Substring(13, 1);
                        param.bit_18 = displayBitData.Substring(14, 1);
                        param.bit_17 = displayBitData.Substring(15, 1);
                        param.bit_16 = displayBitData.Substring(16, 1);
                        param.bit_15 = displayBitData.Substring(17, 1);
                        param.bit_14 = displayBitData.Substring(18, 1);
                        param.bit_13 = displayBitData.Substring(19, 1);
                        param.bit_12 = displayBitData.Substring(20, 1);
                        param.bit_11 = displayBitData.Substring(21, 1);
                        param.bit_10 = displayBitData.Substring(22, 1);
                        param.bit_9 = displayBitData.Substring(23, 1);
                        param.bit_8 = displayBitData.Substring(24, 1);
                        param.bit_7 = displayBitData.Substring(25, 1);
                        param.bit_6 = displayBitData.Substring(26, 1);
                        param.bit_5 = displayBitData.Substring(27, 1);
                        param.bit_4 = displayBitData.Substring(28, 1);
                        param.bit_3 = displayBitData.Substring(29, 1);
                        param.bit_2 = displayBitData.Substring(30, 1);
                        param.bit_1 = displayBitData.Substring(31, 1);
                        decodedValue.Add(param);
                        consoleOutData += Convert.ToString(param.Hexdata).PadRight(10, ' ');
                        consoleOutData += "\n";
                    }

                }
                consoleOutData += "-----------------------------------------------------------------------------";
                Console.Write(consoleOutData);

                return decodedValue;

            }
        }


        public static Dictionary<string, List<ArincICD>> readICDArinc(string KnownfilePath, string unknownFilePath)
        {
            Dictionary<string, List<ArincICD>> tempIcdDictArinc = new Dictionary<string, List<ArincICD>>();
            string tempMinVal;
            foreach (var line in File.ReadLines(KnownfilePath))
            {
                if (!(line.StartsWith("#") || line.StartsWith("$")))
                {
                    string[] trimedLine = line.Trim().Split(',');
                    if ((trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_RX" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_TX") && trimedLine[(int)ParameterICDSchema.START_BIT] != "NA" && trimedLine[(int)ParameterICDSchema.WIDTH] != "NA" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "!ARINC_RX" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_TX")
                    {
                        //trimedLine = trimedLine;
                        //string Label = Convert.ToInt32(trimedLine[4]);
                        string Label = trimedLine[(int)ParameterICDSchema.REG_SA_LABEL];
                        if ((trimedLine[(int)ParameterICDSchema.MINVAL]) == "NA")
                        {
                            tempMinVal = "0";
                        }
                        else
                        {
                            tempMinVal = trimedLine[10];
                        }
                        if (tempIcdDictArinc.ContainsKey(Label))
                        {
                            tempIcdDictArinc[Label].Add(new ArincICD(trimedLine[(int)ParameterICDSchema.PARAMETERS], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.SSM_TYPE], tempMinVal, trimedLine[(int)ParameterICDSchema.MAXVAL], trimedLine[(int)ParameterICDSchema.SOURCE], trimedLine[(int)ParameterICDSchema.DESTINATION], trimedLine[(int)ParameterICDSchema.REG_SA_LABEL], trimedLine[(int)ParameterICDSchema.MSB], trimedLine[(int)ParameterICDSchema.DESCRIPTION], trimedLine[(int)ParameterICDSchema.DEFVAL], trimedLine[(int)ParameterICDSchema.ENCODING_DATATYPE]));
                        }
                        else
                        {
                            tempIcdDictArinc.Add(Label, new List<ArincICD> { new ArincICD(trimedLine[(int)ParameterICDSchema.PARAMETERS], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.SSM_TYPE], tempMinVal, trimedLine[(int)ParameterICDSchema.MAXVAL], trimedLine[(int)ParameterICDSchema.SOURCE], trimedLine[(int)ParameterICDSchema.DESTINATION], trimedLine[(int)ParameterICDSchema.REG_SA_LABEL], trimedLine[(int)ParameterICDSchema.MSB], trimedLine[(int)ParameterICDSchema.DESCRIPTION], trimedLine[(int)ParameterICDSchema.DEFVAL], trimedLine[(int)ParameterICDSchema.ENCODING_DATATYPE]) });
                        }
                    }
                }

            }

            foreach (var line in File.ReadLines(unknownFilePath))
            {
                if (!(line.StartsWith("#") || line.StartsWith("$")))
                {
                    string[] trimedLine = line.Trim().Split(',');
                    if (trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_RX" && trimedLine[(int)ParameterICDSchema.START_BIT] != "NA" && trimedLine[(int)ParameterICDSchema.WIDTH] != "NA")
                    {
                        //trimedLine = trimedLine;
                        //string Label = Convert.ToInt32(trimedLine[4]);
                        string Label = trimedLine[(int)ParameterICDSchema.REG_SA_LABEL];
                        if ((trimedLine[(int)ParameterICDSchema.MINVAL]) == "NA")
                        {
                            tempMinVal = "0";
                        }
                        else
                        {
                            tempMinVal = trimedLine[(int)ParameterICDSchema.MINVAL];
                        }
                        if (tempIcdDictArinc.ContainsKey(Label))
                        {
                            tempIcdDictArinc[Label].Add(new ArincICD(trimedLine[(int)ParameterICDSchema.PARAMETERS], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.SSM_TYPE], tempMinVal, trimedLine[(int)ParameterICDSchema.MAXVAL], trimedLine[(int)ParameterICDSchema.SOURCE], trimedLine[(int)ParameterICDSchema.DESTINATION], trimedLine[(int)ParameterICDSchema.REG_SA_LABEL], trimedLine[(int)ParameterICDSchema.MSB], trimedLine[(int)ParameterICDSchema.DESCRIPTION], trimedLine[(int)ParameterICDSchema.DEFVAL], trimedLine[(int)ParameterICDSchema.ENCODING_DATATYPE]));
                        }
                        else
                        {
                            tempIcdDictArinc.Add(Label, new List<ArincICD> { new ArincICD(trimedLine[(int)ParameterICDSchema.PARAMETERS], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.SSM_TYPE], tempMinVal, trimedLine[(int)ParameterICDSchema.MAXVAL], trimedLine[(int)ParameterICDSchema.SOURCE], trimedLine[(int)ParameterICDSchema.DESTINATION], trimedLine[(int)ParameterICDSchema.REG_SA_LABEL], trimedLine[(int)ParameterICDSchema.MSB], trimedLine[(int)ParameterICDSchema.DESCRIPTION], trimedLine[(int)ParameterICDSchema.DEFVAL], trimedLine[(int)ParameterICDSchema.ENCODING_DATATYPE]) });
                        }
                    }
                }

            }
            return tempIcdDictArinc;
        }

        public static ObservableCollection<Arinc_Recorded_Rawdata> readArincRecordedData()
        {
            ObservableCollection<Arinc.Arinc_Recorded_Rawdata> tempRecDatasListArinc = new ObservableCollection<Arinc_Recorded_Rawdata>();


            using (StreamReader reader = new StreamReader(SelectFileFromFolder.ArincSelectedFilePath))
            {
                Arinc_Recorded_Rawdata recData = new Arinc_Recorded_Rawdata();
                string line;
                string header = reader.ReadLine();
                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Trim().Split(',');
                    if (values.Length > 10)
                    {
                        // int index= Configure_Analysis.ArincRawICDHeadersDict["Raw_Data"];
                        if (values[(int)ArincRawICDHeaders.Raw_Data].Contains("+"))
                        {
                            values[(int)ArincRawICDHeaders.Raw_Data] = values[(int)ArincRawICDHeaders.Raw_Data].Replace("+", "");
                            if (values[(int)ArincRawICDHeaders.Raw_Data].Contains("."))
                            {
                                values[(int)ArincRawICDHeaders.Raw_Data] = values[(int)ArincRawICDHeaders.Raw_Data].Replace(".", "");
                            }
                        }
                        tempRecDatasListArinc.Add(new Arinc_Recorded_Rawdata(Convert.ToInt32(values[(int)ArincRawICDHeaders.SlNo]),
                            Convert.ToInt32(values[(int)ArincRawICDHeaders.Packet_Count]),
                            values[(int)ArincRawICDHeaders.Time],
                            (values[(int)ArincRawICDHeaders.Channel]),
                            values[(int)ArincRawICDHeaders.Label],
                            Convert.ToInt32(values[(int)ArincRawICDHeaders.SSM]), (values[(int)ArincRawICDHeaders.Parity]), values[(int)ArincRawICDHeaders.Data], values[(int)ArincRawICDHeaders.Raw_Data]));

                    }
                }
            }
            return tempRecDatasListArinc;
        }

        /**********************************************ARINC_ENGINEERING******************************************************/
        public class Arinc_Recorded_DataEng
        {
            public string Time { get; set; }
            public string Label { get; set; }
            public string RawData { get; set; }
            public double Time_double { get; set; }
            public bool hasEvent { get; set; }
            public string EventText { get; set; }
            public string Channel { get; set; }
            public double TimeStringToDoubleInternal()
            {
                return Start_Analysis_Page.TimeStringToDouble(this.Time);
            }
            public Arinc_Recorded_DataEng()
            {
            }
            public Arinc_Recorded_DataEng(string time, string channel, string label, string rawdata)
            {
                this.Time = (time.Trim());
                this.RawData = rawdata.Trim();
                this.Time_double = TimeStringToDoubleInternal();
                this.Channel = channel.Trim();
                if (RawData.Length < 8)
                {
                    RawData = RawData.PadLeft(8, '0');
                }
                byte[] Raw_Data = new byte[] { Convert.ToByte(RawData.Substring(0, 2), 16), Convert.ToByte(RawData.Substring(2, 2), 16), Convert.ToByte(RawData.Substring(4, 2), 16), Convert.ToByte(RawData.Substring(6, 2), 16) };
                currentRawDataArinc = Raw_Data;
                Label = (Convert.ToString(Raw_Data[3], 8));
                this.decode();
            }

            public Dictionary<string, ArincICDEng> decode()
            {
                decodedValueArincEng = new Dictionary<string, ArincICDEng>();
                byte[] Raw_Data = new byte[] { Convert.ToByte(RawData.Substring(0, 2), 16), Convert.ToByte(RawData.Substring(2, 2), 16), Convert.ToByte(RawData.Substring(4, 2), 16), Convert.ToByte(RawData.Substring(6, 2), 16) };

                string tempLabel = Label;
                if (Start_Analysis_Page.icdDict_ArincEng.ContainsKey(tempLabel))
                {
                    List<ArincICDEng> paramss = Start_Analysis_Page.icdDict_ArincEng[tempLabel];
                    foreach (ArincICDEng param in paramss)
                    {
                        string t1 = Convert.ToString(Raw_Data[0], 2).PadLeft(8, '0');
                        string t2 = Convert.ToString(Raw_Data[1], 2).PadLeft(8, '0');
                        string t3 = Convert.ToString(Raw_Data[2], 2).PadLeft(8, '0');
                        string t4 = Convert.ToString(Raw_Data[3], 2).PadLeft(8, '0');
                        string bitData = t1 + t2 + t3 + t4;
                        string temp = "";
                        string ssmBitData = "";
                        for (int i = 0; i < param.width; i++)
                        {
                            temp += bitData[bitData.Length - (param.startBit + (param.width - i - 1))];//21 
                        }
                        for (int i = 0; i < SSM_Width; i++)
                        {
                            ssmBitData += bitData[bitData.Length - (SSM_StartBit + (SSM_Width - i - 1))];//21 
                        }
                        param.Label = tempLabel;
                        param.hexData = Convert.ToInt32(temp, 2).ToString("X");
                        param.decData = Convert.ToInt32(temp, 2).ToString();
                        param.ssm_Value = Convert.ToInt32(ssmBitData, 2).ToString();
                        string displayBitData = "";
                        for (int i = 0; i < 32; i++)
                        {
                            if ((i < bitData.Length - param.startBit + param.width) && (i >= bitData.Length - param.startBit))
                            {
                                displayBitData += bitData[i];
                            }
                            else
                            {
                                displayBitData += " ";
                            }
                        }
                        decodedValueArincEng[param.dictKey] = (param);
                    }
                }
                return decodedValueArincEng;
            }
        }
        public static List<Arinc_Recorded_DataEng> readArincRecordedDataEng()
        {
            List<Arinc_Recorded_DataEng> tempRecListArincEng = new List<Arinc_Recorded_DataEng>();

            using (StreamReader reader = new StreamReader(SelectFileFromFolder.ArincSelectedFilePath))
            {
                Arinc_Recorded_DataEng recData = new Arinc_Recorded_DataEng();
                string line;
                string header = reader.ReadLine();
                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Trim().Split(',');
                    if (values.Length >= 11)
                    {
                        string Label = values[(int)ArincRawICDHeaders.Label];
                        if (values[(int)ArincRawICDHeaders.Raw_Data].Contains("+"))
                        {
                            values[(int)ArincRawICDHeaders.Raw_Data] = values[(int)ArincRawICDHeaders.Raw_Data].Replace("+", "");
                            if (values[(int)ArincRawICDHeaders.Raw_Data].Contains("."))
                            {
                                values[(int)ArincRawICDHeaders.Raw_Data] = values[(int)ArincRawICDHeaders.Raw_Data].Replace(".", "");
                            }
                        }
                        tempRecListArincEng.Add(new Arinc_Recorded_DataEng(values[(int)ArincRawICDHeaders.Time], values[(int)ArincRawICDHeaders.Channel], Label, values[(int)ArincRawICDHeaders.Raw_Data]));
                    }
                }
            }
            return tempRecListArincEng;
        }
        public static Dictionary<string, List<ArincICDEng>> readArincICDEng(string filePath)
        {
            Dictionary<string, List<ArincICDEng>> tempIcdDictArincEng = new Dictionary<string, List<ArincICDEng>>();
            string minVal;
            string lsb;
            foreach (var line in File.ReadLines(filePath))
            {
                if (!(line.StartsWith("#") || line.StartsWith("$")))
                {
                    string[] trimedLine = line.Trim().Split(',');
                    if ((trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_RX" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_TX") && trimedLine[(int)ParameterICDSchema.START_BIT] != "NA" && trimedLine[(int)ParameterICDSchema.WIDTH] != "NA" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "!ARINC_RX")
                    {
                        //trimedLine = trimedLine;
                        //string Label = Convert.ToInt32(trimedLine[4]);

                        string Label = trimedLine[(int)ParameterICDSchema.REG_SA_LABEL];
                        if ((trimedLine[(int)ParameterICDSchema.MSB]) == "NA")
                        {
                            lsb = "1";
                        }
                        else
                        {
                            lsb = Convert.ToString(Math.Round((Convert.ToDouble(trimedLine[(int)ParameterICDSchema.MSB]) / (Math.Pow(2, (Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]) - 1)))), 2));

                            //lsb = Convert.ToString((Convert.ToInt32(trimedLine[(int)ICDHeaders.MSB]) / (Math.Pow(2, (Convert.ToInt32(trimedLine[(int)ICDHeaders.WIDTH]) - 1)))));
                        }
                        if ((trimedLine[(int)ParameterICDSchema.MINVAL]) == "NA")
                        {
                            minVal = "0";
                        }
                        else
                        {
                            minVal = trimedLine[(int)ParameterICDSchema.MINVAL];
                        }
                        if (tempIcdDictArincEng.ContainsKey(Label))
                        {
                            tempIcdDictArincEng[Label].Add(new ArincICDEng(Label, Convert.ToInt32(trimedLine[(int)ParameterICDSchema.SOURCE]), trimedLine[(int)ParameterICDSchema.PARAMETERS], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.SSM_TYPE], trimedLine[(int)ParameterICDSchema.LSB], (minVal), (trimedLine[(int)ParameterICDSchema.MAXVAL]), (trimedLine[(int)ParameterICDSchema.DEFVAL]), (trimedLine[(int)ParameterICDSchema.ENCODING_DATATYPE])));
                        }
                        else
                        {
                            tempIcdDictArincEng.Add(Label, new List<ArincICDEng> { new ArincICDEng(Label, Convert.ToInt32(trimedLine[(int)ParameterICDSchema.SOURCE]), trimedLine[(int)ParameterICDSchema.PARAMETERS], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.SSM_TYPE], trimedLine[(int)ParameterICDSchema.LSB], (minVal), (trimedLine[(int)ParameterICDSchema.MAXVAL]), (trimedLine[(int)ParameterICDSchema.DEFVAL]), (trimedLine[(int)ParameterICDSchema.ENCODING_DATATYPE])) });
                        }
                    }
                }

            }
            return tempIcdDictArincEng;
        }
        public static ObservableCollection<ArincICDEng> readIcdFilterArincEng(string filePath)
        {
            ObservableCollection<ArincICDEng> tempIcdListArincEng = new ObservableCollection<ArincICDEng>();
            int i = 1;
            foreach (var line in File.ReadLines(filePath))
            {
                string lsb;
                string minVal;
                int interfaceID = -1;
                if (!(line.StartsWith("#") || line.StartsWith("$")))
                {
                    string[] trimedLine = line.Trim().Split(',');
                    if ((trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_RX" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_TX") && trimedLine[(int)ParameterICDSchema.START_BIT] != "NA" && trimedLine[(int)ParameterICDSchema.WIDTH] != "NA")
                    {
                        if ((trimedLine[(int)ParameterICDSchema.MSB]) == "NA")
                        {
                            lsb = "1";
                        }
                        else
                        {

                            lsb = Convert.ToString(Math.Round((Convert.ToDouble(trimedLine[(int)ParameterICDSchema.MSB]) / (Math.Pow(2, (Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]) - 1)))), 2));
                        }
                        if ((trimedLine[(int)ParameterICDSchema.MINVAL]) == "NA")
                        {
                            minVal = "0";
                        }
                        else
                        {

                            minVal = trimedLine[(int)ParameterICDSchema.MINVAL];
                        }
                        if (trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_RX" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "!ARINC_RX")
                        {
                            interfaceID = 5;
                        }
                        else if (trimedLine[(int)ParameterICDSchema.INTERFACE] == "ARINC_TX" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "!ARINC_TX")
                        {
                            interfaceID = 6;
                        }

                        tempIcdListArincEng.Add(new ArincICDEng(i++, interfaceID, (trimedLine[(int)ParameterICDSchema.SID]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.SOURCE]), (trimedLine[(int)ParameterICDSchema.REG_SA_LABEL]), trimedLine[(int)ParameterICDSchema.PARAMETERS], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.SSM_TYPE], trimedLine[(int)ParameterICDSchema.LSB], minVal, trimedLine[(int)ParameterICDSchema.DEFVAL], trimedLine[(int)ParameterICDSchema.ENCODING_DATATYPE]));

                    }
                }
            }
            return tempIcdListArincEng;
        }
    }
    public class ArincICD
    {
        public string paramName { get; set; }
        public int startBit { get; set; }
        public int width { get; set; }
        public string Hexdata { get; set; }
        public string Dec_data { get; set; }
        public string minVal { get; set; }
        public string maxVal { get; set; }
        public string ssm_Type { get; set; }
        public string source { get; set; }
        public string destination { get; set; }
        public string DefaultVal { get; set; }
        public string reg_sa_label { get; set; }
        public string encoding { get; set; }

        public string msb { get; set; }
        public string description { get; set; }

        public string bit_32 { get; set; }
        public string bit_31 { get; set; }
        public string bit_30 { get; set; }
        public string bit_29 { get; set; }
        public string bit_28 { get; set; }
        public string bit_27 { get; set; }
        public string bit_26 { get; set; }
        public string bit_25 { get; set; }
        public string bit_24 { get; set; }
        public string bit_23 { get; set; }
        public string bit_22 { get; set; }
        public string bit_21 { get; set; }
        public string bit_20 { get; set; }
        public string bit_19 { get; set; }
        public string bit_18 { get; set; }
        public string bit_17 { get; set; }
        public string bit_16 { get; set; }
        public string bit_15 { get; set; }
        public string bit_14 { get; set; }
        public string bit_13 { get; set; }
        public string bit_12 { get; set; }
        public string bit_11 { get; set; }
        public string bit_10 { get; set; }
        public string bit_9 { get; set; }
        public string bit_8 { get; set; }
        public string bit_7 { get; set; }
        public string bit_6 { get; set; }
        public string bit_5 { get; set; }
        public string bit_4 { get; set; }
        public string bit_3 { get; set; }
        public string bit_2 { get; set; }
        public string bit_1 { get; set; }
        public ArincICD()
        {
            paramName = "  ";
            bit_32 = "  ";
            bit_31 = "  ";
            bit_30 = "  ";
            bit_29 = "  ";
            bit_28 = "  ";
            bit_27 = "  ";
            bit_26 = "  ";
            bit_25 = "  ";
            bit_24 = "  ";
            bit_23 = "  ";
            bit_22 = "  ";
            bit_21 = "  ";
            bit_20 = "  ";
            bit_19 = "  ";
            bit_18 = "  ";
            bit_17 = "  ";
            bit_16 = "  ";
            bit_15 = "  ";
            bit_14 = "  ";
            bit_13 = "  ";
            bit_12 = "  ";
            bit_11 = "  ";
            bit_10 = "  ";
            bit_9 = "  ";
            bit_8 = "  ";
            bit_7 = "  ";
            bit_6 = "  ";
            bit_5 = "  ";
            bit_4 = "  ";
            bit_3 = "  ";
            bit_2 = "  ";
            bit_1 = "  ";
        }

        public ArincICD(string paramName, int startBit, int width, string ssmType, string minVal, string maxVal, string source, string destination, string reg_sa_label, string msb, string description, string defVal, string encoding)
        {
            this.paramName = paramName.Trim();
            this.startBit = startBit;
            this.width = width;
            this.ssm_Type = ssmType;
            this.minVal = minVal;
            this.maxVal = maxVal;
            this.source = source;
            this.destination = destination;
            this.reg_sa_label = reg_sa_label;
            this.msb = msb;
            this.description = description;
            this.DefaultVal = defVal;
            this.encoding = encoding;
        }

    }
    public class ArincICDEng
    {
        public int Sl_No { get; set; }
        public string paramName { get; set; }
        public string Label { get; set; }
        public string SID { get; set; }
        public int InterfaceID { get; set; }
        public int source { get; set; }
        public string Time { get; set; }
        public string DefaultVal { get; set; }
        public int startBit { get; set; }
        public int width { get; set; }
        public string hexData { get; set; }
        public string decData { get; set; }
        public string minVal { get; set; }
        public string maxVal { get; set; }
        public string ssm_Type { get; set; }
        public string ssm_Value { get; set; }
        public string LSB { get; set; }
        public string dictKey { get; set; }
        public string encoding { get; set; }
        public int channel { get; set; }

        public ArincICDEng(string label, int source, string paramName)
        {
            this.Label = label;
            this.source = source;
            this.paramName = paramName.Trim();
            this.dictKey = this.paramName + "|" + this.source + "-" + this.Label + "-" + this.startBit + "-" + this.width;
        }

        public ArincICDEng(int slno, int interfaceID, string sid, int source, string label, string paramName, int startBit, int width, string defVal, string encoding)
        {
            this.Sl_No = slno;
            this.SID = sid;
            this.InterfaceID = interfaceID;
            this.source = source;
            this.Label = label;
            this.paramName = paramName.Trim();
            this.startBit = startBit;
            this.width = width;
            this.DefaultVal = defVal;
            this.encoding = encoding;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.Label + "-" + this.startBit + "-" + this.width;
        }
        public ArincICDEng()
        {

        }
        public ArincICDEng(string data, int source)
        {
            this.hexData = data;
            this.source = source;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.Label + "-" + this.startBit + "-" + this.width;
        }
        public ArincICDEng(string label, int source, string paramName, int startBit, int width, string ssmType, string lsb, string minVal, string maxVal, string defVal, string encoding)
        {
            this.Label = label;
            this.source = source;
            this.paramName = paramName.Trim();
            this.startBit = startBit;
            this.width = width;
            this.ssm_Type = ssmType;
            this.ssm_Value = ssm_Value;
            this.LSB = lsb;
            this.minVal = minVal;
            this.maxVal = maxVal;
            this.DefaultVal = defVal;
            this.encoding = encoding;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.Label + "-" + this.startBit + "-" + this.width;
        }
        public ArincICDEng(int slno, int interfaceID, string sid, int source, string label, string paramName, int startBit, int width, string ssmType, string lsb, string minVal, string defVal, string encoding)
        {
            this.Sl_No = slno;
            this.SID = sid;
            this.InterfaceID = interfaceID;
            this.source = source;
            this.Label = label;
            this.paramName = paramName.Trim();
            this.startBit = startBit;
            this.width = width;
            this.ssm_Type = ssmType;
            this.ssm_Value = ssm_Value;
            this.LSB = lsb;
            this.minVal = minVal;
            this.DefaultVal = defVal;
            this.encoding = encoding;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.Label + "-" + this.startBit + "-" + this.width;
        }

        public ArincICDEng(ArincICDEng param)
        {
            this.Sl_No = param.Sl_No;
            this.InterfaceID = param.InterfaceID;
            this.SID = param.SID;
            this.Label = param.Label;
            this.paramName = param.paramName.Trim();
            this.startBit = param.startBit;
            this.width = param.width;
            this.source = param.source;
            this.DefaultVal = param.DefaultVal;
            this.encoding = param.encoding;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.Label + "-" + this.startBit + "-" + this.width;
        }
    }
    public class DataRowArincEng
    {
        public string Time { get; set; }
        public double Time_double { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
        public void TimeStringToDoubleInternal()
        {
            this.Time_double = Start_Analysis_Page.TimeStringToDouble(this.Time);
        }

        public DataRowArincEng()
        {
            Parameters = new Dictionary<string, string>();
        }




    }
}
