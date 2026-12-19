using System.Windows.Forms;
using System.Drawing;
using System.Security.Cryptography;
using Microsoft.Win32;
using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
class Charge {
[DllImport("kernel32.dll", CharSet=CharSet.Unicode,SetLastError=true)]
static extern SafeFileHandle CreateFile(string path,uint access,uint share,IntPtr sa,uint mode,uint flags,IntPtr template);
[DllImport("kernel32.dll",SetLastError=true)]
static extern bool DeviceIoControl(SafeFileHandle h,uint code,ref uint input,int n,out uint output,int size,out uint returned,IntPtr overlapped);
static uint Call(uint input){
using(var h=CreateFile(@"\\.\EnergyDrv",0xc0000000,3,IntPtr.Zero,3,0,IntPtr.Zero)){
uint output,count;
if(h.IsInvalid || !DeviceIoControl(h,0x831020F8,ref input,4,out output,4,out count,IntPtr.Zero))
throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
if(input==255 && count!=4)throw new Exception("Unexpected response length "+count+" value "+output.ToString("X8"));
return output;
}}

static string Digest(byte[] data){
using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","");
}
static bool Read(){
using(var key=Registry.LocalMachine.OpenSubKey(@"HARDWARE\ACPI\DSDT\LENOVO\CB-01___\00000001")){
if(key==null || Digest((byte[])key.GetValue("00000000"))!="9BF394040095F7F9C954268398EAA6CB5C29CBF1AF98CAD09BF550345A9EE65D"
|| Digest(File.ReadAllBytes(Path.Combine(Environment.SystemDirectory,@"drivers\AcpiVpc.sys")))!="8199F8E3E727F7CAE0E2073B3DA89D77BFFA7751F60B2BC636510924B1DCA414")
throw new Exception("Firmware or driver differs from the verified version. Recheck compatibility.");}
uint v=Call(255);
if((v&0x10040220)!=0x10040200 && (v&0x10040220)!=0x10040020)
throw new Exception("Unrecognized battery response. Reopen to check again.");
return (v&32)!=0;
}
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    static bool Dark()
    {
        return (int)Registry.GetValue(
            @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
            "AppsUseLightTheme", 1) == 0;
    }

    sealed class Choice : RadioButton
    {
        readonly string percent;
        bool hover;
        public bool Night;

        public Choice(string value, string label, int top)
        {
            percent = value;
            Text = label;
            AccessibleName = label + ", " + value;
            AutoCheck = false; // Only driver readback can select a mode.
            AutoSize = false;
            Bounds = new Rectangle(22, top, 344, 58);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint | ControlStyles.Opaque | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            // Paint the entire control, including the pixels outside the rounded path.
            g.Clear(Parent == null ? BackColor : Parent.BackColor);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            float s = Width / 344f;
            Color accent = Night ? Color.FromArgb(92,224,179) : Color.FromArgb(0,116,84);
            Color ink = Enabled ? ForeColor : SystemColors.GrayText;
            Color fill = Checked ? (Night ? Color.FromArgb(21,62,52) : Color.FromArgb(230,248,240))
                : hover && Enabled ? (Night ? Color.FromArgb(53,58,64) : Color.FromArgb(241,244,247))
                : Night ? Color.FromArgb(40,44,50) : Color.White;
            Color edge = Checked ? accent : Night ? Color.FromArgb(78,84,91) : Color.FromArgb(210,218,225);
            if (SystemInformation.HighContrast) {
                fill = Checked ? SystemColors.Highlight : SystemColors.Window;
                ink = accent = edge = Checked ? SystemColors.HighlightText : SystemColors.WindowText;
            }
            float d = 18*s;
            float stroke = Checked ? 2*s : s;
            float inset = 1f + stroke/2f;
            float right = Width - inset - d, bottom = Height - inset - d;
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(edge, stroke)) {
                path.AddArc(inset,inset,d,d,180,90);
                path.AddArc(right,inset,d,d,270,90);
                path.AddArc(right,bottom,d,d,0,90);
                path.AddArc(inset,bottom,d,d,90,90);
                path.CloseFigure();
                g.FillPath(brush,path);
                g.DrawPath(pen,path);
            }
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
            using (var big = new Font("Segoe UI", 15, FontStyle.Bold))
                TextRenderer.DrawText(g,percent,big,new Rectangle((int)(18*s),0,(int)(78*s),Height),Checked ? accent : ink,flags);
            TextRenderer.DrawText(g,Text,Font,new Rectangle((int)(105*s),0,(int)(180*s),Height),ink,flags);
            if (Checked) {
                using (var brush = new SolidBrush(accent))
                using (var tick = new Pen(fill,2.1f*s)) {
                    g.FillEllipse(brush,303*s,Height/2f-11*s,22*s,22*s);
                    g.DrawLines(tick,new PointF[] {
                        new PointF(309*s,Height/2f),new PointF(313*s,Height/2f+4*s),
                        new PointF(320*s,Height/2f-4*s)});
                }
            }
            if (Focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-6,-6),ink,fill);
        }
    }

    [STAThread]
    static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using (var f = new Form {
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath),
            Text = "IdeaPad Charge", StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false,
            Font = new Font("Segoe UI",11), ClientSize = new Size(388,258)
        }) {
            f.SuspendLayout();
            f.AutoScaleDimensions = new SizeF(96,96);
            f.AutoScaleMode = AutoScaleMode.Dpi;
            var title = new Label { Left=20, Top=17, AutoSize=true, Text="Battery charge limit",
                Font=new Font("Segoe UI",14,FontStyle.Bold) };
            var care = new Choice("60%", "Battery care", 60);
            var full = new Choice("100%", "Full charge", 128);
            var hint = new Label { Left=20, Top=199, Width=350, Height=55, Font=new Font("Segoe UI",10) };
            f.Controls.AddRange(new Control[] {title,care,full,hint});
            f.ResumeLayout(true);
            Action theme = delegate {
                bool night = Dark();
                int caption = night && !SystemInformation.HighContrast ? 1 : 0;
                DwmSetWindowAttribute(f.Handle, 20, ref caption, sizeof(int));
                care.Night = full.Night = night;
                f.BackColor = SystemInformation.HighContrast ? SystemColors.Window :
                    night ? Color.FromArgb(26,29,34) : Color.FromArgb(249,250,252);
                f.ForeColor = SystemInformation.HighContrast ? SystemColors.WindowText :
                    night ? Color.WhiteSmoke : Color.FromArgb(25,38,49);
                hint.ForeColor = SystemInformation.HighContrast ? f.ForeColor :
                    night ? Color.FromArgb(199,209,218) : Color.FromArgb(65,81,96);
                f.Invalidate(true);
            };
            Action<bool?> update = delegate(bool? target) {
                try {
                    bool state = Read();
                    if (target.HasValue && state != target.Value) {
                        f.UseWaitCursor = true;
                        Call(target.Value ? 3u : 5u);
                        for (int i=0; i<8; i++) {
                            System.Threading.Thread.Sleep(150);
                            state = Read();
                            if (state == target.Value) break;
                        }
                        if (state != target.Value) throw new Exception("Change unconfirmed. Reopen to check the current mode.");
                    }
                    care.Checked = state;
                    full.Checked = !state;
                    care.TabStop = full.TabStop = true;
                    hint.Text = state
                        ? "Charging pauses near 60%. This helps reduce battery wear when you stay plugged in."
                        : "Your battery can charge to 100% so you can use your laptop longer on the go.";
                    care.Invalidate();
                    full.Invalidate();
                } catch (Exception e) {
                    care.Checked = full.Checked = false;
                    care.Enabled = full.Enabled = false;
                    hint.Text = e.Message;
                } finally { f.UseWaitCursor = false; }
            };
            care.Click += delegate { update(true); };
            full.Click += delegate { update(false); };
            f.Activated += delegate { theme(); if (care.Enabled) update(null); };
            theme();
            update(null);
            if (args.Length > 0) return care.Checked ? 11 : full.Checked ? 10 : 12;
            Application.Run(f);
            return 0;
        }
    }
}
