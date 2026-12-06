using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INTERPRETER_ANALYSIS
{
    enum MilBusRawICDHeaders { SlNo = 0, PacketCount = 1, Time = 2, Message_Type, Blk_Err_Stat, CMD_Word1, RT_ADDR1, SUB_ADDR1, CMD_Word2, RT_ADDR2, SUB_ADDR2, Time_Tag, Word_Count, Blk_Stat_Word, Msg_Stat1, Msg_Stat2, Word0, Word1, Word2, Word3, Word4, Word5, Word6, Word7, Word8, Word9, Word10, Word11, Word12, Word13, Word14, Word15, Word16, Word17, Word18, Word19, Word20, Word21, Word22, Word23, Word24, Word25, Word26, Word27, Word28, Word29, Word30, Word31 }

    public class MilBus
    {
        /**********************************************MILBUS_RAW******************************************************/
        public static string currentSourceDestinationMilBus;
        public static List<string> currentLabelMilBus = new List<string>();
        public static List<string> currentMinValMilBus = new List<string>();
        public static List<string> currentMaxValMilBus = new List<string>();
        public static List<string> currrentSourceMilBus = new List<string>();
        public static List<string> currentDestinationMilBus = new List<string>();
        public static List<string> currentReg_SA_LabelMilBus = new List<string>();
        public static List<string> currentEncodingMilBus = new List<string>();
        public static List<string> currentMsbMilBus = new List<string>();
        public static List<string> currentLabelDescriptionMilBus = new List<string>();
        public static int subAddressMilBus;
        public static string msgTypeMilBus;
        public static string wordMilBus;
        public static string cmdWord1MilBus;
        public static int SelectedIndexMilBus = 0;
        public static bool cmdword2MilBus;
        /**********************************************MILBUS ENGINEERING******************************************************/
        public static Dictionary<string, MilBusICDEng> decodedValueMilBusEng = new Dictionary<string, MilBusICDEng>();
        public static int subAddressMilBusEng;
        public static string msgTypeMilBusEng;
        public static string wordMilBusEng;
        public static string cmdWord1MilBusEng;



        public static List<MilBusICDEng> filterWithTimeMilBusEng = new List<MilBusICDEng>();
        public static List<DataRowMilBusEng> milBusEngPlotData = new List<DataRowMilBusEng>();

        /**********************************************MILBUS_RAW******************************************************/
        public class MilBus_Recorded_RawData
        {
            public int SLNo { get; set; }
            public int Packet_Count { get; set; }
            public string Time { get; set; }
            public double Time_double { get; set; }

            public void TimeStringToDoubleInternal()
            {

                this.Time_double = Start_Analysis_Page.TimeStringToDouble(this.Time);

            }
            public string Message_Type { get; set; }
            public string CMD_Word_1 { get; set; }
            public int RT_Address_1 { get; set; }

            public string CMD_Word_2 { get; set; }
            public int RT_Address_2 { get; set; }
            public int Sub_Address_1 { get; set; }
            public int Sub_Address_2 { get; set; }

            public int Sub_Address;
            public string sour_dest { get; set; }

            public string[] words;
            public string[] words_raw;

            public string word1 { get; set; }
            public string word2 { get; set; }
            public string word3 { get; set; }
            public string word4 { get; set; }
            public string word5 { get; set; }
            public string word6 { get; set; }
            public string word7 { get; set; }
            public string word8 { get; set; }
            public string word9 { get; set; }
            public string word10 { get; set; }
            public string word11 { get; set; }
            public string word12 { get; set; }
            public string word13 { get; set; }
            public string word14 { get; set; }
            public string word15 { get; set; }
            public string word16 { get; set; }
            public string word17 { get; set; }
            public string word18 { get; set; }
            public string word19 { get; set; }
            public string word20 { get; set; }
            public string word21 { get; set; }
            public string word22 { get; set; }
            public string word23 { get; set; }
            public string word24 { get; set; }
            public string word25 { get; set; }
            public string word26 { get; set; }
            public string word27 { get; set; }
            public string word28 { get; set; }
            public string word29 { get; set; }
            public string word30 { get; set; }
            public string word31 { get; set; }
            public string word32 { get; set; }
            public bool hasEvent { get; set; }
            public string EventText { get; set; }
            public MilBus_Recorded_RawData()
            {
                words = new string[32];
                words_raw = new string[32];
            }

            public MilBus_Recorded_RawData(int slno, int packetcount, string time, string msgType, string cmdWord, string rtAddress, int subaddress, string[] word)
            {
                this.SLNo = Convert.ToInt32(slno);
                this.Packet_Count = Convert.ToInt32(packetcount);
                this.Time = time.Trim();
                this.Message_Type = msgType.Trim();
                this.CMD_Word_1 = cmdWord.Trim();
                this.RT_Address_1 = Convert.ToInt32(rtAddress.Trim());
                this.Sub_Address_1 = (subaddress);
                this.words = word;
                this.words_raw = word;
                List<string> wordCount = new List<string>();
                //here words should be traversed and should be filled
                for (int i = 0; i < 31; i++)
                {
                    if (words[i].Length < 8)
                    {
                        words[i] = words[i].PadLeft(8, '0');
                        byte[] Raw_Data = new byte[] { Convert.ToByte(words[i].Substring(0, 2), 16), Convert.ToByte(words[i].Substring(2, 2), 16), Convert.ToByte(words[i].Substring(4, 2), 16), Convert.ToByte(words[i].Substring(6, 2), 16) };
                    }
                }
            }
            public List<MilbusICD> decodeMilBus()
            {
                List<MilbusICD> decodedValue = new List<MilbusICD>() { new MilbusICD() };

                if (MilBus_Decode_Window.wordGridIndex == -1)
                {
                    for (int i = 0; i < 31; i++)
                    {
                        //if (words[i].Length < 8)
                        {
                            int recword = i;
                            string revWordValue = words[recword];

                            words[i] = revWordValue.PadLeft(5, '0').PadRight(8, '0');
                            byte[] Raw_Data = new byte[] { Convert.ToByte(words[i].Substring(0, 2), 16), Convert.ToByte(words[i].Substring(2, 2), 16), Convert.ToByte(words[i].Substring(4, 2), 16), Convert.ToByte(words[i].Substring(6, 2), 16) };

                            if (!string.IsNullOrWhiteSpace(this.CMD_Word_2))
                            {
                                cmdword2MilBus = MilbusICD.milCmdWords.Contains(this.CMD_Word_2.Substring(6, 10));
                            }
                            else
                            {
                                cmdword2MilBus = false;
                            }
                            if ((MilbusICD.milCmdWords.Contains(this.CMD_Word_1.Substring(5, 10)) || cmdword2MilBus))
                            //  if ((MilbusICD.milCmdWords.Contains(this.CMD_Word_1.Substring(5, 10)) || cmdword2MilBus))
                            {
                                foreach (MilbusICD icd in Start_Analysis_Page.icdList_MilBusRaw)
                                {
                                    if (icd.Reg_SA_Label != "-1")
                                    {
                                        currentSourceDestinationMilBus = icd.source + "-" + icd.destination;
                                        this.sour_dest = currentSourceDestinationMilBus;
                                        var sa_w = (icd.Reg_SA_Label.Substring(7, (icd.Reg_SA_Label.Length - 7))).ToLower().Split('w');
                                        subAddressMilBus = Convert.ToInt32(sa_w[0]);
                                        wordMilBus = sa_w[1];
                                        msgTypeMilBus = icd.Reg_SA_Label.Substring(0, 2);
                                        cmdWord1MilBus = icd.source;
                                        //if (subAddressMilBus == this.Sub_Address && msgTypeMilBus == this.Message_Type.Substring(0, 2) && wordMilBus == (Convert.ToString(recword + 1)))
                                        if (subAddressMilBus == this.Sub_Address && msgTypeMilBus == this.Message_Type.Substring(0, 2) && (this.CMD_Word_1.Contains(cmdWord1MilBus) || this.CMD_Word_2.Contains(cmdWord1MilBus)) && wordMilBus == (Convert.ToString(recword + 1)))
                                        {
                                            string t1 = Convert.ToString(Raw_Data[0], 2).PadLeft(8, '0');
                                            string t2 = Convert.ToString(Raw_Data[1], 2).PadLeft(8, '0');
                                            string t3 = Convert.ToString(Raw_Data[2], 2).PadLeft(8, '0');
                                            string t4 = Convert.ToString(Raw_Data[3], 2).PadLeft(8, '0');
                                            string bitData = t1 + t2 + t3 + t4;
                                            //string bitData = t4 + t3 + t2 + t1;
                                            string temp = "";
                                            for (int k = 0; k < icd.width; k++)
                                            {
                                                //temp += bitData[(bitData.Length - icd.startBit - icd.width) + k];
                                                temp += bitData[(icd.startBit) + k];
                                            }
                                            string displayBitData = "";
                                            icd.Hexdata = Convert.ToInt32(temp, 2).ToString("X");
                                            icd.Dec_data = Convert.ToInt32(temp, 2).ToString();
                                            currentMinValMilBus.Add(icd.minVal);
                                            currentMaxValMilBus.Add(icd.maxVal);
                                            currrentSourceMilBus.Add(icd.source);
                                            currentDestinationMilBus.Add(icd.destination);
                                            currentReg_SA_LabelMilBus.Add(icd.reg_sa_label);
                                            currentEncodingMilBus.Add(icd.encoding);
                                            currentMsbMilBus.Add(icd.msb);
                                            currentLabelDescriptionMilBus.Add(icd.description);
                                            int startIndex = (icd.startBit);
                                            int endIndex = ((icd.startBit) + icd.width);
                                            for (int j = 1; j < 32; j++)
                                            {
                                                if (j < endIndex && j >= startIndex)
                                                {
                                                    displayBitData += bitData[j];
                                                }
                                                else
                                                {
                                                    displayBitData += " ";
                                                }
                                            }
                                            displayBitData += " ";
                                            icd.bit_32 = displayBitData.Substring(31, 1);
                                            icd.bit_31 = displayBitData.Substring(30, 1);
                                            icd.bit_30 = displayBitData.Substring(29, 1);
                                            icd.bit_29 = displayBitData.Substring(28, 1);
                                            icd.bit_28 = displayBitData.Substring(27, 1);
                                            icd.bit_27 = displayBitData.Substring(26, 1);
                                            icd.bit_26 = displayBitData.Substring(25, 1);
                                            icd.bit_25 = displayBitData.Substring(24, 1);
                                            icd.bit_24 = displayBitData.Substring(23, 1);
                                            icd.bit_23 = displayBitData.Substring(22, 1);
                                            icd.bit_22 = displayBitData.Substring(21, 1);
                                            icd.bit_21 = displayBitData.Substring(20, 1);
                                            icd.bit_20 = displayBitData.Substring(19, 1);
                                            icd.bit_19 = displayBitData.Substring(18, 1);
                                            icd.bit_18 = displayBitData.Substring(17, 1);
                                            icd.bit_17 = displayBitData.Substring(16, 1);
                                            icd.bit_16 = displayBitData.Substring(15, 1);
                                            icd.bit_15 = displayBitData.Substring(14, 1);
                                            icd.bit_14 = displayBitData.Substring(13, 1);
                                            icd.bit_13 = displayBitData.Substring(12, 1);
                                            icd.bit_12 = displayBitData.Substring(11, 1);
                                            icd.bit_11 = displayBitData.Substring(10, 1);
                                            icd.bit_10 = displayBitData.Substring(9, 1);
                                            icd.bit_9 = displayBitData.Substring(8, 1);
                                            icd.bit_8 = displayBitData.Substring(7, 1);
                                            icd.bit_7 = displayBitData.Substring(6, 1);
                                            icd.bit_6 = displayBitData.Substring(5, 1);
                                            icd.bit_5 = displayBitData.Substring(4, 1);
                                            icd.bit_4 = displayBitData.Substring(3, 1);
                                            icd.bit_3 = displayBitData.Substring(2, 1);
                                            icd.bit_2 = displayBitData.Substring(1, 1);
                                            icd.bit_1 = displayBitData.Substring(0, 1);

                                            decodedValue.Add(icd);

                                        }
                                    }
                                }
                            }
                            else
                            {
                                foreach (MilbusICD icd in Start_Analysis_Page.icdList_MilBusRaw)
                                {
                                    if (icd.Reg_SA_Label == "-1")
                                    {
                                        wordMilBus = icd.Reg_SA_Label;
                                        if (words_raw[i] != "" && words_raw[i] != " ")
                                        {
                                            string t1 = Convert.ToString(Raw_Data[0], 2).PadLeft(8, '0');
                                            string t2 = Convert.ToString(Raw_Data[1], 2).PadLeft(8, '0');
                                            string t3 = Convert.ToString(Raw_Data[2], 2).PadLeft(8, '0');
                                            string t4 = Convert.ToString(Raw_Data[3], 2).PadLeft(8, '0');
                                            string bitData = t1 + t2 + t3 + t4;
                                            //string bitData = t4 + t3 + t2 + t1;
                                            string temp = "";
                                            for (int k = 0; k < icd.width; k++)
                                            {
                                                //temp += bitData[(bitData.Length - icd.startBit - icd.width) + k];
                                                temp += bitData[(icd.startBit) + k];
                                            }
                                            string displayBitData = "";


                                            icd.Hexdata = Convert.ToInt32(temp, 2).ToString("X");
                                            icd.Dec_data = Convert.ToInt32(temp, 2).ToString();
                                            currentMinValMilBus.Add(icd.minVal);
                                            currentMaxValMilBus.Add(icd.maxVal);
                                            currrentSourceMilBus.Add(icd.source);
                                            currentDestinationMilBus.Add(icd.destination);
                                            currentReg_SA_LabelMilBus.Add(icd.reg_sa_label);
                                            currentEncodingMilBus.Add(icd.encoding);
                                            currentMsbMilBus.Add(icd.msb);
                                            currentLabelDescriptionMilBus.Add(icd.description);
                                            int startIndex = (icd.startBit);
                                            int endIndex = ((icd.startBit) + icd.width);

                                            for (int j = 1; j < 32; j++)
                                            {
                                                if (j < endIndex && j >= startIndex)
                                                {
                                                    displayBitData += bitData[j];
                                                }
                                                else
                                                {
                                                    displayBitData += " ";
                                                }
                                            }
                                            displayBitData += " ";
                                            icd.bit_32 = displayBitData.Substring(31, 1);
                                            icd.bit_31 = displayBitData.Substring(30, 1);
                                            icd.bit_30 = displayBitData.Substring(29, 1);
                                            icd.bit_29 = displayBitData.Substring(28, 1);
                                            icd.bit_28 = displayBitData.Substring(27, 1);
                                            icd.bit_27 = displayBitData.Substring(26, 1);
                                            icd.bit_26 = displayBitData.Substring(25, 1);
                                            icd.bit_25 = displayBitData.Substring(24, 1);
                                            icd.bit_24 = displayBitData.Substring(23, 1);
                                            icd.bit_23 = displayBitData.Substring(22, 1);
                                            icd.bit_22 = displayBitData.Substring(21, 1);
                                            icd.bit_21 = displayBitData.Substring(20, 1);
                                            icd.bit_20 = displayBitData.Substring(19, 1);
                                            icd.bit_19 = displayBitData.Substring(18, 1);
                                            icd.bit_18 = displayBitData.Substring(17, 1);
                                            icd.bit_17 = displayBitData.Substring(16, 1);
                                            icd.bit_16 = displayBitData.Substring(15, 1);
                                            icd.bit_15 = displayBitData.Substring(14, 1);
                                            icd.bit_14 = displayBitData.Substring(13, 1);
                                            icd.bit_13 = displayBitData.Substring(12, 1);
                                            icd.bit_12 = displayBitData.Substring(11, 1);
                                            icd.bit_11 = displayBitData.Substring(10, 1);
                                            icd.bit_10 = displayBitData.Substring(9, 1);
                                            icd.bit_9 = displayBitData.Substring(8, 1);
                                            icd.bit_8 = displayBitData.Substring(7, 1);
                                            icd.bit_7 = displayBitData.Substring(6, 1);
                                            icd.bit_6 = displayBitData.Substring(5, 1);
                                            icd.bit_5 = displayBitData.Substring(4, 1);
                                            icd.bit_4 = displayBitData.Substring(3, 1);
                                            icd.bit_3 = displayBitData.Substring(2, 1);
                                            icd.bit_2 = displayBitData.Substring(1, 1);
                                            icd.bit_1 = displayBitData.Substring(0, 1);

                                            decodedValue.Add(new MilbusICD(icd));

                                        }
                                    }

                                }
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < 31; i++)
                    {
                        //if (words[i].Length < 8)
                        {
                            int recword = i;
                            string revWordValue = words[recword];

                            //int startbit;
                            //string word = revWordValue.PadLeft(13, '0');
                            words[i] = revWordValue.PadLeft(5, '0').PadRight(8, '0');
                            byte[] Raw_Data = new byte[] { Convert.ToByte(words[i].Substring(0, 2), 16), Convert.ToByte(words[i].Substring(2, 2), 16), Convert.ToByte(words[i].Substring(4, 2), 16), Convert.ToByte(words[i].Substring(6, 2), 16) };

                            if (!string.IsNullOrWhiteSpace(this.CMD_Word_2))
                            {
                                cmdword2MilBus = MilbusICD.milCmdWords.Contains(this.CMD_Word_2.Substring(6, 10));
                            }
                            else
                            {
                                cmdword2MilBus = false;
                            }
                            if ((MilbusICD.milCmdWords.Contains(this.CMD_Word_1.Substring(5, 10)) || cmdword2MilBus))
                            // if ((MilbusICD.milCmdWords.Contains(this.CMD_Word_1.Substring(5, 10)) || cmdword2MilBus))
                            {
                                foreach (MilbusICD icd in Start_Analysis_Page.icdList_MilBusRaw)
                                {
                                    if (icd.Reg_SA_Label != "-1")
                                    {
                                        currentSourceDestinationMilBus = icd.source + "-" + icd.destination;
                                        this.sour_dest = currentSourceDestinationMilBus;
                                        msgTypeMilBus = icd.Reg_SA_Label.Substring(0, 2);
                                        var sa_w = (icd.Reg_SA_Label.Substring(7, (icd.Reg_SA_Label.Length - 7))).ToLower().Split('w');
                                        subAddressMilBus = Convert.ToInt32(sa_w[0]);
                                        wordMilBus = sa_w[1];
                                        //wordMilBus = icd.Reg_SA_Label.Substring(9, 1);
                                        string subWord = icd.Reg_SA_Label;
                                        string wordLength;
                                        cmdWord1MilBus = icd.source;
                                        // if (subAddressMilBus == this.Sub_Address && msgTypeMilBus == this.Message_Type.Substring(0, 2) && wordMilBus == (Convert.ToString(recword + 1)))
                                        if (subAddressMilBus == this.Sub_Address && msgTypeMilBus == this.Message_Type.Substring(0, 2) && (this.CMD_Word_1.Contains(cmdWord1MilBus) || this.CMD_Word_2.Contains(cmdWord1MilBus)) && wordMilBus == (Convert.ToString(recword + 1)))

                                        {
                                            if (MilBus_Decode_Window.wordsGridList[MilBus_Decode_Window.wordGridIndex].Name.Length > 10)
                                            {
                                                wordLength = MilBus_Decode_Window.wordsGridList[MilBus_Decode_Window.wordGridIndex].Name.Substring(9, 2);
                                            }
                                            else
                                            {
                                                wordLength = MilBus_Decode_Window.wordsGridList[MilBus_Decode_Window.wordGridIndex].Name.Substring(9, 1);
                                            }
                                            if (subWord == MilBus_Decode_Window.wordsGridList[MilBus_Decode_Window.wordGridIndex].Name || wordMilBus == wordLength)
                                            {
                                                string t1 = Convert.ToString(Raw_Data[0], 2).PadLeft(8, '0');
                                                string t2 = Convert.ToString(Raw_Data[1], 2).PadLeft(8, '0');
                                                string t3 = Convert.ToString(Raw_Data[2], 2).PadLeft(8, '0');
                                                string t4 = Convert.ToString(Raw_Data[3], 2).PadLeft(8, '0');
                                                string bitData = t1 + t2 + t3 + t4;
                                                //string bitData = t4 + t3 + t2 + t1;
                                                string temp = "";
                                                for (int k = 0; k < icd.width; k++)
                                                {
                                                    //temp += bitData[(bitData.Length - icd.startBit - icd.width) + k];
                                                    temp += bitData[(icd.startBit) + k];
                                                }
                                                string displayBitData = "";
                                                icd.Hexdata = Convert.ToInt32(temp, 2).ToString("X");
                                                icd.Dec_data = Convert.ToInt32(temp, 2).ToString();
                                                currentMinValMilBus.Add(icd.minVal);
                                                currentMaxValMilBus.Add(icd.maxVal);
                                                currrentSourceMilBus.Add(icd.source);
                                                currentDestinationMilBus.Add(icd.destination);
                                                currentReg_SA_LabelMilBus.Add(icd.reg_sa_label);
                                                currentEncodingMilBus.Add(icd.encoding);
                                                currentMsbMilBus.Add(icd.msb);
                                                currentLabelDescriptionMilBus.Add(icd.description);
                                                int startIndex = (icd.startBit);
                                                int endIndex = ((icd.startBit) + icd.width);
                                                for (int j = 1; j < 32; j++)
                                                {
                                                    if (j < endIndex && j >= startIndex)
                                                    {
                                                        displayBitData += bitData[j];
                                                    }
                                                    else
                                                    {
                                                        displayBitData += " ";
                                                    }
                                                }
                                                displayBitData += " ";
                                                icd.bit_32 = displayBitData.Substring(31, 1);
                                                icd.bit_31 = displayBitData.Substring(30, 1);
                                                icd.bit_30 = displayBitData.Substring(29, 1);
                                                icd.bit_29 = displayBitData.Substring(28, 1);
                                                icd.bit_28 = displayBitData.Substring(27, 1);
                                                icd.bit_27 = displayBitData.Substring(26, 1);
                                                icd.bit_26 = displayBitData.Substring(25, 1);
                                                icd.bit_25 = displayBitData.Substring(24, 1);
                                                icd.bit_24 = displayBitData.Substring(23, 1);
                                                icd.bit_23 = displayBitData.Substring(22, 1);
                                                icd.bit_22 = displayBitData.Substring(21, 1);
                                                icd.bit_21 = displayBitData.Substring(20, 1);
                                                icd.bit_20 = displayBitData.Substring(19, 1);
                                                icd.bit_19 = displayBitData.Substring(18, 1);
                                                icd.bit_18 = displayBitData.Substring(17, 1);
                                                icd.bit_17 = displayBitData.Substring(16, 1);
                                                icd.bit_16 = displayBitData.Substring(15, 1);
                                                icd.bit_15 = displayBitData.Substring(14, 1);
                                                icd.bit_14 = displayBitData.Substring(13, 1);
                                                icd.bit_13 = displayBitData.Substring(12, 1);
                                                icd.bit_12 = displayBitData.Substring(11, 1);
                                                icd.bit_11 = displayBitData.Substring(10, 1);
                                                icd.bit_10 = displayBitData.Substring(9, 1);
                                                icd.bit_9 = displayBitData.Substring(8, 1);
                                                icd.bit_8 = displayBitData.Substring(7, 1);
                                                icd.bit_7 = displayBitData.Substring(6, 1);
                                                icd.bit_6 = displayBitData.Substring(5, 1);
                                                icd.bit_5 = displayBitData.Substring(4, 1);
                                                icd.bit_4 = displayBitData.Substring(3, 1);
                                                icd.bit_3 = displayBitData.Substring(2, 1);
                                                icd.bit_2 = displayBitData.Substring(1, 1);
                                                icd.bit_1 = displayBitData.Substring(0, 1);

                                                decodedValue.Add(new MilbusICD(icd));
                                            }

                                        }

                                    }
                                }
                            }
                            else
                            {

                                foreach (MilbusICD icd in Start_Analysis_Page.icdList_MilBusRaw)
                                {
                                    revWordValue = words_raw[MilBus_Decode_Window.wordGridIndex];

                                    //int startbit;
                                    //string word = revWordValue.PadLeft(13, '0');
                                    if (!string.IsNullOrWhiteSpace(words_raw[MilBus_Decode_Window.wordGridIndex]))
                                    {
                                        words_raw[MilBus_Decode_Window.wordGridIndex] = revWordValue.PadLeft(5, '0').PadRight(8, '0');
                                        Raw_Data = new byte[] { Convert.ToByte(words_raw[MilBus_Decode_Window.wordGridIndex].Substring(0, 2), 16), Convert.ToByte(words_raw[MilBus_Decode_Window.wordGridIndex].Substring(2, 2), 16), Convert.ToByte(words_raw[MilBus_Decode_Window.wordGridIndex].Substring(4, 2), 16), Convert.ToByte(words_raw[MilBus_Decode_Window.wordGridIndex].Substring(6, 2), 16) };

                                    }

                                    if (icd.Reg_SA_Label == "-1")
                                    {

                                        if (icd.Reg_SA_Label.Length > 1)
                                        {
                                            wordMilBus = icd.Reg_SA_Label;
                                        }
                                        else
                                        {
                                            wordMilBus = icd.Reg_SA_Label;
                                        }
                                        ////wordMilBus = icd.Reg_SA_Label.Substring(9, 1);
                                        string subWord = icd.Reg_SA_Label;
                                        string wordLength;
                                        {
                                            if (MilBus_Decode_Window.wordsGridList[MilBus_Decode_Window.wordGridIndex].Name.Length > 1)
                                            {
                                                wordLength = MilBus_Decode_Window.wordsGridList[MilBus_Decode_Window.wordGridIndex].Name;
                                            }
                                            else
                                            {
                                                wordLength = MilBus_Decode_Window.wordsGridList[MilBus_Decode_Window.wordGridIndex].Name;
                                            }
                                            if ((subWord == MilBus_Decode_Window.wordsGridList[MilBus_Decode_Window.wordGridIndex].Name || wordMilBus == wordLength) && (!string.IsNullOrWhiteSpace(MilBus_Decode_Window.wordsGridList[MilBus_Decode_Window.wordGridIndex].Data)))
                                            {
                                                string t1 = Convert.ToString(Raw_Data[0], 2).PadLeft(8, '0');
                                                string t2 = Convert.ToString(Raw_Data[1], 2).PadLeft(8, '0');
                                                string t3 = Convert.ToString(Raw_Data[2], 2).PadLeft(8, '0');
                                                string t4 = Convert.ToString(Raw_Data[3], 2).PadLeft(8, '0');
                                                string bitData = t1 + t2 + t3 + t4;
                                                //string bitData = t4 + t3 + t2 + t1;
                                                string temp = "";
                                                for (int k = 0; k < icd.width; k++)
                                                {
                                                    //temp += bitData[(bitData.Length - icd.startBit - icd.width) + k];
                                                    temp += bitData[(icd.startBit) + k];
                                                }
                                                string displayBitData = "";
                                                icd.Hexdata = Convert.ToInt32(temp, 2).ToString("X");
                                                icd.Dec_data = Convert.ToInt32(temp, 2).ToString();
                                                currentMinValMilBus.Add(icd.minVal);
                                                currentMaxValMilBus.Add(icd.maxVal);
                                                currrentSourceMilBus.Add(icd.source);
                                                currentDestinationMilBus.Add(icd.destination);
                                                currentReg_SA_LabelMilBus.Add(icd.reg_sa_label);
                                                currentEncodingMilBus.Add(icd.encoding);
                                                currentMsbMilBus.Add(icd.msb);
                                                currentLabelDescriptionMilBus.Add(icd.description);
                                                int startIndex = (icd.startBit);
                                                int endIndex = ((icd.startBit) + icd.width);
                                                for (int j = 1; j < 32; j++)
                                                {
                                                    if (j < endIndex && j >= startIndex)
                                                    {
                                                        displayBitData += bitData[j];
                                                    }
                                                    else
                                                    {
                                                        displayBitData += " ";
                                                    }
                                                }
                                                displayBitData += " ";
                                                icd.bit_32 = displayBitData.Substring(31, 1);
                                                icd.bit_31 = displayBitData.Substring(30, 1);
                                                icd.bit_30 = displayBitData.Substring(29, 1);
                                                icd.bit_29 = displayBitData.Substring(28, 1);
                                                icd.bit_28 = displayBitData.Substring(27, 1);
                                                icd.bit_27 = displayBitData.Substring(26, 1);
                                                icd.bit_26 = displayBitData.Substring(25, 1);
                                                icd.bit_25 = displayBitData.Substring(24, 1);
                                                icd.bit_24 = displayBitData.Substring(23, 1);
                                                icd.bit_23 = displayBitData.Substring(22, 1);
                                                icd.bit_22 = displayBitData.Substring(21, 1);
                                                icd.bit_21 = displayBitData.Substring(20, 1);
                                                icd.bit_20 = displayBitData.Substring(19, 1);
                                                icd.bit_19 = displayBitData.Substring(18, 1);
                                                icd.bit_18 = displayBitData.Substring(17, 1);
                                                icd.bit_17 = displayBitData.Substring(16, 1);
                                                icd.bit_16 = displayBitData.Substring(15, 1);
                                                icd.bit_15 = displayBitData.Substring(14, 1);
                                                icd.bit_14 = displayBitData.Substring(13, 1);
                                                icd.bit_13 = displayBitData.Substring(12, 1);
                                                icd.bit_12 = displayBitData.Substring(11, 1);
                                                icd.bit_11 = displayBitData.Substring(10, 1);
                                                icd.bit_10 = displayBitData.Substring(9, 1);
                                                icd.bit_9 = displayBitData.Substring(8, 1);
                                                icd.bit_8 = displayBitData.Substring(7, 1);
                                                icd.bit_7 = displayBitData.Substring(6, 1);
                                                icd.bit_6 = displayBitData.Substring(5, 1);
                                                icd.bit_5 = displayBitData.Substring(4, 1);
                                                icd.bit_4 = displayBitData.Substring(3, 1);
                                                icd.bit_3 = displayBitData.Substring(2, 1);
                                                icd.bit_2 = displayBitData.Substring(1, 1);
                                                icd.bit_1 = displayBitData.Substring(0, 1);

                                                decodedValue.Add(new MilbusICD(icd));
                                            }
                                        }

                                    }
                                }
                                break;
                            }



                        }
                    }
                }

                return decodedValue;

            }

        }

        public static List<MilBus_Recorded_RawData> readMilBusRecordedData()
        {
            List<MilBus_Recorded_RawData> tempRecDatasList = new List<MilBus_Recorded_RawData>();

            {
                using (StreamReader reader = new StreamReader(SelectFileFromFolder.MilBusSelectedFilePath))
                {
                    //MilBus_Recorded_Data recData = new MilBus_Recorded_Data();
                    string line;

                    string header = reader.ReadLine();
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] temp_values = line.Trim().Split(',');
                        string[] values = new string[48];
                        int j = 0;
                        for (int i = 0; i < values.Length; i++)
                        {
                            if (i < temp_values.Length)
                            {
                                values[i] = temp_values[i];
                            }
                            else
                            {
                                values[i] = "";
                            }
                            if (i == 9)
                            {
                                // if (values[i] == "  ")
                                if (string.IsNullOrWhiteSpace(values[i]))
                                {
                                    values[i] = "-1";
                                }

                            }
                            if (i == 10)
                            {
                                //if (values[i] == "  ")
                                if (string.IsNullOrWhiteSpace(values[i]))
                                {
                                    values[i] = "-1";
                                }
                            }
                        }
                        MilBus_Recorded_RawData data = new MilBus_Recorded_RawData
                        {
                            SLNo = Convert.ToInt32(values[(int)MilBusRawICDHeaders.SlNo]),
                            Packet_Count = Convert.ToInt32(values[(int)MilBusRawICDHeaders.PacketCount]),
                            Time = values[(int)MilBusRawICDHeaders.Time].Trim(),
                            Message_Type = values[(int)MilBusRawICDHeaders.Message_Type].Trim(),
                            CMD_Word_1 = values[(int)MilBusRawICDHeaders.CMD_Word1].Trim(),
                            Sub_Address_1 = Convert.ToInt32(values[(int)MilBusRawICDHeaders.SUB_ADDR1]),
                            RT_Address_1 = Convert.ToInt32(values[(int)MilBusRawICDHeaders.RT_ADDR1]),
                            RT_Address_2 = Convert.ToInt32(values[(int)MilBusRawICDHeaders.RT_ADDR2]),
                            CMD_Word_2 = values[(int)MilBusRawICDHeaders.CMD_Word2],
                            Sub_Address_2 = Convert.ToInt32(values[(int)MilBusRawICDHeaders.SUB_ADDR2]),
                            word1 = values[(int)MilBusRawICDHeaders.Word0],
                            word2 = values[(int)MilBusRawICDHeaders.Word1],
                            word3 = values[(int)MilBusRawICDHeaders.Word2],
                            word4 = values[(int)MilBusRawICDHeaders.Word3],
                            word5 = values[(int)MilBusRawICDHeaders.Word4],
                            word6 = values[(int)MilBusRawICDHeaders.Word5],
                            word7 = values[(int)MilBusRawICDHeaders.Word6],
                            word8 = values[(int)MilBusRawICDHeaders.Word7],
                            word9 = values[(int)MilBusRawICDHeaders.Word8],
                            word10 = values[(int)MilBusRawICDHeaders.Word9],
                            word11 = values[(int)MilBusRawICDHeaders.Word10],
                            word12 = values[(int)MilBusRawICDHeaders.Word11],
                            word13 = values[(int)MilBusRawICDHeaders.Word12],
                            word14 = values[(int)MilBusRawICDHeaders.Word13],
                            word15 = values[(int)MilBusRawICDHeaders.Word14],
                            word16 = values[(int)MilBusRawICDHeaders.Word15],
                            word17 = values[(int)MilBusRawICDHeaders.Word16],
                            word18 = values[(int)MilBusRawICDHeaders.Word17],
                            word19 = values[(int)MilBusRawICDHeaders.Word18],
                            word20 = values[(int)MilBusRawICDHeaders.Word18],
                            word21 = values[(int)MilBusRawICDHeaders.Word20],
                            word22 = values[(int)MilBusRawICDHeaders.Word21],
                            word23 = values[(int)MilBusRawICDHeaders.Word22],
                            word24 = values[(int)MilBusRawICDHeaders.Word23],
                            word25 = values[(int)MilBusRawICDHeaders.Word24],
                            word26 = values[(int)MilBusRawICDHeaders.Word25],
                            word27 = values[(int)MilBusRawICDHeaders.Word26],
                            word28 = values[(int)MilBusRawICDHeaders.Word27],
                            word29 = values[(int)MilBusRawICDHeaders.Word28],
                            word30 = values[(int)MilBusRawICDHeaders.Word29],
                            word31 = values[(int)MilBusRawICDHeaders.Word30],
                            word32 = values[(int)MilBusRawICDHeaders.Word31]
                        };
                        // if(values.Length>15 && values.Length<49)
                        if (data.Sub_Address_2 != -1)
                        {
                            data.Sub_Address = data.Sub_Address_2;
                        }
                        else
                        {
                            data.Sub_Address = data.Sub_Address_1;
                        }
                        {
                            for (int i = 16; i < 48; i++)
                            {
                                if (values[i] == "" || values[i] == " ")
                                {
                                    data.words[j] = "0000";
                                    data.words_raw[j] = " ";
                                }
                                else
                                {
                                    data.words[j] = values[i].Trim().PadLeft(4, '0');
                                    data.words_raw[j] = values[i].Trim();
                                }
                                j++;
                            }
                        }
                        data.TimeStringToDoubleInternal();
                        tempRecDatasList.Add(data);

                    }
                }

            }

            return tempRecDatasList;
        }
        public static List<MilbusICD> readICDMilBus(string knownFilePath, string UnknownFilePath)
        {
            List<MilbusICD> tempIcdList = new List<MilbusICD>();
            string tempMinVal;
            foreach (var line in File.ReadLines(knownFilePath))
            {
                string[] trimedLine = line.Trim().Split(',');
                if ((trimedLine[(int)ParameterICDSchema.INTERFACE] == "MILBUS_TX" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "MILBUS_RX") && trimedLine[(int)ParameterICDSchema.START_BIT] != "NA" && trimedLine[(int)ParameterICDSchema.WIDTH] != "NA")
                {
                    string Label = trimedLine[4].Substring(0, 2);
                    if ((trimedLine[(int)ParameterICDSchema.MINVAL]) == "NA")
                    {
                        tempMinVal = "0";
                    }
                    else
                    {
                        tempMinVal = trimedLine[(int)ParameterICDSchema.MINVAL];
                    }
                    tempIcdList.Add(new MilbusICD(trimedLine[(int)ParameterICDSchema.PARAMETERS], trimedLine[(int)ParameterICDSchema.SOURCE], trimedLine[(int)ParameterICDSchema.DESTINATION], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.REG_SA_LABEL], tempMinVal, trimedLine[(int)ParameterICDSchema.MAXVAL], trimedLine[(int)ParameterICDSchema.MSB], trimedLine[(int)ParameterICDSchema.DESCRIPTION], (trimedLine[(int)ParameterICDSchema.DEFVAL])));

                }
            }
            foreach (var line in File.ReadLines(UnknownFilePath))
            {
                string[] trimedLine = line.Trim().Split(',');
                if ((trimedLine[(int)ParameterICDSchema.INTERFACE] == "MILBUS_RX") && trimedLine[(int)ParameterICDSchema.START_BIT] != "NA" && trimedLine[(int)ParameterICDSchema.WIDTH] != "NA")
                {
                    string Label = trimedLine[4].Substring(0, 2);
                    if ((trimedLine[(int)ParameterICDSchema.MINVAL]) == "NA")
                    {
                        tempMinVal = "0";
                    }
                    else
                    {
                        tempMinVal = trimedLine[(int)ParameterICDSchema.MINVAL];
                    }
                    tempIcdList.Add(new MilbusICD(trimedLine[(int)ParameterICDSchema.PARAMETERS], trimedLine[(int)ParameterICDSchema.SOURCE], trimedLine[(int)ParameterICDSchema.DESTINATION], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.REG_SA_LABEL], tempMinVal, trimedLine[(int)ParameterICDSchema.MAXVAL], trimedLine[(int)ParameterICDSchema.MSB], trimedLine[(int)ParameterICDSchema.DESCRIPTION], (trimedLine[(int)ParameterICDSchema.DEFVAL])));

                }
            }
            return tempIcdList;
        }

        /**********************************************MILBUS ENGINEERING******************************************************/
        public class MilBus_Recorded_DataEng
        {
            public int SLNo { get; set; }
            public int Packet_Count { get; set; }
            public string Time { get; set; }
            public string Message_Type { get; set; }
            public string CMD_Word_1 { get; set; }
            public int RT_Address_1 { get; set; }
            public double Time_double { get; set; }


            public void TimeStringToDoubleInternal()
            {

                this.Time_double = Start_Analysis_Page.TimeStringToDouble(this.Time);

            }
            public string CMD_Word_2 { get; set; }
            public int RT_Address_2 { get; set; }
            public int Sub_Address_1 { get; set; }
            public int Sub_Address_2 { get; set; }

            public int Sub_Address;
            public string sour_dest { get; set; }

            public string[] words;
            public string[] words_raw;

            public string word1 { get; set; }
            public string word2 { get; set; }
            public string word3 { get; set; }
            public string word4 { get; set; }
            public string word5 { get; set; }
            public string word6 { get; set; }
            public string word7 { get; set; }
            public string word8 { get; set; }
            public string word9 { get; set; }
            public string word10 { get; set; }
            public string word11 { get; set; }
            public string word12 { get; set; }
            public string word13 { get; set; }
            public string word14 { get; set; }
            public string word15 { get; set; }
            public string word16 { get; set; }
            public string word17 { get; set; }
            public string word18 { get; set; }
            public string word19 { get; set; }
            public string word20 { get; set; }
            public string word21 { get; set; }
            public string word22 { get; set; }
            public string word23 { get; set; }
            public string word24 { get; set; }
            public string word25 { get; set; }
            public string word26 { get; set; }
            public string word27 { get; set; }
            public string word28 { get; set; }
            public string word29 { get; set; }
            public string word30 { get; set; }
            public string word31 { get; set; }
            public string word32 { get; set; }

            public string recordedLabelTemp;

            public bool hasEvent { get; set; }
            public string EventText { get; set; }
            public MilBus_Recorded_DataEng()
            {
                words = new string[32];
                words_raw = new string[32];

            }

            public MilBus_Recorded_DataEng(int slno, int packetcount, string time, string msgType, string cmdWord, string rtAddress, int subaddress, string[] word)
            {
                this.SLNo = Convert.ToInt32(slno);
                this.Packet_Count = Convert.ToInt32(packetcount);
                this.Time = time.Trim();
                this.Message_Type = msgType.Trim();
                this.CMD_Word_1 = cmdWord.Trim();
                this.RT_Address_1 = Convert.ToInt32(rtAddress.Trim());
                this.Sub_Address_1 = (subaddress);
                this.words = word;
                this.words_raw = word;
                List<string> wordCount = new List<string>();
                //here words should be traversed and should be filled
                for (int i = 0; i < 31; i++)
                {
                    if (words[i].Length < 8)
                    {
                        words[i] = words[i].PadLeft(8, '0');
                        byte[] Raw_Data = new byte[] { Convert.ToByte(words[i].Substring(0, 2), 16), Convert.ToByte(words[i].Substring(2, 2), 16), Convert.ToByte(words[i].Substring(4, 2), 16), Convert.ToByte(words[i].Substring(6, 2), 16) };
                    }
                }
            }
            public Dictionary<string, MilBusICDEng> decodeMilBusEng()
            {
                decodedValueMilBusEng = new Dictionary<string, MilBusICDEng>() { };

                for (int i = 0; i < 31; i++)
                {
                    //if (words[i].Length < 8)
                    {
                        int recword = i;
                        string revWordValue = words[recword];
                        // string recordedLabelTemp = "";
                        //int startbit;
                        //string word = revWordValue.PadLeft(13, '0');
                        words[i] = revWordValue.PadLeft(5, '0').PadRight(8, '0');
                        byte[] Raw_Data = new byte[] { Convert.ToByte(words[i].Substring(0, 2), 16), Convert.ToByte(words[i].Substring(2, 2), 16), Convert.ToByte(words[i].Substring(4, 2), 16), Convert.ToByte(words[i].Substring(6, 2), 16) };

                        foreach (MilBusICDEng icd in Start_Analysis_Page.icdList_MilBusEng)
                        {
                            if (icd.Label != "-1")
                            {
                                msgTypeMilBusEng = icd.Label.Substring(0, 2);
                                var sa_w = (icd.Label.Substring(7, (icd.Label.Length - 7))).ToLower().Split('w');
                                subAddressMilBusEng = Convert.ToInt32(sa_w[0]);
                                wordMilBusEng = sa_w[1];
                                recordedLabelTemp = icd.Label;
                                cmdWord1MilBusEng = icd.source;
                                if (subAddressMilBusEng == this.Sub_Address && msgTypeMilBusEng == this.Message_Type.Substring(0, 2) && (this.CMD_Word_1.Contains(cmdWord1MilBusEng) || this.CMD_Word_2.Contains(cmdWord1MilBusEng)) && wordMilBusEng == (Convert.ToString(recword + 1)))
                                {
                                    string t1 = Convert.ToString(Raw_Data[0], 2).PadLeft(8, '0');
                                    string t2 = Convert.ToString(Raw_Data[1], 2).PadLeft(8, '0');
                                    string t3 = Convert.ToString(Raw_Data[2], 2).PadLeft(8, '0');
                                    string t4 = Convert.ToString(Raw_Data[3], 2).PadLeft(8, '0');
                                    string bitData = t1 + t2 + t3 + t4;
                                    //string bitData = t4 + t3 + t2 + t1;
                                    string temp = "";
                                    for (int k = 0; k < icd.width; k++)
                                    {
                                        //temp += bitData[(bitData.Length - icd.startBit - icd.width) + k];
                                        temp += bitData[(icd.startBit) + k];
                                    }

                                    icd.Hexdata = Convert.ToInt32(temp, 2).ToString("X");
                                    icd.Dec_data = Convert.ToInt32(temp, 2).ToString();

                                    decodedValueMilBusEng[icd.dictKey] = (icd);
                                }
                            }

                        }

                    }
                }

                return decodedValueMilBusEng;

            }

        }
        public static List<MilBus_Recorded_DataEng> readMilBusRecordedDataEng()
        {
            List<MilBus_Recorded_DataEng> tempRecDatasListMilBusEng = new List<MilBus_Recorded_DataEng>();
            using (StreamReader reader = new StreamReader(SelectFileFromFolder.MilBusSelectedFilePath))
            {
                //MilBus_Recorded_Data recData = new MilBus_Recorded_Data();
                string line;

                string header = reader.ReadLine();
                while ((line = reader.ReadLine()) != null)
                {
                    string[] temp_values = line.Trim().Split(',');
                    string[] values = new string[48];
                    int j = 0;
                    for (int i = 0; i < values.Length; i++)
                    {
                        if (i < temp_values.Length)
                        {
                            values[i] = temp_values[i];
                        }
                        else
                        {
                            values[i] = "";
                        }
                        if (i == 9)
                        {
                            // if (values[i] == "  ")
                            if (string.IsNullOrWhiteSpace(values[i]))
                            {
                                values[i] = "-1";
                            }

                        }
                        if (i == 10)
                        {
                            //if (values[i] == "  ")
                            if (string.IsNullOrWhiteSpace(values[i]))
                            {
                                values[i] = "-1";
                            }
                        }
                    }
                    MilBus_Recorded_DataEng data = new MilBus_Recorded_DataEng
                    {
                        SLNo = Convert.ToInt32(values[(int)MilBusRawICDHeaders.SlNo]),
                        Packet_Count = Convert.ToInt32(values[(int)MilBusRawICDHeaders.PacketCount]),
                        Time = values[(int)MilBusRawICDHeaders.Time].Trim(),
                        Message_Type = values[(int)MilBusRawICDHeaders.Message_Type].Trim(),
                        CMD_Word_1 = values[(int)MilBusRawICDHeaders.CMD_Word1].Trim(),
                        Sub_Address_1 = Convert.ToInt32(values[(int)MilBusRawICDHeaders.SUB_ADDR1]),
                        RT_Address_1 = Convert.ToInt32(values[(int)MilBusRawICDHeaders.RT_ADDR1]),
                        RT_Address_2 = Convert.ToInt32(values[(int)MilBusRawICDHeaders.RT_ADDR2]),
                        CMD_Word_2 = values[(int)MilBusRawICDHeaders.CMD_Word2],
                        Sub_Address_2 = Convert.ToInt32(values[(int)MilBusRawICDHeaders.SUB_ADDR2]),
                        word1 = values[(int)MilBusRawICDHeaders.Word0],
                        word2 = values[(int)MilBusRawICDHeaders.Word1],
                        word3 = values[(int)MilBusRawICDHeaders.Word2],
                        word4 = values[(int)MilBusRawICDHeaders.Word3],
                        word5 = values[(int)MilBusRawICDHeaders.Word4],
                        word6 = values[(int)MilBusRawICDHeaders.Word5],
                        word7 = values[(int)MilBusRawICDHeaders.Word6],
                        word8 = values[(int)MilBusRawICDHeaders.Word7],
                        word9 = values[(int)MilBusRawICDHeaders.Word8],
                        word10 = values[(int)MilBusRawICDHeaders.Word9],
                        word11 = values[(int)MilBusRawICDHeaders.Word10],
                        word12 = values[(int)MilBusRawICDHeaders.Word11],
                        word13 = values[(int)MilBusRawICDHeaders.Word12],
                        word14 = values[(int)MilBusRawICDHeaders.Word13],
                        word15 = values[(int)MilBusRawICDHeaders.Word14],
                        word16 = values[(int)MilBusRawICDHeaders.Word15],
                        word17 = values[(int)MilBusRawICDHeaders.Word16],
                        word18 = values[(int)MilBusRawICDHeaders.Word17],
                        word19 = values[(int)MilBusRawICDHeaders.Word18],
                        word20 = values[(int)MilBusRawICDHeaders.Word18],
                        word21 = values[(int)MilBusRawICDHeaders.Word20],
                        word22 = values[(int)MilBusRawICDHeaders.Word21],
                        word23 = values[(int)MilBusRawICDHeaders.Word22],
                        word24 = values[(int)MilBusRawICDHeaders.Word23],
                        word25 = values[(int)MilBusRawICDHeaders.Word24],
                        word26 = values[(int)MilBusRawICDHeaders.Word25],
                        word27 = values[(int)MilBusRawICDHeaders.Word26],
                        word28 = values[(int)MilBusRawICDHeaders.Word27],
                        word29 = values[(int)MilBusRawICDHeaders.Word28],
                        word30 = values[(int)MilBusRawICDHeaders.Word29],
                        word31 = values[(int)MilBusRawICDHeaders.Word30],
                        word32 = values[(int)MilBusRawICDHeaders.Word31]
                    };
                    // if(values.Length>15 && values.Length<49)

                    if (data.Sub_Address_2 != -1)
                    {
                        data.Sub_Address = data.Sub_Address_2;
                    }
                    else
                    {
                        data.Sub_Address = data.Sub_Address_1;
                    }
                    {
                        for (int i = 16; i < 48; i++)
                        {
                            if (values[i] == "" || values[i] == " ")
                            {
                                data.words[j] = "0000";
                                data.words_raw[j] = " ";
                            }
                            else
                            {
                                data.words[j] = values[i].Trim().PadLeft(4, '0');
                                data.words_raw[j] = values[i].Trim();
                            }
                            j++;
                        }
                    }
                    data.TimeStringToDoubleInternal();
                    tempRecDatasListMilBusEng.Add(data);
                }
            }
            return tempRecDatasListMilBusEng;
        }

        public static List<string> getArincRecLabel()
        {
            string label = "";
            List<string> tempRecordedLabelMilBusEng = new List<string>();
            foreach (MilBus_Recorded_DataEng recData in Start_Analysis_Page.recList_MilBusEng)
            {
                label = recData.Message_Type.Substring(0, 2) + "" + recData.Message_Type.Substring(6, 2) + "_" + "SA" + "" + recData.Sub_Address;
                tempRecordedLabelMilBusEng.Add(label);
            }
            return tempRecordedLabelMilBusEng;
        }
        public static List<MilBusICDEng> readIcdFilterMilBusEng(string filePath)
        {
            List<MilBusICDEng> tempIcdListMilBusEng = new List<MilBusICDEng>();
            string lsb;
            string minVal = "";
            int i = 1;
            int interfaceID = -1;
            foreach (var line in File.ReadLines(filePath))
            {
                if (!(line.StartsWith("#") || line.StartsWith("$")))
                {
                    string[] trimedLine = line.Trim().Split(',');
                    if ((trimedLine[(int)ParameterICDSchema.INTERFACE] == "MILBUS_TX" || trimedLine[(int)ParameterICDSchema.INTERFACE] == "MILBUS_RX") && trimedLine[(int)ParameterICDSchema.START_BIT] != "NA" && trimedLine[(int)ParameterICDSchema.WIDTH] != "NA")
                    {
                        if ((trimedLine[(int)ParameterICDSchema.MSB]) == "NA")
                        {
                            lsb = "1";
                        }
                        else
                        {

                            lsb = Convert.ToString((Convert.ToInt32(trimedLine[(int)ParameterICDSchema.MSB]) / (Math.Pow(2, (Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]) - 1)))));
                        }
                        if ((trimedLine[(int)ParameterICDSchema.MINVAL]) == "NA")
                        {
                            minVal = "0";
                        }
                        else
                        {
                            minVal = (trimedLine[(int)ParameterICDSchema.MINVAL]);
                        }
                        if ((trimedLine[(int)ParameterICDSchema.INTERFACE] == "MILBUS_TX"))
                        {
                            interfaceID = 8;
                        }
                        else if ((trimedLine[(int)ParameterICDSchema.INTERFACE] == "MILBUS_RX"))
                        {
                            interfaceID = 7;
                        }
                        else
                        {

                            minVal = trimedLine[(int)ParameterICDSchema.MINVAL];
                        }
                        tempIcdListMilBusEng.Add(new MilBusICDEng(i++, interfaceID, (trimedLine[(int)ParameterICDSchema.SID]), trimedLine[(int)ParameterICDSchema.PARAMETERS], trimedLine[(int)ParameterICDSchema.SOURCE], trimedLine[(int)ParameterICDSchema.DESTINATION], Convert.ToInt32(trimedLine[(int)ParameterICDSchema.START_BIT]), Convert.ToInt32(trimedLine[(int)ParameterICDSchema.WIDTH]), trimedLine[(int)ParameterICDSchema.REG_SA_LABEL], minVal, trimedLine[(int)ParameterICDSchema.MAXVAL], trimedLine[(int)ParameterICDSchema.MSB], trimedLine[(int)ParameterICDSchema.DESCRIPTION], trimedLine[(int)ParameterICDSchema.LSB]));

                    }
                }
            }
            return tempIcdListMilBusEng;
        }

    }
    public class MilbusICD
    {
        public static List<string> milCmdWords = new List<string>();
        public string paramName { get; set; }
        public int startBit { get; set; }
        public int width { get; set; }
        public string source { get; set; }
        public string DefaultVal { get; set; }
        public string destination { get; set; }
        public string Hexdata { get; set; }
        public string Dec_data { get; set; }
        public string minVal { get; set; }
        public string maxVal { get; set; }
        public string reg_sa_label { get; set; }
        public string encoding { get; set; }
        public string msb { get; set; }
        public string description { get; set; }
        public string Reg_SA_Label { get; set; }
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
        public MilbusICD()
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
        public MilbusICD(string paramName, string source, string destination, int fromBit, int toBit, string reg_sa_label, string minVal, string maxVal, string msb, string description, string defVal)
        {
            this.paramName = paramName.Trim();
            this.startBit = fromBit;
            this.width = toBit;
            this.Reg_SA_Label = reg_sa_label;
            this.source = source;
            this.destination = destination;
            this.encoding = encoding;
            this.msb = msb;
            this.description = description;
            this.minVal = minVal;
            this.maxVal = maxVal;
            this.DefaultVal = defVal;
            if (!milCmdWords.Contains(source))
            {
                milCmdWords.Add(source.Trim());
            }
        }
        public MilbusICD(MilbusICD milbus)
        {
            this.paramName = milbus.paramName.Trim();
            this.startBit = milbus.startBit;
            this.width = milbus.width;
            this.Reg_SA_Label = milbus.Reg_SA_Label;
            this.source = milbus.source;
            this.destination = milbus.destination;
            this.encoding = milbus.encoding;
            this.msb = milbus.msb;
            this.description = milbus.description;
            this.minVal = milbus.minVal;
            this.maxVal = milbus.maxVal;
            this.Hexdata = milbus.Hexdata;
            this.Dec_data = milbus.Dec_data;
            this.bit_32 = milbus.bit_32;
            this.bit_31 = milbus.bit_31;
            this.bit_30 = milbus.bit_30;
            this.bit_29 = milbus.bit_29;
            this.bit_28 = milbus.bit_28;
            this.bit_27 = milbus.bit_27;
            this.bit_26 = milbus.bit_26;
            this.bit_25 = milbus.bit_25;
            this.bit_24 = milbus.bit_24;
            this.bit_23 = milbus.bit_23;
            this.bit_22 = milbus.bit_22;
            this.bit_21 = milbus.bit_21;
            this.bit_20 = milbus.bit_20;
            this.bit_19 = milbus.bit_19;
            this.bit_18 = milbus.bit_18;
            this.bit_17 = milbus.bit_17;
            this.bit_16 = milbus.bit_16;
            this.bit_15 = milbus.bit_15;
            this.bit_14 = milbus.bit_14;
            this.bit_13 = milbus.bit_13;
            this.bit_12 = milbus.bit_12;
            this.bit_11 = milbus.bit_11;
            this.bit_10 = milbus.bit_10;
            this.bit_9 = milbus.bit_9;
            this.bit_8 = milbus.bit_8;
            this.bit_7 = milbus.bit_7;
            this.bit_6 = milbus.bit_6;
            this.bit_5 = milbus.bit_5;
            this.bit_4 = milbus.bit_4;
            this.bit_3 = milbus.bit_3;
            this.bit_2 = milbus.bit_2;
            this.bit_1 = milbus.bit_1;
        }

    }
    public class MilbusICDParmWordsRaw
    {
        public string Words { get; set; }
        public string Name { get; set; }
        public string Data { get; set; }
        public MilbusICDParmWordsRaw()
        {
            Words = "  ";
            Name = "  ";
            Data = "  ";
        }
        public MilbusICDParmWordsRaw(string word, string Name, string Data)
        {
            this.Words = word;
            this.Name = Name;
            this.Data = Data;
        }

    }
    public class MilBusICDEng
    {
        public int Sl_No { get; set; }
        public string SID { get; set; }
        public string paramName { get; set; }
        public string dictKey { get; set; }
        public int startBit { get; set; }
        public int width { get; set; }
        public string source { get; set; }
        public string A1_Size_milBus = "86";
        public string destination { get; set; }
        public string Hexdata { get; set; }
        public string Dec_data { get; set; }
        public string minVal { get; set; }
        public string maxVal { get; set; }
        public string reg_sa_label { get; set; }
        public string encoding { get; set; }
        public int InterfaceID { get; set; }
        public string DefaultVal { get; set; }

        public string msb { get; set; }
        public string description { get; set; }
        public string Label { get; set; }
        public string LSB { get; set; }
        public MilBusICDEng()
        {

        }
        public MilBusICDEng(int slno, int interfaceID, string sid, string paramName, string source, string destination, int fromBit, int toBit, string reg_sa_label, string minVal, string maxVal, string msb, string description, string lsb)
        {
            this.Sl_No = slno;
            this.InterfaceID = interfaceID;
            this.SID = sid;
            this.paramName = paramName.Trim();
            this.startBit = fromBit;
            this.width = toBit;
            this.Label = reg_sa_label;
            this.source = source;
            this.destination = destination;
            this.encoding = encoding;
            this.msb = msb;
            this.description = description;
            this.minVal = minVal;
            this.maxVal = maxVal;
            this.LSB = lsb;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.startBit + "-" + this.width;
        }

        public MilBusICDEng(string reg_sa_label, string paramName)
        {
            this.paramName = paramName.Trim();
            this.Label = reg_sa_label;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.startBit + "-" + this.width;
        }
        public MilBusICDEng(string label, string paramName, int startBit, int width, string lsb, string minVal)
        {
            this.Label = label;
            this.paramName = paramName.Trim();
            this.startBit = startBit;
            this.width = width;
            this.LSB = lsb;
            this.minVal = minVal;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.startBit + "-" + this.width;
        }

        public MilBusICDEng(string label, string paramName, int startBit, int width)
        {
            this.Label = label;
            this.paramName = paramName.Trim();
            this.startBit = startBit;
            this.width = width;
            this.source = source;
            this.dictKey = this.paramName + "|" + this.source + "-" + this.startBit + "-" + this.width;
        }
        public MilBusICDEng(MilBusICDEng param)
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
            this.dictKey = this.paramName + "|" + this.source + "-" + this.startBit + "-" + this.width;
        }

    }
    public class DataRowMilBusEng
    {
        public string Time { get; set; }
        public double Time_double { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
        public void TimeStringToDoubleInternal()
        {
            this.Time_double = Start_Analysis_Page.TimeStringToDouble(this.Time);

        }
        public DataRowMilBusEng()
        {
            Parameters = new Dictionary<string, string>();
        }

    }
}
