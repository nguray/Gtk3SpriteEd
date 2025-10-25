using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;

namespace Gtk3SpriteEd
{
    class SpritesBar : Gtk.DrawingArea
    {
        public delegate void SpriteChangedEventHandler(Pixbuf sprite);
        public event SpriteChangedEventHandler SpriteChanged;

        private Pixbuf[] tblSprites = new Pixbuf[8];
        private string[] tblFileNames = new string[8]; 
        private int nbCells = 8;
        private int cellSize = 40;
        private int idSelect = 0;
        private uint IdTimeout = 0;
        private int IdSequence = -1;

        public SpritesBar() : base()
        {
            //SetSizeRequest(100, 400);
            Events |= Gdk.EventMask.ButtonPressMask | Gdk.EventMask.ButtonReleaseMask |
                      Gdk.EventMask.PointerMotionMask | Gdk.EventMask.PointerMotionHintMask;

            for (int i=0;i<8;i++){
                tblSprites[i] = new Pixbuf(Colorspace.Rgb, true, 8 ,32, 32);
                tblSprites[i].Fill(0x00000000);
            }

        }

        protected override void OnGetPreferredHeight(out int minimum_height, out int natural_height)
        {
            minimum_height = 64;
            natural_height = 64*8;
        }

        protected override void OnGetPreferredWidth(out int minimum_width, out int natural_width)
        {
            minimum_width = 64;
            natural_width = 82;
        }

        protected override bool OnDrawn (Cairo.Context cr)
        {
            int x,y;

            cellSize = Allocation.Width - 8;
            //-- Draw Cells
            cr.Antialias = Cairo.Antialias.None;
            cr.LineWidth = 2;
            cr.SetSourceRGBA(0.5, 0.5, 0.5, 1);
            x = ( Allocation.Width - cellSize) / 2;
            for (int i=0;i<nbCells;i++){
                y = i * cellSize + 2;
                cr.Rectangle(x, y, cellSize, cellSize);
                cr.Stroke();
            }

            //-- Draw Select mark
            var xLeft = (Allocation.Width - cellSize)/2 + 2;
            var yTop = idSelect * cellSize + 2 + 2;
            var yBottom = yTop + cellSize - 4;
            var xRight = xLeft + cellSize - 4;
            cr.SetSourceRGBA(1, 0.5, 0.5, 1);
            //--
            cr.MoveTo(xLeft, yTop+6);
            cr.LineTo(xLeft, yTop);
            cr.LineTo(xLeft+6, yTop);
            cr.MoveTo(xLeft, yBottom-6);
            cr.LineTo(xLeft, yBottom);
            cr.LineTo(xLeft+6, yBottom);
            // --
            cr.MoveTo(xRight, yTop+6);
            cr.LineTo(xRight, yTop);
            cr.LineTo(xRight-6, yTop);
            cr.MoveTo(xRight, yBottom-6);
            cr.LineTo(xRight, yBottom);
            cr.LineTo(xRight-6, yBottom);
            cr.Stroke();

            //-- Draw sprites
            int w,h;
            for (int i=0; i<nbCells; i++){
                var sprite = tblSprites[i];
                if (sprite != null){
                    w = sprite.Width;
                    h = sprite.Height;
                    x = Allocation.Width/2 - w/2;
                    y = cellSize*i + cellSize/2 - h/2;
                    Gdk.CairoHelper.SetSourcePixbuf(cr, sprite, x, y);
                    cr.Paint();
                }
            }

            //--
            if (IdSequence>=0){
                var sprite = tblSprites[IdSequence];
                if ( sprite != null){
                    int left, right;
                    left = 0;
                    right = cellSize;
                    x = (left + right) / 2 - (sprite.Width / 2);
                    y = nbCells * cellSize + cellSize / 2 - (sprite.Height / 2);
                    Gdk.CairoHelper.SetSourcePixbuf(cr, tblSprites[IdSequence], x, y);
                    cr.Paint();
                    //-- Draw sequence mark
                    xLeft = (Allocation.Width - cellSize)/2 + 2;
                    yTop = IdSequence * cellSize + 2 + 2;
                    yBottom = yTop + cellSize - 4;
                    xRight = xLeft + cellSize - 4;
                    cr.SetSourceRGBA(0.0, 0.0, 0.9, 1.0);
                    int xCenter = (xLeft + xRight)/2;
                    int yCenter = (yTop+yBottom)/2;
                    cr.MoveTo(xCenter-4, yTop);
                    cr.LineTo(xCenter+4, yTop);
                    cr.MoveTo(xCenter-4, yBottom);
                    cr.LineTo(xCenter+4, yBottom);
                    cr.MoveTo(xLeft, yCenter-4);
                    cr.LineTo(xLeft, yCenter+4);
                    cr.MoveTo(xRight, yCenter-4);
                    cr.LineTo(xRight, yCenter+4);
                    cr.Stroke();

                }
            }


            return base.OnDrawn (cr);
        }

        protected override bool OnButtonPressEvent(EventButton evnt)
        {
            var mx = evnt.X;
            var my = evnt.Y;
            if (evnt.Button == 1){
                var id = (int) ((my-2)/cellSize);
                if ((id != idSelect) && (id < nbCells)){
                    idSelect = id;
                    Pixbuf sprite = tblSprites[id];
                    SpriteChanged?.Invoke(sprite);
                    QueueDraw();
                }
            }
            return base.OnButtonPressEvent (evnt);
        }

        protected override bool OnButtonReleaseEvent(EventButton evnt)
        {

            return base.OnButtonReleaseEvent (evnt);
        }

        public void NewCurrentSprite(int width,int height)
        {
            var newSprite = new Pixbuf(Colorspace.Rgb, true, 8 ,width, height);
            if (newSprite!=null){
                newSprite.Fill(0x00000000);
                tblSprites[idSelect].Dispose();
                tblSprites[idSelect] = newSprite;
                tblFileNames[idSelect] = null;
                SpriteChanged?.Invoke(newSprite);
                QueueDraw();
            }
        }

        public Pixbuf CurrentSprite()
        {
            return tblSprites[idSelect];
        }

        public void RefreshDisplay(EventArgs args)
        {
            QueueDraw();
        }

        public void LoadCurrentSprite(string fileName)
        {
            var newSprite = new Gdk.Pixbuf (fileName);
            if (newSprite!=null){
                if (tblSprites[idSelect]!=null){
                    tblSprites[idSelect].Dispose();
                }
                tblSprites[idSelect] = newSprite;
                tblFileNames[idSelect] = new string(fileName);
                SpriteChanged?.Invoke(newSprite);
                QueueDraw();
            }
        }

        public void SaveCurrentSprite()
        {
            var fileName = tblFileNames[idSelect];
            if (fileName!=null){
                var curSprite = tblSprites[idSelect];
                if (curSprite!=null){
                    curSprite.Save(tblFileNames[idSelect],"png");
                }

            }
        }

        public void SaveCurrentSprite(string fileName)
        {
            if (fileName!=null){
                if (fileName.EndsWith(".png")==false){
                    fileName += ".png";
                }
                tblFileNames[idSelect] = fileName;
                var curSprite = tblSprites[idSelect];
                if (curSprite!=null){
                    curSprite.Save(tblFileNames[idSelect],"png");
                }

            }
        }

        public string GetCurrentFileName()
        {
            return tblFileNames[idSelect];
        }

        public void OnSpriteTransform(Pixbuf newSprite)
        {
            if (tblSprites[idSelect]!=null){
                tblSprites[idSelect].Dispose();
            }
            tblSprites[idSelect] = newSprite;
            QueueDraw();
        }

        public bool NextSpriteTimeOut()
        {
            IdSequence++;
            if (IdSequence>=nbCells){
                IdSequence = 0;
            }
            QueueDraw();
            return true;
        }

        public void PlaySequence(){
            if (IdTimeout==0){
                IdSequence = 0;
                IdTimeout = GLib.Timeout.Add(900,new TimeoutHandler(NextSpriteTimeOut));
            }else{
                GLib.Timeout.Remove(IdTimeout);
                IdTimeout = 0;
                IdSequence = -1;
                QueueDraw();
            }
        }




    }
    
}