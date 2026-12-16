using GMap.NET;
using GMap.NET.WindowsForms;
using MissionPlanner.Comms;
using MissionPlanner.Utilities;
using System;
using System.Drawing;
using static alglib;
//using static MissionPlanner.Controls.ConnectionControl;


namespace MissionPlanner.Maps
{
    [Serializable]
    public class GMapMarkerBoat : GMapMarkerBase
    {
        static readonly System.Drawing.Size SizeSt =
            new System.Drawing.Size(global::MissionPlanner.Maps.Resources.boat.Width,
                global::MissionPlanner.Maps.Resources.boat.Height);

        public string IpLastOctet { get; set; } = null; // 18aug2026_task1_IP

        // commented orginal code under // 22july2026_colorBoatsFlightData start
        //float heading = 0;
        //float cog = -1;
        //float target = -1;
        //float nav_bearing = -1;
        // commented orginal code under // 22july2026_colorBoatsFlightData end

        // 22july2026_colorBoatsFlightData start new code
        private float heading = 0;
        private float cog = -1;
        private float target = -1;
        private float nav_bearing = -1;
        private int sysid = -1;
        // 22july2026_colorBoatsFlightData end new code

        public int Sysid { get; set; } // 22july2026_colorBoatsFlightData

        public string FlightMode { get; set; } = ""; // 26oct2026_modeOnMap

        public float Speed { get; set; } // 07dec2026_speedOnMap (m/s)

        // 22july2026_colorBoatsFlightData start 
        //dont know why but these props were not public earlier
        public float Heading
        {
            get => heading;
            set => heading = value;
        }

        public float Cog
        {
            get => cog;
            set => cog = value;
        }

        public float Target
        {
            get => target;
            set => target = value;
        }

        public float Nav_bearing
        {
            get => nav_bearing;
            set => nav_bearing = value;
        }
        // 22july2026_colorBoatsFlightData end

        //public GMapMarkerBoat(PointLatLng p, float heading, float cog, float nav_bearing, float target)
        //    : base(p)
        //{
        //    this.heading = heading;
        //    this.cog = cog;
        //    this.target = target;
        //    this.nav_bearing = nav_bearing;
        //    Size = SizeSt;
        //} // commented orginal code under // 22july2026_colorBoatsFlightData


        public GMapMarkerBoat(PointLatLng p,float heading,float cog,float nav_bearing,float target,int sysid)
    : base(p) // 22july2026_colorBoatsFlightData new code
        {
            Heading = heading;
            Cog = cog;
            Target = target;
            Nav_bearing = nav_bearing;

            Sysid = sysid;

            Size = SizeSt;
        }

        private void DrawNorthUpLabel(IGraphics g, string text, Brush brush, float fontSize, int x, int y) // 07dec2026_vehicleLabelUpright
        {
            var transform = g.Transform;
            try
            {
                // Cancel the map bearing for text, then restore the map transform.
                g.RotateTransform(Overlay.Control.Bearing);
                using (var font = new Font(FontFamily.GenericMonospace, fontSize, FontStyle.Bold))
                    g.DrawString(text, font, brush, x, y);
            }
            finally
            {
                g.Transform = transform;
            }
        }

        public override void OnRender(IGraphics g)
        {
            if(IsHidden)
            {
                return;
            }
            
            var temp = g.Transform;
            g.TranslateTransform(LocalPosition.X, LocalPosition.Y);

            g.RotateTransform(-Overlay.Control.Bearing);

            // anti NaN
            try
            {
                if (DisplayHeading)
                    g.DrawLine(new Pen(Color.Red, 2), 0.0f, 0.0f,
                        (float) Math.Cos((Heading - 90) * MathHelper.deg2rad) * length, // 22july2026_colorBoatsFlightData  orginal was -> "heading" instead of "Heading"
                        (float) Math.Sin((Heading - 90) * MathHelper.deg2rad) * length); // 22july2026_colorBoatsFlightData  orginal was -> "heading" instead of "Heading"
            } 
            catch
            {
            }

            if (DisplayNavBearing)
                g.DrawLine(new Pen(Color.Green, 2), 0.0f, 0.0f,
                    (float) Math.Cos((Nav_bearing - 90) * MathHelper.deg2rad) * length,// 22july2026_colorBoatsFlightData  orginal was -> "nav_bearing" instead of "Nav_bearing"
                    (float) Math.Sin((Nav_bearing - 90) * MathHelper.deg2rad) * length); // 22july2026_colorBoatsFlightData  orginal was -> "nav_bearing" instead of "Nav_bearing"
            if (DisplayCOG)
                g.DrawLine(new Pen(Color.Black, 2), 0.0f, 0.0f,
                    (float) Math.Cos((Cog - 90) * MathHelper.deg2rad) * length, // 22july2026_colorBoatsFlightData  orginal was -> "cog" instead of "Cog"
                    (float) Math.Sin((Cog - 90) * MathHelper.deg2rad) * length); // 22july2026_colorBoatsFlightData  orginal was -> "cog" instead of "Cog"
            if (DisplayTarget)
                g.DrawLine(new Pen(Color.Orange, 2), 0.0f, 0.0f,
                    (float) Math.Cos((Target - 90) * MathHelper.deg2rad) * length,// 22july2026_colorBoatsFlightData  orginal was -> "target" instead of "Target"
                    (float) Math.Sin((Target - 90) * MathHelper.deg2rad) * length);// 22july2026_colorBoatsFlightData  orginal was -> "target" instead of "Target"
            // anti NaN

#if NET472_OR_GREATER

            var img = Resources.boat;

            //string vehicleLabel = $"{Sysid}"; // commented under 18aug2026_task1_IP
            //commented under 26oct2026_modeOnMap string vehicleLabel = IpLastOctet != null ? $"\n{Sysid}({IpLastOctet})" : $"\n{Sysid}";// 18aug2026_task1_IP


            string vehicleLabel = $"\n{Sysid}\n{FlightMode}\nSPD:{Speed} kn";
                //IpLastOctet.IsNumber()   // 26oct2026_modeOnMap
                //? $"\n{Sysid}({IpLastOctet})\n{FlightMode}\nSPD: {Speed:0.0} kn"
                //: $"\n{Sysid}\n{FlightMode}\nSPD: " + 
                //$"{Speed:0.0} kn"; // 07dec2026_gspeedwithVehicleIcon

            // 22july2026_colorBoatsFlightData start

            switch (Sysid % 6)
            {                
                case 1:
                    img = Resources.boat1_green;
                    if (IsActive)
                    {                        
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Green, 20, -6, 0); // 07dec2026_vehicleLabelUpright
                        // commented under 07dec2026_vehicleLabelUpright g.DrawString(vehicleLabel/*Sysid.ToString()*/, new Font(FontFamily.GenericMonospace, 20, FontStyle.Bold), Brushes.Green, -6, -0);
                        //commented for all cases
                    }

                    else
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Green, 10, -6, 0);
                       // commented under 07dec2026_vehicleLabelUprightg.DrawString(vehicleLabel/*Sysid.ToString()*/, new Font(FontFamily.GenericMonospace, 10, FontStyle.Bold), Brushes.Green, -6, 0);
                       //commented for all cases
                    break;
                case 2:
                    img = Resources.boat2_purple;
                    if (IsActive)
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Violet, 20, -6, 0);
                    else
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Violet, 10, -6, 0);

                    break;
                case 3:
                    img = Resources.boat;
                    if (IsActive)
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Yellow, 20, -6, -6);
                    else
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Yellow, 10, -6, -6);
                    break;
                case 4:
                    img = Resources.boat4_blue;
                    if (IsActive)
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Blue, 20, -6, -6);
                    else
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Blue, 10, -6, -6);

                    break;
                case 5:
                    img = Resources.boat5_orange;
                    if (IsActive)
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Orange, 20, -6, -6);
                    else
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Orange, 10, -6, -6);

                    break;
                default: //6
                    img = Resources.boat6_red;
                    if (IsActive)
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Red, 20, -6, -6);
                    else
                        DrawNorthUpLabel(g, vehicleLabel, Brushes.Red, 10, -6, -6);
                    break;
            }
            // 22july2026_colorBoatsFlightData end


            try
            {
                g.RotateTransform(Heading); // Rotate the boat icon while keeping its label north-up.
            }
            catch
            {
            }

            var ia = new System.Drawing.Imaging.ImageAttributes();
            if(IsTransparent)
            {
                // Draw image with transparency using a color matrix
                var cm = new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.39f };
                ia.SetColorMatrix(cm, System.Drawing.Imaging.ColorMatrixFlag.Default, System.Drawing.Imaging.ColorAdjustType.Bitmap);
            }
            //g.DrawImage(img, new Rectangle(-img.Width / 2, -img.Width / 2, img.Width, img.Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia); // commented under 22july2026_colorBoatsFlightData
            // 22july2026_colorBoatsFlightData start
            int w = img.Width;
            int h = img.Height;
            if (IsActive)
            {  w = (int)(w * 1.25); h = (int)(h * 1.25); } //highlight active boat
            g.DrawImage(img, new Rectangle(-w / 2, -h / 2, w, h), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia); 
            // 22july2026_colorBoatsFlightData end



#else
            try
            {
                g.RotateTransform(Heading);
            }
            catch
            {
            }
            g.DrawImageUnscaled(global::MissionPlanner.Maps.Resources.boat,
                Size.Width / -2,
                Size.Height / -2);
#endif

            g.Transform = temp;
        }
    }
}
