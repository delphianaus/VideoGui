using FirebirdSql.Data.FirebirdClient;
using Google.Apis.YouTube.v3.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using VideoGuiNetCore.Properties;

namespace VideoGui.Models
{
    public class ComplexJobList : INotifyPropertyChanged
    {
        private TimeSpan _StartPos, _Duration;
        private string _RTMP, _SOURCEPATH, _DestinationDirectory, _Filename, _FileExt, _FileNoEXt,
            _PosMode, _MultiFIle, _MultiSourceDir, _Title, _VideoInfo;
        private bool _IsXMLSource, _IsTwitchStream, _Is720p, _IsKeepSource, _IsAdobe, _IsTwitchValid,
               _Is4K, _Is5K, _IsMulti, _IsShorts, _Is1440p, _IsElapsed, _IsFileSource,
               _IsCutTrim, _IsEncodeTrim, _IsMuxed, _IsTwitchOut, _IsTwitchActive;
        private string _Id, _MuxData;
        private Nullable<DateTime> _TwitchSchedule;
        private int _IsCreateShorts = -1, _SourceFileIndex;


        public string Id { get => _Id; set { _Id = value; OnPropertyChanged(); } }
        public TimeSpan StartPos { get => _StartPos; set { _StartPos = value; OnPropertyChanged(); } }
        public TimeSpan Duration { get => _Duration; set { _Duration = value; OnPropertyChanged(); } }
        public string SourcePath{ get => _SOURCEPATH; set { _SOURCEPATH = value; OnPropertyChanged(); } }
        public string MuxData { get => _MuxData; set { _MuxData = value; OnPropertyChanged(); } }
        public string DestinationDirectory { get => _DestinationDirectory; set { _DestinationDirectory = value; OnPropertyChanged(); } }
        public string Filename { get => _Filename; set { _Filename = value; OnPropertyChanged(); } }

        public Nullable<DateTime> TwitchSchedule { get => _TwitchSchedule; set { _TwitchSchedule = value; OnPropertyChanged(); } }

        public string DestinationFile { get => _DestinationDirectory + "\\" + _Filename; set { _Filename = _Filename; OnPropertyChanged(); } }

        public string _SOURCEFILE = "", _DESTFILE = "", _Times = "", _ProceessingType = "", _ProcessingActions = "", _RecordAge = "";

        public string SourceFile { get => _SOURCEFILE; set { _SOURCEFILE = value; OnPropertyChanged(); } }
        public string VideoInfo { get => _VideoInfo; set { _VideoInfo = value; OnPropertyChanged(); } }

        public string Times { get => _Times; set { _Times = value; OnPropertyChanged(); } }

        public string ProceessingType { get => _ProceessingType; set { _ProceessingType = value; OnPropertyChanged(); } }

        public string ProcessingActions { get => _ProcessingActions; set { _ProcessingActions = value; OnPropertyChanged(); } }
        public string RecordAge { get => _RecordAge; set { _RecordAge = value; OnPropertyChanged(); } }
        public string RTMP { get => _RTMP; set { _RTMP = value; OnPropertyChanged(); } }

        public string FileNoExt { get => _FileNoEXt; set { _FileNoEXt = value; OnPropertyChanged(); } }
        public string FileExt { get => _FileExt; set { _FileExt = value; OnPropertyChanged(); } }
        public int SourceFileIndex { get => _SourceFileIndex; set { _SourceFileIndex = value; OnPropertyChanged(); } }

        public string PosMode { get => _PosMode; set { _PosMode = value; OnPropertyChanged(); } }
        public string MultiFile { get => _MultiFIle; set { _MultiFIle = value; OnPropertyChanged(); } }

        public string Title { get => _Title; set { _Title = value; OnPropertyChanged(); } }
        public string MultiSourceDir { get => _MultiSourceDir; set { _MultiSourceDir = value; OnPropertyChanged(); } }

        public bool IsMuxed { get => _IsMuxed; set { _IsMuxed = value; OnPropertyChanged(); } }
        public bool IsXMLSource { get => _IsXMLSource; set { _IsXMLSource = value; OnPropertyChanged(); } }
        public bool IsTwitchStream { get => _IsTwitchStream; set { _IsTwitchStream = value; OnPropertyChanged(); } }
        public bool Is720p { get => _Is720p; set { _Is720p = value; OnPropertyChanged(); } }
        public bool Is1440p { get => _Is1440p; set { _Is1440p = value; OnPropertyChanged(); } }
        public bool IsElapsed { get => _IsElapsed; set { _IsElapsed = value; OnPropertyChanged(); } }
        public bool IsShorts { get => _IsShorts; set { _IsShorts = value; OnPropertyChanged(); } }
        public bool IsFileSource { get => _IsFileSource; set { _IsFileSource = value; OnPropertyChanged(); } }
        public bool Is4K { get => _Is4K; set { _Is4K = value; OnPropertyChanged(); } }
        public bool Is5k { get => _Is5K; set { _Is5K = value; OnPropertyChanged(); } }
        public bool IsMulti { get => _IsMulti; set { _IsMulti = value; OnPropertyChanged(); } }
        public int IsCreateShorts { get => _IsCreateShorts; set { _IsCreateShorts = value; OnPropertyChanged(); } }
        public bool IsCutTrim { get => _IsCutTrim; set { _IsCutTrim = value; OnPropertyChanged(); } }

        public bool IskeepSource { get => _IsKeepSource; set { _IsKeepSource = value; OnPropertyChanged(); } }
        public bool IsAdobe { get => _IsAdobe; set { _IsAdobe = value; OnPropertyChanged(); } }

        public bool IsTwitchOut { get => _IsTwitchOut; set { _IsTwitchOut = value; OnPropertyChanged(); } }
        public bool IsTwitchActive { get => _IsTwitchValid; set { _IsTwitchValid = value; OnPropertyChanged(); } }
        public bool IstwitchValid { get => _IsTwitchValid; set { _IsTwitchValid = value; OnPropertyChanged(); } }

        public bool IsEncodeTrim { get => _IsEncodeTrim; set { _IsEncodeTrim = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public ComplexJobList(FbDataReader reader)
        {
            try
            {
                /*SOURCEFILE,DESTFILE,IS1440P,SOURCEPATH,MULTIFILE,
                IS4K ,MULTISOURCEDIR ,STARTPOS,ISSHORTS,DURATION,TITLE,
                ISMUXED,VIDEOINFO,MUXDATA,IS5K,FILEEXT ,FILENOEXT,IS720P,
                POSMODE ,RTMP,ISADOBE,ISMULTI,ISTRIMENCODE,ISCUTENCODE,
                SOURCEFILEINDEX,ISCREATESHORTS,ISXMLSOURCE,ISELAPSED,
                ISKEEPSOURCE,ISFILESOURCE,ISTWITCHSTREAM.
                TWITCHSCHEDULE_DATE,TWITCHSCHEDULE_TIME,
                ISTWITCHOUT ,ISTWITCHVALID ,ISTWITCHACTIVE";
                

                 */
               
                MuxData = reader["MUXDATA"].ToStr();
                StartPos = reader["STARTPOS"].ToStr().FromFFmpegTime();
                Duration = reader["DURATION"].ToStr().FromFFmpegTime();
                IsFileSource = reader["ISFILESOURCE"].ToBool();
                SourcePath = reader["SOURCEPATH"].ToStr();
                SourceFile = reader["SOURCEFILE"].ToStr();// is string s1 ? s1 : "";
                DestinationFile = reader["DESTFILE"].ToStr();// is string d1 ? d1 : "";
                Is720p = reader["IS720P"].ToBool();
                IsEncodeTrim = reader["ISTRIMENCODE"].ToBool();
                IsCutTrim = reader["ISCUTENCODE"].ToBool();
                IsCreateShorts = reader["ISCREATESHORTS"].ToInt();
                IsMuxed = reader["ISMUXED"].ToBool();
                IsShorts = reader["ISSHORTS"].ToBool();
                IsXMLSource = reader["ISXMLSOURCE"].ToBool();
                Is4K = reader["IS4K"].ToBool();
                Is5k = reader["IS5K"].ToBool();
                IsMulti = reader["ISMULTI"].ToBool();
                Is1440p = reader["IS1440P"].ToBool();
                IsElapsed = reader["ISELAPSED"].ToBool();
                IskeepSource = reader["ISKEEPSOURCE"].ToBool();
                IsAdobe = reader["ISADOBE"].ToBool();
                IsTwitchOut = reader["ISTWITCHOUT"].ToBool();
                IstwitchValid = reader["ISTWITCHVALID"].ToBool();
                IsTwitchOut = reader["ISTWITCHACTIVE"].ToBool();
                FileExt = reader["FILEEXT"].ToStr();
                FileNoExt = reader["FILENOEXT"].ToString();
                PosMode = reader["POSMODE"].ToStr();
                MultiFile = reader["MULTIFILE"].ToStr();
                VideoInfo = reader["VIDEOINFO"].ToStr();
                SourceFileIndex = reader["SOURCEFILEINDEX"].ToInt(0);

                Title = reader["TITLE"].ToStr();
                MultiSourceDir = reader["MULTISOURCEDIR"].ToStr();

                Nullable<DateTime> TwitchDateOnly = (reader["TWITCHDATE"] is DateTime _TwitchDate) ? (DateTime)_TwitchDate : null;
                Nullable<TimeSpan> TwitchTimeSpan = (reader["TWITCHTIME"] is TimeSpan _TwitchTime) ? (TimeSpan)_TwitchTime : null;
                TwitchSchedule = null;
                if (TwitchDateOnly is not null && TwitchTimeSpan is not null)
                {
                    TwitchSchedule = TwitchDateOnly.Value.AtTime(TwitchTimeSpan.Value);//.ToDateTime(TimeOnly.FromTimeSpan(TwitchTimeSpan.Value));
                    if (TwitchSchedule.Value.Year < 1800)
                    {
                        IsTwitchStream = false;
                        RTMP = "";
                        TwitchSchedule = null;
                    }
                    else
                    {
                        IsTwitchStream = true;
                        RTMP = reader["RTMP"].ToStr();
                    }
                }
          
                string StartTime = "", EndTime = "";
                StartTime = (!Is720p && !IsShorts) ? StartPos.ToFFmpeg().Replace(".000", "") : "";
                EndTime = (Duration != TimeSpan.Zero && !Is720p && !IsShorts) ? Duration.ToFFmpeg().Replace(".000", "") : "";
                Times = (!Is720p && !IsShorts) ? $"{StartTime}-{EndTime}" : "";


                string stype = "";
                ProceessingType = (Is720p) ? "720p Edit File" : (IsShorts) ? "Shorts Master File" :
                    (IsCutTrim) ? "Non Encoded Trim" : (IsEncodeTrim) ? "Encoded Trim" : (IsMuxed) ? "Muxing Job" : "";
                ProcessingActions = (IsCreateShorts > 0) ? $"Creating {stype}Shorts" : (IsShorts) ? "Creating Shorts Master" :
                    (IsMuxed) ? "Muxing Action" : "Standard Actions";
              

            }
            catch (Exception ex)
            {
                ex.LogWrite($"{this} {MethodBase.GetCurrentMethod().Name}");
            }
        }
        public ComplexJobList(bool _IsXMLSource, bool _ISFILESRC, string srcdir, string destfname, TimeSpan StartPos, TimeSpan Durationcut,
            bool b720p, bool _bIsMovie, bool IsYouTube, bool bShorts, int bCreateShorts, bool bEncodeTrim, bool bCutTrim, bool bMonitoredSource,
            bool bPersistentJob, int id, bool _IsMuxed, string _MuxData, bool _IsDownloads)
        {
            try
            {
                // = srcdir;
                //IsLocked = false;
               //ISFILESRC = _ISFILESRC;
                IsXMLSource = _IsXMLSource;
                DestinationDirectory = Path.GetDirectoryName(destfname);
                Filename = Path.GetFileName(destfname);
                StartPos = StartPos != TimeSpan.Zero ? StartPos : TimeSpan.Zero;
                Duration = Durationcut != TimeSpan.Zero ? Durationcut : TimeSpan.Zero;
                Is720p = b720p;
                IsMuxed = _IsMuxed;
                MuxData = _MuxData;
                IsShorts = bShorts;
               // RTMP = "";
                TwitchSchedule = DateTime.Now.AddYears(-500);
                IsTwitchStream = false;
                IsEncodeTrim = bEncodeTrim;
                IsCutTrim = bCutTrim;
                Id = (id != -1) ? id.ToString() : "";
                IsCreateShorts = bCreateShorts;
                string StartTime = "", EndTime = "";
                StartTime = (!Is720p && !IsShorts) ? StartPos.ToFFmpeg().Replace(".000", "") : "";
                EndTime = (Duration != TimeSpan.Zero && !Is720p && !IsShorts) ? Duration.ToFFmpeg().Replace(".000", "") : "";
                Times = (!Is720p && !IsShorts) ? $"{StartTime}-{EndTime}" : "";
                ProceessingType = (Is720p) ? "720p Edit File" : (IsShorts) ? "Shorts Master File" :
                    (IsCutTrim) ? "Non Encoded Trim" : (IsEncodeTrim) ? "Encoded Trim" : (IsMuxed) ? "Muxing Job" : "";
                ProcessingActions =   (IsMuxed) ? "Muxing Action" : "Standard Actions";

                //SRC = SourceDirectory.Split("\\").ToList().LastOrDefault();
                ///DEST = Path.GetFileNameWithoutExtension(Filename);
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
    }
}
