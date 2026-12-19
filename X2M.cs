using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace X2M {
    [StructLayout(LayoutKind.Sequential)]
    struct Gamepad {
        public ushort Buttons;
        public byte LT, RT;
        public short LX, LY, RX, RY;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct XInputState {
        public uint Packet;
        public Gamepad Pad;
    }

    static class XInput {
        [DllImport("xinput1_4.dll", EntryPoint="XInputGetState")]
        static extern uint Get14(uint slot, out XInputState state);
        [DllImport("xinput9_1_0.dll", EntryPoint="XInputGetState")]
        static extern uint Get91(uint slot, out XInputState state);
        static bool fallback;
        public static string Driver { get { return fallback ? "XInput 9.1.0" : "XInput 1.4"; } }
        public static uint Read(uint slot, out XInputState state) {
            if (!fallback) {
                try { return Get14(slot, out state); }
                catch (DllNotFoundException) { fallback = true; }
                catch (EntryPointNotFoundException) { fallback = true; }
            }
            return Get91(slot, out state);
        }
        public static float Axis(short n) { return n < 0 ? n/32768f : n/32767f; }
    }

    static class Program {
        [STAThread] static void Main(string[] args) {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length > 0 && args[0] == "--self-test") {
                bool ok = Marshal.SizeOf(typeof(Gamepad)) == 12 &&
                    Marshal.SizeOf(typeof(XInputState)) == 16 &&
                    Marshal.OffsetOf(typeof(Gamepad), "LX").ToInt32() == 4 &&
                    Marshal.OffsetOf(typeof(Gamepad), "RT").ToInt32() == 3 &&
                    XInput.Axis(short.MinValue) == -1 && XInput.Axis(short.MaxValue) == 1;
                MessageBox.Show(ok ? "XInput ABI and normalization: PASS" : "Self-test FAILED", "X2M");
                Environment.ExitCode = ok ? 0 : 1;
                return;
            }
            Application.Run(new MonitorForm(args.Length > 0 && args[0] == "--demo"));
        }
    }

    sealed class MonitorForm : Form {
        static readonly Color Bg = Color.FromArgb(21,23,25), Body = Color.FromArgb(44,48,56),
            Edge = Color.FromArgb(117,124,135), Green = Color.FromArgb(44,246,125),
            Ink = Color.FromArgb(19,22,26), Light = Color.FromArgb(238,241,245),
            Muted = Color.FromArgb(157,166,178), Fill = Color.FromArgb(22,117,70);
        static readonly string[] Names = { "Up","Down","Left","Right","Start","Back","L3","R3","LB","RB","A","B","X","Y" };
        static readonly ushort[] Flags = { 1,2,4,8,16,32,64,128,256,512,4096,8192,16384,32768 };
        readonly Timer clock = new Timer();
        readonly XInputState[] states = new XInputState[4];
        readonly bool[] online = new bool[4];
        readonly uint[] errors = new uint[4];
        readonly RadioButton[] slots = new RadioButton[4];
        readonly Canvas canvas;
        readonly Label status, footer;
        readonly bool demo;
        int selected;
        int lastScan;
        string error;
        public MonitorForm(bool simulate) {
            demo = simulate;
            Text = "X2M v0.1.0 - DirectX XInput test";
            BackColor = Bg; ForeColor = Light; Font = new Font("Segoe UI", 10);
            ClientSize = new Size(1000,775); MinimumSize = new Size(760,680);
            StartPosition = FormStartPosition.CenterScreen;
            var header = new Panel { Dock=DockStyle.Top, Height=54, Padding=new Padding(18,6,18,0) };
            var title = new Label { Text="X2M   v0.1.0  /  Controller input test", Font=new Font("Segoe UI",17,FontStyle.Bold), ForeColor=Green, Dock=DockStyle.Fill, TextAlign=ContentAlignment.MiddleLeft };
            status = new Label { Text="WAITING", Dock=DockStyle.Right, Width=190, TextAlign=ContentAlignment.MiddleRight, ForeColor=Muted };
            header.Controls.Add(title); header.Controls.Add(status);
            var devices = new FlowLayoutPanel { Dock=DockStyle.Top, Height=40, Padding=new Padding(18,0,0,0), WrapContents=false };
            for(int i=0;i<4;i++) {
                int slot=i;
                slots[i]=new RadioButton { Text="Controller "+(i+1)+" · offline", AutoSize=false, Width=170, Height=30, ForeColor=Muted, BackColor=Bg, Checked=i==0 };
                slots[i].CheckedChanged += delegate { if(slots[slot].Checked) { selected=slot; Poll(); } };
                devices.Controls.Add(slots[i]);
            }
            footer = new Label { Dock=DockStyle.Bottom, Height=38, TextAlign=ContentAlignment.MiddleCenter, ForeColor=Muted };
            canvas = new Canvas(this) { Dock=DockStyle.Fill };
            Controls.Add(canvas); Controls.Add(footer); Controls.Add(devices); Controls.Add(header);
            clock.Interval=16; clock.Tick += delegate { Poll(); };
            Shown += delegate { Poll(); clock.Start(); };
            FormClosed += delegate { clock.Stop(); clock.Dispose(); };
        }

        void Poll() {
            int now=Environment.TickCount;
            if (demo) {
                double t=now/1000.0;
                online[0]=true;
                states[0].Packet=unchecked((uint)now);
                states[0].Pad=new Gamepad {
                    LT=(byte)(127.5*(1+Math.Sin(t))), RT=(byte)(127.5*(1+Math.Cos(t*.8))),
                    LX=(short)(32767*Math.Sin(t)), LY=(short)(32767*Math.Cos(t)),
                    RX=(short)(28000*Math.Cos(t*.8)), RY=(short)(28000*Math.Sin(t*.8)),
                    Buttons=Flags[(int)(((uint)now/500)%14)]
                };
            } else {
                try {
                    if (unchecked(now-lastScan)>=500 || lastScan==0) {
                        for(int i=0;i<4;i++) Read(i); lastScan=now;
                    } else Read(selected);
                    error = null;
                } catch (DllNotFoundException) {
                    error="DirectX XInput DLL not available on this Windows system.";
                    Array.Clear(online,0,4);
                } catch (EntryPointNotFoundException) {
                    error="XInputGetState entry point not available.";
                    Array.Clear(online,0,4);
                }
            }
            for(int i=0;i<4;i++) {
                slots[i].Text="Controller "+(i+1)+" · "+(online[i]?"online":"offline");
                slots[i].ForeColor=online[i]?Green:Muted;
            }
            status.Text=demo?"SIMULATION":online[selected]?"CONNECTED":"NO CONTROLLER";
            status.ForeColor=demo?Color.Gold:online[selected]?Green:Muted;
            footer.Text=error ?? (demo?"Simulated inputs — not real hardware":online[selected] ?
                XInput.Driver+"  |  Packet "+states[selected].Packet+"  |  Unfiltered inputs  |  Guide button not exposed" :
                errors[selected]!=0 && errors[selected]!=1167?"XInput error "+errors[selected]:
                "Connect or pair an Xbox controller and select its online slot.");
            canvas.Invalidate();
        }

        void Read(int i) {
            XInputState state;
            uint result=XInput.Read((uint)i,out state);
            errors[i]=result; online[i]=result==0;
            states[i]=online[i]?state:new XInputState();
        }

        static bool On(Gamepad s, ushort bit) { return (s.Buttons & bit)!=0; }
        static void Label(Graphics g,string s,float x,float y,float size,Color color,bool bold) {
            using(var font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
            using(var brush=new SolidBrush(color))
            using(var format=new StringFormat { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center })
                g.DrawString(s,font,brush,new PointF(x,y),format);
        }
        static void Ellipse(Graphics g,float x,float y,float r,Color fill,Color edge,float width) {
            var rect=new RectangleF(x-r,y-r,r*2,r*2);
            using(var b=new SolidBrush(fill)) g.FillEllipse(b,rect);
            if(width>0) using(var p=new Pen(edge,width)) g.DrawEllipse(p,rect);
        }
        static GraphicsPath Rounded(float x,float y,float w,float h,float r) {
            var p=new GraphicsPath(); float d=2*r;
            p.AddArc(x,y,d,d,180,90); p.AddArc(x+w-d,y,d,d,270,90);
            p.AddArc(x+w-d,y+h-d,d,d,0,90); p.AddArc(x,y+h-d,d,d,90,90); p.CloseFigure();
            return p;
        }
        static void FillPath(Graphics g,GraphicsPath path,Color fill,Color edge,float width) {
            using(var b=new SolidBrush(fill))g.FillPath(b,path);
            if(width>0) using(var p=new Pen(edge,width){LineJoin=LineJoin.Round})g.DrawPath(p,path);
        }
        static PointF Bezier(PointF a,PointF b,PointF c,PointF d,float t) {
            float v=1-t;
            return new PointF(v*v*v*a.X+3*v*v*t*b.X+3*v*t*t*c.X+t*t*t*d.X,
                              v*v*v*a.Y+3*v*v*t*b.Y+3*v*t*t*c.Y+t*t*t*d.Y);
        }
        static PointF TriggerEdge(float t,bool inner,bool right) {
            PointF p=inner?
                Bezier(new PointF(250,90),new PointF(144,94),new PointF(106,164),new PointF(83,250),t):
                Bezier(new PointF(250,35),new PointF(125,-15),new PointF(44,66),new PointF(50,250),t);
            return right?new PointF(1000-p.X,p.Y):p;
        }
        static GraphicsPath TriggerPath(float extent,bool right) {
            var points=new PointF[66];
            for(int i=0;i<=32;i++) {
                float t=extent*i/32f;
                points[i]=TriggerEdge(t,false,right);
                points[65-i]=TriggerEdge(t,true,right);
            }
            var path=new GraphicsPath(); path.AddPolygon(points); return path;
        }
        static void Trigger(Graphics g,bool right,byte value) {
            using(var shape=TriggerPath(1,right)) {
                FillPath(g,shape,Body,Green,0);
                if(value>0) using(var part=TriggerPath(value/255f,right))FillPath(g,part,Fill,Green,0);
                using(var pen=new Pen(Green,6){LineJoin=LineJoin.Round})g.DrawPath(pen,shape);
            }
            Label(g,right?"RT":"LT",right?810:190,57,22,Light,true);
        }
        static void Bumper(Graphics g,float x,string name,bool on) {
            using(var p=Rounded(x-53,73,106,43,15))FillPath(g,p,on?Green:Color.FromArgb(77,83,93),Ink,2);
            Label(g,name,x,94,21,on?Ink:Light,true);
        }
        static void Stick(Graphics g,float x,float y,short sx,short sy,bool on) {
            Ellipse(g,x,y,69,Ink,Green,6);
            Ellipse(g,x+XInput.Axis(sx)*29,y-XInput.Axis(sy)*29,38,on?Green:Color.FromArgb(77,83,93),Edge,1);
        }
        static void Face(Graphics g,float x,float y,string name,Color c,bool on) {
            Ellipse(g,x,y,30,on?c:Body,c,4); Label(g,name,x,y,24,on?Ink:c,true);
        }
        static void Dpad(Graphics g,float x,float y,Gamepad pad) {
            using(var brush=new SolidBrush(Color.FromArgb(103,109,120)))g.FillRectangle(brush,x-20,y-20,40,40);
            float[] dx={0,0,-39,39},dy={-39,39,0,0};
            string[] marks={"▲","▼","◀","▶"};
            for(int i=0;i<4;i++) {
                float a=x+dx[i],b=y+dy[i];
                using(var brush=new SolidBrush(On(pad,Flags[i])?Green:Color.FromArgb(103,109,120)))
                    g.FillRectangle(brush,a-20,b-20,40,40);
                Label(g,marks[i],a,b,14,Ink,true);
            }
        }
        sealed class Canvas : Control {
            readonly MonitorForm owner;
            public Canvas(MonitorForm f) {owner=f; DoubleBuffered=true; ResizeRedraw=true; BackColor=Bg;}
            protected override void OnPaint(PaintEventArgs e) {
                base.OnPaint(e);
                var g=e.Graphics; g.SmoothingMode=SmoothingMode.AntiAlias;
                float scale=Math.Min(ClientSize.Width/1000f,ClientSize.Height/620f);
                if(scale<=0)return;
                g.TranslateTransform((ClientSize.Width-1000*scale)/2,(ClientSize.Height-620*scale)/2);
                g.ScaleTransform(scale,scale);
                var pad=owner.states[owner.selected].Pad;
                bool live=owner.online[owner.selected];
                using(var p=new GraphicsPath()) {
                    p.StartFigure(); p.AddLine(249,101,751,101);
                    p.AddBezier(751,101,865,125,927,266,947,405);
                    p.AddBezier(947,405,960,502,911,550,846,500);
                    p.AddBezier(846,500,790,466,741,404,696,376);
                    p.AddLine(696,376,304,376);
                    p.AddBezier(304,376,259,404,210,466,154,500);
                    p.AddBezier(154,500,89,550,40,502,53,405);
                    p.AddBezier(53,405,73,266,135,125,249,101);
                    p.CloseFigure(); FillPath(g,p,Body,Edge,5);
                }
                Trigger(g,false,pad.LT); Trigger(g,true,pad.RT);
                Bumper(g,310,"LB",On(pad,256)); Bumper(g,690,"RB",On(pad,512));
                Stick(g,269,227,pad.LX,pad.LY,On(pad,64)); Stick(g,614,344,pad.RX,pad.RY,On(pad,128));
                Face(g,791,149,"Y",Color.FromArgb(244,195,66),On(pad,32768));
                Face(g,857,214,"B",Color.FromArgb(241,88,97),On(pad,8192));
                Face(g,791,279,"A",Color.FromArgb(85,205,129),On(pad,4096));
                Face(g,725,214,"X",Color.FromArgb(79,153,246),On(pad,16384));
                Dpad(g,371,350,pad);
                Ellipse(g,500,177,35,Color.FromArgb(80,86,96),Edge,2); Label(g,"X",500,177,34,Color.PaleGreen,true);
                Ellipse(g,434,237,19,On(pad,32)?Green:Ink,Edge,1); Label(g,"◀",434,237,13,On(pad,32)?Ink:Muted,true);
                Ellipse(g,566,237,19,On(pad,16)?Green:Ink,Edge,1); Label(g,"☰",566,237,15,On(pad,16)?Ink:Muted,true);
                string[] names={"LX","LY","RX","RY","LT","RT"};
                int[] values={pad.LX,pad.LY,pad.RX,pad.RY,pad.LT,pad.RT};
                for(int i=0;i<6;i++) {
                    float x=22+i*160;
                    using(var box=Rounded(x,530,150,65,7))FillPath(g,box,Body,Edge,1);
                    Label(g,names[i],x+75,542,14,Muted,true);
                    Label(g,live?values[i].ToString():"—",x+75,560,21,Light,true);
                    Label(g,live?(i<4?XInput.Axis((short)values[i]):values[i]/255f).ToString("0.000"):"—",x+75,582,13,Muted,false);
                }
                string pressed="";
                for(int i=0;i<Flags.Length;i++)if(On(pad,Flags[i]))pressed+=(pressed.Length==0?"":", ")+Names[i];
                Label(g,"Buttons: "+(pressed.Length==0?"—":pressed)+"     |     Mask: "+(live?pad.Buttons.ToString("X4"):"—"),500,609,14,Light,false);
            }
        }
    }
}
