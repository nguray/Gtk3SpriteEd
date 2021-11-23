using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;
using System.IO;
using System.Text;

namespace Gtk3SpriteEd
{
    class ColorsBar : Gtk.DrawingArea
    {

        public delegate void ForeColorChangedEventHandler(RColor color);
        public event ForeColorChangedEventHandler ForeColorChanged;

        public delegate void BackColorChangedEventHandler(RColor color);
        public event BackColorChangedEventHandler BackColorChanged;

        public delegate void RequestChooseColorEventHandler(int idColor);
        public event RequestChooseColorEventHandler RequestChooseColor;


        public delegate void ColorsChangedEventHandler(RColor foreColor,RColor backColor);
        public event ColorsChangedEventHandler ColorsChanged;

        public int      nbRows = 2;
        public int      nbColumns = 16;
        public double   cellSize = 22.0f;

        private RColor[] palette = new RColor[32];

        private RColor foregroundColor;
        private RColor backgroundColor;


        public ColorsBar() : base()
        {
            //SetSizeRequest(100, 400);
            Events |= Gdk.EventMask.ButtonPressMask | Gdk.EventMask.ButtonReleaseMask |
                      Gdk.EventMask.PointerMotionMask | Gdk.EventMask.PointerMotionHintMask;

            int i=0;
            palette[i++] = new RColor(0,0,0,0);
            palette[i++] = new RColor(0, 0, 0, 255);
            palette[i++] = new RColor(127, 127, 127, 255);
            palette[i++] = new RColor(136, 0, 21, 255);
            palette[i++] = new RColor(237, 28, 36, 255);
            palette[i++] = new RColor(255, 127, 39, 255);
            palette[i++] = new RColor(255, 242, 0, 255);
            palette[i++] = new RColor(34, 177, 79, 255);
            palette[i++] = new RColor(0, 162, 232, 255);
            palette[i++] = new RColor(0, 162, 232, 255);
            palette[i++] = new RColor(0, 162, 232, 255);
            palette[i++] = new RColor(0, 162, 232, 255);
            palette[i++] = new RColor(0, 162, 232, 255);
            palette[i++] = new RColor(0, 162, 232, 255);
            palette[i++] = new RColor(0, 162, 232, 255);
            palette[i++] = new RColor(0, 162, 232, 255);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i++] = new RColor(0, 0, 0, 0);
            palette[i]   = new RColor(0, 0, 0, 255);

            foregroundColor = new RColor(0, 0, 0, 255);
            backgroundColor = new RColor(0, 0, 0, 0);

        }

        protected override void OnGetPreferredHeight(out int minimum_height, out int natural_height)
        {
            minimum_height = 24;
            natural_height = 50;
        }

        protected override void OnGetPreferredWidth(out int minimum_width, out int natural_width)
        {
            minimum_width = 24;
            natural_width = 32;
        }

        protected void DrawCell(Cairo.Context cr, double x, double y,
                                                double csize, byte r, byte g, byte b, byte a)
        {
            if (a == 0){
                cr.SetSourceRGBA(0.5, 0.5, 0.5, 1);
                cr.LineWidth = 1.0;
                cr.Antialias = Cairo.Antialias.None;
                cr.MoveTo(x+1, y+1);
                cr.LineTo(x+csize-1, y+csize-1);
                cr.MoveTo(x+csize-1, y+1);
                cr.LineTo(x+1, y+csize-1);
                cr.Rectangle(x+1, y+1, csize-2, csize-2);
                cr.Stroke();

            }else{
                cr.SetSourceRGBA(r/255.0, g/255.0, b/255.0, a/255.0);
                cr.Rectangle(x+1, y+1, csize-2, csize-2);
                cr.Fill();
                
            }

        }

        protected override bool OnDrawn (Cairo.Context cr)
        {

            cellSize = (Allocation.Height-2)/2.0;

            int iRow = 0;
            int iCol = 0;
            var cs = cellSize - 2;
            foreach (RColor colRect in palette) {
                var x = iCol*cellSize + 2*cellSize;
                var y = iRow*cellSize;
                DrawCell(cr, x, y, cellSize, colRect.Red,
                            colRect.Green, colRect.Blue, colRect.Alpha);
                iCol++;
                if (iCol >= nbColumns){
                    iCol = 0;
                    iRow += 1;
                }
            }
            // Draw BackgroundColor
            cs = cellSize*2;
            DrawCell(cr, 0, 0, cs, backgroundColor.Red, backgroundColor.Green,
                        backgroundColor.Blue, backgroundColor.Alpha);
            // Draw ForegroundColor
            cs = cellSize;
            DrawCell(cr, 0, 0, cs, foregroundColor.Red, foregroundColor.Green,
                        foregroundColor.Blue, foregroundColor.Alpha);

            return base.OnDrawn (cr);
        }

        protected int MouseToIndexCol(double mx, double my)
        {
            if (mx > 2*cellSize){
                int iRow = (int) (my/cellSize);
                int iCol = (int) ((mx-2*cellSize)/cellSize);
                return iCol+iRow*nbColumns;
            }
            return -1;
        }

        protected override bool OnButtonPressEvent(EventButton evnt)
        {
            var mx = evnt.X;
            var my = evnt.Y;

            if (evnt.Button==1){
                if ((evnt.State & Gdk.ModifierType.ShiftMask)!=0){
                    //
                    var idCol = MouseToIndexCol(mx, my);
                    if (idCol!=-1){
                        var selCol = palette[idCol];
                        selCol.Red = foregroundColor.Red;
                        selCol.Green = foregroundColor.Green;
                        selCol.Blue  = foregroundColor.Blue;
                        selCol.Alpha = foregroundColor.Alpha;
                        QueueDraw();
                    }

                }else if  (evnt.Type==Gdk.EventType.DoubleButtonPress){
                    //
                    var idCol = MouseToIndexCol(mx, my);
                    if (idCol!=-1){
                        RequestChooseColor?.Invoke(idCol);
                        QueueDraw();
                    }
                }else{
                    if (mx < 2*cellSize){
                        // Swap Fore et Back color
                        var d = foregroundColor;
                        foregroundColor = backgroundColor;
                        backgroundColor = d;
                        ColorsChanged?.Invoke(foregroundColor,backgroundColor);
                        QueueDraw();
                    }else{
                        // Select Foreground Color
                        var idCol = MouseToIndexCol(mx, my);
                        if (idCol >= 0){
                            var col = palette[idCol];
                            foregroundColor.Alpha = col.Alpha;
                            foregroundColor.Red = col.Red;
                            foregroundColor.Green = col.Green;
                            foregroundColor.Blue = col.Blue;
                            ForeColorChanged?.Invoke(foregroundColor);
                            QueueDraw();
                        }
                    }
                    
                }
            }else if (evnt.Button==3){
                if (mx > 2*cellSize){
                        var idCol = MouseToIndexCol(mx, my);
                        if (idCol >= 0){
                            var col = palette[idCol];
                            backgroundColor.Alpha = col.Alpha;
                            backgroundColor.Red = col.Red;
                            backgroundColor.Green = col.Green;
                            backgroundColor.Blue = col.Blue;
                            BackColorChanged?.Invoke(backgroundColor);
                            QueueDraw();
                        }

                }
            }

            return base.OnButtonPressEvent (evnt);
        }

        protected override bool OnButtonReleaseEvent(EventButton evnt)
        {

            return base.OnButtonReleaseEvent (evnt);
        }

        private static void WriteLine(FileStream fs, string value)
        {
            byte[] info = new UTF8Encoding(true).GetBytes(value);
            fs.Write(info, 0, info.Length);
        }

        public void SavePalette()
        {
            string path = @"Palette.cfg";
            //------------------------------------------------------
            // Delete the file if it exists.
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            using (FileStream fs = File.Create(path))
            {
                String lin;
                RColor  col;
                //-- Store Foreground Color
                lin = String.Format("{0},{1},{2},{3}\n",
                                        foregroundColor.Red,
                                        foregroundColor.Green,
                                        foregroundColor.Blue,
                                        foregroundColor.Alpha);
                WriteLine(fs,lin);
                lin = String.Format("{0},{1},{2},{3}\n",
                                        backgroundColor.Red,
                                        backgroundColor.Green,
                                        backgroundColor.Blue,
                                        backgroundColor.Alpha);
                WriteLine(fs,lin);
                for(int i=0;i<32;i++){
                    col = palette[i];
                    lin = String.Format("{0},{1},{2},{3}\n",col.Red,col.Green,col.Blue,col.Alpha);
                    WriteLine(fs,lin);
                }

            }


        }

        private (byte r,byte g,byte b,byte a) GetRGBA(string line)
        {
            byte[] rgba = new byte[4]; 
            char[] delimiterChars = { ' ', ',', '.', ':', '\t' };
            string[] words = line.Split(delimiterChars);
            int i =0;
            foreach(string w in words){
                rgba[i] = byte.Parse(w);
                i++;
                if (i>4) break;
            }
            return (rgba[0],rgba[1],rgba[2],rgba[3]);

        } 

        public void LoadPalette()
        {
            int    i=0,iLine = 0;
            RColor color;
            string path = @"Palette.cfg";
            //------------------------------------------------------
            try
            {
                
                foreach (string line in System.IO.File.ReadLines(path))
                {
                    if (iLine==0){
                        ( foregroundColor.Red, foregroundColor.Green, foregroundColor.Blue, foregroundColor.Alpha) = GetRGBA(line);
                    }else if (iLine==1){
                        ( backgroundColor.Red, backgroundColor.Green, backgroundColor.Blue, backgroundColor.Alpha) = GetRGBA(line);
                    }else{
                        color = palette[i++];
                        ( color.Red, color.Green, color.Blue, color.Alpha ) = GetRGBA(line);
                        if (i>31) break;
                    }
                    iLine++;

                }
            }
            catch (FileNotFoundException uAEx)
            {
                Console.WriteLine(uAEx.Message);
            }

        }

        public RColor GetForegroundColor()
        {
            return foregroundColor;
        }

        public void SetForegroundColor(byte Red, byte Green, byte Blue, byte Alpha)
        {
            foregroundColor.Red = Red;
            foregroundColor.Green = Green;
            foregroundColor.Blue = Blue;
            foregroundColor.Alpha = Alpha;
            QueueDraw();    
        }

        public RColor GetBackgroundColor()
        {
            return backgroundColor;
        }

        public RColor GetColor(int idColor)
        {
            if ((idColor>=0)&&(idColor<32)){
                return palette[idColor];
            }else{
                return null;
            }
        }

        public void SetRGBA(int idColor,byte r,byte g,byte b,byte a)
        {
            if ((idColor>=0)&&(idColor<32)){
                var color = palette[idColor];
                color.Red = r;
                color.Green = g;
                color.Blue = b;
                color.Alpha = a;
                QueueDraw();
            }
        }

    }

}