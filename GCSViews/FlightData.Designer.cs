using DotSpatial.Data;
using MissionPlanner.Utilities;
using Stimulsoft.Css;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace MissionPlanner.GCSViews
{
    partial class FlightData
    {
        private System.ComponentModel.IContainer components = null;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FlightData));
            this.MainH = new System.Windows.Forms.SplitContainer();
            this.tableMap = new System.Windows.Forms.TableLayoutPanel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.zg1 = new ZedGraph.ZedGraphControl();
            this.contextMenuStripMap = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.goHereToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flyToHereAltToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flyToCoordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addPoiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.poiatcoordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pointCameraHereToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PointCameraCoordsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.triggerCameraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.flightPlannerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setHomeHereToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setEKFHomeHereToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setHomeHereToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.takeOffToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.onOffCameraOverlapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jumpToTagToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gimbalVideoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gimbalVideoFullSizedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gimbalVideoMiniToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gimbalVideoPopOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showGaugesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.but_disablejoystick = new MissionPlanner.Controls.MyButton();
            this.Zoomlevel = new System.Windows.Forms.NumericUpDown();
            this.distanceBar1 = new MissionPlanner.Controls.DistanceBar();
            this.TRK_zoom = new MissionPlanner.Controls.MyTrackBar();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_hdop = new MissionPlanner.Controls.MyLabel();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.lbl_sats = new MissionPlanner.Controls.MyLabel();
            this.gMapControl1 = new MissionPlanner.Controls.myGMAP();
            this.panel1 = new System.Windows.Forms.Panel();
            this.coords1 = new MissionPlanner.Controls.Coords();
            this.CHK_autopan = new System.Windows.Forms.CheckBox();
            this.CB_tuning = new System.Windows.Forms.CheckBox();
            this.SubMainRight = new System.Windows.Forms.SplitContainer();
            this.contextMenuStripactionstab = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.customizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.multiLineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addQuicktabToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addRemoveMessagesTabToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControlactions = new System.Windows.Forms.TabControl();
            this.tabQuick = new System.Windows.Forms.TabPage();
            this.tableLayoutPanelQuick = new System.Windows.Forms.TableLayoutPanel();
            this.quickView6 = new MissionPlanner.Controls.QuickView();
            this.contextMenuStripQuickView = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.setViewCountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.undockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bindingSourceQuickTab = new System.Windows.Forms.BindingSource(this.components);
            this.quickView5 = new MissionPlanner.Controls.QuickView();
            this.quickView4 = new MissionPlanner.Controls.QuickView();
            this.quickView3 = new MissionPlanner.Controls.QuickView();
            this.quickView2 = new MissionPlanner.Controls.QuickView();
            this.quickView1 = new MissionPlanner.Controls.QuickView();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.dataGridViewDashboard = new MissionPlanner.Controls.MyDataGridView();
            this.colCRAFT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBattery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGPS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMissionWPs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPing = new System.Windows.Forms.DataGridViewButtonColumn();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.lblConnectedVehicles = new System.Windows.Forms.Label();
            this.lblActiveVehicle = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.lblArmedVehicles = new System.Windows.Forms.Label();
            this.but_ArmAll = new System.Windows.Forms.Button();
            this.dashboardMsgPanel = new System.Windows.Forms.Panel();
            this.tabGauges = new System.Windows.Forms.TabPage();
            this.Galt2 = new AGaugeApp.AGauge();
            this.bindingSourceGaugesTab = new System.Windows.Forms.BindingSource(this.components);
            this.tableLayoutPanel_gaugeData = new System.Windows.Forms.TableLayoutPanel();
            this.btnCH7_high = new MissionPlanner.Controls.MyButton();
            this.btn_LED_ON = new MissionPlanner.Controls.MyButton();
            this.btnCH7_low = new MissionPlanner.Controls.MyButton();
            this.lbl_disttowp = new System.Windows.Forms.Label();
            this.btn_LED_OFF = new MissionPlanner.Controls.MyButton();
            this.lblSATStatus = new System.Windows.Forms.Label();
            this.lblRFStatus = new System.Windows.Forms.Label();
            this.lblGPS2 = new System.Windows.Forms.Label();
            this.lbl_EngineRuntime = new System.Windows.Forms.Label();
            this.lbl_signalStrength = new System.Windows.Forms.Label();
            this.lbl_distTraveled = new System.Windows.Forms.Label();
            this.lblGPS = new System.Windows.Forms.Label();
            this.lbl_Mode = new System.Windows.Forms.Label();
            this.lbl_EngineSts = new System.Windows.Forms.Label();
            this.lbl_LeakSts = new System.Windows.Forms.Label();
            this.lbl_Connected = new System.Windows.Forms.Label();
            this.BUT_ARM = new MissionPlanner.Controls.MyButton();
            this.CMB_setwp = new System.Windows.Forms.ComboBox();
            this.BUT_setwp = new MissionPlanner.Controls.MyButton();
            this.CMB_modes = new System.Windows.Forms.ComboBox();
            this.BUT_setmode = new MissionPlanner.Controls.MyButton();
            this.lbl_ARM = new System.Windows.Forms.Label();
            this.G_engineTemp = new AGaugeApp.AGauge();
            this.Gspeed = new AGaugeApp.AGauge();
            this.G_batp = new AGaugeApp.AGauge();
            this.G_waterflowTemp = new AGaugeApp.AGauge();
            this.G_silencerTemp = new AGaugeApp.AGauge();
            this.G_RPM = new AGaugeApp.AGauge();
            this.G_SATCOM_curr = new AGaugeApp.AGauge();
            this.Gheading = new MissionPlanner.Controls.HSI();
            this.Galt = new AGaugeApp.AGauge();
            this.G_fuel = new AGaugeApp.AGauge();
            this.tabActions = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.BUT_SendMSG = new MissionPlanner.Controls.MyButton();
            this.BUT_abortland = new MissionPlanner.Controls.MyButton();
            this.modifyandSetLoiterRad = new MissionPlanner.Controls.ModifyandSet();
            this.BUT_clear_track = new MissionPlanner.Controls.MyButton();
            this.CMB_action = new System.Windows.Forms.ComboBox();
            this.BUTactiondo = new MissionPlanner.Controls.MyButton();
            this.BUT_resumemis = new MissionPlanner.Controls.MyButton();
            this.modifyandSetSpeed = new MissionPlanner.Controls.ModifyandSet();
            this.BUT_mountmode = new MissionPlanner.Controls.MyButton();
            this.BUT_joystick = new MissionPlanner.Controls.MyButton();
            this.BUT_RAWSensor = new MissionPlanner.Controls.MyButton();
            this.BUT_Homealt = new MissionPlanner.Controls.MyButton();
            this.BUTrestartmission = new MissionPlanner.Controls.MyButton();
            this.CMB_mountmode = new System.Windows.Forms.ComboBox();
            this.BUT_quickrtl = new MissionPlanner.Controls.MyButton();
            this.BUT_quickmanual = new MissionPlanner.Controls.MyButton();
            this.BUT_quickauto = new MissionPlanner.Controls.MyButton();
            this.tabPagemessages = new System.Windows.Forms.TabPage();
            this.txt_messagebox = new System.Windows.Forms.TextBox();
            this.tabActionsSimple = new System.Windows.Forms.TabPage();
            this.myButton1 = new MissionPlanner.Controls.MyButton();
            this.myButton2 = new MissionPlanner.Controls.MyButton();
            this.myButton3 = new MissionPlanner.Controls.MyButton();
            this.tabTransponder = new System.Windows.Forms.TabPage();
            this.NACp_tb = new System.Windows.Forms.TextBox();
            this.NIC_tb = new System.Windows.Forms.TextBox();
            this.FlightID_tb = new System.Windows.Forms.TextBox();
            this.NACp_lbl = new System.Windows.Forms.Label();
            this.NIC_lbl = new System.Windows.Forms.Label();
            this.Squawk_nud = new System.Windows.Forms.NumericUpDown();
            this.fault_clb = new System.Windows.Forms.CheckedListBox();
            this.XPDRConnect_btn = new System.Windows.Forms.Button();
            this.Squawk_label = new System.Windows.Forms.Label();
            this.FlightID_label = new System.Windows.Forms.Label();
            this.IDENT_btn = new System.Windows.Forms.Button();
            this.ALT_btn = new System.Windows.Forms.Button();
            this.STBY_btn = new System.Windows.Forms.Button();
            this.ON_btn = new System.Windows.Forms.Button();
            this.Mode_clb = new System.Windows.Forms.CheckedListBox();
            this.tabStatus = new System.Windows.Forms.TabPage();
            this.tabServo = new System.Windows.Forms.TabPage();
            this.flowLayoutPanelServos = new System.Windows.Forms.FlowLayoutPanel();
            this.servoOptions1 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions2 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions3 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions4 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions5 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions6 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions7 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions8 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions9 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions10 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions11 = new MissionPlanner.Controls.ServoOptions();
            this.servoOptions12 = new MissionPlanner.Controls.ServoOptions();
            this.relayOptions1 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions2 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions3 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions4 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions5 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions6 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions7 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions8 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions9 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions10 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions11 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions12 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions13 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions14 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions15 = new MissionPlanner.Controls.RelayOptions();
            this.relayOptions16 = new MissionPlanner.Controls.RelayOptions();
            this.tabAuxFunction = new System.Windows.Forms.TabPage();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.auxOptions1 = new MissionPlanner.Controls.AuxOptions();
            this.auxOptions2 = new MissionPlanner.Controls.AuxOptions();
            this.auxOptions3 = new MissionPlanner.Controls.AuxOptions();
            this.auxOptions4 = new MissionPlanner.Controls.AuxOptions();
            this.auxOptions5 = new MissionPlanner.Controls.AuxOptions();
            this.auxOptions6 = new MissionPlanner.Controls.AuxOptions();
            this.auxOptions7 = new MissionPlanner.Controls.AuxOptions();
            this.tabScripts = new System.Windows.Forms.TabPage();
            this.checkBoxRedirectOutput = new System.Windows.Forms.CheckBox();
            this.BUT_edit_selected = new MissionPlanner.Controls.MyButton();
            this.labelSelectedScript = new System.Windows.Forms.Label();
            this.BUT_run_script = new MissionPlanner.Controls.MyButton();
            this.BUT_abort_script = new MissionPlanner.Controls.MyButton();
            this.labelScriptStatus = new System.Windows.Forms.Label();
            this.BUT_select_script = new MissionPlanner.Controls.MyButton();
            this.tabPayload = new System.Windows.Forms.TabPage();
            this.BUT_GimbalVideo = new MissionPlanner.Controls.MyButton();
            this.groupBoxRoll = new System.Windows.Forms.GroupBox();
            this.TXT_gimbalRollPos = new System.Windows.Forms.TextBox();
            this.bindingSourcePayloadTab = new System.Windows.Forms.BindingSource(this.components);
            this.trackBarRoll = new System.Windows.Forms.TrackBar();
            this.groupBoxYaw = new System.Windows.Forms.GroupBox();
            this.TXT_gimbalYawPos = new System.Windows.Forms.TextBox();
            this.trackBarYaw = new System.Windows.Forms.TrackBar();
            this.BUT_resetGimbalPos = new MissionPlanner.Controls.MyButton();
            this.groupBoxPitch = new System.Windows.Forms.GroupBox();
            this.trackBarPitch = new System.Windows.Forms.TrackBar();
            this.TXT_gimbalPitchPos = new System.Windows.Forms.TextBox();
            this.tabTLogs = new System.Windows.Forms.TabPage();
            this.tableLayoutPaneltlogs = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.BUT_speed10 = new MissionPlanner.Controls.MyButton();
            this.BUT_speed5 = new MissionPlanner.Controls.MyButton();
            this.BUT_speed2 = new MissionPlanner.Controls.MyButton();
            this.BUT_speed1 = new MissionPlanner.Controls.MyButton();
            this.BUT_speed1_2 = new MissionPlanner.Controls.MyButton();
            this.BUT_speed1_4 = new MissionPlanner.Controls.MyButton();
            this.BUT_speed1_10 = new MissionPlanner.Controls.MyButton();
            this.BUT_loadtelem = new MissionPlanner.Controls.MyButton();
            this.lbl_playbackspeed = new System.Windows.Forms.Label();
            this.lbl_logpercent = new System.Windows.Forms.Label();
            this.LBL_logfn = new System.Windows.Forms.Label();
            this.BUT_log2kml = new MissionPlanner.Controls.MyButton();
            this.BUT_playlog = new MissionPlanner.Controls.MyButton();
            this.tracklog = new System.Windows.Forms.TrackBar();
            this.tablogbrowse = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.BUT_DFMavlink = new MissionPlanner.Controls.MyButton();
            this.BUT_georefimage = new MissionPlanner.Controls.MyButton();
            this.BUT_logbrowse = new MissionPlanner.Controls.MyButton();
            this.BUT_matlab = new MissionPlanner.Controls.MyButton();
            this.but_bintolog = new MissionPlanner.Controls.MyButton();
            this.but_dflogtokml = new MissionPlanner.Controls.MyButton();
            this.BUT_loganalysis = new MissionPlanner.Controls.MyButton();
            this.tabPage_Dynamics = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox_roll = new System.Windows.Forms.PictureBox();
            this.lbl_yaw = new System.Windows.Forms.Label();
            this.tb_battery = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tb_Speed = new System.Windows.Forms.TextBox();
            this.bindingSourceHud = new System.Windows.Forms.BindingSource(this.components);
            this.tb_Altitude = new System.Windows.Forms.TextBox();
            this.label_Altitude = new System.Windows.Forms.Label();
            this.lbl_Speed = new System.Windows.Forms.Label();
            this.pictureBox_yaw = new System.Windows.Forms.PictureBox();
            this.tb_yaw = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.tabPage_hud1 = new System.Windows.Forms.TabPage();
            this.hud1 = new MissionPlanner.Controls.HUD();
            this.contextMenuStripHud = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.videoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.recordHudToAVIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stopRecordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setMJPEGSourceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.startCameraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setGStreamerSourceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hereLinkVideoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gStreamerStopToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setAspectRatioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userItemsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.russianHudToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.swapWithMapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groundColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setBatteryCellCountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showIconsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabMapView = new System.Windows.Forms.TabPage();
            this.tabCamera = new System.Windows.Forms.TabPage();
            this.panel_persistent = new System.Windows.Forms.Panel();
            this.contextMenuStrip_Gspeed = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.setMaxSpeedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setCruiseSspeedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabPagePreFlight = new System.Windows.Forms.TabPage();
            this.checkListControl1 = new MissionPlanner.Controls.PreFlight.CheckListControl();
            this.ZedGraphTimer = new System.Windows.Forms.Timer(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.openScriptDialog = new System.Windows.Forms.OpenFileDialog();
            this.scriptChecker = new System.Windows.Forms.Timer(this.components);
            this.Messagetabtimer = new System.Windows.Forms.Timer(this.components);
            this.bindingSourceStatusTab = new System.Windows.Forms.BindingSource(this.components);
            this.timer_gauge = new System.Windows.Forms.Timer(this.components);
            this.dashboardTimer = new System.Windows.Forms.Timer(this.components);
            this.modifyandSetAlt = new MissionPlanner.Controls.ModifyandSet();
            ((System.ComponentModel.ISupportInitialize)(this.MainH)).BeginInit();
            this.MainH.Panel1.SuspendLayout();
            this.MainH.Panel2.SuspendLayout();
            this.MainH.SuspendLayout();
            this.tableMap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.contextMenuStripMap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Zoomlevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TRK_zoom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SubMainRight)).BeginInit();
            this.SubMainRight.Panel2.SuspendLayout();
            this.SubMainRight.SuspendLayout();
            this.contextMenuStripactionstab.SuspendLayout();
            this.tabControlactions.SuspendLayout();
            this.tabQuick.SuspendLayout();
            this.tableLayoutPanelQuick.SuspendLayout();
            this.contextMenuStripQuickView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceQuickTab)).BeginInit();
            this.tabDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDashboard)).BeginInit();
            this.tableLayoutPanel4.SuspendLayout();
            this.tabGauges.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceGaugesTab)).BeginInit();
            this.tableLayoutPanel_gaugeData.SuspendLayout();
            this.tabActions.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabPagemessages.SuspendLayout();
            this.tabActionsSimple.SuspendLayout();
            this.tabTransponder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Squawk_nud)).BeginInit();
            this.tabServo.SuspendLayout();
            this.flowLayoutPanelServos.SuspendLayout();
            this.tabAuxFunction.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.tabScripts.SuspendLayout();
            this.tabPayload.SuspendLayout();
            this.groupBoxRoll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourcePayloadTab)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarRoll)).BeginInit();
            this.groupBoxYaw.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarYaw)).BeginInit();
            this.groupBoxPitch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarPitch)).BeginInit();
            this.tabTLogs.SuspendLayout();
            this.tableLayoutPaneltlogs.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tracklog)).BeginInit();
            this.tablogbrowse.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tabPage_Dynamics.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_roll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceHud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_yaw)).BeginInit();
            this.tabPage_hud1.SuspendLayout();
            this.contextMenuStripHud.SuspendLayout();
            this.contextMenuStrip_Gspeed.SuspendLayout();
            this.tabPagePreFlight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceStatusTab)).BeginInit();
            this.SuspendLayout();
            // 
            // MainH
            // 
            this.MainH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.MainH, "MainH");
            this.MainH.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.MainH.Name = "MainH";
            // 
            // MainH.Panel1
            // 
            this.MainH.Panel1.Controls.Add(this.tableMap);
            // 
            // MainH.Panel2
            // 
            this.MainH.Panel2.Controls.Add(this.SubMainRight);
            // 
            // tableMap
            // 
            resources.ApplyResources(this.tableMap, "tableMap");
            this.tableMap.Controls.Add(this.splitContainer1, 0, 0);
            this.tableMap.Controls.Add(this.panel1, 0, 1);
            this.tableMap.Name = "tableMap";
            // 
            // splitContainer1
            // 
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.zg1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.ContextMenuStrip = this.contextMenuStripMap;
            this.splitContainer1.Panel2.Controls.Add(this.label1);
            this.splitContainer1.Panel2.Controls.Add(this.but_disablejoystick);
            this.splitContainer1.Panel2.Controls.Add(this.Zoomlevel);
            this.splitContainer1.Panel2.Controls.Add(this.distanceBar1);
            this.splitContainer1.Panel2.Controls.Add(this.TRK_zoom);
            this.splitContainer1.Panel2.Controls.Add(this.label6);
            this.splitContainer1.Panel2.Controls.Add(this.label5);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.lbl_hdop);
            this.splitContainer1.Panel2.Controls.Add(this.lbl_sats);
            this.splitContainer1.Panel2.Controls.Add(this.gMapControl1);
            this.splitContainer1.Panel2.Resize += new System.EventHandler(this.splitContainer1_Panel2_Resize);
            // 
            // zg1
            // 
            resources.ApplyResources(this.zg1, "zg1");
            this.zg1.Name = "zg1";
            this.zg1.ScrollGrace = 0D;
            this.zg1.ScrollMaxX = 0D;
            this.zg1.ScrollMaxY = 0D;
            this.zg1.ScrollMaxY2 = 0D;
            this.zg1.ScrollMinX = 0D;
            this.zg1.ScrollMinY = 0D;
            this.zg1.ScrollMinY2 = 0D;
            this.zg1.DoubleClick += new System.EventHandler(this.zg1_DoubleClick);
            // 
            // contextMenuStripMap
            // 
            this.contextMenuStripMap.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripMap.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.goHereToolStripMenuItem,
            this.flyToHereAltToolStripMenuItem,
            this.flyToCoordsToolStripMenuItem,
            this.addPoiToolStripMenuItem,
            this.pointCameraHereToolStripMenuItem,
            this.PointCameraCoordsToolStripMenuItem1,
            this.triggerCameraToolStripMenuItem,
            this.flightPlannerToolStripMenuItem,
            this.setHomeHereToolStripMenuItem,
            this.takeOffToolStripMenuItem,
            this.onOffCameraOverlapToolStripMenuItem,
            this.jumpToTagToolStripMenuItem,
            this.gimbalVideoToolStripMenuItem,
            this.showGaugesToolStripMenuItem});
            this.contextMenuStripMap.Name = "contextMenuStrip1";
            resources.ApplyResources(this.contextMenuStripMap, "contextMenuStripMap");
            // 
            // goHereToolStripMenuItem
            // 
            this.goHereToolStripMenuItem.Name = "goHereToolStripMenuItem";
            resources.ApplyResources(this.goHereToolStripMenuItem, "goHereToolStripMenuItem");
            this.goHereToolStripMenuItem.Click += new System.EventHandler(this.goHereToolStripMenuItem_Click);
            // 
            // flyToHereAltToolStripMenuItem
            // 
            this.flyToHereAltToolStripMenuItem.Name = "flyToHereAltToolStripMenuItem";
            resources.ApplyResources(this.flyToHereAltToolStripMenuItem, "flyToHereAltToolStripMenuItem");
            this.flyToHereAltToolStripMenuItem.Click += new System.EventHandler(this.flyToHereAltToolStripMenuItem_Click);
            // 
            // flyToCoordsToolStripMenuItem
            // 
            this.flyToCoordsToolStripMenuItem.Name = "flyToCoordsToolStripMenuItem";
            resources.ApplyResources(this.flyToCoordsToolStripMenuItem, "flyToCoordsToolStripMenuItem");
            this.flyToCoordsToolStripMenuItem.Click += new System.EventHandler(this.flyToCoordsToolStripMenuItem_Click);
            // 
            // addPoiToolStripMenuItem
            // 
            this.addPoiToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.deleteToolStripMenuItem,
            this.saveFileToolStripMenuItem,
            this.loadFileToolStripMenuItem,
            this.poiatcoordsToolStripMenuItem});
            this.addPoiToolStripMenuItem.Name = "addPoiToolStripMenuItem";
            resources.ApplyResources(this.addPoiToolStripMenuItem, "addPoiToolStripMenuItem");
            this.addPoiToolStripMenuItem.Click += new System.EventHandler(this.addPoiToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            resources.ApplyResources(this.deleteToolStripMenuItem, "deleteToolStripMenuItem");
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // saveFileToolStripMenuItem
            // 
            this.saveFileToolStripMenuItem.Name = "saveFileToolStripMenuItem";
            resources.ApplyResources(this.saveFileToolStripMenuItem, "saveFileToolStripMenuItem");
            this.saveFileToolStripMenuItem.Click += new System.EventHandler(this.saveFileToolStripMenuItem_Click);
            // 
            // loadFileToolStripMenuItem
            // 
            this.loadFileToolStripMenuItem.Name = "loadFileToolStripMenuItem";
            resources.ApplyResources(this.loadFileToolStripMenuItem, "loadFileToolStripMenuItem");
            this.loadFileToolStripMenuItem.Click += new System.EventHandler(this.loadFileToolStripMenuItem_Click);
            // 
            // poiatcoordsToolStripMenuItem
            // 
            this.poiatcoordsToolStripMenuItem.Name = "poiatcoordsToolStripMenuItem";
            resources.ApplyResources(this.poiatcoordsToolStripMenuItem, "poiatcoordsToolStripMenuItem");
            this.poiatcoordsToolStripMenuItem.Click += new System.EventHandler(this.poiatcoordsToolStripMenuItem_Click);
            // 
            // pointCameraHereToolStripMenuItem
            // 
            this.pointCameraHereToolStripMenuItem.Name = "pointCameraHereToolStripMenuItem";
            resources.ApplyResources(this.pointCameraHereToolStripMenuItem, "pointCameraHereToolStripMenuItem");
            this.pointCameraHereToolStripMenuItem.Click += new System.EventHandler(this.pointCameraHereToolStripMenuItem_Click);
            // 
            // PointCameraCoordsToolStripMenuItem1
            // 
            this.PointCameraCoordsToolStripMenuItem1.Name = "PointCameraCoordsToolStripMenuItem1";
            resources.ApplyResources(this.PointCameraCoordsToolStripMenuItem1, "PointCameraCoordsToolStripMenuItem1");
            this.PointCameraCoordsToolStripMenuItem1.Click += new System.EventHandler(this.PointCameraCoordsToolStripMenuItem1_Click);
            // 
            // triggerCameraToolStripMenuItem
            // 
            this.triggerCameraToolStripMenuItem.Name = "triggerCameraToolStripMenuItem";
            resources.ApplyResources(this.triggerCameraToolStripMenuItem, "triggerCameraToolStripMenuItem");
            this.triggerCameraToolStripMenuItem.Click += new System.EventHandler(this.triggerCameraToolStripMenuItem_Click);
            // 
            // flightPlannerToolStripMenuItem
            // 
            this.flightPlannerToolStripMenuItem.Name = "flightPlannerToolStripMenuItem";
            resources.ApplyResources(this.flightPlannerToolStripMenuItem, "flightPlannerToolStripMenuItem");
            this.flightPlannerToolStripMenuItem.Click += new System.EventHandler(this.flightPlannerToolStripMenuItem_Click);
            // 
            // setHomeHereToolStripMenuItem
            // 
            this.setHomeHereToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setEKFHomeHereToolStripMenuItem,
            this.setHomeHereToolStripMenuItem1});
            this.setHomeHereToolStripMenuItem.Name = "setHomeHereToolStripMenuItem";
            resources.ApplyResources(this.setHomeHereToolStripMenuItem, "setHomeHereToolStripMenuItem");
            // 
            // setEKFHomeHereToolStripMenuItem
            // 
            this.setEKFHomeHereToolStripMenuItem.Name = "setEKFHomeHereToolStripMenuItem";
            resources.ApplyResources(this.setEKFHomeHereToolStripMenuItem, "setEKFHomeHereToolStripMenuItem");
            this.setEKFHomeHereToolStripMenuItem.Click += new System.EventHandler(this.setEKFHomeHereToolStripMenuItem_Click);
            // 
            // setHomeHereToolStripMenuItem1
            // 
            this.setHomeHereToolStripMenuItem1.Name = "setHomeHereToolStripMenuItem1";
            resources.ApplyResources(this.setHomeHereToolStripMenuItem1, "setHomeHereToolStripMenuItem1");
            this.setHomeHereToolStripMenuItem1.Click += new System.EventHandler(this.setHomeHereToolStripMenuItem_Click);
            // 
            // takeOffToolStripMenuItem
            // 
            this.takeOffToolStripMenuItem.Name = "takeOffToolStripMenuItem";
            resources.ApplyResources(this.takeOffToolStripMenuItem, "takeOffToolStripMenuItem");
            this.takeOffToolStripMenuItem.Click += new System.EventHandler(this.takeOffToolStripMenuItem_Click);
            // 
            // onOffCameraOverlapToolStripMenuItem
            // 
            this.onOffCameraOverlapToolStripMenuItem.CheckOnClick = true;
            this.onOffCameraOverlapToolStripMenuItem.Name = "onOffCameraOverlapToolStripMenuItem";
            resources.ApplyResources(this.onOffCameraOverlapToolStripMenuItem, "onOffCameraOverlapToolStripMenuItem");
            this.onOffCameraOverlapToolStripMenuItem.Click += new System.EventHandler(this.onOffCameraOverlapToolStripMenuItem_Click);
            // 
            // jumpToTagToolStripMenuItem
            // 
            this.jumpToTagToolStripMenuItem.Name = "jumpToTagToolStripMenuItem";
            resources.ApplyResources(this.jumpToTagToolStripMenuItem, "jumpToTagToolStripMenuItem");
            this.jumpToTagToolStripMenuItem.Click += new System.EventHandler(this.jumpToTagToolStripMenuItem_Click);
            // 
            // gimbalVideoToolStripMenuItem
            // 
            this.gimbalVideoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gimbalVideoFullSizedToolStripMenuItem,
            this.gimbalVideoMiniToolStripMenuItem,
            this.gimbalVideoPopOutToolStripMenuItem});
            this.gimbalVideoToolStripMenuItem.Name = "gimbalVideoToolStripMenuItem";
            resources.ApplyResources(this.gimbalVideoToolStripMenuItem, "gimbalVideoToolStripMenuItem");
            // 
            // gimbalVideoFullSizedToolStripMenuItem
            // 
            this.gimbalVideoFullSizedToolStripMenuItem.Name = "gimbalVideoFullSizedToolStripMenuItem";
            resources.ApplyResources(this.gimbalVideoFullSizedToolStripMenuItem, "gimbalVideoFullSizedToolStripMenuItem");
            this.gimbalVideoFullSizedToolStripMenuItem.Click += new System.EventHandler(this.gimbalVideoFullSizedToolStripMenuItem_Click);
            // 
            // gimbalVideoMiniToolStripMenuItem
            // 
            this.gimbalVideoMiniToolStripMenuItem.Name = "gimbalVideoMiniToolStripMenuItem";
            resources.ApplyResources(this.gimbalVideoMiniToolStripMenuItem, "gimbalVideoMiniToolStripMenuItem");
            this.gimbalVideoMiniToolStripMenuItem.Click += new System.EventHandler(this.gimbalVideoMiniToolStripMenuItem_Click);
            // 
            // gimbalVideoPopOutToolStripMenuItem
            // 
            this.gimbalVideoPopOutToolStripMenuItem.Name = "gimbalVideoPopOutToolStripMenuItem";
            resources.ApplyResources(this.gimbalVideoPopOutToolStripMenuItem, "gimbalVideoPopOutToolStripMenuItem");
            this.gimbalVideoPopOutToolStripMenuItem.Click += new System.EventHandler(this.gimbalVideoPopOutToolStripMenuItem_Click);
            // 
            // showGaugesToolStripMenuItem
            // 
            this.showGaugesToolStripMenuItem.Name = "showGaugesToolStripMenuItem";
            resources.ApplyResources(this.showGaugesToolStripMenuItem, "showGaugesToolStripMenuItem");
            this.showGaugesToolStripMenuItem.Click += new System.EventHandler(this.showGaugesToolStripMenuItem_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // but_disablejoystick
            // 
            this.but_disablejoystick.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.but_disablejoystick.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.but_disablejoystick.ColorMouseDown = System.Drawing.Color.Empty;
            this.but_disablejoystick.ColorMouseOver = System.Drawing.Color.Empty;
            this.but_disablejoystick.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.but_disablejoystick, "but_disablejoystick");
            this.but_disablejoystick.Name = "but_disablejoystick";
            this.but_disablejoystick.TextColor = System.Drawing.Color.White;
            this.but_disablejoystick.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.but_disablejoystick.UseVisualStyleBackColor = true;
            this.but_disablejoystick.Click += new System.EventHandler(this.but_disablejoystick_Click);
            // 
            // Zoomlevel
            // 
            resources.ApplyResources(this.Zoomlevel, "Zoomlevel");
            this.Zoomlevel.DecimalPlaces = 1;
            this.Zoomlevel.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.Zoomlevel.Maximum = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.Zoomlevel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Zoomlevel.Name = "Zoomlevel";
            this.toolTip1.SetToolTip(this.Zoomlevel, resources.GetString("Zoomlevel.ToolTip"));
            this.Zoomlevel.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.Zoomlevel.ValueChanged += new System.EventHandler(this.Zoomlevel_ValueChanged);
            // 
            // distanceBar1
            // 
            resources.ApplyResources(this.distanceBar1, "distanceBar1");
            this.distanceBar1.BackColor = System.Drawing.Color.Transparent;
            this.distanceBar1.Name = "distanceBar1";
            this.distanceBar1.totaldist = 100F;
            this.distanceBar1.traveleddist = 0F;
            // 
            // TRK_zoom
            // 
            resources.ApplyResources(this.TRK_zoom, "TRK_zoom");
            this.TRK_zoom.LargeChange = 1F;
            this.TRK_zoom.Maximum = 24F;
            this.TRK_zoom.Minimum = 1F;
            this.TRK_zoom.Name = "TRK_zoom";
            this.TRK_zoom.SmallChange = 1F;
            this.TRK_zoom.TickFrequency = 1F;
            this.TRK_zoom.TickStyle = System.Windows.Forms.TickStyle.TopLeft;
            this.TRK_zoom.Value = 1F;
            this.TRK_zoom.Scroll += new System.EventHandler(this.TRK_zoom_Scroll);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.BackColor = System.Drawing.Color.Black;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Name = "label6";
            this.label6.Tag = "custom";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Green;
            this.label5.Name = "label5";
            this.label5.Tag = "custom";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label3.Name = "label3";
            this.label3.Tag = "custom";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Name = "label4";
            this.label4.Tag = "custom";
            // 
            // lbl_hdop
            // 
            resources.ApplyResources(this.lbl_hdop, "lbl_hdop");
            this.lbl_hdop.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSource1, "gpshdop", true, System.Windows.Forms.DataSourceUpdateMode.Never, null, "hdop: 0.0"));
            this.lbl_hdop.Name = "lbl_hdop";
            this.lbl_hdop.resize = true;
            this.toolTip1.SetToolTip(this.lbl_hdop, resources.GetString("lbl_hdop.ToolTip"));
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataSource = typeof(MissionPlanner.CurrentState);
            // 
            // lbl_sats
            // 
            resources.ApplyResources(this.lbl_sats, "lbl_sats");
            this.lbl_sats.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSource1, "satcount", true, System.Windows.Forms.DataSourceUpdateMode.Never, null, "Sats: 0"));
            this.lbl_sats.Name = "lbl_sats";
            this.lbl_sats.resize = true;
            this.toolTip1.SetToolTip(this.lbl_sats, resources.GetString("lbl_sats.ToolTip"));
            // 
            // gMapControl1
            // 
            this.gMapControl1.BackColor = System.Drawing.Color.Black;
            this.gMapControl1.Bearing = 0F;
            this.gMapControl1.CanDragMap = true;
            this.gMapControl1.ContextMenuStrip = this.contextMenuStripMap;
            resources.ApplyResources(this.gMapControl1, "gMapControl1");
            this.gMapControl1.EmptyTileColor = System.Drawing.Color.Gray;
            this.gMapControl1.GrayScaleMode = false;
            this.gMapControl1.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.gMapControl1.HoldInvalidation = false;
            this.gMapControl1.LevelsKeepInMemmory = 5;
            this.gMapControl1.MarkersEnabled = true;
            this.gMapControl1.MaxZoom = 24;
            this.gMapControl1.MinZoom = 0;
            this.gMapControl1.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionWithoutCenter;
            this.gMapControl1.Name = "gMapControl1";
            this.gMapControl1.NegativeMode = false;
            this.gMapControl1.PolygonsEnabled = true;
            this.gMapControl1.RetryLoadTile = 0;
            this.gMapControl1.RoutesEnabled = true;
            this.gMapControl1.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Fractional;
            this.gMapControl1.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.gMapControl1.ShowTileGridLines = false;
            this.gMapControl1.Zoom = 3D;
            this.gMapControl1.OnPositionChanged += new GMap.NET.PositionChanged(this.gMapControl1_OnPositionChanged);
            this.gMapControl1.Click += new System.EventHandler(this.gMapControl1_Click);
            this.gMapControl1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.gMapControl1_MouseDown);
            this.gMapControl1.MouseLeave += new System.EventHandler(this.gMapControl1_MouseLeave);
            this.gMapControl1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.gMapControl1_MouseMove);
            this.gMapControl1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.gMapControl1_MouseUp);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.coords1);
            this.panel1.Controls.Add(this.CHK_autopan);
            this.panel1.Controls.Add(this.CB_tuning);
            this.panel1.Name = "panel1";
            // 
            // coords1
            // 
            this.coords1.Alt = 0D;
            this.coords1.AltSource = "";
            this.coords1.AltUnit = "m";
            this.coords1.DataBindings.Add(new System.Windows.Forms.Binding("Alt", this.bindingSource1, "alt", true));
            this.coords1.DataBindings.Add(new System.Windows.Forms.Binding("Lat", this.bindingSource1, "lat", true));
            this.coords1.DataBindings.Add(new System.Windows.Forms.Binding("Lng", this.bindingSource1, "lng", true));
            this.coords1.Lat = 0D;
            this.coords1.Lng = 0D;
            resources.ApplyResources(this.coords1, "coords1");
            this.coords1.Name = "coords1";
            this.coords1.Vertical = false;
            // 
            // CHK_autopan
            // 
            resources.ApplyResources(this.CHK_autopan, "CHK_autopan");
            this.CHK_autopan.Checked = true;
            this.CHK_autopan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CHK_autopan.Name = "CHK_autopan";
            this.toolTip1.SetToolTip(this.CHK_autopan, resources.GetString("CHK_autopan.ToolTip"));
            this.CHK_autopan.UseVisualStyleBackColor = true;
            this.CHK_autopan.CheckedChanged += new System.EventHandler(this.CHK_autopan_CheckedChanged);
            // 
            // CB_tuning
            // 
            resources.ApplyResources(this.CB_tuning, "CB_tuning");
            this.CB_tuning.Name = "CB_tuning";
            this.toolTip1.SetToolTip(this.CB_tuning, resources.GetString("CB_tuning.ToolTip"));
            this.CB_tuning.UseVisualStyleBackColor = true;
            this.CB_tuning.CheckedChanged += new System.EventHandler(this.CB_tuning_CheckedChanged);
            // 
            // SubMainRight
            // 
            this.SubMainRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.SubMainRight, "SubMainRight");
            this.SubMainRight.Name = "SubMainRight";
            this.SubMainRight.Panel1Collapsed = true;
            // 
            // SubMainRight.Panel2
            // 
            this.SubMainRight.Panel2.ContextMenuStrip = this.contextMenuStripactionstab;
            this.SubMainRight.Panel2.Controls.Add(this.tabControlactions);
            this.SubMainRight.Panel2.Controls.Add(this.panel_persistent);
            // 
            // contextMenuStripactionstab
            // 
            this.contextMenuStripactionstab.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripactionstab.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.customizeToolStripMenuItem,
            this.multiLineToolStripMenuItem,
            this.addQuicktabToolStripMenuItem,
            this.addRemoveMessagesTabToolStripMenuItem});
            this.contextMenuStripactionstab.Name = "contextMenuStripactionstab";
            resources.ApplyResources(this.contextMenuStripactionstab, "contextMenuStripactionstab");
            // 
            // customizeToolStripMenuItem
            // 
            this.customizeToolStripMenuItem.Name = "customizeToolStripMenuItem";
            resources.ApplyResources(this.customizeToolStripMenuItem, "customizeToolStripMenuItem");
            this.customizeToolStripMenuItem.Click += new System.EventHandler(this.customizeToolStripMenuItem_Click);
            // 
            // multiLineToolStripMenuItem
            // 
            this.multiLineToolStripMenuItem.Name = "multiLineToolStripMenuItem";
            resources.ApplyResources(this.multiLineToolStripMenuItem, "multiLineToolStripMenuItem");
            this.multiLineToolStripMenuItem.Click += new System.EventHandler(this.multiLineToolStripMenuItem_Click);
            // 
            // addQuicktabToolStripMenuItem
            // 
            this.addQuicktabToolStripMenuItem.Name = "addQuicktabToolStripMenuItem";
            resources.ApplyResources(this.addQuicktabToolStripMenuItem, "addQuicktabToolStripMenuItem");
            this.addQuicktabToolStripMenuItem.Click += new System.EventHandler(this.addQuicktabToolStripMenuItem_Click);
            // 
            // addRemoveMessagesTabToolStripMenuItem
            // 
            this.addRemoveMessagesTabToolStripMenuItem.Name = "addRemoveMessagesTabToolStripMenuItem";
            resources.ApplyResources(this.addRemoveMessagesTabToolStripMenuItem, "addRemoveMessagesTabToolStripMenuItem");
            this.addRemoveMessagesTabToolStripMenuItem.Click += new System.EventHandler(this.addRemoveMessagesTabToolStripMenuItem_Click);
            // 
            // tabControlactions
            // 
            this.tabControlactions.ContextMenuStrip = this.contextMenuStripactionstab;
            this.tabControlactions.Controls.Add(this.tabQuick);
            this.tabControlactions.Controls.Add(this.tabDashboard);
            this.tabControlactions.Controls.Add(this.tabGauges);
            this.tabControlactions.Controls.Add(this.tabActions);
            this.tabControlactions.Controls.Add(this.tabPagemessages);
            this.tabControlactions.Controls.Add(this.tabActionsSimple);
            this.tabControlactions.Controls.Add(this.tabTransponder);
            this.tabControlactions.Controls.Add(this.tabStatus);
            this.tabControlactions.Controls.Add(this.tabServo);
            this.tabControlactions.Controls.Add(this.tabAuxFunction);
            this.tabControlactions.Controls.Add(this.tabScripts);
            this.tabControlactions.Controls.Add(this.tabPayload);
            this.tabControlactions.Controls.Add(this.tabTLogs);
            this.tabControlactions.Controls.Add(this.tablogbrowse);
            this.tabControlactions.Controls.Add(this.tabPage_Dynamics);
            this.tabControlactions.Controls.Add(this.tabPage_hud1);
            this.tabControlactions.Controls.Add(this.tabMapView);
            this.tabControlactions.Controls.Add(this.tabCamera);
            resources.ApplyResources(this.tabControlactions, "tabControlactions");
            this.tabControlactions.Name = "tabControlactions";
            this.tabControlactions.SelectedIndex = 0;
            this.tabControlactions.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tabControl1_DrawItem);
            this.tabControlactions.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabQuick
            // 
            resources.ApplyResources(this.tabQuick, "tabQuick");
            this.tabQuick.Controls.Add(this.tableLayoutPanelQuick);
            this.tabQuick.Name = "tabQuick";
            this.tabQuick.UseVisualStyleBackColor = true;
            this.tabQuick.Resize += new System.EventHandler(this.tabQuick_Resize);
            // 
            // tableLayoutPanelQuick
            // 
            resources.ApplyResources(this.tableLayoutPanelQuick, "tableLayoutPanelQuick");
            this.tableLayoutPanelQuick.Controls.Add(this.quickView6, 1, 2);
            this.tableLayoutPanelQuick.Controls.Add(this.quickView5, 0, 2);
            this.tableLayoutPanelQuick.Controls.Add(this.quickView4, 1, 1);
            this.tableLayoutPanelQuick.Controls.Add(this.quickView3, 0, 1);
            this.tableLayoutPanelQuick.Controls.Add(this.quickView2, 1, 0);
            this.tableLayoutPanelQuick.Controls.Add(this.quickView1, 0, 0);
            this.tableLayoutPanelQuick.Name = "tableLayoutPanelQuick";
            // 
            // quickView6
            // 
            this.quickView6.ContextMenuStrip = this.contextMenuStripQuickView;
            this.quickView6.DataBindings.Add(new System.Windows.Forms.Binding("number", this.bindingSourceQuickTab, "DistToHome", true));
            this.quickView6.desc = "DistToMAV";
            resources.ApplyResources(this.quickView6, "quickView6");
            this.quickView6.Name = "quickView6";
            this.quickView6.number = 0D;
            this.quickView6.numberColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(252)))));
            this.quickView6.numberColorBackup = System.Drawing.Color.Empty;
            this.quickView6.numberformat = "0.00";
            this.quickView6.DoubleClick += new System.EventHandler(this.quickView_DoubleClick);
            // 
            // contextMenuStripQuickView
            // 
            this.contextMenuStripQuickView.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripQuickView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setViewCountToolStripMenuItem,
            this.undockToolStripMenuItem});
            this.contextMenuStripQuickView.Name = "contextMenuStripQuickView";
            resources.ApplyResources(this.contextMenuStripQuickView, "contextMenuStripQuickView");
            // 
            // setViewCountToolStripMenuItem
            // 
            this.setViewCountToolStripMenuItem.Name = "setViewCountToolStripMenuItem";
            resources.ApplyResources(this.setViewCountToolStripMenuItem, "setViewCountToolStripMenuItem");
            this.setViewCountToolStripMenuItem.Click += new System.EventHandler(this.setViewCountToolStripMenuItem_Click);
            // 
            // undockToolStripMenuItem
            // 
            this.undockToolStripMenuItem.Name = "undockToolStripMenuItem";
            resources.ApplyResources(this.undockToolStripMenuItem, "undockToolStripMenuItem");
            this.undockToolStripMenuItem.Click += new System.EventHandler(this.undockDockToolStripMenuItem_Click);
            // 
            // bindingSourceQuickTab
            // 
            this.bindingSourceQuickTab.DataSource = typeof(MissionPlanner.CurrentState);
            // 
            // quickView5
            // 
            this.quickView5.ContextMenuStrip = this.contextMenuStripQuickView;
            this.quickView5.DataBindings.Add(new System.Windows.Forms.Binding("number", this.bindingSourceQuickTab, "verticalspeed", true));
            this.quickView5.desc = "verticalspeed";
            resources.ApplyResources(this.quickView5, "quickView5");
            this.quickView5.Name = "quickView5";
            this.quickView5.number = 0D;
            this.quickView5.numberColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(86)))));
            this.quickView5.numberColorBackup = System.Drawing.Color.Empty;
            this.quickView5.numberformat = "0.00";
            this.quickView5.DoubleClick += new System.EventHandler(this.quickView_DoubleClick);
            // 
            // quickView4
            // 
            this.quickView4.ContextMenuStrip = this.contextMenuStripQuickView;
            this.quickView4.DataBindings.Add(new System.Windows.Forms.Binding("number", this.bindingSourceQuickTab, "yaw", true));
            this.quickView4.desc = "yaw";
            resources.ApplyResources(this.quickView4, "quickView4");
            this.quickView4.Name = "quickView4";
            this.quickView4.number = 0D;
            this.quickView4.numberColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(255)))), ((int)(((byte)(83)))));
            this.quickView4.numberColorBackup = System.Drawing.Color.Empty;
            this.quickView4.numberformat = "0.00";
            this.quickView4.DoubleClick += new System.EventHandler(this.quickView_DoubleClick);
            // 
            // quickView3
            // 
            this.quickView3.ContextMenuStrip = this.contextMenuStripQuickView;
            this.quickView3.DataBindings.Add(new System.Windows.Forms.Binding("number", this.bindingSourceQuickTab, "wp_dist", true));
            this.quickView3.desc = "wp_dist";
            resources.ApplyResources(this.quickView3, "quickView3");
            this.quickView3.Name = "quickView3";
            this.quickView3.number = 0D;
            this.quickView3.numberColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(96)))), ((int)(((byte)(91)))));
            this.quickView3.numberColorBackup = System.Drawing.Color.Empty;
            this.quickView3.numberformat = "0.00";
            this.quickView3.DoubleClick += new System.EventHandler(this.quickView_DoubleClick);
            // 
            // quickView2
            // 
            this.quickView2.ContextMenuStrip = this.contextMenuStripQuickView;
            this.quickView2.DataBindings.Add(new System.Windows.Forms.Binding("number", this.bindingSourceQuickTab, "groundspeed", true));
            this.quickView2.desc = "groundspeed";
            resources.ApplyResources(this.quickView2, "quickView2");
            this.quickView2.Name = "quickView2";
            this.quickView2.number = 0D;
            this.quickView2.numberColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(132)))), ((int)(((byte)(46)))));
            this.quickView2.numberColorBackup = System.Drawing.Color.Empty;
            this.quickView2.numberformat = "0.00";
            this.quickView2.DoubleClick += new System.EventHandler(this.quickView_DoubleClick);
            // 
            // quickView1
            // 
            this.quickView1.ContextMenuStrip = this.contextMenuStripQuickView;
            this.quickView1.DataBindings.Add(new System.Windows.Forms.Binding("number", this.bindingSourceQuickTab, "alt", true));
            this.quickView1.desc = "alt";
            resources.ApplyResources(this.quickView1, "quickView1");
            this.quickView1.Name = "quickView1";
            this.quickView1.number = 0D;
            this.quickView1.numberColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(151)))), ((int)(((byte)(248)))));
            this.quickView1.numberColorBackup = System.Drawing.Color.Empty;
            this.quickView1.numberformat = "0.00";
            this.toolTip1.SetToolTip(this.quickView1, resources.GetString("quickView1.ToolTip"));
            this.quickView1.PaintSurface += new System.EventHandler<SkiaSharp.Views.Desktop.SKPaintSurfaceEventArgs>(this.quickView1_PaintSurface);
            this.quickView1.DoubleClick += new System.EventHandler(this.quickView_DoubleClick);
            // 
            // tabDashboard
            // 
            resources.ApplyResources(this.tabDashboard, "tabDashboard");
            this.tabDashboard.Controls.Add(this.dataGridViewDashboard);
            this.tabDashboard.Controls.Add(this.tableLayoutPanel4);
            this.tabDashboard.Controls.Add(this.dashboardMsgPanel);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.UseVisualStyleBackColor = true;
            // 
            // dataGridViewDashboard
            // 
            this.dataGridViewDashboard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewDashboard.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dataGridViewDashboard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDashboard.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCRAFT,
            this.colStatus,
            this.colMode,
            this.colBattery,
            this.colGPS,
            this.colMissionWPs,
            this.colArm,
            this.colPing});
            resources.ApplyResources(this.dataGridViewDashboard, "dataGridViewDashboard");
            this.dataGridViewDashboard.Name = "dataGridViewDashboard";
            this.dataGridViewDashboard.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewDashboard_CellClick);
            // 
            // colCRAFT
            // 
            resources.ApplyResources(this.colCRAFT, "colCRAFT");
            this.colCRAFT.Name = "colCRAFT";
            // 
            // colStatus
            // 
            resources.ApplyResources(this.colStatus, "colStatus");
            this.colStatus.Name = "colStatus";
            // 
            // colMode
            // 
            resources.ApplyResources(this.colMode, "colMode");
            this.colMode.Name = "colMode";
            // 
            // colBattery
            // 
            resources.ApplyResources(this.colBattery, "colBattery");
            this.colBattery.Name = "colBattery";
            // 
            // colGPS
            // 
            resources.ApplyResources(this.colGPS, "colGPS");
            this.colGPS.Name = "colGPS";
            // 
            // colMissionWPs
            // 
            resources.ApplyResources(this.colMissionWPs, "colMissionWPs");
            this.colMissionWPs.Name = "colMissionWPs";
            // 
            // colArm
            // 
            resources.ApplyResources(this.colArm, "colArm");
            this.colArm.Name = "colArm";
            // 
            // colPing
            // 
            resources.ApplyResources(this.colPing, "colPing");
            this.colPing.Name = "colPing";
            this.colPing.Text = "PING";
            this.colPing.UseColumnTextForButtonValue = true;
            // 
            // tableLayoutPanel4
            // 
            resources.ApplyResources(this.tableLayoutPanel4, "tableLayoutPanel4");
            this.tableLayoutPanel4.Controls.Add(this.lblConnectedVehicles, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.lblActiveVehicle, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.button1, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.lblArmedVehicles, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.but_ArmAll, 1, 0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            // 
            // lblConnectedVehicles
            // 
            resources.ApplyResources(this.lblConnectedVehicles, "lblConnectedVehicles");
            this.lblConnectedVehicles.Name = "lblConnectedVehicles";
            // 
            // lblActiveVehicle
            // 
            resources.ApplyResources(this.lblActiveVehicle, "lblActiveVehicle");
            this.lblActiveVehicle.Name = "lblActiveVehicle";
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.but_DisarmAll_Click);
            // 
            // lblArmedVehicles
            // 
            resources.ApplyResources(this.lblArmedVehicles, "lblArmedVehicles");
            this.lblArmedVehicles.Name = "lblArmedVehicles";
            // 
            // but_ArmAll
            // 
            resources.ApplyResources(this.but_ArmAll, "but_ArmAll");
            this.but_ArmAll.Name = "but_ArmAll";
            this.but_ArmAll.UseVisualStyleBackColor = true;
            this.but_ArmAll.Click += new System.EventHandler(this.but_ArmAll_Click);
            // 
            // dashboardMsgPanel
            // 
            resources.ApplyResources(this.dashboardMsgPanel, "dashboardMsgPanel");
            this.dashboardMsgPanel.Name = "dashboardMsgPanel";
            // 
            // tabGauges
            // 
            resources.ApplyResources(this.tabGauges, "tabGauges");
            this.tabGauges.Controls.Add(this.Galt2);
            this.tabGauges.Controls.Add(this.tableLayoutPanel_gaugeData);
            this.tabGauges.Controls.Add(this.G_engineTemp);
            this.tabGauges.Controls.Add(this.Gspeed);
            this.tabGauges.Controls.Add(this.G_batp);
            this.tabGauges.Controls.Add(this.G_waterflowTemp);
            this.tabGauges.Controls.Add(this.G_silencerTemp);
            this.tabGauges.Controls.Add(this.G_RPM);
            this.tabGauges.Controls.Add(this.G_SATCOM_curr);
            this.tabGauges.Controls.Add(this.Gheading);
            this.tabGauges.Controls.Add(this.Galt);
            this.tabGauges.Controls.Add(this.G_fuel);
            this.tabGauges.Name = "tabGauges";
            this.tabGauges.UseVisualStyleBackColor = true;
            this.tabGauges.DoubleClick += new System.EventHandler(this.tabGauges_DoubleClick);
            this.tabGauges.Resize += new System.EventHandler(this.tabPage1_Resize);
            // 
            // Galt2
            // 
            this.Galt2.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.Galt2, "Galt2");
            this.Galt2.BaseArcColor = System.Drawing.Color.Transparent;
            this.Galt2.BaseArcRadius = 60;
            this.Galt2.BaseArcStart = 270;
            this.Galt2.BaseArcSweep = 360;
            this.Galt2.BaseArcWidth = 2;
            this.Galt2.Cap_Idx = ((byte)(2));
            this.Galt2.CapColor = System.Drawing.Color.Black;
            this.Galt2.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.Galt2.CapFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Galt2.CapPosition = new System.Drawing.Point(10, 10);
            this.Galt2.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.Galt2.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(68, 85),
        new System.Drawing.Point(30, 55),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10)};
            this.Galt2.CapsText = new string[] {
        "Alt",
        "",
        "x1000",
        "",
        ""};
            this.Galt2.CapText = "x1000";
            this.Galt2.Center = new System.Drawing.Point(75, 75);
            this.Galt2.DataBindings.Add(new System.Windows.Forms.Binding("Value0", this.bindingSourceGaugesTab, "altd100", true));
            this.Galt2.DataBindings.Add(new System.Windows.Forms.Binding("Value1", this.bindingSourceGaugesTab, "altd1000", true));
            this.Galt2.DataBindings.Add(new System.Windows.Forms.Binding("Value2", this.bindingSourceGaugesTab, "targetaltd100", true));
            this.Galt2.MaxValue = 10000F;
            this.Galt2.MinValue = 0F;
            this.Galt2.Name = "Galt2";
            this.Galt2.Need_Idx = ((byte)(3));
            this.Galt2.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.Galt2.NeedleColor2 = System.Drawing.Color.White;
            this.Galt2.NeedleEnabled = false;
            this.Galt2.NeedleRadius = 80;
            this.Galt2.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.Galt2.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White};
            this.Galt2.NeedlesEnabled = new bool[] {
        true,
        true,
        true,
        false};
            this.Galt2.NeedlesRadius = new int[] {
        50,
        30,
        50,
        80};
            this.Galt2.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.Galt2.NeedlesWidth = new int[] {
        2,
        2,
        2,
        2};
            this.Galt2.NeedleType = 0;
            this.Galt2.NeedleWidth = 2;
            this.Galt2.Range_Idx = ((byte)(0));
            this.Galt2.RangeColor = System.Drawing.Color.LightGreen;
            this.Galt2.RangeEnabled = false;
            this.Galt2.RangeEndValue = 360F;
            this.Galt2.RangeInnerRadius = 1;
            this.Galt2.RangeOuterRadius = 60;
            this.Galt2.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.LightGreen,
        System.Drawing.Color.Red,
        System.Drawing.Color.Orange,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.Galt2.RangesEnabled = new bool[] {
        false,
        false,
        false,
        false,
        false};
            this.Galt2.RangesEndValue = new float[] {
        360F,
        200F,
        150F,
        0F,
        0F};
            this.Galt2.RangesInnerRadius = new int[] {
        1,
        1,
        1,
        70,
        70};
            this.Galt2.RangesOuterRadius = new int[] {
        60,
        60,
        60,
        80,
        80};
            this.Galt2.RangesStartValue = new float[] {
        0F,
        150F,
        75F,
        0F,
        0F};
            this.Galt2.RangeStartValue = 0F;
            this.Galt2.ScaleLinesInterColor = System.Drawing.Color.White;
            this.Galt2.ScaleLinesInterInnerRadius = 52;
            this.Galt2.ScaleLinesInterOuterRadius = 60;
            this.Galt2.ScaleLinesInterWidth = 1;
            this.Galt2.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.Galt2.ScaleLinesMajorInnerRadius = 50;
            this.Galt2.ScaleLinesMajorOuterRadius = 60;
            this.Galt2.ScaleLinesMajorStepValue = 1000F;
            this.Galt2.ScaleLinesMajorWidth = 2;
            this.Galt2.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.Galt2.ScaleLinesMinorInnerRadius = 55;
            this.Galt2.ScaleLinesMinorNumOf = 9;
            this.Galt2.ScaleLinesMinorOuterRadius = 60;
            this.Galt2.ScaleLinesMinorWidth = 1;
            this.Galt2.ScaleNumbersColor = System.Drawing.Color.White;
            this.Galt2.ScaleNumbersFormat = "";
            this.Galt2.ScaleNumbersRadius = 42;
            this.Galt2.ScaleNumbersRotation = 0;
            this.Galt2.ScaleNumbersStartScaleLine = 1;
            this.Galt2.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.Galt2, resources.GetString("Galt2.ToolTip"));
            this.Galt2.Value = 0F;
            this.Galt2.Value0 = 0F;
            this.Galt2.Value1 = 0F;
            this.Galt2.Value2 = 0F;
            this.Galt2.Value3 = 0F;
            // 
            // bindingSourceGaugesTab
            // 
            this.bindingSourceGaugesTab.DataSource = typeof(MissionPlanner.CurrentState);
            // 
            // tableLayoutPanel_gaugeData
            // 
            resources.ApplyResources(this.tableLayoutPanel_gaugeData, "tableLayoutPanel_gaugeData");
            this.tableLayoutPanel_gaugeData.Controls.Add(this.btnCH7_high, 6, 2);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.btn_LED_ON, 2, 3);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.btnCH7_low, 5, 2);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lbl_disttowp, 5, 3);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.btn_LED_OFF, 1, 3);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lblSATStatus, 5, 1);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lblRFStatus, 5, 0);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lblGPS2, 3, 3);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lbl_EngineRuntime, 4, 3);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lbl_signalStrength, 4, 1);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lbl_distTraveled, 4, 2);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lblGPS, 3, 2);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lbl_Mode, 3, 1);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lbl_EngineSts, 4, 0);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lbl_LeakSts, 3, 0);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lbl_Connected, 0, 3);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.BUT_ARM, 1, 0);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.CMB_setwp, 0, 2);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.BUT_setwp, 1, 2);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.CMB_modes, 0, 1);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.BUT_setmode, 1, 1);
            this.tableLayoutPanel_gaugeData.Controls.Add(this.lbl_ARM, 0, 0);
            this.tableLayoutPanel_gaugeData.Name = "tableLayoutPanel_gaugeData";
            // 
            // btnCH7_high
            // 
            this.btnCH7_high.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btnCH7_high.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btnCH7_high.ColorMouseDown = System.Drawing.Color.Empty;
            this.btnCH7_high.ColorMouseOver = System.Drawing.Color.Empty;
            this.btnCH7_high.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.btnCH7_high, "btnCH7_high");
            this.btnCH7_high.Name = "btnCH7_high";
            this.btnCH7_high.TextColor = System.Drawing.Color.White;
            this.btnCH7_high.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.btnCH7_high, resources.GetString("btnCH7_high.ToolTip"));
            this.btnCH7_high.UseVisualStyleBackColor = true;
            this.btnCH7_high.Click += new System.EventHandler(this.btnCH7_high_Click);
            // 
            // btn_LED_ON
            // 
            this.btn_LED_ON.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btn_LED_ON.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btn_LED_ON.ColorMouseDown = System.Drawing.Color.Empty;
            this.btn_LED_ON.ColorMouseOver = System.Drawing.Color.Empty;
            this.btn_LED_ON.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.btn_LED_ON, "btn_LED_ON");
            this.btn_LED_ON.Name = "btn_LED_ON";
            this.btn_LED_ON.TextColor = System.Drawing.Color.White;
            this.btn_LED_ON.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.btn_LED_ON, resources.GetString("btn_LED_ON.ToolTip"));
            this.btn_LED_ON.UseVisualStyleBackColor = true;
            this.btn_LED_ON.Click += new System.EventHandler(this.btn_LED_ON_Click);
            // 
            // btnCH7_low
            // 
            this.btnCH7_low.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btnCH7_low.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btnCH7_low.ColorMouseDown = System.Drawing.Color.Empty;
            this.btnCH7_low.ColorMouseOver = System.Drawing.Color.Empty;
            this.btnCH7_low.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.btnCH7_low, "btnCH7_low");
            this.btnCH7_low.Name = "btnCH7_low";
            this.btnCH7_low.TextColor = System.Drawing.Color.White;
            this.btnCH7_low.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.btnCH7_low, resources.GetString("btnCH7_low.ToolTip"));
            this.btnCH7_low.UseVisualStyleBackColor = true;
            this.btnCH7_low.Click += new System.EventHandler(this.btnCH7_low_Click);
            // 
            // lbl_disttowp
            // 
            resources.ApplyResources(this.lbl_disttowp, "lbl_disttowp");
            this.lbl_disttowp.BackColor = System.Drawing.Color.Gray;
            this.tableLayoutPanel_gaugeData.SetColumnSpan(this.lbl_disttowp, 2);
            this.lbl_disttowp.ForeColor = System.Drawing.Color.White;
            this.lbl_disttowp.Name = "lbl_disttowp";
            // 
            // btn_LED_OFF
            // 
            this.btn_LED_OFF.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btn_LED_OFF.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.btn_LED_OFF.ColorMouseDown = System.Drawing.Color.Empty;
            this.btn_LED_OFF.ColorMouseOver = System.Drawing.Color.Empty;
            this.btn_LED_OFF.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.btn_LED_OFF, "btn_LED_OFF");
            this.btn_LED_OFF.Name = "btn_LED_OFF";
            this.btn_LED_OFF.TextColor = System.Drawing.Color.White;
            this.btn_LED_OFF.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.btn_LED_OFF, resources.GetString("btn_LED_OFF.ToolTip"));
            this.btn_LED_OFF.UseVisualStyleBackColor = true;
            this.btn_LED_OFF.Click += new System.EventHandler(this.btn_LED_OFF_Click);
            // 
            // lblSATStatus
            // 
            resources.ApplyResources(this.lblSATStatus, "lblSATStatus");
            this.lblSATStatus.BackColor = System.Drawing.Color.Gray;
            this.tableLayoutPanel_gaugeData.SetColumnSpan(this.lblSATStatus, 2);
            this.lblSATStatus.ForeColor = System.Drawing.Color.White;
            this.lblSATStatus.Name = "lblSATStatus";
            // 
            // lblRFStatus
            // 
            resources.ApplyResources(this.lblRFStatus, "lblRFStatus");
            this.lblRFStatus.BackColor = System.Drawing.Color.Gray;
            this.tableLayoutPanel_gaugeData.SetColumnSpan(this.lblRFStatus, 2);
            this.lblRFStatus.ForeColor = System.Drawing.Color.White;
            this.lblRFStatus.Name = "lblRFStatus";
            // 
            // lblGPS2
            // 
            resources.ApplyResources(this.lblGPS2, "lblGPS2");
            this.lblGPS2.BackColor = System.Drawing.Color.Gray;
            this.lblGPS2.ForeColor = System.Drawing.Color.White;
            this.lblGPS2.Name = "lblGPS2";
            // 
            // lbl_EngineRuntime
            // 
            resources.ApplyResources(this.lbl_EngineRuntime, "lbl_EngineRuntime");
            this.lbl_EngineRuntime.BackColor = System.Drawing.Color.Gray;
            this.lbl_EngineRuntime.ForeColor = System.Drawing.Color.White;
            this.lbl_EngineRuntime.Name = "lbl_EngineRuntime";
            // 
            // lbl_signalStrength
            // 
            resources.ApplyResources(this.lbl_signalStrength, "lbl_signalStrength");
            this.lbl_signalStrength.BackColor = System.Drawing.Color.Gray;
            this.lbl_signalStrength.ForeColor = System.Drawing.Color.White;
            this.lbl_signalStrength.Name = "lbl_signalStrength";
            // 
            // lbl_distTraveled
            // 
            resources.ApplyResources(this.lbl_distTraveled, "lbl_distTraveled");
            this.lbl_distTraveled.BackColor = System.Drawing.Color.Gray;
            this.lbl_distTraveled.ForeColor = System.Drawing.Color.White;
            this.lbl_distTraveled.Name = "lbl_distTraveled";
            // 
            // lblGPS
            // 
            resources.ApplyResources(this.lblGPS, "lblGPS");
            this.lblGPS.BackColor = System.Drawing.Color.Gray;
            this.lblGPS.ForeColor = System.Drawing.Color.White;
            this.lblGPS.Name = "lblGPS";
            // 
            // lbl_Mode
            // 
            resources.ApplyResources(this.lbl_Mode, "lbl_Mode");
            this.lbl_Mode.BackColor = System.Drawing.Color.Gray;
            this.lbl_Mode.ForeColor = System.Drawing.Color.White;
            this.lbl_Mode.Name = "lbl_Mode";
            // 
            // lbl_EngineSts
            // 
            resources.ApplyResources(this.lbl_EngineSts, "lbl_EngineSts");
            this.lbl_EngineSts.BackColor = System.Drawing.Color.Gray;
            this.lbl_EngineSts.ForeColor = System.Drawing.Color.White;
            this.lbl_EngineSts.Name = "lbl_EngineSts";
            // 
            // lbl_LeakSts
            // 
            resources.ApplyResources(this.lbl_LeakSts, "lbl_LeakSts");
            this.lbl_LeakSts.BackColor = System.Drawing.Color.Gray;
            this.lbl_LeakSts.ForeColor = System.Drawing.Color.White;
            this.lbl_LeakSts.Name = "lbl_LeakSts";
            // 
            // lbl_Connected
            // 
            resources.ApplyResources(this.lbl_Connected, "lbl_Connected");
            this.lbl_Connected.BackColor = System.Drawing.Color.Gray;
            this.lbl_Connected.ForeColor = System.Drawing.Color.White;
            this.lbl_Connected.Name = "lbl_Connected";
            // 
            // BUT_ARM
            // 
            this.BUT_ARM.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_ARM.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_ARM.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_ARM.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_ARM.ColorNotEnabled = System.Drawing.Color.Empty;
            this.tableLayoutPanel_gaugeData.SetColumnSpan(this.BUT_ARM, 2);
            resources.ApplyResources(this.BUT_ARM, "BUT_ARM");
            this.BUT_ARM.Name = "BUT_ARM";
            this.BUT_ARM.TextColor = System.Drawing.Color.White;
            this.BUT_ARM.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_ARM, resources.GetString("BUT_ARM.ToolTip"));
            this.BUT_ARM.UseVisualStyleBackColor = true;
            this.BUT_ARM.Click += new System.EventHandler(this.BUT_ARM_Click);
            // 
            // CMB_setwp
            // 
            resources.ApplyResources(this.CMB_setwp, "CMB_setwp");
            this.CMB_setwp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CMB_setwp.DropDownWidth = 150;
            this.CMB_setwp.FormattingEnabled = true;
            this.CMB_setwp.Items.AddRange(new object[] {
            resources.GetString("CMB_setwp.Items")});
            this.CMB_setwp.Name = "CMB_setwp";
            // 
            // BUT_setwp
            // 
            this.BUT_setwp.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_setwp.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_setwp.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_setwp.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_setwp.ColorNotEnabled = System.Drawing.Color.Empty;
            this.tableLayoutPanel_gaugeData.SetColumnSpan(this.BUT_setwp, 2);
            resources.ApplyResources(this.BUT_setwp, "BUT_setwp");
            this.BUT_setwp.Name = "BUT_setwp";
            this.BUT_setwp.TextColor = System.Drawing.Color.White;
            this.BUT_setwp.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_setwp, resources.GetString("BUT_setwp.ToolTip"));
            this.BUT_setwp.UseVisualStyleBackColor = true;
            this.BUT_setwp.Click += new System.EventHandler(this.BUT_setwp_Click);
            // 
            // CMB_modes
            // 
            resources.ApplyResources(this.CMB_modes, "CMB_modes");
            this.CMB_modes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CMB_modes.DropDownWidth = 150;
            this.CMB_modes.FormattingEnabled = true;
            this.CMB_modes.Name = "CMB_modes";
            // 
            // BUT_setmode
            // 
            this.BUT_setmode.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_setmode.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_setmode.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_setmode.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_setmode.ColorNotEnabled = System.Drawing.Color.Empty;
            this.tableLayoutPanel_gaugeData.SetColumnSpan(this.BUT_setmode, 2);
            resources.ApplyResources(this.BUT_setmode, "BUT_setmode");
            this.BUT_setmode.Name = "BUT_setmode";
            this.BUT_setmode.TextColor = System.Drawing.Color.White;
            this.BUT_setmode.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_setmode, resources.GetString("BUT_setmode.ToolTip"));
            this.BUT_setmode.UseVisualStyleBackColor = true;
            this.BUT_setmode.Click += new System.EventHandler(this.BUT_setmode_Click);
            // 
            // lbl_ARM
            // 
            resources.ApplyResources(this.lbl_ARM, "lbl_ARM");
            this.lbl_ARM.BackColor = System.Drawing.Color.Red;
            this.lbl_ARM.ForeColor = System.Drawing.Color.White;
            this.lbl_ARM.Name = "lbl_ARM";
            // 
            // G_engineTemp
            // 
            this.G_engineTemp.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.G_engineTemp, "G_engineTemp");
            this.G_engineTemp.BaseArcColor = System.Drawing.Color.Transparent;
            this.G_engineTemp.BaseArcRadius = 70;
            this.G_engineTemp.BaseArcStart = 135;
            this.G_engineTemp.BaseArcSweep = 270;
            this.G_engineTemp.BaseArcWidth = 2;
            this.G_engineTemp.Cap_Idx = ((byte)(1));
            this.G_engineTemp.CapColor = System.Drawing.Color.Lime;
            this.G_engineTemp.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Lime,
        System.Drawing.Color.Gray,
        System.Drawing.Color.White,
        System.Drawing.Color.White};
            this.G_engineTemp.CapFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.G_engineTemp.CapPosition = new System.Drawing.Point(69, 85);
            this.G_engineTemp.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 5F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.G_engineTemp.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(58, 103),
        new System.Drawing.Point(69, 85),
        new System.Drawing.Point(70, 112),
        new System.Drawing.Point(20, 10),
        new System.Drawing.Point(30, 10)};
            this.G_engineTemp.CapsText = new string[] {
        "EngTemp",
        "0",
        "(°C)",
        "",
        ""};
            this.G_engineTemp.CapText = "0";
            this.G_engineTemp.Center = new System.Drawing.Point(75, 75);
            this.G_engineTemp.MaxValue = 120F;
            this.G_engineTemp.MinValue = 0F;
            this.G_engineTemp.Name = "G_engineTemp";
            this.G_engineTemp.Need_Idx = ((byte)(3));
            this.G_engineTemp.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.G_engineTemp.NeedleColor2 = System.Drawing.Color.Brown;
            this.G_engineTemp.NeedleEnabled = false;
            this.G_engineTemp.NeedleRadius = 70;
            this.G_engineTemp.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Blue,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.G_engineTemp.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.Brown};
            this.G_engineTemp.NeedlesEnabled = new bool[] {
        true,
        true,
        false,
        false};
            this.G_engineTemp.NeedlesRadius = new int[] {
        50,
        50,
        70,
        70};
            this.G_engineTemp.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.G_engineTemp.NeedlesWidth = new int[] {
        2,
        1,
        2,
        2};
            this.G_engineTemp.NeedleType = 0;
            this.G_engineTemp.NeedleWidth = 2;
            this.G_engineTemp.Range_Idx = ((byte)(2));
            this.G_engineTemp.RangeColor = System.Drawing.Color.Orange;
            this.G_engineTemp.RangeEnabled = false;
            this.G_engineTemp.RangeEndValue = 50F;
            this.G_engineTemp.RangeInnerRadius = 1;
            this.G_engineTemp.RangeOuterRadius = 70;
            this.G_engineTemp.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.Red,
        System.Drawing.Color.Red,
        System.Drawing.Color.Orange,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.G_engineTemp.RangesEnabled = new bool[] {
        true,
        false,
        false,
        false,
        false};
            this.G_engineTemp.RangesEndValue = new float[] {
        120F,
        60F,
        50F,
        0F,
        0F};
            this.G_engineTemp.RangesInnerRadius = new int[] {
        55,
        1,
        1,
        70,
        70};
            this.G_engineTemp.RangesOuterRadius = new int[] {
        60,
        70,
        70,
        80,
        80};
            this.G_engineTemp.RangesStartValue = new float[] {
        90F,
        0F,
        35F,
        0F,
        0F};
            this.G_engineTemp.RangeStartValue = 35F;
            this.G_engineTemp.ScaleLinesInterColor = System.Drawing.Color.White;
            this.G_engineTemp.ScaleLinesInterInnerRadius = 52;
            this.G_engineTemp.ScaleLinesInterOuterRadius = 60;
            this.G_engineTemp.ScaleLinesInterWidth = 1;
            this.G_engineTemp.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.G_engineTemp.ScaleLinesMajorInnerRadius = 50;
            this.G_engineTemp.ScaleLinesMajorOuterRadius = 60;
            this.G_engineTemp.ScaleLinesMajorStepValue = 15F;
            this.G_engineTemp.ScaleLinesMajorWidth = 2;
            this.G_engineTemp.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.G_engineTemp.ScaleLinesMinorInnerRadius = 55;
            this.G_engineTemp.ScaleLinesMinorNumOf = 9;
            this.G_engineTemp.ScaleLinesMinorOuterRadius = 60;
            this.G_engineTemp.ScaleLinesMinorWidth = 1;
            this.G_engineTemp.ScaleNumbersColor = System.Drawing.Color.White;
            this.G_engineTemp.ScaleNumbersFormat = null;
            this.G_engineTemp.ScaleNumbersRadius = 42;
            this.G_engineTemp.ScaleNumbersRotation = 0;
            this.G_engineTemp.ScaleNumbersStartScaleLine = 1;
            this.G_engineTemp.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.G_engineTemp, resources.GetString("G_engineTemp.ToolTip"));
            this.G_engineTemp.Value = 0F;
            this.G_engineTemp.Value0 = 0F;
            this.G_engineTemp.Value1 = 0F;
            this.G_engineTemp.Value2 = 0F;
            this.G_engineTemp.Value3 = 0F;
            // 
            // Gspeed
            // 
            this.Gspeed.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.Gspeed, "Gspeed");
            this.Gspeed.BaseArcColor = System.Drawing.Color.Transparent;
            this.Gspeed.BaseArcRadius = 70;
            this.Gspeed.BaseArcStart = 135;
            this.Gspeed.BaseArcSweep = 270;
            this.Gspeed.BaseArcWidth = 2;
            this.Gspeed.Cap_Idx = ((byte)(1));
            this.Gspeed.CapColor = System.Drawing.Color.Lime;
            this.Gspeed.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Lime,
        System.Drawing.Color.Gray,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.Gspeed.CapFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.Gspeed.CapPosition = new System.Drawing.Point(74, 85);
            this.Gspeed.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 5F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.Gspeed.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(63, 103),
        new System.Drawing.Point(74, 85),
        new System.Drawing.Point(67, 113),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10)};
            this.Gspeed.CapsText = new string[] {
        "Speed",
        "0",
        "(kts)",
        "",
        ""};
            this.Gspeed.CapText = "0";
            this.Gspeed.Center = new System.Drawing.Point(75, 75);
            this.Gspeed.MaxValue = 25F;
            this.Gspeed.MinValue = 0F;
            this.Gspeed.Name = "Gspeed";
            this.Gspeed.Need_Idx = ((byte)(3));
            this.Gspeed.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.Gspeed.NeedleColor2 = System.Drawing.Color.Brown;
            this.Gspeed.NeedleEnabled = false;
            this.Gspeed.NeedleRadius = 70;
            this.Gspeed.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Blue,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.Gspeed.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.Brown};
            this.Gspeed.NeedlesEnabled = new bool[] {
        true,
        true,
        false,
        false};
            this.Gspeed.NeedlesRadius = new int[] {
        50,
        50,
        70,
        70};
            this.Gspeed.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.Gspeed.NeedlesWidth = new int[] {
        2,
        1,
        2,
        2};
            this.Gspeed.NeedleType = 0;
            this.Gspeed.NeedleWidth = 2;
            this.Gspeed.Range_Idx = ((byte)(2));
            this.Gspeed.RangeColor = System.Drawing.Color.Red;
            this.Gspeed.RangeEnabled = false;
            this.Gspeed.RangeEndValue = 60F;
            this.Gspeed.RangeInnerRadius = 55;
            this.Gspeed.RangeOuterRadius = 60;
            this.Gspeed.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.LightGreen,
        System.Drawing.Color.Orange,
        System.Drawing.Color.Red,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.Gspeed.RangesEnabled = new bool[] {
        false,
        false,
        false,
        false,
        false};
            this.Gspeed.RangesEndValue = new float[] {
        40F,
        55F,
        60F,
        0F,
        0F};
            this.Gspeed.RangesInnerRadius = new int[] {
        55,
        55,
        55,
        70,
        70};
            this.Gspeed.RangesOuterRadius = new int[] {
        60,
        60,
        60,
        80,
        80};
            this.Gspeed.RangesStartValue = new float[] {
        0F,
        40F,
        55F,
        0F,
        0F};
            this.Gspeed.RangeStartValue = 55F;
            this.Gspeed.ScaleLinesInterColor = System.Drawing.Color.White;
            this.Gspeed.ScaleLinesInterInnerRadius = 52;
            this.Gspeed.ScaleLinesInterOuterRadius = 60;
            this.Gspeed.ScaleLinesInterWidth = 1;
            this.Gspeed.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.Gspeed.ScaleLinesMajorInnerRadius = 50;
            this.Gspeed.ScaleLinesMajorOuterRadius = 60;
            this.Gspeed.ScaleLinesMajorStepValue = 5F;
            this.Gspeed.ScaleLinesMajorWidth = 2;
            this.Gspeed.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.Gspeed.ScaleLinesMinorInnerRadius = 55;
            this.Gspeed.ScaleLinesMinorNumOf = 9;
            this.Gspeed.ScaleLinesMinorOuterRadius = 60;
            this.Gspeed.ScaleLinesMinorWidth = 1;
            this.Gspeed.ScaleNumbersColor = System.Drawing.Color.White;
            this.Gspeed.ScaleNumbersFormat = null;
            this.Gspeed.ScaleNumbersRadius = 42;
            this.Gspeed.ScaleNumbersRotation = 0;
            this.Gspeed.ScaleNumbersStartScaleLine = 1;
            this.Gspeed.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.Gspeed, resources.GetString("Gspeed.ToolTip"));
            this.Gspeed.Value = 0F;
            this.Gspeed.Value0 = 0F;
            this.Gspeed.Value1 = 0F;
            this.Gspeed.Value2 = 0F;
            this.Gspeed.Value3 = 0F;
            this.Gspeed.DoubleClick += new System.EventHandler(this.Gspeed_DoubleClick);
            // 
            // G_batp
            // 
            this.G_batp.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.G_batp, "G_batp");
            this.G_batp.BaseArcColor = System.Drawing.Color.Transparent;
            this.G_batp.BaseArcRadius = 70;
            this.G_batp.BaseArcStart = 135;
            this.G_batp.BaseArcSweep = 270;
            this.G_batp.BaseArcWidth = 2;
            this.G_batp.Cap_Idx = ((byte)(1));
            this.G_batp.CapColor = System.Drawing.Color.Red;
            this.G_batp.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Red,
        System.Drawing.Color.Gray,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.G_batp.CapFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.G_batp.CapPosition = new System.Drawing.Point(65, 85);
            this.G_batp.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.G_batp.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(60, 103),
        new System.Drawing.Point(65, 85),
        new System.Drawing.Point(67, 112),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10)};
            this.G_batp.CapsText = new string[] {
        "Battery",
        "0.00%",
        "",
        "",
        ""};
            this.G_batp.CapText = "0.00%";
            this.G_batp.Center = new System.Drawing.Point(75, 75);
            this.G_batp.MaxValue = 100F;
            this.G_batp.MinValue = 0F;
            this.G_batp.Name = "G_batp";
            this.G_batp.Need_Idx = ((byte)(3));
            this.G_batp.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.G_batp.NeedleColor2 = System.Drawing.Color.Brown;
            this.G_batp.NeedleEnabled = false;
            this.G_batp.NeedleRadius = 70;
            this.G_batp.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Blue,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.G_batp.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.Brown};
            this.G_batp.NeedlesEnabled = new bool[] {
        true,
        true,
        false,
        false};
            this.G_batp.NeedlesRadius = new int[] {
        50,
        50,
        70,
        70};
            this.G_batp.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.G_batp.NeedlesWidth = new int[] {
        2,
        1,
        2,
        2};
            this.G_batp.NeedleType = 0;
            this.G_batp.NeedleWidth = 2;
            this.G_batp.Range_Idx = ((byte)(2));
            this.G_batp.RangeColor = System.Drawing.Color.Lime;
            this.G_batp.RangeEnabled = true;
            this.G_batp.RangeEndValue = 100F;
            this.G_batp.RangeInnerRadius = 55;
            this.G_batp.RangeOuterRadius = 60;
            this.G_batp.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.Red,
        System.Drawing.Color.Orange,
        System.Drawing.Color.Lime,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.G_batp.RangesEnabled = new bool[] {
        true,
        true,
        true,
        false,
        false};
            this.G_batp.RangesEndValue = new float[] {
        30F,
        70F,
        100F,
        0F,
        0F};
            this.G_batp.RangesInnerRadius = new int[] {
        55,
        55,
        55,
        70,
        70};
            this.G_batp.RangesOuterRadius = new int[] {
        60,
        60,
        60,
        80,
        80};
            this.G_batp.RangesStartValue = new float[] {
        0F,
        30F,
        70F,
        0F,
        0F};
            this.G_batp.RangeStartValue = 70F;
            this.G_batp.ScaleLinesInterColor = System.Drawing.Color.White;
            this.G_batp.ScaleLinesInterInnerRadius = 52;
            this.G_batp.ScaleLinesInterOuterRadius = 60;
            this.G_batp.ScaleLinesInterWidth = 1;
            this.G_batp.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.G_batp.ScaleLinesMajorInnerRadius = 50;
            this.G_batp.ScaleLinesMajorOuterRadius = 60;
            this.G_batp.ScaleLinesMajorStepValue = 10F;
            this.G_batp.ScaleLinesMajorWidth = 2;
            this.G_batp.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.G_batp.ScaleLinesMinorInnerRadius = 55;
            this.G_batp.ScaleLinesMinorNumOf = 9;
            this.G_batp.ScaleLinesMinorOuterRadius = 60;
            this.G_batp.ScaleLinesMinorWidth = 1;
            this.G_batp.ScaleNumbersColor = System.Drawing.Color.White;
            this.G_batp.ScaleNumbersFormat = null;
            this.G_batp.ScaleNumbersRadius = 42;
            this.G_batp.ScaleNumbersRotation = 0;
            this.G_batp.ScaleNumbersStartScaleLine = 1;
            this.G_batp.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.G_batp, resources.GetString("G_batp.ToolTip"));
            this.G_batp.Value = 0F;
            this.G_batp.Value0 = 0F;
            this.G_batp.Value1 = 0F;
            this.G_batp.Value2 = 0F;
            this.G_batp.Value3 = 0F;
            // 
            // G_waterflowTemp
            // 
            this.G_waterflowTemp.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.G_waterflowTemp, "G_waterflowTemp");
            this.G_waterflowTemp.BaseArcColor = System.Drawing.Color.Transparent;
            this.G_waterflowTemp.BaseArcRadius = 70;
            this.G_waterflowTemp.BaseArcStart = 135;
            this.G_waterflowTemp.BaseArcSweep = 270;
            this.G_waterflowTemp.BaseArcWidth = 2;
            this.G_waterflowTemp.Cap_Idx = ((byte)(1));
            this.G_waterflowTemp.CapColor = System.Drawing.Color.Lime;
            this.G_waterflowTemp.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Lime,
        System.Drawing.Color.Gray,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.G_waterflowTemp.CapFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.G_waterflowTemp.CapPosition = new System.Drawing.Point(70, 85);
            this.G_waterflowTemp.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 5F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.G_waterflowTemp.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(58, 103),
        new System.Drawing.Point(70, 85),
        new System.Drawing.Point(70, 112),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10)};
            this.G_waterflowTemp.CapsText = new string[] {
        "WF Temp",
        "0",
        "(°C)",
        "",
        ""};
            this.G_waterflowTemp.CapText = "0";
            this.G_waterflowTemp.Center = new System.Drawing.Point(75, 75);
            this.G_waterflowTemp.MaxValue = 100F;
            this.G_waterflowTemp.MinValue = 0F;
            this.G_waterflowTemp.Name = "G_waterflowTemp";
            this.G_waterflowTemp.Need_Idx = ((byte)(3));
            this.G_waterflowTemp.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.G_waterflowTemp.NeedleColor2 = System.Drawing.Color.Brown;
            this.G_waterflowTemp.NeedleEnabled = false;
            this.G_waterflowTemp.NeedleRadius = 70;
            this.G_waterflowTemp.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Blue,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.G_waterflowTemp.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.Brown};
            this.G_waterflowTemp.NeedlesEnabled = new bool[] {
        true,
        true,
        false,
        false};
            this.G_waterflowTemp.NeedlesRadius = new int[] {
        50,
        50,
        70,
        70};
            this.G_waterflowTemp.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.G_waterflowTemp.NeedlesWidth = new int[] {
        2,
        1,
        2,
        2};
            this.G_waterflowTemp.NeedleType = 0;
            this.G_waterflowTemp.NeedleWidth = 2;
            this.G_waterflowTemp.Range_Idx = ((byte)(2));
            this.G_waterflowTemp.RangeColor = System.Drawing.Color.Lime;
            this.G_waterflowTemp.RangeEnabled = true;
            this.G_waterflowTemp.RangeEndValue = 0F;
            this.G_waterflowTemp.RangeInnerRadius = 55;
            this.G_waterflowTemp.RangeOuterRadius = 60;
            this.G_waterflowTemp.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.Red,
        System.Drawing.Color.Orange,
        System.Drawing.Color.Lime,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.G_waterflowTemp.RangesEnabled = new bool[] {
        true,
        true,
        true,
        false,
        false};
            this.G_waterflowTemp.RangesEndValue = new float[] {
        100F,
        0F,
        0F,
        0F,
        0F};
            this.G_waterflowTemp.RangesInnerRadius = new int[] {
        55,
        55,
        55,
        70,
        70};
            this.G_waterflowTemp.RangesOuterRadius = new int[] {
        60,
        60,
        60,
        80,
        80};
            this.G_waterflowTemp.RangesStartValue = new float[] {
        70F,
        0F,
        0F,
        0F,
        0F};
            this.G_waterflowTemp.RangeStartValue = 0F;
            this.G_waterflowTemp.ScaleLinesInterColor = System.Drawing.Color.White;
            this.G_waterflowTemp.ScaleLinesInterInnerRadius = 52;
            this.G_waterflowTemp.ScaleLinesInterOuterRadius = 60;
            this.G_waterflowTemp.ScaleLinesInterWidth = 1;
            this.G_waterflowTemp.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.G_waterflowTemp.ScaleLinesMajorInnerRadius = 50;
            this.G_waterflowTemp.ScaleLinesMajorOuterRadius = 60;
            this.G_waterflowTemp.ScaleLinesMajorStepValue = 10F;
            this.G_waterflowTemp.ScaleLinesMajorWidth = 2;
            this.G_waterflowTemp.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.G_waterflowTemp.ScaleLinesMinorInnerRadius = 55;
            this.G_waterflowTemp.ScaleLinesMinorNumOf = 9;
            this.G_waterflowTemp.ScaleLinesMinorOuterRadius = 60;
            this.G_waterflowTemp.ScaleLinesMinorWidth = 1;
            this.G_waterflowTemp.ScaleNumbersColor = System.Drawing.Color.White;
            this.G_waterflowTemp.ScaleNumbersFormat = null;
            this.G_waterflowTemp.ScaleNumbersRadius = 42;
            this.G_waterflowTemp.ScaleNumbersRotation = 0;
            this.G_waterflowTemp.ScaleNumbersStartScaleLine = 1;
            this.G_waterflowTemp.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.G_waterflowTemp, resources.GetString("G_waterflowTemp.ToolTip"));
            this.G_waterflowTemp.Value = 0F;
            this.G_waterflowTemp.Value0 = 0F;
            this.G_waterflowTemp.Value1 = 0F;
            this.G_waterflowTemp.Value2 = 0F;
            this.G_waterflowTemp.Value3 = 0F;
            // 
            // G_silencerTemp
            // 
            this.G_silencerTemp.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.G_silencerTemp, "G_silencerTemp");
            this.G_silencerTemp.BaseArcColor = System.Drawing.Color.Transparent;
            this.G_silencerTemp.BaseArcRadius = 70;
            this.G_silencerTemp.BaseArcStart = 135;
            this.G_silencerTemp.BaseArcSweep = 270;
            this.G_silencerTemp.BaseArcWidth = 2;
            this.G_silencerTemp.Cap_Idx = ((byte)(1));
            this.G_silencerTemp.CapColor = System.Drawing.Color.Lime;
            this.G_silencerTemp.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Lime,
        System.Drawing.Color.Gray,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.G_silencerTemp.CapFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.G_silencerTemp.CapPosition = new System.Drawing.Point(70, 85);
            this.G_silencerTemp.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 5F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.G_silencerTemp.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(57, 103),
        new System.Drawing.Point(70, 85),
        new System.Drawing.Point(70, 112),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10)};
            this.G_silencerTemp.CapsText = new string[] {
        "Sil Temp",
        "0",
        "(°C)",
        "",
        ""};
            this.G_silencerTemp.CapText = "0";
            this.G_silencerTemp.Center = new System.Drawing.Point(75, 75);
            this.G_silencerTemp.MaxValue = 150F;
            this.G_silencerTemp.MinValue = 0F;
            this.G_silencerTemp.Name = "G_silencerTemp";
            this.G_silencerTemp.Need_Idx = ((byte)(3));
            this.G_silencerTemp.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.G_silencerTemp.NeedleColor2 = System.Drawing.Color.Brown;
            this.G_silencerTemp.NeedleEnabled = false;
            this.G_silencerTemp.NeedleRadius = 70;
            this.G_silencerTemp.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Blue,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.G_silencerTemp.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.Brown};
            this.G_silencerTemp.NeedlesEnabled = new bool[] {
        true,
        true,
        false,
        false};
            this.G_silencerTemp.NeedlesRadius = new int[] {
        50,
        50,
        70,
        70};
            this.G_silencerTemp.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.G_silencerTemp.NeedlesWidth = new int[] {
        2,
        1,
        2,
        2};
            this.G_silencerTemp.NeedleType = 0;
            this.G_silencerTemp.NeedleWidth = 2;
            this.G_silencerTemp.Range_Idx = ((byte)(2));
            this.G_silencerTemp.RangeColor = System.Drawing.Color.Orange;
            this.G_silencerTemp.RangeEnabled = false;
            this.G_silencerTemp.RangeEndValue = 50F;
            this.G_silencerTemp.RangeInnerRadius = 1;
            this.G_silencerTemp.RangeOuterRadius = 70;
            this.G_silencerTemp.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.Red,
        System.Drawing.Color.Red,
        System.Drawing.Color.Orange,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.G_silencerTemp.RangesEnabled = new bool[] {
        true,
        false,
        false,
        false,
        false};
            this.G_silencerTemp.RangesEndValue = new float[] {
        150F,
        60F,
        50F,
        0F,
        0F};
            this.G_silencerTemp.RangesInnerRadius = new int[] {
        55,
        1,
        1,
        70,
        70};
            this.G_silencerTemp.RangesOuterRadius = new int[] {
        60,
        70,
        70,
        80,
        80};
            this.G_silencerTemp.RangesStartValue = new float[] {
        120F,
        50F,
        35F,
        0F,
        0F};
            this.G_silencerTemp.RangeStartValue = 35F;
            this.G_silencerTemp.ScaleLinesInterColor = System.Drawing.Color.White;
            this.G_silencerTemp.ScaleLinesInterInnerRadius = 52;
            this.G_silencerTemp.ScaleLinesInterOuterRadius = 60;
            this.G_silencerTemp.ScaleLinesInterWidth = 1;
            this.G_silencerTemp.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.G_silencerTemp.ScaleLinesMajorInnerRadius = 50;
            this.G_silencerTemp.ScaleLinesMajorOuterRadius = 60;
            this.G_silencerTemp.ScaleLinesMajorStepValue = 15F;
            this.G_silencerTemp.ScaleLinesMajorWidth = 2;
            this.G_silencerTemp.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.G_silencerTemp.ScaleLinesMinorInnerRadius = 55;
            this.G_silencerTemp.ScaleLinesMinorNumOf = 9;
            this.G_silencerTemp.ScaleLinesMinorOuterRadius = 60;
            this.G_silencerTemp.ScaleLinesMinorWidth = 1;
            this.G_silencerTemp.ScaleNumbersColor = System.Drawing.Color.White;
            this.G_silencerTemp.ScaleNumbersFormat = null;
            this.G_silencerTemp.ScaleNumbersRadius = 42;
            this.G_silencerTemp.ScaleNumbersRotation = 0;
            this.G_silencerTemp.ScaleNumbersStartScaleLine = 1;
            this.G_silencerTemp.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.G_silencerTemp, resources.GetString("G_silencerTemp.ToolTip"));
            this.G_silencerTemp.Value = 0F;
            this.G_silencerTemp.Value0 = 0F;
            this.G_silencerTemp.Value1 = 0F;
            this.G_silencerTemp.Value2 = 0F;
            this.G_silencerTemp.Value3 = 0F;
            // 
            // G_RPM
            // 
            this.G_RPM.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.G_RPM, "G_RPM");
            this.G_RPM.BaseArcColor = System.Drawing.Color.Transparent;
            this.G_RPM.BaseArcRadius = 70;
            this.G_RPM.BaseArcStart = 135;
            this.G_RPM.BaseArcSweep = 270;
            this.G_RPM.BaseArcWidth = 2;
            this.G_RPM.Cap_Idx = ((byte)(2));
            this.G_RPM.CapColor = System.Drawing.Color.Gray;
            this.G_RPM.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Lime,
        System.Drawing.Color.Gray,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.G_RPM.CapFont = new System.Drawing.Font("Segoe UI", 5F, System.Drawing.FontStyle.Bold);
            this.G_RPM.CapPosition = new System.Drawing.Point(68, 112);
            this.G_RPM.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 5F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.G_RPM.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(69, 103),
        new System.Drawing.Point(74, 85),
        new System.Drawing.Point(68, 112),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10)};
            this.G_RPM.CapsText = new string[] {
        "RPM",
        "0",
        "x1000",
        "",
        ""};
            this.G_RPM.CapText = "x1000";
            this.G_RPM.Center = new System.Drawing.Point(75, 75);
            this.G_RPM.MaxValue = 10000F;
            this.G_RPM.MinValue = 0F;
            this.G_RPM.Name = "G_RPM";
            this.G_RPM.Need_Idx = ((byte)(3));
            this.G_RPM.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.G_RPM.NeedleColor2 = System.Drawing.Color.Brown;
            this.G_RPM.NeedleEnabled = false;
            this.G_RPM.NeedleRadius = 70;
            this.G_RPM.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Blue,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.G_RPM.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.Brown};
            this.G_RPM.NeedlesEnabled = new bool[] {
        true,
        true,
        false,
        false};
            this.G_RPM.NeedlesRadius = new int[] {
        50,
        50,
        70,
        70};
            this.G_RPM.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.G_RPM.NeedlesWidth = new int[] {
        2,
        1,
        2,
        2};
            this.G_RPM.NeedleType = 0;
            this.G_RPM.NeedleWidth = 2;
            this.G_RPM.Range_Idx = ((byte)(2));
            this.G_RPM.RangeColor = System.Drawing.Color.Orange;
            this.G_RPM.RangeEnabled = false;
            this.G_RPM.RangeEndValue = 50F;
            this.G_RPM.RangeInnerRadius = 55;
            this.G_RPM.RangeOuterRadius = 60;
            this.G_RPM.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.Red,
        System.Drawing.Color.Red,
        System.Drawing.Color.Orange,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.G_RPM.RangesEnabled = new bool[] {
        true,
        false,
        false,
        false,
        false};
            this.G_RPM.RangesEndValue = new float[] {
        10000F,
        60F,
        50F,
        0F,
        0F};
            this.G_RPM.RangesInnerRadius = new int[] {
        55,
        55,
        55,
        55,
        55};
            this.G_RPM.RangesOuterRadius = new int[] {
        60,
        60,
        60,
        60,
        60};
            this.G_RPM.RangesStartValue = new float[] {
        9000F,
        50F,
        35F,
        0F,
        0F};
            this.G_RPM.RangeStartValue = 35F;
            this.G_RPM.ScaleLinesInterColor = System.Drawing.Color.White;
            this.G_RPM.ScaleLinesInterInnerRadius = 52;
            this.G_RPM.ScaleLinesInterOuterRadius = 60;
            this.G_RPM.ScaleLinesInterWidth = 1;
            this.G_RPM.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.G_RPM.ScaleLinesMajorInnerRadius = 50;
            this.G_RPM.ScaleLinesMajorOuterRadius = 60;
            this.G_RPM.ScaleLinesMajorStepValue = 1000F;
            this.G_RPM.ScaleLinesMajorWidth = 2;
            this.G_RPM.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.G_RPM.ScaleLinesMinorInnerRadius = 55;
            this.G_RPM.ScaleLinesMinorNumOf = 9;
            this.G_RPM.ScaleLinesMinorOuterRadius = 60;
            this.G_RPM.ScaleLinesMinorWidth = 1;
            this.G_RPM.ScaleNumbersColor = System.Drawing.Color.White;
            this.G_RPM.ScaleNumbersFormat = null;
            this.G_RPM.ScaleNumbersRadius = 42;
            this.G_RPM.ScaleNumbersRotation = 0;
            this.G_RPM.ScaleNumbersStartScaleLine = 1;
            this.G_RPM.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.G_RPM, resources.GetString("G_RPM.ToolTip"));
            this.G_RPM.Value = 0F;
            this.G_RPM.Value0 = 0F;
            this.G_RPM.Value1 = 0F;
            this.G_RPM.Value2 = 0F;
            this.G_RPM.Value3 = 0F;
            this.G_RPM.DoubleClick += new System.EventHandler(this.G_RPM_DoubleClick);
            // 
            // G_SATCOM_curr
            // 
            this.G_SATCOM_curr.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.G_SATCOM_curr, "G_SATCOM_curr");
            this.G_SATCOM_curr.BaseArcColor = System.Drawing.Color.Transparent;
            this.G_SATCOM_curr.BaseArcRadius = 70;
            this.G_SATCOM_curr.BaseArcStart = 135;
            this.G_SATCOM_curr.BaseArcSweep = 270;
            this.G_SATCOM_curr.BaseArcWidth = 2;
            this.G_SATCOM_curr.Cap_Idx = ((byte)(1));
            this.G_SATCOM_curr.CapColor = System.Drawing.Color.Lime;
            this.G_SATCOM_curr.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Lime,
        System.Drawing.Color.Gray,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.G_SATCOM_curr.CapFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.G_SATCOM_curr.CapPosition = new System.Drawing.Point(74, 85);
            this.G_SATCOM_curr.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.G_SATCOM_curr.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(60, 103),
        new System.Drawing.Point(74, 85),
        new System.Drawing.Point(67, 112),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10)};
            this.G_SATCOM_curr.CapsText = new string[] {
        "Current",
        "0",
        "(A)",
        "",
        ""};
            this.G_SATCOM_curr.CapText = "0";
            this.G_SATCOM_curr.Center = new System.Drawing.Point(75, 75);
            this.G_SATCOM_curr.MaxValue = 15F;
            this.G_SATCOM_curr.MinValue = 0F;
            this.G_SATCOM_curr.Name = "G_SATCOM_curr";
            this.G_SATCOM_curr.Need_Idx = ((byte)(3));
            this.G_SATCOM_curr.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.G_SATCOM_curr.NeedleColor2 = System.Drawing.Color.Brown;
            this.G_SATCOM_curr.NeedleEnabled = false;
            this.G_SATCOM_curr.NeedleRadius = 70;
            this.G_SATCOM_curr.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Blue,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.G_SATCOM_curr.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.Brown};
            this.G_SATCOM_curr.NeedlesEnabled = new bool[] {
        true,
        true,
        false,
        false};
            this.G_SATCOM_curr.NeedlesRadius = new int[] {
        50,
        50,
        70,
        70};
            this.G_SATCOM_curr.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.G_SATCOM_curr.NeedlesWidth = new int[] {
        2,
        1,
        2,
        2};
            this.G_SATCOM_curr.NeedleType = 0;
            this.G_SATCOM_curr.NeedleWidth = 2;
            this.G_SATCOM_curr.Range_Idx = ((byte)(2));
            this.G_SATCOM_curr.RangeColor = System.Drawing.Color.Red;
            this.G_SATCOM_curr.RangeEnabled = false;
            this.G_SATCOM_curr.RangeEndValue = 60F;
            this.G_SATCOM_curr.RangeInnerRadius = 55;
            this.G_SATCOM_curr.RangeOuterRadius = 60;
            this.G_SATCOM_curr.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.LightGreen,
        System.Drawing.Color.Orange,
        System.Drawing.Color.Red,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.G_SATCOM_curr.RangesEnabled = new bool[] {
        false,
        false,
        false,
        false,
        false};
            this.G_SATCOM_curr.RangesEndValue = new float[] {
        40F,
        55F,
        60F,
        0F,
        0F};
            this.G_SATCOM_curr.RangesInnerRadius = new int[] {
        55,
        55,
        55,
        70,
        70};
            this.G_SATCOM_curr.RangesOuterRadius = new int[] {
        60,
        60,
        60,
        60,
        60};
            this.G_SATCOM_curr.RangesStartValue = new float[] {
        0F,
        40F,
        55F,
        0F,
        0F};
            this.G_SATCOM_curr.RangeStartValue = 55F;
            this.G_SATCOM_curr.ScaleLinesInterColor = System.Drawing.Color.White;
            this.G_SATCOM_curr.ScaleLinesInterInnerRadius = 52;
            this.G_SATCOM_curr.ScaleLinesInterOuterRadius = 60;
            this.G_SATCOM_curr.ScaleLinesInterWidth = 1;
            this.G_SATCOM_curr.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.G_SATCOM_curr.ScaleLinesMajorInnerRadius = 50;
            this.G_SATCOM_curr.ScaleLinesMajorOuterRadius = 60;
            this.G_SATCOM_curr.ScaleLinesMajorStepValue = 3F;
            this.G_SATCOM_curr.ScaleLinesMajorWidth = 2;
            this.G_SATCOM_curr.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.G_SATCOM_curr.ScaleLinesMinorInnerRadius = 55;
            this.G_SATCOM_curr.ScaleLinesMinorNumOf = 9;
            this.G_SATCOM_curr.ScaleLinesMinorOuterRadius = 60;
            this.G_SATCOM_curr.ScaleLinesMinorWidth = 1;
            this.G_SATCOM_curr.ScaleNumbersColor = System.Drawing.Color.White;
            this.G_SATCOM_curr.ScaleNumbersFormat = null;
            this.G_SATCOM_curr.ScaleNumbersRadius = 42;
            this.G_SATCOM_curr.ScaleNumbersRotation = 0;
            this.G_SATCOM_curr.ScaleNumbersStartScaleLine = 1;
            this.G_SATCOM_curr.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.G_SATCOM_curr, resources.GetString("G_SATCOM_curr.ToolTip"));
            this.G_SATCOM_curr.Value = 0F;
            this.G_SATCOM_curr.Value0 = 0F;
            this.G_SATCOM_curr.Value1 = 0F;
            this.G_SATCOM_curr.Value2 = 0F;
            this.G_SATCOM_curr.Value3 = 0F;
            this.G_SATCOM_curr.DoubleClick += new System.EventHandler(this.G_SATCOM_curr_DoubleClick);
            // 
            // Gheading
            // 
            this.Gheading.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.Gheading, "Gheading");
            this.Gheading.DataBindings.Add(new System.Windows.Forms.Binding("Heading", this.bindingSourceGaugesTab, "yaw", true));
            this.Gheading.DataBindings.Add(new System.Windows.Forms.Binding("NavHeading", this.bindingSourceGaugesTab, "nav_bearing", true));
            this.Gheading.Heading = 0;
            this.Gheading.HomeBearing = 0D;
            this.Gheading.HomeLat = 0D;
            this.Gheading.HomeLon = 0D;
            this.Gheading.Name = "Gheading";
            this.Gheading.NavHeading = 0;
            this.Gheading.VehicleLat = 0D;
            this.Gheading.VehicleLon = 0D;
            // 
            // Galt
            // 
            this.Galt.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.Galt, "Galt");
            this.Galt.BaseArcColor = System.Drawing.Color.Transparent;
            this.Galt.BaseArcRadius = 60;
            this.Galt.BaseArcStart = 270;
            this.Galt.BaseArcSweep = 360;
            this.Galt.BaseArcWidth = 2;
            this.Galt.Cap_Idx = ((byte)(2));
            this.Galt.CapColor = System.Drawing.Color.Black;
            this.Galt.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black,
        System.Drawing.Color.Black};
            this.Galt.CapFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Galt.CapPosition = new System.Drawing.Point(10, 10);
            this.Galt.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.Galt.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(68, 85),
        new System.Drawing.Point(30, 55),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10),
        new System.Drawing.Point(10, 10)};
            this.Galt.CapsText = new string[] {
        "Alt",
        "",
        "x1000",
        "",
        ""};
            this.Galt.CapText = "x1000";
            this.Galt.Center = new System.Drawing.Point(75, 75);
            this.Galt.DataBindings.Add(new System.Windows.Forms.Binding("Value0", this.bindingSourceGaugesTab, "altd100", true));
            this.Galt.DataBindings.Add(new System.Windows.Forms.Binding("Value1", this.bindingSourceGaugesTab, "altd1000", true));
            this.Galt.DataBindings.Add(new System.Windows.Forms.Binding("Value2", this.bindingSourceGaugesTab, "targetaltd100", true));
            this.Galt.MaxValue = 10000F;
            this.Galt.MinValue = 0F;
            this.Galt.Name = "Galt";
            this.Galt.Need_Idx = ((byte)(3));
            this.Galt.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.Galt.NeedleColor2 = System.Drawing.Color.White;
            this.Galt.NeedleEnabled = false;
            this.Galt.NeedleRadius = 80;
            this.Galt.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.Galt.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White};
            this.Galt.NeedlesEnabled = new bool[] {
        true,
        true,
        true,
        false};
            this.Galt.NeedlesRadius = new int[] {
        50,
        30,
        50,
        80};
            this.Galt.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.Galt.NeedlesWidth = new int[] {
        2,
        2,
        2,
        2};
            this.Galt.NeedleType = 0;
            this.Galt.NeedleWidth = 2;
            this.Galt.Range_Idx = ((byte)(0));
            this.Galt.RangeColor = System.Drawing.Color.LightGreen;
            this.Galt.RangeEnabled = false;
            this.Galt.RangeEndValue = 360F;
            this.Galt.RangeInnerRadius = 1;
            this.Galt.RangeOuterRadius = 60;
            this.Galt.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.LightGreen,
        System.Drawing.Color.Red,
        System.Drawing.Color.Orange,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.Galt.RangesEnabled = new bool[] {
        false,
        false,
        false,
        false,
        false};
            this.Galt.RangesEndValue = new float[] {
        360F,
        200F,
        150F,
        0F,
        0F};
            this.Galt.RangesInnerRadius = new int[] {
        1,
        1,
        1,
        70,
        70};
            this.Galt.RangesOuterRadius = new int[] {
        60,
        60,
        60,
        80,
        80};
            this.Galt.RangesStartValue = new float[] {
        0F,
        150F,
        75F,
        0F,
        0F};
            this.Galt.RangeStartValue = 0F;
            this.Galt.ScaleLinesInterColor = System.Drawing.Color.White;
            this.Galt.ScaleLinesInterInnerRadius = 52;
            this.Galt.ScaleLinesInterOuterRadius = 60;
            this.Galt.ScaleLinesInterWidth = 1;
            this.Galt.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.Galt.ScaleLinesMajorInnerRadius = 50;
            this.Galt.ScaleLinesMajorOuterRadius = 60;
            this.Galt.ScaleLinesMajorStepValue = 1000F;
            this.Galt.ScaleLinesMajorWidth = 2;
            this.Galt.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.Galt.ScaleLinesMinorInnerRadius = 55;
            this.Galt.ScaleLinesMinorNumOf = 9;
            this.Galt.ScaleLinesMinorOuterRadius = 60;
            this.Galt.ScaleLinesMinorWidth = 1;
            this.Galt.ScaleNumbersColor = System.Drawing.Color.White;
            this.Galt.ScaleNumbersFormat = "";
            this.Galt.ScaleNumbersRadius = 42;
            this.Galt.ScaleNumbersRotation = 0;
            this.Galt.ScaleNumbersStartScaleLine = 1;
            this.Galt.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.Galt, resources.GetString("Galt.ToolTip"));
            this.Galt.Value = 0F;
            this.Galt.Value0 = 0F;
            this.Galt.Value1 = 0F;
            this.Galt.Value2 = 0F;
            this.Galt.Value3 = 0F;
            // 
            // G_fuel
            // 
            this.G_fuel.BackColor = System.Drawing.Color.Black;
            this.G_fuel.BackgroundImage = global::MissionPlanner.Properties.Resources.gauge_bg_fuel_top;
            resources.ApplyResources(this.G_fuel, "G_fuel");
            this.G_fuel.BaseArcColor = System.Drawing.Color.Transparent;
            this.G_fuel.BaseArcRadius = 70;
            this.G_fuel.BaseArcStart = 135;
            this.G_fuel.BaseArcSweep = 270;
            this.G_fuel.BaseArcWidth = 2;
            this.G_fuel.Cap_Idx = ((byte)(1));
            this.G_fuel.CapColor = System.Drawing.Color.Lime;
            this.G_fuel.CapColors = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.Lime,
        System.Drawing.Color.Gray,
        System.Drawing.Color.Red,
        System.Drawing.Color.Lime};
            this.G_fuel.CapFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.G_fuel.CapPosition = new System.Drawing.Point(73, 85);
            this.G_fuel.CapsFonts = new System.Drawing.Font[] {
        new System.Drawing.Font("Segoe UI", 6F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Segoe UI", 5F, System.Drawing.FontStyle.Bold),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))),
        new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)))};
            this.G_fuel.CapsPosition = new System.Drawing.Point[] {
        new System.Drawing.Point(67, 103),
        new System.Drawing.Point(73, 85),
        new System.Drawing.Point(69, 112),
        new System.Drawing.Point(45, 100),
        new System.Drawing.Point(100, 100)};
            this.G_fuel.CapsText = new string[] {
        "Fuel",
        "0",
        "(lts)",
        "E",
        "F"};
            this.G_fuel.CapText = "0";
            this.G_fuel.Center = new System.Drawing.Point(75, 75);
            this.G_fuel.MaxValue = 100F;
            this.G_fuel.MinValue = 0F;
            this.G_fuel.Name = "G_fuel";
            this.G_fuel.Need_Idx = ((byte)(3));
            this.G_fuel.NeedleColor1 = AGaugeApp.AGauge.NeedleColorEnum.Gray;
            this.G_fuel.NeedleColor2 = System.Drawing.Color.Brown;
            this.G_fuel.NeedleEnabled = false;
            this.G_fuel.NeedleRadius = 70;
            this.G_fuel.NeedlesColor1 = new AGaugeApp.AGauge.NeedleColorEnum[] {
        AGaugeApp.AGauge.NeedleColorEnum.Gray,
        AGaugeApp.AGauge.NeedleColorEnum.Red,
        AGaugeApp.AGauge.NeedleColorEnum.Blue,
        AGaugeApp.AGauge.NeedleColorEnum.Gray};
            this.G_fuel.NeedlesColor2 = new System.Drawing.Color[] {
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.White,
        System.Drawing.Color.Brown};
            this.G_fuel.NeedlesEnabled = new bool[] {
        true,
        false,
        false,
        false};
            this.G_fuel.NeedlesRadius = new int[] {
        50,
        50,
        70,
        70};
            this.G_fuel.NeedlesType = new int[] {
        0,
        0,
        0,
        0};
            this.G_fuel.NeedlesWidth = new int[] {
        2,
        1,
        2,
        2};
            this.G_fuel.NeedleType = 0;
            this.G_fuel.NeedleWidth = 2;
            this.G_fuel.Range_Idx = ((byte)(2));
            this.G_fuel.RangeColor = System.Drawing.Color.Lime;
            this.G_fuel.RangeEnabled = true;
            this.G_fuel.RangeEndValue = 100F;
            this.G_fuel.RangeInnerRadius = 55;
            this.G_fuel.RangeOuterRadius = 60;
            this.G_fuel.RangesColor = new System.Drawing.Color[] {
        System.Drawing.Color.Red,
        System.Drawing.Color.Orange,
        System.Drawing.Color.Lime,
        System.Drawing.SystemColors.Control,
        System.Drawing.SystemColors.Control};
            this.G_fuel.RangesEnabled = new bool[] {
        true,
        true,
        true,
        false,
        false};
            this.G_fuel.RangesEndValue = new float[] {
        30F,
        90F,
        100F,
        0F,
        0F};
            this.G_fuel.RangesInnerRadius = new int[] {
        55,
        55,
        55,
        70,
        70};
            this.G_fuel.RangesOuterRadius = new int[] {
        60,
        60,
        60,
        80,
        80};
            this.G_fuel.RangesStartValue = new float[] {
        0F,
        30F,
        90F,
        0F,
        0F};
            this.G_fuel.RangeStartValue = 90F;
            this.G_fuel.ScaleLinesInterColor = System.Drawing.Color.White;
            this.G_fuel.ScaleLinesInterInnerRadius = 52;
            this.G_fuel.ScaleLinesInterOuterRadius = 60;
            this.G_fuel.ScaleLinesInterWidth = 1;
            this.G_fuel.ScaleLinesMajorColor = System.Drawing.Color.White;
            this.G_fuel.ScaleLinesMajorInnerRadius = 50;
            this.G_fuel.ScaleLinesMajorOuterRadius = 60;
            this.G_fuel.ScaleLinesMajorStepValue = 10F;
            this.G_fuel.ScaleLinesMajorWidth = 2;
            this.G_fuel.ScaleLinesMinorColor = System.Drawing.Color.White;
            this.G_fuel.ScaleLinesMinorInnerRadius = 55;
            this.G_fuel.ScaleLinesMinorNumOf = 0;
            this.G_fuel.ScaleLinesMinorOuterRadius = 60;
            this.G_fuel.ScaleLinesMinorWidth = 1;
            this.G_fuel.ScaleNumbersColor = System.Drawing.Color.Transparent;
            this.G_fuel.ScaleNumbersFormat = null;
            this.G_fuel.ScaleNumbersRadius = 42;
            this.G_fuel.ScaleNumbersRotation = 0;
            this.G_fuel.ScaleNumbersStartScaleLine = 1;
            this.G_fuel.ScaleNumbersStepScaleLines = 1;
            this.toolTip1.SetToolTip(this.G_fuel, resources.GetString("G_fuel.ToolTip"));
            this.G_fuel.Value = 0F;
            this.G_fuel.Value0 = 0F;
            this.G_fuel.Value1 = 0F;
            this.G_fuel.Value2 = 0F;
            this.G_fuel.Value3 = 0F;
            // 
            // tabActions
            // 
            this.tabActions.Controls.Add(this.tableLayoutPanel1);
            resources.ApplyResources(this.tabActions, "tabActions");
            this.tabActions.Name = "tabActions";
            this.tabActions.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.BUT_SendMSG, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.BUT_abortland, 4, 4);
            this.tableLayoutPanel1.Controls.Add(this.modifyandSetLoiterRad, 4, 2);
            this.tableLayoutPanel1.Controls.Add(this.BUT_clear_track, 4, 3);
            this.tableLayoutPanel1.Controls.Add(this.CMB_action, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.BUTactiondo, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.BUT_resumemis, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.modifyandSetSpeed, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.BUT_mountmode, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.BUT_joystick, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.BUT_RAWSensor, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.BUT_Homealt, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.BUTrestartmission, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.CMB_mountmode, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.BUT_quickrtl, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.BUT_quickmanual, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.BUT_quickauto, 2, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // BUT_SendMSG
            // 
            this.BUT_SendMSG.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_SendMSG.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_SendMSG.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_SendMSG.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_SendMSG.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_SendMSG, "BUT_SendMSG");
            this.BUT_SendMSG.Name = "BUT_SendMSG";
            this.BUT_SendMSG.TextColor = System.Drawing.Color.White;
            this.BUT_SendMSG.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_SendMSG, resources.GetString("BUT_SendMSG.ToolTip"));
            this.BUT_SendMSG.UseVisualStyleBackColor = true;
            this.BUT_SendMSG.Click += new System.EventHandler(this.BUT_SendMSG_Click);
            // 
            // BUT_abortland
            // 
            this.BUT_abortland.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_abortland.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_abortland.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_abortland.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_abortland.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_abortland, "BUT_abortland");
            this.BUT_abortland.Name = "BUT_abortland";
            this.BUT_abortland.TextColor = System.Drawing.Color.White;
            this.BUT_abortland.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_abortland, resources.GetString("BUT_abortland.ToolTip"));
            this.BUT_abortland.UseVisualStyleBackColor = true;
            this.BUT_abortland.Click += new System.EventHandler(this.BUT_abortland_Click);
            // 
            // modifyandSetLoiterRad
            // 
            resources.ApplyResources(this.modifyandSetLoiterRad, "modifyandSetLoiterRad");
            this.modifyandSetLoiterRad.ButtonText = "Set Loiter Rad";
            this.modifyandSetLoiterRad.DecimalPlaces = 0;
            this.modifyandSetLoiterRad.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.modifyandSetLoiterRad.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.modifyandSetLoiterRad.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.modifyandSetLoiterRad.Name = "modifyandSetLoiterRad";
            this.modifyandSetLoiterRad.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.modifyandSetLoiterRad.Click += new System.EventHandler(this.modifyandSetLoiterRad_Click);
            // 
            // BUT_clear_track
            // 
            this.BUT_clear_track.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_clear_track.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_clear_track.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_clear_track.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_clear_track.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_clear_track, "BUT_clear_track");
            this.BUT_clear_track.Name = "BUT_clear_track";
            this.BUT_clear_track.TextColor = System.Drawing.Color.White;
            this.BUT_clear_track.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_clear_track, resources.GetString("BUT_clear_track.ToolTip"));
            this.BUT_clear_track.UseVisualStyleBackColor = true;
            this.BUT_clear_track.Click += new System.EventHandler(this.BUT_clear_track_Click);
            // 
            // CMB_action
            // 
            resources.ApplyResources(this.CMB_action, "CMB_action");
            this.CMB_action.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CMB_action.DropDownWidth = 250;
            this.CMB_action.FormattingEnabled = true;
            this.CMB_action.Name = "CMB_action";
            // 
            // BUTactiondo
            // 
            this.BUTactiondo.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUTactiondo.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUTactiondo.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUTactiondo.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUTactiondo.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUTactiondo, "BUTactiondo");
            this.BUTactiondo.Name = "BUTactiondo";
            this.BUTactiondo.TextColor = System.Drawing.Color.White;
            this.BUTactiondo.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUTactiondo, resources.GetString("BUTactiondo.ToolTip"));
            this.BUTactiondo.UseVisualStyleBackColor = true;
            this.BUTactiondo.Click += new System.EventHandler(this.BUTactiondo_Click);
            // 
            // BUT_resumemis
            // 
            this.BUT_resumemis.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_resumemis.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_resumemis.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_resumemis.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_resumemis.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_resumemis, "BUT_resumemis");
            this.BUT_resumemis.Name = "BUT_resumemis";
            this.BUT_resumemis.TextColor = System.Drawing.Color.White;
            this.BUT_resumemis.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_resumemis.UseVisualStyleBackColor = true;
            this.BUT_resumemis.Click += new System.EventHandler(this.BUT_resumemis_Click);
            // 
            // modifyandSetSpeed
            // 
            resources.ApplyResources(this.modifyandSetSpeed, "modifyandSetSpeed");
            this.modifyandSetSpeed.ButtonText = "Change Speed";
            this.modifyandSetSpeed.DecimalPlaces = 1;
            this.modifyandSetSpeed.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.modifyandSetSpeed.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.modifyandSetSpeed.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.modifyandSetSpeed.Name = "modifyandSetSpeed";
            this.modifyandSetSpeed.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.modifyandSetSpeed.Click += new System.EventHandler(this.modifyandSetSpeed_Click);
            this.modifyandSetSpeed.ParentChanged += new System.EventHandler(this.modifyandSetSpeed_ParentChanged);
            // 
            // BUT_mountmode
            // 
            this.BUT_mountmode.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_mountmode.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_mountmode.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_mountmode.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_mountmode.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_mountmode, "BUT_mountmode");
            this.BUT_mountmode.Name = "BUT_mountmode";
            this.BUT_mountmode.TextColor = System.Drawing.Color.White;
            this.BUT_mountmode.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_mountmode, resources.GetString("BUT_mountmode.ToolTip"));
            this.BUT_mountmode.UseVisualStyleBackColor = true;
            this.BUT_mountmode.Click += new System.EventHandler(this.BUT_mountmode_Click);
            // 
            // BUT_joystick
            // 
            this.BUT_joystick.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_joystick.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_joystick.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_joystick.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_joystick.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_joystick, "BUT_joystick");
            this.BUT_joystick.Name = "BUT_joystick";
            this.BUT_joystick.TextColor = System.Drawing.Color.White;
            this.BUT_joystick.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_joystick, resources.GetString("BUT_joystick.ToolTip"));
            this.BUT_joystick.UseVisualStyleBackColor = true;
            this.BUT_joystick.Click += new System.EventHandler(this.BUT_joystick_Click);
            // 
            // BUT_RAWSensor
            // 
            this.BUT_RAWSensor.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_RAWSensor.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_RAWSensor.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_RAWSensor.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_RAWSensor.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_RAWSensor, "BUT_RAWSensor");
            this.BUT_RAWSensor.Name = "BUT_RAWSensor";
            this.BUT_RAWSensor.TextColor = System.Drawing.Color.White;
            this.BUT_RAWSensor.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_RAWSensor, resources.GetString("BUT_RAWSensor.ToolTip"));
            this.BUT_RAWSensor.UseVisualStyleBackColor = true;
            this.BUT_RAWSensor.Click += new System.EventHandler(this.BUT_RAWSensor_Click);
            // 
            // BUT_Homealt
            // 
            this.BUT_Homealt.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_Homealt.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_Homealt.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_Homealt.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_Homealt.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_Homealt, "BUT_Homealt");
            this.BUT_Homealt.Name = "BUT_Homealt";
            this.BUT_Homealt.TextColor = System.Drawing.Color.White;
            this.BUT_Homealt.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_Homealt, resources.GetString("BUT_Homealt.ToolTip"));
            this.BUT_Homealt.UseVisualStyleBackColor = true;
            this.BUT_Homealt.Click += new System.EventHandler(this.BUT_Homealt_Click);
            // 
            // BUTrestartmission
            // 
            this.BUTrestartmission.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUTrestartmission.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUTrestartmission.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUTrestartmission.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUTrestartmission.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUTrestartmission, "BUTrestartmission");
            this.BUTrestartmission.Name = "BUTrestartmission";
            this.BUTrestartmission.TextColor = System.Drawing.Color.White;
            this.BUTrestartmission.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUTrestartmission, resources.GetString("BUTrestartmission.ToolTip"));
            this.BUTrestartmission.UseVisualStyleBackColor = true;
            this.BUTrestartmission.Click += new System.EventHandler(this.BUTrestartmission_Click);
            // 
            // CMB_mountmode
            // 
            resources.ApplyResources(this.CMB_mountmode, "CMB_mountmode");
            this.CMB_mountmode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CMB_mountmode.DropDownWidth = 150;
            this.CMB_mountmode.FormattingEnabled = true;
            this.CMB_mountmode.Name = "CMB_mountmode";
            // 
            // BUT_quickrtl
            // 
            this.BUT_quickrtl.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_quickrtl.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_quickrtl.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_quickrtl.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_quickrtl.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_quickrtl, "BUT_quickrtl");
            this.BUT_quickrtl.Name = "BUT_quickrtl";
            this.BUT_quickrtl.TextColor = System.Drawing.Color.White;
            this.BUT_quickrtl.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_quickrtl, resources.GetString("BUT_quickrtl.ToolTip"));
            this.BUT_quickrtl.UseVisualStyleBackColor = true;
            this.BUT_quickrtl.Click += new System.EventHandler(this.BUT_quickrtl_Click);
            // 
            // BUT_quickmanual
            // 
            this.BUT_quickmanual.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_quickmanual.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_quickmanual.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_quickmanual.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_quickmanual.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_quickmanual, "BUT_quickmanual");
            this.BUT_quickmanual.Name = "BUT_quickmanual";
            this.BUT_quickmanual.TextColor = System.Drawing.Color.White;
            this.BUT_quickmanual.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_quickmanual, resources.GetString("BUT_quickmanual.ToolTip"));
            this.BUT_quickmanual.UseVisualStyleBackColor = true;
            this.BUT_quickmanual.Click += new System.EventHandler(this.BUT_quickmanual_Click);
            // 
            // BUT_quickauto
            // 
            this.BUT_quickauto.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_quickauto.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_quickauto.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_quickauto.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_quickauto.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_quickauto, "BUT_quickauto");
            this.BUT_quickauto.Name = "BUT_quickauto";
            this.BUT_quickauto.TextColor = System.Drawing.Color.White;
            this.BUT_quickauto.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.BUT_quickauto, resources.GetString("BUT_quickauto.ToolTip"));
            this.BUT_quickauto.UseVisualStyleBackColor = true;
            this.BUT_quickauto.Click += new System.EventHandler(this.BUT_quickauto_Click);
            // 
            // tabPagemessages
            // 
            this.tabPagemessages.Controls.Add(this.txt_messagebox);
            resources.ApplyResources(this.tabPagemessages, "tabPagemessages");
            this.tabPagemessages.Name = "tabPagemessages";
            this.tabPagemessages.UseVisualStyleBackColor = true;
            // 
            // txt_messagebox
            // 
            this.txt_messagebox.BackColor = System.Drawing.SystemColors.Window;
            this.txt_messagebox.ForeColor = System.Drawing.Color.Black;
            resources.ApplyResources(this.txt_messagebox, "txt_messagebox");
            this.txt_messagebox.Name = "txt_messagebox";
            // 
            // tabActionsSimple
            // 
            this.tabActionsSimple.Controls.Add(this.myButton1);
            this.tabActionsSimple.Controls.Add(this.myButton2);
            this.tabActionsSimple.Controls.Add(this.myButton3);
            resources.ApplyResources(this.tabActionsSimple, "tabActionsSimple");
            this.tabActionsSimple.Name = "tabActionsSimple";
            this.tabActionsSimple.UseVisualStyleBackColor = true;
            // 
            // myButton1
            // 
            this.myButton1.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.myButton1.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.myButton1.ColorMouseDown = System.Drawing.Color.Empty;
            this.myButton1.ColorMouseOver = System.Drawing.Color.Empty;
            this.myButton1.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.myButton1, "myButton1");
            this.myButton1.Name = "myButton1";
            this.myButton1.TextColor = System.Drawing.Color.White;
            this.myButton1.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.myButton1, resources.GetString("myButton1.ToolTip"));
            this.myButton1.UseVisualStyleBackColor = true;
            this.myButton1.Click += new System.EventHandler(this.BUT_quickmanual_Click);
            // 
            // myButton2
            // 
            this.myButton2.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.myButton2.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.myButton2.ColorMouseDown = System.Drawing.Color.Empty;
            this.myButton2.ColorMouseOver = System.Drawing.Color.Empty;
            this.myButton2.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.myButton2, "myButton2");
            this.myButton2.Name = "myButton2";
            this.myButton2.TextColor = System.Drawing.Color.White;
            this.myButton2.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.myButton2, resources.GetString("myButton2.ToolTip"));
            this.myButton2.UseVisualStyleBackColor = true;
            this.myButton2.Click += new System.EventHandler(this.BUT_quickrtl_Click);
            // 
            // myButton3
            // 
            this.myButton3.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.myButton3.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.myButton3.ColorMouseDown = System.Drawing.Color.Empty;
            this.myButton3.ColorMouseOver = System.Drawing.Color.Empty;
            this.myButton3.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.myButton3, "myButton3");
            this.myButton3.Name = "myButton3";
            this.myButton3.TextColor = System.Drawing.Color.White;
            this.myButton3.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.toolTip1.SetToolTip(this.myButton3, resources.GetString("myButton3.ToolTip"));
            this.myButton3.UseVisualStyleBackColor = true;
            this.myButton3.Click += new System.EventHandler(this.BUT_quickauto_Click);
            // 
            // tabTransponder
            // 
            resources.ApplyResources(this.tabTransponder, "tabTransponder");
            this.tabTransponder.Controls.Add(this.NACp_tb);
            this.tabTransponder.Controls.Add(this.NIC_tb);
            this.tabTransponder.Controls.Add(this.FlightID_tb);
            this.tabTransponder.Controls.Add(this.NACp_lbl);
            this.tabTransponder.Controls.Add(this.NIC_lbl);
            this.tabTransponder.Controls.Add(this.Squawk_nud);
            this.tabTransponder.Controls.Add(this.fault_clb);
            this.tabTransponder.Controls.Add(this.XPDRConnect_btn);
            this.tabTransponder.Controls.Add(this.Squawk_label);
            this.tabTransponder.Controls.Add(this.FlightID_label);
            this.tabTransponder.Controls.Add(this.IDENT_btn);
            this.tabTransponder.Controls.Add(this.ALT_btn);
            this.tabTransponder.Controls.Add(this.STBY_btn);
            this.tabTransponder.Controls.Add(this.ON_btn);
            this.tabTransponder.Controls.Add(this.Mode_clb);
            this.tabTransponder.Name = "tabTransponder";
            this.tabTransponder.UseVisualStyleBackColor = true;
            // 
            // NACp_tb
            // 
            resources.ApplyResources(this.NACp_tb, "NACp_tb");
            this.NACp_tb.Name = "NACp_tb";
            this.NACp_tb.ReadOnly = true;
            // 
            // NIC_tb
            // 
            resources.ApplyResources(this.NIC_tb, "NIC_tb");
            this.NIC_tb.Name = "NIC_tb";
            this.NIC_tb.ReadOnly = true;
            // 
            // FlightID_tb
            // 
            this.FlightID_tb.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            resources.ApplyResources(this.FlightID_tb, "FlightID_tb");
            this.FlightID_tb.Name = "FlightID_tb";
            this.FlightID_tb.TextChanged += new System.EventHandler(this.FlightID_tb_TextChanged);
            // 
            // NACp_lbl
            // 
            resources.ApplyResources(this.NACp_lbl, "NACp_lbl");
            this.NACp_lbl.Name = "NACp_lbl";
            // 
            // NIC_lbl
            // 
            resources.ApplyResources(this.NIC_lbl, "NIC_lbl");
            this.NIC_lbl.Name = "NIC_lbl";
            // 
            // Squawk_nud
            // 
            resources.ApplyResources(this.Squawk_nud, "Squawk_nud");
            this.Squawk_nud.Maximum = new decimal(new int[] {
            7777,
            0,
            0,
            0});
            this.Squawk_nud.Name = "Squawk_nud";
            this.Squawk_nud.Value = new decimal(new int[] {
            1200,
            0,
            0,
            0});
            this.Squawk_nud.ValueChanged += new System.EventHandler(this.Squawk_nud_ValueChanged);
            this.Squawk_nud.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.Squawk_nud_MouseWheel);
            // 
            // fault_clb
            // 
            resources.ApplyResources(this.fault_clb, "fault_clb");
            this.fault_clb.FormattingEnabled = true;
            this.fault_clb.Name = "fault_clb";
            // 
            // XPDRConnect_btn
            // 
            resources.ApplyResources(this.XPDRConnect_btn, "XPDRConnect_btn");
            this.XPDRConnect_btn.Name = "XPDRConnect_btn";
            this.XPDRConnect_btn.UseVisualStyleBackColor = true;
            this.XPDRConnect_btn.Click += new System.EventHandler(this.XPDRConnect_btn_Click);
            // 
            // Squawk_label
            // 
            resources.ApplyResources(this.Squawk_label, "Squawk_label");
            this.Squawk_label.Name = "Squawk_label";
            // 
            // FlightID_label
            // 
            resources.ApplyResources(this.FlightID_label, "FlightID_label");
            this.FlightID_label.Name = "FlightID_label";
            // 
            // IDENT_btn
            // 
            resources.ApplyResources(this.IDENT_btn, "IDENT_btn");
            this.IDENT_btn.Name = "IDENT_btn";
            this.IDENT_btn.UseVisualStyleBackColor = true;
            this.IDENT_btn.Click += new System.EventHandler(this.IDENT_btn_Click);
            // 
            // ALT_btn
            // 
            resources.ApplyResources(this.ALT_btn, "ALT_btn");
            this.ALT_btn.Name = "ALT_btn";
            this.ALT_btn.UseVisualStyleBackColor = true;
            this.ALT_btn.Click += new System.EventHandler(this.ALT_btn_Click);
            // 
            // STBY_btn
            // 
            resources.ApplyResources(this.STBY_btn, "STBY_btn");
            this.STBY_btn.Name = "STBY_btn";
            this.STBY_btn.UseVisualStyleBackColor = true;
            this.STBY_btn.Click += new System.EventHandler(this.STBY_btn_Click);
            // 
            // ON_btn
            // 
            resources.ApplyResources(this.ON_btn, "ON_btn");
            this.ON_btn.Name = "ON_btn";
            this.ON_btn.UseVisualStyleBackColor = true;
            this.ON_btn.Click += new System.EventHandler(this.ON_btn_Click);
            // 
            // Mode_clb
            // 
            this.Mode_clb.CheckOnClick = true;
            resources.ApplyResources(this.Mode_clb, "Mode_clb");
            this.Mode_clb.ForeColor = System.Drawing.SystemColors.WindowText;
            this.Mode_clb.FormattingEnabled = true;
            this.Mode_clb.Name = "Mode_clb";
            // 
            // tabStatus
            // 
            resources.ApplyResources(this.tabStatus, "tabStatus");
            this.tabStatus.Name = "tabStatus";
            this.tabStatus.Paint += new System.Windows.Forms.PaintEventHandler(this.tabStatus_Paint);
            // 
            // tabServo
            // 
            this.tabServo.Controls.Add(this.flowLayoutPanelServos);
            resources.ApplyResources(this.tabServo, "tabServo");
            this.tabServo.Name = "tabServo";
            this.tabServo.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanelServos
            // 
            resources.ApplyResources(this.flowLayoutPanelServos, "flowLayoutPanelServos");
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions1);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions2);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions3);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions4);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions5);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions6);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions7);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions8);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions9);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions10);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions11);
            this.flowLayoutPanelServos.Controls.Add(this.servoOptions12);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions1);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions2);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions3);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions4);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions5);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions6);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions7);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions8);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions9);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions10);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions11);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions12);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions13);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions14);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions15);
            this.flowLayoutPanelServos.Controls.Add(this.relayOptions16);
            this.flowLayoutPanelServos.Name = "flowLayoutPanelServos";
            // 
            // servoOptions1
            // 
            resources.ApplyResources(this.servoOptions1, "servoOptions1");
            this.servoOptions1.Name = "servoOptions1";
            this.servoOptions1.thisservo = 5;
            // 
            // servoOptions2
            // 
            resources.ApplyResources(this.servoOptions2, "servoOptions2");
            this.servoOptions2.Name = "servoOptions2";
            this.servoOptions2.thisservo = 6;
            // 
            // servoOptions3
            // 
            resources.ApplyResources(this.servoOptions3, "servoOptions3");
            this.servoOptions3.Name = "servoOptions3";
            this.servoOptions3.thisservo = 7;
            // 
            // servoOptions4
            // 
            resources.ApplyResources(this.servoOptions4, "servoOptions4");
            this.servoOptions4.Name = "servoOptions4";
            this.servoOptions4.thisservo = 8;
            // 
            // servoOptions5
            // 
            resources.ApplyResources(this.servoOptions5, "servoOptions5");
            this.servoOptions5.Name = "servoOptions5";
            this.servoOptions5.thisservo = 9;
            // 
            // servoOptions6
            // 
            resources.ApplyResources(this.servoOptions6, "servoOptions6");
            this.servoOptions6.Name = "servoOptions6";
            this.servoOptions6.thisservo = 10;
            // 
            // servoOptions7
            // 
            resources.ApplyResources(this.servoOptions7, "servoOptions7");
            this.servoOptions7.Name = "servoOptions7";
            this.servoOptions7.thisservo = 11;
            // 
            // servoOptions8
            // 
            resources.ApplyResources(this.servoOptions8, "servoOptions8");
            this.servoOptions8.Name = "servoOptions8";
            this.servoOptions8.thisservo = 12;
            // 
            // servoOptions9
            // 
            resources.ApplyResources(this.servoOptions9, "servoOptions9");
            this.servoOptions9.Name = "servoOptions9";
            this.servoOptions9.thisservo = 13;
            // 
            // servoOptions10
            // 
            resources.ApplyResources(this.servoOptions10, "servoOptions10");
            this.servoOptions10.Name = "servoOptions10";
            this.servoOptions10.thisservo = 14;
            // 
            // servoOptions11
            // 
            resources.ApplyResources(this.servoOptions11, "servoOptions11");
            this.servoOptions11.Name = "servoOptions11";
            this.servoOptions11.thisservo = 15;
            // 
            // servoOptions12
            // 
            resources.ApplyResources(this.servoOptions12, "servoOptions12");
            this.servoOptions12.Name = "servoOptions12";
            this.servoOptions12.thisservo = 16;
            // 
            // relayOptions1
            // 
            resources.ApplyResources(this.relayOptions1, "relayOptions1");
            this.relayOptions1.Name = "relayOptions1";
            this.relayOptions1.thisrelay = 0;
            // 
            // relayOptions2
            // 
            resources.ApplyResources(this.relayOptions2, "relayOptions2");
            this.relayOptions2.Name = "relayOptions2";
            this.relayOptions2.thisrelay = 1;
            // 
            // relayOptions3
            // 
            resources.ApplyResources(this.relayOptions3, "relayOptions3");
            this.relayOptions3.Name = "relayOptions3";
            this.relayOptions3.thisrelay = 2;
            // 
            // relayOptions4
            // 
            resources.ApplyResources(this.relayOptions4, "relayOptions4");
            this.relayOptions4.Name = "relayOptions4";
            this.relayOptions4.thisrelay = 3;
            // 
            // relayOptions5
            // 
            resources.ApplyResources(this.relayOptions5, "relayOptions5");
            this.relayOptions5.Name = "relayOptions5";
            this.relayOptions5.thisrelay = 4;
            // 
            // relayOptions6
            // 
            resources.ApplyResources(this.relayOptions6, "relayOptions6");
            this.relayOptions6.Name = "relayOptions6";
            this.relayOptions6.thisrelay = 5;
            // 
            // relayOptions7
            // 
            resources.ApplyResources(this.relayOptions7, "relayOptions7");
            this.relayOptions7.Name = "relayOptions7";
            this.relayOptions7.thisrelay = 6;
            // 
            // relayOptions8
            // 
            resources.ApplyResources(this.relayOptions8, "relayOptions8");
            this.relayOptions8.Name = "relayOptions8";
            this.relayOptions8.thisrelay = 7;
            // 
            // relayOptions9
            // 
            resources.ApplyResources(this.relayOptions9, "relayOptions9");
            this.relayOptions9.Name = "relayOptions9";
            this.relayOptions9.thisrelay = 8;
            // 
            // relayOptions10
            // 
            resources.ApplyResources(this.relayOptions10, "relayOptions10");
            this.relayOptions10.Name = "relayOptions10";
            this.relayOptions10.thisrelay = 9;
            // 
            // relayOptions11
            // 
            resources.ApplyResources(this.relayOptions11, "relayOptions11");
            this.relayOptions11.Name = "relayOptions11";
            this.relayOptions11.thisrelay = 10;
            // 
            // relayOptions12
            // 
            resources.ApplyResources(this.relayOptions12, "relayOptions12");
            this.relayOptions12.Name = "relayOptions12";
            this.relayOptions12.thisrelay = 11;
            // 
            // relayOptions13
            // 
            resources.ApplyResources(this.relayOptions13, "relayOptions13");
            this.relayOptions13.Name = "relayOptions13";
            this.relayOptions13.thisrelay = 12;
            // 
            // relayOptions14
            // 
            resources.ApplyResources(this.relayOptions14, "relayOptions14");
            this.relayOptions14.Name = "relayOptions14";
            this.relayOptions14.thisrelay = 13;
            // 
            // relayOptions15
            // 
            resources.ApplyResources(this.relayOptions15, "relayOptions15");
            this.relayOptions15.Name = "relayOptions15";
            this.relayOptions15.thisrelay = 14;
            // 
            // relayOptions16
            // 
            resources.ApplyResources(this.relayOptions16, "relayOptions16");
            this.relayOptions16.Name = "relayOptions16";
            this.relayOptions16.thisrelay = 15;
            // 
            // tabAuxFunction
            // 
            this.tabAuxFunction.Controls.Add(this.flowLayoutPanel1);
            resources.ApplyResources(this.tabAuxFunction, "tabAuxFunction");
            this.tabAuxFunction.Name = "tabAuxFunction";
            this.tabAuxFunction.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.auxOptions1);
            this.flowLayoutPanel1.Controls.Add(this.auxOptions2);
            this.flowLayoutPanel1.Controls.Add(this.auxOptions3);
            this.flowLayoutPanel1.Controls.Add(this.auxOptions4);
            this.flowLayoutPanel1.Controls.Add(this.auxOptions5);
            this.flowLayoutPanel1.Controls.Add(this.auxOptions6);
            this.flowLayoutPanel1.Controls.Add(this.auxOptions7);
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // auxOptions1
            // 
            resources.ApplyResources(this.auxOptions1, "auxOptions1");
            this.auxOptions1.Name = "auxOptions1";
            // 
            // auxOptions2
            // 
            resources.ApplyResources(this.auxOptions2, "auxOptions2");
            this.auxOptions2.Name = "auxOptions2";
            // 
            // auxOptions3
            // 
            resources.ApplyResources(this.auxOptions3, "auxOptions3");
            this.auxOptions3.Name = "auxOptions3";
            // 
            // auxOptions4
            // 
            resources.ApplyResources(this.auxOptions4, "auxOptions4");
            this.auxOptions4.Name = "auxOptions4";
            // 
            // auxOptions5
            // 
            resources.ApplyResources(this.auxOptions5, "auxOptions5");
            this.auxOptions5.Name = "auxOptions5";
            // 
            // auxOptions6
            // 
            resources.ApplyResources(this.auxOptions6, "auxOptions6");
            this.auxOptions6.Name = "auxOptions6";
            // 
            // auxOptions7
            // 
            resources.ApplyResources(this.auxOptions7, "auxOptions7");
            this.auxOptions7.Name = "auxOptions7";
            // 
            // tabScripts
            // 
            this.tabScripts.Controls.Add(this.checkBoxRedirectOutput);
            this.tabScripts.Controls.Add(this.BUT_edit_selected);
            this.tabScripts.Controls.Add(this.labelSelectedScript);
            this.tabScripts.Controls.Add(this.BUT_run_script);
            this.tabScripts.Controls.Add(this.BUT_abort_script);
            this.tabScripts.Controls.Add(this.labelScriptStatus);
            this.tabScripts.Controls.Add(this.BUT_select_script);
            resources.ApplyResources(this.tabScripts, "tabScripts");
            this.tabScripts.Name = "tabScripts";
            this.tabScripts.UseVisualStyleBackColor = true;
            // 
            // checkBoxRedirectOutput
            // 
            resources.ApplyResources(this.checkBoxRedirectOutput, "checkBoxRedirectOutput");
            this.checkBoxRedirectOutput.Checked = true;
            this.checkBoxRedirectOutput.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxRedirectOutput.Name = "checkBoxRedirectOutput";
            this.checkBoxRedirectOutput.UseVisualStyleBackColor = true;
            // 
            // BUT_edit_selected
            // 
            this.BUT_edit_selected.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_edit_selected.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_edit_selected.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_edit_selected.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_edit_selected.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_edit_selected, "BUT_edit_selected");
            this.BUT_edit_selected.Name = "BUT_edit_selected";
            this.BUT_edit_selected.TextColor = System.Drawing.Color.White;
            this.BUT_edit_selected.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_edit_selected.UseVisualStyleBackColor = true;
            this.BUT_edit_selected.Click += new System.EventHandler(this.BUT_edit_selected_Click);
            // 
            // labelSelectedScript
            // 
            resources.ApplyResources(this.labelSelectedScript, "labelSelectedScript");
            this.labelSelectedScript.Name = "labelSelectedScript";
            // 
            // BUT_run_script
            // 
            this.BUT_run_script.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_run_script.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_run_script.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_run_script.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_run_script.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_run_script, "BUT_run_script");
            this.BUT_run_script.Name = "BUT_run_script";
            this.BUT_run_script.TextColor = System.Drawing.Color.White;
            this.BUT_run_script.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_run_script.UseVisualStyleBackColor = true;
            this.BUT_run_script.Click += new System.EventHandler(this.BUT_run_script_Click);
            // 
            // BUT_abort_script
            // 
            this.BUT_abort_script.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_abort_script.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_abort_script.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_abort_script.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_abort_script.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_abort_script, "BUT_abort_script");
            this.BUT_abort_script.Name = "BUT_abort_script";
            this.BUT_abort_script.TextColor = System.Drawing.Color.White;
            this.BUT_abort_script.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_abort_script.UseVisualStyleBackColor = true;
            this.BUT_abort_script.Click += new System.EventHandler(this.BUT_abort_script_Click);
            // 
            // labelScriptStatus
            // 
            resources.ApplyResources(this.labelScriptStatus, "labelScriptStatus");
            this.labelScriptStatus.Name = "labelScriptStatus";
            // 
            // BUT_select_script
            // 
            this.BUT_select_script.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_select_script.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_select_script.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_select_script.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_select_script.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_select_script, "BUT_select_script");
            this.BUT_select_script.Name = "BUT_select_script";
            this.BUT_select_script.TextColor = System.Drawing.Color.White;
            this.BUT_select_script.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_select_script.UseVisualStyleBackColor = true;
            this.BUT_select_script.Click += new System.EventHandler(this.BUT_select_script_Click);
            // 
            // tabPayload
            // 
            this.tabPayload.Controls.Add(this.BUT_GimbalVideo);
            this.tabPayload.Controls.Add(this.groupBoxRoll);
            this.tabPayload.Controls.Add(this.groupBoxYaw);
            this.tabPayload.Controls.Add(this.BUT_resetGimbalPos);
            this.tabPayload.Controls.Add(this.groupBoxPitch);
            resources.ApplyResources(this.tabPayload, "tabPayload");
            this.tabPayload.Name = "tabPayload";
            this.tabPayload.UseVisualStyleBackColor = true;
            // 
            // BUT_GimbalVideo
            // 
            this.BUT_GimbalVideo.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_GimbalVideo.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_GimbalVideo.ColorMouseDown = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.BUT_GimbalVideo.ColorMouseOver = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            resources.ApplyResources(this.BUT_GimbalVideo, "BUT_GimbalVideo");
            this.BUT_GimbalVideo.Name = "BUT_GimbalVideo";
            this.BUT_GimbalVideo.TextColor = System.Drawing.Color.White;
            this.BUT_GimbalVideo.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_GimbalVideo.UseVisualStyleBackColor = true;
            this.BUT_GimbalVideo.Click += new System.EventHandler(this.gimbalVideoPopOutToolStripMenuItem_Click);
            // 
            // groupBoxRoll
            // 
            this.groupBoxRoll.Controls.Add(this.TXT_gimbalRollPos);
            this.groupBoxRoll.Controls.Add(this.trackBarRoll);
            resources.ApplyResources(this.groupBoxRoll, "groupBoxRoll");
            this.groupBoxRoll.Name = "groupBoxRoll";
            this.groupBoxRoll.TabStop = false;
            // 
            // TXT_gimbalRollPos
            // 
            this.TXT_gimbalRollPos.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourcePayloadTab, "campointb", true));
            resources.ApplyResources(this.TXT_gimbalRollPos, "TXT_gimbalRollPos");
            this.TXT_gimbalRollPos.Name = "TXT_gimbalRollPos";
            // 
            // bindingSourcePayloadTab
            // 
            this.bindingSourcePayloadTab.DataSource = typeof(MissionPlanner.CurrentState);
            // 
            // trackBarRoll
            // 
            resources.ApplyResources(this.trackBarRoll, "trackBarRoll");
            this.trackBarRoll.LargeChange = 10;
            this.trackBarRoll.Maximum = 90;
            this.trackBarRoll.Minimum = -90;
            this.trackBarRoll.Name = "trackBarRoll";
            this.trackBarRoll.TickFrequency = 10;
            this.trackBarRoll.Scroll += new System.EventHandler(this.gimbalTrackbar_Scroll);
            // 
            // groupBoxYaw
            // 
            this.groupBoxYaw.Controls.Add(this.TXT_gimbalYawPos);
            this.groupBoxYaw.Controls.Add(this.trackBarYaw);
            resources.ApplyResources(this.groupBoxYaw, "groupBoxYaw");
            this.groupBoxYaw.Name = "groupBoxYaw";
            this.groupBoxYaw.TabStop = false;
            // 
            // TXT_gimbalYawPos
            // 
            this.TXT_gimbalYawPos.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourcePayloadTab, "campointc", true));
            resources.ApplyResources(this.TXT_gimbalYawPos, "TXT_gimbalYawPos");
            this.TXT_gimbalYawPos.Name = "TXT_gimbalYawPos";
            // 
            // trackBarYaw
            // 
            resources.ApplyResources(this.trackBarYaw, "trackBarYaw");
            this.trackBarYaw.LargeChange = 10;
            this.trackBarYaw.Maximum = 180;
            this.trackBarYaw.Minimum = -180;
            this.trackBarYaw.Name = "trackBarYaw";
            this.trackBarYaw.TickFrequency = 10;
            this.trackBarYaw.Scroll += new System.EventHandler(this.gimbalTrackbar_Scroll);
            // 
            // BUT_resetGimbalPos
            // 
            this.BUT_resetGimbalPos.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_resetGimbalPos.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_resetGimbalPos.ColorMouseDown = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.BUT_resetGimbalPos.ColorMouseOver = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            resources.ApplyResources(this.BUT_resetGimbalPos, "BUT_resetGimbalPos");
            this.BUT_resetGimbalPos.Name = "BUT_resetGimbalPos";
            this.BUT_resetGimbalPos.TextColor = System.Drawing.Color.White;
            this.BUT_resetGimbalPos.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_resetGimbalPos.UseVisualStyleBackColor = true;
            this.BUT_resetGimbalPos.Click += new System.EventHandler(this.BUT_resetGimbalPos_Click);
            // 
            // groupBoxPitch
            // 
            this.groupBoxPitch.Controls.Add(this.trackBarPitch);
            this.groupBoxPitch.Controls.Add(this.TXT_gimbalPitchPos);
            resources.ApplyResources(this.groupBoxPitch, "groupBoxPitch");
            this.groupBoxPitch.Name = "groupBoxPitch";
            this.groupBoxPitch.TabStop = false;
            // 
            // trackBarPitch
            // 
            resources.ApplyResources(this.trackBarPitch, "trackBarPitch");
            this.trackBarPitch.LargeChange = 10;
            this.trackBarPitch.Maximum = 90;
            this.trackBarPitch.Minimum = -90;
            this.trackBarPitch.Name = "trackBarPitch";
            this.trackBarPitch.SmallChange = 5;
            this.trackBarPitch.TickFrequency = 10;
            this.trackBarPitch.Scroll += new System.EventHandler(this.gimbalTrackbar_Scroll);
            // 
            // TXT_gimbalPitchPos
            // 
            this.TXT_gimbalPitchPos.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourcePayloadTab, "campointa", true));
            resources.ApplyResources(this.TXT_gimbalPitchPos, "TXT_gimbalPitchPos");
            this.TXT_gimbalPitchPos.Name = "TXT_gimbalPitchPos";
            // 
            // tabTLogs
            // 
            this.tabTLogs.Controls.Add(this.tableLayoutPaneltlogs);
            resources.ApplyResources(this.tabTLogs, "tabTLogs");
            this.tabTLogs.Name = "tabTLogs";
            this.tabTLogs.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPaneltlogs
            // 
            resources.ApplyResources(this.tableLayoutPaneltlogs, "tableLayoutPaneltlogs");
            this.tableLayoutPaneltlogs.Controls.Add(this.panel2, 1, 2);
            this.tableLayoutPaneltlogs.Controls.Add(this.BUT_loadtelem, 0, 0);
            this.tableLayoutPaneltlogs.Controls.Add(this.lbl_playbackspeed, 2, 2);
            this.tableLayoutPaneltlogs.Controls.Add(this.lbl_logpercent, 2, 1);
            this.tableLayoutPaneltlogs.Controls.Add(this.LBL_logfn, 1, 0);
            this.tableLayoutPaneltlogs.Controls.Add(this.BUT_log2kml, 0, 2);
            this.tableLayoutPaneltlogs.Controls.Add(this.BUT_playlog, 0, 1);
            this.tableLayoutPaneltlogs.Controls.Add(this.tracklog, 1, 1);
            this.tableLayoutPaneltlogs.Name = "tableLayoutPaneltlogs";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.BUT_speed10);
            this.panel2.Controls.Add(this.BUT_speed5);
            this.panel2.Controls.Add(this.BUT_speed2);
            this.panel2.Controls.Add(this.BUT_speed1);
            this.panel2.Controls.Add(this.BUT_speed1_2);
            this.panel2.Controls.Add(this.BUT_speed1_4);
            this.panel2.Controls.Add(this.BUT_speed1_10);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // BUT_speed10
            // 
            this.BUT_speed10.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed10.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed10.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_speed10.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_speed10.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_speed10, "BUT_speed10");
            this.BUT_speed10.Name = "BUT_speed10";
            this.BUT_speed10.Tag = "10";
            this.BUT_speed10.TextColor = System.Drawing.Color.White;
            this.BUT_speed10.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_speed10.UseVisualStyleBackColor = true;
            this.BUT_speed10.Click += new System.EventHandler(this.BUT_speed1_Click);
            // 
            // BUT_speed5
            // 
            this.BUT_speed5.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed5.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed5.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_speed5.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_speed5.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_speed5, "BUT_speed5");
            this.BUT_speed5.Name = "BUT_speed5";
            this.BUT_speed5.Tag = "5";
            this.BUT_speed5.TextColor = System.Drawing.Color.White;
            this.BUT_speed5.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_speed5.UseVisualStyleBackColor = true;
            this.BUT_speed5.Click += new System.EventHandler(this.BUT_speed1_Click);
            // 
            // BUT_speed2
            // 
            this.BUT_speed2.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed2.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed2.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_speed2.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_speed2.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_speed2, "BUT_speed2");
            this.BUT_speed2.Name = "BUT_speed2";
            this.BUT_speed2.Tag = "2";
            this.BUT_speed2.TextColor = System.Drawing.Color.White;
            this.BUT_speed2.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_speed2.UseVisualStyleBackColor = true;
            this.BUT_speed2.Click += new System.EventHandler(this.BUT_speed1_Click);
            // 
            // BUT_speed1
            // 
            this.BUT_speed1.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed1.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed1.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_speed1.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_speed1.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_speed1, "BUT_speed1");
            this.BUT_speed1.Name = "BUT_speed1";
            this.BUT_speed1.Tag = "1";
            this.BUT_speed1.TextColor = System.Drawing.Color.White;
            this.BUT_speed1.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_speed1.UseVisualStyleBackColor = true;
            this.BUT_speed1.Click += new System.EventHandler(this.BUT_speed1_Click);
            // 
            // BUT_speed1_2
            // 
            this.BUT_speed1_2.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed1_2.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed1_2.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_speed1_2.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_speed1_2.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_speed1_2, "BUT_speed1_2");
            this.BUT_speed1_2.Name = "BUT_speed1_2";
            this.BUT_speed1_2.Tag = "0.5";
            this.BUT_speed1_2.TextColor = System.Drawing.Color.White;
            this.BUT_speed1_2.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_speed1_2.UseVisualStyleBackColor = true;
            this.BUT_speed1_2.Click += new System.EventHandler(this.BUT_speed1_Click);
            // 
            // BUT_speed1_4
            // 
            this.BUT_speed1_4.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed1_4.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed1_4.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_speed1_4.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_speed1_4.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_speed1_4, "BUT_speed1_4");
            this.BUT_speed1_4.Name = "BUT_speed1_4";
            this.BUT_speed1_4.Tag = "0.25";
            this.BUT_speed1_4.TextColor = System.Drawing.Color.White;
            this.BUT_speed1_4.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_speed1_4.UseVisualStyleBackColor = true;
            this.BUT_speed1_4.Click += new System.EventHandler(this.BUT_speed1_Click);
            // 
            // BUT_speed1_10
            // 
            this.BUT_speed1_10.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed1_10.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_speed1_10.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_speed1_10.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_speed1_10.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_speed1_10, "BUT_speed1_10");
            this.BUT_speed1_10.Name = "BUT_speed1_10";
            this.BUT_speed1_10.Tag = "0.1";
            this.BUT_speed1_10.TextColor = System.Drawing.Color.White;
            this.BUT_speed1_10.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_speed1_10.UseVisualStyleBackColor = true;
            this.BUT_speed1_10.Click += new System.EventHandler(this.BUT_speed1_Click);
            // 
            // BUT_loadtelem
            // 
            this.BUT_loadtelem.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_loadtelem.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_loadtelem.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_loadtelem.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_loadtelem.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_loadtelem, "BUT_loadtelem");
            this.BUT_loadtelem.Name = "BUT_loadtelem";
            this.BUT_loadtelem.TextColor = System.Drawing.Color.White;
            this.BUT_loadtelem.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_loadtelem.UseVisualStyleBackColor = true;
            this.BUT_loadtelem.Click += new System.EventHandler(this.BUT_loadtelem_Click);
            // 
            // lbl_playbackspeed
            // 
            resources.ApplyResources(this.lbl_playbackspeed, "lbl_playbackspeed");
            this.lbl_playbackspeed.Name = "lbl_playbackspeed";
            // 
            // lbl_logpercent
            // 
            resources.ApplyResources(this.lbl_logpercent, "lbl_logpercent");
            this.lbl_logpercent.Name = "lbl_logpercent";
            // 
            // LBL_logfn
            // 
            this.tableLayoutPaneltlogs.SetColumnSpan(this.LBL_logfn, 2);
            resources.ApplyResources(this.LBL_logfn, "LBL_logfn");
            this.LBL_logfn.Name = "LBL_logfn";
            // 
            // BUT_log2kml
            // 
            this.BUT_log2kml.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_log2kml.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_log2kml.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_log2kml.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_log2kml.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_log2kml, "BUT_log2kml");
            this.BUT_log2kml.Name = "BUT_log2kml";
            this.BUT_log2kml.TextColor = System.Drawing.Color.White;
            this.BUT_log2kml.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_log2kml.UseVisualStyleBackColor = true;
            this.BUT_log2kml.Click += new System.EventHandler(this.BUT_log2kml_Click);
            // 
            // BUT_playlog
            // 
            this.BUT_playlog.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_playlog.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_playlog.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_playlog.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_playlog.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_playlog, "BUT_playlog");
            this.BUT_playlog.Name = "BUT_playlog";
            this.BUT_playlog.TextColor = System.Drawing.Color.White;
            this.BUT_playlog.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_playlog.UseVisualStyleBackColor = true;
            this.BUT_playlog.Click += new System.EventHandler(this.BUT_playlog_Click);
            // 
            // tracklog
            // 
            resources.ApplyResources(this.tracklog, "tracklog");
            this.tracklog.Maximum = 100;
            this.tracklog.Name = "tracklog";
            this.tracklog.TickFrequency = 5;
            this.tracklog.Scroll += new System.EventHandler(this.tracklog_Scroll);
            // 
            // tablogbrowse
            // 
            this.tablogbrowse.Controls.Add(this.tableLayoutPanel2);
            resources.ApplyResources(this.tablogbrowse, "tablogbrowse");
            this.tablogbrowse.Name = "tablogbrowse";
            this.tablogbrowse.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
            this.tableLayoutPanel2.Controls.Add(this.BUT_DFMavlink, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.BUT_georefimage, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.BUT_logbrowse, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.BUT_matlab, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.but_bintolog, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.but_dflogtokml, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.BUT_loganalysis, 2, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // BUT_DFMavlink
            // 
            this.BUT_DFMavlink.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_DFMavlink.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_DFMavlink.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_DFMavlink.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_DFMavlink.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_DFMavlink, "BUT_DFMavlink");
            this.BUT_DFMavlink.Name = "BUT_DFMavlink";
            this.BUT_DFMavlink.TextColor = System.Drawing.Color.White;
            this.BUT_DFMavlink.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_DFMavlink.UseVisualStyleBackColor = true;
            this.BUT_DFMavlink.Click += new System.EventHandler(this.BUT_DFMavlink_Click);
            // 
            // BUT_georefimage
            // 
            this.BUT_georefimage.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_georefimage.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_georefimage.ColorMouseDown = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.BUT_georefimage.ColorMouseOver = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            resources.ApplyResources(this.BUT_georefimage, "BUT_georefimage");
            this.BUT_georefimage.Name = "BUT_georefimage";
            this.BUT_georefimage.TextColor = System.Drawing.Color.White;
            this.BUT_georefimage.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_georefimage.Click += new System.EventHandler(this.BUT_georefimage_Click);
            // 
            // BUT_logbrowse
            // 
            this.BUT_logbrowse.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_logbrowse.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_logbrowse.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_logbrowse.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_logbrowse.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_logbrowse, "BUT_logbrowse");
            this.BUT_logbrowse.Name = "BUT_logbrowse";
            this.BUT_logbrowse.TextColor = System.Drawing.Color.White;
            this.BUT_logbrowse.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_logbrowse.UseVisualStyleBackColor = true;
            this.BUT_logbrowse.Click += new System.EventHandler(this.BUT_logbrowse_Click);
            // 
            // BUT_matlab
            // 
            this.BUT_matlab.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_matlab.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_matlab.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_matlab.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_matlab.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_matlab, "BUT_matlab");
            this.BUT_matlab.Name = "BUT_matlab";
            this.BUT_matlab.TextColor = System.Drawing.Color.White;
            this.BUT_matlab.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_matlab.UseVisualStyleBackColor = true;
            this.BUT_matlab.Click += new System.EventHandler(this.BUT_matlab_Click);
            // 
            // but_bintolog
            // 
            this.but_bintolog.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.but_bintolog.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.but_bintolog.ColorMouseDown = System.Drawing.Color.Empty;
            this.but_bintolog.ColorMouseOver = System.Drawing.Color.Empty;
            this.but_bintolog.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.but_bintolog, "but_bintolog");
            this.but_bintolog.Name = "but_bintolog";
            this.but_bintolog.TextColor = System.Drawing.Color.White;
            this.but_bintolog.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.but_bintolog.UseVisualStyleBackColor = true;
            this.but_bintolog.Click += new System.EventHandler(this.but_bintolog_Click);
            // 
            // but_dflogtokml
            // 
            this.but_dflogtokml.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.but_dflogtokml.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.but_dflogtokml.ColorMouseDown = System.Drawing.Color.Empty;
            this.but_dflogtokml.ColorMouseOver = System.Drawing.Color.Empty;
            this.but_dflogtokml.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.but_dflogtokml, "but_dflogtokml");
            this.but_dflogtokml.Name = "but_dflogtokml";
            this.but_dflogtokml.TextColor = System.Drawing.Color.White;
            this.but_dflogtokml.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.but_dflogtokml.UseVisualStyleBackColor = true;
            this.but_dflogtokml.Click += new System.EventHandler(this.but_dflogtokml_Click);
            // 
            // BUT_loganalysis
            // 
            this.BUT_loganalysis.BGGradBot = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_loganalysis.BGGradTop = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(125)))), ((int)(((byte)(255)))));
            this.BUT_loganalysis.ColorMouseDown = System.Drawing.Color.Empty;
            this.BUT_loganalysis.ColorMouseOver = System.Drawing.Color.Empty;
            this.BUT_loganalysis.ColorNotEnabled = System.Drawing.Color.Empty;
            resources.ApplyResources(this.BUT_loganalysis, "BUT_loganalysis");
            this.BUT_loganalysis.Name = "BUT_loganalysis";
            this.BUT_loganalysis.TextColor = System.Drawing.Color.White;
            this.BUT_loganalysis.TextColorNotEnabled = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(87)))), ((int)(((byte)(4)))));
            this.BUT_loganalysis.UseVisualStyleBackColor = true;
            this.BUT_loganalysis.Click += new System.EventHandler(this.BUT_loganalysis_Click);
            // 
            // tabPage_Dynamics
            // 
            this.tabPage_Dynamics.Controls.Add(this.tableLayoutPanel3);
            resources.ApplyResources(this.tabPage_Dynamics, "tabPage_Dynamics");
            this.tabPage_Dynamics.Name = "tabPage_Dynamics";
            this.tabPage_Dynamics.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            resources.ApplyResources(this.tableLayoutPanel3, "tableLayoutPanel3");
            this.tableLayoutPanel3.Controls.Add(this.pictureBox_roll, 0, 6);
            this.tableLayoutPanel3.Controls.Add(this.lbl_yaw, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.tb_battery, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.label7, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.tb_Speed, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.tb_Altitude, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label_Altitude, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.lbl_Speed, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.pictureBox_yaw, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this.tb_yaw, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.textBox1, 1, 6);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            // 
            // pictureBox_roll
            // 
            this.pictureBox_roll.BackColor = System.Drawing.Color.CornflowerBlue;
            resources.ApplyResources(this.pictureBox_roll, "pictureBox_roll");
            this.pictureBox_roll.Name = "pictureBox_roll";
            this.pictureBox_roll.TabStop = false;
            // 
            // lbl_yaw
            // 
            resources.ApplyResources(this.lbl_yaw, "lbl_yaw");
            this.lbl_yaw.Name = "lbl_yaw";
            // 
            // tb_battery
            // 
            resources.ApplyResources(this.tb_battery, "tb_battery");
            this.tb_battery.Name = "tb_battery";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // tb_Speed
            // 
            this.tb_Speed.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceHud, "groundspeed", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged, "", "0.0 m/s"));
            resources.ApplyResources(this.tb_Speed, "tb_Speed");
            this.tb_Speed.Name = "tb_Speed";
            // 
            // bindingSourceHud
            // 
            this.bindingSourceHud.DataSource = typeof(MissionPlanner.CurrentState);
            // 
            // tb_Altitude
            // 
            this.tb_Altitude.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bindingSourceHud, "alt", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged, "", "0.0 m"));
            resources.ApplyResources(this.tb_Altitude, "tb_Altitude");
            this.tb_Altitude.Name = "tb_Altitude";
            // 
            // label_Altitude
            // 
            resources.ApplyResources(this.label_Altitude, "label_Altitude");
            this.label_Altitude.Name = "label_Altitude";
            // 
            // lbl_Speed
            // 
            resources.ApplyResources(this.lbl_Speed, "lbl_Speed");
            this.lbl_Speed.Name = "lbl_Speed";
            // 
            // pictureBox_yaw
            // 
            this.pictureBox_yaw.BackColor = System.Drawing.Color.CornflowerBlue;
            resources.ApplyResources(this.pictureBox_yaw, "pictureBox_yaw");
            this.pictureBox_yaw.Name = "pictureBox_yaw";
            this.pictureBox_yaw.TabStop = false;
            // 
            // tb_yaw
            // 
            resources.ApplyResources(this.tb_yaw, "tb_yaw");
            this.tb_yaw.Name = "tb_yaw";
            // 
            // textBox1
            // 
            resources.ApplyResources(this.textBox1, "textBox1");
            this.textBox1.Name = "textBox1";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // tabPage_hud1
            // 
            this.tabPage_hud1.Controls.Add(this.hud1);
            resources.ApplyResources(this.tabPage_hud1, "tabPage_hud1");
            this.tabPage_hud1.Name = "tabPage_hud1";
            this.tabPage_hud1.UseVisualStyleBackColor = true;
            // 
            // hud1
            // 
            this.hud1.airspeed = 0F;
            this.hud1.alt = 0F;
            this.hud1.altunit = null;
            this.hud1.AOA = 0F;
            this.hud1.BackColor = System.Drawing.Color.Black;
            this.hud1.batterycellcount = 4;
            this.hud1.batterylevel = 0F;
            this.hud1.batterylevel2 = 0F;
            this.hud1.batteryon2 = true;
            this.hud1.batteryremaining = 0F;
            this.hud1.batteryremaining2 = 0F;
            this.hud1.bgimage = null;
            this.hud1.connected = false;
            this.hud1.ContextMenuStrip = this.contextMenuStripHud;
            this.hud1.critAOA = 25F;
            this.hud1.criticalvoltagealert = false;
            this.hud1.critSSA = 30F;
            this.hud1.current = 0F;
            this.hud1.current2 = 0F;
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("airspeed", this.bindingSourceHud, "airspeed", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("alt", this.bindingSourceHud, "alt", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("load", this.bindingSourceHud, "load", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("batterylevel", this.bindingSourceHud, "battery_voltage", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("batteryremaining", this.bindingSourceHud, "battery_remaining", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("connected", this.bindingSourceHud, "connected", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("current", this.bindingSourceHud, "current", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("batterylevel2", this.bindingSourceHud, "battery_voltage2", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("batteryremaining2", this.bindingSourceHud, "battery_remaining2", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("current2", this.bindingSourceHud, "current2", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("datetime", this.bindingSourceHud, "datetime", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("disttowp", this.bindingSourceHud, "wp_dist", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("ekfstatus", this.bindingSourceHud, "ekfstatus", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("gpsfix", this.bindingSourceHud, "gpsstatus", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("gpsfix2", this.bindingSourceHud, "gpsstatus2", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("gpshdop", this.bindingSourceHud, "gpshdop", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("gpshdop2", this.bindingSourceHud, "gpshdop2", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("groundalt", this.bindingSourceHud, "HomeAlt", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("groundcourse", this.bindingSourceHud, "groundcourse", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("groundspeed", this.bindingSourceHud, "groundspeed", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("heading", this.bindingSourceHud, "yaw", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("linkqualitygcs", this.bindingSourceHud, "linkqualitygcs", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("message", this.bindingSourceHud, "messageHigh", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("messageSeverity", this.bindingSourceHud, "messageHighSeverity", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("navpitch", this.bindingSourceHud, "nav_pitch", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("navroll", this.bindingSourceHud, "nav_roll", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("pitch", this.bindingSourceHud, "pitch", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("prearmstatus", this.bindingSourceHud, "prearmstatus", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("roll", this.bindingSourceHud, "roll", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("safetyactive", this.bindingSourceHud, "safetyactive", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("status", this.bindingSourceHud, "armed", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("targetalt", this.bindingSourceHud, "targetalt", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("targetheading", this.bindingSourceHud, "nav_bearing", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("targetspeed", this.bindingSourceHud, "targetairspeed", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("turnrate", this.bindingSourceHud, "turnrate", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("verticalspeed", this.bindingSourceHud, "verticalspeed", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("vibex", this.bindingSourceHud, "vibex", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("vibey", this.bindingSourceHud, "vibey", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("vibez", this.bindingSourceHud, "vibez", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("wpno", this.bindingSourceHud, "wpno", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("xtrack_error", this.bindingSourceHud, "xtrack_error", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("AOA", this.bindingSourceHud, "AOA", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("SSA", this.bindingSourceHud, "SSA", true));
            this.hud1.DataBindings.Add(new System.Windows.Forms.Binding("critAOA", this.bindingSourceHud, "crit_AOA", true));
            this.hud1.datetime = new System.DateTime(((long)(0)));
            this.hud1.displayAOASSA = false;
            this.hud1.displayCellVoltage = false;
            this.hud1.displayicons = false;
            this.hud1.disttowp = 0F;
            this.hud1.distunit = null;
            resources.ApplyResources(this.hud1, "hud1");
            this.hud1.ekfstatus = 0F;
            this.hud1.failsafe = false;
            this.hud1.gpsfix = 0F;
            this.hud1.gpsfix2 = 0F;
            this.hud1.gpshdop = 0F;
            this.hud1.gpshdop2 = 0F;
            this.hud1.groundalt = 0F;
            this.hud1.groundColor1 = System.Drawing.Color.Black;
            this.hud1.groundColor2 = System.Drawing.Color.Black;
            this.hud1.groundcourse = 0F;
            this.hud1.groundspeed = 0F;
            this.hud1.heading = 0F;
            this.hud1.hudcolor = System.Drawing.Color.LightGray;
            this.hud1.KeepAspectRatio = true;
            this.hud1.linkqualitygcs = 0F;
            this.hud1.load = 0F;
            this.hud1.lowairspeed = false;
            this.hud1.lowgroundspeed = false;
            this.hud1.lowvoltagealert = false;
            this.hud1.message = "";
            this.hud1.messageSeverity = MAVLink.MAV_SEVERITY.EMERGENCY;
            this.hud1.mode = "Unknown";
            this.hud1.Name = "hud1";
            this.hud1.navpitch = 0F;
            this.hud1.navroll = 0F;
            this.hud1.pitch = 0F;
            this.hud1.prearmstatus = false;
            this.hud1.roll = 0F;
            this.hud1.Russian = false;
            this.hud1.safetyactive = false;
            this.hud1.skyColor1 = System.Drawing.Color.Black;
            this.hud1.skyColor2 = System.Drawing.Color.Black;
            this.hud1.speedunit = null;
            this.hud1.SSA = 0F;
            this.hud1.status = false;
            this.hud1.targetalt = 0F;
            this.hud1.targetheading = 0F;
            this.hud1.targetspeed = 0F;
            this.hud1.turnrate = 0F;
            this.hud1.verticalspeed = 0F;
            this.hud1.vibex = 0F;
            this.hud1.vibey = 0F;
            this.hud1.vibez = 0F;
            this.hud1.VSync = false;
            this.hud1.wpno = 0;
            this.hud1.xtrack_error = 0F;
            this.hud1.ekfclick += new System.EventHandler(this.hud1_ekfclick);
            this.hud1.vibeclick += new System.EventHandler(this.hud1_vibeclick);
            this.hud1.prearmclick += new System.EventHandler(this.hud1_prearmclick);
            this.hud1.Load += new System.EventHandler(this.hud1_Load);
            this.hud1.DoubleClick += new System.EventHandler(this.hud1_DoubleClick);
            this.hud1.Resize += new System.EventHandler(this.hud1_Resize);
            // 
            // contextMenuStripHud
            // 
            this.contextMenuStripHud.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripHud.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.videoToolStripMenuItem,
            this.setAspectRatioToolStripMenuItem,
            this.userItemsToolStripMenuItem,
            this.russianHudToolStripMenuItem,
            this.swapWithMapToolStripMenuItem,
            this.groundColorToolStripMenuItem,
            this.setBatteryCellCountToolStripMenuItem,
            this.showIconsToolStripMenuItem});
            this.contextMenuStripHud.Name = "contextMenuStrip2";
            resources.ApplyResources(this.contextMenuStripHud, "contextMenuStripHud");
            // 
            // videoToolStripMenuItem
            // 
            this.videoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.recordHudToAVIToolStripMenuItem,
            this.stopRecordToolStripMenuItem,
            this.setMJPEGSourceToolStripMenuItem,
            this.startCameraToolStripMenuItem,
            this.setGStreamerSourceToolStripMenuItem,
            this.hereLinkVideoToolStripMenuItem,
            this.gStreamerStopToolStripMenuItem});
            this.videoToolStripMenuItem.Name = "videoToolStripMenuItem";
            resources.ApplyResources(this.videoToolStripMenuItem, "videoToolStripMenuItem");
            // 
            // recordHudToAVIToolStripMenuItem
            // 
            this.recordHudToAVIToolStripMenuItem.Name = "recordHudToAVIToolStripMenuItem";
            resources.ApplyResources(this.recordHudToAVIToolStripMenuItem, "recordHudToAVIToolStripMenuItem");
            this.recordHudToAVIToolStripMenuItem.Click += new System.EventHandler(this.recordHudToAVIToolStripMenuItem_Click);
            // 
            // stopRecordToolStripMenuItem
            // 
            this.stopRecordToolStripMenuItem.Name = "stopRecordToolStripMenuItem";
            resources.ApplyResources(this.stopRecordToolStripMenuItem, "stopRecordToolStripMenuItem");
            this.stopRecordToolStripMenuItem.Click += new System.EventHandler(this.stopRecordToolStripMenuItem_Click);
            // 
            // setMJPEGSourceToolStripMenuItem
            // 
            this.setMJPEGSourceToolStripMenuItem.Name = "setMJPEGSourceToolStripMenuItem";
            resources.ApplyResources(this.setMJPEGSourceToolStripMenuItem, "setMJPEGSourceToolStripMenuItem");
            this.setMJPEGSourceToolStripMenuItem.Click += new System.EventHandler(this.setMJPEGSourceToolStripMenuItem_Click);
            // 
            // startCameraToolStripMenuItem
            // 
            this.startCameraToolStripMenuItem.Name = "startCameraToolStripMenuItem";
            resources.ApplyResources(this.startCameraToolStripMenuItem, "startCameraToolStripMenuItem");
            this.startCameraToolStripMenuItem.Click += new System.EventHandler(this.startCameraToolStripMenuItem_Click);
            // 
            // setGStreamerSourceToolStripMenuItem
            // 
            this.setGStreamerSourceToolStripMenuItem.Name = "setGStreamerSourceToolStripMenuItem";
            resources.ApplyResources(this.setGStreamerSourceToolStripMenuItem, "setGStreamerSourceToolStripMenuItem");
            this.setGStreamerSourceToolStripMenuItem.Click += new System.EventHandler(this.setGStreamerSourceToolStripMenuItem_Click);
            // 
            // hereLinkVideoToolStripMenuItem
            // 
            this.hereLinkVideoToolStripMenuItem.Name = "hereLinkVideoToolStripMenuItem";
            resources.ApplyResources(this.hereLinkVideoToolStripMenuItem, "hereLinkVideoToolStripMenuItem");
            this.hereLinkVideoToolStripMenuItem.Click += new System.EventHandler(this.HereLinkVideoToolStripMenuItem_Click);
            // 
            // gStreamerStopToolStripMenuItem
            // 
            this.gStreamerStopToolStripMenuItem.Name = "gStreamerStopToolStripMenuItem";
            resources.ApplyResources(this.gStreamerStopToolStripMenuItem, "gStreamerStopToolStripMenuItem");
            this.gStreamerStopToolStripMenuItem.Click += new System.EventHandler(this.GStreamerStopToolStripMenuItem_Click);
            // 
            // setAspectRatioToolStripMenuItem
            // 
            this.setAspectRatioToolStripMenuItem.Name = "setAspectRatioToolStripMenuItem";
            resources.ApplyResources(this.setAspectRatioToolStripMenuItem, "setAspectRatioToolStripMenuItem");
            this.setAspectRatioToolStripMenuItem.Click += new System.EventHandler(this.setAspectRatioToolStripMenuItem_Click);
            // 
            // userItemsToolStripMenuItem
            // 
            this.userItemsToolStripMenuItem.Name = "userItemsToolStripMenuItem";
            resources.ApplyResources(this.userItemsToolStripMenuItem, "userItemsToolStripMenuItem");
            this.userItemsToolStripMenuItem.Click += new System.EventHandler(this.hud_UserItem);
            // 
            // russianHudToolStripMenuItem
            // 
            this.russianHudToolStripMenuItem.Name = "russianHudToolStripMenuItem";
            resources.ApplyResources(this.russianHudToolStripMenuItem, "russianHudToolStripMenuItem");
            this.russianHudToolStripMenuItem.Click += new System.EventHandler(this.russianHudToolStripMenuItem_Click);
            // 
            // swapWithMapToolStripMenuItem
            // 
            this.swapWithMapToolStripMenuItem.Name = "swapWithMapToolStripMenuItem";
            resources.ApplyResources(this.swapWithMapToolStripMenuItem, "swapWithMapToolStripMenuItem");
            this.swapWithMapToolStripMenuItem.Click += new System.EventHandler(this.swapWithMapToolStripMenuItem_Click);
            // 
            // groundColorToolStripMenuItem
            // 
            this.groundColorToolStripMenuItem.CheckOnClick = true;
            this.groundColorToolStripMenuItem.Name = "groundColorToolStripMenuItem";
            resources.ApplyResources(this.groundColorToolStripMenuItem, "groundColorToolStripMenuItem");
            this.groundColorToolStripMenuItem.Click += new System.EventHandler(this.groundColorToolStripMenuItem_Click);
            // 
            // setBatteryCellCountToolStripMenuItem
            // 
            this.setBatteryCellCountToolStripMenuItem.Name = "setBatteryCellCountToolStripMenuItem";
            resources.ApplyResources(this.setBatteryCellCountToolStripMenuItem, "setBatteryCellCountToolStripMenuItem");
            this.setBatteryCellCountToolStripMenuItem.Click += new System.EventHandler(this.setBatteryCellCountToolStripMenuItem_Click);
            // 
            // showIconsToolStripMenuItem
            // 
            this.showIconsToolStripMenuItem.Name = "showIconsToolStripMenuItem";
            resources.ApplyResources(this.showIconsToolStripMenuItem, "showIconsToolStripMenuItem");
            this.showIconsToolStripMenuItem.Click += new System.EventHandler(this.showIconsToolStripMenuItem_Click);
            // 
            // tabMapView
            // 
            resources.ApplyResources(this.tabMapView, "tabMapView");
            this.tabMapView.Name = "tabMapView";
            this.tabMapView.UseVisualStyleBackColor = true;
            // 
            // tabCamera
            // 
            resources.ApplyResources(this.tabCamera, "tabCamera");
            this.tabCamera.Name = "tabCamera";
            this.tabCamera.UseVisualStyleBackColor = true;
            // 
            // panel_persistent
            // 
            resources.ApplyResources(this.panel_persistent, "panel_persistent");
            this.panel_persistent.Name = "panel_persistent";
            // 
            // contextMenuStrip_Gspeed
            // 
            this.contextMenuStrip_Gspeed.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip_Gspeed.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setMaxSpeedToolStripMenuItem,
            this.setCruiseSspeedToolStripMenuItem});
            this.contextMenuStrip_Gspeed.Name = "contextMenuStrip_Gspeed";
            resources.ApplyResources(this.contextMenuStrip_Gspeed, "contextMenuStrip_Gspeed");
            // 
            // setMaxSpeedToolStripMenuItem
            // 
            resources.ApplyResources(this.setMaxSpeedToolStripMenuItem, "setMaxSpeedToolStripMenuItem");
            this.setMaxSpeedToolStripMenuItem.Name = "setMaxSpeedToolStripMenuItem";
            this.setMaxSpeedToolStripMenuItem.Click += new System.EventHandler(this.setMaxSpeedToolStripMenuItem_Click);
            // 
            // setCruiseSspeedToolStripMenuItem
            // 
            resources.ApplyResources(this.setCruiseSspeedToolStripMenuItem, "setCruiseSspeedToolStripMenuItem");
            this.setCruiseSspeedToolStripMenuItem.Name = "setCruiseSspeedToolStripMenuItem";
            this.setCruiseSspeedToolStripMenuItem.Click += new System.EventHandler(this.setCruiseSspeedToolStripMenuItem_Click);
            // 
            // tabPagePreFlight
            // 
            this.tabPagePreFlight.Controls.Add(this.checkListControl1);
            resources.ApplyResources(this.tabPagePreFlight, "tabPagePreFlight");
            this.tabPagePreFlight.Name = "tabPagePreFlight";
            this.tabPagePreFlight.UseVisualStyleBackColor = true;
            // 
            // checkListControl1
            // 
            resources.ApplyResources(this.checkListControl1, "checkListControl1");
            this.checkListControl1.Name = "checkListControl1";
            // 
            // ZedGraphTimer
            // 
            this.ZedGraphTimer.Tick += new System.EventHandler(this.ZedGraphTimer_Tick);
            // 
            // toolTip1
            // 
            this.toolTip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(226)))), ((int)(((byte)(150)))));
            this.toolTip1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(148)))), ((int)(((byte)(41)))));
            // 
            // openScriptDialog
            // 
            resources.ApplyResources(this.openScriptDialog, "openScriptDialog");
            // 
            // scriptChecker
            // 
            this.scriptChecker.Tick += new System.EventHandler(this.scriptChecker_Tick);
            // 
            // Messagetabtimer
            // 
            this.Messagetabtimer.Enabled = true;
            this.Messagetabtimer.Interval = 200;
            this.Messagetabtimer.Tick += new System.EventHandler(this.Messagetabtimer_Tick);
            // 
            // bindingSourceStatusTab
            // 
            this.bindingSourceStatusTab.DataSource = typeof(MissionPlanner.CurrentState);
            // 
            // timer_gauge
            // 
            this.timer_gauge.Interval = 1000;
            this.timer_gauge.Tick += new System.EventHandler(this.timer_gauge_Tick);
            // 
            // dashboardTimer
            // 
            this.dashboardTimer.Interval = 1000;
            this.dashboardTimer.Tick += new System.EventHandler(this.dashboardTimer_Tick);
            // 
            // modifyandSetAlt
            // 
            resources.ApplyResources(this.modifyandSetAlt, "modifyandSetAlt");
            this.modifyandSetAlt.ButtonText = "Change Alt";
            this.modifyandSetAlt.DecimalPlaces = 1;
            this.modifyandSetAlt.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.modifyandSetAlt.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.modifyandSetAlt.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.modifyandSetAlt.Name = "modifyandSetAlt";
            this.modifyandSetAlt.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.modifyandSetAlt.Click += new System.EventHandler(this.modifyandSetAlt_Click);
            // 
            // FlightData
            // 
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.MainH);
            resources.ApplyResources(this, "$this");
            this.Name = "FlightData";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FlightData_FormClosing);
            this.Load += new System.EventHandler(this.FlightData_Load);
            this.Resize += new System.EventHandler(this.FlightData_Resize);
            this.ParentChanged += new System.EventHandler(this.FlightData_ParentChanged);
            this.MainH.Panel1.ResumeLayout(false);
            this.MainH.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.MainH)).EndInit();
            this.MainH.ResumeLayout(false);
            this.tableMap.ResumeLayout(false);
            this.tableMap.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.contextMenuStripMap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Zoomlevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TRK_zoom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.SubMainRight.Panel2.ResumeLayout(false);
            this.SubMainRight.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SubMainRight)).EndInit();
            this.SubMainRight.ResumeLayout(false);
            this.contextMenuStripactionstab.ResumeLayout(false);
            this.tabControlactions.ResumeLayout(false);
            this.tabQuick.ResumeLayout(false);
            this.tableLayoutPanelQuick.ResumeLayout(false);
            this.contextMenuStripQuickView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceQuickTab)).EndInit();
            this.tabDashboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDashboard)).EndInit();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tabGauges.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceGaugesTab)).EndInit();
            this.tableLayoutPanel_gaugeData.ResumeLayout(false);
            this.tableLayoutPanel_gaugeData.PerformLayout();
            this.tabActions.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tabPagemessages.ResumeLayout(false);
            this.tabPagemessages.PerformLayout();
            this.tabActionsSimple.ResumeLayout(false);
            this.tabTransponder.ResumeLayout(false);
            this.tabTransponder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Squawk_nud)).EndInit();
            this.tabServo.ResumeLayout(false);
            this.flowLayoutPanelServos.ResumeLayout(false);
            this.tabAuxFunction.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.tabScripts.ResumeLayout(false);
            this.tabScripts.PerformLayout();
            this.tabPayload.ResumeLayout(false);
            this.groupBoxRoll.ResumeLayout(false);
            this.groupBoxRoll.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourcePayloadTab)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarRoll)).EndInit();
            this.groupBoxYaw.ResumeLayout(false);
            this.groupBoxYaw.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarYaw)).EndInit();
            this.groupBoxPitch.ResumeLayout(false);
            this.groupBoxPitch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarPitch)).EndInit();
            this.tabTLogs.ResumeLayout(false);
            this.tableLayoutPaneltlogs.ResumeLayout(false);
            this.tableLayoutPaneltlogs.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tracklog)).EndInit();
            this.tablogbrowse.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tabPage_Dynamics.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_roll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceHud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_yaw)).EndInit();
            this.tabPage_hud1.ResumeLayout(false);
            this.contextMenuStripHud.ResumeLayout(false);
            this.contextMenuStrip_Gspeed.ResumeLayout(false);
            this.tabPagePreFlight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceStatusTab)).EndInit();
            this.ResumeLayout(false);

        }



        private System.Windows.Forms.BindingSource bindingSource1;
private System.Windows.Forms.Timer ZedGraphTimer;
private System.Windows.Forms.SplitContainer MainH;
private System.Windows.Forms.SplitContainer SubMainRight;
private System.Windows.Forms.ToolStripMenuItem goHereToolStripMenuItem;
private System.Windows.Forms.CheckBox CB_tuning;
private System.Windows.Forms.TableLayoutPanel tableMap;
private System.Windows.Forms.Panel panel1;
private System.Windows.Forms.NumericUpDown Zoomlevel;
private Label label1;
private System.Windows.Forms.CheckBox CHK_autopan;
public Controls.myGMAP gMapControl1;
private ZedGraph.ZedGraphControl zg1;
private System.Windows.Forms.ToolTip toolTip1;
private System.Windows.Forms.ToolStripMenuItem pointCameraHereToolStripMenuItem;
private System.Windows.Forms.SplitContainer splitContainer1;
private Controls.MyLabel lbl_hdop;
private Controls.MyLabel lbl_sats;
private System.Windows.Forms.ToolStripMenuItem setAspectRatioToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem flyToHereAltToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem flightPlannerToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem userItemsToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem triggerCameraToolStripMenuItem;
private Controls.MyTrackBar TRK_zoom;
private System.Windows.Forms.BindingSource bindingSourceHud;
private System.Windows.Forms.Label label6;
private System.Windows.Forms.Label label5;
private System.Windows.Forms.Label label3;
private System.Windows.Forms.Label label4;
private System.Windows.Forms.OpenFileDialog openScriptDialog;
private System.Windows.Forms.Timer scriptChecker;
private System.Windows.Forms.ToolStripMenuItem russianHudToolStripMenuItem;
public System.Windows.Forms.ContextMenuStrip contextMenuStripMap;
public System.Windows.Forms.ContextMenuStrip contextMenuStripHud;
private System.Windows.Forms.BindingSource bindingSourceQuickTab;
private System.Windows.Forms.BindingSource bindingSourceStatusTab;
private System.Windows.Forms.BindingSource bindingSourceGaugesTab;
private System.Windows.Forms.ToolStripMenuItem setHomeHereToolStripMenuItem;
private MissionPlanner.Controls.Coords coords1;
        // // 13june26_task1_commented public Controls.WindDir windDir1;
private System.Windows.Forms.Timer Messagetabtimer;
private System.Windows.Forms.ContextMenuStrip contextMenuStripactionstab;
private System.Windows.Forms.ToolStripMenuItem addPoiToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem saveFileToolStripMenuItem;
private Controls.DistanceBar distanceBar1;
private System.Windows.Forms.ToolStripMenuItem takeOffToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem swapWithMapToolStripMenuItem;
private Controls.MyButton but_disablejoystick;
private System.Windows.Forms.ToolStripMenuItem videoToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem recordHudToAVIToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem setMJPEGSourceToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem stopRecordToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem startCameraToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem customizeToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem loadFileToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem PointCameraCoordsToolStripMenuItem1;
private System.Windows.Forms.ToolStripMenuItem onOffCameraOverlapToolStripMenuItem;
private System.Windows.Forms.ContextMenuStrip contextMenuStripQuickView;

private System.Windows.Forms.ToolStripMenuItem setViewCountToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem setGStreamerSourceToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem setEKFHomeHereToolStripMenuItem;
private System.Windows.Forms.BindingSource bindingSourcePayloadTab;
private System.Windows.Forms.ToolStripMenuItem setHomeHereToolStripMenuItem1;
private System.Windows.Forms.ToolStripMenuItem groundColorToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem hereLinkVideoToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem gStreamerStopToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem poiatcoordsToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem flyToCoordsToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem setBatteryCellCountToolStripMenuItem;
private System.Windows.Forms.ToolStripMenuItem undockToolStripMenuItem;
private ToolStripMenuItem showIconsToolStripMenuItem;
private ToolStripMenuItem multiLineToolStripMenuItem;
private ToolStripMenuItem jumpToTagToolStripMenuItem;
private ToolStripMenuItem gimbalVideoToolStripMenuItem;
private ToolStripMenuItem gimbalVideoFullSizedToolStripMenuItem;
private ToolStripMenuItem gimbalVideoMiniToolStripMenuItem;
private ToolStripMenuItem gimbalVideoPopOutToolStripMenuItem;
private Controls.ModifyandSet modifyandSetAlt;
public TabPage tabPagePreFlight;
private Controls.PreFlight.CheckListControl checkListControl1;
public Panel panel_persistent;
private Timer timer_gauge;
        private ToolStripMenuItem showGaugesToolStripMenuItem;
        private Timer dashboardTimer;
        private ContextMenuStrip contextMenuStrip_Gspeed;
        private ToolStripMenuItem setMaxSpeedToolStripMenuItem;
        private ToolStripMenuItem setCruiseSspeedToolStripMenuItem;
        private ToolStripMenuItem addQuicktabToolStripMenuItem;
        private ToolStripMenuItem addRemoveMessagesTabToolStripMenuItem;
        public TabControl tabControlactions;
        public TabPage tabQuick;
        private TableLayoutPanel tableLayoutPanelQuick;
        private Controls.QuickView quickView6;
        private Controls.QuickView quickView5;
        private Controls.QuickView quickView4;
        private Controls.QuickView quickView3;
        private Controls.QuickView quickView2;
        private Controls.QuickView quickView1;
        private TabPage tabDashboard;
        private Controls.MyDataGridView dataGridViewDashboard;
        private DataGridViewTextBoxColumn colCRAFT;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colMode;
        private DataGridViewTextBoxColumn colBattery;
        private DataGridViewTextBoxColumn colGPS;
        private DataGridViewTextBoxColumn colMissionWPs;
        private DataGridViewTextBoxColumn colArm;
        private DataGridViewButtonColumn colPing;
        private TableLayoutPanel tableLayoutPanel4;
        private Label lblConnectedVehicles;
        private Label lblActiveVehicle;
        private Button button1;
        private Label lblArmedVehicles;
        private Button but_ArmAll;
        private Panel dashboardMsgPanel;
        public TabPage tabGauges;
        private AGaugeApp.AGauge Galt2;
        private AGaugeApp.AGauge G_SATCOM_curr;
        private TableLayoutPanel tableLayoutPanel_gaugeData;
        private Controls.MyButton btnCH7_high;
        private Controls.MyButton btn_LED_ON;
        private Controls.MyButton btnCH7_low;
        private Label lbl_disttowp;
        private Controls.MyButton btn_LED_OFF;
        private Label lblSATStatus;
        private Label lblRFStatus;
        private Label lblGPS2;
        private Label lbl_EngineRuntime;
        private Label lbl_signalStrength;
        private Label lbl_distTraveled;
        private Label lblGPS;
        private Label lbl_Mode;
        private Label lbl_EngineSts;
        private Label lbl_LeakSts;
        private Label lbl_Connected;
        private Controls.MyButton BUT_ARM;
        private ComboBox CMB_setwp;
        private Controls.MyButton BUT_setwp;
        private ComboBox CMB_modes;
        private Controls.MyButton BUT_setmode;
        private Label lbl_ARM;
        private AGaugeApp.AGauge G_fuel;
        private AGaugeApp.AGauge G_waterflowTemp;
        private AGaugeApp.AGauge G_silencerTemp;
        private AGaugeApp.AGauge G_engineTemp;
        private AGaugeApp.AGauge G_RPM;
        private Controls.HSI Gheading;
        private AGaugeApp.AGauge Galt;
        private AGaugeApp.AGauge Gspeed;
        private AGaugeApp.AGauge G_batp;
        public TabPage tabActions;
        private TableLayoutPanel tableLayoutPanel1;
        private Controls.MyButton BUT_SendMSG;
        private Controls.MyButton BUT_abortland;
        private Controls.ModifyandSet modifyandSetLoiterRad;
        private Controls.MyButton BUT_clear_track;
        private ComboBox CMB_action;
        private Controls.MyButton BUTactiondo;
        private Controls.MyButton BUT_resumemis;
        private Controls.ModifyandSet modifyandSetSpeed;
        private Controls.MyButton BUT_mountmode;
        private Controls.MyButton BUT_joystick;
        private Controls.MyButton BUT_RAWSensor;
        private Controls.MyButton BUT_Homealt;
        private Controls.MyButton BUTrestartmission;
        private ComboBox CMB_mountmode;
        private Controls.MyButton BUT_quickrtl;
        private Controls.MyButton BUT_quickmanual;
        private Controls.MyButton BUT_quickauto;
        public TabPage tabPagemessages;
        private TextBox txt_messagebox;
        public TabPage tabActionsSimple;
        private Controls.MyButton myButton1;
        private Controls.MyButton myButton2;
        private Controls.MyButton myButton3;
        public TabPage tabTransponder;
        private TextBox NACp_tb;
        private TextBox NIC_tb;
        private TextBox FlightID_tb;
        private Label NACp_lbl;
        private Label NIC_lbl;
        private NumericUpDown Squawk_nud;
        private CheckedListBox fault_clb;
        private Button XPDRConnect_btn;
        private Label Squawk_label;
        private Label FlightID_label;
        private Button IDENT_btn;
        private Button ALT_btn;
        private Button STBY_btn;
        private Button ON_btn;
        private CheckedListBox Mode_clb;
        public TabPage tabStatus;
        public TabPage tabServo;
        private FlowLayoutPanel flowLayoutPanelServos;
        private Controls.ServoOptions servoOptions1;
        private Controls.ServoOptions servoOptions2;
        private Controls.ServoOptions servoOptions3;
        private Controls.ServoOptions servoOptions4;
        private Controls.ServoOptions servoOptions5;
        private Controls.ServoOptions servoOptions6;
        private Controls.ServoOptions servoOptions7;
        private Controls.ServoOptions servoOptions8;
        private Controls.ServoOptions servoOptions9;
        private Controls.ServoOptions servoOptions10;
        private Controls.ServoOptions servoOptions11;
        private Controls.ServoOptions servoOptions12;
        private Controls.RelayOptions relayOptions1;
        private Controls.RelayOptions relayOptions2;
        private Controls.RelayOptions relayOptions3;
        private Controls.RelayOptions relayOptions4;
        private Controls.RelayOptions relayOptions5;
        private Controls.RelayOptions relayOptions6;
        private Controls.RelayOptions relayOptions7;
        private Controls.RelayOptions relayOptions8;
        private Controls.RelayOptions relayOptions9;
        private Controls.RelayOptions relayOptions10;
        private Controls.RelayOptions relayOptions11;
        private Controls.RelayOptions relayOptions12;
        private Controls.RelayOptions relayOptions13;
        private Controls.RelayOptions relayOptions14;
        private Controls.RelayOptions relayOptions15;
        private Controls.RelayOptions relayOptions16;
        public TabPage tabAuxFunction;
        private FlowLayoutPanel flowLayoutPanel1;
        private Controls.AuxOptions auxOptions1;
        private Controls.AuxOptions auxOptions2;
        private Controls.AuxOptions auxOptions3;
        private Controls.AuxOptions auxOptions4;
        private Controls.AuxOptions auxOptions5;
        private Controls.AuxOptions auxOptions6;
        private Controls.AuxOptions auxOptions7;
        public TabPage tabScripts;
        private CheckBox checkBoxRedirectOutput;
        private Controls.MyButton BUT_edit_selected;
        private Label labelSelectedScript;
        private Controls.MyButton BUT_run_script;
        private Controls.MyButton BUT_abort_script;
        private Label labelScriptStatus;
        private Controls.MyButton BUT_select_script;
        public TabPage tabPayload;
        private Controls.MyButton BUT_GimbalVideo;
        private GroupBox groupBoxRoll;
        private TextBox TXT_gimbalRollPos;
        private TrackBar trackBarRoll;
        private GroupBox groupBoxYaw;
        private TextBox TXT_gimbalYawPos;
        private TrackBar trackBarYaw;
        private Controls.MyButton BUT_resetGimbalPos;
        private GroupBox groupBoxPitch;
        private TrackBar trackBarPitch;
        private TextBox TXT_gimbalPitchPos;
        public TabPage tabTLogs;
        private TableLayoutPanel tableLayoutPaneltlogs;
        private Panel panel2;
        private Label label2;
        private Controls.MyButton BUT_speed10;
        private Controls.MyButton BUT_speed5;
        private Controls.MyButton BUT_speed2;
        private Controls.MyButton BUT_speed1;
        private Controls.MyButton BUT_speed1_2;
        private Controls.MyButton BUT_speed1_4;
        private Controls.MyButton BUT_speed1_10;
        private Controls.MyButton BUT_loadtelem;
        private Label lbl_playbackspeed;
        private Label lbl_logpercent;
        private Label LBL_logfn;
        private Controls.MyButton BUT_log2kml;
        private Controls.MyButton BUT_playlog;
        private TrackBar tracklog;
        public TabPage tablogbrowse;
        private TableLayoutPanel tableLayoutPanel2;
        private Controls.MyButton BUT_DFMavlink;
        private Controls.MyButton BUT_georefimage;
        private Controls.MyButton BUT_logbrowse;
        private Controls.MyButton BUT_matlab;
        private Controls.MyButton but_bintolog;
        private Controls.MyButton but_dflogtokml;
        private Controls.MyButton BUT_loganalysis;
        public TabPage tabPage_Dynamics;
        private TableLayoutPanel tableLayoutPanel3;
        private PictureBox pictureBox_roll;
        private Label lbl_yaw;
        private TextBox tb_battery;
        private Label label7;
        private TextBox tb_Speed;
        private TextBox tb_Altitude;
        private Label label_Altitude;
        private Label lbl_Speed;
        private PictureBox pictureBox_yaw;
        private TextBox tb_yaw;
        private TextBox textBox1;
        private TabPage tabPage_hud1;
        private Controls.HUD hud1;
        public TabPage tabMapView;
        private TabPage tabCamera;
        //private Label label_batp_onGauge;
    }
}
