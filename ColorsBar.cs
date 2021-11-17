using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;

namespace Gtk3SpriteEd
{
    class ColorsBar : Gtk.DrawingArea
    {

        public delegate void ForeColorChangedEventHandler(RColor color);
        public event ForeColorChangedEventHandler ForeColorChanged;

        public delegate void BackColorChangedEventHandler(RColor color);
        public event BackColorChangedEventHandler BackColorChanged;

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
            palette[i] = new RColor(0, 0, 0, 255);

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

                }else if  (evnt.Type==Gdk.EventType.DoubleButtonPress){
                    //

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
        
    }

}