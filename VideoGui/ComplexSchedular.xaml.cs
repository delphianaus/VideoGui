using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml.Linq;
using VideoGui.Models;
using VideoGui.Models.delegates;
using static System.Net.WebRequestMethods;
using static VideoGui.ffmpeg.Probe.FormatModel;
using File = System.IO.File;
using FolderBrowserDialog = FolderBrowserEx.FolderBrowserDialog;
using Path = System.IO.Path;
using Wpf.Ui.Controls;
using System.Drawing.Drawing2D;
using MenuItem = Wpf.Ui.Controls.MenuItem;
using Button = Wpf.Ui.Controls.Button;
using TextBox = Wpf.Ui.Controls.TextBox;
using MessageBox = Wpf.Ui.Controls.MessageBox;



namespace VideoGui
{
    /// <summary>
    /// Interaction logic for ScrollingTest.xaml
    /// </summary>
    /// 


    public partial class ComplexSchedular : FluentWindow
    {

        string tstart = "", tduration = "", destinationdir = "", adobedir = "";
        DispatcherTimer TrayIcon;
        double LastWidth = 0;
        GridLength ColumnWidth = new GridLength(200, GridUnitType.Pixel);
        public int NewTextBoxId = 0;
        public string NewText = "";
        public System.Windows.Forms.Timer TextBoxUpdater;
      
        
       
       
        
        databasehook<object> Invoker = null;
       
        public Visibility deletemenuvisible = Visibility.Visible;
        public Visibility AgeFilter = Visibility.Collapsed;
        public DialogAges DialogAgesEntry = null;
        public CustomStringEntry SourceDirectoryEntry = null;
        public CustomStringEntry DestinationDirectoryEntry = null;
        public CustomStringEntry DestinationFileEntry = null;
        public bool IsClosing = false, IsClosed = false;
        bool Ready = false;
        DispatcherTimer LocationChanger = new(), LocationChangedTimer = new();

        public static readonly DependencyProperty SrcFileNameWidthProperty =
            DependencyProperty.Register(nameof(SrcFileNameWidth), typeof(double),
                typeof(ComplexSchedular),
                new FrameworkPropertyMetadata(250.0));

        public double SrcFileNameWidth
        {
            get => (double)GetValue(SrcFileNameWidthProperty);
            set => SetValue(SrcFileNameWidthProperty, value);
        }

        public static readonly DependencyProperty DestFileNameWidthProperty =
            DependencyProperty.Register(nameof(DestFileNameWidth), typeof(double),
                typeof(ComplexSchedular),
                new FrameworkPropertyMetadata(250.0));

        public double DestFileNameWidth
        {
            get => (double)GetValue(DestFileNameWidthProperty);
            set => SetValue(DestFileNameWidthProperty, value);
        }
        public ComplexSchedular(databasehook<object> _Invoker,

            OnFinishIdObj _ComplexFinished)
        {
            try
            {
                InitializeComponent();
                LastWidth = ActualWidth;
                Invoker = _Invoker;
                //lstSchedules.ItemsSource = data;
                
                //DoSetFilterString = _SetFilterString;
               
                Closed += (s, e) =>
                {
                    IsClosing = false;
                    IsClosed = true;
                    _ComplexFinished?.Invoke(this, -1);
                };
                Closing += (s, e) => { IsClosing = true; };
                SetupHandlers();
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }

        }

        public void SetupHandlers()
        {
            try
            {
                chkDeleteMonitored.MouseLeave += MouseLeaveEventHander;
                chkPersistantSource.MouseLeave += MouseLeaveEventHander;
                ///  ComboShortType.MouseLeave += MouseLeaveEventHander;
                ChkShorts.MouseLeave += MouseLeaveEventHander;
                Chk720P.Click += OnMouseClick;
                ChkCut.Click += OnMouseClick;
                ChkEnableTrim.Click += OnMouseClick;
                ChkShorts.Click += OnMouseClick;
                ChkTwitch.Click += OnMouseClick;
                ChkMuxer.Click += OnMouseClick;
                ChkElapsed.Click += OnMouseClick;
                txtdestdir.KeyUp += keyupEventHandler;
                txtDuration.KeyUp += keyupEventHandler;
                txtsrcdir.KeyUp += keyupEventHandler;
                txtStart.KeyUp += keyupEventHandler;

                DataObject.AddPastingHandler(txtStart, OntextPaste);
                DataObject.AddPastingHandler(txtDuration, OntextPaste);
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
        private void OntextPaste(object sender, DataObjectPastingEventArgs e)
        {
            try
            {
                if (!e.SourceDataObject.GetDataPresent(DataFormats.UnicodeText, true))
                    return;

                var pastedText = e.SourceDataObject.GetData(DataFormats.UnicodeText) as string;
                if (string.IsNullOrEmpty(pastedText))
                    return;


                if (sender is TextBox txtBox)
                {

                    var text = Clipboard.GetData(DataFormats.Text);
                    string TextPasted = text.ToString();
                    if (TextPasted.Trim() != "" && TextPasted.Contains("-"))
                    {
                        ChkElapsed.IsChecked = false;
                        List<string> pasted = TextPasted.Split('-').ToList();
                        if (txtBox.Name == txtStart.Name)
                        {
                            txtStart.Clear();
                            txtStart.Text = pasted.FirstOrDefault();
                            txtDuration.Text = pasted.LastOrDefault();
                            txtBox.Text = pasted.FirstOrDefault();
                            StartTextBoxUpdater(0, pasted.FirstOrDefault());

                        }
                        if (txtBox.Name == txtDuration.Name)
                        {
                            txtDuration.Clear();
                            txtStart.Text = pasted.FirstOrDefault();
                            txtDuration.Text = pasted.LastOrDefault();
                            txtBox.Text = pasted.LastOrDefault();
                            StartTextBoxUpdater(1, pasted.LastOrDefault());

                        }
                        e.Handled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        public void StartTextBoxUpdater(int _textbox, string _NewText)
        {
            try
            {
                NewTextBoxId = _textbox;
                NewText = _NewText;
                TextBoxUpdater = new System.Windows.Forms.Timer();
                TextBoxUpdater.Tick += new EventHandler(TextBoxUpdater_Tick);
                TextBoxUpdater.Interval = (int)new TimeSpan(0, 0, 1).TotalSeconds;
                TextBoxUpdater.Start();
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
        private void TextBoxUpdater_Tick(object? sender, EventArgs e)
        {
            try
            {
                TextBoxUpdater.Stop();
                if (NewTextBoxId is int Id && Id == 0)
                {
                    txtStart.Text = NewText;
                }
                if (NewTextBoxId is int Id2 && Id2 == 1)
                {
                    txtDuration.Text = NewText;
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }




        private void mnuGroupPaste_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int RecNum = 1;
                if (txtFilename.Text != "" && txtsrcdir.Text != "" && txtdestdir.Text != "")
                {
                    var text = Clipboard.GetData(DataFormats.Text);
                    string TextPasted = text.ToString();
                    if (TextPasted.Trim() != "" && TextPasted.Contains("-"))
                    {
                        List<string> times = TextPasted.Split(Environment.NewLine).ToList();
                        foreach (string time in times.Where(ti => ti.Trim() != ""))
                        {
                            List<string> timespans = time.Split("-").ToList();
                            TimeSpan Start = timespans.FirstOrDefault().FromStrToTimeSpan();
                            TimeSpan End = timespans.LastOrDefault().FromStrToTimeSpan() - Start;
                            /*
                              AddRecordDelegate(bool IsXMLSource,bool ISFILESRC,
                  bool IsElapsed, bool Is720P, 
                  bool IsMovie, bool IsYouTube,bool IsShorts, 
                  int IsCreateShorts, bool IsTrimEncode, bool IsCutEncode,
                  bool IsDeleteMonitored, bool IsPersistantSource, 
                  bool IsAdobe, string textstart, 
                  string textduration, 
                  string sourcedirectory,
                  string destFilename, 
                  Nullable<DateTime> twitchschedule = null, 
                  string RTMP = "", 
                  bool IsTwichStream = false, 
                  bool IsMuxed = false, 
                  string MuxData = ""); 
                              
                             DoAddRecord?.Invoke(false, false, false, true, 
                                 false, false, false, 0, true, false, false, false,
                                 true, Start.ToFFmpeg(), End.ToFFmpeg(), txtsrcdir.Text,
                                 txtdestdir.Text + "\\" + txtFilename.Text + $" {RecNum++}");*/

                            /*DoAddRecord?.Invoke(txtsrcdir.Text, DestFile,
                                 false, false,false, Chk720P.IsChecked.Value,
                                 false,true, true, false, false, 
                                 0, Start.ToFFmpeg(), End.ToFFmpeg(),
                                 "", "", 0, null);*/
                            string DestFile = $"{txtdestdir.Text}\\{txtFilename.Text} {RecNum++}";
                            Invoker?.Invoke(this, new
                               CustomParams_AddComplexRecord(Start, End, txtsrcdir.Text,
                               DestFile, Chk720P.IsChecked.Value));



                        }
                    }
                }
                else
                {
                    string Message = "Please Enter Source & Destination Data First";
                    var msg = new MessageBox();
                    msg.Title = Message;
                    msg.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
        private void mnuDeleteEntry_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (e.Source is MenuItem mnu && mnu.DataContext is ComplexJobList item)
                {
                    int id = item.Id.ToInt();
                    Invoker?.Invoke(this, 
                        new CustomParams_DeleteRecord(id, false, true));
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        private void tglflip_Checked(object sender, RoutedEventArgs e)
        {

        }
        private void tglflip_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!tglflip.IsChecked.Value)
                {
                    btnInject.Visibility = Visibility.Hidden;
                    deletemenuvisible = Visibility.Hidden;
                    AgeFilter = Visibility.Collapsed;
                    Invoker?.Invoke(this, new CustomParams_DataSelect(1));
                }
                else
                {
                    btnInject.Visibility = Visibility.Visible;
                    deletemenuvisible = Visibility.Visible;
                    AgeFilter = Visibility.Visible;
                    Invoker?.Invoke(this, new CustomParams_DataSelect(0));
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }



        public void ResizeWindows(double _w, double _h, bool WidthChanged = false,
            bool HeightChanged = false)
        {
            try
            {
                if (IsLoaded && WidthChanged && Ready)
                {
                    msuComplexSchedules.Width = _w - 18 + 12;
                    brdtimes.Width = _w - 588;
                    brdFileInfo.Width = _w - 20 + 12;
                    CnvTimes.Width = brdtimes.Width;
                    var dsw = _w - 850;
                    DestFileNameWidth = dsw < 250 ? 250 : dsw;
                    int wcd = ChkMuxer.IsChecked.Value ? 600 : 176;
                    Canvas.SetLeft(btnSelectDestDir, _w - 38);

                    txtdestdir.Width = _w - 190;

                    var nel = Canvas.GetLeft(btnNew);
                    Canvas.SetLeft(tbSource, nel - 80);
                    if (ChkMuxer.IsChecked.Value)
                    {
                        resizemuxs();
                    }
                    else
                    {
                        txtsrcdir.Width = txtdestdir.Width;
                        var mgn = Canvas.GetLeft(btnSelectDestDir);
                        Canvas.SetLeft(btnSelectSourceDir, mgn);
                    }




                    int wc = ChkMuxer.IsChecked.Value ? 750 : 190;

                    Canvas.SetLeft(tglflip, _w - 112);
                    Canvas.SetLeft(btnInject, _w - 182);
                    Canvas.SetLeft(btnNew, _w - 262);
                    txtFilename.Width = txtdestdir.Width;
                    var nel2 = Canvas.GetLeft(btnNew);
                    Canvas.SetLeft(tbSource, nel2 - 99);
                }
                if (IsLoaded && HeightChanged && Ready)
                {
                    msuComplexSchedules.Height = _h - (474 - 222) - 15;
                }

                if (HeightChanged || WidthChanged && Ready)
                {
                    RegistryKey key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                    key?.SetValue("CSWidth", ActualWidth);
                    key?.SetValue("CSHeight", ActualHeight);
                    key?.Close();
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite($"ReiszeWindows {MethodBase.GetCurrentMethod().Name} {ex.Message} {this}");
            }
        }


        private void btnSelectDestDir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RegistryKey key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                string rootfolder = key.GetValueStr("DestinationDir", "c:\\");
                destinationdir = rootfolder;
                key?.Close();
                FolderBrowserDialog ofg = new FolderBrowserDialog();
                ofg.AllowMultiSelect = false;
                ofg.InitialFolder = rootfolder;
                ofg.Title = "Select Destination Directory";

                if (ofg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    txtdestdir.Text = ofg.SelectedFolder;
                    RegistryKey key2 = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                    key2.SetValue("DestinationDir", txtdestdir.Text);
                    key2?.Close();
                }
                if (tbSource.IsChecked.Value)
                {
                    string fname = "";
                    if (Chk720P.IsChecked == true)
                    {
                        fname = " (Edt720)";
                    }
                    else if (ChkShorts.IsChecked == true)
                    {
                        fname = " (shorts)";
                    }
                    string fn = Path.GetFileNameWithoutExtension(txtsrcdir.Text);
                    string ext = Path.GetExtension(txtsrcdir.Text);
                    if (ChkMuxer.IsChecked.Value) fn = "";
                    ext = ChkMuxer.IsChecked.Value ? ".mp4" : ext;
                    string outfile = fn + fname + ext;
                    txtFilename.Text = outfile;
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        private void btnSelectSourceDir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RegistryKey key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                string rootfolder = key.GetValueStr("SourceDirFiles", @"c:\");
                string keyStr = ChkMuxer.IsChecked.Value ? "MuxSource" : "SourceAdobe";
                string root = key.GetValueStr(keyStr, @"c:\videogui");
                key?.Close();
                //txtdestdir.Text = rootfolder;

                if (tbSource.IsChecked.Value)
                {
                    if (!ChkMuxer.IsChecked.Value)
                    {
                        FolderBrowserDialog ofg = new FolderBrowserDialog();
                        ofg.AllowMultiSelect = false;
                        ofg.InitialFolder = rootfolder;
                        ofg.Title = "Select Source Directory";

                        if (ofg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                        {
                            txtsrcdir.Text = ofg.SelectedFolder;
                            List<string> files = txtsrcdir.Text.Split('\\').ToList();
                            string p = files.LastOrDefault();
                            string r = ofg.SelectedFolder.Replace(p, "");
                            if (r.EndsWith("\\"))
                            {
                                r = r.Substring(0, r.Length - 1);
                            }
                            RegistryKey key2 = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                            key2.SetValue("SourceDirFiles", r);
                            key2?.Close();

                            string fname = "";
                            if (Chk720P.IsChecked == true)
                            {
                                fname = " (Edt720)";
                            }
                            else if (ChkShorts.IsChecked == true)
                            {
                                fname = " (shorts)";
                            }
                            txtFilename.Text = files.LastOrDefault() + fname;
                        }
                    }
                    else
                    {
                        var fld = new OpenFileDialog();
                        bool IsSource = false;
                        if (sender is System.Windows.Controls.Button btn && btn is not null)
                        {
                            if (btn.Name == "btnSelectSourceDir")
                            {
                                fld.Filter = "m4v|*.m4v|mp4|*.mp4|mkv|*.mkv";
                                fld.DefaultExt = "*.m4v";
                                IsSource = true;
                            }
                            if (btn.Name == "btnSelectAudio")
                            {
                                fld.Filter = "aac|*.aac|mp3|*.mp3";
                                fld.DefaultExt = "*.aac";
                            }
                        }
                        fld.DefaultDirectory = root;
                        fld.Multiselect = false;
                        var fd = fld.ShowDialog();
                        if ((fd != null) && (fd.Value == true))
                        {
                            btnInject.IsEnabled = false;
                            string src = fld.FileName;
                            string SelectedDir = System.IO.Path.GetDirectoryName(src);
                            key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                            key.SetValue("MuxSource", SelectedDir);
                            key?.Close();

                            string fname = "";
                            if (IsSource)
                            {
                                txtsrcdir.Text = src;
                                string fn = Path.GetFileNameWithoutExtension(txtsrcdir.Text);
                                string ext = ".mp4";// "";
                                string outfile = fn + ext;
                                txtFilename.Text = outfile;
                            }
                            else txtSelectAudio.Text = src;
                            if (txtSelectAudio.Text != "" && txtsrcdir.Text != ""
                                && txtdestdir.Text != "")
                            {
                                btnInject.IsEnabled = true;
                            }
                        }
                    }
                }
                else
                {
                    var fld = new OpenFileDialog();
                    fld.Filter = "mp4|*.mp4";
                    fld.DefaultExt = "*.mp4";
                    fld.DefaultDirectory = root;
                    fld.Multiselect = false;
                    var fd = fld.ShowDialog();
                    if ((fd != null) && (fd.Value == true))
                    {
                        string src = fld.FileName;
                        string SelectedDir = System.IO.Path.GetDirectoryName(src);
                        key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                        key.SetValue("SourceAdobe", SelectedDir);
                        key?.Close();
                        txtsrcdir.Text = src;
                        string fname = "";
                        if (Chk720P.IsChecked == true)
                        {
                            fname = " (Edt720)";
                        }
                        else if (ChkShorts.IsChecked == true)
                        {
                            fname = " (shorts)";
                        }
                        string fn = Path.GetFileNameWithoutExtension(txtsrcdir.Text);
                        string ext = Path.GetExtension(txtsrcdir.Text);
                        string outfile = fn + fname + ext;
                        txtFilename.Text = outfile;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                if (IsLoaded && Ready)
                {
                    ResizeWindows(e.NewSize.Width, e.NewSize.Height,
                        e.WidthChanged, e.HeightChanged);
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        private void btnCloe_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                /// this form is marked for mcu Listbox upgrade
                Close();
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        private void MouseLeaveEventHander(object sender, MouseEventArgs e)
        {
            try
            {
                string CompName;
                if (sender is System.Windows.Controls.CheckBox FormCheckBox)
                {
                    bool CompChecked = false;
                    (CompName, CompChecked) = (FormCheckBox.Name, FormCheckBox.IsChecked.Value);
                    switch (CompName)
                    {
                        case "ComboShortType":
                            {
                                //no event needed
                                break;
                            }
                        case "Chk720P":
                            {
                                bool IsChecked = ChkShorts.IsChecked.Value || CompChecked;
                                SetEditboxes(!IsChecked);
                                if (CompChecked)
                                {
                                    ChkShorts.IsChecked = false;
                                    ChkEnableTrim.IsChecked = false;
                                    ChkCut.IsChecked = false;
                                    //  ComboShortType.Visibility = Visibility.Hidden;
                                }
                                break;
                            }
                        case "ChkShorts":
                            {
                                bool IsChecked = Chk720P.IsChecked.Value || CompChecked;
                                SetEditboxes(!IsChecked);
                                //ComboShortType.SelectedIndex = (!IsChecked) ? -1 : ComboShortType.SelectedIndex;

                                if (CompChecked)
                                {
                                    Chk720P.IsChecked = false;
                                    ChkEnableTrim.IsChecked = false;
                                    ChkCut.IsChecked = false;
                                    //ComboShortType.Visibility = Visibility.Visible;
                                }
                                break;
                            }
                        case "ChkEnableTrim":
                            {
                                bool IsChecked = !ChkShorts.IsChecked.Value || !Chk720P.IsChecked.Value || CompChecked;
                                SetEditboxes(!IsChecked);

                                if (CompChecked)
                                {
                                    Chk720P.IsChecked = false;
                                    ChkShorts.IsChecked = false;
                                    ChkCut.IsChecked = false;
                                    // ComboShortType.Visibility = Visibility.Hidden;
                                }
                                break;
                            }

                        case "ChkElapsed":
                            {
                                RegistryKey key2 = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                                key2.SetValue("Elasped", CompChecked);
                                key2?.Close();
                                TimeSpan st = txtStart.Text.FromStrToTimeSpan();
                                TimeSpan Dur = txtDuration.Text.FromStrToTimeSpan();
                                if (st != TimeSpan.Zero && Dur != TimeSpan.Zero)
                                {
                                    if (ChkElapsed.IsChecked.Value)
                                    {
                                        Dur.Subtract(st);
                                    }
                                    else
                                    {
                                        Dur.Add(st);
                                    }
                                    txtDuration.Text = Dur.ToFFmpeg();
                                    tduration = txtDuration.Text;
                                }

                                break;
                            }
                        case "ChkCut":
                            {
                                bool IsChecked = !ChkShorts.IsChecked.Value || !Chk720P.IsChecked.Value || CompChecked;
                                SetEditboxes(!IsChecked);
                                if (CompChecked)
                                {
                                    Chk720P.IsChecked = false;
                                    ChkShorts.IsChecked = false;
                                    ChkEnableTrim.IsChecked = false;
                                    //ComboShortType.Visibility = Visibility.Hidden;
                                }
                                break;
                            }

                    }
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
        public void SetEditboxes(bool chk)
        {
            try
            {
                txtStart.IsEnabled = !chk;
                txtDuration.IsEnabled = !chk;
                if (!chk)
                {
                    txtStart.Text = tstart;
                    txtDuration.Text = tduration;
                    txtStart.Visibility = Visibility.Visible;
                }
                else
                {
                    tstart = txtStart.Text;
                    tduration = txtDuration.Text;
                    txtStart.Clear();
                    txtDuration.Clear();
                    txtStart.Visibility = Visibility.Hidden;
                }
                txtDuration.Visibility = txtStart.Visibility;
                ChkElapsed.Visibility = txtStart.Visibility;
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }


        private void lstSchedules_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (e.Source is MenuItem mnu && mnu.DataContext is ComplexJobList item2)
                {
                    Chk720P.IsChecked = item2.Is720p;
                    ChkEnableTrim.IsChecked = item2.IsEncodeTrim;
                    //ComboShortType.SelectedIndex = item2.IsCreateShorts;
                    ChkCut.IsChecked = item2.IsCutTrim;
                   // chkDeleteMonitored.IsChecked = item2.IsDeleteMonitoredSource;
                  //  chkPersistantSource.IsChecked = item2.IsPersistentJob;
                  //  txtsrcdir.Text = item2.SourceDirectory;
                    txtdestdir.Text = item2.DestinationDirectory;
                    txtFilename.Text = item2.Filename.Replace(".mp4", "");
                    ReleaseDate.Value = item2.TwitchSchedule;
                    ChkTwitch.IsChecked = item2.IsTwitchStream;
                    ChkMuxer.IsChecked = item2.IsMuxed;
                    if (ChkTwitch.IsChecked.Value || Chk720P.IsChecked.Value || ChkShorts.IsChecked.Value)
                    {
                        SetEditboxes(true);
                    }
                    else
                    {
                        SetEditboxes(false);
                    }
                    txtStart.Text = item2.StartPos.ToFFmpeg().Replace(".000", "");
                    bool Insert = false;
                    TimeSpan Final = TimeSpan.Zero;
                    RegistryKey key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                    bool IsChkElapsedIsChecked = key.GetValueBool("Elapsed", true);
                    key?.Close();

                    TimeSpan st = txtStart.Text.FromStrToTimeSpan();
                    TimeSpan Dur = item2.Duration;
                    if (st != TimeSpan.Zero && Dur != TimeSpan.Zero)
                    {
                        if (!ChkElapsed.IsChecked.Value)
                        {
                            Dur += st;
                        }
                        txtDuration.Text = Dur.ToFFmpeg().Replace(".000", "");
                        tduration = txtDuration.Text;
                    }
                    else
                    {
                        txtDuration.Text = item2.Duration.ToFFmpeg().Replace(".000", "");
                        tduration = txtDuration.Text;
                    }
                    tglflip.IsChecked = !tglflip.IsChecked.Value;
                    btnInject.Visibility = Visibility.Visible;
                    // run list change
                }
                if (e.Source is Button mnu2 && mnu2.DataContext is ComplexJobList item)
                {
                    Chk720P.IsChecked = item.Is720p;
                    ChkEnableTrim.IsChecked = item.IsEncodeTrim;
                    ChkShorts.IsChecked = item.IsShorts;
                    ChkCut.IsChecked = item.IsCutTrim;
                    //chkDeleteMonitored.IsChecked = item.IsDeleteMonitoredSource;
                    //chkPersistantSource.IsChecked = item.IsPersistentJob;
                    txtsrcdir.Text = item.SourceFile;
                    txtdestdir.Text = item.DestinationDirectory;
                    txtFilename.Text = item.Filename.Replace(".mp4", "");
                    ReleaseDate.Value = item.TwitchSchedule;
                    ChkTwitch.IsChecked = item.IsTwitchStream;
                    ChkMuxer.IsChecked = item.IsMuxed;
                    if (ChkTwitch.IsChecked.Value || Chk720P.IsChecked.Value || ChkShorts.IsChecked.Value)
                    {
                        SetEditboxes(true);
                    }
                    else
                    {
                        SetEditboxes(false);
                    }
                    txtStart.Text = item.StartPos.ToFFmpeg().Replace(".000", "");
                    bool Insert = false;
                    TimeSpan Final = TimeSpan.Zero;
                    RegistryKey key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                    bool IsChkElapsedIsChecked = key.GetValueBool("Elapsed", true);
                    key?.Close();
                    TimeSpan st = txtStart.Text.FromStrToTimeSpan();
                    TimeSpan Dur = item.Duration;
                    if (st != TimeSpan.Zero && Dur != TimeSpan.Zero)
                    {
                        if (!ChkElapsed.IsChecked.Value)
                        {
                            Dur += st;
                        }
                        txtDuration.Text = Dur.ToFFmpeg().Replace(".000", "");
                        tduration = txtDuration.Text;
                    }
                    else
                    {
                        txtDuration.Text = item.Duration.ToFFmpeg().Replace(".000", "");
                        tduration = txtDuration.Text;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }



        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                SetupHandlers();

                tglflip.IsChecked = true;
                btnSelectAudio.Visibility = Visibility.Hidden;
                txtSelectAudio.Visibility = Visibility.Hidden;
                RegistryKey key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                string rootfolder = key.GetValueStr("DestinationDir", "c:\\");
                key?.Close();
                Width--;
                Height--;
                Width++;
                Height++;
                txtdestdir.Text = rootfolder;
                var nel = Canvas.GetLeft(btnNew);
                Canvas.SetLeft(tbSource, nel - 99);

                var nel2 = Canvas.GetLeft(tbSource);
                Invoker?.Invoke(this, new CustomParams_Initialize(0));
                LocationChanger.Interval = TimeSpan.FromMilliseconds(10);
                LocationChanger.Tick += LocationChanger_Tick;
                LocationChanger.Start();
                LocationChanged += (s, e) =>
                {
                    LocationChangedTimer.Stop();
                    LocationChangedTimer.Interval = TimeSpan.FromSeconds(3);
                    LocationChangedTimer.Tick += (s1, e1) =>
                    {
                        LocationChangedTimer.Stop();
                        RegistryKey key2 = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                        key2?.SetValue("CSleft", Left);
                        key2?.SetValue("CStop", Top);
                        key2?.Close();
                    };
                    LocationChangedTimer.Start();
                };
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        private void LocationChanger_Tick(object? sender, EventArgs e)
        {
            try
            {
                LocationChanger.Stop();
                RegistryKey key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                var _width = key.GetValue("CSWidth", ActualWidth).ToDouble();
                var _height = key.GetValue("CSHeight", ActualHeight).ToDouble();
                var _left = key.GetValue("CSleft", Left).ToDouble();
                var _top = key.GetValue("CStop", Top).ToDouble();
                key?.Close();
                Left = (Left != _left && _left != 0) ? _left : Left;
                Top = (Top != _top && _top != 0) ? _top : Top;
                Width = (ActualWidth != _width && _width != 0) ? _width : Width;
                Height = (ActualHeight != _height && _height != 0) ? _height : Height;
                Ready = true;
                ResizeWindows(Width, Height, true, true);
            }
            catch (Exception ex)
            {
                ex.LogWrite($"LocationChanger_Tick {MethodBase.GetCurrentMethod()?.Name} {ex.Message} {this}");
            }
        }

        private void btnInject_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RegistryKey key2 = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                key2.SetValue("Elasped", ChkElapsed.IsChecked.Value);
                string RTMP = key2.GetValueStr("RTMP", "rtmp://syd03.contribute.live-video.net/app/live_1061414984_Vu5NrETzHYqB1f4bZO12dxaCOfUkxf");
                key2?.Close();

                string duration = txtDuration.Text;
                if (!ChkElapsed.IsChecked.Value)
                {
                    TimeSpan st = txtStart.Text.FromStrToTimeSpan();
                    TimeSpan dur = txtDuration.Text.FromStrToTimeSpan();
                    if (st != TimeSpan.Zero && dur != TimeSpan.Zero)
                    {
                        dur.Subtract(st);
                        duration = dur.ToFFmpeg();
                    }
                    else duration = txtDuration.Text;
                }
                if (!txtFilename.Text.EndsWith(".mp4"))
                {
                    txtFilename.Text += ".mp4";
                }
                bool IsAdobe = txtdestdir.Text.ToLower() == adobedir.ToLower();
                Nullable<DateTime> twitchdata = null;
                twitchdata = (ReleaseDate.Value.HasValue) ? ReleaseDate.Value.Value : null;
                /*
                  AddRecordDelegate(bool IsXMLSource,bool ISFILESRC,
                  bool IsElapsed, bool Is720P, 
                  bool IsMovie, bool IsYouTube,bool IsShorts, 
                  int IsCreateShorts, bool IsTrimEncode, bool IsCutEncode,
                  bool IsDeleteMonitored, bool IsPersistantSource, 
                  bool IsAdobe, string textstart, 
                  string textduration, 
                  string sourcedirectory,
                  string destFilename, 
                  Nullable<DateTime> twitchschedule = null, 
                  string RTMP = "", 
                  bool IsTwichStream = false, 
                  bool IsMuxed = false, 
                  string MuxData = "");

                new


                  */
                /*DoAddRecord?.Invoke(false,
                    !tbSource.IsChecked.Value,
                    ChkElapsed.IsChecked.Value,
                    Chk720P.IsChecked.Value,
                    false,
                    false,
                    ChkShorts.IsChecked.Value,
                    0,  // number 4
                    ChkEnableTrim.IsChecked.Value,
                    ChkCut.IsChecked.Value,
                    chkDeleteMonitored.IsChecked.Value,
                    chkPersistantSource.IsChecked.Value,
                    IsAdobe,
                    txtStart.Text, duration, 
                    txtsrcdir.Text,
                    txtdestdir.Text + "\\" + txtFilename.Text,
                    twitchdata, 
                    (ChkTwitch.IsChecked.Value ? RTMP : ""), 
                    ChkTwitch.IsChecked.Value,
                    ChkMuxer.IsChecked.Value, 
                txtSelectAudio.Text);
                */
                bool IsXMLSource = false;
                string sRTMP = (ChkTwitch.IsChecked.Value ? RTMP : "");
                string DestFile = txtdestdir.Text + "\\" + txtFilename.Text;
                /*DoAddRecord?.Invoke(txtsrcdir.Text, DestFile, IsXMLSource,
                 !tbSource.IsChecked.Value, ChkElapsed.IsChecked.Value,
                  Chk720P.IsChecked.Value, ChkShorts.IsChecked.Value, 
                  ChkEnableTrim.IsChecked.Value,IsAdobe, 
                  ChkTwitch.IsChecked.Value, ChkMuxer.IsChecked.Value, 0, 
                     txtStart.Text, duration,sRTMP, txtSelectAudio.Text, 0, 
                     twitchdata);*/
                Invoker.Invoke(this, new CustomParams_InjectRecord(
                  txtsrcdir.Text, DestFile, IsXMLSource,
                 !tbSource.IsChecked.Value, ChkElapsed.IsChecked.Value,
                  Chk720P.IsChecked.Value, ChkShorts.IsChecked.Value,
                  ChkEnableTrim.IsChecked.Value, IsAdobe,
                  ChkTwitch.IsChecked.Value, ChkMuxer.IsChecked.Value, 0,
                     txtStart.Text, duration, sRTMP, txtSelectAudio.Text, 0,
                     twitchdata));


            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        public void DialogAgesOnFinish(object sender, int i)
        {
            try
            {
                if (sender is DialogAges d)
                {
                    d = null;
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }


        public void DoSetFilterAge(int a, int b)
        {
            Invoker?.Invoke(this, new CustomParams_SetFilterAge(a, b));
        }
        private void mnuSetAgeFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DialogAgesEntry is null)
                {
                    int min = -1, max = -1;
                    (min, max) = Invoker.InvokeWithReturn<(int, int)>(this, new CustomParams_GetFilterAges());
                    DialogAgesEntry = new DialogAges("Select Age Ranges", min, max,
                        DoSetFilterAge, DialogAgesOnFinish);
                    DialogAgesEntry.ShowActivated = true;
                    DialogAgesEntry.Show();
                }
                else
                {
                    DialogAgesEntry.Focus();
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        public void DestinationDirectoryEntry_OnFinish(object sender, int i)
        {
            try
            {
                if (sender is CustomStringEntry frm) frm = null;
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
        public void SourceDirectoryEntry_OnFinish(object sender, int i)
        {
            try
            {
                if (sender is CustomStringEntry frm)
                {
                    frm = null;
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        public void DestinatinFileEntry_OnFinish(object sender, int i)
        {
            try
            {
                if (sender is CustomStringEntry frm) frm = null;
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
        public void OnKeyPress_Source(Key key, string Data)
        {
            try
            {
                if (key != Key.Enter && key != Key.Next && key != Key.CapsLock
                    && key != Key.Down && key != Key.Up && key != Key.Left && key != Key.Right)
                {
                    FilterClass FilterType = (tglflip.IsChecked.Value) ? FilterClass.Current : FilterClass.Historic;
                    Invoker.Invoke(this, new CustomParams_SetFilterString(Data, FilterTypes.SourceDirectory, FilterType));
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        public void OnKeyPress_DestinationDirection(Key key, string Data)
        {
            try
            {
                if (key != Key.Enter && key != Key.Next && key != Key.CapsLock
                    && key != Key.Down && key != Key.Up && key != Key.Left && key != Key.Right)
                {
                    FilterClass FilterType = (tglflip.IsChecked.Value) ? FilterClass.Current : FilterClass.Historic;
                    Invoker.Invoke(this, new CustomParams_SetFilterString(Data, FilterTypes.DestinationDirectory, FilterType));
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        public void OnKeyPress_DestinationFile(Key key, string Data)
        {
            try
            {
                if (key != Key.Enter && key != Key.Next && key != Key.CapsLock
                    && key != Key.Down && key != Key.Up && key != Key.Left && key != Key.Right)
                {
                    FilterClass FilterType = (tglflip.IsChecked.Value) ? FilterClass.Current : FilterClass.Historic;
                    Invoker.Invoke(this, new CustomParams_SetFilterString(Data, FilterTypes.DestinationFileName, FilterType));
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
        private void mnuSetSourceFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SourceDirectoryEntry is null)
                {
                    FilterClass FilterType = (tglflip.IsChecked.Value) ? FilterClass.Current : FilterClass.Historic;
                    string Filter = Invoker?.InvokeWithReturn<string>(this, new CustomParams_GetFilterString(
                        FilterTypes.SourceDirectory, FilterType));
                    SourceDirectoryEntry = new CustomStringEntry("Filter Source Directory", Filter, OnKeyPress_Source, SourceDirectoryEntry_OnFinish);
                    SourceDirectoryEntry.ShowActivated = true;
                    SourceDirectoryEntry.Show();
                }
                else SourceDirectoryEntry.Focus();

            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }



        private void mnuSetDestinationDirectoryFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DestinationDirectoryEntry is null)
                {
                    FilterClass FilterType = (tglflip.IsChecked.Value) ? FilterClass.Current : FilterClass.Historic;
                    string Filter = Invoker?.InvokeWithReturn<string>(this, new CustomParams_GetFilterString(FilterTypes.DestinationDirectory, FilterType));
                    DestinationDirectoryEntry = new CustomStringEntry("Filter Destination Directory", Filter,
                        OnKeyPress_DestinationDirection, DestinationDirectoryEntry_OnFinish);
                    DestinationDirectoryEntry.ShowActivated = true;
                    DestinationDirectoryEntry.Show();
                }
                else DestinationDirectoryEntry.Focus();
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }

        }

        private void mnuSetDestinationFileFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DestinationFileEntry is null)
                {
                    FilterClass FilterType = (tglflip.IsChecked.Value) ? FilterClass.Current : FilterClass.Historic;
                    string Filter = Invoker?.InvokeWithReturn<string>(this, new CustomParams_GetFilterString(FilterTypes.DestinationFileName, FilterType));
                    DestinationFileEntry = new CustomStringEntry("Filter Destination File", Filter,
                        OnKeyPress_DestinationFile, DestinatinFileEntry_OnFinish);
                    DestinationFileEntry.ShowActivated = true;
                    DestinationFileEntry.Show();
                }
                else DestinationFileEntry.Focus();
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        private void mnuDeleteCurrentSelection_Click(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is MenuItem mnu && mnu.DataContext is ComplexJobList item)
            {
                int id = item.Id.ToInt();
                Invoker?.Invoke(this, new CustomParams_DeleteRecord(id));
            }
            if (e.OriginalSource is MenuItem mnu1 && mnu1.DataContext is ComplexJobHistory itemx)
            {
                int id = itemx.Id.ToInt();
                Invoker?.Invoke(this, new CustomParams_DeleteRecord(id));
            }
        }

        private void ChkTwitch_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ChkTwitch.IsChecked.Value)
                {
                    ReleaseDate.Value = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        private void mnuChangeDestHeaderHistoric_Click(object sender, RoutedEventArgs e)
        {

        }

        private void tbSource_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                lblSourceInfo.Content = (tbSource.IsChecked.Value) ? "Source Directory" : "Source File";
            }
            catch (Exception ex)
            {
                ex.LogWrite($"tbSource_Click {MethodBase.GetCurrentMethod().Name} {ex.Message} {this}");
            }
        }
        private void mnuChangeFilenameHeaderHistoric_Click(object sender, RoutedEventArgs e)
        {

        }

        private void OnMouseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                string CompName, RegKey = "ShortsMasters";
                if (sender is CheckBox chk)
                {
                    if (chk.Name == "ChkShorts") RegKey = "ShortsMasters";
                }
                RegistryKey key = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                string rootfolder = key.GetValueStr(RegKey, "c:\\");
                destinationdir = rootfolder;
                key?.Close();

                if (sender is System.Windows.Controls.CheckBox FormCheckBox)
                {
                    bool CompChecked = false;
                    (CompName, CompChecked) = (FormCheckBox.Name, FormCheckBox.IsChecked.Value);

                    if (CompName != "ChkMuxer")
                    {
                        btnSelectAudio.Visibility = Visibility.Hidden;
                        txtSelectAudio.Visibility = btnSelectAudio.Visibility;
                        txtsrcdir.Width = txtdestdir.Width;

                        lblSourceInfo.Content = "Source Directory";
                    }
                    switch (CompName)
                    {
                        case "ChkMuxer":
                            {
                                bool IsCheckedMux = ChkMuxer.IsChecked.Value || CompChecked;
                                btnSelectAudio.Visibility = IsCheckedMux ? Visibility.Visible : Visibility.Hidden;
                                txtSelectAudio.Visibility = btnSelectAudio.Visibility;
                                int wcd = IsCheckedMux ? 600 : 176;


                                if (IsCheckedMux)
                                {
                                    btnInject.IsEnabled = false;
                                    resizemuxs();
                                    lblSourceInfo.Content = "Source FIles";
                                }
                                else
                                {
                                    btnInject.IsEnabled = true;
                                    lblSourceInfo.Content = "Source Directory";
                                    txtsrcdir.Width = txtdestdir.Width;
                                    var mgn = Canvas.GetLeft(btnSelectDestDir);
                                    Canvas.SetLeft(btnSelectSourceDir, mgn);
                                }







                                Chk720P.IsChecked = false;
                                ChkEnableTrim.IsChecked = false;
                                ChkCut.IsChecked = false;
                                ChkShorts.IsChecked = false;
                                ChkTwitch.IsChecked = false;
                                // ComboShortType.Visibility = Visibility.Hidden;
                                break;
                            }
                        case "Chk720P":
                            {
                                bool IsChecked = ChkShorts.IsChecked.Value || CompChecked;

                                SetEditboxes(IsChecked);
                                if (CompChecked)
                                {
                                    //txtMuxExt.Visibility = (!CompChecked) ? Visibility.Visible : Visibility.Hidden;
                                    //lblmux.Visibility = txtMuxExt.Visibility;

                                    ChkShorts.IsChecked = false;
                                    ChkEnableTrim.IsChecked = false;
                                    ChkCut.IsChecked = false;
                                    txtdestdir.Text = destinationdir;
                                    // ComboShortType.Visibility = Visibility.Hidden;
                                }
                                break;
                            }
                        case "ChkShorts":
                            {
                                bool IsChecked = Chk720P.IsChecked.Value || CompChecked;
                                // ComboShortType.SelectedIndex = (!IsChecked) ? -1 : ComboShortType.SelectedIndex;
                                SetEditboxes(IsChecked);
                                if (CompChecked)
                                {
                                    //.Visibility = (!CompChecked) ? Visibility.Visible : Visibility.Hidden;
                                    //lblmux.Visibility = txtMuxExt.Visibility;

                                    Chk720P.IsChecked = false;
                                    ChkEnableTrim.IsChecked = false;
                                    ChkCut.IsChecked = false;
                                    // ComboShortType.SelectedIndex = 1;
                                    txtdestdir.Text = destinationdir;
                                    // ComboShortType.Visibility = Visibility.Visible;
                                }
                                break;
                            }
                        case "ChkCreateShorts":
                            {
                                bool IsChecked = ChkShorts.IsChecked.Value && CompChecked;
                                //.Visibility = (!CompChecked) ? Visibility.Visible : Visibility.Hidden;
                                //lblmux.Visibility = txtMuxExt.Visibility;

                                SetEditboxes(IsChecked);
                                //ComboShortType.SelectedIndex = (!IsChecked) ? -1 : ComboShortType.SelectedIndex;
                                break;
                            }

                        case "ChkTwitch":
                            {
                                if (CompChecked)
                                {
                                    //txtMuxExt.Visibility = (!CompChecked) ? Visibility.Visible : Visibility.Hidden;
                                    //lblmux.Visibility = txtMuxExt.Visibility;
                                    //  ComboShortType.SelectedIndex = -1;// IsChecked = false;
                                    Chk720P.IsChecked = false;
                                    ChkEnableTrim.IsChecked = false;
                                    ChkCut.IsChecked = false;
                                    //ComboShortType.Visibility = Visibility.Hidden;
                                }

                                ReleaseDate.Visibility = CompChecked ? Visibility.Visible : Visibility.Hidden;
                                SetEditboxes(!CompChecked);
                                break;
                            }

                        case "ChkEnableTrim":
                            {
                                bool IsChecked = !ChkShorts.IsChecked.Value || !Chk720P.IsChecked.Value || CompChecked;
                                //txtMuxExt.Visibility = (!CompChecked) ? Visibility.Visible : Visibility.Hidden;
                                //lblmux.Visibility = txtMuxExt.Visibility;

                                SetEditboxes(!IsChecked);
                                if (CompChecked)
                                {
                                    Chk720P.IsChecked = false;
                                    ChkShorts.IsChecked = false;
                                    ChkCut.IsChecked = false;
                                    txtdestdir.Text = adobedir;
                                    //  ComboShortType.Visibility = Visibility.Hidden;
                                }
                                break;
                            }
                        case "ChkElapsed":
                            {
                                RegistryKey key2 = "SOFTWARE\\VideoProcessor".OpenSubKey(Registry.CurrentUser);
                                key2.SetValue("Elasped", ChkElapsed.IsChecked.Value);
                                TimeSpan st = txtStart.Text.FromStrToTimeSpan();
                                TimeSpan Dur = txtDuration.Text.FromStrToTimeSpan();
                                if (st != TimeSpan.Zero && Dur != TimeSpan.Zero)
                                {
                                    if (CompChecked)
                                    {
                                        Dur -= st;
                                    }
                                    else
                                    {
                                        Dur += st;
                                    }
                                    txtDuration.Text = Dur.ToFFmpeg().Replace(".000", "");
                                    tduration = txtDuration.Text;
                                }
                                key2?.Close();
                                break;
                            }
                        case "ChkCut":
                            {
                                bool IsChecked = !ChkShorts.IsChecked.Value || !Chk720P.IsChecked.Value || CompChecked;
                                SetEditboxes(!IsChecked);
                                if (CompChecked)
                                {
                                    //txtMuxExt.Visibility = (!CompChecked) ? Visibility.Visible : Visibility.Hidden;
                                    //lblmux.Visibility = txtMuxExt.Visibility;

                                    Chk720P.IsChecked = false;
                                    ChkShorts.IsChecked = false;
                                    ChkEnableTrim.IsChecked = false;
                                    txtdestdir.Text = adobedir;

                                }
                                break;
                            }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }

        private void resizemuxs()
        {
            lblSourceInfo.Content = "Source Files";
            txtsrcdir.Width = (CnvMedialElements.ActualWidth / 2) - 110;
            txtSelectAudio.Width = txtsrcdir.Width;
            var mgn = Canvas.GetLeft(btnSelectDestDir);
            Canvas.SetLeft(btnSelectAudio, mgn);
            var mgn2 = Canvas.GetLeft(txtsrcdir) + txtsrcdir.Width + 10;
            Canvas.SetLeft(btnSelectSourceDir, mgn2);
            var btn2 = Canvas.GetLeft(btnSelectAudio);
            btn2 = btn2 - txtSelectAudio.Width - 10;
            Canvas.SetLeft(txtSelectAudio, btn2);
        }

        private void keyupEventHandler(object sender, KeyEventArgs e)
        {
            try
            {
                string CompName;
                if (sender is System.Windows.Controls.TextBox FormTextBox)
                {
                    CompName = FormTextBox.Name;
                    if (e.Key == Key.Enter)
                    {
                        switch (CompName)
                        {
                            case "txtsrcdir":
                                {
                                    txtdestdir.Focus();
                                    break;
                                }
                            case "txtdestdir":
                                {
                                    txtFilename.Focus();
                                    break;
                                }
                            case "txtFilename":
                                {
                                    chkDeleteMonitored.Focus();
                                    break;
                                }
                            case "txtStart":
                                {
                                    txtDuration.Focus();
                                    break;
                                }
                            case "txtDuration":
                                {
                                    ChkElapsed.Focus();
                                    break;
                                }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Chk720P.IsChecked = false;
                ChkShorts.IsChecked = false;
                ChkCut.IsChecked = false;
                chkDeleteMonitored.IsChecked = false;
                chkPersistantSource.IsChecked = false;
                ChkEnableTrim.IsChecked = false;
                txtStart.Clear();
                txtStart.IsEnabled = true;
                txtDuration.Clear();
                txtDuration.IsEnabled = true;
                tstart = "";
                tduration = "";
                txtsrcdir.Clear();
                txtdestdir.Clear();
                txtFilename.Clear();
                ChkMuxer.IsChecked = false;

                btnSelectAudio.Visibility = Visibility.Hidden;
                txtSelectAudio.Visibility = btnSelectAudio.Visibility;
                txtsrcdir.Width = 710;
                var mgn = btnSelectSourceDir.Margin;
                mgn.Left = 865;
                btnSelectSourceDir.Margin = mgn;
                lblSourceInfo.Content = "Source Directory";
                SetEditboxes(false);
            }
            catch (Exception ex)
            {
                ex.LogWrite(MethodBase.GetCurrentMethod().Name);
            }
        }
    }
}
