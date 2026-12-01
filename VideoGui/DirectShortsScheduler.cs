using FirebirdSql.Data.FirebirdClient;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Google.Apis.YouTube.v3;
using Microsoft.Web.WebView2.Wpf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using VideoGui.Models;
using VideoGui.Models.delegates;
using Windows.ApplicationModel.Activation;

namespace VideoGui
{
    public class DirectshortsScheduler
    {
        //OnFinish DoOnFinish = null;
        public OnFinishBool DoOnFinishSchedulesComplete = null;
        int DateIndex = 0;
        public DateTime LastValidVideoScheduledAt = DateTime.MinValue, LastScheduledTime = DateTime.UtcNow.AddYears(-500);
        TimeOnly CurrentTime = new TimeOnly();
        DateOnly CurrentDate = DateOnly.FromDateTime(DateTime.Now);
        TimeOnly LastValidTime = TimeOnly.FromTimeSpan(TimeSpan.Zero);
        DateTime ScheduleAt = DateTime.Now.AddYears(-500);
        public string connectionString = "";
        bool IsTest = true, IsFirstTime = true;
        public int lastgap = -1;
        public CancellationTokenSource canceltoken = new CancellationTokenSource();
        public List<ListScheduleItems> ScheduleList = new List<ListScheduleItems>();
        public DateTime StartDate = DateTime.Now, EndDate = DateTime.Now, LastValidDate = DateTime.Now;
        List<DateTime> AvailableSchedules = new List<DateTime>();
        ReportVideoScheduled DoReportScheduled = null;
        ReportQuotaExceeded DoReportQuotaExceeded = null;
        ScheduleTaskCancelled TaskCanceledScheduled = null;
        public int MaxNumberSchedules = 100, ScheduleNumber = 0, ListScheduleIndex = 0, LastGap = -1;
        bool setup = false, BeginMode = false, FinishMode = false, FirstTime = false;
        public bool CanSchedule = true;
        CancellationTokenSource cts = null;
        databasehook<object> Invoker = null;
        object callingObject = null;
        public DirectshortsScheduler(databasehook<object> _Invoker, object _CallingObject)
        {
            Invoker = _Invoker;
            callingObject = _CallingObject;
            Invoker?.Invoke(_CallingObject, new CustomParams_Init_Shorts_Scheduler());
        }

        public DirectshortsScheduler(OnFinish doOnFinish,
            OnFinishBool doOnFinishSchedulesComplete,
            List<ListScheduleItems> listSchedules,
            DateTime startDate, DateTime endDate,
            ReportVideoScheduled doReportSchedule,
            ScheduleTaskCancelled ScheduleTaskCanceled,
            ReportQuotaExceeded reportQuotaExceeded,
            int maxNumberSchedules, CancellationTokenSource _cts,

            bool isTest)
        {
            try
            {
                TaskCanceledScheduled = ScheduleTaskCanceled;
                DoOnFinishSchedulesComplete = doOnFinishSchedulesComplete;
                MaxNumberSchedules = maxNumberSchedules;
                DoReportScheduled = doReportSchedule;
                ///DoOnFinish = doOnFinish;
                DoReportQuotaExceeded = reportQuotaExceeded;
                ScheduleList = listSchedules;
                StartDate = startDate;
                EndDate = endDate;
                cts = _cts;

                IsTest = isTest;
                DateTime ScheduleStart = DateOnly.FromDateTime(startDate).ToDateTime(listSchedules.FirstOrDefault().Start);
                DateTime ScheduleEnd = DateOnly.FromDateTime(EndDate).ToDateTime(listSchedules.LastOrDefault().End);
                if (startDate <= ScheduleStart && endDate <= ScheduleStart)
                {
                    BeginMode = true;
                }
                else if (startDate > endDate && endDate > ScheduleEnd)
                {
                    FinishMode = true;
                }
                else if (startDate < DateOnly.FromDateTime(startDate).ToDateTime(listSchedules.FirstOrDefault().Start))
                {
                    startDate = DateOnly.FromDateTime(startDate).ToDateTime(listSchedules.FirstOrDefault().Start);
                }
                CurrentTime = TimeOnly.FromDateTime(startDate);
                CurrentDate = DateOnly.FromDateTime(startDate.Date);
                if (listSchedules.LastOrDefault() is not null)
                {
                    LastValidTime = listSchedules.LastOrDefault().End;
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite($"DirectshortsScheduler {MethodBase.GetCurrentMethod()?.Name} {ex.Message}");
            }
        }
        public void ScheduleNewDay(DateTime startDate, DateTime endDate)
        {
            try
            {
                StartDate = startDate;
                EndDate = endDate;
                DateTime ScheduleStart = DateOnly.FromDateTime(startDate).ToDateTime(ScheduleList.FirstOrDefault().Start);
                DateTime ScheduleEnd = DateOnly.FromDateTime(EndDate).ToDateTime(ScheduleList.LastOrDefault().End);
                TimeOnly StartTime = TimeOnly.FromDateTime(startDate);
                TimeOnly EndTime = TimeOnly.FromDateTime(endDate);
                if (startDate <= ScheduleStart && endDate <= ScheduleStart)
                {
                    BeginMode = true;
                }
                else if (startDate > endDate && endDate > ScheduleEnd)
                {
                    FinishMode = true;
                }
                else if (startDate < DateOnly.FromDateTime(startDate).ToDateTime(ScheduleList.FirstOrDefault().Start))
                {
                    startDate = DateOnly.FromDateTime(startDate).ToDateTime(ScheduleList.FirstOrDefault().Start);
                }
                CurrentTime = TimeOnly.FromDateTime(startDate);
                CurrentDate = DateOnly.FromDateTime(startDate.Date);
            }
            catch (Exception ex)
            {
                ex.LogWrite($"ScheduleNewDay {MethodBase.GetCurrentMethod()?.Name} {ex.Message}");
            }
        }
        public string GetExePath()
        {
            try
            {
                return (Debugger.IsAttached) ? @"c:\VideoGUI" : Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
            }
            catch (Exception ex)
            {
                ex.LogWrite($"GetExePath {MethodBase.GetCurrentMethod()?.Name} {ex.Message}");
                return "";
            }
        }


        public Stream GetClientSecrets()
        {
            try
            {
                byte[] clientSecret = Array.Empty<byte>();
                CancellationTokenSource cts = new CancellationTokenSource();
                connectionString.ExecuteReader("SELECT * FROM SETTINGS WHERE SETTINGNAME = 'CLIENT_SECRET';", cts, (FbDataReader r) =>
                {
                    clientSecret = (r["SETTINGBLOB"] is System.Byte[] res) ? CryptData(res) : Array.Empty<byte>();

                    cts.Cancel();
                });
                var s = Encoding.ASCII.GetString(clientSecret);
                return (clientSecret.Length > 0) ? new MemoryStream(clientSecret) : new MemoryStream();
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name + " " + ex.Message);
                return new MemoryStream();
            }
        }
        public string DecryptPassword(byte[] _password)
        {
            int[] AccessKey = { 30, 11, 32, 157, 14, 22, 138, 249, 133, 44, 16, 228, 199, 00, 111, 31, 17,
                74, 1, 8, 9, 33, 44, 66, 88, 99, 00, 11, 132, 157, 174, 21, 18, 93,
                233, 244, 66, 88, 199, 00, 11, 232, 157, 174, 31, 8, 19, 33, 44, 66, 88, 99 };
            EncryptionModule EMP = new EncryptionModule(AccessKey, AccessKey.Length);
            byte[] EncKey = { 22, 44, 62, 132, 233, 122, 27, 41, 44, 136, 172, 223, 132, 33, 25, 16 };
            byte[] encvar = EMP.RC4(_password, EncKey);
            return Encoding.ASCII.GetString(encvar);
        }

        public string CryptDataAsStr(byte[] _password)
        {
            int[] AccessKey = { 30, 11, 32, 157, 14, 22, 138, 249, 133, 44, 16, 228, 199, 00, 111, 31, 17,
                74, 1, 8, 9, 33, 44, 66, 88, 99, 00, 11, 132, 157, 174, 21, 18, 93,
                233, 244, 66, 88, 199, 00, 11, 232, 157, 174, 31, 8, 19, 33, 44, 66, 88, 99 };

            EncryptionModule EMP = new EncryptionModule(AccessKey, AccessKey.Length);
            byte[] EncKey = { 22, 44, 62, 132, 233, 122, 27, 41, 44, 136, 172, 223, 132, 33, 25, 16 };
            byte[] encvar = EMP.RC4(_password, EncKey);
            return Encoding.ASCII.GetString(encvar);
        }

        public byte[] CryptData(byte[] _password)
        {
            int[] AccessKey = { 30, 11, 32, 157, 14, 22, 138, 249, 133, 44, 16, 228, 199, 00, 111, 31, 17,
                74, 1, 8, 9, 33, 44, 66, 88, 99, 00, 11, 132, 157, 174, 21, 18, 93,
                233, 244, 66, 88, 199, 00, 11, 232, 157, 174, 31, 8, 19, 33, 44, 66, 88, 99 };

            EncryptionModule EMP = new EncryptionModule(AccessKey, AccessKey.Length);
            byte[] EncKey = { 22, 44, 62, 132, 233, 122, 27, 41, 44, 136, 172, 223, 132, 33, 25, 16 };
            byte[] encvar = EMP.RC4(_password, EncKey);
            return encvar;

        }

        public async Task<FinishType> ApplyVideoSchedule(string videoId, string Title_str, string Desc_Str, DateTime ScheduleAt) //ApplyVideoSchedule(string videoId, string title_str, string Desc_Str,DateTime ScheduleAt)
        {
            try
            {
                // no client secret
                UserCredential credential;
                string[] scopes = new string[] { "https://www.googleapis.com/auth/youtube.upload",
                                                 "https://www.googleapis.com/auth/youtube",
                                                 "https://www.googleapis.com/auth/youtube.channel-memberships.creator",
                                                 "https://www.googleapis.com/auth/youtube.force-ssl",
                                                 "https://www.googleapis.com/auth/youtube.readonly",
                                                 "https://www.googleapis.com/auth/youtubepartner",
                                                 "https://www.googleapis.com/auth/youtubepartner-channel-audit"};
                // string fLocation = GetExePath() + "\\client_secrets.json";
                using (var stream = GetClientSecrets())
                {
                    credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                        clientSecrets: GoogleClientSecrets.Load(stream).Secrets,
                        scopes, "user", cts.Token, new FileDataStore("YouTubeHelper.MainWindow")
                    );

                    var youtubeService = new YouTubeService(new BaseClientService.Initializer()
                    {
                        HttpClientInitializer = credential,
                        ApplicationName = GetType().ToString()
                    });

                    // Get video details
                    var videoRequest = youtubeService.Videos.List("snippet,status");
                    videoRequest.Id = videoId;
                    var videoResponse = videoRequest.Execute();// Async(cts.Token);
                    var video = videoResponse.Items.FirstOrDefault();
                    if (video != null && video.Status is not null && video.Status.PrivacyStatus != "public")
                    {
                        DateTime publishDateTime = ScheduleAt;
                        publishDateTime = DateTime.SpecifyKind(publishDateTime, DateTimeKind.Local);
                        video.Status.PublishAtDateTimeOffset = publishDateTime;
                        video.Status.PublishAt = publishDateTime;
                        video.Status.PrivacyStatus = "private";
                        if (Desc_Str != "" && Title_str == "")
                        {
                            if (Desc_Str.Contains("\r"))
                            {
                                string BaseStr = Desc_Str.Substring(0, Desc_Str.IndexOf("\r"));
                                List<string> Tags = new List<string> {
                               "#TRAINS", "#TRAVEL", "#SHORTS", "#RAILFANS",
                               "#RAILWAY", "#RAIL"};
                                BaseStr += " ";
                                if (BaseStr.Contains("VLINE"))
                                {
                                    Tags.Insert(0, "#VLINE");
                                }
                                while (Tags.Count > 0 && BaseStr.Length < 100)
                                {
                                    string tg = BaseStr + " " + Tags[0];
                                    if (tg.Length < 100)
                                    {
                                        BaseStr = tg;
                                        Tags.RemoveAt(0);
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                                Title_str = BaseStr;
                            }
                        }

                        LastValidDate = ScheduleAt;
                        if (Desc_Str != "" && Title_str != "")
                        {
                            int iidx = Title_str.IndexOf("#");
                            if (iidx != -1)
                            {
                                string r = Title_str.Substring(0, iidx - 1);

                                Title_str = r.ToPascalCase() + " " + Title_str.Substring(iidx);
                            }

                            if (Title_str.Length > 100)
                            {
                                var indx2 = Title_str.LastIndexOf("#");
                                Title_str = Title_str.Substring(0, indx2 - 1).Trim();
                            }

                            if (Desc_Str.ToLower().Contains("https://www.patreon.com/c/JustinsTrainJourneys".ToLower()))
                            {
                                Desc_Str = Desc_Str.Replace("https://www.patreon.com/c/JustinsTrainJourneys",
                                    "https://www.patreon.com/join/JustinsTrainJourneys");
                            }
                            if (!Desc_Str.ToLower().Contains("https://www.patreon.com/join/JustinsTrainJourneys".ToLower()))
                            {
                                Desc_Str += "\n\nSupport Me On Patreon: https://www.patreon.com/join/JustinsTrainJourneys";
                            }

                            video.Snippet.Description = Desc_Str;
                            video.Snippet.Title = Title_str;
                            var updateRequest = youtubeService.Videos.Update(video, $"Id,snippet,status");
                            var updateResponse = updateRequest.Execute();// Async(cts.Token);
                            ScheduleNumber++;
                            DoReportScheduled(ScheduleAt, videoId, Title_str);

                            Task.Delay(200);
                            return FinishType.Scheduled;
                        }
                        return FinishType.LookUpError;
                    }
                    else
                    {
                        AvailableSchedules.Add(ScheduleAt);
                    }
                }
                return FinishType.Finished;
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                string[] ms = new string[] { "youtube", "exception", "exceeded", "quota" };

                if (message.ContainsAll(ms))
                {
                    string ls = $"YouTube Quota Exceeded @ ";
                    CanSchedule = false;
                    DoReportQuotaExceeded?.Invoke("");
                }
                else
                {
                    string[] msx = new string[] { "task", "canceled", "was" };
                    string[] msx2 = new string[] { "ssl", "connection" };
                    //A task was canceled.
                    if (message.ToLower().ContainsAll(msx) || message.ToLower().ContainsAll(msx2))
                    {
                        TaskCanceledScheduled?.Invoke();
                        return FinishType.TaskCancelled;
                    }
                    else
                    {
                        DoReportQuotaExceeded?.Invoke(ex.Message);
                        ex.LogWrite($"DoReportQuotaExceeded {MethodBase.GetCurrentMethod()?.Name} {ex.Message}");
                        return FinishType.Error;
                    }
                }
                ex.LogWrite($"ApplyVideoSchedule {MethodBase.GetCurrentMethod()?.Name} {ex.Message}");
                AvailableSchedules.Add(ScheduleAt);
                return FinishType.Error;
            }
        }


        public FinishType ScheduleVideo(string videoId, string TitleStr, string DescStr, bool UseNewStart)
        {
            try
            {
                if (CanSchedule)
                {
                    if (AvailableSchedules.Count == 0)
                    {
                        return DoSchedule(videoId, TitleStr, DescStr);
                    }
                    else
                    {
                        DateTime newSchedule = AvailableSchedules.FirstOrDefault();
                        AvailableSchedules.RemoveAt(0);
                        return ApplyVideoSchedule(videoId, TitleStr, DescStr, newSchedule).ConfigureAwait(false).GetAwaiter().GetResult();
                    }
                }
                else return FinishType.Error;
            }
            catch (Exception ex)
            {
                ex.LogWrite($"ScheduleVideo {MethodBase.GetCurrentMethod()?.Name} {ex.Message}");
                return FinishType.Error;
            }
        }

        public int GetNextGap(TimeOnly LastValidTime)
        {
            try
            {
                int GapTime = -1;
                foreach (var Schedule in ScheduleList)
                {
                    if (LastValidTime >= Schedule.Start && LastValidTime <= Schedule.End)
                    {
                        GapTime = Schedule.Gap;
                        break;
                    }
                }
                return GapTime;
            }
            catch (Exception ex)
            {
                ex.LogWrite($"GetNextGap {MethodBase.GetCurrentMethod()?.Name} {ex.Message}");
                return -1;
            }
        }
        public FinishType DoSchedule(string videoId, string TitleStr, string DescStr)
        {
            try
            {
                TimeSpan GapTime = TimeSpan.Zero;
                if (FirstTime)
                {
                    FirstTime = false;
                    CurrentDate = DateOnly.FromDateTime(StartDate);
                    CurrentTime = TimeOnly.FromDateTime(StartDate);
                }
                var Start = ScheduleList.FirstOrDefault().Start;
                var End = ScheduleList.LastOrDefault().End;
                TimeOnly StartTime = TimeOnly.FromDateTime(StartDate);
                TimeOnly EndTime = TimeOnly.FromDateTime(EndDate);
                if (CurrentTime >= Start && CurrentTime <= End)
                {
                    foreach (var Schedule in ScheduleList)
                    {
                        if (CurrentTime >= Schedule.Start && CurrentTime <= Schedule.End)
                        {
                            GapTime = TimeSpan.FromMinutes(Schedule.Gap);
                            break;
                        }
                    }
                }
                else
                {
                    if (CurrentTime < Start)
                    {
                        GapTime = TimeSpan.FromMinutes(ScheduleList.FirstOrDefault().Gap);
                    }
                    else if (CurrentTime > End)
                    {
                        GapTime = TimeSpan.FromMinutes(ScheduleList.LastOrDefault().Gap);
                    }
                }
                if (GapTime != TimeSpan.Zero)
                {

                    var ScheduleDate = CurrentDate.ToDateTime(CurrentTime);
                    if (ScheduleDate >= StartDate && ScheduleDate <= EndDate && ScheduleNumber < MaxNumberSchedules)
                    {
                        if (!IsTest)
                        {
                            var r = ApplyVideoSchedule(videoId, TitleStr, DescStr, ScheduleDate).ConfigureAwait(false).GetAwaiter().GetResult();
                            if (r == FinishType.Scheduled)
                            {
                                LastScheduledTime = ScheduleDate;
                                LastGap = GapTime.Minutes;

                                CurrentTime = CurrentTime.Add(GapTime);
                            }
                            else
                            {
                                LastScheduledTime = ScheduleDate;
                                LastGap = GapTime.Minutes;
                            }
                            return r;
                        }
                        else
                        {
                            CurrentTime = CurrentTime.Add(GapTime);
                            DoReportScheduled(ScheduleDate, videoId, TitleStr);
                            ScheduleNumber++;
                            return FinishType.InTest;
                        }

                    }
                    else if (ScheduleDate > EndDate)
                    {

                        LastScheduledTime = ScheduleDate;
                        LastGap = GapTime.Minutes;
                        DoOnFinishSchedulesComplete.Invoke();
                        return FinishType.Finished;
                    }
                }
                return FinishType.GapTimeZero;
            }
            catch (Exception ex)
            {
                ex.LogWrite($"DoSchedule {MethodBase.GetCurrentMethod()?.Name} {ex.Message}");
                return FinishType.Error;
            }
        }
    }
}
