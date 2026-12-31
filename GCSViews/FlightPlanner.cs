using DotSpatial.Data;
using DotSpatial.Projections;
using GeoUtility.GeoSystem;
using GeoUtility.GeoSystem.Base;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Ionic.Zip;
using log4net;
using MissionPlanner.ArduPilot;
using MissionPlanner.Controls;
using MissionPlanner.Grid;
using MissionPlanner.Maps;
using MissionPlanner.Plugin;
using MissionPlanner.Properties;
using MissionPlanner.Utilities;
using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;
using SharpKml.Base;
using SharpKml.Dom;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
#if !LIB
using GDAL;
#endif
using GeoAPI.CoordinateSystems;
using GeoAPI.CoordinateSystems.Transformations;
using Feature = SharpKml.Dom.Feature;
using Formatting = Newtonsoft.Json.Formatting;
using ILog = log4net.ILog;
using Placemark = SharpKml.Dom.Placemark;
using Point = System.Drawing.Point;
using Resources = MissionPlanner.Properties.Resources;
using Newtonsoft.Json;
using MissionPlanner.ArduPilot.Mavlink;
using System.Drawing.Imaging;
using SharpKml.Engine;
using MissionPlanner.Controls.Waypoints;
using static IronPython.Modules._ast;
using SixLabors.ImageSharp.PixelFormats;
using ZedGraph;
using Renci.SshNet.Common;
using Dowding.Model;
using static MissionPlanner.Controls.ConnectionControl;
using System.Runtime.InteropServices;
using Xamarin.Essentials;




namespace MissionPlanner.GCSViews
{
    

    public partial class FlightPlanner : MyUserControl, IDeactivate, IActivate
    {
        // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem  private static readonly Dictionary<string, List<Locationwp>> MissionCacheByMav =
        // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem    new Dictionary<string, List<Locationwp>>();

        private class MissionCache // 18nov2026_PlannerMapHomeProblem
        {
            public double HomeLat { get; set; }
            public double HomeLng { get; set; }
            public double HomeAlt { get; set; }

            public List<Locationwp> Waypoints { get; set; }
        }

        private static readonly Dictionary<string, MissionCache> MissionCacheByMav =
            new Dictionary<string, MissionCache>();
        private MAVLink.MAV_MISSION_TYPE? _lastMissionTypeForCache;
        private static readonly string MissionPerMavDirectory =
            Path.Combine(Settings.GetDataDirectory(), "missions-per-mav");

        // 14july2026_placeholderForTextbox start
            //[DllImport("user32.dll", CharSet = CharSet.Unicode)]
            //private static extern Int32 SendMessage(IntPtr hWnd, int msg, IntPtr wp, string lp);
            //private const int EM_SETCUEBANNER = 0x1501;
        // 14july2026_placeholderForTextbox end
        public FlightPlanner()
        {
            InitializeComponent();
            Init();
        }

        

        private void but_mincommands_Click(object sender, System.EventArgs e)
        {
            if (panelWaypoints.Height <= 30)
            {
                panelWaypoints.Height = 166;
                but_mincommands.Text = @"˅";
            }
            else
            {
                panelWaypoints.Height = but_mincommands.Height;
                but_mincommands.Text = @"˄";
            }
        }

        public static GMapOverlay airportsoverlay;
        public static GMapOverlay objectsoverlay;
        public static GMapOverlay poioverlay = new GMapOverlay("POI");
        public static GMapOverlay polygonsoverlay;
        public static GMapOverlay routesoverlay;
        static public Object thisLock = new Object();
        public bool quickadd;
        internal GMapPolygon drawnpolygon;
        internal PointLatLng MouseDownEnd;
        internal string wpfilename;
        private string currentPlanFileForMarkerColor;

        // Marker color order for shifted plans.
        // _01 uses index 0, _02 uses index 1, etc. Wraps if more plans exist.
        // Change this list to update the plan marker colors.
        private static readonly GMarkerGoogleType[] PlanMarkerColorOrder =
        {
            GMarkerGoogleType.green,  // _01 (master)
            GMarkerGoogleType.purple,  // _02 (violet ledu)
            GMarkerGoogleType.yellow,   // _03
            GMarkerGoogleType.blue,    // _04
            GMarkerGoogleType.orange,  // _05
            GMarkerGoogleType.red      // _06
        };
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static Propagation prop;
        private static GMapOverlay rallypointoverlay;
        private static string zone = "50s";
        private readonly Random rnd = new Random();
        public GMapMarker center = new GMarkerGoogle(new PointLatLng(0.0, 0.0), GMarkerGoogleType.none);
        private Dictionary<string, string[]> cmdParamNames = new Dictionary<string, string[]>();
        private Dictionary<string, double[]> cmdParamMultipliers = new Dictionary<string, double[]>();
        private GMapMarkerRect CurentRectMarker;
        private altmode currentaltmode = (altmode) Settings.Instance.GetInt32("FPaltmode", (int)altmode.Relative);
        private GMapMarker CurrentGMapMarker;
        public GMapMarker currentMarker;
        private GMapMarkerPOI CurrentPOIMarker;
        private GMapMarkerRallyPt CurrentRallyPt;
        public GMapOverlay drawnpolygonsoverlay;
        private bool fetchpathrip;
        public GMapOverlay geofenceoverlay;
        public GMapPolygon geofencepolygon;
        private bool grid;
        // Selected marker tags for group operations (e.g. "1", "2", ..., "H")
        private HashSet<string> groupmarkers = new HashSet<string>();
        private List<List<Locationwp>> history = new List<List<Locationwp>>();
        private bool isMouseClickOffMenu;
        private bool isMouseDown;
        private bool isMouseDraging;
        public GMapOverlay kmlpolygonsoverlay;
        private string startupWPradius = "5.0";

        /// <summary>
        /// Try to reduce the number of map position changes generated by the code
        /// </summary>
        private DateTime lastmapposchange = DateTime.MinValue;

        private DateTime mapupdate = DateTime.MinValue;
        private string mobileGpsLog = string.Empty;
        private PointLatLng MouseDownStart;
        private PointLatLngAlt mouseposdisplay = new PointLatLngAlt(0, 0);
        private WPOverlay wpOverlay;
        private bool polygongridmode;
        private MissionPlanner.Controls.Icon.Polygon polyicon = new MissionPlanner.Controls.Icon.Polygon();
        private MissionPlanner.Controls.Icon.Zoom zoomicon = new MissionPlanner.Controls.Icon.Zoom();
        private ComponentResourceManager rm = new ComponentResourceManager(typeof(FlightPlanner));
        private int selectedrow;
        private bool sethome;
        private bool splinemode;
        private PointLatLng startmeasure;
        public GMapOverlay top;
        public GMapPolygon wppolygon;
        private GMapMarker CurrentMidLine;


        public void Init()
        {
            instance = this;



            // config map
            MainMap.CacheLocation = Settings.GetDataDirectory() +
                                    "gmapcache" + Path.DirectorySeparatorChar;

            MainMap.OnPositionChanged += MainMap_OnCurrentPositionChanged;
            MainMap.OnTileLoadStart += MainMap_OnTileLoadStart;
            MainMap.OnTileLoadComplete += MainMap_OnTileLoadComplete;
            MainMap.OnMarkerClick += MainMap_OnMarkerClick;
            MainMap.OnMapZoomChanged += MainMap_OnMapZoomChanged;
            MainMap.OnMapTypeChanged += MainMap_OnMapTypeChanged;
            MainMap.MouseMove += MainMap_MouseMove;
            MainMap.MouseDown += MainMap_MouseDown;
            MainMap.MouseUp += MainMap_MouseUp;
            MainMap.OnMarkerEnter += MainMap_OnMarkerEnter;
            MainMap.OnMarkerLeave += MainMap_OnMarkerLeave;

            MainMap.MapScaleInfoEnabled = false;
            MainMap.ScalePen = new Pen(Color.Red);

            MainMap.DisableFocusOnMouseEnter = true;

            MainMap.ForceDoubleBuffer = false;

            //WebRequest.DefaultWebProxy.Credentials = System.Net.CredentialCache.DefaultCredentials;

            // get map type
            comboBoxMapType.ValueMember = "Name";
            comboBoxMapType.DataSource = GMapProviders.List.ToArray();
            comboBoxMapType.SelectedItem = MainMap.MapProvider;

            comboBoxMapType.SelectedValueChanged += comboBoxMapType_SelectedValueChanged;

            MainMap.RoutesEnabled = true;

            //MainMap.MaxZoom = 18;

            // get zoom
            MainMap.MinZoom = 0;
            MainMap.MaxZoom = 17;

            // draw this layer first
            kmlpolygonsoverlay = new GMapOverlay("kmlpolygons");
            MainMap.Overlays.Add(kmlpolygonsoverlay);

            geofenceoverlay = new GMapOverlay("geofence");
            MainMap.Overlays.Add(geofenceoverlay);

            rallypointoverlay = new GMapOverlay("rallypoints");
            MainMap.Overlays.Add(rallypointoverlay);

            routesoverlay = new GMapOverlay("routes");
            MainMap.Overlays.Add(routesoverlay);

            polygonsoverlay = new GMapOverlay("polygons");
            MainMap.Overlays.Add(polygonsoverlay);

            airportsoverlay = new GMapOverlay("airports");
            MainMap.Overlays.Add(airportsoverlay);

            objectsoverlay = new GMapOverlay("objects");
            MainMap.Overlays.Add(objectsoverlay);

            drawnpolygonsoverlay = new GMapOverlay("drawnpolygons");
            MainMap.Overlays.Add(drawnpolygonsoverlay);

            MainMap.Overlays.Add(poioverlay);

            prop = new Propagation(MainMap);

            top = new GMapOverlay("top");
            //MainMap.Overlays.Add(top);

            objectsoverlay.Markers.Clear();

            // set current marker
            currentMarker = new GMarkerGoogle(MainMap.Position, GMarkerGoogleType.red);
            //top.Markers.Add(currentMarker);

            // map center
            center = new GMarkerGoogle(MainMap.Position, GMarkerGoogleType.none);
            top.Markers.Add(center);

            MainMap.Zoom = 3;

            CMB_altmode.DisplayMember = "Value";
            CMB_altmode.ValueMember = "Key";
            CMB_altmode.DataSource = EnumTranslator.EnumToList<altmode>();

            //set default
            CMB_altmode.SelectedItem = altmode.Relative;

            cmb_missiontype.DataSource = new List<MAVLink.MAV_MISSION_TYPE>()
                {MAVLink.MAV_MISSION_TYPE.MISSION, MAVLink.MAV_MISSION_TYPE.FENCE, MAVLink.MAV_MISSION_TYPE.RALLY};

            updateCMDParams();

            foreach (DataGridViewColumn commandsColumn in Commands.Columns)
            {
                if (commandsColumn is DataGridViewTextBoxColumn)
                    commandsColumn.CellTemplate.Value = "0";
            }

            Commands.Columns[Delete.Index].CellTemplate.Value = "X";
            Commands.Columns[Up.Index].CellTemplate.Value = Resources.up;
            Commands.Columns[Down.Index].CellTemplate.Value = Resources.down;

            Up.Image = Resources.up;
            Down.Image = Resources.down;


            Frame.DisplayMember = "Value";
            Frame.ValueMember = "Key";
            Frame.DataSource = EnumTranslator.EnumToList<altmode>();

            updateMapType(null, null);

            // hide the map to prevent redraws when its loaded
            panelMap.Visible = false;


            // setup geofence
            List<PointLatLng> polygonPoints = new List<PointLatLng>();
            geofencepolygon = new GMapPolygon(polygonPoints, "geofence");
            geofencepolygon.Stroke = new Pen(Color.Pink, 5);
            geofencepolygon.Fill = Brushes.Transparent;

            //setup drawnpolgon
            List<PointLatLng> polygonPoints2 = new List<PointLatLng>();
            drawnpolygon = new GMapPolygon(polygonPoints2, "drawnpoly");
            drawnpolygon.Stroke = new Pen(Color.Red, 2);
            drawnpolygon.Fill = Brushes.Transparent;

            /*
            var timer = new System.Timers.Timer();

            // 2 second
            timer.Interval = 2000;
            timer.Elapsed += updateMapType;

            timer.Start();
            */
        }

        public static FlightPlanner instance { get; set; }

        public List<PointLatLngAlt> pointlist { get; set; } = new List<PointLatLngAlt>();


        public void Activate()
        {
            timer1.Start();

            // hide altmode if old copter version
            if (MainV2.comPort.BaseStream != null && MainV2.comPort.BaseStream.IsOpen && MainV2.comPort.MAV.cs.firmware == Firmwares.ArduCopter2 &&
                MainV2.comPort.MAV.cs.version < new Version(3, 3))
            {
                CMB_altmode.Visible = false;
            }
            else
            {
                CMB_altmode.Visible = true;
            }

            // hide spline wp options if not arducopter
            if (MainV2.comPort.MAV.cs.firmware == Firmwares.ArduCopter2)
                CHK_splinedefault.Visible = true;
            else
                CHK_splinedefault.Visible = false;

            chk_usemavftp.Checked = Settings.Instance.GetBoolean("UseMissionMAVFTP", false);

            updateHome();

            setWPParams();

            updateCMDParams();

            updateDisplayView();

            try
            {
                int.Parse(TXT_DefaultAlt.Text);
            }
            catch
            {
                CustomMessageBox.Show("Please fix your default alt value");
                TXT_DefaultAlt.Text = (50 * CurrentState.multiplieralt).ToString("0");
            }

            RestoreMissionForCurrentMav();
            _lastMissionTypeForCache = (MAVLink.MAV_MISSION_TYPE?) cmb_missiontype?.SelectedValue;
        }

        public void Deactivate()
        {
            CacheMissionForCurrentMav();
            config(true);
            timer1.Stop();
        }

        private string GetMissionCacheKey()
        {
            var portname = MainV2.comPort?.BaseStream?.PortName ?? "NOPORT";
            var sysid = MainV2.comPort?.sysidcurrent ?? 0;
            var compid = MainV2.comPort?.compidcurrent ?? 0;
            var mtype = (MAVLink.MAV_MISSION_TYPE?) cmb_missiontype?.SelectedValue ?? MAVLink.MAV_MISSION_TYPE.MISSION;

            return $"{portname}:{sysid}:{compid}:{(int) mtype}";
        }

        private string GetMissionCacheKey(MAVLink.MAV_MISSION_TYPE missionType)
        {
            var portname = MainV2.comPort?.BaseStream?.PortName ?? "NOPORT";
            var sysid = MainV2.comPort?.sysidcurrent ?? 0;
            var compid = MainV2.comPort?.compidcurrent ?? 0;
            return $"{portname}:{sysid}:{compid}:{(int) missionType}";
        }

        private void CacheMissionForCurrentMav()
        {
            try
            {
                if (Disposing || IsDisposed)
                    return;

                if (cmb_missiontype?.SelectedValue == null)
                    return;
                // COMMENTED UNDER PlannerMapHomeProblem START
                //var key = GetMissionCacheKey();
                //var list = GetCommandList();
                //var missionType = (MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue;

                //lock (MissionCacheByMav)
                //{
                //    MissionCacheByMav[key] = list;
                //}

                //PersistMissionToDisk(missionType, list);
                // COMMENTED UNDER PlannerMapHomeProblem END

                // PlannerMapHomeProblem START
                var key = GetMissionCacheKey();
                var list = GetCommandList();
                var missionType = (MAVLink.MAV_MISSION_TYPE)cmb_missiontype.SelectedValue;

                var cache = new MissionCache
                {
                    HomeLat = double.Parse(TXT_homelat.Text),
                    HomeLng = double.Parse(TXT_homelng.Text),
                    HomeAlt = double.Parse(TXT_homealt.Text),
                    Waypoints = list.Select(a => (Locationwp)a).ToList()
                };

                lock (MissionCacheByMav)
                {
                    MissionCacheByMav[key] = cache;
                }

                PersistMissionToDisk(missionType, list);
                // PlannerMapHomeProblem END
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        private string GetMissionFilePath(MAVLink.MAV_MISSION_TYPE missionType)
        {
            var portname = MainV2.comPort?.BaseStream?.PortName ?? "NOPORT";
            var sysid = MainV2.comPort?.sysidcurrent ?? 0;
            var compid = MainV2.comPort?.compidcurrent ?? 0;

            // normalize port name for windows filenames
            foreach (var c in Path.GetInvalidFileNameChars())
                portname = portname.Replace(c, '_');

            var ext = missionType == MAVLink.MAV_MISSION_TYPE.MISSION ? "mission" : "waypoints";

            return Path.Combine(MissionPerMavDirectory, $"{portname}_sys{sysid}_comp{compid}_{missionType}.{ext}");
        }

        private void PersistMissionToDisk(MAVLink.MAV_MISSION_TYPE missionType, List<Locationwp> list)
        {
            try
            {
                Directory.CreateDirectory(MissionPerMavDirectory);

                var file = GetMissionFilePath(missionType);

                if (missionType == MAVLink.MAV_MISSION_TYPE.MISSION)
                {
                    // Persist as .mission (JSON) for best fidelity
                    var withHome = list.Select(a => (Locationwp) a).ToList();

                    Locationwp home = new Locationwp();
                    try
                    {
                        home.id = (ushort) MAVLink.MAV_CMD.WAYPOINT;
                        home.lat = (double.Parse(TXT_homelat.Text));
                        home.lng = (double.Parse(TXT_homelng.Text));
                        home.alt = (float.Parse(TXT_homealt.Text) / CurrentState.multiplieralt);
                    }
                    catch
                    {
                        // ignore invalid home
                    }

                    withHome.Insert(0, home);

                    var format =
                        MissionFile.ConvertFromLocationwps(withHome, (byte) (altmode) CMB_altmode.SelectedValue);
                    MissionFile.WriteFile(file, format);
                    Console.WriteLine("###############" + file );
                    return;
                }

                // Fence/Rally: persist as .waypoints (QGC WPL 110) without adding Home.
                WriteQgcWpl110(file, list, includeHome: false);
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        private List<Locationwp> TryLoadMissionFromDisk(MAVLink.MAV_MISSION_TYPE missionType)
        {
            try
            {
                var file = GetMissionFilePath(missionType);
                if (!File.Exists(file))
                    return null;

                if (file.EndsWith(".mission", StringComparison.OrdinalIgnoreCase))
                {
                    var format = MissionFile.ReadFile(file);
                    var cmds = MissionFile.ConvertToLocationwps(format);
                    // Mission files include home at index 0
                    if (cmds.Count > 0)
                        cmds.RemoveAt(0);
                    return cmds;
                }

                // .waypoints: first line is header, WaypointFile parses it
                var cmds2 = WaypointFile.ReadWaypointFile(file);
                // Fence/Rally files don’t include home; Mission files do. For safety: if fence/rally and first looks like home, drop it.
                if ((missionType == MAVLink.MAV_MISSION_TYPE.FENCE || missionType == MAVLink.MAV_MISSION_TYPE.RALLY) &&
                    cmds2.Count > 0 && cmds2[0].id == (ushort) MAVLink.MAV_CMD.WAYPOINT)
                {
                    cmds2.RemoveAt(0);
                }

                return cmds2;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return null;
            }
        }

        private void WriteQgcWpl110(string file, List<Locationwp> list, bool includeHome)
        {
            using (StreamWriter sw = new StreamWriter(file))
            {
                sw.WriteLine("QGC WPL 110");

                int seq = 0;
                if (includeHome)
                {
                    try
                    {
                        sw.WriteLine("0\t1\t0\t16\t0\t0\t0\t0\t" +
                                     double.Parse(TXT_homelat.Text).ToString("0.0000000", new CultureInfo("en-US")) +
                                     "\t" +
                                     double.Parse(TXT_homelng.Text).ToString("0.0000000", new CultureInfo("en-US")) +
                                     "\t" +
                                     (double.Parse(TXT_homealt.Text) / CurrentState.multiplieralt).ToString("0.000000",
                                         new CultureInfo("en-US")) +
                                     "\t1");
                        seq = 1;
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                        sw.WriteLine("0\t1\t0\t0\t0\t0\t0\t0\t0\t0\t0\t1");
                        seq = 1;
                    }
                }

                for (int a = 0; a < list.Count; a++)
                {
                    var wp = list[a];
                    ushort mode = wp.id;

                    sw.Write((a + seq)); // seq
                    sw.Write("\t" + 0); // current
                    sw.Write("\t" + ((int) CMB_altmode.SelectedValue).ToString()); // frame (best-effort)
                    sw.Write("\t" + mode);
                    sw.Write("\t" + wp.p1.ToString("0.00000000", new CultureInfo("en-US")));
                    sw.Write("\t" + wp.p2.ToString("0.00000000", new CultureInfo("en-US")));
                    sw.Write("\t" + wp.p3.ToString("0.00000000", new CultureInfo("en-US")));
                    sw.Write("\t" + wp.p4.ToString("0.00000000", new CultureInfo("en-US")));
                    sw.Write("\t" + wp.lat.ToString("0.00000000", new CultureInfo("en-US")));
                    sw.Write("\t" + wp.lng.ToString("0.00000000", new CultureInfo("en-US")));
                    sw.Write("\t" + wp.alt.ToString("0.000000", new CultureInfo("en-US")));
                    sw.Write("\t" + 1);
                    sw.WriteLine("");
                }
            }
        }

        private void RestoreMissionForCurrentMav()
        {
            try
            {
                if (Disposing || IsDisposed)
                    return;

                if (cmb_missiontype?.SelectedValue == null)
                    return;

                var key = GetMissionCacheKey();
                // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem START
                //List<Locationwp> cached = null;
                //lock (MissionCacheByMav)
                //{
                //    if (MissionCacheByMav.TryGetValue(key, out var temp) && temp != null)
                //        cached = temp.Select(a => (Locationwp) a).ToList();
                //}
                // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem END

                // 18nov2026_PlannerMapHomeProblem START
                MissionCache cached = null;

                lock (MissionCacheByMav)
                {
                    if (MissionCacheByMav.TryGetValue(key, out var temp) && temp != null)
                    {
                        cached = new MissionCache
                        {
                            HomeLat = temp.HomeLat,
                            HomeLng = temp.HomeLng,
                            HomeAlt = temp.HomeAlt,
                            Waypoints = temp.Waypoints?
                                .Select(a => (Locationwp)a)
                                .ToList()
                        };
                    }
                }
                // 18nov2026_PlannerMapHomeProblem END

                // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem START
                //if (cached != null)
                //{
                //    processToScreen(cached, append: false);
                //    writeKML();
                //    return;
                //} // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem END

                // 18nov2026_PlannerMapHomeProblem START
                if (cached != null)
                {
                    // Restore home coordinates
                    TXT_homelat.Text = cached.HomeLat.ToString();
                    TXT_homelng.Text = cached.HomeLng.ToString();
                    TXT_homealt.Text = cached.HomeAlt.ToString("0.00");

                    // Restore actual waypoints only
                    processToScreen(cached.Waypoints ?? new List<Locationwp>(),append: false,checkHome: false); 

                    writeKML();
                    return;
                } // 18nov2026_PlannerMapHomeProblem END

                // disk fallback (persists across reloads/app restarts)
                var missionType = (MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue;
                var disk = TryLoadMissionFromDisk(missionType);
                if (disk != null)
                {
                    processToScreen(disk, append: false);
                    writeKML();
                    return;
                }

                // fallback to the currently selected vehicle's downloaded points
                if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.RALLY)
                {
                    BUT_Add.Visible = false;
                    processToScreen(MainV2.comPort.MAV.rallypoints.Select(a => (Locationwp) a.Value).ToList());
                }
                else if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.FENCE)
                {
                    BUT_Add.Visible = false;
                    processToScreen(MainV2.comPort.MAV.fencepoints.Select(a => (Locationwp) a.Value).ToList());
                }
                else
                {
                    BUT_Add.Visible = true;
                    processToScreen(MainV2.comPort.MAV.wps.Select(a => (Locationwp) a.Value).ToList());
                }

                writeKML();
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        bool ctrlA = false;
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            //CTRL + A
            // Select all plan markers on the map (including Home "H") for group drag.
            if (keyData == (Keys.Control | Keys.A) && (MainMap?.Focused == true || MainMap?.ContainsFocus == true))
            {
                ctrlA = true;
                try
                {
                    groupmarkers.Clear();

                    var wp = MainMap.Overlays.FirstOrDefault(a => a.Id == "WPOverlay");
                    if (wp != null)
                    {
                        foreach (var marker in wp.Markers)
                            groupmarkeradd(marker);
                    }

                    // Refresh to show selection highlight (no writeKML here, it would rebuild markers).
                    MainMap.Refresh();
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                }

                return true;
            }

            // undo
            if (keyData == (Keys.Control | Keys.Z))
            {
                if (history.Count > 0)
                {
                    int no = history.Count - 1;
                    var pop = history[no];
                    history.RemoveAt(no);
                    WPtoScreen(pop);
                }

                return true;
            }

            // open wp file
            if (keyData == (Keys.Control | Keys.O))
            {
                loadWPFileToolStripMenuItem_Click(null, null);
                return true;
            }

            // save wp file
            if (keyData == (Keys.Control | Keys.S))
            {
                saveWPFileToolStripMenuItem_Click(null, null);
                return true;
            }

            if (keyData == (Keys.Control | Keys.N))
            {
                GMapControl.GDI = !GMapControl.GDI;
                return true;
            }

            if (keyData == (Keys.Control | Keys.M))
            {
                // get the command list from the datagrid
                var commandlist = GetCommandList();
                MainV2.comPort.MAV.wps[0] = new Locationwp().Set(MainV2.comPort.MAV.cs.PlannedHomeLocation.Lat,
                    MainV2.comPort.MAV.cs.PlannedHomeLocation.Lng, MainV2.comPort.MAV.cs.PlannedHomeLocation.Alt, 0);
                int a = 1;
                commandlist.ForEach(i =>
                {
                    MAVLink.mavlink_mission_item_int_t item = i;
                    item.seq = (ushort) a;
                    MainV2.comPort.MAV.wps[a] = item;
                    a++;
                });

                return true;
            }

            if (keyData == (Keys.Control | Keys.F | Keys.Shift))
            {
                but_writewpfast_Click(this, EventArgs.Empty);
            }
            if (keyData == (Keys.Control | Keys.W | Keys.Shift))
            {
                BUT_write_Click(this, EventArgs.Empty);
            }
            if (keyData == (Keys.Control | Keys.R | Keys.Shift))
            {
                BUT_read_Click(this, EventArgs.Empty);
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        public enum altmode
        {
            Relative = MAVLink.MAV_FRAME.GLOBAL_RELATIVE_ALT,
            Absolute = MAVLink.MAV_FRAME.GLOBAL,
            Terrain = MAVLink.MAV_FRAME.GLOBAL_TERRAIN_ALT
        }

        public static RectLatLng GetBoundingLayer(GMapOverlay o)
        {
            RectLatLng ret = RectLatLng.Empty;

            double left = double.MaxValue;
            double top = double.MinValue;
            double right = double.MinValue;
            double bottom = double.MaxValue;

            if (o.IsVisibile)
            {
                foreach (var m in o.Markers)
                {
                    if (m.IsVisible)
                    {
                        // left
                        if (m.Position.Lng < left)
                        {
                            left = m.Position.Lng;
                        }

                        // top
                        if (m.Position.Lat > top)
                        {
                            top = m.Position.Lat;
                        }

                        // right
                        if (m.Position.Lng > right)
                        {
                            right = m.Position.Lng;
                        }

                        // bottom
                        if (m.Position.Lat < bottom)
                        {
                            bottom = m.Position.Lat;
                        }
                    }
                }

                foreach (GMapRoute route in o.Routes)
                {
                    if (route.IsVisible && route.From.HasValue && route.To.HasValue)
                    {
                        foreach (PointLatLng p in route.Points)
                        {
                            // left
                            if (p.Lng < left)
                            {
                                left = p.Lng;
                            }

                            // top
                            if (p.Lat > top)
                            {
                                top = p.Lat;
                            }

                            // right
                            if (p.Lng > right)
                            {
                                right = p.Lng;
                            }

                            // bottom
                            if (p.Lat < bottom)
                            {
                                bottom = p.Lat;
                            }
                        }
                    }
                }

                foreach (GMapPolygon polygon in o.Polygons)
                {
                    if (polygon.IsVisible)
                    {
                        foreach (PointLatLng p in polygon.Points)
                        {
                            // left
                            if (p.Lng < left)
                            {
                                left = p.Lng;
                            }

                            // top
                            if (p.Lat > top)
                            {
                                top = p.Lat;
                            }

                            // right
                            if (p.Lng > right)
                            {
                                right = p.Lng;
                            }

                            // bottom
                            if (p.Lat < bottom)
                            {
                                bottom = p.Lat;
                            }
                        }
                    }
                }
            }

            if (left != double.MaxValue && right != double.MinValue && top != double.MinValue &&
                bottom != double.MaxValue)
            {
                ret = RectLatLng.FromLTRB(left, top, right, bottom);
            }

            return ret;
        }

        public int AddCommand(MAVLink.MAV_CMD cmd, double p1, double p2, double p3, double p4, double x, double y,
            double z, object tag = null)
        {
            selectedrow = Commands.Rows.Add();

            FillCommand(this.selectedrow, cmd, p1, p2, p3, p4, x, y, z, tag);

            writeKML();

            return selectedrow;
        }

        /// <summary>
        /// Used to create a new WP
        /// </summary>
        /// <param name="lat"></param>
        /// <param name="lng"></param>
        /// <param name="alt"></param>
        public void AddWPToMap(double lat, double lng, int alt)
        {
            if (polygongridmode)
            {
                addPolygonPointToolStripMenuItem_Click(null, null);
                return;
            }

            if (sethome)
            {
                sethome = false;
                callMeDrag("H", lat, lng, alt);
                return;
            }

            // 230ct2026_TurnLimitMap start
            // NEW: Validate the turn before creating a waypoint.
            if ((MAVLink.MAV_MISSION_TYPE)cmb_missiontype.SelectedValue
                    == MAVLink.MAV_MISSION_TYPE.MISSION)
            {
                if (!ValidateWaypointTurn(lat, lng))
                    return;
            }
            // 230ct2026_TurnLimitMap end


            // creating a WP

            selectedrow = Commands.Rows.Add();

            if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.RALLY)
            {
                Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.RALLY_POINT.ToString();
                ChangeColumnHeader(MAVLink.MAV_CMD.RALLY_POINT.ToString());
            }
            else if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.FENCE)
            {
                Commands.Rows[selectedrow].Cells[Command.Index].Value =
                    MAVLink.MAV_CMD.FENCE_CIRCLE_EXCLUSION.ToString();
                Commands.Rows[selectedrow].Cells[Param1.Index].Value = 5;
                ChangeColumnHeader(MAVLink.MAV_CMD.FENCE_CIRCLE_EXCLUSION.ToString());
            }
            else if (splinemode)
            {
                Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString();
                ChangeColumnHeader(MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString());
            }
            else
            {
                Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.WAYPOINT.ToString();
                ChangeColumnHeader(MAVLink.MAV_CMD.WAYPOINT.ToString());
            }
            updateUndoBuffer(false);
            setfromMap(lat, lng, alt);
        }

        // 230ct2026_TurnLimitMap start
        private const double MaxWaypointTurnAngle = 60.0;

        private double GetBearingDegrees(double lat1, double lon1,double lat2, double lon2)
        {
            // Convert coordinates to radians.
            double phi1 = lat1 * Math.PI / 180.0;
            double phi2 = lat2 * Math.PI / 180.0;
            double deltaLon = (lon2 - lon1) * Math.PI / 180.0;

            // Calculate the initial bearing.
            double y = Math.Sin(deltaLon) * Math.Cos(phi2);

            double x =
                Math.Cos(phi1) * Math.Sin(phi2) -
                Math.Sin(phi1) * Math.Cos(phi2) *
                Math.Cos(deltaLon);

            double bearing = Math.Atan2(y, x) * 180.0 / Math.PI;

            // Normalize to 0–360 degrees.
            return (bearing + 360.0) % 360.0;
        }

        private double NormalizeTurnAngle(double angle)
        {
            while (angle > 180.0)
                angle -= 360.0;

            while (angle < -180.0)
                angle += 360.0;

            return angle;
        }

        private bool IsTurnWithinLimit(double lat1, double lon1, double lat2, double lon2, double lat3, double lon3,
            out double turnAngle)
        {
            double incomingBearing = GetBearingDegrees(lat1, lon1, lat2, lon2);
            double outgoingBearing = GetBearingDegrees(lat2, lon2, lat3, lon3);
            turnAngle = NormalizeTurnAngle(outgoingBearing - incomingBearing);
            return Math.Abs(turnAngle) <= MaxWaypointTurnAngle;
        }

        private bool ValidateWaypointTurn(double newLat,double newLon)
        {
            var waypoints = new System.Collections.Generic.List<
                System.Tuple<double, double>>();

            foreach (DataGridViewRow row in Commands.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string command = Convert.ToString(
                    row.Cells[Command.Index].Value);

                // Only consider ordinary navigation waypoints.
                if (!string.Equals(
                        command,
                        MAVLink.MAV_CMD.WAYPOINT.ToString(),
                        StringComparison.OrdinalIgnoreCase)
                    &&
                    !string.Equals(
                        command,
                        MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                double lat;
                double lon;

                if (!double.TryParse(
                        Convert.ToString(row.Cells[Lat.Index].Value),
                        out lat)
                    ||
                    !double.TryParse(
                        Convert.ToString(row.Cells[Lon.Index].Value),
                        out lon))
                {
                    continue;
                }

                waypoints.Add(
                    System.Tuple.Create(lat, lon));
            }

            // At least two existing waypoints are needed
            // to calculate a turn at the last waypoint.
            if (waypoints.Count < 2)
                return true;

            var wp1 = waypoints[waypoints.Count - 2];
            var wp2 = waypoints[waypoints.Count - 1];

            double turnAngle;

            bool allowed = IsTurnWithinLimit(
                wp1.Item1, wp1.Item2,
                wp2.Item1, wp2.Item2,
                newLat, newLon,
                out turnAngle);

            if (!allowed)
            {
                CustomMessageBox.Show(
                    string.Format(
                        "Waypoint rejected!\n\n" +
                        "The heading change is {0:F1}°.\n" +
                        "The maximum allowed turn is ±{1:F0}°.\n\n" +
                        "Please select a waypoint within the allowed sector.",
                        turnAngle,
                        MaxWaypointTurnAngle),
                    "Turn Angle Limit");

                return false;
            }

            return true;
        }


        private bool ValidateDraggedWaypoint(int movedRowIndex,double newLat,double newLon,
            out double invalidTurnAngle)
        {
            invalidTurnAngle = 0;

            var waypoints =
                new System.Collections.Generic.List<
                    System.Tuple<int, double, double>>();

            int movedWaypointIndex = -1;

            foreach (DataGridViewRow row in Commands.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string command = Convert.ToString(
                    row.Cells[Command.Index].Value);

                if (!string.Equals(
                        command,
                        MAVLink.MAV_CMD.WAYPOINT.ToString(),
                        StringComparison.OrdinalIgnoreCase)
                    &&
                    !string.Equals(
                        command,
                        MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                double lat;
                double lon;

                if (!double.TryParse(
                        Convert.ToString(row.Cells[Lat.Index].Value),
                        out lat)
                    ||
                    !double.TryParse(
                        Convert.ToString(row.Cells[Lon.Index].Value),
                        out lon))
                {
                    continue;
                }

                // Substitute the proposed position for the dragged waypoint.
                if (row.Index == movedRowIndex)
                {
                    lat = newLat;
                    lon = newLon;
                }

                waypoints.Add(
                    System.Tuple.Create(row.Index, lat, lon));

                if (row.Index == movedRowIndex)
                    movedWaypointIndex = waypoints.Count - 1;
            }

            // Nothing to validate if this row is not a navigation waypoint.
            if (movedWaypointIndex < 0)
                return true;

            // Validate only turns that could be affected by this movement.
            int firstTriple = Math.Max(0, movedWaypointIndex - 2);

            int lastTriple = Math.Min(
                movedWaypointIndex,
                waypoints.Count - 3);

            for (int i = firstTriple; i <= lastTriple; i++)
            {
                var wp1 = waypoints[i];
                var wp2 = waypoints[i + 1];
                var wp3 = waypoints[i + 2];

                double turnAngle;

                if (!IsTurnWithinLimit(
                        wp1.Item2, wp1.Item3,
                        wp2.Item2, wp2.Item3,
                        wp3.Item2, wp3.Item3,
                        out turnAngle))
                {
                    invalidTurnAngle = turnAngle;
                    return false;
                }
            }

            return true;
        }
        // 230ct2026_TurnLimitMap end

        // 230ct2026_TurnLimitMapSector start
        private void UpdateTurnSectorOverlay()
        { //this methdod is for making sector UI 

            const string overlayId = "TurnSectorOverlay";

            // Remove the previous sector.
            var existing = MainMap.Overlays
                .Where(o => o.Id == overlayId)
                .ToList();

            foreach (var overlay in existing)
                MainMap.Overlays.Remove(overlay);

            // This visual guide applies only to mission planning.
            if ((MAVLink.MAV_MISSION_TYPE)cmb_missiontype.SelectedValue
                != MAVLink.MAV_MISSION_TYPE.MISSION)
                return;

            var waypoints = new System.Collections.Generic.List<PointLatLngAlt>();

            foreach (DataGridViewRow row in Commands.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string command = Convert.ToString(
                    row.Cells[Command.Index].Value);

                if (!string.Equals(
                        command,
                        MAVLink.MAV_CMD.WAYPOINT.ToString(),
                        StringComparison.OrdinalIgnoreCase)
                    &&
                    !string.Equals(
                        command,
                        MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                double lat;
                double lon;

                if (!double.TryParse(
                        Convert.ToString(row.Cells[Lat.Index].Value),
                        out lat)
                    ||
                    !double.TryParse(
                        Convert.ToString(row.Cells[Lon.Index].Value),
                        out lon))
                {
                    continue;
                }

                waypoints.Add(new PointLatLngAlt(lat, lon, 0));
            }

            // Need two points to establish the incoming direction.
            if (waypoints.Count < 2)
                return;

            var previous = waypoints[waypoints.Count - 2];
            var current = waypoints[waypoints.Count - 1];

            // Direction of travel into the current waypoint.
            double bearing = GetBearingDegrees(
                previous.Lat, previous.Lng,
                current.Lat, current.Lng);

            //const double radiusMeters = 500.0;
            //const double halfAngle = 60.0;
            //const double angleStep = 5.0;


            //var sectorPoints =
            //    new System.Collections.Generic.List<GMap.NET.PointLatLng>();

            //// Start at the vertex.
            //sectorPoints.Add(
            //    new GMap.NET.PointLatLng(current.Lat, current.Lng));

            //// Draw the arc from -60 degrees to +60 degrees.
            //for (double angle = -halfAngle;
            //     angle <= halfAngle;
            //     angle += angleStep)
            //{
            //    double arcBearing = bearing + angle;
            //    double lat;
            //    double lon;

            //    CalculateDestinationPoint(current.Lat,current.Lng,arcBearing,radiusMeters,out lat,out lon);
            //    sectorPoints.Add(new GMap.NET.PointLatLng(lat, lon));
            //}

            //// Close the sector polygon.
            //sectorPoints.Add(new GMap.NET.PointLatLng(current.Lat, current.Lng));
            //var sectorOverlay =new GMap.NET.WindowsForms.GMapOverlay(overlayId);
            //var sectorPolygon =new GMap.NET.WindowsForms.GMapPolygon(sectorPoints, "AllowedTurnSector");
            //sectorPolygon.Fill = new System.Drawing.SolidBrush(
            //    System.Drawing.Color.FromArgb(45, 0, 200, 80));
            //sectorPolygon.Stroke = new System.Drawing.Pen(
            //    System.Drawing.Color.LimeGreen, 2);
            //sectorOverlay.Polygons.Add(sectorPolygon);
            //MainMap.Overlays.Add(sectorOverlay);

            // above code is for solid sector but lets try gradient sector 
            
            // Radial gradient sector settings.
            const double radiusMeters = 300.0;
            const double halfAngle = 60.0;
            const double angleStep = 5.0;
            const int gradientLayers = 30;

            // Create the overlay.
            var sectorOverlay = new GMap.NET.WindowsForms.GMapOverlay(overlayId);

            // Draw the largest, most transparent sector first,
            // then draw progressively smaller, stronger layers.
            for (int layer = gradientLayers; layer >= 1; layer--)
            {
                double scale = (double)layer / gradientLayers;
                double layerRadius = radiusMeters * scale;

                // Outer edge is transparent; inner layers are stronger.
                int alpha = 4 + (int)((1.0 - scale) * 10.0);
                var sectorPoints = new System.Collections.Generic.List<GMap.NET.PointLatLng>();

                // Sector vertex.
                sectorPoints.Add(new GMap.NET.PointLatLng(current.Lat, current.Lng));

                // Build the 120-degree arc.
                for (double angle = -halfAngle;angle <= halfAngle + 0.001;angle += angleStep)
                {
                    double arcBearing = bearing + angle;
                    double lat;
                    double lon;

                    CalculateDestinationPoint(current.Lat,current.Lng,arcBearing,layerRadius,out lat,out lon);
                    sectorPoints.Add(new GMap.NET.PointLatLng(lat, lon));
                }

                // Close the polygon at the vertex.
                sectorPoints.Add(new GMap.NET.PointLatLng(current.Lat, current.Lng));
                var polygon =new GMap.NET.WindowsForms.GMapPolygon(sectorPoints,"AllowedTurnGradient_" + layer);
                polygon.Fill = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(alpha, 0, 220, 90));

                // Hide the edges of individual gradient layers.
                polygon.Stroke = new System.Drawing.Pen(System.Drawing.Color.Transparent, 0);

                sectorOverlay.Polygons.Add(polygon);
            }

            // Draw the two visible sector boundaries.
            //foreach (double angle in new[] { -halfAngle, halfAngle })
            //{
            //    double lat;
            //    double lon;

            //    CalculateDestinationPoint(current.Lat,current.Lng,bearing + angle,radiusMeters,out lat,out lon);

            //    var boundaryPoints = new System.Collections.Generic.List<GMap.NET.PointLatLng>
            //    {
            //        new GMap.NET.PointLatLng(current.Lat, current.Lng),
            //        new GMap.NET.PointLatLng(lat, lon)
            //    };

            //    var boundary = new GMap.NET.WindowsForms.GMapRoute(boundaryPoints,"AllowedTurnBoundary")
            //    {
            //        Stroke = new System.Drawing.Pen(System.Drawing.Color.LimeGreen, 2)
            //    };

            //    sectorOverlay.Routes.Add(boundary);
            //}

            // Add the completed sector to the map.
            MainMap.Overlays.Add(sectorOverlay);

        }

        private void CalculateDestinationPoint(double latitude,double longitude,double bearingDegrees,
                double distanceMeters,out double destinationLatitude,out double destinationLongitude)
        {/* converts a waypoint's latitude, longitude, desired bearing, and distance into the destination coordinates
           needed to draw the green turning sector accurately on your map */
            const double earthRadius = 6371000.0;

            double angularDistance = distanceMeters / earthRadius;
            double bearing = bearingDegrees * Math.PI / 180.0;

            double lat1 = latitude * Math.PI / 180.0;
            double lon1 = longitude * Math.PI / 180.0;

            double lat2 = Math.Asin(
                Math.Sin(lat1) * Math.Cos(angularDistance) +
                Math.Cos(lat1) * Math.Sin(angularDistance) *
                Math.Cos(bearing));

            double lon2 = lon1 + Math.Atan2(
                Math.Sin(bearing) * Math.Sin(angularDistance) *
                Math.Cos(lat1),
                Math.Cos(angularDistance) -
                Math.Sin(lat1) * Math.Sin(lat2));

            destinationLatitude = lat2 * 180.0 / Math.PI;
            destinationLongitude = ((lon2 * 180.0 / Math.PI + 540.0) % 360.0) - 180.0;
        }

        // 230ct2026_TurnLimitMapSector end





        /// <summary>
        /// Reads the EEPROM from a com port
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void BUT_read_Click(object sender, EventArgs e)
        {
            if (Commands.Rows.Count > 0)
            {
                if (sender is FlightData)
                {
                }
                else
                {
                    if (
                        CustomMessageBox.Show("This will clear your existing points, Continue?", "Confirm",
                            MessageBoxButtons.OKCancel) != (int) DialogResult.OK)
                    {
                        return;
                    }
                }
            }

            IProgressReporterDialogue frmProgressReporter = new ProgressReporterDialogue
            {
                StartPosition = FormStartPosition.CenterScreen,
                Text = "Receiving WP's"
            };

            frmProgressReporter.DoWork += getWPs;
            frmProgressReporter.UpdateProgressAndStatus(-1, "Receiving WP's");

            ThemeManager.ApplyThemeTo(frmProgressReporter);

            frmProgressReporter.RunBackgroundOperationAsync();

            frmProgressReporter.Dispose();
        }

        // 11may26_task3
        //AssignPlanToVehicle : in swarm this fun will assign plans to drones/auvs 
        private void AssignPlanToVehicle(string missionFile,port_sysid vehicle)
        {
            try
            {
                if (!File.Exists(missionFile))
                {
                    CustomMessageBox.Show("Mission file not found");
                    return;
                }

                // Load mission
                var mission = MissionFile.ReadFile(missionFile);

                var list = MissionFile.ConvertToLocationwps(mission);

                processToScreen(list, append: false);

                updateUndoBuffer(false);

                // Backup current target
                var oldPort = MainV2.comPort;
                var oldSysid = MainV2.comPort.sysidcurrent;
                var oldCompid = MainV2.comPort.compidcurrent;

                // Switch target vehicle
                MainV2.comPort = vehicle.port;
                MainV2.comPort.sysidcurrent = (byte)vehicle.sysid;
                MainV2.comPort.compidcurrent = (byte)vehicle.compid;

                // Reuse existing upload logic
                BUT_write_Click(null, null);

                // Restore previous vehicle
                MainV2.comPort = oldPort;
                MainV2.comPort.sysidcurrent = oldSysid;
                MainV2.comPort.compidcurrent = oldCompid;
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show(
                    "Assignment failed: " + ex.Message);
            }

        }




        /// <summary>
        /// Writes the mission from the datagrid and values to the EEPROM
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public async void BUT_write_Click(object sender, EventArgs e)
        {
            //19may26_task1 start  //BackupVehicle
            if (checkBox_BackupVehicle.Checked) 
            {
                try
                {
                    var vehicles = GetVehicles();

                    if (vehicles.Count < 2)
                    {
                        CustomMessageBox.Show("Need minimum 2 vehicles");
                        return;
                    }

                    var fullPaths = comboBox_plans.Tag as string[];

                    if (fullPaths == null ||fullPaths.Length == 0)
                    {
                        CustomMessageBox.Show("No plans loaded");
                        return;
                    }
                    MessageBox.Show("vehicles.Count=" + vehicles.Count + "  fullPaths.Length=" + fullPaths.Length);

                    // primary vehicle
                    var primary = vehicles[0];
                    // backup vehicle
                    var backup = vehicles[2];
                    if (vehicles[0].compid != 1) // i.e not a sufracebo
                    {
                        primary = vehicles[1]; //vehcle[0] will be telematry not surface boat
                        backup = vehicles[3];
                    }

                    

                    // mission file
                    string file = fullPaths[0];

                    // upload to primary
                    MainV2.comPort = primary.port;

                    MainV2.comPort.sysidcurrent =(byte)primary.sysid;

                    MainV2.comPort.compidcurrent =(byte)primary.compid;

                    comboBox_plans.SelectedIndex = 0;

                    Application.DoEvents();

                    BUT_write_Click(null, null);

                    CustomMessageBox.Show("Mission started on primary vehicle");

                    // monitor heartbeat
                    while (true)
                    {
                        await Task.Delay(1000);

                        double sec =(DateTime.Now -primary.port.MAV.cs.datetime).TotalSeconds;

                        if (sec > 10)
                        {
                            CustomMessageBox.Show("Heartbeat lost. "+ "Switching to backup vehicle");
                            break;
                        }
                    }

                    // upload same mission to backup
                    MainV2.comPort = backup.port;

                    MainV2.comPort.sysidcurrent =(byte)backup.sysid;

                    MainV2.comPort.compidcurrent =(byte)backup.compid;

                    comboBox_plans.SelectedIndex = 0;

                    Application.DoEvents();

                    BUT_write_Click(null, null);

                    CustomMessageBox.Show("Mission uploaded to backup vehicle");
                }
                catch (Exception ex)
                {
                    CustomMessageBox.Show("Backup run failed: "+ ex.Message);
                }
                return;

            }
            //19may26_task1 end


            if ((altmode) CMB_altmode.SelectedValue == altmode.Absolute)
            {
                if ((int) DialogResult.No == CustomMessageBox.Show("Absolute Alt is selected are you sure?", "Alt Mode", MessageBoxButtons.YesNo))
                {
                    CMB_altmode.SelectedValue = (int) altmode.Relative;
                }
            }

            // check home
            Locationwp home = new Locationwp();
            try
            {
                home.frame = (byte) MAVLink.MAV_FRAME.GLOBAL;
                home.id = (ushort) MAVLink.MAV_CMD.WAYPOINT;
                home.lat = (double.Parse(TXT_homelat.Text));
                home.lng = (double.Parse(TXT_homelng.Text));
                home.alt = (float.Parse(TXT_homealt.Text) / CurrentState.multiplieralt); // use saved home
            }
            catch
            {
                CustomMessageBox.Show("Your home location is invalid", Strings.ERROR);
                return;
            }

            // check for invalid grid data
            for (int a = 0; a < Commands.Rows.Count - 0; a++)
            {
                for (int b = 0; b < Commands.ColumnCount - 0; b++)
                {
                    double answer;
                    if (b >= 1 && b <= 7)
                    {
                        if (!double.TryParse(Commands[b, a].Value.ToString(), out answer))
                        {
                            CustomMessageBox.Show("There are errors in your mission");
                            return;
                        }
                    }

                    if (TXT_altwarn.Text == "") TXT_altwarn.Text = (0).ToString();

                    if (Commands.Rows[a].Cells[Command.Index].Value.ToString().Contains("UNKNOWN"))
                        continue;

                    ushort cmd = getCmdID(Commands.Rows[a].Cells[Command.Index].Value.ToString());

                    if (cmd < (ushort) MAVLink.MAV_CMD.LAST && double.Parse(Commands[Alt.Index, a].Value.ToString()) < double.Parse(TXT_altwarn.Text))
                    {
                        if (cmd != (ushort) MAVLink.MAV_CMD.TAKEOFF && cmd != (ushort) MAVLink.MAV_CMD.LAND && cmd != (ushort) MAVLink.MAV_CMD.RETURN_TO_LAUNCH)
                        {
                            CustomMessageBox.Show("Low alt on WP#" + (a + 1) +"\nPlease reduce the alt warning, or increase the altitude");
                            return;
                        }
                    }
                }
                if (!checkZeroAlts(a))
                    return;
            }

            IProgressReporterDialogue frmProgressReporter = new ProgressReporterDialogue
            {
                StartPosition = FormStartPosition.CenterScreen,
                Text = "Sending WP's"
            };

            frmProgressReporter.DoWork += saveWPs;

            frmProgressReporter.UpdateProgressAndStatus(-1, "Sending WP's");

            ThemeManager.ApplyThemeTo(frmProgressReporter);

            frmProgressReporter.RunBackgroundOperationAsync();

            frmProgressReporter.Dispose();

            MainMap.Focus();
        }

        /// <summary>
        /// used to adjust existing point in the datagrid including "H"
        /// </summary>
        /// <param name="pointno"></param>
        /// <param name="lat"></param>
        /// <param name="lng"></param>
        /// <param name="alt"></param>
        public void callMeDrag(string pointno, double lat, double lng, int alt)
        {
            
            if (pointno == "")
            {
                MessageBox.Show("ekada 0");
                return;
            }

            // dragging a WP
            if (pointno == "H")
            {
                // auto update home alt
                updateUndoBuffer(true);
                TXT_homealt.Text = (srtm.getAltitude(lat, lng).alt * CurrentState.multiplieralt).ToString("0.00");

                TXT_homelat.Text = lat.ToString();
                TXT_homelng.Text = lng.ToString();
                return;
            }

            if (pointno == "Tracker Home")
            {
                MainV2.comPort.MAV.cs.TrackerLocation = new PointLatLngAlt(lat, lng, alt, "");
                return;
            }

            try
            {
                selectedrow = int.Parse(pointno) - 1;
                //Commands.CurrentCell = Commands[1, selectedrow];  06june26_correction commented this
                // 06june26_correction start
                var firstVisibleColumn = Commands.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.Visible);
                if (firstVisibleColumn != null)
                {
                    Commands.CurrentCell = Commands[firstVisibleColumn.Index, selectedrow];
                }
                // 06june26_correction end
                // depending on the dragged item, selectedrow can be reset
                selectedrow = int.Parse(pointno) - 1;
                
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
            // commented Org code under 230ct2026_TurnLimitMapDrag start
            //System.Diagnostics.Debugger.Break();
            //updateUndoBuffer(true);            
            //setfromMap(lat, lng, alt);
            // commented under 230ct2026_TurnLimitMapDrag end

            // 230ct2026_TurnLimitMapDrag start
            // Apply turn restrictions only to ordinary mission waypoints.
            if ((MAVLink.MAV_MISSION_TYPE)cmb_missiontype.SelectedValue
                    == MAVLink.MAV_MISSION_TYPE.MISSION)
            {
                double invalidTurnAngle;

                if (!ValidateDraggedWaypoint(
                        selectedrow,
                        lat,
                        lng,
                        out invalidTurnAngle))
                {
                    CustomMessageBox.Show(
                        string.Format(
                            "Waypoint movement rejected!\n\n" +
                            "The resulting heading change would be {0:F1}°.\n" +
                            "The maximum allowed turn is ±60°.\n\n" +
                            "Please choose a different position.",
                            invalidTurnAngle),
                        "Turn Angle Limit");

                    // Rebuild the map from the unchanged Commands grid
                    // to restore the original waypoint position and sector.
                    writeKML();

                    return;
                }
            }

            // Movement is valid: preserve the existing behaviour.
            updateUndoBuffer(true);
            setfromMap(lat, lng, alt);

            // Refresh the gradient sector after an accepted movement.
            writeKML();

            // 230ct2026_TurnLimitMapDrag end

        }

        public T DeepClone<T>(T obj)
        {
            using (var ms = new MemoryStream())
            {
                var formatter = new BinaryFormatter();

                formatter.Serialize(ms, obj);

                ms.Position = 0;

                return (T) formatter.Deserialize(ms);
            }
        }

        /// <summary>
        /// from http://stackoverflow.com/questions/1119451/how-to-tell-if-a-line-intersects-a-polygon-in-c
        /// </summary>
        /// <param name="start1"></param>
        /// <param name="end1"></param>
        /// <param name="start2"></param>
        /// <param name="end2"></param>
        /// <returns></returns>
        public PointLatLng FindLineIntersection(PointLatLng start1, PointLatLng end1, PointLatLng start2,
            PointLatLng end2)
        {
            double denom = ((end1.Lng - start1.Lng) * (end2.Lat - start2.Lat)) -
                           ((end1.Lat - start1.Lat) * (end2.Lng - start2.Lng));
            //  AB & CD are parallel
            if (denom == 0)
                return PointLatLng.Empty;
            double numer = ((start1.Lat - start2.Lat) * (end2.Lng - start2.Lng)) -
                           ((start1.Lng - start2.Lng) * (end2.Lat - start2.Lat));
            double r = numer / denom;
            double numer2 = ((start1.Lat - start2.Lat) * (end1.Lng - start1.Lng)) -
                            ((start1.Lng - start2.Lng) * (end1.Lat - start1.Lat));
            double s = numer2 / denom;
            if ((r < 0 || r > 1) || (s < 0 || s > 1))
                return PointLatLng.Empty;
            // Find intersection point
            PointLatLng result = new PointLatLng();
            result.Lng = start1.Lng + (r * (end1.Lng - start1.Lng));
            result.Lat = start1.Lat + (r * (end1.Lat - start1.Lat));
            return result;
        }

        public void GeoFencedownloadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            polygongridmode = false;
            int count = 1;

            if ((MainV2.comPort.MAV.cs.capabilities & (uint) MAVLink.MAV_PROTOCOL_CAPABILITY.MISSION_FENCE) > 0)
            {
                if (!MainV2.comPort.BaseStream.IsOpen)
                {
                    CustomMessageBox.Show(Strings.PleaseConnect);
                    return;
                }

                try
                {
                    mav_mission.download(MainV2.comPort, MainV2.comPort.MAV.sysid, MainV2.comPort.MAV.compid,
                        MAVLink.MAV_MISSION_TYPE.FENCE).AwaitSync();
                }
                catch
                {
                    CustomMessageBox.Show("Failed to get fence point", Strings.ERROR);
                }

                return;
            }

            if (MainV2.comPort.MAV.param["FENCE_ACTION"] == null || MainV2.comPort.MAV.param["FENCE_TOTAL"] == null)
            {
                CustomMessageBox.Show("Not Supported");
                return;
            }

            if (int.Parse(MainV2.comPort.MAV.param["FENCE_TOTAL"].ToString()) <= 1)
            {
                CustomMessageBox.Show("Nothing to download");
                return;
            }

            geofenceoverlay.Polygons.Clear();
            geofenceoverlay.Markers.Clear();
            geofencepolygon.Points.Clear();

            for (int a = 0; a < count; a++)
            {
                try
                {
                    var plla = MainV2.comPort.getFencePoint(a).AwaitSync();
                    count = plla.total;
                    geofencepolygon.Points.Add(new PointLatLng(plla.plla.Lat, plla.plla.Lng));
                }
                catch
                {
                    CustomMessageBox.Show("Failed to get fence point", Strings.ERROR);
                    return;
                }
            }

            // do return location
            geofenceoverlay.Markers.Add(
                new GMarkerGoogle(new PointLatLng(geofencepolygon.Points[0].Lat, geofencepolygon.Points[0].Lng),
                    GMarkerGoogleType.red)
                {
                    ToolTipMode = MarkerTooltipMode.OnMouseOver,
                    ToolTipText = "GeoFence Return"
                });
            geofencepolygon.Points.RemoveAt(0);

            // add now - so local points are calced
            geofenceoverlay.Polygons.Add(geofencepolygon);

            // update flight data
            FlightData.geofence.Markers.Clear();
            FlightData.geofence.Polygons.Clear();
            FlightData.geofence.Polygons.Add(new GMapPolygon(geofencepolygon.Points, "gf fd")
            {
                Stroke = geofencepolygon.Stroke,
                Fill = Brushes.Transparent
            });
            FlightData.geofence.Markers.Add(
                new GMarkerGoogle(geofenceoverlay.Markers[0].Position, GMarkerGoogleType.red)
                {
                    ToolTipText = geofenceoverlay.Markers[0].ToolTipText,
                    ToolTipMode = geofenceoverlay.Markers[0].ToolTipMode
                });

            MainMap.UpdatePolygonLocalPosition(geofencepolygon);
            MainMap.UpdateMarkerLocalPosition(geofenceoverlay.Markers[0]);

            MainMap.Invalidate();
        }

        public void getRallyPointsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ((MainV2.comPort.MAV.cs.capabilities & (uint) MAVLink.MAV_PROTOCOL_CAPABILITY.MISSION_RALLY) >= 0)
            {
                if (!MainV2.comPort.BaseStream.IsOpen)
                {
                    CustomMessageBox.Show(Strings.PleaseConnect);
                    return;
                }

                mav_mission.download(MainV2.comPort, MainV2.comPort.MAV.sysid, MainV2.comPort.MAV.compid,
                    MAVLink.MAV_MISSION_TYPE.RALLY).AwaitSync();
                return;
            }

            if (MainV2.comPort.MAV.param["RALLY_TOTAL"] == null)
            {
                CustomMessageBox.Show("Not Supported");
                return;
            }

            if (int.Parse(MainV2.comPort.MAV.param["RALLY_TOTAL"].ToString()) < 1)
            {
                CustomMessageBox.Show("Rally points - Nothing to download");
                return;
            }

            rallypointoverlay.Markers.Clear();

            int count = int.Parse(MainV2.comPort.MAV.param["RALLY_TOTAL"].ToString());

            for (int a = 0; a < (count); a++)
            {
                try
                {
                    var plla = MainV2.comPort.getRallyPoint(a).AwaitSync();
                    count = plla.total;
                    rallypointoverlay.Markers.Add(new GMapMarkerRallyPt(new PointLatLng(plla.plla.Lat, plla.plla.Lng))
                    {
                        Alt = (int) plla.plla.Alt,
                        ToolTipMode = MarkerTooltipMode.OnMouseOver,
                        ToolTipText = "Rally Point" + "\nAlt: " + (plla.plla.Alt * CurrentState.multiplieralt)
                    });
                }
                catch
                {
                    CustomMessageBox.Show("Failed to get rally point", Strings.ERROR);
                    return;
                }
            }

            MainMap.UpdateMarkerLocalPosition(rallypointoverlay.Markers[0]);

            MainMap.Invalidate();
        }

        public void InsertCommand(int rowIndex, MAVLink.MAV_CMD cmd, double p1, double p2, double p3, double p4,
            double x, double y,
            double z, object tag = null)
        {
            if (Commands.Rows.Count <= rowIndex)
            {
                AddCommand(cmd, p1, p2, p3, p4, x, y, z, tag);
                return;
            }

            Commands.Rows.Insert(rowIndex);

            this.selectedrow = rowIndex;

            FillCommand(this.selectedrow, cmd, p1, p2, p3, p4, x, y, z, tag);

            writeKML();
        }

        public void readQGC110wpfile(string file, bool append = false)
        {


            try
            {
                var cmds = WaypointFile.ReadWaypointFile(file);
                if ((MAVLink.MAV_MISSION_TYPE)cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.FENCE ||
                    (MAVLink.MAV_MISSION_TYPE)cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.RALLY)
                {
                    cmds.RemoveAt(0);
                }
                processToScreen(cmds, append);

                writeKML();

                MainMap.ZoomAndCenterMarkers("WPOverlay");
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("Can't open file! " + ex);
            }
        }

        public void redrawPolygonSurvey(List<PointLatLngAlt> list)
        {
            drawnpolygon.Points.Clear();
            drawnpolygonsoverlay.Clear();

            int tag = 0;
            list.ForEach(x =>
            {
                tag++;
                drawnpolygon.Points.Add(x);
                addpolygonmarkergrid(tag.ToString(), x.Lng, x.Lat, 0);
            });

            drawnpolygonsoverlay.Polygons.Add(drawnpolygon);
            MainMap.UpdatePolygonLocalPosition(drawnpolygon);

            {
                foreach (var pointLatLngAlt in drawnpolygon.Points.CloseLoop().PrevNowNext())
                {
                    var now = pointLatLngAlt.Item2;
                    var next = pointLatLngAlt.Item3;

                    if (now == null || next == null)
                        continue;

                    var mid = new PointLatLngAlt((now.Lat + next.Lat) / 2, (now.Lng + next.Lng) / 2, 0);

                    var pnt = new GMapMarkerPlus(mid);
                    pnt.Tag = new midline() {now = now, next = next};
                    drawnpolygonsoverlay.Markers.Add(pnt);
                }
            }

            MainMap.Invalidate();
        }


        public void updateUndoBuffer(bool noBlankRow)
        {
            try
            {
                if (!quickadd)
                {
                    // get current command list
                    var currentlist = GetCommandList();

                    Locationwp home = new Locationwp();
                    try
                    {
                        home.id = (ushort)MAVLink.MAV_CMD.WAYPOINT;

                        if (MainV2.comPort.MAV.cs.HomeLocation.Lat != 0 && MainV2.comPort.MAV.cs.HomeLocation.Lng != 0)
                        {
                            home.lat = MainV2.comPort.MAV.cs.HomeLocation.Lat;
                            home.lng = MainV2.comPort.MAV.cs.HomeLocation.Lng;
                            home.alt = (float)MainV2.comPort.MAV.cs.HomeLocation.Alt;
                        }
                        else
                        {
                            home.lat = MainV2.comPort.MAV.cs.PlannedHomeLocation.Lat;
                            home.lng = MainV2.comPort.MAV.cs.PlannedHomeLocation.Lng;
                            home.alt = (float)MainV2.comPort.MAV.cs.PlannedHomeLocation.Alt;
                        }
                    }
                    catch{}

                    // remove the current blank row that has not been populated yet
                    if (!noBlankRow)
                    {
                        try
                        {
                            Console.WriteLine("\n\n selectedrow :" + selectedrow + "\n");//test
                            currentlist.RemoveAt(selectedrow);
                                                        
                        }
                        catch
                        {
                            //CustomMessageBox.Show("ERROR A4: A invalid entry has been detected\n");

                        }
                    }
                    currentlist.Insert(0, home);
                    // add history
                    try
                    {
                        history.Add(currentlist);
                    }
                    catch (Exception ex)
                    {
                        //CustomMessageBox.Show("ERROR A3: A invalid entry has been detected\n" + ex.Message, Strings.ERROR);
                    }
                }
            }
            catch (Exception ex)
            {
                //CustomMessageBox.Show("ERROR A2: A invalid entry has been detected\n" + ex.Message, Strings.ERROR);
            }

            // remove more than 40 revisions
            if (history.Count > 40)
            {
                history.RemoveRange(0, history.Count - 40);
            }

        }

        /// <summary>
        /// Actualy Sets the values into the datagrid and verifys height if turned on
        /// </summary>
        /// <param name="lat"></param>
        /// <param name="lng"></param>
        /// <param name="alt"></param>
        public void setfromMap(double lat, double lng, int alt, double p1 = -1)
        {
            
            if (selectedrow > Commands.RowCount)
            {
                CustomMessageBox.Show("Invalid coord, How did you do this?");
                return;
            }


            DataGridViewTextBoxCell cell;
            if (alt == -2 && Commands.Columns[Alt.Index].HeaderText.ToString().StartsWith("Alt"))
            {
                if (CHK_verifyheight.Checked &&
                    (altmode) CMB_altmode.SelectedValue != altmode.Terrain) //Drag with verifyheight // use srtm data
                {
                    cell = Commands.Rows[selectedrow].Cells[Alt.Index] as DataGridViewTextBoxCell;
                    float ans;
                    if (float.TryParse(cell.Value.ToString(), out ans))
                    {
                        ans = (int) ans;

                        DataGridViewTextBoxCell celllat =
                            Commands.Rows[selectedrow].Cells[Lat.Index] as DataGridViewTextBoxCell;
                        DataGridViewTextBoxCell celllon =
                            Commands.Rows[selectedrow].Cells[Lon.Index] as DataGridViewTextBoxCell;
                        int oldsrtm =
                            (int)
                            ((srtm.getAltitude(double.Parse(celllat.Value.ToString()),
                                double.Parse(celllon.Value.ToString())).alt) * CurrentState.multiplieralt);
                        int newsrtm = (int) ((srtm.getAltitude(lat, lng).alt) * CurrentState.multiplieralt);
                        int newh = (int) (ans + newsrtm - oldsrtm);

                        cell.Value = newh;

                        cell.DataGridView.EndEdit();
                    }
                }
            }

            
            if (Commands.Columns[Lat.Index].HeaderText.Equals("Lat"))
            {
                
                cell = Commands.Rows[selectedrow].Cells[Lat.Index] as DataGridViewTextBoxCell;
                cell.Value = lat.ToString("0.0000000");                      
                cell.DataGridView.EndEdit();
            }

           
            if (Commands.Columns[Lon.Index].HeaderText.Equals("Long"))
            {
                cell = Commands.Rows[selectedrow].Cells[Lon.Index] as DataGridViewTextBoxCell;
                cell.Value = lng.ToString("0.0000000");
                cell.DataGridView.EndEdit();
            }

            if (alt != -1 && alt != -2 && Commands.Columns[Alt.Index].HeaderText.ToString().StartsWith("Alt"))
            {
                cell = Commands.Rows[selectedrow].Cells[Alt.Index] as DataGridViewTextBoxCell;

                {
                    double result;
                    bool pass = double.TryParse(TXT_homealt.Text, out result);

                    if (pass == false)
                    {
                        CustomMessageBox.Show("You must have a home altitude");
                        string homealt = "100";
                        if (DialogResult.Cancel == InputBox.Show("Home Alt", "Home Altitude", ref homealt))
                            return;
                        TXT_homealt.Text = homealt;
                    }

                    int results1;
                    if (!int.TryParse(TXT_DefaultAlt.Text, out results1))
                    {
                        CustomMessageBox.Show("Your default alt is not valid");
                        return;
                    }

                    if (results1 == 0)
                    {
                        string defalt = "100";
                        if (DialogResult.Cancel == InputBox.Show("Default Alt", "Default Altitude", ref defalt))
                            return;
                        TXT_DefaultAlt.Text = defalt;
                    }
                }

                cell.Value = TXT_DefaultAlt.Text;

                float ans;
                if (float.TryParse(cell.Value.ToString(), out ans))
                {
                    ans = (int) ans;
                    if (alt != 0) // use passed in value;
                        cell.Value = alt.ToString();
                    if (ans == 0) // default
                        cell.Value = 50;
                    if (ans == 0 && (MainV2.comPort.MAV.cs.firmware == Firmwares.ArduCopter2))
                        cell.Value = 15;

                    // not online and verify alt via srtm
                    if (CHK_verifyheight.Checked) // use srtm data
                    {
                        // is absolute but no verify
                        if ((altmode) CMB_altmode.SelectedValue == altmode.Absolute)
                        {
                            //abs
                            cell.Value =
                                ((srtm.getAltitude(lat, lng).alt) * CurrentState.multiplieralt +
                                 int.Parse(TXT_DefaultAlt.Text)).ToString();
                        }
                        else if ((altmode) CMB_altmode.SelectedValue == altmode.Terrain)
                        {
                            cell.Value = int.Parse(TXT_DefaultAlt.Text);
                        }
                        else
                        {
                            //relative and verify
                            cell.Value =
                                ((int) (srtm.getAltitude(lat, lng).alt) * CurrentState.multiplieralt +
                                 int.Parse(TXT_DefaultAlt.Text) -
                                 (int)
                                 srtm.getAltitude(MainV2.comPort.MAV.cs.PlannedHomeLocation.Lat,
                                     MainV2.comPort.MAV.cs.PlannedHomeLocation.Lng).alt * CurrentState.multiplieralt)
                                .ToString();
                        }
                    }

                    cell.DataGridView.EndEdit();
                }
                else
                {
                    CustomMessageBox.Show("Invalid Home or wp Alt");
                    cell.Style.BackColor = Color.Red;
                }
            }

            // convert to utm
            convertFromGeographic(lat, lng);

            // Add more for other params
            if (Commands.Columns[Param1.Index].HeaderText.Equals("Delay") && p1 != -1)
            {
                cell = Commands.Rows[selectedrow].Cells[Param1.Index] as DataGridViewTextBoxCell;
                cell.Value = p1;
                cell.DataGridView.EndEdit();
            }

            writeKML();  
            Commands.EndEdit();
        }

        /// <summary>
        /// Used for current mouse position
        /// </summary>
        /// <param name="lat"></param>
        /// <param name="lng"></param>
        /// <param name="alt"></param>
        public void SetMouseDisplay(double lat, double lng, int alt)
        {
            mouseposdisplay.Lat = lat;
            mouseposdisplay.Lng = lng;
            mouseposdisplay.Alt = alt;

            Task.Run(() =>
            {
                var altdata = srtm.getAltitude(mouseposdisplay.Lat, mouseposdisplay.Lng, MainMap.Zoom);
                this.BeginInvokeIfRequired(() =>
                {
                    coords1.Lat = mouseposdisplay.Lat;
                    coords1.Lng = mouseposdisplay.Lng;
                    coords1.Alt = altdata.alt * CurrentState.multiplieralt;
                    coords1.AltSource = altdata.altsource;
                    coords1.AltUnit = CurrentState.AltUnit;
                });
            });

            try
            {
                PointLatLng last;

                if (pointlist.Count == 0 || pointlist[pointlist.Count - 1] == null)
                    return;

                last = pointlist[pointlist.Count - 1];

                double lastdist = MainMap.MapProvider.Projection.GetDistance(last, currentMarker.Position);

                double lastbearing = 0;

                if (pointlist.Count > 0)
                {
                    lastbearing = MainMap.MapProvider.Projection.GetBearing(last, currentMarker.Position);
                }

                lbl_prevdist.Text = rm.GetString("lbl_prevdist.Text") + ": " + FormatDistance(lastdist, true) +
                                    " AZ: " +
                                    lastbearing.ToString("0");

                // 0 is home
                if (pointlist[0] != null)
                {
                    double homedist = MainMap.MapProvider.Projection.GetDistance(currentMarker.Position, pointlist[0]);

                    lbl_homedist.Text = rm.GetString("lbl_homedist.Text") + ": " + FormatDistance(homedist, true);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        public void updateDisplayView()
        {
            rallyPointsToolStripMenuItem.Visible = MainV2.DisplayConfiguration.displayRallyPointsMenu;
            geoFenceToolStripMenuItem.Visible = MainV2.DisplayConfiguration.displayGeoFenceMenu;
            createSplineCircleToolStripMenuItem.Visible = MainV2.DisplayConfiguration.displaySplineCircleAutoWp;
            textToolStripMenuItem.Visible = MainV2.DisplayConfiguration.displayTextAutoWp;
            createCircleSurveyToolStripMenuItem.Visible = MainV2.DisplayConfiguration.displayCircleSurveyAutoWp;
            pOIToolStripMenuItem.Visible = MainV2.DisplayConfiguration.displayPoiMenu;
            trackerHomeToolStripMenuItem.Visible = MainV2.DisplayConfiguration.displayTrackerHomeMenu;
            CHK_verifyheight.Visible = MainV2.DisplayConfiguration.displayCheckHeightBox;

            //hide dynamically generated toolstrip items in the auto WP dropdown (these do not have name objects populated)
            foreach (ToolStripItem item in autoWPToolStripMenuItem.DropDownItems)
            {
                if (item.Name.Equals(""))
                {
                    item.Visible = MainV2.DisplayConfiguration.displayPluginAutoWp;
                }
            }
        }

        public void updateHome()
        {
            quickadd = true;
            updateHomeText();
            quickadd = false;
        }

        public void WPtoScreen(List<Locationwp> cmds)
        {
            try
            {
                Invoke((MethodInvoker) delegate
                {
                    try
                    {
                        log.Info("Process " + cmds.Count);
                        processToScreen(cmds);
                    }
                    catch (Exception exx)
                    {
                        log.Info(exx.ToString());
                    }

                    MainV2.comPort.giveComport = false;

                    BUT_read.Enabled = true;

                    writeKML();
                });
            }
            catch (Exception exx)
            {
                log.Info(exx.ToString());
            }
        }

        public class midline
        {
            public PointLatLngAlt now { get; set; }
            public PointLatLngAlt next { get; set; }
        }

        /// <summary>
        /// used to write a KML, update the Map view polygon, and update the row headers
        /// </summary>
        public void writeKML()
        {
            // quickadd is for when loading wps from eeprom or file, to prevent slow, loading times
            if (quickadd)
                return;

            if (Disposing)
                return;

            updateRowNumbers();

            PointLatLngAlt home = new PointLatLngAlt();
            if (TXT_homealt.Text != "" && TXT_homelat.Text != "" && TXT_homelng.Text != "")
            {
                try
                {
                    home = new PointLatLngAlt(
                            double.Parse(TXT_homelat.Text), double.Parse(TXT_homelng.Text),
                            double.Parse(TXT_homealt.Text) / CurrentState.multiplieralt, "H")
                        {Tag2 = CMB_altmode.SelectedValue.ToString()};
                }
                catch (Exception ex)
                {
                    CustomMessageBox.Show(Strings.Invalid_home_location, Strings.ERROR);
                    log.Error(ex);
                }
            }

            try
            {
                var commandlist = GetCommandList();

                if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.MISSION)
                {
                    wpOverlay = new WPOverlay();
                    wpOverlay.overlay.Id = "WPOverlay";
                    var planMarkerType = GetPlanMarkerTypeFromWaypointFilename(currentPlanFileForMarkerColor ?? wpfilename);
                    wpOverlay.MissionMarkerType = planMarkerType;
                    wpOverlay.MissionRouteColor = GetPlanRouteColorFromMarkerType(planMarkerType);
                    //WPOverlay.route2.Stroke = new Pen(Color.Khaki, 4); //test .. Ashish
                    try
                    {
                        if (TXT_WPRad.Text == "") TXT_WPRad.Text = startupWPradius;
                        if (TXT_loiterrad.Text == "") TXT_loiterrad.Text = "30";

                        wpOverlay.CreateOverlay(home,
                            commandlist,
                            double.Parse(TXT_WPRad.Text) / CurrentState.multiplierdist,
                            double.Parse(TXT_loiterrad.Text) / CurrentState.multiplierdist, CurrentState.multiplieralt);
                    }
                    catch (FormatException)
                    {
                        CustomMessageBox.Show(Strings.InvalidNumberEntered + "\n" + "WP Radius or Loiter Radius",
                            Strings.ERROR);
                    }

                    MainMap.HoldInvalidation = true;

                    var existing = MainMap.Overlays.Where(a => a.Id == wpOverlay.overlay.Id).ToList();
                    foreach (var b in existing)
                    {
                        MainMap.Overlays.Remove(b);
                    }

                    MainMap.Overlays.Insert(1, wpOverlay.overlay);

                    wpOverlay.overlay.ForceUpdate();

                    lbl_distance.Text = rm.GetString("lbl_distance.Text") + ": " +
                                        FormatDistance((
                                            wpOverlay.overlay.Routes.SelectMany(a => a.Points)
                                                .Select(a => (PointLatLngAlt) a)
                                                .Aggregate(0.0, (d, p1, p2) => d + p1.GetDistance(p2))
                                        ) / 1000.0, false);

                    setgradanddistandaz(wpOverlay.pointlist, home);

                    if (wpOverlay.pointlist.Count <= 1)
                    {
                        RectLatLng? rect = MainMap.GetRectOfAllMarkers(wpOverlay.overlay.Id);
                        if (rect.HasValue)
                        {
                            MainMap.Position = rect.Value.LocationMiddle;
                        }

                        MainMap_OnMapZoomChanged();
                    }

                    pointlist = wpOverlay.pointlist;
                    UpdateTurnSectorOverlay(); // 230ct2026_TurnLimitMapSector

                    {
                        foreach (var pointLatLngAlt in pointlist.PrevNowNext())
                        {
                            var prev = pointLatLngAlt.Item1;
                            var now = pointLatLngAlt.Item2;
                            var next = pointLatLngAlt.Item3;

                            if (now == null || next == null)
                                continue;

                            var mid = new PointLatLngAlt((now.Lat + next.Lat) / 2, (now.Lng + next.Lng) / 2,
                                (now.Alt + next.Alt) / 2);

                            var pnt = new GMapMarkerPlus(mid);
                            pnt.Tag = new midline() {now = now, next = next};
                            wpOverlay.overlay.Markers.Add(pnt);
                        }
                    }

                    // draw fence
                    {
                        var fenceoverlay = new WPOverlay();
                        fenceoverlay.overlay.Id = "fence";
                        try
                        {
                            fenceoverlay.CreateOverlay(PointLatLngAlt.Zero,
                                MainV2.comPort.MAV.fencepoints.Values.Select(a => (Locationwp) a).ToList(), 0, 0,
                                CurrentState.multiplieralt);
                        }
                        catch
                        {

                        }

                        fenceoverlay.overlay.Markers.Select(a => a.IsHitTestVisible = false).ToArray();
                        var fence = MainMap.Overlays.Where(a => a.Id == "fence");
                        if (fence.Count() > 0)
                            MainMap.Overlays.Remove(fence.First());
                        MainMap.Overlays.Add(fenceoverlay.overlay);

                        fenceoverlay.overlay.ForceUpdate();
                    }

                    MainMap.Refresh();
                }

                if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.FENCE)
                {
                    var fenceoverlay = new WPOverlay();
                    fenceoverlay.overlay.Id = "fence";

                    try
                    {
                        fenceoverlay.CreateOverlay(PointLatLngAlt.Zero,
                            commandlist, 0, 0, CurrentState.multiplieralt);
                    }
                    catch (FormatException)
                    {
                        CustomMessageBox.Show(Strings.InvalidNumberEntered, Strings.ERROR);
                    }

                    MainMap.HoldInvalidation = true;

                    var existing = MainMap.Overlays.Where(a => a.Id == fenceoverlay.overlay.Id).ToList();
                    foreach (var b in existing)
                    {
                        MainMap.Overlays.Remove(b);
                    }

                    MainMap.Overlays.Insert(1, fenceoverlay.overlay);

                    fenceoverlay.overlay.ForceUpdate();

                    if (true)
                    {
                        foreach (var poly in fenceoverlay.overlay.Polygons)
                        {
                            var startwp = int.Parse(poly.Name);
                            var a = 1;
                            foreach (var pointLatLngAlt in poly.Points.CloseLoop().PrevNowNext())
                            {
                                var now = pointLatLngAlt.Item2;
                                var next = pointLatLngAlt.Item3;

                                if (now == null || next == null)
                                    continue;

                                var mid = new PointLatLngAlt((now.Lat + next.Lat) / 2, (now.Lng + next.Lng) / 2, 0);

                                var pnt = new GMapMarkerPlus(mid);
                                pnt.Tag = new midline() {now = now, next = next};
                                ((midline) pnt.Tag).now.Tag = (startwp + a).ToString();
                                ((midline) pnt.Tag).next.Tag = (startwp + a + 1).ToString();
                                fenceoverlay.overlay.Markers.Add(pnt);

                                a++;
                            }
                        }
                    }

                    MainMap.Refresh();
                }

                if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.RALLY)
                {
                    var rallyoverlay = new WPOverlay();
                    rallyoverlay.overlay.Id = "rally";

                    try
                    {
                        rallyoverlay.CreateOverlay(PointLatLngAlt.Zero,
                            commandlist, 0, 0, CurrentState.multiplieralt);
                    }
                    catch (FormatException)
                    {
                        CustomMessageBox.Show(Strings.InvalidNumberEntered, Strings.ERROR);
                    }

                    MainMap.HoldInvalidation = true;

                    var existing = MainMap.Overlays.Where(a => a.Id == rallyoverlay.overlay.Id).ToList();
                    foreach (var b in existing)
                    {
                        MainMap.Overlays.Remove(b);
                    }

                    MainMap.Overlays.Insert(1, rallyoverlay.overlay);

                    rallyoverlay.overlay.ForceUpdate();

                    MainMap.Refresh();
                }
            }
            catch (FormatException ex)
            {
                CustomMessageBox.Show(Strings.InvalidNumberEntered + "\n" + ex.Message, Strings.ERROR);
            }
        }

        internal IList<Locationwp> GetFlightPlanLocations()
        {
            return GetCommandList().AsReadOnly();
        }

        private void AddDigicamControlPhoto()
        {
            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.DO_DIGICAM_CONTROL.ToString();

            ChangeColumnHeader(MAVLink.MAV_CMD.DO_DIGICAM_CONTROL.ToString());

            writeKML(); 
        }

        internal static void addpolygonmarker(Control src, string tag, double lng, double lat, int alt, Color? color, GMapOverlay overlay)
        {
            try
            {
                var existing = overlay.Markers.Where(a => a.Tag == tag);
                if (existing.Count() > 0)
                {
                    var item = existing.First();
                    var pos = item.Position;
                    pos.Lat = lat;
                    pos.Lng = lng;
                    item.Position = pos;
                    item.ToolTipText = tag + " : " + alt;

                    var rect = overlay.Markers.OfType<GMapMarkerRect>().Where(a => a.InnerMarker == item);
                    var mBorders = rect.First();
                    mBorders.Position = pos;

                    try
                    {
                        mBorders.wprad =
                            (Settings.Instance.GetFloat("TXT_WPRad") / CurrentState.multiplierdist);
                    }
                    catch
                    {
                    }

                    if (color.HasValue)
                    {
                        mBorders.Color = color.Value;
                    }
                }
                else
                {
                    PointLatLng point = new PointLatLng(lat, lng);
                    GMarkerGoogle m = new GMarkerGoogle(point, GMarkerGoogleType.green);
                    m.ToolTipMode = MarkerTooltipMode.Always;
                    m.ToolTipText = tag + " - " + alt;
                    m.Tag = tag;

                    GMapMarkerRect mBorders = new GMapMarkerRect(point);
                    {
                        mBorders.InnerMarker = m;
                        try
                        {
                            mBorders.wprad =
                                (Settings.Instance.GetFloat("TXT_WPRad") / CurrentState.multiplierdist);
                        }
                        catch
                        {
                        }

                        if (color.HasValue)
                        {
                            mBorders.Color = color.Value;
                        }
                    }

                    if (src.IsHandleCreated)
                        src.BeginInvoke((Action) delegate
                        {
                            overlay.Markers.Add(m);
                            overlay.Markers.Add(mBorders);
                        });
                }
            }
            catch (Exception)
            {
            }
        }

        private void addpolygonmarkergrid(string tag, double lng, double lat, int alt)
        {
            try
            {
                PointLatLng point = new PointLatLng(lat, lng);
                GMarkerGoogle m = new GMarkerGoogle(point, GMarkerGoogleType.red);
                m.ToolTipMode = MarkerTooltipMode.Never;
                m.ToolTipText = "grid" + tag;
                m.Tag = "grid" + tag;

                //MissionPlanner.GMapMarkerRectWPRad mBorders = new MissionPlanner.GMapMarkerRectWPRad(point, (int)float.Parse(TXT_WPRad.Text), MainMap);
                GMapMarkerRect mBorders = new GMapMarkerRect(point);
                {
                    mBorders.InnerMarker = m;
                }

                drawnpolygonsoverlay.Markers.Add(m);
                drawnpolygonsoverlay.Markers.Add(mBorders);
            }
            catch (Exception ex)
            {
                log.Info(ex.ToString());
            }
        }

        public void addPolygonPointToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (polygongridmode == false)
            {
                polygongridmode = true;
                return;
            }

            List<PointLatLng> polygonPoints = new List<PointLatLng>();
            if (drawnpolygonsoverlay.Polygons.Count == 0)
            {
                drawnpolygon.Points.Clear();
                drawnpolygonsoverlay.Polygons.Add(drawnpolygon);
            }

            drawnpolygon.Fill = Brushes.Transparent;

            // remove full loop is exists
            if (drawnpolygon.Points.Count > 1 &&
                drawnpolygon.Points[0] == drawnpolygon.Points[drawnpolygon.Points.Count - 1])
                drawnpolygon.Points.RemoveAt(drawnpolygon.Points.Count - 1); // unmake a full loop

            drawnpolygon.Points.Add(new PointLatLng(MouseDownStart.Lat, MouseDownStart.Lng));

            redrawPolygonSurvey(drawnpolygon.Points.Select(a => new PointLatLngAlt(a)).ToList());

            MainMap.Invalidate();
        }

        public void areaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double aream2 = Math.Abs((double) calcpolygonarea(drawnpolygon.Points));

            double areaa = aream2 * 0.000247105;

            double areaha = aream2 * 1e-4;

            double areasqf = aream2 * 10.7639;

            CustomMessageBox.Show(
                "Area: " + aream2.ToString("0") + " m2\n\t" + areaa.ToString("0.00") + " Acre\n\t" +
                areaha.ToString("0.00") + " Hectare\n\t" + areasqf.ToString("0") + " sqf", "Area");
        }

        /// <summary>
        /// Adds a new row to the datagrid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void BUT_Add_Click(object sender, EventArgs e)
        {

            updateUndoBuffer(true); // no new row added yet. So no need to delete
            if (Commands.CurrentRow == null)
            {
                selectedrow = 0;
            }
            else
            {
                selectedrow = Commands.CurrentRow.Index;
            }

            if (Commands.RowCount <= 1)
            {
                selectedrow = Commands.Rows.Add();
            }
            else
            {
                if (Commands.RowCount == selectedrow + 1)
                {
                    DataGridViewRow temp = Commands.Rows[selectedrow];
                    selectedrow = Commands.Rows.Add();
                }
                else
                {
                    Commands.Rows.Insert(selectedrow + 1, 1);
                }
            }

            writeKML();
        }

        private void BUT_grid_Click(object sender, EventArgs e)
        {
        }

        public void BUT_loadwpfile_Click(object sender, EventArgs e)
        {
            if (checkBox_multiplePlans.Checked)
            {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "Select folder containing waypoint files";
                    if (Directory.Exists(Settings.Instance["WPFileDirectory"] ?? ""))
                        fbd.SelectedPath = Settings.Instance["WPFileDirectory"];


                    if (fbd.ShowDialog() == DialogResult.OK)
                    {
                        string selectedPath = fbd.SelectedPath;
                        LoadWaypointFiles(selectedPath);
                    }
                }
                return;
            }


            using (OpenFileDialog fd = new OpenFileDialog())
            {
                fd.Filter = "All Supported Types|*.txt;*.waypoints;*.shp;*.plan;*.kml";
                if (Directory.Exists(Settings.Instance["WPFileDirectory"] ?? ""))
                    fd.InitialDirectory = Settings.Instance["WPFileDirectory"];
                DialogResult result = fd.ShowDialog();
                string file = fd.FileName;

                if (File.Exists(file))
                {
                    currentPlanFileForMarkerColor = file;
                    Settings.Instance["WPFileDirectory"] = Path.GetDirectoryName(file);
                    if (file.ToLower().EndsWith(".shp"))
                    {
                        try
                        {
                            LoadSHPFile(file);
                        }
                        catch
                        {
                            CustomMessageBox.Show("Error opening File", Strings.ERROR);
                            return;
                        }
                    }
                    else if (file.ToLower().EndsWith(".kml"))
                    {
                        try
                        {
                            var kml = File.ReadAllText(file);
                            var parser = new Parser();
                            parser.ElementAdded += processKMLMission;
                            parser.ParseString(kml, false);
                        }
                        catch
                        {
                            CustomMessageBox.Show("Error opening File", Strings.ERROR);
                            return;
                        }
                    }
                    else
                    {
                        string line = "";
                        using (var fstream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        using (var fs = new StreamReader(fstream))
                        {
                            line = fs.ReadLine();
                        }

                        if (line.StartsWith("{"))
                        {
                            var format = MissionFile.ReadFile(file);

                            var cmds = MissionFile.ConvertToLocationwps(format);

                            processToScreen(cmds);

                            writeKML();

                            MainMap.ZoomAndCenterMarkers("WPOverlay");
                        }
                        else
                        {
                            wpfilename = file;
                            readQGC110wpfile(file);
                        }
                    }

                    lbl_wpfile.Text = "Loaded " + Path.GetFileName(file);
                }
            }
        }

        public void BUT_saveWPFile_Click(object sender, EventArgs e)
        {
            SaveFile_Click(null, null);
        }

        public void but_writewpfast_Click(object sender, EventArgs e)
        {
            if ((altmode) CMB_altmode.SelectedValue == altmode.Absolute)
            {
                if ((int) DialogResult.No ==
                    CustomMessageBox.Show("Absolute Alt is selected are you sure?", "Alt Mode",
                        MessageBoxButtons.YesNo))
                {
                    CMB_altmode.SelectedValue = (int) altmode.Relative;
                }
            }

            if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue != MAVLink.MAV_MISSION_TYPE.MISSION)
            {
                CustomMessageBox.Show("Only available for missions");
                return;
            }

            // check home
            Locationwp home = new Locationwp();
            try
            {
                home.id = (ushort) MAVLink.MAV_CMD.WAYPOINT;
                home.lat = (double.Parse(TXT_homelat.Text));
                home.lng = (double.Parse(TXT_homelng.Text));
                home.alt = (float.Parse(TXT_homealt.Text) / CurrentState.multiplierdist); // use saved home
            }
            catch
            {
                CustomMessageBox.Show("Your home location is invalid", Strings.ERROR);
                return;
            }

            // check for invalid grid data
            for (int a = 0; a < Commands.Rows.Count - 0; a++)
            {
                for (int b = 0; b < Commands.ColumnCount - 0; b++)
                {
                    double answer;
                    if (b >= 1 && b <= 7)
                    {
                        if (!double.TryParse(Commands[b, a].Value.ToString(), out answer))
                        {
                            CustomMessageBox.Show("There are errors in your mission");
                            return;
                        }
                    }

                    if (TXT_altwarn.Text == "") TXT_altwarn.Text = (0).ToString();

                    if (Commands.Rows[a].Cells[Command.Index].Value.ToString().Contains("UNKNOWN"))
                        continue;


                    ushort cmd = getCmdID(Commands.Rows[a].Cells[Command.Index].Value.ToString());
                    if (cmd < (ushort) MAVLink.MAV_CMD.LAST &&
                        double.Parse(Commands[Alt.Index, a].Value.ToString()) < double.Parse(TXT_altwarn.Text))
                    {
                        if (cmd != (ushort) MAVLink.MAV_CMD.TAKEOFF &&
                            cmd != (ushort) MAVLink.MAV_CMD.LAND &&
                            cmd != (ushort) MAVLink.MAV_CMD.RETURN_TO_LAUNCH)
                        {
                            CustomMessageBox.Show("Low alt on WP#" + (a + 1) +
                                                  "\nPlease reduce the alt warning, or increase the altitude");
                            return;
                        }
                    }
                }
                if (!checkZeroAlts(a))
                    return;
            }

            IProgressReporterDialogue frmProgressReporter = new ProgressReporterDialogue
            {
                StartPosition = FormStartPosition.CenterScreen,
                Text = "Sending WP's"
            };

            frmProgressReporter.DoWork += saveWPsFast;

            frmProgressReporter.UpdateProgressAndStatus(-1, "Sending WP's");

            ThemeManager.ApplyThemeTo(frmProgressReporter);

            frmProgressReporter.RunBackgroundOperationAsync();

            frmProgressReporter.Dispose();

            MainMap.Focus();
        }

        private double calcpolygonarea(List<PointLatLng> polygon)
        {
            // should be a closed polygon
            // coords are in lat long
            // need utm to calc area

            if (polygon.Count == 0)
            {
                CustomMessageBox.Show("Please define a polygon!");
                return 0;
            }

            // close the polygon
            if (polygon[0] != polygon[polygon.Count - 1])
                polygon.Add(polygon[0]); // make a full loop

            CoordinateTransformationFactory ctfac = new CoordinateTransformationFactory();

            IGeographicCoordinateSystem wgs84 = GeographicCoordinateSystem.WGS84;

            int utmzone = (int) ((polygon[0].Lng - -186.0) / 6.0);

            IProjectedCoordinateSystem utm = ProjectedCoordinateSystem.WGS84_UTM(utmzone,
                polygon[0].Lat < 0 ? false : true);

            ICoordinateTransformation trans = ctfac.CreateFromCoordinateSystems(wgs84, utm);

            double prod1 = 0;
            double prod2 = 0;

            for (int a = 0; a < (polygon.Count - 1); a++)
            {
                double[] pll1 = {polygon[a].Lng, polygon[a].Lat};
                double[] pll2 = {polygon[a + 1].Lng, polygon[a + 1].Lat};

                double[] p1 = trans.MathTransform.Transform(pll1);
                double[] p2 = trans.MathTransform.Transform(pll2);

                prod1 += p1[0] * p2[1];
                prod2 += p1[1] * p2[0];
            }

            double answer = (prod1 - prod2) / 2;

            if (polygon[0] == polygon[polygon.Count - 1])
                polygon.RemoveAt(polygon.Count - 1); // unmake a full loop

            return answer;
        }

        private void ChangeColumnHeader(string command)
        {
            try
            {
                if (cmdParamNames.ContainsKey(command))
                    for (int i = 1; i <= 7; i++)
                        Commands.Columns[i].HeaderText = cmdParamNames[command][i - 1];
                else
                    for (int i = 1; i <= 7; i++)
                        Commands.Columns[i].HeaderText = "setme";
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show(ex.ToString());
            }
        }

        public void chk_grid_CheckedChanged(object sender, EventArgs e)
        {
            grid = chk_grid.Checked;
            this.MainMap.Refresh();
        }

        public void CHK_splinedefault_CheckedChanged(object sender, EventArgs e)
        {
            splinemode = CHK_splinedefault.Checked;
        }

        public void clearMissionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            quickadd = true;

            // mono fix
            try
            {
                Commands.CurrentCell = null;
            }
            catch
            {
            }

            Commands.Rows.Clear();

            selectedrow = 0;
            quickadd = false;
            writeKML();
        }

        public void clearPolygonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            polygongridmode = false;
            if (drawnpolygon == null)
                return;
            drawnpolygon.Points.Clear();
            drawnpolygonsoverlay.Markers.Clear();
            MainMap.Invalidate();

            writeKML();
        }

        public void clearRallyPointsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                    "RALLY_TOTAL", 0);
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            rallypointoverlay.Markers.Clear();
            MainV2.comPort.MAV.rallypoints.Clear();
        }

        public void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //FENCE_ENABLE ON COPTER
            //FENCE_ACTION ON PLANE

            try
            {
                MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                    "FENCE_ENABLE", 0);
            }
            catch
            {
                CustomMessageBox.Show("Failed to set FENCE_ENABLE");
                return;
            }

            try
            {
                MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                    "FENCE_ACTION", 0);
            }
            catch
            {
                CustomMessageBox.Show("Failed to set FENCE_ACTION");
                return;
            }

            try
            {
                MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                    "FENCE_TOTAL", 0);
            }
            catch
            {
                CustomMessageBox.Show("Failed to set FENCE_TOTAL");
                return;
            }

            // clear all
            drawnpolygonsoverlay.Polygons.Clear();
            drawnpolygonsoverlay.Markers.Clear();
            geofenceoverlay.Polygons.Clear();
            geofencepolygon.Points.Clear();
        }

        public void CMB_altmode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CMB_altmode.SelectedValue == null)
            {
                CMB_altmode.SelectedIndex = 0;
            }
            else
            {
                currentaltmode = (altmode) CMB_altmode.SelectedValue;
                Settings.Instance["FPaltmode"] = ((int) currentaltmode).ToString();
            }
        }

        public void Cmb_missiontype_SelectedIndexChanged(object sender, EventArgs e)
        {
            // cache the mission we are leaving (since SelectedValue already changed)
            try
            {
                if (_lastMissionTypeForCache.HasValue)
                {
                    var key = GetMissionCacheKey(_lastMissionTypeForCache.Value);
                    var list = GetCommandList();

                    // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem START
                    //lock (MissionCacheByMav)
                    //{
                    //    MissionCacheByMav[key] = list;
                    //}                    
                    // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem END

                    // 18nov2026_PlannerMapHomeProblem START
                    var cache = new MissionCache
                    {
                        HomeLat = double.Parse(TXT_homelat.Text),
                        HomeLng = double.Parse(TXT_homelng.Text),
                        HomeAlt = double.Parse(TXT_homealt.Text),
                        Waypoints = list.Select(a => (Locationwp)a).ToList()
                    };

                    lock (MissionCacheByMav)
                    {
                        MissionCacheByMav[key] = cache;
                    }
                    // 18nov2026_PlannerMapHomeProblem END

                    PersistMissionToDisk(_lastMissionTypeForCache.Value, list);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            // switch the mavcmd list and init
            Activate();

            var wp = MainMap.Overlays.Where(a => a.Id == "WPOverlay");
            var fence = MainMap.Overlays.Where(a => a.Id == "fence");
            var rally = MainMap.Overlays.Where(a => a.Id == "rally");

            if (wp.Count() > 0) MainMap.Overlays.Remove(wp.First());
            if (fence.Count() > 0) MainMap.Overlays.Remove(fence.First());
            if (rally.Count() > 0) MainMap.Overlays.Remove(rally.First());

            // switching mission type should keep a separate set per (sysid,compid,mission-type)
            //RestoreMissionForCurrentMav(); // commented under 18nov2026_PlannerMapHomeProblem 

            if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.FENCE)
            {
                Common.MessageShowAgain("FlightPlan Fence", "Please use the Polygon drawing tool to draw " +
                                                            "Inclusion and Exclusion areas (round circle to the left)," +
                                                            " once drawn use the same icon to convert it to a inclusion " +
                                                            "or exclusion fence");
            }

            _lastMissionTypeForCache = (MAVLink.MAV_MISSION_TYPE?) cmb_missiontype?.SelectedValue;
        }

        private void comboBoxMapType_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                // check if we are setting the initial state
                if (MainMap.MapProvider != GMapProviders.EmptyProvider &&
                    (GMapProvider) comboBoxMapType.SelectedItem == MapboxUser.Instance)
                {
                    var url = Settings.Instance["MapBoxURL", ""];
                    InputBox.Show("Enter MapBox Share URL", "Enter MapBox Share URL", ref url);
                    var match = Regex.Matches(url, @"\/styles\/[^\/]+\/([^\/]+)\/([^\/\.]+).*access_token=([^#&=]+)");
                    if (match != null)
                    {
                        MapboxUser.Instance.UserName = match[0].Groups[1].Value;
                        MapboxUser.Instance.StyleId = match[0].Groups[2].Value;
                        MapboxUser.Instance.MapKey = match[0].Groups[3].Value;
                        Settings.Instance["MapBoxURL"] = url;
                    }
                    else
                    {
                        CustomMessageBox.Show(Strings.InvalidField, Strings.ERROR);
                        return;
                    }
                }

                MainMap.MapProvider = (GMapProvider) comboBoxMapType.SelectedItem;
                if(FlightData.mymap != null)
                    FlightData.mymap.MapProvider = (GMapProvider) comboBoxMapType.SelectedItem;
                Settings.Instance["MapType"] = comboBoxMapType.Text;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                CustomMessageBox.Show("Map change failed. try zooming out first.");
            }
        }

        /// <summary>
        /// used to control buttons in the datagrid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Commands_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;
                if (e.ColumnIndex == Delete.Index && (e.RowIndex + 0) < Commands.RowCount) // delete
                {
                    updateUndoBuffer(true);
                    quickadd = true;
                    // mono fix
                    Commands.CurrentCell = null;
                    Commands.Rows.RemoveAt(e.RowIndex);
                    quickadd = false;
                    writeKML();
                }

                if (e.ColumnIndex == Up.Index && e.RowIndex != 0) // up
                {
                    updateUndoBuffer(true);
                    DataGridViewRow myrow = Commands.CurrentRow;
                    Commands.Rows.Remove(myrow);
                    Commands.Rows.Insert(e.RowIndex - 1, myrow);
                    writeKML();
                }

                if (e.ColumnIndex == Down.Index && e.RowIndex < Commands.RowCount - 1) // down
                {
                    updateUndoBuffer(true);
                    DataGridViewRow myrow = Commands.CurrentRow;
                    Commands.Rows.Remove(myrow);
                    Commands.Rows.Insert(e.RowIndex + 1, myrow);
                    writeKML();
                }
            }
            catch (Exception)
            {
                CustomMessageBox.Show("Row error");
            }
        }

        public void Commands_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // we have modified a utm coords
            if (e.ColumnIndex == coordZone.Index ||
                e.ColumnIndex == coordNorthing.Index ||
                e.ColumnIndex == coordEasting.Index)
            {
                convertFromUTM(e.RowIndex);
            }

            if (e.ColumnIndex == MGRS.Index)
            {
                convertFromMGRS(e.RowIndex);
            }

            // we have modified a ll coord
            if (e.ColumnIndex == Lat.Index ||
                e.ColumnIndex == Lon.Index)
            {
                try
                {
                    var lat = double.Parse(Commands.Rows[e.RowIndex].Cells[Lat.Index].Value.ToString());
                    var lng = double.Parse(Commands.Rows[e.RowIndex].Cells[Lon.Index].Value.ToString());
                    convertFromGeographic(lat, lng);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    CustomMessageBox.Show("Invalid Lat/Long, please fix", Strings.ERROR);
                }
            }

            Commands_RowEnter(null,
                new DataGridViewCellEventArgs(Commands.CurrentCell.ColumnIndex, Commands.CurrentCell.RowIndex));

            try
            {
                writeKML();
            }
            catch (FormatException)
            {
                CustomMessageBox.Show(Strings.InvalidNumberEntered, Strings.ERROR);
            }
        }

        public void Commands_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            log.Info(e.Exception + " " + e.Context + " col " + e.ColumnIndex);
            e.Cancel = false;
            e.ThrowException = false;
            //throw new NotImplementedException();
        }

        public void Commands_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            e.Row.Cells[Frame.Index].Value = CMB_altmode.SelectedValue;
            e.Row.Cells[Delete.Index].Value = "X";
            e.Row.Cells[Up.Index].Value = Resources.up;
            e.Row.Cells[Down.Index].Value = Resources.down;
        }

        public void Commands_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control.GetType() == typeof(DataGridViewComboBoxEditingControl))
            {
                var temp = ((ComboBox) e.Control);
                ((ComboBox) e.Control).SelectionChangeCommitted -= Commands_SelectionChangeCommitted;
                ((ComboBox) e.Control).SelectionChangeCommitted += Commands_SelectionChangeCommitted;
                ((ComboBox) e.Control).ForeColor = Color.White;
                ((ComboBox) e.Control).BackColor = Color.FromArgb(0x43, 0x44, 0x45);
                Debug.WriteLine("Setting event handle");
            }
        }

        /// <summary>
        /// Used to update column headers
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Commands_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (quickadd)
                return;
            try
            {
                selectedrow = e.RowIndex;
                string option = Commands[Command.Index, selectedrow].EditedFormattedValue.ToString();
                string cmd;
                try
                {
                    if (Commands[Command.Index, selectedrow].Value != null)
                        cmd = Commands[Command.Index, selectedrow].Value.ToString();
                    else
                        cmd = option;
                }
                catch
                {
                    cmd = option;
                }

                //Console.WriteLine("editformat " + option + " value " + cmd);
                ChangeColumnHeader(cmd);

                if (cmd == "WAYPOINT")
                {
                }

                //  writeKML();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show(ex.ToString());
            }
        }

        public void Commands_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for (int i = 0; i < Commands.ColumnCount; i++)
            {
                DataGridViewCell tcell = Commands.Rows[e.RowIndex].Cells[i];
                if (tcell.GetType() == typeof(DataGridViewTextBoxCell))
                {
                    if (tcell.Value == null)
                        tcell.Value = "0";
                }
            }

            DataGridViewComboBoxCell cell = Commands.Rows[e.RowIndex].Cells[Command.Index] as DataGridViewComboBoxCell;
            if (cell.Value == null)
            {
                cell.Value = "WAYPOINT";
                cell.DropDownWidth = 200;
                Commands.Rows[e.RowIndex].Cells[Delete.Index].Value = "X";
                if (!quickadd)
                {
                    Commands_RowEnter(sender, new DataGridViewCellEventArgs(0, e.RowIndex - 0)); // do header labels
                    Commands_RowValidating(sender, new DataGridViewCellCancelEventArgs(0, e.RowIndex));
                    // do default values
                }
            }

            DataGridViewComboBoxCell cellFrame =
                Commands.Rows[e.RowIndex].Cells[Frame.Index] as DataGridViewComboBoxCell;
            if (cellFrame.Value == null)
            {
                cellFrame.Value = CMB_altmode.SelectedValue;
            }


            if (quickadd)
                return;

            try
            {
                Commands.CurrentCell = Commands.Rows[e.RowIndex].Cells[0];

                if (Commands.Rows.Count > 1 && e.RowIndex != 0)
                {
                    if (Commands.Rows[e.RowIndex - 1].Cells[Command.Index].Value.ToString() == "WAYPOINT")
                    {
                        Commands.Rows[e.RowIndex].Selected = true; // highlight row
                    }
                    else
                    {
                        Commands.CurrentCell = Commands[1, e.RowIndex - 1];
                        //Commands_RowEnter(sender, new DataGridViewCellEventArgs(0, e.RowIndex-1));
                    }
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.ToString());//may need 06june26_correction
            }
            // Commands.EndEdit();
        }

        public void Commands_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            writeKML();
        }

        public void Commands_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            selectedrow = e.RowIndex;
            Commands_RowEnter(sender, new DataGridViewCellEventArgs(0, e.RowIndex - 0));
            // do header labels - encure we dont 0 out valid colums
            int cols = Commands.Columns.Count;
            for (int a = 1; a < cols; a++)
            {
                DataGridViewTextBoxCell cell;
                cell = Commands.Rows[selectedrow].Cells[a] as DataGridViewTextBoxCell;

                if (Commands.Columns[a].HeaderText.Equals("") && cell != null && cell.Value == null)
                {
                    cell.Value = "0";
                }
                else
                {
                    if (cell != null && (cell.Value == null || cell.Value.ToString() == ""))
                    {
                        cell.Value = "?";
                    }
                }
            }
        }

        private void Commands_SelectionChangeCommitted(object sender, EventArgs e)
        {
            // update row headers
            ((ComboBox) sender).ForeColor = Color.White;
            ChangeColumnHeader(((ComboBox) sender).Text);
                try
            {
                //Put cmdID to a TAG, in case user delete the command from the list and it must change back to UNKNOWN
                if (((ComboBox)sender).Text != "UNKNOWN")
                {
                    Commands.Rows[selectedrow].Cells[Command.Index].Tag = getCmdID(((ComboBox)sender).Text);
                }
                // default takeoff to non 0 alt
                if (((ComboBox) sender).Text == "TAKEOFF")
                {
                    if (Commands.Rows[selectedrow].Cells[Alt.Index].Value != null &&
                        Commands.Rows[selectedrow].Cells[Alt.Index].Value.ToString() == "0")
                        Commands.Rows[selectedrow].Cells[Alt.Index].Value = TXT_DefaultAlt.Text;

                    //Zero out lat and lon since it is not used in the takeoff command
                    if (Commands.Rows[selectedrow].Cells[Lat.Index].Value != null)
                        Commands.Rows[selectedrow].Cells[Lat.Index].Value = "0";
                    if (Commands.Rows[selectedrow].Cells[Lon.Index].Value != null)
                        Commands.Rows[selectedrow].Cells[Lon.Index].Value = "0";


                }

                // default land to 0
                if (((ComboBox) sender).Text == "LAND")
                {
                    if (Commands.Rows[selectedrow].Cells[Alt.Index].Value != null)
                        Commands.Rows[selectedrow].Cells[Alt.Index].Value = "0";
                }

                // default to take shot
                if (((ComboBox) sender).Text == "DO_DIGICAM_CONTROL")
                {
                    if (Commands.Rows[selectedrow].Cells[Lat.Index].Value != null &&
                        Commands.Rows[selectedrow].Cells[Lat.Index].Value.ToString() == "0")
                        Commands.Rows[selectedrow].Cells[Lat.Index].Value = (1).ToString();
                }

                if (((ComboBox) sender).Text == "UNKNOWN")
                {
                    string cmdid = "-1";
                    if (InputBox.Show("Mavlink ID", "Please enter the command ID", ref cmdid) == DialogResult.OK)
                    {
                        if (cmdid != "-1")
                        {
                            Commands.Rows[selectedrow].Cells[Command.Index].Tag = ushort.Parse(cmdid);
                        }
                    }
                }

                for (int i = 0; i < Commands.ColumnCount; i++)
                {
                    DataGridViewCell tcell = Commands.Rows[selectedrow].Cells[i];
                    if (tcell.GetType() == typeof(DataGridViewTextBoxCell))
                    {
                        if (tcell.Value.ToString() == "?")
                            tcell.Value = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        /// <summary>
        /// Saves this forms config to MAIN, where it is written in a global config
        /// </summary>
        /// <param name="write">true/false</param>
        private void config(bool write)
        {
            if (write)
            {
                Settings.Instance["TXT_homelat"] = TXT_homelat.Text;
                Settings.Instance["TXT_homelng"] = TXT_homelng.Text;
                Settings.Instance["TXT_homealt"] = TXT_homealt.Text;


                Settings.Instance["TXT_WPRad"] = TXT_WPRad.Text;

                Settings.Instance["TXT_loiterrad"] = TXT_loiterrad.Text;

                Settings.Instance["TXT_DefaultAlt"] = TXT_DefaultAlt.Text;

                Settings.Instance["CMB_altmode"] = CMB_altmode.Text;

                Settings.Instance["fpminaltwarning"] = TXT_altwarn.Text;

                Settings.Instance["fpcoordmouse"] = coords1.System;
            }
            else
            {
                foreach (string key in Settings.Instance.Keys)
                {
                    switch (key)
                    {
                        case "TXT_WPRad":
                            TXT_WPRad.Text = "" + Settings.Instance[key];
                            startupWPradius = TXT_WPRad.Text;
                            break;
                        case "TXT_loiterrad":
                            TXT_loiterrad.Text = "" + Settings.Instance[key];
                            break;
                        case "TXT_DefaultAlt":
                            TXT_DefaultAlt.Text = "" + Settings.Instance[key];
                            break;
                        case "CMB_altmode":
                            CMB_altmode.Text = "" + Settings.Instance[key];
                            break;
                        case "fpminaltwarning":
                            TXT_altwarn.Text = "" + Settings.Instance["fpminaltwarning"];
                            break;
                        case "fpcoordmouse":
                            coords1.System = "" + Settings.Instance[key];
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        public void ContextMeasure_Click(object sender, EventArgs e)
        {
            if (startmeasure.IsEmpty)
            {
                startmeasure = MouseDownStart;
                polygonsoverlay.Markers.Add(new GMarkerGoogle(MouseDownStart, GMarkerGoogleType.red));
                MainMap.Invalidate();
                Common.MessageShowAgain("Measure Dist",
                    "You can now pan/zoom around.\nClick this option again to get the distance.");
            }
            else
            {
                List<PointLatLng> polygonPoints = new List<PointLatLng>
                {
                    startmeasure,
                    MouseDownStart
                };

                GMapPolygon line = new GMapPolygon(polygonPoints, "measure dist");
                line.Stroke.Color = Color.Green;

                polygonsoverlay.Polygons.Add(line);

                polygonsoverlay.Markers.Add(new GMarkerGoogle(MouseDownStart, GMarkerGoogleType.red));
                MainMap.Invalidate();
                CustomMessageBox.Show("Distance: " +
                                      FormatDistance(
                                          MainMap.MapProvider.Projection.GetDistance(startmeasure, MouseDownStart),
                                          true) +
                                      " AZ: " +
                                      (MainMap.MapProvider.Projection.GetBearing(startmeasure, MouseDownStart)
                                          .ToString("0")));
                polygonsoverlay.Polygons.Remove(line);
                polygonsoverlay.Markers.Clear();
                startmeasure = new PointLatLng();
            }
        }

        public void contextMenuStrip1_Closed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            //  if (e.CloseReason.ToString() == "AppClicked" || e.CloseReason.ToString() == "AppFocusChange")
            //     isMouseClickOffMenu = true;
        }

        public void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (CurentRectMarker == null && CurrentRallyPt == null && groupmarkers.Count == 0)
            {
                deleteWPToolStripMenuItem.Enabled = false;
            }
            else
            {
                deleteWPToolStripMenuItem.Enabled = true;
            }

            if (MainV2.comPort != null && MainV2.comPort.MAV != null)
            {
                if ((MainV2.comPort.MAV.cs.capabilities & (int) MAVLink.MAV_PROTOCOL_CAPABILITY.MISSION_FENCE) > 0)
                {
                    geoFenceToolStripMenuItem.Visible = false;
                    rallyPointsToolStripMenuItem.Visible = false;
                }
                else
                {
                    geoFenceToolStripMenuItem.Visible = true;
                    rallyPointsToolStripMenuItem.Visible = true;
                }
            }

            isMouseClickOffMenu = false; // Just incase
        }

        public void ContextMenuStripPoly_Opening(object sender, CancelEventArgs e)
        {
            // update the displayed items
            if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.RALLY)
            {
                fenceInclusionToolStripMenuItem.Visible = false;
                fenceExclusionToolStripMenuItem.Visible = false;
            }
            else if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.FENCE)
            {
                fenceInclusionToolStripMenuItem.Visible = true;
                fenceExclusionToolStripMenuItem.Visible = true;
            }
            else
            {
                fenceInclusionToolStripMenuItem.Visible = false;
                fenceExclusionToolStripMenuItem.Visible = false;
            }
        }

        private void convertFromGeographic(double lat, double lng)
        {
            if (lat == 0 && lng == 0)
            {
                return;
            }

            // always update other systems, incase user switchs while planning
            try
            {
                //UTM
                var temp = new PointLatLngAlt(lat, lng);
                int zone = temp.GetUTMZone();
                var temp2 = temp.ToUTM();
                Commands[coordZone.Index, selectedrow].Value = zone;
                Commands[coordEasting.Index, selectedrow].Value = temp2[0].ToString("0.000");
                Commands[coordNorthing.Index, selectedrow].Value = temp2[1].ToString("0.000");
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            try
            {
                //MGRS
                Commands[MGRS.Index, selectedrow].Value = ((MGRS) new Geographic(lng, lat)).ToString();
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        private void convertFromMGRS(int rowindex)
        {
            try
            {
                var mgrs = Commands[MGRS.Index, rowindex].Value.ToString();

                MGRS temp = new MGRS(mgrs);

                var convert = temp.ConvertTo<Geographic>();

                if (convert.Latitude == 0 || convert.Longitude == 0)
                    return;

                Commands[Lat.Index, rowindex].Value = convert.Latitude.ToString();
                Commands[Lon.Index, rowindex].Value = convert.Longitude.ToString();

            }
            catch (Exception ex)
            {
                log.Error(ex);
                return;
            }
        }

        private void convertFromUTM(int rowindex)
        {
            try
            {
                var zone = int.Parse(Commands[coordZone.Index, rowindex].Value.ToString());

                var east = double.Parse(Commands[coordEasting.Index, rowindex].Value.ToString());

                var north = double.Parse(Commands[coordNorthing.Index, rowindex].Value.ToString());

                if (east == 0 && north == 0)
                {
                    return;
                }

                var utm = new utmpos(east, north, zone);

                Commands[Lat.Index, rowindex].Value = utm.ToLLA().Lat;
                Commands[Lon.Index, rowindex].Value = utm.ToLLA().Lng;

            }
            catch (Exception ex)
            {
                log.Error(ex);
                return;
            }
        }

        private void ConvertUTMCoords(GMapRoute route, int zone = -9999)
        {
            for (int i = 0; i < route.Points.Count; i++)
            {
                var pnt = route.Points[i];
                // load input
                utmpos pos = new utmpos(pnt.Lng, pnt.Lat, zone);
                // convert to geo
                var llh = pos.ToLLA();
                // save it back
                route.Points[i] = llh;
                //route.Points[i].Lng = llh.Lng;
            }
        }

        public void coords1_SystemChanged(object sender, EventArgs e)
        {
            if (coords1.System == Coords.CoordsSystems.GEO.ToString())
            {
                Lat.Visible = true;
                Lon.Visible = true;

                coordZone.Visible = false;
                coordEasting.Visible = false;
                coordNorthing.Visible = false;
                MGRS.Visible = false;
            }
            else if (coords1.System == Coords.CoordsSystems.MGRS.ToString())
            {
                Lat.Visible = false;
                Lon.Visible = false;

                coordZone.Visible = false;
                coordEasting.Visible = false;
                coordNorthing.Visible = false;
                MGRS.Visible = true;
            }
            else if (coords1.System == Coords.CoordsSystems.UTM.ToString())
            {
                Lat.Visible = false;
                Lon.Visible = false;

                coordZone.Visible = true;
                coordEasting.Visible = true;
                coordNorthing.Visible = true;
                MGRS.Visible = false;
            }
        }

        public void createCircleSurveyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Utilities.CircleSurveyMission.createGrid(MouseDownEnd);
        }

        public void createSplineCircleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string RadiusIn = "50";
            if (DialogResult.Cancel == InputBox.Show("Radius", "Radius", ref RadiusIn))
                return;

            string minaltin = "5";
            if (DialogResult.Cancel == InputBox.Show("min alt", "Min Alt", ref minaltin))
                return;

            string maxaltin = "20";
            if (DialogResult.Cancel == InputBox.Show("max alt", "Max Alt", ref maxaltin))
                return;

            string altstepin = "5";
            if (DialogResult.Cancel == InputBox.Show("alt step", "alt step", ref altstepin))
                return;


            string startanglein = "0";
            if (DialogResult.Cancel == InputBox.Show("angle", "Angle of first point (whole degrees)", ref startanglein))
                return;

            int Points = 4;
            int Radius = 0;
            int startangle = 0;
            int minalt = 5;
            int maxalt = 20;
            int altstep = 5;
            if (!int.TryParse(RadiusIn, out Radius))
            {
                CustomMessageBox.Show("Bad Radius");
                return;
            }

            if (!int.TryParse(minaltin, out minalt))
            {
                CustomMessageBox.Show("Bad min alt");
                return;
            }

            if (!int.TryParse(maxaltin, out maxalt))
            {
                CustomMessageBox.Show("Bad maxalt");
                return;
            }

            if (!int.TryParse(altstepin, out altstep))
            {
                CustomMessageBox.Show("Bad alt step");
                return;
            }

            double a = startangle;
            double step = 360.0f / Points;

            updateUndoBuffer(false);
            quickadd = true;

            AddCommand(MAVLink.MAV_CMD.DO_SET_ROI, 0, 0, 0, 0, MouseDownStart.Lng, MouseDownStart.Lat, 0);

            bool startup = true;

            for (int stepalt = minalt; stepalt <= maxalt;)
            {
                for (a = 0; a <= (startangle + 360) && a >= 0; a += step)
                {
                    selectedrow = Commands.Rows.Add();

                    Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString();

                    ChangeColumnHeader(MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString());

                    float d = Radius;
                    float R = 6371000;

                    var lat2 = Math.Asin(Math.Sin(MouseDownEnd.Lat * MathHelper.deg2rad) * Math.Cos(d / R) +
                                         Math.Cos(MouseDownEnd.Lat * MathHelper.deg2rad) * Math.Sin(d / R) *
                                         Math.Cos(a * MathHelper.deg2rad));
                    var lon2 = MouseDownEnd.Lng * MathHelper.deg2rad +
                               Math.Atan2(
                                   Math.Sin(a * MathHelper.deg2rad) * Math.Sin(d / R) *
                                   Math.Cos(MouseDownEnd.Lat * MathHelper.deg2rad),
                                   Math.Cos(d / R) - Math.Sin(MouseDownEnd.Lat * MathHelper.deg2rad) * Math.Sin(lat2));

                    PointLatLng pll = new PointLatLng(lat2 * MathHelper.rad2deg, lon2 * MathHelper.rad2deg);


                    setfromMap(pll.Lat, pll.Lng, stepalt);

                    if (!startup)
                        stepalt += altstep / Points;
                }

                // reset back to the start
                if (startup)
                    stepalt = minalt;

                // we have finsihed the first run
                startup = false;
            }

            quickadd = false;
            writeKML();
        }

        public void createWpCircleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string RadiusIn = "50";
            if (DialogResult.Cancel == InputBox.Show("Radius", "Radius", ref RadiusIn))
                return;

            string Pointsin = "20";
            if (DialogResult.Cancel == InputBox.Show("Points", "Number of points to generate Circle", ref Pointsin))
                return;

            string Directionin = "1";
            if (DialogResult.Cancel == InputBox.Show("Points", "Direction of circle (-1 or 1)", ref Directionin))
                return;

            string startanglein = "0";
            if (DialogResult.Cancel == InputBox.Show("angle", "Angle of first point (whole degrees)", ref startanglein))
                return;

            int Points = 0;
            int Radius = 0;
            int Direction = 1;
            int startangle = 0;

            if (!int.TryParse(RadiusIn, out Radius))
            {
                CustomMessageBox.Show("Bad Radius");
                return;
            }

            Radius = (int) (Radius / CurrentState.multiplierdist);

            if (!int.TryParse(Pointsin, out Points))
            {
                CustomMessageBox.Show("Bad Point value");
                return;
            }

            if (!int.TryParse(Directionin, out Direction))
            {
                CustomMessageBox.Show("Bad Direction value");
                return;
            }

            if (!int.TryParse(startanglein, out startangle))
            {
                CustomMessageBox.Show("Bad start angle value");
                return;
            }

            double a = startangle;
            double step = 360.0f / Points;
            if (Direction == -1)
            {
                a += 360;
                step *= -1;
            }
            updateUndoBuffer(false);
            quickadd = true;

            for (; a <= (startangle + 360) && a >= 0; a += step)
            {
                selectedrow = Commands.Rows.Add();

                Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.WAYPOINT.ToString();

                ChangeColumnHeader(MAVLink.MAV_CMD.WAYPOINT.ToString());

                float d = Radius;
                float R = 6371000;

                var lat2 = Math.Asin(Math.Sin(MouseDownEnd.Lat * MathHelper.deg2rad) * Math.Cos(d / R) +
                                     Math.Cos(MouseDownEnd.Lat * MathHelper.deg2rad) * Math.Sin(d / R) *
                                     Math.Cos(a * MathHelper.deg2rad));
                var lon2 = MouseDownEnd.Lng * MathHelper.deg2rad +
                           Math.Atan2(
                               Math.Sin(a * MathHelper.deg2rad) * Math.Sin(d / R) *
                               Math.Cos(MouseDownEnd.Lat * MathHelper.deg2rad),
                               Math.Cos(d / R) - Math.Sin(MouseDownEnd.Lat * MathHelper.deg2rad) * Math.Sin(lat2));

                PointLatLng pll = new PointLatLng(lat2 * MathHelper.rad2deg, lon2 * MathHelper.rad2deg);

                setfromMap(pll.Lat, pll.Lng, (int) float.Parse(TXT_DefaultAlt.Text));
            }

            quickadd = false;
            writeKML();
        }

        public void currentPositionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddWPToMap(MainV2.comPort.MAV.cs.lat, MainV2.comPort.MAV.cs.lng, (int) MainV2.comPort.MAV.cs.alt);
        }

        private Locationwp DataViewtoLocationwp(int a)
        {
            try
            {
                Locationwp temp = new Locationwp();
                if (Commands.Rows[a].Cells[Command.Index].Value.ToString().Contains("UNKNOWN"))
                {
                    temp.id = (ushort) Commands.Rows[a].Cells[Command.Index].Tag;
                }
                else
                {
                    temp.id = getCmdID(Commands.Rows[a].Cells[Command.Index].Value.ToString());
                }

                temp.p1 = float.Parse(Commands.Rows[a].Cells[Param1.Index].Value.ToString());

                var command = Commands.Rows[a].Cells[Command.Index].Value.ToString();
                if (command == "WAYPOINT")
                {
                    // Clamp the delay value to 0
                    if (temp.p1 < 0)
                    {
                        temp.p1 = 0;
                        DataGridViewTextBoxCell cell = Commands.Rows[a].Cells[Param1.Index] as DataGridViewTextBoxCell;
                        cell.Value = temp.p1;
                    }
                }

                //check if the command is in the cmdParamMultipliers dictionary
                double[] multipliers;
                if (cmdParamMultipliers.ContainsKey(command))
                {
                    multipliers = cmdParamMultipliers[command];
                }
                else
                {
                    multipliers = new double[] { 1, 1, 1, 1, 1, 1, 1 };
                }

                temp.alt =
                    (float)
                    (double.Parse(Commands.Rows[a].Cells[Alt.Index].Value.ToString()) / multipliers[6]);
                temp.lat = (double.Parse(Commands.Rows[a].Cells[Lat.Index].Value.ToString()) / multipliers[4]);
                temp.lng = (double.Parse(Commands.Rows[a].Cells[Lon.Index].Value.ToString()) / multipliers[5]);

                temp.p1 = (float) (double.Parse(Commands.Rows[a].Cells[Param1.Index].Value.ToString()) / multipliers[0]);
                temp.p2 = (float) (double.Parse(Commands.Rows[a].Cells[Param2.Index].Value.ToString()) / multipliers[1]);
                temp.p3 = (float) (double.Parse(Commands.Rows[a].Cells[Param3.Index].Value.ToString()) / multipliers[2]);
                temp.p4 = (float) (double.Parse(Commands.Rows[a].Cells[Param4.Index].Value.ToString()) / multipliers[3]);

                temp.Tag = Commands.Rows[a].Cells[TagData.Index].Value;

                temp.frame = (byte) (int) Commands.Rows[a].Cells[Frame.Index].Value;

                return temp;
            }
            catch (Exception ex)
            {
                throw new FormatException("Invalid number on row " + (a + 1).ToString(), ex);
            }
        }

        public void deleteWPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int no = 0;
            if (CurentRectMarker != null)
            {
                if (int.TryParse(CurentRectMarker.InnerMarker.Tag.ToString(), out no))
                {
                    try
                    {
                        if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue ==
                            MAVLink.MAV_MISSION_TYPE.FENCE)
                            ReCalcFence(no - 1, false, true);

                        Commands.Rows.RemoveAt(no - 1); // home is 0
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                        CustomMessageBox.Show("error selecting wp, please try again.");
                    }
                }
                else if (int.TryParse(CurentRectMarker.InnerMarker.Tag.ToString().Replace("grid", ""), out no))
                {
                    try
                    {
                        drawnpolygon.Points.RemoveAt(no - 1);

                        redrawPolygonSurvey(drawnpolygon.Points.Select(a => new PointLatLngAlt(a)).ToList());
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                        CustomMessageBox.Show("Remove point Failed. Please try again.");
                    }
                }
            }
            else if (CurrentRallyPt != null)
            {
                rallypointoverlay.Markers.Remove(CurrentRallyPt);
                MainMap.Invalidate(true);

                CurrentRallyPt = null;
            }
            else if (groupmarkers.Count > 0)
            {
                for (int a = Commands.Rows.Count; a > 0; a--)
                {
                    try
                    {
                        // only numeric tagged markers map to command rows; home ("H") is excluded
                        if (groupmarkers.Contains(a.ToString())) Commands.Rows.RemoveAt(a - 1); // home is 0
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                        CustomMessageBox.Show("error selecting wp, please try again.");
                    }
                }

                groupmarkers.Clear();
            }


            if (currentMarker != null)
                CurentRectMarker = null;

            writeKML();
        }

        private void Dxf_newLine(dxf sender, netDxf.Entities.Line line)
        {
            var route = new GMapRoute(line.Handle);
            route.Points.Add(new PointLatLng(line.StartPoint.Y, line.StartPoint.X));
            route.Points.Add(new PointLatLng(line.EndPoint.Y, line.EndPoint.X));

            route.Stroke = new Pen(Color.FromArgb(line.Color.R, line.Color.G, line.Color.B));

            if (sender.Tag != null)
                ConvertUTMCoords(route, int.Parse(sender.Tag.ToString()));

            kmlpolygonsoverlay.Routes.Add(route);
        }

        private void Dxf_newLwPolyline(dxf sender, netDxf.Entities.LwPolyline pline)
        {
            var route = new GMapRoute(pline.Handle);
            foreach (var item in pline.Vertexes)
            {
                route.Points.Add(new PointLatLng(item.Position.Y, item.Position.X));
            }

            route.Stroke = new Pen(Color.FromArgb(pline.Color.R, pline.Color.G, pline.Color.B));

            if (sender.Tag != null)
                ConvertUTMCoords(route, int.Parse(sender.Tag.ToString()));

            kmlpolygonsoverlay.Routes.Add(route);
        }

        private void Dxf_newMLine(dxf sender, netDxf.Entities.MLine pline)
        {
            var route = new GMapRoute(pline.Handle);
            foreach (var item in pline.Vertexes)
            {
                route.Points.Add(new PointLatLng(item.Location.Y, item.Location.X));
            }

            route.Stroke = new Pen(Color.FromArgb(pline.Color.R, pline.Color.G, pline.Color.B));

            if (sender.Tag != null)
                ConvertUTMCoords(route, int.Parse(sender.Tag.ToString()));

            kmlpolygonsoverlay.Routes.Add(route);
        }

        private void Dxf_newPolyLine(dxf sender, netDxf.Entities.Polyline pline)
        {
            var route = new GMapRoute(pline.Handle);
            foreach (var item in pline.Vertexes)
            {
                route.Points.Add(new PointLatLng(item.Position.Y, item.Position.X));
            }

            route.Stroke = new Pen(Color.FromArgb(pline.Color.R, pline.Color.G, pline.Color.B));

            if (sender.Tag != null)
                ConvertUTMCoords(route, int.Parse(sender.Tag.ToString()));

            kmlpolygonsoverlay.Routes.Add(route);
        }

        public void elevationGraphToolStripMenuItem_Click(object sender, EventArgs e)
        {
            writeKML();
            double homealt = MainV2.comPort.MAV.cs.HomeAlt;
            Form temp = new ElevationProfile(pointlist, homealt,
                (altmode) Enum.Parse(typeof(altmode), CMB_altmode.Text));
            ThemeManager.ApplyThemeTo(temp);
            temp.ShowDialog();
        }

        public void enterUTMCoordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string easting = "578994";
            string northing = "6126244";

            if (InputBox.Show("Zone", "Enter Zone. (eg 50S, 11N)", ref zone) != DialogResult.OK)
                return;
            if (InputBox.Show("Easting", "Easting", ref easting) != DialogResult.OK)
                return;
            if (InputBox.Show("Northing", "Northing", ref northing) != DialogResult.OK)
                return;

            string newzone = zone.ToLower().Replace('s', ' ');
            newzone = newzone.ToLower().Replace('n', ' ');

            int zoneint = int.Parse(newzone);

            UTM utm = new UTM(zoneint, double.Parse(easting), double.Parse(northing),
                zone.ToLower().Contains("N") ? Geocentric.Hemisphere.North : Geocentric.Hemisphere.South);

            PointLatLngAlt ans = ((Geographic) utm);

            selectedrow = Commands.Rows.Add();

            ChangeColumnHeader(MAVLink.MAV_CMD.WAYPOINT.ToString());
            updateUndoBuffer(false);
            setfromMap(ans.Lat, ans.Lng, (int) ans.Alt);
        }

        public void FenceExclusionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int count = 0;
            drawnpolygon.Points.ForEach(a => AddCommand(MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_EXCLUSION,
                drawnpolygon.Points.Count, 0, 0, 0, a.Lng, a.Lat, count++));

            clearPolygonToolStripMenuItem_Click(null, null);
        }

        public void FenceInclusionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int count = 0;
            drawnpolygon.Points.ForEach(a => AddCommand(MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_INCLUSION,
                drawnpolygon.Points.Count, 0, 0, 0, a.Lng, a.Lat, count++));

            clearPolygonToolStripMenuItem_Click(null, null);
        }

        private void FetchPath()
        {
            PointLatLngAlt lastpnt = null;

            string maxzoomstring = "17";
            if (InputBox.Show("max zoom", "Enter the max zoom to prefetch to.", ref maxzoomstring) != DialogResult.OK)
                return;

            int maxzoom = 17;
            if (!int.TryParse(maxzoomstring, out maxzoom))
            {
                CustomMessageBox.Show(Strings.InvalidNumberEntered, Strings.ERROR);
                return;
            }

            fetchpathrip = true;

            maxzoom = Math.Min(maxzoom, MainMap.MaxZoom);

            // zoom
            for (int i = 1; i <= maxzoom; i++)
            {
                // exit if reqested
                if (!fetchpathrip)
                    break;

                lastpnt = null;
                // location
                foreach (var pnt in pointlist)
                {
                    if (pnt == null)
                        continue;

                    // exit if reqested
                    if (!fetchpathrip)
                        break;

                    // setup initial enviroment
                    if (lastpnt == null)
                    {
                        lastpnt = pnt;
                        continue;
                    }

                    RectLatLng area = new RectLatLng();
                    double top = Math.Max(lastpnt.Lat, pnt.Lat);
                    double left = Math.Min(lastpnt.Lng, pnt.Lng);
                    double bottom = Math.Min(lastpnt.Lat, pnt.Lat);
                    double right = Math.Max(lastpnt.Lng, pnt.Lng);

                    area.LocationTopLeft = new PointLatLng(top, left);
                    area.HeightLat = top - bottom;
                    area.WidthLng = right - left;

                    TilePrefetcher obj = new TilePrefetcher();
                    ThemeManager.ApplyThemeTo(obj);
                    obj.KeyDown += obj_KeyDown;
                    obj.ShowCompleteMessage = false;
                    obj.Start(area, i, MainMap.MapProvider, 0, 0);

                    if (obj.UserAborted)
                    {
                        fetchpathrip = false;
                        break;
                    }

                    lastpnt = pnt;
                }
            }
        }

        private void FillCommand(int rowIndex, MAVLink.MAV_CMD cmd, double p1, double p2, double p3, double p4,
            double x,
            double y, double z, object tag = null)
        {
            Commands.Rows[rowIndex].Cells[Command.Index].Value = cmd.ToString();
            Commands.Rows[rowIndex].Cells[TagData.Index].Tag = tag;
            Commands.Rows[rowIndex].Cells[TagData.Index].Value = tag;

            ChangeColumnHeader(cmd.ToString());

            // switch wp to spline if spline checked
            if (splinemode && cmd == MAVLink.MAV_CMD.WAYPOINT)
            {
                Commands.Rows[rowIndex].Cells[Command.Index].Value = MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString();
                ChangeColumnHeader(MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString());
            }

            if (cmd == MAVLink.MAV_CMD.WAYPOINT)
            {
                // add delay if supplied
                Commands.Rows[rowIndex].Cells[Param1.Index].Value = p1;

                setfromMap(y, x, (int) z, Math.Round(p1, 1));
            }
            else if (cmd == MAVLink.MAV_CMD.LOITER_UNLIM)
            {
                setfromMap(y, x, (int) z);
            }
            else
            {
                Commands.Rows[rowIndex].Cells[Param1.Index].Value = p1;
                Commands.Rows[rowIndex].Cells[Param2.Index].Value = p2;
                Commands.Rows[rowIndex].Cells[Param3.Index].Value = p3;
                Commands.Rows[rowIndex].Cells[Param4.Index].Value = p4;
                Commands.Rows[rowIndex].Cells[Lat.Index].Value = y;
                Commands.Rows[rowIndex].Cells[Lon.Index].Value = x;
                Commands.Rows[rowIndex].Cells[Alt.Index].Value = z;
            }
        }

        public void FlightPlanner_FormClosing(object sender, FormClosingEventArgs e)
        {
            CacheMissionForCurrentMav();
            timer1.Stop();
            stopInjectCustomMap = true;
        }

        public void FlightPlanner_Load(object sender, EventArgs e)
        {
            quickadd = true;

            Visible = false;

            config(false);

            quickadd = false;

            POI.POIModified += POI_POIModified;

            if (Settings.Instance["WMSserver"] != null)
            {
                WMSProvider.CustomWMSURL = Settings.Instance["WMSserver"];
                WMSProvider.szWmsLayer = Settings.Instance["WMSLayer"];
            }

            if (Settings.Instance["WMSTserver"] != null)
            {
                Task.Run(()=>{
                    try {
                    WMTSProvider.CustomWMTSURL = Settings.Instance["WMSTserver"];
                    WMTSProvider.LayerName = WMTSProvider.Layers[int.Parse(Settings.Instance["WMSTLayer"])];
                     this.BeginInvokeIfRequired(()=>{ MainMap.Core.ReloadMap(); });
                    } catch (Exception ex) { log.Error(ex); }
                });
            }

            TRK_zoom.Minimum = MainMap.MapProvider.MinZoom;
            TRK_zoom.Maximum = 17;
            TRK_zoom.Value = (float)MainMap.Zoom;

            Zoomlevel.Minimum = MainMap.MapProvider.MinZoom;
            Zoomlevel.Maximum = 17;
            Zoomlevel.Value = Convert.ToDecimal(MainMap.Zoom);

            updateCMDParams();

            panelMap.Visible = false;

            // mono
            panelMap.Dock = DockStyle.None;
            panelMap.Dock = DockStyle.Fill;
            panelMap_Resize(null, null);

            //set home
            try
            {
                if (TXT_homelat.Text != "")
                {
                    MainMap.Position = new PointLatLng(double.Parse(TXT_homelat.Text), double.Parse(TXT_homelng.Text));
                    MainMap.Zoom = 16;
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            panelMap.Refresh();

            panelMap.Visible = true;

            writeKML();

            // switch the action and wp table
            if (Settings.Instance["FP_docking"] == "Bottom")
            {
                switchDockingToolStripMenuItem_Click(null, null);
            }

            

            Visible = true;

            timer1.Start();


            //SendMessage(tb_no_of_plans.Handle, EM_SETCUEBANNER, (IntPtr)1, "No. of planes"); // 14july2026_placeholderForTextbox


            // 14july2026_placeholderForTextbox start
            tb_no_of_plans.Text = "No. of plans";
            tb_no_of_plans.ForeColor = Color.White;   // or Gainsboro

            tb_no_of_plans.Enter += (s, ee) =>
            {
                if (tb_no_of_plans.Text == "No. of plans")
                    tb_no_of_plans.Text = "";
            };

            tb_no_of_plans.Leave += (s, ee) =>
            {
                if (string.IsNullOrWhiteSpace(tb_no_of_plans.Text))
                    tb_no_of_plans.Text = "No. of plans";
            };
            ///////////
            tb_distance.Text = "Distance to shift";
            tb_distance.ForeColor = Color.White;   // or Gainsboro

            tb_distance.Enter += (s, ee) =>
            {
                if (tb_distance.Text == "Distance to shift")
                    tb_distance.Text = "";
            };

            tb_distance.Leave += (s, ee) =>
            {
                if (string.IsNullOrWhiteSpace(tb_distance.Text))
                    tb_distance.Text = "Distance to shift";
            };
            /////////////
            tb_angle.Text = "Angle to shift";
            tb_angle.ForeColor = Color.White;   // or Gainsboro

            tb_angle.Enter += (s, ee) =>
            {
                if (tb_angle.Text == "Angle to shift")
                    tb_angle.Text = "";
            };

            tb_angle.Leave += (s, ee) =>
            {
                if (string.IsNullOrWhiteSpace(tb_angle.Text))
                    tb_angle.Text = "Angle to shift";
            };
            // 14july2026_placeholderForTextbox end

        }


        /// <summary>
        /// Format distance according to prefer distance unit
        /// </summary>
        /// <param name="distInKM">distance in kilometers</param>
        /// <param name="toMeterOrFeet">convert distance to meter or feet if true, covert to km or miles if false</param>
        /// <returns>formatted distance with unit</returns>
        private string FormatDistance(double distInKM, bool toMeterOrFeet)
        {
            string sunits = Settings.Instance["distunits"];
            distances units = distances.Meters;

            if (sunits != null)
                try
                {
                    units = (distances) Enum.Parse(typeof(distances), sunits);
                }
                catch (Exception)
                {
                }

            switch (units)
            {
                case distances.Feet:
                    return toMeterOrFeet
                        ? string.Format((distInKM * 3280.8399).ToString("0.00 ft"))
                        : string.Format((distInKM * 0.621371).ToString("0.0000 miles"));
                case distances.Meters:
                default:
                    return toMeterOrFeet
                        ? string.Format((distInKM * 1000).ToString("0.00 m"))
                        : string.Format(distInKM.ToString("0.0000 km"));
            }
        }

        public void fromSHPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fd = new OpenFileDialog())
            {
                fd.Filter = "Shape file|*.shp";
                DialogResult result = fd.ShowDialog();
                string file = fd.FileName;
                ProjectionInfo pStart = new ProjectionInfo();
                ProjectionInfo pESRIEnd = KnownCoordinateSystems.Geographic.World.WGS1984;
                bool reproject = false;
                // Poly Clear
                drawnpolygonsoverlay.Markers.Clear();
                drawnpolygonsoverlay.Polygons.Clear();
                drawnpolygon.Points.Clear();
                if (File.Exists(file))
                {
                    string prjfile = Path.GetDirectoryName(file) + Path.DirectorySeparatorChar +
                                     Path.GetFileNameWithoutExtension(file) + ".prj";
                    if (File.Exists(prjfile))
                    {
                        using (
                            StreamReader re =
                                File.OpenText(Path.GetDirectoryName(file) + Path.DirectorySeparatorChar +
                                              Path.GetFileNameWithoutExtension(file) + ".prj"))
                        {
                            pStart.ParseEsriString(re.ReadLine());
                            reproject = true;
                        }
                    }

                    try
                    {
                        IFeatureSet fs = FeatureSet.Open(file);
                        fs.FillAttributes();
                        int rows = fs.NumRows();
                        DataTable dtOriginal = fs.DataTable;
                        for (int row = 0; row < dtOriginal.Rows.Count; row++)
                        {
                            object[] original = dtOriginal.Rows[row].ItemArray;
                        }

                        string path = Path.GetDirectoryName(file);
                        foreach (var feature in fs.Features)
                        {
                            foreach (var point in feature.Geometry.Coordinates)
                            {
                                if (reproject)
                                {
                                    double[] xyarray = {point.X, point.Y};
                                    double[] zarray = {point.Z};
                                    Reproject.ReprojectPoints(xyarray, zarray, pStart, pESRIEnd, 0, 1);
                                    point.X = xyarray[0];
                                    point.Y = xyarray[1];
                                    try
                                    {
                                        if (zarray[0] != double.NaN)
                                            point.Z = zarray[0];
                                    }
                                    catch { }
                                }

                                drawnpolygon.Points.Add(new PointLatLng(point.Y, point.X));
                                addpolygonmarkergrid(drawnpolygon.Points.Count.ToString(), point.X, point.Y, 0);
                            }

                            // remove loop close
                            if (drawnpolygon.Points.Count > 1 &&
                                drawnpolygon.Points[0] == drawnpolygon.Points[drawnpolygon.Points.Count - 1])
                            {
                                drawnpolygon.Points.RemoveAt(drawnpolygon.Points.Count - 1);
                            }

                            drawnpolygonsoverlay.Polygons.Add(drawnpolygon);
                            MainMap.UpdatePolygonLocalPosition(drawnpolygon);
                            MainMap.Invalidate();
                            MainMap.ZoomAndCenterMarkers(drawnpolygonsoverlay.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        CustomMessageBox.Show(Strings.ERROR + "\n" + ex, Strings.ERROR);
                    }
                }
            }
        }

        public void fromCurrentWaypointsMenuItem_Click(object sender, EventArgs e)
        {
            if (Commands.Rows.Count == 0) return;
            List<PointLatLngAlt> currentWaypoints = new List<PointLatLngAlt>();
            foreach (DataGridViewRow row in Commands.Rows)
            {
                if (row.Cells[Command.Index].Value.ToString() == MAVLink.MAV_CMD.WAYPOINT.ToString())
                {
                    currentWaypoints.Add(new PointLatLngAlt(double.Parse(row.Cells[Lat.Index].Value.ToString()),
                                                            double.Parse(row.Cells[Lon.Index].Value.ToString()),
                                                            double.Parse(row.Cells[Alt.Index].Value.ToString())));
                }
            }
            redrawPolygonSurvey(currentWaypoints);
            if (CustomMessageBox.Show("Clear current waypoints?", "Confirm",
                                       MessageBoxButtons.YesNo) == (int)DialogResult.Yes)
            {
                clearMissionToolStripMenuItem_Click(null, null);  // perhaps not best practice to directly call "click" events
            }
        }
        private void offsetPolygonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (drawnpolygon.Points.Count == 0)
            {
                return;
            }
            string meter = "0";
            double intmeter = 0;
            if (InputBox.Show("Offset in Meters", "Please enter the offset in meters. Enter a negative value to make the polygon smaller", ref meter) == DialogResult.OK)
            {
                if (meter != "0")
                {
                    intmeter = double.Parse(meter);
                }
            }
            List<PointLatLngAlt> list = new List<PointLatLngAlt>();
            drawnpolygon.Points.ForEach(x => { list.Add(x); });

            List<utmpos> ans = new List<utmpos>();

            // utm zone distance calcs will be done in
            int utmzone = list[0].GetUTMZone();

            // utm position list
            List<utmpos> utmpositions = utmpos.ToList(PointLatLngAlt.ToUTM(utmzone, list), utmzone);

            // close the loop if its not already
            if (utmpositions[0] != utmpositions[utmpositions.Count - 1])
                utmpositions.Add(utmpositions[0]); // make a full loop

            ClipperLib.ClipperOffset clipperOffset = new ClipperLib.ClipperOffset();

            clipperOffset.AddPath(utmpositions.Select(a => { return new ClipperLib.IntPoint(a.x * 1000.0, a.y * 1000.0); }).ToList(), ClipperLib.JoinType.jtMiter, ClipperLib.EndType.etClosedPolygon);

            List<utmpos> ans1 = new List<utmpos>();

            ClipperLib.PolyTree tree = new ClipperLib.PolyTree();
            clipperOffset.Execute(ref tree, (Int64)(intmeter * 1000.0));

            if (tree.ChildCount == 0)
                return;

            foreach (var treeChild in tree.Childs)
            {
                ans1 = treeChild.Contour.Select(a => new utmpos(a.X / 1000.0, a.Y / 1000.0, utmzone))
                    .ToList();

                ans.AddRange(ans1);
            }
            redrawPolygonSurvey(ans.Select(plla => { var a = plla.ToLLA(); a.Tag = "S"; return a; }).ToList());
        }

        void DoGeofencePointsUpload(IProgressReporterDialogue PRD)
        {
            // points + return + close
            byte pointcount = (byte) (drawnpolygon.Points.Count + 2);

            byte a = 0;
            // add return loc
            PRD.UpdateProgressAndStatus(0, "Sending return location");
            MainV2.comPort.setFencePoint(a, new PointLatLngAlt(geofenceoverlay.Markers[0].Position), pointcount);
            a++;
            // add points
            foreach (var pll in drawnpolygon.Points)
            {
                PRD.UpdateProgressAndStatus(a / pointcount * 100, "Sending polygon points");
                MainV2.comPort.setFencePoint(a, new PointLatLngAlt(pll), pointcount);
                a++;
            }

            // add polygon close
            PRD.UpdateProgressAndStatus(a / pointcount * 100, "Sending polygon close");
            MainV2.comPort.setFencePoint(a, new PointLatLngAlt(drawnpolygon.Points[0]), pointcount);
        }

        public void GeoFenceuploadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            polygongridmode = false;
            //FENCE_ENABLE ON COPTER
            //FENCE_ACTION ON PLANE
            if (!MainV2.comPort.MAV.param.ContainsKey("FENCE_ENABLE") &&
                !MainV2.comPort.MAV.param.ContainsKey("FENCE_ACTION"))
            {
                CustomMessageBox.Show("Not Supported");
                return;
            }

            if (drawnpolygon == null)
            {
                CustomMessageBox.Show("No polygon to upload");
                return;
            }

            if (geofenceoverlay.Markers.Count == 0)
            {
                CustomMessageBox.Show("No return location set");
                return;
            }

            if (drawnpolygon.Points.Count == 0)
            {
                CustomMessageBox.Show("No polygon drawn");
                return;
            }

            // check if return is inside polygon
            List<PointLatLng> plll = new List<PointLatLng>(drawnpolygon.Points.ToArray());
            // close it
            plll.Add(plll[0]);
            // check it
            if (
                !pnpoly(plll.ToArray(), geofenceoverlay.Markers[0].Position.Lat,
                    geofenceoverlay.Markers[0].Position.Lng))
            {
                CustomMessageBox.Show("Your return location is outside the polygon");
                return;
            }

            int minalt = 0;
            int maxalt = 0;

            if (MainV2.comPort.MAV.param.ContainsKey("FENCE_MINALT"))
            {
                string minalts =
                    (int.Parse(MainV2.comPort.MAV.param["FENCE_MINALT"].ToString()) * CurrentState.multiplieralt)
                    .ToString(
                        "0");
                if (DialogResult.Cancel == InputBox.Show("Min Alt", "Box Minimum Altitude?", ref minalts))
                    return;

                if (!int.TryParse(minalts, out minalt))
                {
                    CustomMessageBox.Show("Bad Min Alt");
                    return;
                }
            }

            if (MainV2.comPort.MAV.param.ContainsKey("FENCE_MAXALT"))
            {
                string maxalts =
                    (int.Parse(MainV2.comPort.MAV.param["FENCE_MAXALT"].ToString()) * CurrentState.multiplieralt)
                    .ToString(
                        "0");
                if (DialogResult.Cancel == InputBox.Show("Max Alt", "Box Maximum Altitude?", ref maxalts))
                    return;

                if (!int.TryParse(maxalts, out maxalt))
                {
                    CustomMessageBox.Show("Bad Max Alt");
                    return;
                }
            }

            try
            {
                if (MainV2.comPort.MAV.param.ContainsKey("FENCE_MINALT"))
                    MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                        "FENCE_MINALT", minalt);
                if (MainV2.comPort.MAV.param.ContainsKey("FENCE_MAXALT"))
                    MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                        "FENCE_MAXALT", maxalt);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                CustomMessageBox.Show("Failed to set min/max fence alt");
                return;
            }

            float oldaction = (float) MainV2.comPort.MAV.param["FENCE_ACTION"];

            try
            {
                MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                    "FENCE_ACTION", 0);
            }
            catch
            {
                CustomMessageBox.Show("Failed to set FENCE_ACTION");
                return;
            }

            // points + return + close
            byte pointcount = (byte) (drawnpolygon.Points.Count + 2);


            try
            {
                MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                    "FENCE_TOTAL", pointcount);
            }
            catch
            {
                CustomMessageBox.Show("Failed to set FENCE_TOTAL");
                return;
            }

            try
            {
                IProgressReporterDialogue frmProgressReporter = new ProgressReporterDialogue
                {
                    StartPosition = FormStartPosition.CenterScreen,
                    Text = "Sending fence points"
                };

                frmProgressReporter.DoWork += DoGeofencePointsUpload;
                frmProgressReporter.UpdateProgressAndStatus(-1, "Sending fence points");
                ThemeManager.ApplyThemeTo(frmProgressReporter);
                frmProgressReporter.RunBackgroundOperationAsync();
                frmProgressReporter.Dispose();

                try
                {
                    MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                        "FENCE_ACTION", oldaction);
                }
                catch
                {
                    CustomMessageBox.Show("Failed to restore FENCE_ACTION");
                    return;
                }

                // clear everything
                drawnpolygonsoverlay.Polygons.Clear();
                drawnpolygonsoverlay.Markers.Clear();
                geofenceoverlay.Polygons.Clear();
                geofencepolygon.Points.Clear();

                // add polygon
                geofencepolygon.Points.AddRange(drawnpolygon.Points.ToArray());

                drawnpolygon.Points.Clear();

                geofenceoverlay.Polygons.Add(geofencepolygon);

                // update flightdata
                FlightData.geofence.Markers.Clear();
                FlightData.geofence.Polygons.Clear();
                FlightData.geofence.Polygons.Add(new GMapPolygon(geofencepolygon.Points, "gf fd")
                {
                    Stroke = geofencepolygon.Stroke,
                    Fill = Brushes.Transparent
                });
                FlightData.geofence.Markers.Add(new GMarkerGoogle(geofenceoverlay.Markers[0].Position,
                    GMarkerGoogleType.red)
                {
                    ToolTipText = geofenceoverlay.Markers[0].ToolTipText,
                    ToolTipMode = geofenceoverlay.Markers[0].ToolTipMode
                });

                MainMap.UpdatePolygonLocalPosition(geofencepolygon);
                MainMap.UpdateMarkerLocalPosition(geofenceoverlay.Markers[0]);

                MainMap.Invalidate();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("Failed to send new fence points " + ex, Strings.ERROR);
            }
        }



        public int NoOfWayPoints => Commands.Rows.Count; // 15july2026_task1

        private List<Locationwp> GetCommandList()
        {
            List<Locationwp> commands = new List<Locationwp>();

            for (int a = 0; a < Commands.Rows.Count - 0; a++)
            {
                var temp = DataViewtoLocationwp(a);

                commands.Add(temp);
            }

            return commands;
        }

        /// <summary>
        /// Get the Google earth ALT for a given coord
        /// </summary>
        /// <param name="lat"></param>
        /// <param name="lng"></param>
        /// <returns>Altitude</returns>
        private double getGEAlt(double lat, double lng)
        {
            double alt = 0;
            //http://maps.google.com/maps/api/elevation/xml

            try
            {
                using (
                    XmlTextReader xmlreader =
                        new XmlTextReader("http://maps.google.com/maps/api/elevation/xml?locations=" +
                                          lat.ToString(new CultureInfo("en-US")) + "," +
                                          lng.ToString(new CultureInfo("en-US")) + "&sensor=true"))
                {
                    while (xmlreader.Read())
                    {
                        xmlreader.MoveToElement();
                        switch (xmlreader.Name)
                        {
                            case "elevation":
                                alt = double.Parse(xmlreader.ReadString(), new CultureInfo("en-US"));
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            return alt * CurrentState.multiplieralt;
        }

        private RectLatLng getPolyMinMax(GMapPolygon poly)
        {
            if (poly.Points.Count == 0)
                return new RectLatLng();

            double minx, miny, maxx, maxy;

            minx = maxx = poly.Points[0].Lng;
            miny = maxy = poly.Points[0].Lat;

            foreach (PointLatLng pnt in poly.Points)
            {
                //Console.WriteLine(pnt.ToString());
                minx = Math.Min(minx, pnt.Lng);
                maxx = Math.Max(maxx, pnt.Lng);

                miny = Math.Min(miny, pnt.Lat);
                maxy = Math.Max(maxy, pnt.Lat);
            }

            return new RectLatLng(maxy, minx, Math.Abs(maxx - minx), Math.Abs(miny - maxy));
        }

        private void getWPs(IProgressReporterDialogue sender)
        {
            var type = (MAVLink.MAV_MISSION_TYPE) Invoke((Func<MAVLink.MAV_MISSION_TYPE>) delegate
            {
                return (MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue;
            });

            if (chk_usemavftp.Checked)
            {
                try
                {
                    var paramfileTask = Task.Run<MemoryStream>(() =>
                    {
                        var ftp = new MAVFtp(MainV2.comPort, MainV2.comPort.MAV.sysid, MainV2.comPort.MAV.compid);
                        ftp.Progress += (status, percent) => { sender.UpdateProgressAndStatus((int)(percent), status); };
                        if (type == MAVLink.MAV_MISSION_TYPE.MISSION)
                            return ftp.GetFile(
                                "@MISSION/mission.dat", null, true, 110);
                        if (type == MAVLink.MAV_MISSION_TYPE.FENCE)
                            return ftp.GetFile(
                                "@MISSION/fence.dat", null, true, 110);
                        if (type == MAVLink.MAV_MISSION_TYPE.RALLY)
                            return ftp.GetFile(
                                "@MISSION/rally.dat", null, true, 110);
                        return null;
                    });
                    var values = missionpck.unpack(paramfileTask.GetAwaiter().GetResult().ToArray());
                    MainV2.comPort.MAVlist[MainV2.comPort.MAV.sysid, MainV2.comPort.MAV.compid].wps.Clear();
                    values.wps.ForEach(wp => MainV2.comPort.MAVlist[MainV2.comPort.MAV.sysid, MainV2.comPort.MAV.compid].wps[wp.seq] = wp);
                    WPtoScreen(values.wps.Select(a => (Locationwp)a).ToList());
                    return;
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                }
            }

            List<Locationwp> cmds = mav_mission.download(MainV2.comPort,
                MainV2.comPort.MAV.sysid,
                MainV2.comPort.MAV.compid,
                type,
                (percent, status) =>
                {
                    if (sender.doWorkArgs.CancelRequested)
                    {
                        sender.doWorkArgs.CancelAcknowledged = true;
                        sender.doWorkArgs.ErrorMessage = "User Canceled";
                        throw new Exception("User Canceled");
                    }

                    sender.UpdateProgressAndStatus(percent, status);
                }).GetAwaiter().GetResult();

            WPtoScreen(cmds);
        }

        public void insertSplineWPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string wpno = (selectedrow + 1).ToString("0");
            if (InputBox.Show("Insert WP", "Insert WP after wp#", ref wpno) == DialogResult.OK)
            {
                try
                {
                    Commands.Rows.Insert(int.Parse(wpno), 1);
                }
                catch
                {
                    CustomMessageBox.Show(Strings.InvalidNumberEntered, Strings.ERROR);
                    return;
                }

                selectedrow = int.Parse(wpno);

                try
                {
                    Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString();
                }
                catch
                {
                    CustomMessageBox.Show("SPLINE_WAYPOINT command not supported.");
                    Commands.Rows.RemoveAt(selectedrow);
                    return;
                }

                ChangeColumnHeader(MAVLink.MAV_CMD.SPLINE_WAYPOINT.ToString());

                updateUndoBuffer(false);
                setfromMap(MouseDownStart.Lat, MouseDownStart.Lng, (int) float.Parse(TXT_DefaultAlt.Text));
            }
        }

        public void insertWpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string wpno = (selectedrow + 1).ToString("0");
            if (InputBox.Show("Insert WP", "Insert WP after wp#", ref wpno) == DialogResult.OK)
            {
                try
                {
                    Commands.Rows.Insert(int.Parse(wpno), 1);
                }
                catch
                {
                    CustomMessageBox.Show("Invalid insert position", Strings.ERROR);
                    return;
                }

                selectedrow = int.Parse(wpno);

                ChangeColumnHeader(MAVLink.MAV_CMD.WAYPOINT.ToString());

                updateUndoBuffer(false);
                setfromMap(MouseDownStart.Lat, MouseDownStart.Lng, (int) float.Parse(TXT_DefaultAlt.Text));
            }
        }

        public void jumpstartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string repeat = "5";
            if (DialogResult.Cancel == InputBox.Show("Jump repeat", "Number of times to Repeat", ref repeat))
                return;

            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.DO_JUMP.ToString();

            Commands.Rows[selectedrow].Cells[Param1.Index].Value = 1;

            Commands.Rows[selectedrow].Cells[Param2.Index].Value = repeat;

            writeKML();
        }

        public void jumpwPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string wp = "1";
            if (DialogResult.Cancel == InputBox.Show("WP No", "Jump to WP no?", ref wp))
                return;
            string repeat = "5";
            if (DialogResult.Cancel == InputBox.Show("Jump repeat", "Number of times to Repeat", ref repeat))
                return;

            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.DO_JUMP.ToString();

            Commands.Rows[selectedrow].Cells[Param1.Index].Value = wp;

            Commands.Rows[selectedrow].Cells[Param2.Index].Value = repeat;

            writeKML();
        }

        public void kMLOverlayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fd = new OpenFileDialog())
            {
                fd.Filter =
                    "All Supported|*.kml;*.kmz;*.dxf;*.gpkg|Google Earth KML|*.kml;*.kmz|AutoCad DXF|*.dxf|GeoPackage|*.gpkg";
                DialogResult result = fd.ShowDialog();
                string file = fd.FileName;
                if (file != "")
                {
                    kmlpolygonsoverlay.Polygons.Clear();
                    kmlpolygonsoverlay.Routes.Clear();
                    kmlpolygonsoverlay.Markers.Clear();

                    FlightData.kmlpolygons.Routes.Clear();
                    FlightData.kmlpolygons.Polygons.Clear();
                    FlightData.kmlpolygons.Markers.Clear();

                    if (file.ToLower().EndsWith("gpkg"))
                    {
#if !LIB
                        using (var ogr = OGR.Open(file))
                        {
                            ogr.NewPoint += pnt =>
                            {
                                var mark = new GMarkerGoogle(new PointLatLngAlt(pnt), GMarkerGoogleType.brown_small);
                                FlightData.kmlpolygons.Markers.Add(mark);
                                kmlpolygonsoverlay.Markers.Add(mark);
                            };
                            ogr.NewLineString += ls =>
                            {
                                var route =
                                    new GMapRoute(ls.Select(a => new PointLatLngAlt(a.y, a.x, a.z).Point()), "")
                                    {
                                        IsHitTestVisible = false,
                                        Stroke = new Pen(Color.Red)
                                    };
                                FlightData.kmlpolygons.Routes.Add(route);
                                kmlpolygonsoverlay.Routes.Add(route);
                            };
                            ogr.NewPolygon += ls =>
                            {
                                var polygon =
                                    new GMapPolygon(ls.Select(a => new PointLatLngAlt(a.y, a.x, a.z).Point()).ToList(),
                                        "")
                                    {
                                        Fill = Brushes.Transparent,
                                        IsHitTestVisible = false,
                                        Stroke = new Pen(Color.Red)
                                    };
                                FlightData.kmlpolygons.Polygons.Add(polygon);
                                kmlpolygonsoverlay.Polygons.Add(polygon);
                            };

                            ogr.Process();
                        }
#endif
                    }
                    else if (file.ToLower().EndsWith("dxf"))
                    {
                        string zone = "-99";
                        InputBox.Show("Zone", "Please enter the UTM zone, or cancel to not change", ref zone);

                        dxf dxf = new dxf();
                        if (zone != "-99")
                            dxf.Tag = zone;

                        dxf.newLine += Dxf_newLine;
                        dxf.newPolyLine += Dxf_newPolyLine;
                        dxf.newLwPolyline += Dxf_newLwPolyline;
                        dxf.newMLine += Dxf_newMLine;
                        dxf.Read(file);
                    }
                    else
                    {
                        try
                        {
                            string kml = "";
                            string tempdir = "";
                            if (file.ToLower().EndsWith("kmz"))
                            {
                                ZipFile input = new ZipFile(file);

                                tempdir = Path.GetTempPath() + Path.DirectorySeparatorChar + Path.GetRandomFileName();
                                input.ExtractAll(tempdir, ExtractExistingFileAction.OverwriteSilently);

                                string[] kmls = Directory.GetFiles(tempdir, "*.kml");

                                if (kmls.Length > 0)
                                {
                                    file = kmls[0];

                                    input.Dispose();
                                }
                                else
                                {
                                    input.Dispose();
                                    return;
                                }
                            }

                            var sr = new StreamReader(File.OpenRead(file));
                            kml = sr.ReadToEnd();
                            sr.Close();

                            kml = kml.Replace("<Snippet/>", "");

                            var parser = new Parser();

                            parser.ParseString(kml, false);

                            Kml rootnode = parser.Root as Kml;

                            processKML(rootnode.Feature, null, tempdir);

                            // cleanup after out
                            if (tempdir != "")
                                Directory.Delete(tempdir, true);

                            if ((int) DialogResult.Yes ==
                                CustomMessageBox.Show(Strings.Do_you_want_to_load_this_into_the_flight_data_screen,
                                    Strings.Load_data,
                                    MessageBoxButtons.YesNo))
                            {
                                foreach (var temp in kmlpolygonsoverlay.Polygons)
                                {
                                    FlightData.kmlpolygons.Polygons.Add(temp);
                                }

                                foreach (var temp in kmlpolygonsoverlay.Routes)
                                {
                                    FlightData.kmlpolygons.Routes.Add(temp);
                                }
                            }

                            if (
                                CustomMessageBox.Show(Strings.Zoom_To, Strings.Zoom_to_the_center_or_the_loaded_file,
                                    MessageBoxButtons.YesNo) ==
                                (int) DialogResult.Yes)
                            {
                                MainMap.SetZoomToFitRect(GetBoundingLayer(kmlpolygonsoverlay));
                            }
                        }
                        catch (Exception ex)
                        {
                            CustomMessageBox.Show(Strings.Bad_KML_File + ex);
                        }
                    }
                }
            }
        }

        public void label4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (MainV2.comPort.MAV.cs.lat != 0)
            {
                TXT_homealt.Text = (MainV2.comPort.MAV.cs.altasl).ToString("0.00");
                TXT_homelat.Text = MainV2.comPort.MAV.cs.lat.ToString();
                TXT_homelng.Text = MainV2.comPort.MAV.cs.lng.ToString();

                writeKML();

                zoomToHomeToolStripMenuItem_Click(null, null);
            }
            else
            {
                CustomMessageBox.Show(
                    "If you're at the field, connect to your APM and wait for GPS lock. Then click 'Home Location' link to set home to your location");
            }
        }

        public void landToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.LAND.ToString();

            //Commands.Rows[selectedrow].Cells[Param1.Index].Value = time;

            ChangeColumnHeader(MAVLink.MAV_CMD.LAND.ToString());

            updateUndoBuffer(false);
            setfromMap(MouseDownEnd.Lat, MouseDownEnd.Lng, 1);

            writeKML();
        }

        public void lnk_kml_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start("http://127.0.0.1:56781/network.kml");
            }
            catch
            {
                CustomMessageBox.Show("Failed to open url http://127.0.0.1:56781/network.kml");
            }
        }

        public void loadAndAppendToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fd = new OpenFileDialog())
            {
                fd.Filter = "Ardupilot Mission|*.waypoints;*.txt";
                fd.DefaultExt = ".waypoints";
                DialogResult result = fd.ShowDialog();
                string file = fd.FileName;
                if (file != "")
                {
                    readQGC110wpfile(file, true);
                }
            }
        }

        public void loadFromFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fd = new OpenFileDialog())
            {
                fd.Filter = "Fence (*.fen)|*.fen";
                fd.ShowDialog();
                if (File.Exists(fd.FileName))
                {
                    StreamReader sr = new StreamReader(fd.OpenFile());

                    drawnpolygonsoverlay.Markers.Clear();
                    drawnpolygonsoverlay.Polygons.Clear();
                    drawnpolygon.Points.Clear();

                    int a = 0;

                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        if (line.StartsWith("#"))
                        {
                        }
                        else
                        {
                            string[] items = line.Split(new[] {' ', '\t'}, StringSplitOptions.RemoveEmptyEntries);

                            if (a == 0)
                            {
                                geofenceoverlay.Markers.Clear();
                                geofenceoverlay.Markers.Add(
                                    new GMarkerGoogle(
                                        new PointLatLng(double.Parse(items[0], CultureInfo.InvariantCulture),
                                            double.Parse(items[1], CultureInfo.InvariantCulture)),
                                        GMarkerGoogleType.red)
                                    {
                                        ToolTipMode = MarkerTooltipMode.OnMouseOver,
                                        ToolTipText = "GeoFence Return"
                                    });
                                MainMap.UpdateMarkerLocalPosition(geofenceoverlay.Markers[0]);
                            }
                            else
                            {
                                drawnpolygon.Points.Add(new PointLatLng(
                                    double.Parse(items[0], CultureInfo.InvariantCulture),
                                    double.Parse(items[1], CultureInfo.InvariantCulture)));
                                addpolygonmarkergrid(drawnpolygon.Points.Count.ToString(),
                                    double.Parse(items[1], CultureInfo.InvariantCulture),
                                    double.Parse(items[0], CultureInfo.InvariantCulture), 0);
                            }

                            a++;
                        }
                    }

                    // remove loop close
                    if (drawnpolygon.Points.Count > 1 &&
                        drawnpolygon.Points[0] == drawnpolygon.Points[drawnpolygon.Points.Count - 1])
                    {
                        drawnpolygon.Points.RemoveAt(drawnpolygon.Points.Count - 1);
                    }

                    drawnpolygonsoverlay.Polygons.Add(drawnpolygon);

                    MainMap.UpdatePolygonLocalPosition(drawnpolygon);

                    MainMap.Invalidate();
                }
            }
        }

        public void loadFromFileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fd = new OpenFileDialog())
            {
                fd.Filter = "Rally (*.ral)|*.ral";
                fd.ShowDialog();
                if (File.Exists(fd.FileName))
                {
                    StreamReader sr = new StreamReader(fd.OpenFile());

                    int a = 0;

                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        if (line.StartsWith("#"))
                        {
                        }
                        else
                        {
                            string[] items = line.Split(new[] {' ', '\t'}, StringSplitOptions.RemoveEmptyEntries);

                            MAVLink.mavlink_rally_point_t rally = new MAVLink.mavlink_rally_point_t();

                            rally.lat = (int) (float.Parse(items[1], CultureInfo.InvariantCulture) * 1e7);
                            rally.lng = (int) (float.Parse(items[2], CultureInfo.InvariantCulture) * 1e7);
                            rally.alt = (short) float.Parse(items[3], CultureInfo.InvariantCulture);
                            rally.break_alt = (short) float.Parse(items[4], CultureInfo.InvariantCulture);
                            rally.land_dir = (ushort) float.Parse(items[5], CultureInfo.InvariantCulture);
                            rally.flags = byte.Parse(items[6], CultureInfo.InvariantCulture);

                            if (a == 0)
                            {
                                rallypointoverlay.Markers.Clear();

                                rallypointoverlay.Markers.Add(
                                    new GMapMarkerRallyPt(new PointLatLngAlt(rally.lat / 1e7, rally.lng / 1e7,
                                        rally.alt), CurrentState.multiplieralt));
                            }
                            else
                            {
                                rallypointoverlay.Markers.Add(
                                    new GMapMarkerRallyPt(new PointLatLngAlt(rally.lat / 1e7, rally.lng / 1e7,
                                        rally.alt), CurrentState.multiplieralt));
                            }

                            a++;
                        }
                    }

                    MainMap.Invalidate();
                }
            }
        }

        public void loadKMLFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fd = new OpenFileDialog())
            {
                fd.Filter = "Google Earth KML |*.kml;*.kmz";
                DialogResult result = fd.ShowDialog();
                string file = fd.FileName;
                if (file != "")
                {
                    try
                    {
                        string kml = "";
                        string tempdir = "";
                        if (file.ToLower().EndsWith("kmz"))
                        {
                            ZipFile input = new ZipFile(file);

                            tempdir = Path.GetTempPath() + Path.DirectorySeparatorChar + Path.GetRandomFileName();
                            input.ExtractAll(tempdir, ExtractExistingFileAction.OverwriteSilently);

                            string[] kmls = Directory.GetFiles(tempdir, "*.kml");

                            if (kmls.Length > 0)
                            {
                                file = kmls[0];

                                input.Dispose();
                            }
                            else
                            {
                                input.Dispose();
                                return;
                            }
                        }

                        var sr = new StreamReader(File.OpenRead(file));
                        kml = sr.ReadToEnd();
                        sr.Close();

                        // cleanup after out
                        if (tempdir != "")
                            Directory.Delete(tempdir, true);

                        kml = kml.Replace("<Snippet/>", "");

                        var parser = new Parser();

                        parser.ElementAdded += processKMLMission;
                        parser.ParseString(kml, false);
                    }
                    catch (Exception ex)
                    {
                        CustomMessageBox.Show(Strings.Bad_KML_File + ex);
                    }
                }
            }
        }

        public void loadPolygonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fd = new OpenFileDialog())
            {
                fd.Filter = "Polygon (*.poly)|*.poly";
                fd.ShowDialog();
                if (File.Exists(fd.FileName))
                {
                    StreamReader sr = new StreamReader(fd.OpenFile());

                    drawnpolygonsoverlay.Markers.Clear();
                    drawnpolygonsoverlay.Polygons.Clear();
                    drawnpolygon.Points.Clear();

                    int a = 0;

                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        if (line.StartsWith("#"))
                        {
                        }
                        else
                        {
                            string[] items = line.Split(new[] {' ', '\t'}, StringSplitOptions.RemoveEmptyEntries);

                            if (items.Length < 2)
                                continue;

                            drawnpolygon.Points.Add(new PointLatLng(
                                double.Parse(items[0], CultureInfo.InvariantCulture),
                                double.Parse(items[1], CultureInfo.InvariantCulture)));
                            addpolygonmarkergrid(drawnpolygon.Points.Count.ToString(),
                                double.Parse(items[1], CultureInfo.InvariantCulture),
                                double.Parse(items[0], CultureInfo.InvariantCulture), 0);

                            a++;
                        }
                    }

                    // remove loop close
                    if (drawnpolygon.Points.Count > 1 &&
                        drawnpolygon.Points[0] == drawnpolygon.Points[drawnpolygon.Points.Count - 1])
                    {
                        drawnpolygon.Points.RemoveAt(drawnpolygon.Points.Count - 1);
                    }

                    drawnpolygonsoverlay.Polygons.Add(drawnpolygon);

                    MainMap.UpdatePolygonLocalPosition(drawnpolygon);

                    MainMap.Invalidate();

                    MainMap.ZoomAndCenterMarkers(drawnpolygonsoverlay.Id);
                }
            }
        }

        private void LoadSHPFile(string file)
        {
            ProjectionInfo pStart = new ProjectionInfo();
            ProjectionInfo pESRIEnd = KnownCoordinateSystems.Geographic.World.WGS1984;
            bool reproject = false;

            if (File.Exists(file))
            {
                string prjfile = Path.GetDirectoryName(file) + Path.DirectorySeparatorChar +
                                 Path.GetFileNameWithoutExtension(file) + ".prj";
                if (File.Exists(prjfile))
                {
                    using (
                        StreamReader re =
                            File.OpenText(Path.GetDirectoryName(file) + Path.DirectorySeparatorChar +
                                          Path.GetFileNameWithoutExtension(file) + ".prj"))
                    {
                        pStart.ParseEsriString(re.ReadLine());

                        reproject = true;
                    }
                }

                IFeatureSet fs = FeatureSet.Open(file);

                fs.FillAttributes();

                int rows = fs.NumRows();

                DataTable dtOriginal = fs.DataTable;
                for (int row = 0; row < dtOriginal.Rows.Count; row++)
                {
                    object[] original = dtOriginal.Rows[row].ItemArray;
                }

                foreach (DataColumn col in dtOriginal.Columns)
                {
                    Console.WriteLine(col.ColumnName + " " + col.DataType);
                }

                quickadd = true;

                bool dosort = false;

                List<PointLatLngAlt> wplist = new List<PointLatLngAlt>();

                for (int row = 0; row < dtOriginal.Rows.Count; row++)
                {
                    double x = fs.Vertex[row * 2];
                    double y = fs.Vertex[row * 2 + 1];

                    double z = -1;
                    float wp = 0;

                    try
                    {
                        if (dtOriginal.Columns.Contains("ELEVATION"))
                            z = (float) Convert.ChangeType(dtOriginal.Rows[row]["ELEVATION"], TypeCode.Single);
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }

                    try
                    {
                        if (z == -1 && dtOriginal.Columns.Contains("alt"))
                            z = (float) Convert.ChangeType(dtOriginal.Rows[row]["alt"], TypeCode.Single);
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }

                    try
                    {
                        if (z == -1)
                            z = fs.Z[row];
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }


                    try
                    {
                        if (dtOriginal.Columns.Contains("wp"))
                        {
                            wp = (float) Convert.ChangeType(dtOriginal.Rows[row]["wp"], TypeCode.Single);
                            dosort = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }

                    if (reproject)
                    {
                        double[] xyarray = {x, y};
                        double[] zarray = {z};

                        Reproject.ReprojectPoints(xyarray, zarray, pStart, pESRIEnd, 0, 1);


                        x = xyarray[0];
                        y = xyarray[1];
                        z = zarray[0];
                    }

                    PointLatLngAlt pnt = new PointLatLngAlt(x, y, z, wp.ToString());

                    wplist.Add(pnt);
                }

                if (dosort)
                    wplist.Sort();

                foreach (var item in wplist)
                {
                    AddCommand(MAVLink.MAV_CMD.WAYPOINT, 0, 0, 0, 0, item.Lat, item.Lng, item.Alt);
                }

                quickadd = false;

                writeKML();

                MainMap.ZoomAndCenterMarkers("WPOverlay");
            }
        }

        public void loadSHPFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fd = new OpenFileDialog())
            {
                fd.Filter = "Shape file|*.shp";
                DialogResult result = fd.ShowDialog();
                string file = fd.FileName;

                try
                {
                    LoadSHPFile(file);
                }
                catch
                {
                    CustomMessageBox.Show("Error opening File", Strings.ERROR);
                    return;
                }
            }
        }

        public void loadWPFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BUT_loadwpfile_Click(null, null);
        }

        public void loitercirclesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string turns = "3";
            if (DialogResult.Cancel == InputBox.Show("Loiter Turns", "Loiter Turns", ref turns))
                return;

            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.LOITER_TURNS.ToString();

            Commands.Rows[selectedrow].Cells[Param1.Index].Value = turns;

            ChangeColumnHeader(MAVLink.MAV_CMD.LOITER_TURNS.ToString());

            updateUndoBuffer(false);
            setfromMap(MouseDownEnd.Lat, MouseDownEnd.Lng, (int) float.Parse(TXT_DefaultAlt.Text));

            writeKML();
        }

        public void loiterForeverToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.LOITER_UNLIM.ToString();

            ChangeColumnHeader(MAVLink.MAV_CMD.LOITER_UNLIM.ToString());

            setfromMap(MouseDownEnd.Lat, MouseDownEnd.Lng, (int) float.Parse(TXT_DefaultAlt.Text));

            writeKML();
        }

        public void loitertimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string time = "5";
            if (DialogResult.Cancel == InputBox.Show("Loiter Time", "Loiter Time", ref time))
                return;

            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.LOITER_TIME.ToString();

            Commands.Rows[selectedrow].Cells[Param1.Index].Value = time;

            ChangeColumnHeader(MAVLink.MAV_CMD.LOITER_TIME.ToString());

            updateUndoBuffer(false);
            setfromMap(MouseDownEnd.Lat, MouseDownEnd.Lng, (int) float.Parse(TXT_DefaultAlt.Text));

            writeKML();
        }

        public void MainMap_Paint(object sender, PaintEventArgs e)
        {
            // draw utm grid
            if (grid)
            {
                if (MainMap.Zoom < 10)
                    return;

                var rect = MainMap.ViewArea;

                var plla1 = new PointLatLngAlt(rect.LocationTopLeft);
                var plla2 = new PointLatLngAlt(rect.LocationRightBottom);

                var center = new PointLatLngAlt(rect.LocationMiddle);

                var zone = center.GetUTMZone();

                var lngstart = center.GetLngStartFromZone();
                var lngend = center.GetLngEndFromZone();

                var utm1 = plla1.ToUTM(zone);
                var utm2 = plla2.ToUTM(zone);

                var deltax = utm1[0] - utm2[0];
                var deltay = utm1[1] - utm2[1];

                //if (deltax)

                var gridsize = 1000.0;


                if (Math.Abs(deltax) / 100000 < 40)
                    gridsize = 100000;

                if (Math.Abs(deltax) / 10000 < 40)
                    gridsize = 10000;

                if (Math.Abs(deltax) / 1000 < 40)
                    gridsize = 1000;

                if (Math.Abs(deltax) / 100 < 40)
                    gridsize = 100;

                if (Math.Abs(deltax) / 10 < 40)
                    gridsize = 10;

                if (Math.Abs(deltax) / 1 < 40)
                    gridsize = 1;

                // round it - x
                utm1[0] = utm1[0] - (utm1[0] % gridsize);
                // y
                utm2[1] = utm2[1] - (utm2[1] % gridsize);

                // x's
                for (double x = utm1[0]; x < utm2[0]; x += gridsize)
                {
                    var p1 = MainMap.FromLatLngToLocal(PointLatLngAlt.FromUTM(zone, x, utm1[1]));
                    var p2 = MainMap.FromLatLngToLocal(PointLatLngAlt.FromUTM(zone, x, utm2[1]));

                    int x1 = (int) p1.X;
                    int y1 = (int) p1.Y;
                    int x2 = (int) p2.X;
                    int y2 = (int) p2.Y;

                    e.Graphics.DrawLine(new Pen(MainMap.SelectionPen.Color, 1), x1, y1, x2, y2);
                }

                // y's
                for (double y = utm2[1]; y < utm1[1]; y += gridsize)
                {
                    var p1 = MainMap.FromLatLngToLocal(PointLatLngAlt.FromUTM(zone, utm1[0], y));
                    var p2 = MainMap.FromLatLngToLocal(PointLatLngAlt.FromUTM(zone, utm2[0], y));

                    int x1 = (int) p1.X;
                    int y1 = (int) p1.Y;
                    int x2 = (int) p2.X;
                    int y2 = (int) p2.Y;

                    e.Graphics.DrawLine(new Pen(MainMap.SelectionPen.Color, 1), x1, y1, x2, y2);
                }

                //zone boundary
                {
                    var p1 = MainMap.FromLatLngToLocal(new PointLatLng(plla1.Lat, lngstart));
                    var p2 = MainMap.FromLatLngToLocal(new PointLatLng(plla2.Lat, lngstart));

                    int x1 = (int) p1.X;
                    int y1 = (int) p1.Y;
                    int x2 = (int) p2.X;
                    int y2 = (int) p2.Y;

                    e.Graphics.DrawLine(new Pen(MainMap.SelectionPen.Color, 2), x1, y1, x2, y2);
                }
                {
                    var p1 = MainMap.FromLatLngToLocal(new PointLatLng(plla1.Lat, lngend));
                    var p2 = MainMap.FromLatLngToLocal(new PointLatLng(plla2.Lat, lngend));

                    int x1 = (int) p1.X;
                    int y1 = (int) p1.Y;
                    int x2 = (int) p2.X;
                    int y2 = (int) p2.Y;

                    e.Graphics.DrawLine(new Pen(MainMap.SelectionPen.Color, 2), x1, y1, x2, y2);
                }
            }

            e.Graphics.ResetTransform();

            polyicon.Location = new Point(10, 100);
            polyicon.Paint(e.Graphics);

            e.Graphics.ResetTransform();

            zoomicon.Location = new Point(10, polyicon.Location.Y + polyicon.Height + 5);
            zoomicon.Paint(e.Graphics);

            e.Graphics.ResetTransform();
        }

        private void MainMap_Resize(object sender, EventArgs e)
        {
            MainMap.Zoom = MainMap.Zoom + 0.01;
        }

        public void modifyAltToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string altdif = "0";
            InputBox.Show("Alt Change",
                "Please enter the alitude change you require.\n(20 = up 20, *2 = up by alt * 2)",
                ref altdif);

            float altchange = 0;
            float multiplyer = 1;

            try
            {
                if (altdif.Contains("*"))
                {
                    multiplyer = float.Parse(altdif.Replace('*', ' '));
                }
                else
                {
                    altchange = float.Parse(altdif);
                }
            }
            catch
            {
                CustomMessageBox.Show(Strings.InvalidNumberEntered, Strings.ERROR);
                return;
            }


            foreach (DataGridViewRow line in Commands.Rows)
            {
                line.Cells[Alt.Index].Value =
                    float.Parse(line.Cells[Alt.Index].Value.ToString()) * multiplyer + altchange;
            }
        }

        private void obj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                fetchpathrip = false;
            }
        }

        public void panelMap_Resize(object sender, EventArgs e)
        {
            // this is a mono fix for the zoom bar
            //Console.WriteLine("panelmap "+panelMap.Size.ToString());
            MainMap.Size = new Size(panelMap.Size.Width - 50, panelMap.Size.Height);
            TRK_zoom.Location = new Point(panelMap.Size.Width - 50, TRK_zoom.Location.Y);
            TRK_zoom.Size = new Size(TRK_zoom.Size.Width, panelMap.Size.Height - TRK_zoom.Location.Y);
            label11.Location = new Point(panelMap.Size.Width - 50, label11.Location.Y);
        }

        public void Planner_Resize(object sender, EventArgs e)
        {
            MainMap.Zoom = TRK_zoom.Value;
            Zoomlevel.Value = Convert.ToDecimal(MainMap.Zoom);
        }

        /// <summary>
        /// from http://www.ecse.rpi.edu/Homepages/wrf/Research/Short_Notes/pnpoly.html
        /// </summary>
        /// <param name="array"> a closed polygon</param>
        /// <param name="testx"></param>
        /// <param name="testy"></param>
        /// <returns> true = outside</returns>
        private bool pnpoly(PointLatLng[] array, double testx, double testy)
        {
            int nvert = array.Length;
            int i, j = 0;
            bool c = false;
            for (i = 0, j = nvert - 1; i < nvert; j = i++)
            {
                if (((array[i].Lng > testy) != (array[j].Lng > testy)) &&
                    (testx <
                     (array[j].Lat - array[i].Lat) * (testy - array[i].Lng) / (array[j].Lng - array[i].Lng) +
                     array[i].Lat))
                    c = !c;
            }

            return c;
        }

        private void POI_POIModified(object sender, EventArgs e)
        {
            POI.UpdateOverlay(poioverlay);
        }

        public void poiaddToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POI.POIAdd(MouseDownStart);
        }

        public void poideleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentPOIMarker == null)
                return;

            POI.POIDelete(CurrentPOIMarker);
        }

        public void poieditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentGMapMarker == null || !(CurrentGMapMarker is GMapMarkerPOI))
                return;

            POI.POIEdit(CurrentPOIMarker);
        }

        /// <summary>
        /// Download/cache map tiles for offline use (same flow as Flight Planner prefetch).
        /// </summary>
        public static void PrefetchMapTiles(GMapControl map, IWin32Window owner)
        {
            if (map == null)
                return;

            RectLatLng area = map.SelectedArea;
            if (area.IsEmpty)
            {
                var res = CustomMessageBox.Show("No ripp area defined, ripp displayed on screen?", "Rip",
                    MessageBoxButtons.YesNo);
                if (res == (int) DialogResult.Yes)
                {
                    area = map.ViewArea;
                }
            }

            if (!area.IsEmpty)
            {
                int maxzoom = map.MaxZoom;
                int minzoom = map.MinZoom;
                TilePrefetcherMenu tilePrefetcherMenu = new TilePrefetcherMenu(map.MinZoom, map.MaxZoom, area, map.MapProvider);

                if (tilePrefetcherMenu.ShowDialog(owner) != DialogResult.OK)
                {
                    tilePrefetcherMenu.Dispose();
                    return;
                }
                minzoom = tilePrefetcherMenu.Minimum;
                maxzoom = tilePrefetcherMenu.Maximum;
                tilePrefetcherMenu.Dispose();

                for (int i = minzoom; i <= maxzoom; i++)
                {
                    try
                    {
                        TilePrefetcher obj = new TilePrefetcher();
                        ThemeManager.ApplyThemeTo(obj);
                        obj.ShowCompleteMessage = false;
                        obj.Start(area, i, map.MapProvider, 0, 0);

                        if (obj.UserAborted)
                        {
                            obj.Dispose();
                            break;
                        }

                        obj.Dispose();
                    }
                    catch
                    {
                    }
                }
            }
            else
            {
                CustomMessageBox.Show("Select map area holding ALT", "GMap.NET", MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
            }
        }

        public void prefetchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrefetchMapTiles(MainMap, this);
        }

        public void prefetchWPPathToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FetchPath();
        }

        private void processKML(Element Element, Document root = null, string tempdir = null)
        {
            if (Element is Document)
            {
                foreach (var feat in ((Document)Element).Features)
                {
                    processKML(feat, (Document)Element, tempdir);
                }

                return;
            }
            else if (Element is Folder)
            {
                foreach (var feat in ((Folder)Element).Features)
                {
                    processKML(feat, root, tempdir);
                }
            }
            else if (Element is Placemark)
            {
                var styleurl = ((Placemark)Element).StyleUrl;

                if (((Placemark)Element).Geometry != null)
                {
                    var Element2 = ((Placemark)Element).Geometry;
                    if (Element2 is Polygon)
                    {
                        GMapPolygon kmlpolygon = new GMapPolygon(new List<PointLatLng>(), "kmlpolygon");

                        var colorwidth = GetKMLLineColor(styleurl?.OriginalString.TrimStart('#'), root);
                        kmlpolygon.Stroke = new Pen(colorwidth.Item1, colorwidth.Item2);
                        kmlpolygon.Fill = Brushes.Transparent;

                        foreach (var loc in ((Polygon)Element2).OuterBoundary.LinearRing.Coordinates)
                        {
                            kmlpolygon.Points.Add(new PointLatLng(loc.Latitude, loc.Longitude));
                        }

                        kmlpolygonsoverlay.Polygons.Add(kmlpolygon);
                    }
                    else if (Element2 is LineString)
                    {
                        GMapRoute kmlroute = new GMapRoute(new List<PointLatLng>(), "kmlroute");

                        var colorwidth = GetKMLLineColor(styleurl?.OriginalString.TrimStart('#'), root);
                        kmlroute.Stroke = new Pen(colorwidth.Item1, colorwidth.Item2);

                        foreach (var loc in ((LineString)Element2).Coordinates)
                        {
                            kmlroute.Points.Add(new PointLatLng(loc.Latitude, loc.Longitude));
                        }

                        kmlpolygonsoverlay.Routes.Add(kmlroute);
                    }
                    else if (Element2 is MultipleGeometry)
                    {
                        foreach (var geometry in ((MultipleGeometry)Element2).Geometry)
                        {
                            processKML(new Placemark() { Geometry = geometry, StyleUrl = ((Placemark)Element).StyleUrl }, root);
                        }
                    }
                    else if (Element2 is SharpKml.Dom.Point)
                    {

                        // its a label
                        var placemark = (Placemark)Element;
                        var text = placemark.Name;
                        var lookat = placemark.CalculateLookAt();

                        kmlpolygonsoverlay.Markers.Add(new GMapMarkerKMLLabel(new PointLatLng(lookat.Latitude.Value, lookat.Longitude.Value), text));

                    }
                }
            }
            else if (Element is GroundOverlay)
            {
                // has groundoverlay
                var go = (GroundOverlay)Element;
                var file = go.Icon?.Href?.ToString();
                var latlonbox = go.GXLatLonQuad;

                // If GXLatLonQuad is not present, try to convert from LatLonBox
                if (latlonbox == null && go.Bounds != null)
                {
                    latlonbox = ConvertLatLonBoxToLatLonQuad(go.Bounds);
                }

                if (file != null && latlonbox != null)
                {
                    try
                    {
                        // Load the source image from file or tempdir
                        string imagePath = file;
                        if (!string.IsNullOrEmpty(tempdir) && !Path.IsPathRooted(file))
                        {
                            imagePath = Path.Combine(tempdir, file);
                        }

                        if (!File.Exists(imagePath))
                        {
                            log.Error($"GroundOverlay image not found: {imagePath}");
                            return;
                        }

                        using (var sourceImg = System.Drawing.Image.FromFile(imagePath))
                        {
                            // Extract corner coordinates
                            List<PointLatLngAlt> corners = new List<PointLatLngAlt>();
                            foreach (var loc in latlonbox.Coordinates)
                            {
                                corners.Add(new PointLatLngAlt(loc.Latitude, loc.Longitude));
                            }

                            if (corners.Count != 4)
                            {
                                log.Error($"GroundOverlay requires exactly 4 corner coordinates, got {corners.Count}");
                                return;
                            }

                            // Calculate bounding rectangle
                            double minLat = corners.Min(c => c.Lat);
                            double maxLat = corners.Max(c => c.Lat);
                            double minLng = corners.Min(c => c.Lng);
                            double maxLng = corners.Max(c => c.Lng);

                            RectLatLng rect = RectLatLng.FromLTRB(minLng, maxLat, maxLng, minLat);

                            // Determine output image dimensions based on aspect ratio
                            int maxDimension = Math.Max(sourceImg.Width, sourceImg.Height); // Max size to prevent memory issues
                            double aspectRatio = rect.WidthLng / rect.HeightLat;
                            int outputWidth, outputHeight;

                            if (aspectRatio > 1)
                            {
                                outputWidth = maxDimension;
                                outputHeight = (int)(maxDimension / aspectRatio);
                            }
                            else
                            {
                                outputHeight = maxDimension;
                                outputWidth = (int)(maxDimension * aspectRatio);
                            }

                            // Create the transformed image
                            Bitmap transformedImg = TransformGroundOverlayImage(sourceImg, corners, rect, outputWidth, outputHeight);

                            // Add marker with transformed image
                            var marker = new GMapMarkerFill(transformedImg, rect, rect.LocationTopLeft);
                            kmlpolygonsoverlay.Markers.Add(marker);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error("Error processing GroundOverlay", ex);
                    }
                }
            }
        }

        /// <summary>
        /// Transform an image with geographic corner coordinates into a properly mapped square image
        /// </summary>
        /// <param name="sourceImage">Source image to transform</param>
        /// <param name="corners">Four corner coordinates in lat/lng (should be in order: SW, SE, NE, NW or similar)</param>
        /// <param name="targetRect">Target geographic rectangle</param>
        /// <param name="outputWidth">Output image width</param>
        /// <param name="outputHeight">Output image height</param>
        /// <returns>Transformed bitmap</returns>
        private Bitmap TransformGroundOverlayImage(System.Drawing.Image sourceImage, List<PointLatLngAlt> corners,
            RectLatLng targetRect, int outputWidth, int outputHeight)
        {
            var sortedCorners = corners;

            Bitmap output = new Bitmap(outputWidth, outputHeight);

            using (Graphics g = Graphics.FromImage(output))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;

                // Map corner coordinates to pixel positions in output image
                PointF[] destPoints = new PointF[4];

                for (int i = 0; i < 4; i++)
                {
                    // Normalize corner position within target rectangle
                    double normX = (sortedCorners[i].Lng - targetRect.Left) / targetRect.WidthLng;
                    double normY = (targetRect.Top - sortedCorners[i].Lat) / targetRect.HeightLat;

                    // Scale to output dimensions
                    destPoints[i] = new PointF(
                        (float)(normX * outputWidth),
                        (float)(normY * outputHeight)
                    );
                }

                // Only use first 3 points for DrawImage parallelogram transformation
                PointF[] parallelogram = new PointF[3]
                {
            destPoints[3],   // Bottom-left
            destPoints[2],  // Top-left
            destPoints[0],  // Top-right

                };

                try
                {
                    // Draw transformed image
                    g.DrawImage(sourceImage, parallelogram);
                }
                catch (Exception ex)
                {
                    log.Error("Error drawing transformed ground overlay", ex);

                    // Fallback: draw without transformation
                    g.DrawImage(sourceImage, 0, 0, outputWidth, outputHeight);
                }
            }

            return output;
        }


        /// <summary>
        /// Converts a LatLonBox (with rotation support) to a LatLonQuad with 4 corner coordinates.
        /// </summary>
        /// <param name="box">The LatLonBox containing North, South, East, West bounds and optional rotation</param>
        /// <returns>A LatLonQuad with 4 corners in counter-clockwise order starting from lower-left, or null if box is invalid</returns>
        private SharpKml.Dom.GX.LatLonQuad ConvertLatLonBoxToLatLonQuad(SharpKml.Dom.LatLonBox box)
        {
            if (box == null || !box.North.HasValue || !box.South.HasValue ||
                !box.East.HasValue || !box.West.HasValue)
            {
                return null;
            }

            double north = box.North.Value;
            double south = box.South.Value;
            double east = box.East.Value;
            double west = box.West.Value;
            double rotation = box.Rotation ?? 0.0; // Rotation in degrees, counter-clockwise

            // Calculate center point
            double centerLat = (north + south) / 2.0;
            double centerLng = (east + west) / 2.0;

            // Define the 4 corners of the unrotated box
            // KML LatLonQuad expects: lower-left, lower-right, upper-right, upper-left (counter-clockwise)
            var corners = new[]
            {
                new { Lat = south, Lng = west },  // Lower-left
                new { Lat = south, Lng = east },  // Lower-right
                new { Lat = north, Lng = east },  // Upper-right
                new { Lat = north, Lng = west }   // Upper-left
            };

            // Create coordinate collection for LatLonQuad
            var coordinates = new SharpKml.Dom.CoordinateCollection();

            // If there's rotation, apply it to each corner
            if (Math.Abs(rotation) > 0.001)
            {
                // Convert rotation to radians (KML rotation is counter-clockwise from north)
                double rotationRad = -rotation * Math.PI / 180.0;
                double cosTheta = Math.Cos(rotationRad);
                double sinTheta = Math.Sin(rotationRad);

                foreach (var corner in corners)
                {
                    // Translate corner to origin (relative to center)
                    double lat = corner.Lat - centerLat;
                    double lng = corner.Lng - centerLng;

                    // Apply rotation matrix
                    // Note: For geographic coordinates, we need to account for latitude scaling
                    double cosLat = Math.Cos(centerLat * Math.PI / 180.0);
                    double lngScaled = lng * cosLat;

                    double rotatedLat = lat * cosTheta - lngScaled * sinTheta;
                    double rotatedLngScaled = lat * sinTheta + lngScaled * cosTheta;
                    double rotatedLng = rotatedLngScaled / cosLat;

                    // Translate back
                    double finalLat = rotatedLat + centerLat;
                    double finalLng = rotatedLng + centerLng;

                    coordinates.Add(new SharpKml.Base.Vector(finalLat, finalLng));
                }
            }
            else
            {
                // No rotation, just use the corners as-is
                foreach (var corner in corners)
                {
                    coordinates.Add(new SharpKml.Base.Vector(corner.Lat, corner.Lng));
                }
            }

            // Create and return the LatLonQuad
            var quad = new SharpKml.Dom.GX.LatLonQuad
            {
                Coordinates = coordinates
            };

            return quad;
        }

        private (Color,int) GetKMLLineColor(string styleurl, Document root)
        {
            if (string.IsNullOrEmpty(styleurl))
                return (Color.White, 2);

            var style2 = root.Styles.Where(a => a.Id == styleurl.TrimStart('#')).First();

            if (style2 is StyleMapCollection)
            {
                var styleurl2 = ((StyleMapCollection)(style2)).First().StyleUrl;

                var style = root.Styles.Where(a => a.Id == styleurl2.OriginalString.TrimStart('#')).First();
                if (style != null)
                {
                    if (((Style)style).Line != null)
                    {
                        int color;
                        if (((Style)style).Line.Color != null)
                        {
                            color = ((Style)style).Line.Color.Value.Abgr;
                            color = (int)((color & 0xFF00FF00) | ((color & 0x00FF0000) >> 16) | ((color & 0x000000FF) << 16));

                        }
                        else color = Color.White.ToArgb();
                        // convert color from ABGR to ARGB

                        if (((Style)style).Line.Width != null)
                        {
                            return (Color.FromArgb(color), (int)((Style)style).Line.Width.Value);
                        }
                        else
                            return (Color.FromArgb(color), 2);
                    }
                }
            }
            return (Color.White, 2);
        }

        private void processKMLMission(object sender, ElementEventArgs e)
        {
            Element element = e.Element;
            try
            {
                //  log.Info(Element.ToString() + " " + Element.Parent);
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            Document doc = element as Document;
            Placemark pm = element as Placemark;
            Folder folder = element as Folder;
            Polygon polygon = element as Polygon;
            LineString ls = element as LineString;

            if (doc != null)
            {
                foreach (var feat in doc.Features)
                {
                    //Console.WriteLine("feat " + feat.GetType());
                    //processKML((Element)feat);
                }
            }
            else if (folder != null)
            {
                foreach (Feature feat in folder.Features)
                {
                    //Console.WriteLine("feat "+feat.GetType());
                    //processKML(feat);
                }
            }
            else if (pm != null)
            {
                if (pm.Geometry is SharpKml.Dom.Point)
                {
                    var point = ((SharpKml.Dom.Point) pm.Geometry).Coordinate;
                    POI.POIAdd(new PointLatLngAlt(point.Latitude, point.Longitude), pm.Name);
                }
            }
            else if (polygon != null)
            {
            }
            else if (ls != null)
            {
                foreach (var loc in ls.Coordinates)
                {
                    selectedrow = Commands.Rows.Add();
                    setfromMap(loc.Latitude, loc.Longitude, (int) loc.Altitude);
                }
            }
        }

        /// <summary>
        /// Processes a loaded EEPROM to the map and datagrid
        /// </summary>
        //private void processToScreen(List<Locationwp> cmds, bool append = false) // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem
        private void processToScreen(List<Locationwp> cmds,bool append = false,bool checkHome = true) // 18nov2026_PlannerMapHomeProblem
        {
            //MessageBox.Show($"processToScreen called. append={append}, cmds.Count={cmds.Count}");
            quickadd = true;


            // mono fix
            Commands.CurrentCell = null;

            while (Commands.Rows.Count > 0 && !append) Commands.Rows.Clear();

            if (cmds.Count == 0)
            {
                quickadd = false;
                return;
            }

            Commands.SuspendLayout();
            Commands.Enabled = false;

            int i = Commands.Rows.Count - 1;
            int cmdidx = -1;
            foreach (Locationwp temp in cmds)
            {
                i++;
                cmdidx++;
                //Console.WriteLine("FP processToScreen " + i);
                if (temp.id == 0 && i != 0) // 0 and not home
                    break;
                if (temp.id == 255 && i != 0) // bad record - never loaded any WP's - but have started the board up.
                    break;
                if (cmdidx == 0 && append)
                {
                    // we dont want to add home again.
                    i--;
                    continue;
                }

                if (i + 1 >= Commands.Rows.Count)
                {
                    selectedrow = Commands.Rows.Add();
                }

                //if (i == 0 && temp.alt == 0) // skip 0 home
                //  continue;
                DataGridViewTextBoxCell cell;
                DataGridViewComboBoxCell cellcmd;
                cellcmd = Commands.Rows[i].Cells[Command.Index] as DataGridViewComboBoxCell;
                cellcmd.Value = "UNKNOWN";
                cellcmd.Tag = temp.id;

                foreach (object value in Enum.GetValues(typeof(MAVLink.MAV_CMD)))
                {
                    if ((ushort) value == temp.id)
                    {
                        if (Program.MONO || cellcmd.Items.Contains(value.ToString()))
                            cellcmd.Value = value.ToString();
                        break;
                    }
                }
                //Check for userdefined commands
                try
                {
                    var id = getCmd(temp.id);
                    if (id?.Length > 0) cellcmd.Value = id;
                }
                catch { }


                // from ap_common.h
                if (temp.id == (ushort) MAVLink.MAV_CMD.WAYPOINT ||
                    temp.id == (ushort) MAVLink.MAV_CMD.SPLINE_WAYPOINT ||
                    temp.id == (ushort) MAVLink.MAV_CMD.TAKEOFF || temp.id == (ushort) MAVLink.MAV_CMD.DO_SET_HOME)
                {

                    try
                    {
                        // cm/s - ac
                        Spline2._wp_accel_cms = MainV2.comPort.MAV.param.ContainsKey("WPNAV_ACCEL") ? MainV2.comPort.MAV.param["WPNAV_ACCEL"].float_value : 100;
                        Spline2._wp_speed_cms = MainV2.comPort.MAV.param.ContainsKey("WPNAV_SPEED") ? MainV2.comPort.MAV.param["WPNAV_SPEED"].float_value : 600;

                        // ar 
                        //WP_ACCEL - m/s
                        //WP_SPEED - m/s
                    }
                    catch
                    {

                    }
                    // not home
                    if (i != 0)
                    {
                        CMB_altmode.SelectedValue = (int) temp.frame;
                    }
                }

                DataGridViewComboBoxCell cellframe = Commands.Rows[i].Cells[Frame.Index] as DataGridViewComboBoxCell;
                var multipliers = new double[7] {1, 1, 1, 1, 1, 1, 1 };

                if (cmdParamMultipliers.ContainsKey(cellcmd.Value.ToString()))
                {
                    multipliers = cmdParamMultipliers[cellcmd.Value.ToString()];
                }

                cellframe.Value = (int)temp.frame;
                cell = Commands.Rows[i].Cells[Alt.Index] as DataGridViewTextBoxCell;
                cell.Value = temp.alt * multipliers[6];
                cell = Commands.Rows[i].Cells[Lat.Index] as DataGridViewTextBoxCell;
                cell.Value = temp.lat * multipliers[4];
                cell = Commands.Rows[i].Cells[Lon.Index] as DataGridViewTextBoxCell;
                cell.Value = temp.lng * multipliers[5];

                cell = Commands.Rows[i].Cells[Param1.Index] as DataGridViewTextBoxCell;
                cell.Value = temp.p1 * multipliers[0];
                cell = Commands.Rows[i].Cells[Param2.Index] as DataGridViewTextBoxCell;
                cell.Value = temp.p2 * multipliers[1];
                cell = Commands.Rows[i].Cells[Param3.Index] as DataGridViewTextBoxCell;
                cell.Value = temp.p3 * multipliers[2];
                cell = Commands.Rows[i].Cells[Param4.Index] as DataGridViewTextBoxCell;
                cell.Value = temp.p4 * multipliers[3];

                // convert to utm/other
                convertFromGeographic(temp.lat, temp.lng);
            }

            Commands.Enabled = true;
            Commands.ResumeLayout();

            setWPParams();

            var type = (MAVLink.MAV_MISSION_TYPE) Invoke((Func<MAVLink.MAV_MISSION_TYPE>) delegate
            {
                return (MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue;
            });

            //if (!append && type == MAVLink.MAV_MISSION_TYPE.MISSION) // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem 
            if (checkHome && !append && type == MAVLink.MAV_MISSION_TYPE.MISSION) // 18nov2026_PlannerMapHomeProblem 
            {
                try
                {
                    DataGridViewTextBoxCell cellhome;
                    cellhome = Commands.Rows[0].Cells[Lat.Index] as DataGridViewTextBoxCell;
                    if (cellhome.Value != null)
                    {
                        if (cellhome.Value.ToString() != TXT_homelat.Text && cellhome.Value.ToString() != "0")
                        {        

                            var dr = CustomMessageBox.Show("Reset Home to loaded coords", "Reset Home Coords",
                                MessageBoxButtons.YesNo);

                            if (dr == (int) DialogResult.Yes)
                            {
                                TXT_homelat.Text = (double.Parse(cellhome.Value.ToString())).ToString();
                                cellhome = Commands.Rows[0].Cells[Lon.Index] as DataGridViewTextBoxCell;
                                TXT_homelng.Text = (double.Parse(cellhome.Value.ToString())).ToString();
                                cellhome = Commands.Rows[0].Cells[Alt.Index] as DataGridViewTextBoxCell;
                                TXT_homealt.Text = double.Parse(cellhome.Value.ToString()).ToString("0.00");
                                
                                //// Remove the downloaded home entry for both Yes and No.
                                //Commands.Rows.Remove(Commands.Rows[0]); // 18nov2026_PlannerMapHomeProblem
                            }
                        }
                    }

                    // The first row in a non-appended mission is the plan's home
                    // record. It is metadata for the plan, not a waypoint. Keep
                    // the existing home when the user selected No, but never leave
                    // the imported home row in the waypoint list.
                    if (Commands.Rows.Count > 0)
                        Commands.Rows.Remove(Commands.Rows[0]);
                }
                catch (Exception ex)
                {
                    log.Error(ex.ToString());
                } // if there is no valid home

                // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem START
                //if (Commands.RowCount > 0) 
                //{
                //    Commands.Rows.Remove(Commands.Rows[0]); // remove home row
                //}  
                // COMMENTED UNDER 18nov2026_PlannerMapHomeProblem 
            }

            quickadd = false;

            writeKML();

            MainMap_OnMapZoomChanged();
        }

        private void readCMDXML()
        {
            cmdParamNames.Clear();
            cmdParamMultipliers.Clear();

            // do lang stuff here

            string file = Settings.GetRunningDirectory() + "mavcmd.xml";
            Stream st;

            if (!File.Exists(file))
            {
                st = new MemoryStream(Properties.Resources.mavcmd.Select(a => (byte) a).ToArray());
            }
            else
            {
                st = File.OpenRead(file);
            }

            log.Info("Reading MAV_CMD for " + MainV2.comPort.MAV.cs.firmware);

            using (XmlReader reader = XmlReader.Create(st))
            {
                reader.Read();
                reader.ReadStartElement("CMD");
                if (MainV2.comPort.MAV.cs.firmware == Firmwares.ArduPlane ||
                    MainV2.comPort.MAV.cs.firmware == Firmwares.Ateryx)
                {
                    reader.ReadToFollowing("APM");
                }
                else if (MainV2.comPort.MAV.cs.firmware == Firmwares.ArduRover)
                {
                    reader.ReadToFollowing("APRover");
                }
                else
                {
                    reader.ReadToFollowing("AC2");
                }

                XmlReader inner = reader.ReadSubtree();

                inner.Read();

                inner.MoveToElement();

                inner.Read();

                while (inner.Read())
                {
                    inner.MoveToElement();
                    if (inner.IsStartElement())
                    {
                        string cmdname = inner.Name;
                        string[] cmdarray = new string[7];
                        double[] cmdmultarray = new double[7] {1, 1, 1, 1, 1, 1, 1};
                        int b = 0;

                        XmlReader inner2 = inner.ReadSubtree();

                        inner2.Read();

                        while (inner2.Read())
                        {
                            inner2.MoveToElement();
                            if (inner2.IsStartElement())
                            {
                                var unitType = inner2.GetAttribute("unitType");
                                cmdarray[b] = inner2.ReadString();
                                if (unitType != null)
                                {
                                    switch (unitType)
                                    {
                                    case "alt":
                                        cmdmultarray[b] = CurrentState.multiplieralt;
                                        cmdarray[b] += $" ({CurrentState.AltUnit})";
                                        break;
                                    case "speed":
                                        cmdmultarray[b] = CurrentState.multiplierspeed;
                                        cmdarray[b] += $" ({CurrentState.SpeedUnit})";
                                        break;
                                    case "dist":
                                        cmdmultarray[b] = CurrentState.multiplierdist;
                                        cmdarray[b] += $" ({CurrentState.DistanceUnit})";
                                        break;
                                    }
                                }
                                // Handle a legacy mavcmd.xml from before the unitType attribute was added
                                if (cmdarray[b] == "Alt" && inner2.Name == "Z")
                                {
                                    cmdmultarray[b] = CurrentState.multiplieralt;
                                    cmdarray[b] += $" ({CurrentState.AltUnit})";
                                }
                                b++;
                            }
                        }

                        cmdParamNames[cmdname] = cmdarray;
                        cmdParamMultipliers[cmdname] = cmdmultarray;
                    }
                }
            }
            //Load additional commands from config.xml and merge it with cmd
            try
            {
                if (Settings.Instance["PlannerExtraCommand"] != null)
                {
                    Dictionary<string, string[]> configCommands = new Dictionary<string, string[]>();
                    configCommands = JsonConvert.DeserializeObject<Dictionary<string, string[]>>(Settings.Instance["PlannerExtraCommand"]);
                    cmdParamNames = cmdParamNames.Concat(configCommands.Where(kvp => !cmdParamNames.ContainsKey(kvp.Key))).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                }
            }
            catch
            {
            }
        }

        //Get back MAvlink command ID based on the command name. Use this instead of Enum.Parse of MAV_CMD, because this inclues ID's of non Mavlink dictionary commands
        public ushort getCmdID(string cmdName)
        {
            if (Enum.IsDefined(typeof(MAVLink.MAV_CMD),cmdName))
            {
                return (ushort) Enum.Parse(typeof(MAVLink.MAV_CMD), cmdName, false);
            }

            Dictionary<string, ushort> configCommands = new Dictionary<string, ushort>();
            configCommands = JsonConvert.DeserializeObject<Dictionary<string, ushort>>(Settings.Instance["PlannerExtraCommandIDs"] ?? "{}");

            return configCommands[cmdName];

        }
        //Get back Mavlink command name based on commandID, includes commands not in MAV_CMD, but defined by user
        //It returns null if command name is not included in the list.
        public string getCmd(ushort cmdID)
        {
            //IS it defined in the MAV_CMD enum ?
            if (Enum.IsDefined(typeof(MAVLink.MAV_CMD), cmdID))
            {
                string cmdName = ((MAVLink.MAV_CMD)cmdID).ToString();
                // if it defined, was it inclued in the display list ?
                if (cmdParamNames.ContainsKey(cmdName))
                {
                    return ((MAVLink.MAV_CMD)cmdID).ToString();
                }
                else
                {
                    //null will falls back to UNKNOWN
                    return null;
                }
            }

            //It is not defined in MAV_CMD

            Dictionary<string, ushort> configCommands = new Dictionary<string, ushort>();
            configCommands = JsonConvert.DeserializeObject<Dictionary<string, ushort>>(Settings.Instance["PlannerExtraCommandIDs"] ?? "{}");
            //It will return NULL to fall back to UNKNOWN if ID not defined
            return configCommands.FirstOrDefault(x => x.Value == cmdID).Key;

        }


        public void reverseWPsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewRowCollection rows = Commands.Rows;
            //Commands.Rows.Clear();

            int count = rows.Count;

            quickadd = true;

            for (int a = count; a > 0; a--)
            {
                DataGridViewRow row = Commands.Rows[a - 1];
                Commands.Rows.Remove(row);
                Commands.Rows.Add(row);
            }

            quickadd = false;

            writeKML();
        }

        public void rotateMapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string heading = "0";
            if (DialogResult.Cancel == InputBox.Show("Rotate map to heading", "Enter new UP heading", ref heading))
                return;
            float ans = 0;
            if (float.TryParse(heading, out ans))
            {
                MainMap.Bearing = ans;
            }
        }

        public void rTLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.RETURN_TO_LAUNCH.ToString();

            //Commands.Rows[selectedrow].Cells[Param1.Index].Value = time;

            ChangeColumnHeader(MAVLink.MAV_CMD.RETURN_TO_LAUNCH.ToString());

            writeKML();
        }

        private void SaveFile_Click(object sender, EventArgs e)
        {
            savewaypoints();
            writeKML();
        }

        public void savePolygonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (drawnpolygon.Points.Count == 0)
            {
                return;
            }


            using (SaveFileDialog sf = new SaveFileDialog())
            {
                sf.Filter = "Polygon (*.poly)|*.poly";
                var result = sf.ShowDialog();
                if (sf.FileName != "" && result == DialogResult.OK)
                {
                    try
                    {
                        StreamWriter sw = new StreamWriter(sf.OpenFile());

                        sw.WriteLine("#saved by Mission Planner " + Application.ProductVersion);

                        if (drawnpolygon.Points.Count > 0)
                        {
                            foreach (var pll in drawnpolygon.Points)
                            {
                                sw.WriteLine(pll.Lat.ToString(CultureInfo.InvariantCulture) + " " +
                                             pll.Lng.ToString(CultureInfo.InvariantCulture));
                            }

                            PointLatLng pll2 = drawnpolygon.Points[0];

                            sw.WriteLine(pll2.Lat.ToString(CultureInfo.InvariantCulture) + " " +
                                         pll2.Lng.ToString(CultureInfo.InvariantCulture));
                        }

                        sw.Close();
                    }
                    catch
                    {
                        CustomMessageBox.Show("Failed to write fence file");
                    }
                }
            }
        }

        public void saveRallyPointsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            byte count = 0;

            MainV2.comPort.setParam((byte) MainV2.comPort.sysidcurrent, (byte) MainV2.comPort.compidcurrent,
                "RALLY_TOTAL", rallypointoverlay.Markers.Count);

            foreach (GMapMarkerRallyPt pnt in rallypointoverlay.Markers)
            {
                try
                {
                    MainV2.comPort.setRallyPoint(count, new PointLatLngAlt(pnt.Position) {Alt = pnt.Alt}, 0, 0, 0,
                        (byte) (float) MainV2.comPort.MAV.param["RALLY_TOTAL"]);
                    count++;
                }
                catch
                {
                    CustomMessageBox.Show("Failed to save rally point", Strings.ERROR);
                    return;
                }
            }
        }

        public void saveToFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (geofenceoverlay.Markers.Count == 0)
            {
                CustomMessageBox.Show("Please set a return location");
                return;
            }


            using (SaveFileDialog sf = new SaveFileDialog())
            {
                sf.Filter = "Fence (*.fen)|*.fen";
                var result = sf.ShowDialog();
                if (sf.FileName != "" && result == DialogResult.OK)
                {
                    try
                    {
                        StreamWriter sw = new StreamWriter(sf.OpenFile());

                        sw.WriteLine("#saved by APM Planner " + Application.ProductVersion);

                        sw.WriteLine(geofenceoverlay.Markers[0].Position.Lat.ToString(CultureInfo.InvariantCulture) +
                                     " " +
                                     geofenceoverlay.Markers[0].Position.Lng.ToString(CultureInfo.InvariantCulture));
                        if (drawnpolygon.Points.Count > 0)
                        {
                            foreach (var pll in drawnpolygon.Points)
                            {
                                sw.WriteLine(pll.Lat.ToString(CultureInfo.InvariantCulture) + " " +
                                             pll.Lng.ToString(CultureInfo.InvariantCulture));
                            }

                            PointLatLng pll2 = drawnpolygon.Points[0];

                            sw.WriteLine(pll2.Lat.ToString(CultureInfo.InvariantCulture) + " " +
                                         pll2.Lng.ToString(CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            foreach (var pll in geofencepolygon.Points)
                            {
                                sw.WriteLine(pll.Lat.ToString(CultureInfo.InvariantCulture) + " " +
                                             pll.Lng.ToString(CultureInfo.InvariantCulture));
                            }

                            PointLatLng pll2 = geofencepolygon.Points[0];

                            sw.WriteLine(pll2.Lat.ToString(CultureInfo.InvariantCulture) + " " +
                                         pll2.Lng.ToString(CultureInfo.InvariantCulture));
                        }

                        sw.Close();
                    }
                    catch
                    {
                        CustomMessageBox.Show("Failed to write fence file");
                    }
                }
            }
        }

        public void saveToFileToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (rallypointoverlay.Markers.Count == 0)
            {
                CustomMessageBox.Show("Please set some rally points");
                return;
            }
            /*
Column 1: Field type (RALLY is the only one at the moment -- may have RALLY_LAND in the future)
 Column 2,3: Lat, lon
 Column 4: Loiter altitude
 Column 5: Break altitude (when landing from rally is implemented, this is the altitude to break out of loiter from)
 Column 6: Landing heading (also for future when landing from rally is implemented)
 Column 7: Flags (just 0 for now, also future use).
             */

            using (SaveFileDialog sf = new SaveFileDialog())
            {
                sf.Filter = "Rally (*.ral)|*.ral";
                var result = sf.ShowDialog();
                if (sf.FileName != "" && result == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sf.OpenFile()))
                        {
                            sw.WriteLine("#saved by Mission Planner " + Application.ProductVersion);


                            foreach (GMapMarkerRallyPt mark in rallypointoverlay.Markers)
                            {
                                sw.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}", "RALLY",
                                    mark.Position.Lat.ToString(CultureInfo.InvariantCulture),
                                    mark.Position.Lng.ToString(CultureInfo.InvariantCulture),
                                    mark.Alt.ToString(CultureInfo.InvariantCulture), 0, 0, 0);
                            }
                        }
                    }
                    catch
                    {
                        CustomMessageBox.Show("Failed to write rally file");
                    }
                }
            }
        }

        /// <summary>
        /// Saves a waypoint writer file
        /// </summary>
        private void savewaypoints()
        {
            using (SaveFileDialog fd = new SaveFileDialog())
            {
                fd.Filter = "Mission|*.waypoints;*.txt|Mission JSON|*.mission";
                fd.DefaultExt = ".waypoints";
                fd.InitialDirectory = Settings.Instance["WPFileDirectory"] ?? "";
                fd.FileName = wpfilename;
                DialogResult result = fd.ShowDialog();
                string file = fd.FileName;
                if (file != "" && result == DialogResult.OK)
                {
                    Settings.Instance["WPFileDirectory"] = Path.GetDirectoryName(file);
                    try
                    {
                        if (file.EndsWith(".mission"))
                        {
                            var list = GetCommandList();
                            Locationwp home = new Locationwp();
                            try
                            {
                                home.id = (ushort) MAVLink.MAV_CMD.WAYPOINT;
                                home.lat = (double.Parse(TXT_homelat.Text));
                                home.lng = (double.Parse(TXT_homelng.Text));
                                home.alt = (float.Parse(TXT_homealt.Text) /
                                            CurrentState.multiplieralt); // use saved home
                            }
                            catch
                            {
                            }

                            list.Insert(0, home);

                            var format =
                                MissionFile.ConvertFromLocationwps(list, (byte) (altmode) CMB_altmode.SelectedValue);

                            MissionFile.WriteFile(file, format);
                            return;
                        }

                        StreamWriter sw = new StreamWriter(file);
                        sw.WriteLine("QGC WPL 110");
                        try
                        {
                            sw.WriteLine("0\t1\t0\t16\t0\t0\t0\t0\t" +
                                         double.Parse(TXT_homelat.Text).ToString("0.0000000", new CultureInfo("en-US")) +
                                         "\t" +
                                         double.Parse(TXT_homelng.Text).ToString("0.0000000", new CultureInfo("en-US")) +
                                         "\t" +
                                         (double.Parse(TXT_homealt.Text) / CurrentState.multiplieralt).ToString("0.000000", new CultureInfo("en-US")) +
                                         "\t1");
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                            sw.WriteLine("0\t1\t0\t0\t0\t0\t0\t0\t0\t0\t0\t1");
                        }

                        for (int a = 0; a < Commands.Rows.Count - 0; a++)
                        {
                            ushort mode = 0;

                            if (Commands.Rows[a].Cells[0].Value.ToString() == "UNKNOWN")
                            {
                                mode = (ushort) Commands.Rows[a].Cells[Command.Index].Tag;
                            }
                            else
                            {
                                mode = getCmdID(Commands.Rows[a].Cells[Command.Index].Value.ToString());
                            }

                            sw.Write((a + 1)); // seq
                            sw.Write("\t" + 0); // current
                            sw.Write("\t" + ((int) Commands.Rows[a].Cells[Frame.Index].Value).ToString()); //frame
                            sw.Write("\t" + mode);
                            sw.Write("\t" +
                                     double.Parse(Commands.Rows[a].Cells[Param1.Index].Value.ToString())
                                         .ToString("0.00000000", new CultureInfo("en-US")));
                            sw.Write("\t" +
                                     double.Parse(Commands.Rows[a].Cells[Param2.Index].Value.ToString())
                                         .ToString("0.00000000", new CultureInfo("en-US")));
                            sw.Write("\t" +
                                     double.Parse(Commands.Rows[a].Cells[Param3.Index].Value.ToString())
                                         .ToString("0.00000000", new CultureInfo("en-US")));
                            sw.Write("\t" +
                                     double.Parse(Commands.Rows[a].Cells[Param4.Index].Value.ToString())
                                         .ToString("0.00000000", new CultureInfo("en-US")));
                            sw.Write("\t" +
                                     double.Parse(Commands.Rows[a].Cells[Lat.Index].Value.ToString())
                                         .ToString("0.00000000", new CultureInfo("en-US")));
                            sw.Write("\t" +
                                     double.Parse(Commands.Rows[a].Cells[Lon.Index].Value.ToString())
                                         .ToString("0.00000000", new CultureInfo("en-US")));
                            sw.Write("\t" +
                                     (double.Parse(Commands.Rows[a].Cells[Alt.Index].Value.ToString()) /
                                      CurrentState.multiplieralt).ToString("0.000000", new CultureInfo("en-US")));
                            sw.Write("\t" + 1);
                            sw.WriteLine("");
                        }

                        sw.Close();

                        lbl_wpfile.Text = "Saved " + Path.GetFileName(file);
                    }
                    catch (Exception)
                    {
                        CustomMessageBox.Show(Strings.ERROR);
                    }
                }
            }
        }

        public void saveWPFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile_Click(null, null);
        }

        private void saveWPs(IProgressReporterDialogue sender)
        {
            try
            {
                MAVLinkInterface port = MainV2.comPort;

                if (!port.BaseStream.IsOpen)
                {
                    throw new Exception("Please connect first!");
                }

                // define the home point
                Locationwp home = new Locationwp();
                try
                {
                    home.frame = (byte) MAVLink.MAV_FRAME.GLOBAL;
                    home.id = (ushort) MAVLink.MAV_CMD.WAYPOINT;
                    home.lat = (double.Parse(TXT_homelat.Text));
                    home.lng = (double.Parse(TXT_homelng.Text));
                    home.alt = (float.Parse(TXT_homealt.Text) / CurrentState.multiplieralt); // use saved home
                }
                catch
                {
                    throw new Exception("Your home location is invalid");
                }

                // log
                log.Info("wps values " + MainV2.comPort.MAV.wps.Values.Count);
                log.Info("cmd rows " + (Commands.Rows.Count + 1)); // + home

                var type = (MAVLink.MAV_MISSION_TYPE) Invoke((Func<MAVLink.MAV_MISSION_TYPE>) delegate
                {
                    return (MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue;
                });

                // get the command list from the datagrid
                var commandlist = GetCommandList();

                if (type == MAVLink.MAV_MISSION_TYPE.MISSION &&
                    MainV2.comPort.MAV.apname == MAVLink.MAV_AUTOPILOT.ARDUPILOTMEGA)
                    commandlist.Insert(0, home);

                // fence does not use alt, and needs to be global
                if (type == MAVLink.MAV_MISSION_TYPE.FENCE)
                {
                    commandlist = commandlist.Select((fp) =>
                    {
                        fp.frame = (byte) MAVLink.MAV_FRAME.GLOBAL;
                        return fp;
                    }).ToList();
                }

                if (chk_usemavftp.Checked)
                {
                    try
                    {
                        var values = missionpck.pack(commandlist.Select(a => (MAVLink.mavlink_mission_item_int_t)a).ToList(), type, 0);
                        var ftp = new MAVFtp(MainV2.comPort, MainV2.comPort.MAV.sysid, MainV2.comPort.MAV.compid);
                        ftp.Progress += (status, percent) => { sender.UpdateProgressAndStatus((int)(percent), status); };
                        if (type == MAVLink.MAV_MISSION_TYPE.MISSION)
                            ftp.UploadFile("@MISSION/mission.dat", new MemoryStream(values), null);
                        if (type == MAVLink.MAV_MISSION_TYPE.FENCE)
                            ftp.UploadFile("@MISSION/fence.dat", new MemoryStream(values), null);
                        if (type == MAVLink.MAV_MISSION_TYPE.RALLY)
                            ftp.UploadFile("@MISSION/rally.dat", new MemoryStream(values), null);
                        return;
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }

                Task.Run(async () =>
                {
                    await mav_mission.upload(MainV2.comPort, MainV2.comPort.MAV.sysid, MainV2.comPort.MAV.compid, type,
                        commandlist,
                        (percent, status) =>
                        {
                            if (sender.doWorkArgs.CancelRequested)
                            {
                                sender.doWorkArgs.CancelAcknowledged = true;
                                sender.doWorkArgs.ErrorMessage = "User Canceled";
                                throw new Exception("User Canceled");
                            }

                            sender.UpdateProgressAndStatus((int) (percent * 0.95), status);
                        }).ConfigureAwait(false);

                    try
                    {
                        await MainV2.comPort.getHomePositionAsync((byte) MainV2.comPort.sysidcurrent,
                            (byte) MainV2.comPort.compidcurrent).ConfigureAwait(false);
                    }
                    catch (Exception ex2)
                    {
                        log.Error(ex2);
                        try
                        {
                            MainV2.comPort.getWP((byte) MainV2.comPort.sysidcurrent,
                                (byte) MainV2.comPort.compidcurrent, 0);
                        }
                        catch (Exception ex3)
                        {
                            log.Error(ex3);
                        }
                    }
                }).GetAwaiter().GetResult();

                ((ProgressReporterDialogue) sender).UpdateProgressAndStatus(95, "Setting params");

                // m
                port.setParam("WP_RADIUS", float.Parse(TXT_WPRad.Text) / CurrentState.multiplierdist);

                // cm's
                port.setParam("WPNAV_RADIUS", float.Parse(TXT_WPRad.Text) / CurrentState.multiplierdist * 100.0);

                try
                {
                    port.setParam(new[] {"LOITER_RAD", "WP_LOITER_RAD"},
                        float.Parse(TXT_loiterrad.Text) / CurrentState.multiplierdist);
                }
                catch
                {
                }

                commandlist?.ForEach(pnt =>
                {
                    try
                    {
                        if (pnt.lat != 0 && pnt.lng != 0)
                            port.Terrain.checkTerrain(pnt.lat, pnt.lng);
                    }
                    catch
                    {
                    }
                });

                ((ProgressReporterDialogue) sender).UpdateProgressAndStatus(100, "Done.");
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }

            MainV2.comPort.giveComport = false;
        }

        private void saveWPsFast(IProgressReporterDialogue sender)
        {
            var totalwpcountforupload = (ushort) (Commands.RowCount + 1);
            var reqno = 0;
            MAVLink.MAV_MISSION_RESULT result = MAVLink.MAV_MISSION_RESULT.MAV_MISSION_ACCEPTED;

            var sub1 = MainV2.comPort.SubscribeToPacketType(MAVLink.MAVLINK_MSG_ID.MISSION_ACK,
                message =>
                {
                    var data = ((MAVLink.mavlink_mission_ack_t) message.data);
                    var ans = (MAVLink.MAV_MISSION_RESULT) data.type;
                    if (MainV2.comPort.MAV.sysid != message.sysid &&
                        MainV2.comPort.MAV.compid != message.compid)
                        return true;
                    // check this gcs sent it
                    if (data.target_system != MAVLinkInterface.gcssysid ||
                        data.target_component != (byte) MAVLink.MAV_COMPONENT.MAV_COMP_ID_MISSIONPLANNER)
                        return true;
                    result = ans;
                    Console.WriteLine("MISSION_ACK " + ans + " " + data.ToJSON(Formatting.None));
                    return true;
                }, (byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent);

            var sub2 = MainV2.comPort.SubscribeToPacketType(MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST,
                message =>
                {
                    var data = ((MAVLink.mavlink_mission_request_t) message.data);
                    // check what we sent is what the message is.
                    if (MainV2.comPort.MAV.sysid != message.sysid &&
                        MainV2.comPort.MAV.compid != message.compid)
                        return true;
                    // check this gcs sent it
                    if (data.target_system != MAVLinkInterface.gcssysid ||
                        data.target_component != (byte) MAVLink.MAV_COMPONENT.MAV_COMP_ID_MISSIONPLANNER)
                        return true;
                    reqno = data.seq;
                    Console.WriteLine("MISSION_REQUEST " + reqno + " " + data.ToJSON(Formatting.None));
                    return true;
                }, (byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent);

            var sub3 = MainV2.comPort.SubscribeToPacketType(MAVLink.MAVLINK_MSG_ID.MISSION_REQUEST_INT,
                message =>
                {
                    var data = ((MAVLink.mavlink_mission_request_int_t)message.data);
                    // check what we sent is what the message is.
                    if (MainV2.comPort.MAV.sysid != message.sysid &&
                        MainV2.comPort.MAV.compid != message.compid)
                        return true;
                    // check this gcs sent it
                    if (data.target_system != MAVLinkInterface.gcssysid ||
                        data.target_component != (byte)MAVLink.MAV_COMPONENT.MAV_COMP_ID_MISSIONPLANNER)
                        return true;
                    reqno = data.seq;
                    Console.WriteLine("MISSION_REQUEST_INT " + reqno + " " + data.ToJSON(Formatting.None));
                    return true;
                }, (byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent);

            ((ProgressReporterDialogue) sender).UpdateProgressAndStatus(0, "Set total wps ");
            MainV2.comPort.setWPTotal(totalwpcountforupload);

            // define the home point
            Locationwp home = new Locationwp();
            try
            {
                home.id = (ushort) MAVLink.MAV_CMD.WAYPOINT;
                home.frame = (byte) altmode.Absolute;
                home.lat = (double.Parse(TXT_homelat.Text));
                home.lng = (double.Parse(TXT_homelng.Text));
                home.alt = (float.Parse(TXT_homealt.Text) / CurrentState.multiplieralt); // use saved home
            }
            catch
            {
                MainV2.comPort.UnSubscribeToPacketType(sub1);
                MainV2.comPort.UnSubscribeToPacketType(sub2);
                throw new Exception("Your home location is invalid");
            }

            // define the default frame.
            MAVLink.MAV_FRAME frame = MAVLink.MAV_FRAME.GLOBAL_RELATIVE_ALT;

            // get the command list from the datagrid
            var commandlist = GetCommandList();

            commandlist.Insert(0, home);

            // process commandlist to the mav
            for (var a = 0; a < commandlist.Count; a++)
            {
                if (a % 10 == 0 && a != 0)
                {
                    var start = DateTime.Now;
                    while (true)
                    {
                        if (sender.doWorkArgs.CancelRequested)
                        {
                            MainV2.comPort.setWPTotal(0);
                            MainV2.comPort.UnSubscribeToPacketType(sub1);
                            MainV2.comPort.UnSubscribeToPacketType(sub2);
                            MainV2.comPort.UnSubscribeToPacketType(sub3);
                            return;
                        }

                        if (reqno == a)
                        {
                            // all received
                            break;
                        }

                        if (start.AddSeconds(1.1) < DateTime.Now)
                        {
                            // do next 10 starting at reqno
                            a = reqno;
                            break;
                        }

                        if (result == MAVLink.MAV_MISSION_RESULT.MAV_MISSION_INVALID_SEQUENCE)
                            Thread.Sleep(500);

                        if (result == MAVLink.MAV_MISSION_RESULT.MAV_MISSION_ERROR)
                        {
                            // resend for partial upload
                            MainV2.comPort.setWPPartialUpdate((ushort) (reqno), totalwpcountforupload);
                            a = reqno;
                            break;
                        }

                        if (result == MAVLink.MAV_MISSION_RESULT.MAV_MISSION_NO_SPACE)
                        {
                            sender.doWorkArgs.ErrorMessage = "Upload failed, please reduce the number of wp's";
                            MainV2.comPort.UnSubscribeToPacketType(sub1);
                            MainV2.comPort.UnSubscribeToPacketType(sub2);
                            MainV2.comPort.UnSubscribeToPacketType(sub3);
                            return;
                        }

                        if (result == MAVLink.MAV_MISSION_RESULT.MAV_MISSION_INVALID)
                        {
                            sender.doWorkArgs.ErrorMessage =
                                "Upload failed, mission was rejected byt the Mav,\n item had a bad option wp# " + a +
                                " " +
                                result;
                            MainV2.comPort.UnSubscribeToPacketType(sub1);
                            MainV2.comPort.UnSubscribeToPacketType(sub2);
                            MainV2.comPort.UnSubscribeToPacketType(sub3);
                            return;
                        }

                        if (result != MAVLink.MAV_MISSION_RESULT.MAV_MISSION_ACCEPTED)
                        {
                            sender.doWorkArgs.ErrorMessage = "Upload wps failed " + reqno +
                                                             " " + Enum.Parse(typeof(MAVLink.MAV_MISSION_RESULT),
                                                                 result.ToString());
                            MainV2.comPort.UnSubscribeToPacketType(sub1);
                            MainV2.comPort.UnSubscribeToPacketType(sub2);
                            MainV2.comPort.UnSubscribeToPacketType(sub3);
                            return;
                        }

                        System.Threading.Thread.Sleep(10);
                    }
                }

                var loc = commandlist[a];

                // make sure we are using the correct frame for these commands
                if (loc.id < (ushort) MAVLink.MAV_CMD.LAST || loc.id == (ushort) MAVLink.MAV_CMD.DO_SET_HOME)
                {
                    var mode = currentaltmode;

                    if (mode == altmode.Terrain)
                    {
                        frame = MAVLink.MAV_FRAME.GLOBAL_TERRAIN_ALT;
                    }
                    else if (mode == altmode.Absolute)
                    {
                        frame = MAVLink.MAV_FRAME.GLOBAL;
                    }
                    else
                    {
                        frame = MAVLink.MAV_FRAME.GLOBAL_RELATIVE_ALT;
                    }
                }

                MAVLink.mavlink_mission_item_int_t req = new MAVLink.mavlink_mission_item_int_t();

                req.target_system = MainV2.comPort.MAV.sysid;
                req.target_component = MainV2.comPort.MAV.compid;

                req.command = loc.id;

                req.current = 0;
                req.autocontinue = 1;

                req.frame = (byte) frame;
                if (loc.id == (ushort) MAVLink.MAV_CMD.DO_DIGICAM_CONTROL ||
                    loc.id == (ushort) MAVLink.MAV_CMD.DO_DIGICAM_CONFIGURE)
                {
                    req.y = (int) (loc.lng);
                    req.x = (int) (loc.lat);
                }
                else
                {
                    req.y = (int) (loc.lng * 1.0e7);
                    req.x = (int) (loc.lat * 1.0e7);
                }

                req.z = (float) (loc.alt);

                req.param1 = loc.p1;
                req.param2 = loc.p2;
                req.param3 = loc.p3;
                req.param4 = loc.p4;

                req.seq = (ushort) a;

                if (Commands.Rows.Count > 0)
                    ((ProgressReporterDialogue) sender).UpdateProgressAndStatus(a * 100 / Commands.Rows.Count,
                        "Setting WP " + a);
                log.Info("WP no " + a + " " + req.ToJSON(Formatting.None));


                MainV2.comPort.sendPacket(req, MainV2.comPort.MAV.sysid, MainV2.comPort.MAV.compid);
            }

            MainV2.comPort.UnSubscribeToPacketType(sub1);
            MainV2.comPort.UnSubscribeToPacketType(sub2);
            MainV2.comPort.UnSubscribeToPacketType(sub3);

            MainV2.comPort.setWPACK();

            _ = MainV2.comPort.getHomePositionAsync((byte) MainV2.comPort.sysidcurrent,
                (byte) MainV2.comPort.compidcurrent);

            commandlist?.ForEach(pnt =>
            {
                try
                {
                    if (pnt.lat != 0 && pnt.lng != 0)
                        MainV2.comPort.Terrain.checkTerrain(pnt.lat, pnt.lng);
                }
                catch
                {
                }
            });
        }

        private void setgradanddistandaz(List<PointLatLngAlt> pointlist, PointLatLngAlt HomeLocation)
        {
            int a = 0;
            PointLatLngAlt last = HomeLocation;
            foreach (var lla in pointlist)
            {
                if (lla == null)
                    continue;
                try
                {
                    if (lla.Tag != null && lla.Tag != "H" && !lla.Tag.Contains("ROI"))
                    {
                        double height = lla.Alt - last.Alt;
                        double distance = lla.GetDistance(last);
                        double grad = height / distance;

                        Commands.Rows[int.Parse(lla.Tag) - 1].Cells[Grad.Index].Value =
                            (grad * 100).ToString("0.0");

                        Commands.Rows[int.Parse(lla.Tag) - 1].Cells[Angle.Index].Value =
                            ((180.0 / Math.PI) * Math.Atan(grad)).ToString("0.0");

                        Commands.Rows[int.Parse(lla.Tag) - 1].Cells[Dist.Index].Value =
                            (Math.Sqrt(Math.Pow(distance, 2) + Math.Pow(height, 2)) * CurrentState.multiplierdist)
                            .ToString("0.0");

                        Commands.Rows[int.Parse(lla.Tag) - 1].Cells[AZ.Index].Value =
                            ((lla.GetBearing(last) + 180) % 360).ToString("0");
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                }

                a++;
                last = lla;
            }
        }

        public void setHomeHereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TXT_homealt.Text =
                (srtm.getAltitude(MouseDownStart.Lat, MouseDownStart.Lng).alt * CurrentState.multiplieralt)
                .ToString("0.00");
            TXT_homelat.Text = MouseDownStart.Lat.ToString();
            TXT_homelng.Text = MouseDownStart.Lng.ToString();
        }

        public void setRallyPointToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string altstring = TXT_DefaultAlt.Text;

            if (InputBox.Show("Altitude", "Altitude", ref altstring) == DialogResult.Cancel)
                return;

            int alt = 0;

            if (int.TryParse(altstring, out alt))
            {
                PointLatLngAlt rallypt = new PointLatLngAlt(MouseDownStart.Lat, MouseDownStart.Lng,
                    alt / CurrentState.multiplieralt, "Rally Point");
                rallypointoverlay.Markers.Add(
                    new GMapMarkerRallyPt(rallypt, CurrentState.multiplieralt)
                    {
                        Tag = rallypointoverlay.Markers.Count
                    }
                );
            }
            else
            {
                CustomMessageBox.Show(Strings.InvalidAlt, Strings.ERROR);
            }

            isMouseClickOffMenu = false;
        }

        public void setReturnLocationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            geofenceoverlay.Markers.Clear();
            geofenceoverlay.Markers.Add(new GMarkerGoogle(new PointLatLng(MouseDownStart.Lat, MouseDownStart.Lng),
                    GMarkerGoogleType.red)
                {ToolTipMode = MarkerTooltipMode.OnMouseOver, ToolTipText = "GeoFence Return"});

            MainMap.Invalidate();
        }

        public void setROIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!cmdParamNames.ContainsKey("DO_SET_ROI"))
            {
                CustomMessageBox.Show(Strings.ErrorFeatureNotEnabled, Strings.ERROR);
                return;
            }

            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.DO_SET_ROI.ToString();

            //Commands.Rows[selectedrow].Cells[Param1.Index].Value = time;

            ChangeColumnHeader(MAVLink.MAV_CMD.DO_SET_ROI.ToString());

            updateUndoBuffer(false);
            setfromMap(MouseDownEnd.Lat, MouseDownEnd.Lng, (int) float.Parse(TXT_DefaultAlt.Text));

            writeKML();
        }

        private void setWPParams()
        {
            try
            {
                log.Info("Loading wp params");

                Dictionary<string, double> param =
                    new Dictionary<string, double>((Dictionary<string, double>) MainV2.comPort.MAV.param);

                if (param.ContainsKey("WP_RADIUS"))
                {
                    TXT_WPRad.Text = string.Format("{0:N2}",
                        (((double) param["WP_RADIUS"] * CurrentState.multiplierdist)));
                }

                if (param.ContainsKey("WPNAV_RADIUS"))
                {
                    TXT_WPRad.Text = string.Format("{0:N2}",
                        (((double) param["WPNAV_RADIUS"] * CurrentState.multiplierdist / 100.0)));
                }

                log.Info("param WP_RADIUS " + TXT_WPRad.Text);

                try
                {
                    TXT_loiterrad.Enabled = false;
                    if (param.ContainsKey("LOITER_RADIUS"))
                    {
                        TXT_loiterrad.Text =
                            (((double) param["LOITER_RADIUS"] * CurrentState.multiplierdist)).ToString();
                        TXT_loiterrad.Enabled = true;
                    }
                    else if (param.ContainsKey("WP_LOITER_RAD"))
                    {
                        TXT_loiterrad.Text =
                            (((double) param["WP_LOITER_RAD"] * CurrentState.multiplierdist)).ToString();
                        TXT_loiterrad.Enabled = true;
                    }

                    log.Info("param LOITER_RADIUS " + TXT_loiterrad.Text);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        public void surveyGridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GridPlugin grid = new GridPlugin();
            grid.Host = new PluginHost();
            grid.but_Click(sender, e);
        }

        public void switchDockingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (panelAction.Dock == DockStyle.Bottom)
            {
                panelAction.Dock = DockStyle.Right;
                panelWaypoints.Dock = DockStyle.Bottom;
            }
            else
            {
                panelAction.Dock = DockStyle.Bottom;
                panelAction.Height = 120;
                panelWaypoints.Dock = DockStyle.Right;
                panelWaypoints.Width = Width / 2;
            }

            Settings.Instance["FP_docking"] = panelAction.Dock.ToString();
        }

        public void takeoffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // altitude
            string alt = CurrentState.AltUnit == "m" ? "10" : "30"; ;

            if (DialogResult.Cancel == InputBox.Show("Altitude", "Please enter your takeoff altitude in " + CurrentState.AltUnit, ref alt))
                return;

            int alti = -1;

            if (!int.TryParse(alt, out alti))
            {
                MessageBox.Show("Bad Alt");
                return;
            }

            // take off pitch
            int topi = 0;

            if (MainV2.comPort.MAV.cs.firmware == Firmwares.ArduPlane ||
                MainV2.comPort.MAV.cs.firmware == Firmwares.Ateryx)
            {
                string top = "15";
                bool skipPitch = false;

                // Check if Quadplane with Bit 1 not enabled — skip takeoff pitch input
                if (MainV2.comPort.MAV.param.ContainsKey("Q_OPTIONS"))
                {
                    if (((int)MainV2.comPort.MAV.param["Q_OPTIONS"] & (1 << 1)) == 0)
                    {
                        skipPitch = true;
                    }
                }
                if (!skipPitch)
                {
                    if (DialogResult.Cancel == InputBox.Show("Takeoff Pitch", "Please enter your takeoff pitch", ref top))
                        return;

                    if (!int.TryParse(top, out topi))
                    {
                        MessageBox.Show("Bad Takeoff pitch");
                        return;
                    }
                }
            }

            selectedrow = Commands.Rows.Add();

            Commands.Rows[selectedrow].Cells[Command.Index].Value = MAVLink.MAV_CMD.TAKEOFF.ToString();

            Commands.Rows[selectedrow].Cells[Param1.Index].Value = topi;

            Commands.Rows[selectedrow].Cells[Alt.Index].Value = alti;

            ChangeColumnHeader(MAVLink.MAV_CMD.TAKEOFF.ToString());

            writeKML();
        }

        public void textToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string text = "";
            InputBox.Show("Enter String", "Enter String (requires 1CamBam_Stick_3 font)", ref text);
            string size = "5";
            InputBox.Show("Enter size", "Enter size", ref size);
            string rotation = "0";
            InputBox.Show("Enter rotation", "Enter rotation", ref rotation);

            using (Font font = new System.Drawing.Font("1CamBam_Stick_3", float.Parse(size) * 1.35f, FontStyle.Regular))
            using (GraphicsPath gp = new GraphicsPath())
            using (StringFormat sf = new StringFormat())
            using (System.Drawing.Drawing2D.Matrix tr = new System.Drawing.Drawing2D.Matrix())
            {
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Near;
                gp.AddString(text, font.FontFamily, (int) font.Style, font.Size, new PointF(0, 0), sf);
                tr.Rotate(float.Parse(rotation));
                gp.Transform(tr);

                utmpos basepos = new utmpos(MouseDownStart);

                try
                {

                    foreach (var pathPoint in gp.PathPoints)
                    {
                        utmpos newpos = new utmpos(basepos);

                        newpos.x += pathPoint.X;
                        newpos.y += -pathPoint.Y;

                        var newlla = newpos.ToLLA();
                        quickadd = true;
                        AddWPToMap(newlla.Lat, newlla.Lng, int.Parse(TXT_DefaultAlt.Text));

                    }
                }
                catch (ArgumentException ex)
                {
                    CustomMessageBox.Show("Bad input options, please try again\n" + ex.ToString(), Strings.ERROR);
                }

                quickadd = false;
                writeKML();
            }
        }

        /// <summary>
        /// Draw an mav icon, and update tracker location icon and guided mode wp on FP screen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (isMouseDown || CurentRectMarker != null)
                    return;

                prop.alt = MainV2.comPort.MAV.cs.alt;
                prop.altasl = MainV2.comPort.MAV.cs.altasl;
                prop.center = MainMap.Position;
                prop.Update(MainV2.comPort.MAV.cs.PlannedHomeLocation, MainV2.comPort.MAV.cs.Location,
                    MainV2.comPort.MAV.cs.battery_kmleft);

                // clear every 10 seconds
                if(DateTime.Now.Second % 10 == 0)
                    routesoverlay.Markers.Clear();

                if (MainV2.comPort.MAV.cs.TrackerLocation != MainV2.comPort.MAV.cs.HomeLocation &&
                    MainV2.comPort.MAV.cs.TrackerLocation.Lng != 0)
                {
                    addpolygonmarker(this, "Tracker Home", MainV2.comPort.MAV.cs.TrackerLocation.Lng,
                        MainV2.comPort.MAV.cs.TrackerLocation.Lat, (int) MainV2.comPort.MAV.cs.TrackerLocation.Alt,
                        Color.Blue, routesoverlay);
                }

                if (MainV2.comPort.MAV.cs.lat == 0 || MainV2.comPort.MAV.cs.lng == 0)
                    return;

                var marker = Common.getMAVMarker(MainV2.comPort.MAV, routesoverlay);

                if(marker != null)
                    routesoverlay.Markers.Add(marker);

                if (MainV2.comPort.MAV.cs.mode.ToLower() == "guided" && MainV2.comPort.MAV.GuidedMode.x != 0)
                {
                    addpolygonmarker(this, "Guided Mode", MainV2.comPort.MAV.GuidedMode.y / 1e7,
                        MainV2.comPort.MAV.GuidedMode.x / 1e7,
                        (int) MainV2.comPort.MAV.GuidedMode.z, Color.Blue, routesoverlay);
                }
            }
            catch (Exception ex)
            {
                log.Warn(ex);
            }
        }

        public void TRK_zoom_Scroll(object sender, EventArgs e)
        {
            try
            {
                lock (thisLock)
                {
                    MainMap.Zoom = TRK_zoom.Value;
                    Zoomlevel.Value = Convert.ToDecimal(TRK_zoom.Value);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        private void Zoomlevel_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                lock (thisLock)
                {
                    MainMap.Zoom = (double)Zoomlevel.Value;
                    TRK_zoom.Value = (float)Zoomlevel.Value;
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        public void trackerHomeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            double alt = MainV2.comPort.MAV.cs.TrackerLocation.Alt != 0
                ? MainV2.comPort.MAV.cs.TrackerLocation.Alt
                : MainV2.comPort.MAV.cs.HomeAlt;
            if (InputBox.Show("Tracker Alt", "Enter tracker ASL alt", ref alt) == DialogResult.OK)
            {
                MainV2.comPort.MAV.cs.TrackerLocation = new PointLatLngAlt(MouseDownEnd)
                {
                    Alt = alt
                };
            }
        }

        public void TXT_DefaultAlt_KeyPress(object sender, KeyPressEventArgs e)
        {
            float isNumber = 0;
            if (e.KeyChar.ToString() == "\b")
                return;
            e.Handled = !float.TryParse(e.KeyChar.ToString(), out isNumber);
        }

        public void TXT_DefaultAlt_Leave(object sender, EventArgs e)
        {
            float isNumber = 0;
            if (!float.TryParse(TXT_DefaultAlt.Text, out isNumber))
            {
                TXT_DefaultAlt.Text = "100";
            }
        }

        public void TXT_homealt_TextChanged(object sender, EventArgs e)
        {
            sethome = false;
            try
            {
                MainV2.comPort.MAV.cs.PlannedHomeLocation.Alt = double.Parse(TXT_homealt.Text);
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            writeKML();
        }

        public void TXT_homelat_Enter(object sender, EventArgs e)
        {
            if (!sethome)
                CustomMessageBox.Show("Click on the Map to set Home ");
            sethome = true;

        }

        public void TXT_homelat_TextChanged(object sender, EventArgs e)
        {
            sethome = false;
            try
            {
                MainV2.comPort.MAV.cs.PlannedHomeLocation.Lat = double.Parse(TXT_homelat.Text);
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            writeKML();
        }

        public void TXT_homelng_TextChanged(object sender, EventArgs e)
        {
            sethome = false;
            try
            {
                MainV2.comPort.MAV.cs.PlannedHomeLocation.Lng = double.Parse(TXT_homelng.Text);
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }

            writeKML();
        }

        public void TXT_loiterrad_KeyPress(object sender, KeyPressEventArgs e)
        {
            float isNumber = 0;
            if (e.KeyChar.ToString() == "\b")
                return;

            if (e.KeyChar == '-')
                return;

            e.Handled = !float.TryParse(e.KeyChar.ToString(), out isNumber);
        }

        public void TXT_loiterrad_Leave(object sender, EventArgs e)
        {
            float isNumber = 0;
            if (!float.TryParse(TXT_loiterrad.Text, out isNumber))
            {
                TXT_loiterrad.Text = "45";
            }
        }

        public void TXT_WPRad_KeyPress(object sender, KeyPressEventArgs e)
        {
            float isNumber = 0;
            if (e.KeyChar.ToString() == "\b")
                return;

            if (e.KeyChar == '.') // Allow floating values to be set.
                return;

            e.Handled = !float.TryParse(e.KeyChar.ToString(), out isNumber);
        }

        public void TXT_WPRad_Leave(object sender, EventArgs e)
        {
            float isNumber = 0;
            if (!float.TryParse(TXT_WPRad.Text, out isNumber))
            {
                if (TXT_WPRad.Text == "") TXT_WPRad.Text = startupWPradius;
            }

            if (isNumber > (127 * CurrentState.multiplierdist))
            {
                //CustomMessageBox.Show("The value can only be between 0 and 127 m");
                //TXT_WPRad.Text = (127 * CurrentState.multiplierdist).ToString();
            }

            if (this.ActiveControl != null)
            {
                writeKML();
            }
        }

        public void updateCMDParams()
        {
            readCMDXML();

            if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.FENCE)
            {
                var fenceNames = new[]
                {
                    "",
                    "",
                    "",
                    "",
                    "Lat",
                    "Long",
                    ""
                };
                var fenceMult = new[] {1.0, 1.0, 1.0, 1.0, 1.0, 1.0, 1.0};
                cmdParamNames.Clear();
                cmdParamMultipliers.Clear();
                cmdParamNames.Add(MAVLink.MAV_CMD.FENCE_RETURN_POINT.ToString(), fenceNames.ToArray());
                cmdParamMultipliers.Add(MAVLink.MAV_CMD.FENCE_RETURN_POINT.ToString(), fenceMult);
                fenceNames[0] = "Points";
                cmdParamNames.Add(MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_INCLUSION.ToString(), fenceNames.ToArray());
                cmdParamNames.Add(MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_EXCLUSION.ToString(), fenceNames.ToArray());
                cmdParamMultipliers.Add(MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_INCLUSION.ToString(), fenceMult);
                cmdParamMultipliers.Add(MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_EXCLUSION.ToString(), fenceMult);
                fenceNames[0] = "Radius (m)"; // Don't actually convert, but make it clear it's meters
                cmdParamNames.Add(MAVLink.MAV_CMD.FENCE_CIRCLE_EXCLUSION.ToString(), fenceNames.ToArray());
                cmdParamNames.Add(MAVLink.MAV_CMD.FENCE_CIRCLE_INCLUSION.ToString(), fenceNames.ToArray());
                cmdParamMultipliers.Add(MAVLink.MAV_CMD.FENCE_CIRCLE_EXCLUSION.ToString(), fenceMult);
                cmdParamMultipliers.Add(MAVLink.MAV_CMD.FENCE_CIRCLE_INCLUSION.ToString(), fenceMult);
            }

            if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue == MAVLink.MAV_MISSION_TYPE.RALLY)
            {
                var rallyNames = new[]
                {
                    "",
                    "",
                    "",
                    "",
                    "Lat",
                    "Long",
                    $"Alt ({CurrentState.AltUnit})"
                };
                var rallyMult = new[] {1.0, 1.0, 1.0, 1.0, 1.0, 1.0, CurrentState.multiplieralt};
                cmdParamNames.Clear();
                cmdParamMultipliers.Clear();
                cmdParamNames.Add(MAVLink.MAV_CMD.RALLY_POINT.ToString(), rallyNames);
                cmdParamMultipliers.Add(MAVLink.MAV_CMD.RALLY_POINT.ToString(), rallyMult);
            }

            List<string> cmds = new List<string>();

            foreach (string item in cmdParamNames.Keys)
            {
                cmds.Add(item);
            }

            cmds.Add("UNKNOWN");

            Command.DataSource = cmds;

            log.InfoFormat("Command item count {0} orig list {1}", Command.Items.Count, cmds.Count);

            //We have to iterate through current mission items and if user deleted or added a command from the allowed list, change back it to UNKNOWN or replace unknown with the new name
            for (var a = 0; a<Commands.RowCount;a++)
            {
                var cmdName = Commands.Rows[a].Cells[Command.Index].Value.ToString();

                if (cmdName == "UNKNOWN")
                {
                    var newName = getCmd(ushort.Parse(Commands.Rows[a].Cells[Command.Index].Tag.ToString()));
                    if (newName != null)
                    {
                        Commands.Rows[a].Cells[Command.Index].Value = newName;
                    }
                }
                if (!cmds.Contains(cmdName))
                {
                    Commands.Rows[a].Cells[Command.Index].Value = "UNKNOWN";
                    //No need to set the .Tag because we already did that when command was entered
                }
            }


        }

        private void updateHomeText()
        {
            // set home location
            if (MainV2.comPort.MAV.cs.HomeLocation.Lat != 0 && MainV2.comPort.MAV.cs.HomeLocation.Lng != 0)
            {
                TXT_homelat.Text = MainV2.comPort.MAV.cs.HomeLocation.Lat.ToString();

                TXT_homelng.Text = MainV2.comPort.MAV.cs.HomeLocation.Lng.ToString();

                TXT_homealt.Text = MainV2.comPort.MAV.cs.HomeLocation.Alt.ToString("0.00");

                writeKML();
            }
            else if (MainV2.comPort.MAV.cs.PlannedHomeLocation.Lat != 0 &&
                     MainV2.comPort.MAV.cs.PlannedHomeLocation.Lng != 0)
            {
                TXT_homelat.Text = MainV2.comPort.MAV.cs.PlannedHomeLocation.Lat.ToString();

                TXT_homelng.Text = MainV2.comPort.MAV.cs.PlannedHomeLocation.Lng.ToString();

                TXT_homealt.Text = MainV2.comPort.MAV.cs.PlannedHomeLocation.Alt.ToString("0.00");

                writeKML();
            }
        }

        private void updateMapPosition(PointLatLng currentloc)
        {
            BeginInvoke((MethodInvoker) delegate
            {
                try
                {
                    if (lastmapposchange.Second != DateTime.Now.Second)
                    {
                        MainMap.Position = currentloc;
                        lastmapposchange = DateTime.Now;
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                }
            });
        }

        private void updateMapType(object sender, System.Timers.ElapsedEventArgs e)
        {
            log.Info("updateMapType invoke req? " + comboBoxMapType.InvokeRequired);

            if (sender is System.Timers.Timer)
                ((System.Timers.Timer) sender).Stop();

            string mapType = Settings.Instance["MapType"];
            if (!string.IsNullOrEmpty(mapType))
            {
                try
                {
                    var index = GMapProviders.List.FindIndex(x => (x.Name == mapType));

                    if (index != -1) comboBoxMapType.SelectedIndex = index;
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                }
            }
            else
            {
                if (L10N.ConfigLang.IsChildOf(CultureInfo.GetCultureInfo("zh-Hans")))
                {
                    CustomMessageBox.Show(
                        "亲爱的中国用户，为保证地图使用正常，已为您将默认地图自动切换到具有中国特色的【谷歌中国卫星地图】！\r\n与默认【谷歌卫星地图】的区别：使用.cn服务器，加入火星坐标修正\r\n如果您所在的地区仍然无法使用，天书同时推荐必应或高德地图，其它地图由于没有加入坐标修正功能，为确保飞行安全，请谨慎选择",
                        "默认地图已被切换");

                    try
                    {
                        var index = GMapProviders.List.FindIndex(x => (x.Name == "谷歌中国卫星地图"));

                        if (index != -1) comboBoxMapType.SelectedIndex = index;
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }
                else
                {
                    mapType = "GoogleSatelliteMap";
                    // set default
                    try
                    {
                        var index = GMapProviders.List.FindIndex(x => (x.Name == mapType));

                        if (index != -1) comboBoxMapType.SelectedIndex = index;
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }
            }
        }

        private void updateRowNumbers()
        {
            if (!IsHandleCreated || IsDisposed || Disposing)
                return;

            // number rows
            BeginInvoke((MethodInvoker) delegate
            {
                // thread for updateing row numbers
                for (int a = 0; a < Commands.Rows.Count - 0; a++)
                {
                    if (IsDisposed || Disposing)
                        return;
                    try
                    {
                        if (Commands.Rows[a].HeaderCell.Value == null)
                        {
                            //Commands.Rows[a].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                            Commands.Rows[a].HeaderCell.Value = (a + 1).ToString();
                        }

                        // skip rows with the correct number
                        string rowno = Commands.Rows[a].HeaderCell.Value.ToString();
                        if (!rowno.Equals((a + 1).ToString()))
                        {
                            // this code is where the delay is when deleting.
                            Commands.Rows[a].HeaderCell.Value = (a + 1).ToString();
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            });
        }

        /// <summary>
        /// Builds the get Capability request.
        /// </summary>
        /// <param name="serverUrl">The server URL.</param>
        /// <returns></returns>
        private string BuildGetCapabilitityRequest(string serverUrl)
        {
            // What happens if the URL already has  '?'.
            // For example: http://foo.com?Token=yyyy
            // In this example, the get capability request should be
            // http://foo.com?Token=yyyy&version=1.1.0&Request=GetCapabilities&service=WMS but not
            // http://foo.com?Token=yyyy?version=1.1.0&Request=GetCapabilities&service=WMS

            // If the URL doesn't contain '?', append it.
            if (!serverUrl.Contains("?"))
            {
                serverUrl += "?";
            }
            else
            {
                // Check if the URL already has query strings.
                // If the URL doesn't have query strings, '?' comes at the end.
                if (!serverUrl.EndsWith("?"))
                {
                    // Already have query string, so add '&' before adding other query strings.
                    serverUrl += "&";
                }
            }

            return serverUrl + "version=1.1.0&Request=GetCapabilities&service=WMS";
        }

        private static bool IsSelectablePlanMarkerTag(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
                return false;

            if (tag == "H")
                return true;

            // Most plan markers use numeric tags (WP#, ROI, etc).
            if (int.TryParse(tag, out _))
                return true;

            return false;
        }

        private void groupmarkeradd(GMapMarker marker)
        {
            if (marker?.Tag == null)
                return;

            var tag = marker.Tag.ToString();
            if (!IsSelectablePlanMarkerTag(tag))
                return;

            System.Diagnostics.Debug.WriteLine("add marker " + tag);
            groupmarkers.Add(tag);

            if (marker is GMapMarkerWP wp)
                wp.selected = true;

            if (marker is GMapMarkerRect rect && rect.InnerMarker is GMapMarkerWP innerWp)
                innerWp.selected = true;
        }

        private void MainMap_MouseDown(object sender, MouseEventArgs e)
        {
            if (isMouseClickOffMenu)
                return;

            // Make sure the map has focus so keyboard shortcuts (e.g. Ctrl+A) work naturally.
            if (!MainMap.Focused)
                MainMap.Focus();


            MouseDownStart = MainMap.FromLocalToLatLng(e.X, e.Y);

            //   Console.WriteLine("MainMap MD");

            if (e.Button == MouseButtons.Left && (groupmarkers.Count > 0 || Control.ModifierKeys == Keys.Control))
            {
                //group move
                isMouseDown = true;
                isMouseDraging = false;

                return;
            }

            if (e.Button == MouseButtons.Left && Control.ModifierKeys != Keys.Alt &&
                Control.ModifierKeys != Keys.Control)
            {
                isMouseDown = true;
                isMouseDraging = false;

                if (currentMarker.IsVisible)
                {
                    currentMarker.Position = MainMap.FromLocalToLatLng(e.X, e.Y);
                }
            }
        }

        private void MainMap_MouseEnter(object sender, EventArgs e)
        {
            // MainMap.Focus();
        }

        private void MainMap_MouseMove(object sender, MouseEventArgs e)
        {
            PointLatLng point = MainMap.FromLocalToLatLng(e.X, e.Y);

            if (MouseDownStart == point)
                return;

            //  Console.WriteLine("MainMap MM " + point);

            currentMarker.Position = point;

            if (!isMouseDown)
            {
                // update mouse pos display
                SetMouseDisplay(point.Lat, point.Lng, 0);
            }

            //draging
            if (e.Button == MouseButtons.Left && isMouseDown)
            {
                isMouseDraging = true;
                if (CurrentRallyPt != null)
                {
                    PointLatLng pnew = MainMap.FromLocalToLatLng(e.X, e.Y);

                    CurrentRallyPt.Position = pnew;
                }
                else if (groupmarkers.Count > 0)
                {
                    // group drag

                    double latdif = MouseDownStart.Lat - point.Lat;
                    double lngdif = MouseDownStart.Lng - point.Lng;

                    MouseDownStart = point;

                    var markers = MainMap.Overlays.First(a => a.Id == "WPOverlay");

                    var seen = new HashSet<string>();

                    foreach (var markerid in groupmarkers)
                    {
                        if (!seen.Add(markerid))
                            continue;

                        for (int a = 0; a < markers.Markers.Count; a++)
                        {
                            var marker = markers.Markers[a];

                            if (marker.Tag != null && marker.Tag.ToString() == markerid)
                            {
                                var temp = new PointLatLng(marker.Position.Lat, marker.Position.Lng);
                                temp.Offset(latdif, -lngdif);
                                marker.Position = temp;
                            }
                        }
                    }
                }
                else if (CurentRectMarker != null) // left click pan
                {
                    try
                    {
                        // check if this is a grid point
                        if (CurentRectMarker.InnerMarker.Tag.ToString().Contains("grid"))
                        {
                            drawnpolygon.Points[
                                    int.Parse(CurentRectMarker.InnerMarker.Tag.ToString().Replace("grid", "")) - 1] =
                                new PointLatLng(point.Lat, point.Lng);
                            redrawPolygonSurvey(drawnpolygon.Points.Select(a => new PointLatLngAlt(a)).ToList());
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }

                    PointLatLng pnew = MainMap.FromLocalToLatLng(e.X, e.Y);

                    // adjust polyline point while we drag
                    try
                    {
                        if (CurrentGMapMarker != null && CurrentGMapMarker.Tag is int)
                        {
                            int? pIndex = (int?) CurentRectMarker.Tag;
                            if (pIndex.HasValue)
                            {
                                if (pIndex < wppolygon.Points.Count)
                                {
                                    wppolygon.Points[pIndex.Value] = pnew;
                                    lock (thisLock)
                                    {
                                        MainMap.UpdatePolygonLocalPosition(wppolygon);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }

                    // update rect and marker pos.
                    if (currentMarker.IsVisible)
                    {
                        currentMarker.Position = pnew;
                    }

                    CurentRectMarker.Position = pnew;

                    if (CurentRectMarker.InnerMarker != null)
                    {
                        CurentRectMarker.InnerMarker.Position = pnew;
                    }
                }
                else if (CurrentPOIMarker != null)
                {
                    PointLatLng pnew = MainMap.FromLocalToLatLng(e.X, e.Y);

                    CurrentPOIMarker.Position = pnew;
                }
                else if (CurrentGMapMarker != null)
                {
                    PointLatLng pnew = MainMap.FromLocalToLatLng(e.X, e.Y);

                    CurrentGMapMarker.Position = pnew;
                }
                else if (Control.ModifierKeys == Keys.Control)
                {
                    // draw selection box
                    double latdif = MouseDownStart.Lat - point.Lat;
                    double lngdif = MouseDownStart.Lng - point.Lng;

                    MainMap.SelectedArea = new RectLatLng(Math.Max(MouseDownStart.Lat, point.Lat),
                        Math.Min(MouseDownStart.Lng, point.Lng), Math.Abs(lngdif), Math.Abs(latdif));
                }
                else // left click pan
                {
                    double latdif = MouseDownStart.Lat - point.Lat;
                    double lngdif = MouseDownStart.Lng - point.Lng;

                    try
                    {
                        lock (thisLock)
                        {
                            if (!isMouseClickOffMenu)
                                MainMap.Position = new PointLatLng(center.Position.Lat + latdif,
                                    center.Position.Lng + lngdif);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }
            }
            else if (e.Button == MouseButtons.None)
            {
                isMouseDown = false;
            }
        }

        private void MainMap_MouseUp(object sender, MouseEventArgs e)
        {
            if (isMouseClickOffMenu)
            {
                isMouseClickOffMenu = false;
                return;
            }

            // check if the mouse up happend over our button
            if (polyicon.Rectangle.Contains(e.Location))
            {
                if (e.Button == MouseButtons.Right)
                {
                    polyicon.IsSelected = false;
                    clearPolygonToolStripMenuItem_Click(this, null);

                    contextMenuStrip1.Visible = false;

                    return;
                }

                contextMenuStripPoly.Show(MainMap, e.Location);
                return;
            }

            if (zoomicon.Rectangle.Contains(e.Location))
            {
                contextMenuStripZoom.Show(MainMap, e.Location);
                return;
            }

            MouseDownEnd = MainMap.FromLocalToLatLng(e.X, e.Y);

            // Console.WriteLine("MainMap MU");

            if (e.Button == MouseButtons.Right) // ignore right clicks
            {
                return;
            }

            if (isMouseDown) // mouse down on some other object and dragged to here.
            {
                // drag finished, update poi db
                if (CurrentPOIMarker != null)
                {
                    POI.POIMove(CurrentPOIMarker);
                    CurrentPOIMarker = null;
                }

                if (CurrentMidLine is GMapMarkerPlus)
                {
                    updateUndoBuffer(true);
                    int pnt2 = 0;
                    var midline = CurrentMidLine.Tag as midline;
                    // var pnt1 = int.Parse(midline.now.Tag);

                    if (polygongridmode && midline.now != null)
                    {
                        var idx = drawnpolygon.Points.IndexOf(midline.now);
                        drawnpolygon.Points.Insert(idx + 1,
                            new PointLatLng(CurrentMidLine.Position.Lat, CurrentMidLine.Position.Lng));

                        redrawPolygonSurvey(drawnpolygon.Points.Select(a => new PointLatLngAlt(a)).ToList());
                    }
                    else
                    {
                        if (int.TryParse(midline.next.Tag, out pnt2))
                        {
                            if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue ==
                                MAVLink.MAV_MISSION_TYPE.FENCE)
                            {
                                var prevtype = Commands.Rows[(int) Math.Max(pnt2 - 2, 0)].Cells[Command.Index].Value
                                    .ToString();
                                // match type of prev row
                                InsertCommand(pnt2 - 1, (MAVLink.MAV_CMD) Enum.Parse(typeof(MAVLink.MAV_CMD), prevtype),
                                    0, 0, 0, 0,
                                    CurrentMidLine.Position.Lng,
                                    CurrentMidLine.Position.Lat, 0);

                                ReCalcFence(pnt2 - 1, true, false);
                            }
                            else if ((MAVLink.MAV_MISSION_TYPE) cmb_missiontype.SelectedValue ==
                                     MAVLink.MAV_MISSION_TYPE.MISSION)
                            {

                                InsertCommand(pnt2 - 1, MAVLink.MAV_CMD.WAYPOINT, 0, 0, 0, 0,
                                    CurrentMidLine.Position.Lng,
                                    CurrentMidLine.Position.Lat, float.Parse(TXT_DefaultAlt.Text));
                            }
                        }
                    }

                    isMouseDown = false;
                    isMouseDraging = false;
                    CurrentMidLine = null;

                    writeKML();
                    return;
                }

                if (e.Button == MouseButtons.Left)
                {
                    isMouseDown = false;
                }

                if (Control.ModifierKeys == Keys.Control)
                {
                    // group select wps
                    GMapPolygon poly = new GMapPolygon(new List<PointLatLng>(), "temp");

                    poly.Points.Add(MouseDownStart);
                    poly.Points.Add(new PointLatLng(MouseDownStart.Lat, MouseDownEnd.Lng));
                    poly.Points.Add(MouseDownEnd);
                    poly.Points.Add(new PointLatLng(MouseDownEnd.Lat, MouseDownStart.Lng));

                    foreach (var marker in MainMap.Overlays.First(a => a.Id == "WPOverlay").Markers)
                    {
                        if (poly.IsInside(marker.Position))
                        {
                            try
                            {
                                groupmarkeradd(marker);
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                        }
                    }

                    isMouseDraging = false;
                    return;
                }

                if (!isMouseDraging)
                {
                    if (CurentRectMarker != null || ctrlA)
                    {

                        // cant add WP in existing rect

                        //if already we have selected all (ctrl + A) and then clicking => dont add waypoint also unselect 
                        try
                        {
                            ctrlA = false;//reset flag

                            //method 1 worked but could be heavy
                            groupmarkers.Clear();// remove all selected markers
                            MainMap.Refresh();//redraw without selection didnt worked 
                            writeKML(); //working but could be heavy 

                            //method 2
                            //so lets remove all the waypoints manually 
                            //var wpOverlay = MainMap.Overlays.FirstOrDefault(a => a.Id == "WPOverlay");

                            //if (wpOverlay != null)
                            //{
                            //    foreach (var marker in wpOverlay.Markers)
                            //    {
                            //        if (marker == null)
                            //            continue;

                            //        if (marker is GMapMarkerWP wp)
                            //            wp.selected = false;

                            //        if (marker is GMapMarkerRect rect && rect.InnerMarker is GMapMarkerWP innerWp)
                            //            innerWp.selected = false;
                            //    }
                            //}
                            //MainMap.Refresh();
                            

                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                        

                            
                        
                    }
                    else
                    {
                        AddWPToMap(currentMarker.Position.Lat, currentMarker.Position.Lng, 0);
                                              
                    }
                }
                else
                {
                    if (groupmarkers.Count > 0)
                    {

                        updateUndoBuffer(true);

                        Dictionary<string, PointLatLng> dest = new Dictionary<string, PointLatLng>();

                        var markers = MainMap.Overlays.First(a => a.Id == "WPOverlay");

                        foreach (var markerid in groupmarkers)
                        {
                            for (int a = 0; a < markers.Markers.Count; a++)
                            {
                                var marker = markers.Markers[a];

                                if (marker.Tag != null && marker.Tag.ToString() == markerid)
                                {
                                    dest[marker.Tag.ToString()] = marker.Position;
                                    break;
                                }
                            }
                        }

                        foreach (KeyValuePair<string, PointLatLng> item in dest)
                        {
                            var value = item.Value;
                            quickadd = true;
                            callMeDrag(item.Key, value.Lat, value.Lng, -1);
                            quickadd = false;
                        }

                        MainMap.SelectedArea = RectLatLng.Empty;
                        groupmarkers.Clear();
                        // redraw to remove selection
                        writeKML();

                        CurentRectMarker = null;
                    }

                    if (CurentRectMarker != null && CurentRectMarker.InnerMarker != null)
                    {
                        if (CurentRectMarker.InnerMarker.Tag.ToString().Contains("grid"))
                        {
                            try
                            {
                                drawnpolygon.Points[
                                        int.Parse(CurentRectMarker.InnerMarker.Tag.ToString().Replace("grid", "")) -
                                        1] =
                                    new PointLatLng(MouseDownEnd.Lat, MouseDownEnd.Lng);
                                MainMap.UpdatePolygonLocalPosition(drawnpolygon);
                                MainMap.Invalidate();
                            }
                            catch (Exception ex)
                            {
                                log.Error(ex);
                            }
                        }
                        else
                        {
                            callMeDrag(CurentRectMarker.InnerMarker.Tag.ToString(), currentMarker.Position.Lat,
                                currentMarker.Position.Lng, -2);
                        }

                        CurentRectMarker = null;
                    }
                }
            }

            isMouseDraging = false;
        }

        private void ReCalcFence(int rowno, bool insert, bool delete)
        {
            if (insert)
            {
                var currentlist = GetCommandList();

                var type = currentlist[rowno].id;

                if (type == (ushort) MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_INCLUSION ||
                    type == (ushort) MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_EXCLUSION)
                {
                    var oldcount = int.Parse(Commands.Rows[rowno - 1].Cells[Param1.Index].Value.ToString());
                    var newcount = oldcount + 1;

                    var list = currentlist.Where((a, i) =>
                        a.id == type && (a.p1 == 0 || a.p1 == oldcount));
                    //&& i >= rowno - oldcount && i <= rowno + oldcount

                    while (list.Count() > 0)
                    {
                        var length = (int) list.First().p1;
                        if (length == 0)
                            length = 1;
                        int cnt = 0;
                        var sublist = list.Where((a, i) =>
                        {
                            if (a.p1 == 0 && cnt <= length)
                                return true;
                            cnt++;
                            return cnt <= length;
                        }).ToList();

                        if (sublist.Count() == newcount)
                        {
                            foreach (var locationwp in sublist)
                            {
                                var idx = currentlist.IndexOf(locationwp);
                                Commands[Param1.Index, idx].Value = newcount;
                            }

                            return;
                        }

                        if (list.Count() < length)
                            break;
                        list = list.Skip(length);
                    }
                }
            }

            if (delete)
            {
                var currentlist = GetCommandList();

                var type = currentlist[rowno].id;

                if (type == (ushort) MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_INCLUSION ||
                    type == (ushort) MAVLink.MAV_CMD.FENCE_POLYGON_VERTEX_EXCLUSION)
                {
                    var rowdelete = currentlist[rowno];
                    var oldcount = int.Parse(Commands.Rows[rowno].Cells[Param1.Index].Value.ToString());
                    var newcount = oldcount - 1;

                    var list = currentlist.Where((a, i) =>
                        a.id == type && a.p1 == oldcount);

                    while (list.Count() > 0)
                    {
                        var length = (int) list.First().p1;
                        if (length == 0)
                            length = 1;
                        var sublist = list.Take(length).ToList();

                        if (sublist.Contains(rowdelete))
                        {
                            foreach (var locationwp in sublist)
                            {
                                var idx = currentlist.IndexOf(locationwp);
                                Commands[Param1.Index, idx].Value = newcount;
                            }

                            return;
                        }

                        if (list.Count() < length)
                            break;
                        list = list.Skip(length);
                    }
                }
            }
        }

        private void MainMap_OnCurrentPositionChanged(PointLatLng point)
        {
            if (point.Lat > 90)
            {
                point.Lat = 90;
            }

            if (point.Lat < -90)
            {
                point.Lat = -90;
            }

            if (point.Lng > 180)
            {
                point.Lng = 180;
            }

            if (point.Lng < -180)
            {
                point.Lng = -180;
            }

            center.Position = point;

            coords1.Lat = point.Lat;
            coords1.Lng = point.Lng;

            // always show on planner view
            //if (MainV2.ShowAirports)
            {
                airportsoverlay.Clear();
                foreach (var item in Airports.getAirports(MainMap.Position))
                {
                    airportsoverlay.Markers.Add(new GMapMarkerAirport(item)
                    {
                        ToolTipText = item.Tag,
                        ToolTipMode = MarkerTooltipMode.OnMouseOver
                    });
                }
            }
        }

        private void MainMap_OnMapTypeChanged(GMapProvider type)
        {
            comboBoxMapType.SelectedItem = MainMap.MapProvider;

            if (type == WMSProvider.Instance)
            {
                string url = "";
                if (Settings.Instance["WMSserver"] != null)
                    url = Settings.Instance["WMSserver"];
                if (DialogResult.Cancel == InputBox.Show("WMS Server", "Enter the WMS server URL", ref url))
                    return;

                // Build get capability request.
                string szCapabilityRequest = BuildGetCapabilitityRequest(url);

                XmlDocument xCapabilityResponse = MakeRequest(szCapabilityRequest);
                ProcessWmsCapabilitesRequest(xCapabilityResponse);

                Settings.Instance["WMSserver"] = url;
                WMSProvider.CustomWMSURL = url;
            }

            if (type == WMTSProvider.Instance)
            {
                string url = "";
                if (Settings.Instance["WMSTserver"] != null)
                    url = Settings.Instance["WMSTserver"];
                if (DialogResult.Cancel == InputBox.Show("WMST Server", "Enter the WMST server URL", ref url))
                    return;


                Settings.Instance["WMSTserver"] = url;

                WMTSProvider.CustomWMTSURL = url;
                //now let the user select a layer
                string szUserSelection = Settings.Instance["WMSTLayer"];
                int c=0;
                if (DialogResult.Cancel ==
                    InputBox.Show("WMTS Server",
                        "The following layers were detected:\n " + WMTSProvider.Layers.Aggregate("", (a, b) => a + "\r\n" + c++ + " " + b) +
                        "\r\nPlease choose one by typing the associated number.", ref szUserSelection))
                    return;
                int iUserSelection = 0;
                try
                {
                    iUserSelection = Convert.ToInt32(szUserSelection);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    iUserSelection = 0; //ignore all errors and default to first layer
                }

                Settings.Instance["WMSTLayer"] = iUserSelection.ToString();
                WMTSProvider.LayerName = WMTSProvider.Layers[iUserSelection];
            }
        }

        private void MainMap_OnMapZoomChanged()
        {
            if (MainMap.Zoom > 0)
            {
                try
                {
                    TRK_zoom.Value = (float)(MainMap.Zoom);
                    Zoomlevel.Value = Convert.ToDecimal(MainMap.Zoom);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                }

                //textBoxZoomCurrent.Text = MainMap.Zoom.ToString();
                center.Position = MainMap.Position;
            }
        }

        private void MainMap_OnMarkerClick(GMapMarker item, object ei)
        {
            var e = ei as MouseEventArgs;
            int answer;
            try // when dragging item can sometimes be null
            {
                if (item.Tag == null)
                {
                    // home.. etc
                    return;
                }

                if (Control.ModifierKeys == Keys.Control)
                {
                    try
                    {
                        groupmarkeradd(item);

                        log.Info("add marker to group");
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                    }
                }

                if (int.TryParse(item.Tag.ToString(), out answer))
                {
                    Commands.CurrentCell = Commands[0, answer - 1];
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        private void MainMap_OnMarkerEnter(GMapMarker item)
        {
            if (!isMouseDown)
            {
                if (item is GMapMarkerRect)
                {
                    GMapMarkerRect rc = item as GMapMarkerRect;
                    rc.Pen.Color = Color.Red;
                    MainMap.Invalidate(false);

                    int answer;
                    if (item.Tag != null && rc.InnerMarker != null &&
                        int.TryParse(rc.InnerMarker.Tag.ToString(), out answer))
                    {
                        try
                        {
                            Commands.CurrentCell = Commands[0, answer - 1];
                            //item.ToolTipText = "Alt: " + Commands[Alt.Index, answer - 1].Value;
                            //item.ToolTipMode = MarkerTooltipMode.OnMouseOver;
                        }
                        catch (Exception ex)
                        {
                            log.Error(ex);
                        }
                    }

                    CurentRectMarker = rc;
                }

                if (item is GMapMarkerRallyPt)
                {
                    CurrentRallyPt = item as GMapMarkerRallyPt;
                }

                if (item is GMapMarkerAirport)
                {
                    // do nothing - readonly
                    return;
                }

                if (item is GMapMarkerPlus && ((GMapMarkerPlus) item).Tag is midline)
                {
                    CurrentMidLine = item;
                    return;
                }

                if (item is GMapMarkerPOI)
                {
                    CurrentPOIMarker = item as GMapMarkerPOI;
                }

                if (item is GMapMarkerWP)
                {
                    //CurrentGMapMarker = item;
                }

                if (item is GMapMarker)
                {
                    //CurrentGMapMarker = item;
                }
            }
        }

        private void MainMap_OnMarkerLeave(GMapMarker item)
        {
            if (!isMouseDown)
            {
                if (item is GMapMarkerRect)
                {
                    CurentRectMarker = null;
                    GMapMarkerRect rc = item as GMapMarkerRect;
                    rc.ResetColor();
                    MainMap.Invalidate(false);
                }

                if (item is GMapMarkerRallyPt)
                {
                    CurrentRallyPt = null;
                }

                if (item is GMapMarkerPOI)
                {
                    CurrentPOIMarker = null;
                }

                if (item is GMapMarkerPlus && ((GMapMarkerPlus) item).Tag is midline)
                {
                    CurrentMidLine = null;
                }

                if (item is GMapMarker)
                {
                    // when you click the context menu this triggers and causes problems
                    CurrentGMapMarker = null;
                }
            }
        }

        private void MainMap_OnTileLoadComplete(long ElapsedMilliseconds)
        {
            //MainMap.ElapsedMilliseconds = ElapsedMilliseconds;

            MethodInvoker m = delegate
            {
                lbl_status.Text = "Status: loaded tiles";

                //panelMenu.Text = "Menu, last load in " + MainMap.ElapsedMilliseconds + "ms";

                //textBoxMemory.Text = string.Format(CultureInfo.InvariantCulture, "{0:0.00}MB of {1:0.00}MB", MainMap.Manager.MemoryCacheSize, MainMap.Manager.MemoryCacheCapacity);
            };
            try
            {
                if (!IsDisposed && IsHandleCreated) BeginInvoke(m);
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        private void MainMap_OnTileLoadStart()
        {
            MethodInvoker m = delegate { lbl_status.Text = "Status: loading tiles..."; };
            try
            {
                if (IsHandleCreated) BeginInvoke(m);
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
        }

        public XmlDocument MakeRequest(string requestUrl)
        {
            try
            {
                var client = new HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", Settings.Instance.UserAgent);
                client.Timeout = System.TimeSpan.FromSeconds(30);


                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(client.GetStreamAsync(requestUrl).GetAwaiter().GetResult());
                return (xmlDoc);
            }
            catch (Exception e)
            {
                CustomMessageBox.Show("Failed to make WMS Server request: " + e.Message);
                return null;
            }
        }

        private void ProcessWmsCapabilitesRequest(XmlDocument xCapabilitesResponse)
        {
            //Create namespace manager
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(xCapabilitesResponse.NameTable);

            //check if the response is a valid xml document - if not, the server might still be able to serve us but all the checks below would fail. example: http://tiles.kartat.kapsi.fi/peruskartta
            //best sign is that there is no node WMT_MS_Capabilities
            if (xCapabilitesResponse.SelectNodes("//WMT_MS_Capabilities", nsmgr).Count == 0)
                return;


            //first, we have to make sure that the server is able to send us png imagery
            bool bPngCapable = false;
            XmlNodeList getMapElements = xCapabilitesResponse.SelectNodes("//GetMap", nsmgr);
            if (getMapElements.Count != 1)
                CustomMessageBox.Show("Invalid WMS Server response: Invalid number of GetMap elements.");
            else
            {
                XmlNode getMapNode = getMapElements.Item(0);
                //search through all format nodes for image/png
                foreach (XmlNode formatNode in getMapNode.SelectNodes("//Format", nsmgr))
                {
                    if (formatNode.InnerText.Contains("image/png"))
                    {
                        bPngCapable = true;
                        break;
                    }
                }
            }


            if (!bPngCapable)
            {
                CustomMessageBox.Show("Invalid WMS Server response: Server unable to return PNG images.");
                return;
            }


            //now search through all layer -> srs nodes for EPSG:4326 compatibility
            bool bEpsgCapable = false;
            XmlNodeList srsELements = xCapabilitesResponse.SelectNodes("//SRS", nsmgr);
            foreach (XmlNode srsNode in srsELements)
            {
                if (srsNode.InnerText.Contains("EPSG:4326"))
                {
                    bEpsgCapable = true;
                    break;
                }
            }


            if (!bEpsgCapable)
            {
                CustomMessageBox.Show(
                    "Invalid WMS Server response: Server unable to return EPSG:4326 / WGS84 compatible images.");
                return;
            }


            // the server is capable of serving our requests - now check if there is a layer to be selected
            // Display layer title in the input box instead of layer name.
            // format: layer -> layer -> name
            //         layer -> layer -> title
            string szLayerSelection = "";
            int iSelect = 0;
            List<string> szListLayerName = new List<string>();
            // Loop through all layers.
            XmlNodeList layerElements = xCapabilitesResponse.SelectNodes("//Layer/Layer", nsmgr);
            foreach (XmlNode layerElement in layerElements)
            {
                // Get Name element.
                var nameNode = layerElement.SelectSingleNode("Name", nsmgr);

                // Skip if no name element is found.
                if (nameNode != null)
                {
                    var name = nameNode.InnerText;
                    // Set the default title as the layer name.
                    var title = name;
                    // Get Title element.
                    var titleNode = layerElement.SelectSingleNode("Title", nsmgr);
                    if (titleNode != null)
                    {
                        var titleText = titleNode.InnerText;
                        if (!string.IsNullOrWhiteSpace(titleText))
                        {
                            title = titleText;
                        }
                    }

                    szListLayerName.Add(name);

                    szLayerSelection += string.Format("{0}: {1}\n ", iSelect, title);
                    //mixing control and formatting is not optimal...
                    iSelect++;
                }
            }

            //only select layer if there is one
            if (szListLayerName.Count != 0)
            {
                //now let the user select a layer
                string szUserSelection = "";
                if (DialogResult.Cancel ==
                    InputBox.Show("WMS Server",
                        "The following layers were detected:\n " + szLayerSelection +
                        "Please choose one by typing the associated number.", ref szUserSelection))
                    return;
                int iUserSelection = 0;
                try
                {
                    iUserSelection = Convert.ToInt32(szUserSelection);
                }
                catch (Exception ex)
                {
                    log.Error(ex);
                    iUserSelection = 0; //ignore all errors and default to first layer
                }

                WMSProvider.szWmsLayer = szListLayerName[iUserSelection];
                Settings.Instance["WMSLayer"] = WMSProvider.szWmsLayer;
            }
        }

        public void zoomToToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string place = "Perth Airport, Australia";
            if (DialogResult.OK == InputBox.Show("Location", "Enter your location", ref place))
            {
                // Create a backup of the map provider
                var provider = MainMap.MapProvider;
                // Set map provider to OpenStreetMap
                MainMap.MapProvider = GMapProviders.OpenStreetMap;
                // Zoom to the region specified
                GeoCoderStatusCode status = MainMap.SetPositionByKeywords(place);
                // Restore the map provider
                MainMap.MapProvider = provider;
                if (status != GeoCoderStatusCode.G_GEO_SUCCESS)
                {
                    CustomMessageBox.Show("Google Maps Geocoder can't find: '" + place + "', reason: " + status,
                        "GMap.NET", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    MainMap.Zoom = 15;
                }
            }
        }

        private void zoomToVehicleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MainV2.comPort.MAV.cs.Location.Lat == 0 && MainV2.comPort.MAV.cs.Location.Lng == 0)
            {
                CustomMessageBox.Show(Strings.Invalid_Location, Strings.ERROR);
                return;
            }

            MainMap.Position = MainV2.comPort.MAV.cs.Location;
            if (MainMap.Zoom < 17)
                MainMap.Zoom = 17;
        }

        private void zoomToMissionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MainMap.ZoomAndCenterMarkers("WPOverlay");
        }

        private void zoomToHomeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MainV2.comPort.MAV.cs.HomeLocation.Lat != 0 && MainV2.comPort.MAV.cs.HomeLocation.Lng != 0)
            {
                MainMap.Position = MainV2.comPort.MAV.cs.HomeLocation;
            }
            else if (MainV2.comPort.MAV.cs.PlannedHomeLocation.Lat != 0 && MainV2.comPort.MAV.cs.PlannedHomeLocation.Lat != 0)
            {
                MainMap.Position = MainV2.comPort.MAV.cs.PlannedHomeLocation;
            }

            if (MainMap.Zoom < 17)
                MainMap.Zoom = 17;
        }

        private void chk_usemavftp_CheckedChanged(object sender, EventArgs e)
        {
            Settings.Instance["UseMissionMAVFTP"] = chk_usemavftp.Checked.ToString();
        }

        private void gDALOpacityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var ans = GDAL.GDALProvider.Instance.opacity;
            if (InputBox.Show("Opacity 0.0-1.0", "Enter opacity (0.0-1.0)", ref ans) == DialogResult.OK)
                GDAL.GDALProvider.Instance.opacity = double.Parse(InputBox.value);
        }

        private static bool stopInjectCustomMap = false;
        private void BUT_InjectCustomMap_Click(object sender, EventArgs e)
        {
            var map = new GMapControl();
            var tilesCount = new Dictionary<int, int>();
            try
            {
                if (BUT_InjectCustomMap.Text == Strings.Cancel)
                {
                    stopInjectCustomMap = true;
                    return;
                }
                stopInjectCustomMap = false;

                map.MapProvider = GoogleSatelliteMapProvider.Instance;

                map.CacheLocation = Settings.GetDataDirectory() +
                                        "gmapcache" + Path.DirectorySeparatorChar;

                var fbd = new FolderBrowserDialog();
                fbd.SelectedPath = @"C:\";

                if (fbd.ShowDialog() != DialogResult.OK)
                {
                    map.Dispose();
                    return;
                }

                if (fbd.SelectedPath != "")
                {
                    BUT_InjectCustomMap.Text = Strings.Cancel;
                    progressBarInjectCustomMap.Value = 0;
                    progressBarInjectCustomMap.Visible = true;

                    var files_jpg = Directory.GetFiles(fbd.SelectedPath, "*.jpg", SearchOption.AllDirectories);
                    var files_jpeg = Directory.GetFiles(fbd.SelectedPath, "*.jpeg", SearchOption.AllDirectories);
                    var files_png = Directory.GetFiles(fbd.SelectedPath, "*.png", SearchOption.AllDirectories);
                    string[] files = new string[files_jpg.Length + files_jpeg.Length + files_png.Length];
                    Array.Copy(files_jpg, 0, files, 0, files_jpg.Length);
                    Array.Copy(files_jpeg, 0, files, files_jpg.Length, files_jpeg.Length);
                    Array.Copy(files_png, 0, files, files_jpg.Length + files_jpeg.Length, files_png.Length);

                    progressBarInjectCustomMap.Maximum = files.Length + 1;

                    foreach (var file in files)
                    {
                        if(stopInjectCustomMap)
                        {
                            log.Info("Stop inject Custom Map");
                            break;
                        }
                        log.Info(DateTime.Now.Millisecond + " Doing " + file);
                        var reg = new Regex(@"\\Z*([0-9]+)\\([0-9]+)\\([0-9]+)\.");

                        var mat = reg.Match(file);

                        if (mat.Success == false)
                            continue;

                        var zoom = int.Parse(mat.Groups[1].Value);
                        var pnt = new GPoint(int.Parse(mat.Groups[3].Value), int.Parse(mat.Groups[2].Value));
                        var tile = new MemoryStream();
                        var Img = Image.FromFile(file);
                        Img.Save(tile, ImageFormat.Jpeg);

                        tile.Seek(0, SeekOrigin.Begin);
                        log.Info(pnt.X + " " + pnt.Y);

                        Application.DoEvents();

                        GMaps.Instance.PrimaryCache.PutImageToCache(tile.ToArray(), Custom.Instance.DbId, pnt, zoom);

                        Application.DoEvents();
                        if (progressBarInjectCustomMap.Value < progressBarInjectCustomMap.Maximum)
                            progressBarInjectCustomMap.Value++;
                        if (tilesCount.ContainsKey(zoom))
                            tilesCount[zoom]++;
                        else
                            tilesCount.Add(zoom, 1);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            BUT_InjectCustomMap.Text = rm.GetString("BUT_InjectCustomMap.Text");
            progressBarInjectCustomMap.Visible = false;
            progressBarInjectCustomMap.Value = 0;
            int index = comboBoxMapType.FindString("Custom");
            if (index != -1)
            {
                comboBoxMapType.SelectedIndex = index;

                //Clear memory cache and force map reload
                GMaps.Instance.MemoryCache.Clear();
                MainMap.Core.ReloadMap();
                FlightData.mymap.Core.ReloadMap();
                MainMap.Refresh();
                FlightData.mymap.Refresh();
            }
            string results = "";
            int count = 0;
            var tilesCountOrdered = tilesCount.OrderBy(x => x.Key);
            foreach (var item in tilesCountOrdered)
            {
                results += Environment.NewLine + "Zoom " + item.Key + " : " + item.Value;
                count += item.Value;
            }
            results += Environment.NewLine + Environment.NewLine + count + " tile" + (count > 1 ? "s" : "") + " loaded !";
            CustomMessageBox.Show("Number of tiles loaded per zoom : " + Environment.NewLine + results, "Injecting Custom Map Results");
            map.Dispose();
        }

        /// <summary>
        /// Checks for certain commands with 0.000 altitudes and and warns the user of the nuiances of doing this
        /// </summary>
        /// <param name="wpno"></param>
        /// <returns></returns>
        private bool checkZeroAlts(int wpno)
        {

            if (Commands.Rows[wpno].Cells[Command.Index].Value.ToString().Contains("UNKNOWN"))
            {
                return true;
            }

            ushort cmd_id = getCmdID(Commands.Rows[wpno].Cells[Command.Index].Value.ToString());
            // This warning only applies to flying vehicles running ArduPilot
            bool is_arduplane = MainV2.comPort.MAV.cs.firmware == Firmwares.ArduPlane;
            bool is_arducopter = MainV2.comPort.MAV.cs.firmware == Firmwares.ArduCopter2;
            if (!is_arduplane && !is_arducopter)
            {
                return true;
            }

            // Check for zero altitude
            if (double.Parse(Commands[Alt.Index, wpno].Value.ToString()) != 0)
            {
                return true;
            }

            string warning = is_arduplane ? Strings.ZeroAltWarningPlane : Strings.ZeroAltWarningCopter;
            if (cmd_id == (ushort)MAVLink.MAV_CMD.WAYPOINT ||
                cmd_id == (ushort)MAVLink.MAV_CMD.LOITER_TIME ||
                cmd_id == (ushort)MAVLink.MAV_CMD.LOITER_UNLIM ||
                cmd_id == (ushort)MAVLink.MAV_CMD.LOITER_TURNS ||
                cmd_id == (ushort)MAVLink.MAV_CMD.LOITER_TO_ALT)
            {
                var result = Common.MessageShowAgain(
                    Strings.ZeroAltWarningTitle,
                    string.Format(warning, wpno + 1),
                    show_cancel: true,
                    tag: Strings.ZeroAltWarningTitle + (is_arduplane ? " Plane" : "")
                );
                return result == DialogResult.OK;
            }

            return true;
        }

        private void btn_copyshift_Click(object sender, EventArgs e)
        {
            try
            {
                if ((MAVLink.MAV_MISSION_TYPE)cmb_missiontype.SelectedValue != MAVLink.MAV_MISSION_TYPE.MISSION)
                {
                    CustomMessageBox.Show("Only available for missions", Strings.ERROR);
                    return;
                }

                if (!double.TryParse(tb_distance.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var shiftMeters))
                {
                    CustomMessageBox.Show("Invalid Shift (m) value", Strings.ERROR);
                    return;
                }

                if (!double.TryParse(tb_angle.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var angleDeg))
                {
                    CustomMessageBox.Show("Invalid Angle (deg) value", Strings.ERROR);
                    return;
                }

                var cmds = GetCommandList();
                if (cmds == null || cmds.Count < 2)
                {
                    CustomMessageBox.Show("No waypoints to copy", Strings.ERROR);
                    return;
                }

                // Convert bearing+distance into a constant EN offset (meters).
                var angRad = angleDeg * MathHelper.deg2rad;
                var east = Math.Sin(angRad) * shiftMeters;
                var north = Math.Cos(angRad) * shiftMeters;

                var shifted = new List<Locationwp>(cmds.Count) { cmds[0] }; // keep home as 0th entry

                ////test working
                //for (var i = 1; i < cmds.Count; i++)
                //{
                //    ////////var c = cmds[i];
                //    var c = cmds[i];//.Clone();

                //    // Copy command as-is; only offset if it's a location command and has coords.
                //    if (Locationwp.isLocationCommand(c.id) && (Math.Abs(c.lat) > 0.0000001 || Math.Abs(c.lng) > 0.0000001))
                //    {
                //        var p = new PointLatLngAlt(c.lat, c.lng, c.alt);
                //        var p2 = p.gps_offset(east, north);
                //        c.lat = p2.Lat;
                //        c.lng = p2.Lng;
                //    }

                //    shifted.Add(c);
                //}
                /////test working end

                for (var i = 1; i < cmds.Count; i++)
                {
                    var c = cmds[i];

                    if (Locationwp.isLocationCommand(c.id) &&
                        (Math.Abs(c.lat) > 0.0000001 || Math.Abs(c.lng) > 0.0000001))
                    {
                        var p = new PointLatLngAlt(c.lat, c.lng, c.alt);
                        var p2 = p.gps_offset(east, north);
                        c.lat = p2.Lat;
                        c.lng = p2.Lng;
                    }

                    shifted.Add(c);
                }


                processToScreen(shifted, append: false);//true); test true working
                updateUndoBuffer(false);
                writeKML();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("Copy+Shift failed: " + ex.Message, Strings.ERROR);
                log.Error(ex);
            }
        }

        private void btn_copyshift2_Click(object sender, EventArgs e)
        {
            try
            {
                if ((MAVLink.MAV_MISSION_TYPE)cmb_missiontype.SelectedValue != MAVLink.MAV_MISSION_TYPE.MISSION)
                {
                    CustomMessageBox.Show("Only available for missions", Strings.ERROR);
                    return;
                }

                if (!int.TryParse(tb_no_of_plans.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var planCount) ||
                    planCount < 1)
                {
                    CustomMessageBox.Show("Invalid No of Plans value (must be >= 1)", Strings.ERROR);
                    return;
                }

                if (!double.TryParse(tb_distance.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var shiftMeters))
                {
                    CustomMessageBox.Show("Invalid Shift (m) value", Strings.ERROR);
                    return;
                }

                if (!double.TryParse(tb_angle.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var angleDeg))
                {
                    CustomMessageBox.Show("Invalid Angle (deg) value", Strings.ERROR);
                    return;
                }

                // Base home used for shifted plans (QGC WPL 110 header seq 0).
                double baseHomeLat = double.Parse(TXT_homelat.Text);
                double baseHomeLng = double.Parse(TXT_homelng.Text);
                float baseHomeAltInternal = (float.Parse(TXT_homealt.Text) / CurrentState.multiplieralt);

                var masterCmds = GetCommandList();
                if (masterCmds == null || masterCmds.Count < 1)
                {
                    CustomMessageBox.Show("No waypoints to save", Strings.ERROR);
                    return;
                }

                string masterFile;
                using (var fd = new SaveFileDialog())
                {
                    fd.Filter = "Mission|*.waypoints;*.txt|Mission JSON|*.mission";
                    fd.DefaultExt = ".waypoints";
                    fd.InitialDirectory = Settings.Instance["WPFileDirectory"] ?? "";
                    fd.FileName = wpfilename;

                    var result = fd.ShowDialog();
                    masterFile = fd.FileName;

                    
                    if (string.IsNullOrWhiteSpace(masterFile) || result != DialogResult.OK)
                        return;
                }

                Settings.Instance["WPFileDirectory"] = Path.GetDirectoryName(masterFile);


                //


                //old
                // Save master (unshifted) first using the same output format as savewaypoints().
                //SaveWaypointsToFile(masterFile, masterCmds);

                //var dir = Path.GetDirectoryName(masterFile) ?? ""; //old


                var ext = Path.GetExtension(masterFile);
                var baseName = Path.GetFileNameWithoutExtension(masterFile);
                //creating dir with same name as master plan
                var dir = Path.Combine(Path.GetDirectoryName(masterFile) ?? "", Path.GetFileNameWithoutExtension(masterFile));
                Directory.CreateDirectory(dir);
                //Save master (unshifted) first using the same output format as savewaypoints()
                var masterFileInDir = Path.Combine(dir, baseName +"_01"+ ext);
                SaveWaypointsToFile(masterFileInDir, masterCmds);
                
                                           

                // Convert bearing+distance into a constant EN offset (meters).
                var angRad = angleDeg * MathHelper.deg2rad;
                var eastUnit = Math.Sin(angRad) * shiftMeters;
                var northUnit = Math.Cos(angRad) * shiftMeters;

                // Generate shifted plans 2..N (shift multiplier 1..N-1).
                for (var planIndex = 1; planIndex < planCount; planIndex++) 
                {
                    var east = eastUnit * planIndex;
                    var north = northUnit * planIndex;

                    var shifted = new List<Locationwp>(masterCmds.Count);

                    // Shift the header "home" too (seq 0 in QGC WPL 110).
                    var baseHome = new PointLatLngAlt(baseHomeLat, baseHomeLng, baseHomeAltInternal);
                    var shiftedHomePoint = baseHome.gps_offset(east, north);
                    var homeOverride = new Locationwp
                    {
                        id = (ushort)MAVLink.MAV_CMD.WAYPOINT,
                        lat = shiftedHomePoint.Lat,
                        lng = shiftedHomePoint.Lng,
                        alt = baseHomeAltInternal
                    };

                    // if you want first marker not to shift use this and below for loop from 1  Ashish 
                    //if (masterCmds.Count > 0)
                    //    shifted.Add(masterCmds[0]); // keep first point consistent 

                    Console.WriteLine("\n\n\n\n#######################\npoints are:"+ masterCmds.Count); //test.. Ashish

                   




                    for (var i = 0; i < masterCmds.Count; i++)
                    {
                        var c = masterCmds[i];

                        if (Locationwp.isLocationCommand(c.id) &&
                            (Math.Abs(c.lat) > 0.0000001 || Math.Abs(c.lng) > 0.0000001))
                        {
                            var p = new PointLatLngAlt(c.lat, c.lng, c.alt);
                            var p2 = p.gps_offset(east, north);
                            c.lat = p2.Lat;
                            c.lng = p2.Lng;
                        }

                        shifted.Add(c);
                    }

                    var suffix = "_" + (planIndex + 1).ToString("D2", CultureInfo.InvariantCulture);
                    var file = Path.Combine(dir, baseName + suffix + ext); //working old
                    
                    //var file = Path.Combine(dir, baseName + suffix + ext); //test
                    SaveWaypointsToFile(file, shifted, homeOverride);
                }

                lbl_wpfile.Text = "Saved " + Path.GetFileName(masterFile) + " + " + (planCount - 1) + " shifted";


                //after saving file open same dir and load those files to dropdown
                LoadWaypointFiles(dir); //call only the files that are having name of the masterFileWeJustSaved_01,_02
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("Copy+Shift failed: " + ex.Message, Strings.ERROR);
                log.Error(ex);
            }

            
            



        }

        private void SaveWaypointsToFile(string file, List<Locationwp> commandList, Locationwp? homeOverride = null)
        {
            if (string.IsNullOrWhiteSpace(file))
                throw new ArgumentException("Invalid file", nameof(file));

            if (commandList == null)
                throw new ArgumentNullException(nameof(commandList));

            try
            {
                // QGC WPL 110 header (seq 0) and .mission home waypoint can be overridden.
                // When btn_copyshift2 generates shifted plans, we want the header home to shift too.
                double homeLat = double.Parse(TXT_homelat.Text);
                double homeLng = double.Parse(TXT_homelng.Text);
                float homeAltInternal = (float.Parse(TXT_homealt.Text) / CurrentState.multiplieralt);

                if (homeOverride.HasValue)
                {
                    homeLat = homeOverride.Value.lat;
                    homeLng = homeOverride.Value.lng;
                    homeAltInternal = homeOverride.Value.alt;
                }

                if (file.EndsWith(".mission", StringComparison.OrdinalIgnoreCase))
                {
                    var list = new List<Locationwp>(commandList);
                    var home = new Locationwp();
                    try
                    {
                        home.id = (ushort)MAVLink.MAV_CMD.WAYPOINT;
                        home.lat = homeLat;
                        home.lng = homeLng;
                        home.alt = homeAltInternal;
                    }
                    catch
                    {
                        // keep default home if parsing fails
                    }

                    list.Insert(0, home);

                    var format = MissionFile.ConvertFromLocationwps(list, (byte)(altmode)CMB_altmode.SelectedValue);
                    MissionFile.WriteFile(file, format);
                    return;
                }

                using (var sw = new StreamWriter(file))
                {
                    sw.WriteLine("QGC WPL 110");
                    try
                    {
                        sw.WriteLine("0\t1\t0\t16\t0\t0\t0\t0\t" +
                                     homeLat.ToString("0.0000000", new CultureInfo("en-US")) +
                                     "\t" +
                                     homeLng.ToString("0.0000000", new CultureInfo("en-US")) +
                                     "\t" +
                                     homeAltInternal.ToString("0.000000", new CultureInfo("en-US")) +
                                     "\t1");
                    }
                    catch (Exception ex)
                    {
                        log.Error(ex);
                        sw.WriteLine("0\t1\t0\t0\t0\t0\t0\t0\t0\t0\t0\t1");
                    }

                    for (int a = 0; a < commandList.Count; a++)
                    {
                        var item = commandList[a];
                        sw.Write((a + 1)); // seq
                        sw.Write("\t" + 0); // current
                        sw.Write("\t" + ((int)item.frame).ToString(CultureInfo.InvariantCulture)); // frame
                        sw.Write("\t" + item.id);
                        sw.Write("\t" + item.p1.ToString("0.00000000", new CultureInfo("en-US")));
                        sw.Write("\t" + item.p2.ToString("0.00000000", new CultureInfo("en-US")));
                        sw.Write("\t" + item.p3.ToString("0.00000000", new CultureInfo("en-US")));
                        sw.Write("\t" + item.p4.ToString("0.00000000", new CultureInfo("en-US")));
                        sw.Write("\t" + item.lat.ToString("0.00000000", new CultureInfo("en-US")));
                        sw.Write("\t" + item.lng.ToString("0.00000000", new CultureInfo("en-US")));
                        sw.Write("\t" + (item.alt / CurrentState.multiplieralt).ToString("0.000000", new CultureInfo("en-US")));
                        sw.Write("\t" + 1);
                        sw.WriteLine("");
                    }
                }
            }
            catch (Exception)
            {
                CustomMessageBox.Show(Strings.ERROR);
                throw;
            }
        }


        

        private string _plansFolderPath;
        private string[] _allPlanFilesInFolder = Array.Empty<string>();
        private readonly List<string> _extraPlanOverlayIds = new List<string>();

        private void ClearExtraPlanOverlays()
        {
            if (_extraPlanOverlayIds.Count == 0)
                return;

            try
            {
                foreach (var id in _extraPlanOverlayIds)
                {
                    var matches = MainMap.Overlays.Where(o => o.Id == id).ToList();
                    foreach (var ov in matches)
                        MainMap.Overlays.Remove(ov);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
            }
            finally
            {
                _extraPlanOverlayIds.Clear();
                MainMap.Refresh();
            }
        }

        private static List<Locationwp> ReadPlanFileToCommands(string file)
        {
            if (string.IsNullOrWhiteSpace(file))
                return null;

            // Keep this "read-only": do NOT touch the Commands grid / current plan state.
            try
            {
                var ext = Path.GetExtension(file)?.ToLowerInvariant();

                if (ext == ".mission" || ext == ".plan")
                {
                    var format = MissionFile.ReadFile(file);
                    return MissionFile.ConvertToLocationwps(format);
                }

                // default to QGC WPL 110 waypoints parsing (also used by readQGC110wpfile)
                return WaypointFile.ReadWaypointFile(file);
            }
            catch
            {
                return null;
            }
        }

        private void AddPlanOverlayToMap(string file, int index)
        {
            var cmdsAll = ReadPlanFileToCommands(file);
            if (cmdsAll == null || cmdsAll.Count == 0)
                return;

            // Heuristic: if first item looks like a home waypoint, treat it as home and remove from mission list.
            PointLatLngAlt home = PointLatLngAlt.Zero;
            var missionItems = cmdsAll;
            try
            {
                var first = cmdsAll[0];
                if (first.id == (ushort) MAVLink.MAV_CMD.WAYPOINT &&
                    Math.Abs(first.lat) > 0.0000001 && Math.Abs(first.lng) > 0.0000001)
                {
                    home = new PointLatLngAlt(first.lat, first.lng, first.alt, "H")
                    {
                        Tag2 = CMB_altmode.SelectedValue?.ToString()
                    };
                    missionItems = cmdsAll.Skip(1).ToList();
                }
            }
            catch
            {
                // fall back to "no home" overlay
                missionItems = cmdsAll;
                home = PointLatLngAlt.Zero;
            }

            var overlay = new WPOverlay
            {
                MissionMarkerType = GetPlanMarkerTypeFromWaypointFilename(file),
                MissionRouteColor = GetPlanRouteColorFromMarkerType(GetPlanMarkerTypeFromWaypointFilename(file))
            };

            var overlayId = "WPOverlay_plan_" + index.ToString(CultureInfo.InvariantCulture);
            overlay.overlay.Id = overlayId;

            try
            {
                if (TXT_WPRad.Text == "") TXT_WPRad.Text = startupWPradius;
                if (TXT_loiterrad.Text == "") TXT_loiterrad.Text = "30";

                overlay.CreateOverlay(home,
                    missionItems,
                    double.Parse(TXT_WPRad.Text) / CurrentState.multiplierdist,
                    double.Parse(TXT_loiterrad.Text) / CurrentState.multiplierdist,
                    CurrentState.multiplieralt);
            }
            catch
            {
                return;
            }

            // Don't allow interaction with extra plan overlays (editing uses the main "WPOverlay")
            foreach (var m in overlay.overlay.Markers)
                m.IsHitTestVisible = false;

            foreach (var r in overlay.overlay.Routes)
                r.IsHitTestVisible = false;

            // Remove any previous overlay with same id, then add.
            var existing = MainMap.Overlays.Where(o => o.Id == overlayId).ToList();
            foreach (var e in existing)
                MainMap.Overlays.Remove(e);

            MainMap.Overlays.Add(overlay.overlay);
            _extraPlanOverlayIds.Add(overlayId);
        }

        private void ShowAllPlansOnMap()
        {
            ClearExtraPlanOverlays();

            // Use whatever list we currently have (folder load); fall back to comboBox tag.
            var files = (_allPlanFilesInFolder != null && _allPlanFilesInFolder.Length > 0)
                ? _allPlanFilesInFolder
                : (comboBox_plans.Tag as string[]);

            if (files == null || files.Length == 0)
                return;

            // Avoid duplicating the currently edited plan overlay ("WPOverlay").
            for (var i = 0; i < files.Length; i++)
            {
                var file = files[i];
                if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
                    continue;

                // If this file is currently selected/loaded, the main "WPOverlay" already shows it.
                // Still safe to render it again, but we skip to avoid double-plotting.
                if (!string.IsNullOrWhiteSpace(currentPlanFileForMarkerColor) &&
                    string.Equals(currentPlanFileForMarkerColor, file, StringComparison.OrdinalIgnoreCase))
                    continue;

                AddPlanOverlayToMap(file, i + 1);
            }

            MainMap.Refresh();
        }

        private static string GetPlanSeriesKey(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return string.Empty;

            try
            {
                // Series key: directory + baseName without the _NN suffix if present
                // Examples:
                //  - "Survey_01.waypoints" -> "Survey"
                //  - "Survey.waypoints" -> "Survey"
                var dir = Path.GetDirectoryName(filePath) ?? string.Empty;
                var name = Path.GetFileNameWithoutExtension(filePath) ?? string.Empty;

                var match = Regex.Match(name, @"^(.*)_\d{2}$", RegexOptions.IgnoreCase);
                var baseName = match.Success ? match.Groups[1].Value : name;

                return Path.Combine(dir, baseName).ToLowerInvariant();
            }
            catch
            {
                return filePath.ToLowerInvariant();
            }
        }

        private void RebindPlansCombo(string[] fullPaths, string preferredSelectionFullPath = null)
        {
            comboBox_plans.BeginUpdate();
            try
            {
                comboBox_plans.Items.Clear();

                if (fullPaths == null || fullPaths.Length == 0)
                {
                    comboBox_plans.Tag = Array.Empty<string>();
                    comboBox_plans.SelectedIndex = -1;
                    return;
                }

                // show only file names
                var fileNames = fullPaths.Select(Path.GetFileName).ToArray();
                comboBox_plans.Items.AddRange(fileNames);
                comboBox_plans.Tag = fullPaths;

                // keep selection if possible
                var idx = -1;
                if (!string.IsNullOrWhiteSpace(preferredSelectionFullPath))
                    idx = Array.IndexOf(fullPaths, preferredSelectionFullPath);

                comboBox_plans.SelectedIndex = idx >= 0 ? idx : 0;
            }
            finally
            {
                comboBox_plans.EndUpdate();
            }
        }

        private void ApplyPlansVisibilityToDropdown()
        {
            // Preserve current selection if possible
            var currentFullPaths = comboBox_plans.Tag as string[];
            var selectedFullPath =
                (currentFullPaths != null &&
                 comboBox_plans.SelectedIndex >= 0 &&
                 comboBox_plans.SelectedIndex < currentFullPaths.Length)
                    ? currentFullPaths[comboBox_plans.SelectedIndex]
                    : null;

            if (isVisible) // show all plans
            {
                RebindPlansCombo(_allPlanFilesInFolder, selectedFullPath);
                return;
            }

            // hide "other series" plans - keep only the series that the selected plan belongs to
            var key = GetPlanSeriesKey(selectedFullPath ?? _allPlanFilesInFolder.FirstOrDefault());
            if (string.IsNullOrWhiteSpace(key))
            {
                RebindPlansCombo(_allPlanFilesInFolder, selectedFullPath);
                return;
            }

            var filtered = _allPlanFilesInFolder.Where(f => GetPlanSeriesKey(f) == key).ToArray();
            RebindPlansCombo(filtered, selectedFullPath);
        }

        private void LoadWaypointFiles(string folderPath)
        {
            try
            {
                var files = Directory.GetFiles(folderPath, "*.waypoints");

                if (files.Length == 0)
                {
                    MessageBox.Show("No .waypoints files found.");
                    return;
                }

                _plansFolderPath = folderPath;
                _allPlanFilesInFolder = files;

                // Apply current visibility mode (eye open = all, eye closed = current series)
                ApplyPlansVisibilityToDropdown();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading files: " + ex.Message);
            }
        }

        private void comboBox_plans_SelectedIndexChanged(object sender, EventArgs e)
        {
                


            try
            {
                if (comboBox_plans.SelectedIndex < 0)
                    return;

                // full paths stored earlier (C# 7.3 compatible)
                var fullPaths = comboBox_plans.Tag as string[];
                if (fullPaths == null || fullPaths.Length == 0)
                    return;




                string file = fullPaths[comboBox_plans.SelectedIndex];
                currentPlanFileForMarkerColor = file;

                if (!File.Exists(file))
                {
                    CustomMessageBox.Show("File not found", Strings.ERROR);
                    return;
                }

                // Use same format detection as BUT_loadwpfile_Click.
                Settings.Instance["WPFileDirectory"] = Path.GetDirectoryName(file);

                if (file.ToLower().EndsWith(".shp"))
                {
                    LoadSHPFile(file);
                }
                else if (file.ToLower().EndsWith(".kml"))
                {
                    var kml = File.ReadAllText(file);
                    var parser = new Parser();
                    parser.ElementAdded += processKMLMission;
                    parser.ParseString(kml, false);
                }
                else
                {
                    string line = "";
                    using (var fstream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var fs = new StreamReader(fstream))
                    {
                        line = fs.ReadLine();
                    }

                    if (!string.IsNullOrEmpty(line) && line.StartsWith("{"))
                    {
                        var format = MissionFile.ReadFile(file);
                        var cmds = MissionFile.ConvertToLocationwps(format);
                        processToScreen(cmds);
                        writeKML();
                        MainMap.ZoomAndCenterMarkers("WPOverlay");
                    }
                    else
                    {
                        wpfilename = file;
                        readQGC110wpfile(file);
                    }
                }

                lbl_wpfile.Text = "Loaded " + Path.GetFileName(file);
                updateUndoBuffer(false);
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("Error A1: " + ex.Message, Strings.ERROR);
            }


            //////////////////
            /////////////////
        }

        private static GMarkerGoogleType GetPlanMarkerTypeFromWaypointFilename(string filePath)
        {
            if (PlanMarkerColorOrder == null || PlanMarkerColorOrder.Length == 0)
                return GMarkerGoogleType.green;

            if (string.IsNullOrWhiteSpace(filePath))
                return PlanMarkerColorOrder[0];

            try
            {
                //expecting: name_01.waypoints, name_02.waypoints, etc.
                var filename = Path.GetFileName(filePath);
                if (string.IsNullOrWhiteSpace(filename))
                    return PlanMarkerColorOrder[0];

                var match = Regex.Match(filename, @"_(\d{2})\.(waypoints|txt)$", RegexOptions.IgnoreCase);
                if (!match.Success)
                    return PlanMarkerColorOrder[0];

                if (!int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var planNumber) ||
                    planNumber < 1)
                    return PlanMarkerColorOrder[0];

                var idx = (planNumber - 1) % PlanMarkerColorOrder.Length;
                return PlanMarkerColorOrder[idx];
            }
            catch
            {
                return PlanMarkerColorOrder[0];
            }
        }

        private static Color GetPlanRouteColorFromMarkerType(GMarkerGoogleType markerType)
        {
            switch (markerType)
            {
                case GMarkerGoogleType.purple:
                    return Color.Purple;
                case GMarkerGoogleType.yellow:
                    return Color.Gold;
                case GMarkerGoogleType.blue:
                    return Color.Blue;
                case GMarkerGoogleType.orange:
                    return Color.Orange;
                case GMarkerGoogleType.red:
                    return Color.Red;
                case GMarkerGoogleType.green:
                default:
                    return Color.Green;
            }
        }


        


        // eye-open = show all plans in folder; eye-closed = show only the current plan-series
        private bool isVisible = false;

        private static readonly Color[] PlanColors = // 15july2026_task3
        {
            Color.Green,
            Color.Purple,
            Color.Gold,
            Color.Blue,
            Color.Orange,
            Color.Red
        };
        private void btn_seeAllPlans_Click(object sender, EventArgs e)
        {
            isVisible = !isVisible; //toggle

            if (isVisible)
            {
                btn_seeAllPlans.BackgroundImage = Properties.Resources.eye_open;
                ShowAllPlansOnMap();
                MainMap.Zoom = MainMap.Zoom - 0.5;
                MainMap.Zoom = MainMap.Zoom + 0.5;

                // 15july2026_task3 start
                legendPanel.Controls.Clear();

                legendPanel.AutoSize = true;
                legendPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                legendPanel.WrapContents = false;
                legendPanel.FlowDirection = FlowDirection.TopDown;

                TableLayoutPanel legend_table = new TableLayoutPanel();
                legend_table.Location = new Point(0, 0);
                legend_table.BackColor = Color.Transparent;
                legend_table.ColumnCount = 1;
                legend_table.RowCount = comboBox_plans.Items.Count;
                legendPanel.Controls.Add(legend_table);
                legendPanel.BackColor = Color.FromArgb(180, 40, 40, 40);
                legendPanel.Padding = new Padding(5);
                legend_table.AutoSize = true;
                legend_table.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                legend_table.Dock = DockStyle.Top;
                //MessageBox.Show($"{comboBox_plans.Items.Count} plans unai");
                for (int i = 0; i < comboBox_plans.Items.Count; i++)
                {
                    string filename = comboBox_plans.Items[i].ToString();
                    Color cor = PlanColors[i % PlanColors.Length];

                    System.Windows.Forms.Label lbl = new System.Windows.Forms.Label
                    {
                        AutoSize = true,
                        Margin = new Padding(2),
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                        ForeColor = cor,
                        Text = "■ " + Path.GetFileNameWithoutExtension(filename)
                    };

                    legend_table.Controls.Add(lbl, 0, i);
                }
                // 15july2026_task3 end
            }
            else
            {
                btn_seeAllPlans.BackgroundImage = Properties.Resources.eye_close;
                ClearExtraPlanOverlays();

                legendPanel.Controls.Clear(); // 15july2026_task3
            }


            



        }

        // 11may26_task3
        //this is used to get the drones/auvs list
        private List<port_sysid> GetVehicles()
        {
            var result = new List<port_sysid>();

            foreach (var port in MainV2.Comports.ToArray())
            {
                var list = port.MAVlist.GetRawIDS();

                foreach (int item in list)
                {
                    var temp = new port_sysid()
                    {
                        compid = (item % 256),
                        sysid = (item / 256),
                        port = port
                    };

                    if (temp.compid ==  (int)MAVLink.MAV_COMPONENT.MAV_COMP_ID_MISSIONPLANNER)
                        continue;


                    string name = temp.ToString().ToLower(); //14may26_task2 
                    if (name.Contains("telemetry")) //14may26_task2
                        continue; //14may26_task2
                    //now after //14may26_task2 we will not have telemetry vehicle in the for loop of swarm write  button i.e btn_SwarmRun_Click

                    result.Add(temp);

                    // 18july2026_task1
                    
                }
            }

            return result;
        }
        // 11may26_task3 
        private async void btn_SwarmRun_Click(object sender, EventArgs e)
        {

            // 14may26_task1 commented old swarm logic which dosnt work for .waypoints files
            /*
            try
            {
                var vehicles = GetVehicles();

                if (vehicles.Count == 0)
                {
                    CustomMessageBox.Show("No vehicles found");
                    return;
                }

                if (!(comboBox_plans.Tag is string[] fullPaths))
                {
                    CustomMessageBox.Show("No plans loaded");
                    return;
                }

                int count = Math.Min(
                    vehicles.Count,
                    fullPaths.Length);

                for (int i = 0; i < count; i++)
                {
                    var v = vehicles[i];

                    string file = fullPaths[i];

                    // switch target vehicle
                    MainV2.comPort = v.port;
                    MainV2.comPort.sysidcurrent = (byte)v.sysid;
                    MainV2.comPort.compidcurrent = (byte)v.compid;

                    MessageBox.Show("eeee", file);

                    // load mission   
                    var mission = MissionFile.ReadFile(file);
                    var list = MissionFile.ConvertToLocationwps(mission);
                    
                    processToScreen(list, append: false);

                    updateUndoBuffer(false);

                    // upload using existing pipeline
                    BUT_write_Click(null, null);

                    // wait before next upload
                    await Task.Delay(5000);
                }

                CustomMessageBox.Show("Swarm upload complete");
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show(
                    "Swarm upload failed: " + ex.Message);
            }
        
        */


            try
            {
                var vehicles = GetVehicles();
                

                if (vehicles.Count == 0)
                {
                    CustomMessageBox.Show("No vehicles found!!");
                    return;
                }

                var fullPaths = comboBox_plans.Tag as string[];

                if (fullPaths == null || fullPaths.Length == 0)
                {
                    CustomMessageBox.Show("No plans loaded");
                    return;
                }

                MessageBox.Show("vehicles.Count="+vehicles.Count+"  fullPaths.Length="+fullPaths.Length);

                int count = Math.Min(vehicles.Count ,fullPaths.Length); 

                int k = 0;
                for (int i = 0; i < count; i++)
                {
                    //MessageBox.Show("current vehicle compid:" + vehicles[k].compid.ToString());
                    //MessageBox.Show("current vehicle.port:" + vehicles[k].port.ToString());
                    //MessageBox.Show("current vehicle.sysid:" + vehicles[k].sysid.ToString());

                    
                    //MessageBox.Show(vehicles[k].port.ToString().ToLower().Contains("surfaceboat").ToString());
                    if (vehicles[k].compid != 1) // 14may26_task2 i.e not a sufraceboat
                    {

                        k += 1;
                        if (k >= count)
                        {
                            MessageBox.Show("Reached last vehicle");
                            continue;
                        }
                    }

                    var v = vehicles[k];

                    // switch vehicle target
                    MainV2.comPort = v.port;
                    MainV2.comPort.sysidcurrent = (byte)v.sysid;
                    MainV2.comPort.compidcurrent = (byte)v.compid;

                    // load corresponding plan
                    comboBox_plans.SelectedIndex = i;

                    Application.DoEvents();

                    // upload using existing upload pipeline
                    BUT_write_Click(null, null);

                    // temporary delay between uploads
                    await Task.Delay(5000);

                    //next vehicle
                    k += 1; // 14may26_task2
                }

                CustomMessageBox.Show("Swarm upload complete");
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show("Swarm upload failed: " + ex.Message);
            }



        }
    }
}
