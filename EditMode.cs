using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;

namespace Gtk3SpriteEd
{
    class EditMode 
    {

        public enum EditTool {
            SELECT=0,
            PENCIL,
            RECTANGLE,
            ELLIPSE,
            FLOOD_FILL
        }

        public enum  UndoMode {
            NONE=0,
            PENCIL,
            RECTANGLE,
            ELLIPSE,
            FILL,
            FLIP_HORIZONTALY,
            FLIP_VERTICALY,
            SWING_RIGHT,
            SWING_LEFT
        }

        public static EditTool      mode      = EditTool.PENCIL;
        public static UndoMode      undo_mode = UndoMode.NONE;

        public static int           offSet = 0;
        public static int           nbPixelsWidth = 32;
        public static int           nbPixelsHeight = 32;

        public static double        scale = 1.0;
        public static double        origin_x = 0.0;
        public static double        origin_y = 0.0;

        public static double        old_px=0, old_py=0;

        public static Gdk.Pixbuf    sprite=null;
        public static Gdk.Pixbuf    sprite_bak=null;
        public static Gdk.Pixbuf    sprite_copy=null;

        public static RColor        foregroundColor=null;
        public static RColor        backgroundColor=null;

        public EditMode()
        {
        
        }

        public bool InSelectRect(SelectRect selrect,double mx,double my) {
            int    px1,py1;
            double x1,y1;
            int    px2,py2;
            double x2,y2;

            ( px1, py1) = selrect.GetCorner(0);
            ( x1, y1) = PixelToMouse(px1,py1);
            ( px2, py2) = selrect.GetCorner(2);
            ( x2, y2) = PixelToMouse(px2,py2);
            if (x2<x1) {
                var d  = x2;
                x2 = x1;
                x1 = d;
            }
            if (y2<y1) {
                var d = y2;
                y2 = y1;
                y1 = d;
            };
            y2 += offSet;
            x2 += offSet;
            return ((mx>=x1)&&(mx<=x2)&&(my>=y1)&&(my<=y2));
        }

        public int HitHandle(SelectRect selrect,double mx, double my) {
            int     id = -1;
            int     px,py;
            double  x,y;
            for (int i=0;i<4;i++) {
                ( px, py) = selrect.GetCorner(i);
                ( x, y)   = PixelToMouse(px,py);
                if ((mx>=x) && mx<=(x+(offSet)) &&
                        (my>=y) && my<=(y+(offSet))) {
                    id = i;
                    break;
                }
            }
            return id;
        }

        public void DrawSelectRect(Cairo.Context cr,SelectRect selrect) {

            int px1,py1;
            int px2,py2;
            double x1,y1;
            double x2,y2;
            double x,y;

            if (selrect.IsEmpty()==false) {
                //--
                ( px1, py1) = selrect.GetCorner(0);
                ( px2, py2) = selrect.GetCorner(2);
                ( x1, y1) = PixelToMouse(px1,py1);
                ( x2, y2) = PixelToMouse(px2,py2);

                if (x1>x2){
                    var d = x2;
                    x2 = x1;
                    x1 = d;
                }
                if (y1>y2){
                    var d = y2;
                    y2 = y1;
                    y1 = d;
                }

                //-- Draw Handles
                cr.SetSourceRGBA(0.0,0.0,1.0,1.0);
                double dx = (offSet - 5);
                x = x1 + 2.0;
                y = y1 + 2.0;
                cr.Rectangle(x,y,dx,dx);
                cr.Fill();
                x = x2 + 2.0;
                y = y1 + 2.0;
                cr.Rectangle(x,y,dx,dx);
                cr.Fill();
                x = x2 + 2.0;
                y = y2 + 2.0;
                cr.Rectangle(x,y,dx,dx);
                cr.Fill();
                x = x1 + 2.0;
                y = y2 + 2.0;
                cr.Rectangle(x,y,dx,dx);
                cr.Fill();

                //-- Draw Frame
                y2 += offSet;
                x2 += offSet;
                cr.SetSourceRGBA(0.0,0.0,1.0,0.1);
                cr.Rectangle(x1,y1,x2-x1,y2-y1);
                cr.Fill();
            }

        }

        public void BackupSprite()
        {
            if (sprite_bak!=null) sprite_bak.Dispose();
            sprite_bak = sprite.Copy();
        }

        public void RestoreSprite()
        {
            if ((sprite!=null) && (sprite_bak!=null))
                sprite_bak.CopyArea( 0, 0, sprite_bak.Width, sprite_bak.Height, sprite, 0, 0);
        }

        public (int, int) MouseToPixel(double mx,double my)
        {
            var px = (int) ((mx-2) / EditMode.offSet);
            var py = (int) ((my-2) / EditMode.offSet);
            return (px,py);
            //return ((px)>=0) && ((px)<EditMode.nbPixelsWidth) && ((py)>=0) && ((py)<EditMode.nbPixelsHeight);
        }

        public (double mx,double my) PixelToMouse(int px,int py)
        {
            var mx = px*EditMode.offSet + 2;
            var my = py*EditMode.offSet + 2;
            return (mx,my);
        }

        public void PutPixel(Pixbuf sprite,int ix,int iy,byte r,byte g,byte b,byte a)
        {
           if ((sprite!=null)&&(ix>=0)&&(ix<sprite.Width)&&(iy>=0)&&(iy<sprite.Height)){

                int n_channels = sprite.NChannels;
                int row_stride = sprite.Rowstride;
 
                IntPtr pixs = sprite.Pixels;

                unsafe{
                    
                    byte *desDeb = (byte *) pixs.ToPointer();
                    byte *des = desDeb + iy*row_stride + ix*n_channels;
                    *des = r;
                    des++;
                    *des = g;
                    des++;
                    *des = b;
                    des++;
                    *des = a;
                }

            }
        }

        public void GetPixel(Pixbuf sprite,int ix,int iy,out byte r,out byte g,out byte b,out byte a)
        {
            r = 0;
            g = 0;
            b = 0;
            a = 0; 
            if ((sprite!=null)&&(ix>=0)&&(ix<sprite.Width)&&(iy>=0)&&(iy<sprite.Height)){

                int n_channels = sprite.NChannels;
                int row_stride = sprite.Rowstride;
 
                IntPtr pixs = sprite.Pixels;

                unsafe{
                    
                    byte *desDeb = (byte *) pixs.ToPointer();
                    byte *des = desDeb + iy*row_stride + ix*n_channels;
                    r = *des;
                    des++;
                    g = *des;
                    des++;
                    b = *des;
                    des++;
                    a = *des;
                }

            }
        }

        public void BlitPixbuf(Pixbuf srcPixbuf,int srcX,int srcY,int width,int height,
                                Pixbuf desPixbuf,int desX,int desY)
        {
            //------------------------------------------------------
            if ((srcPixbuf!=null)&&(desPixbuf!=null)){
                
                int desNChannels = desPixbuf.NChannels;
                int desRowStride = desPixbuf.Rowstride;
                int srcNChannels = srcPixbuf.NChannels;
                int srcRowStride = srcPixbuf.Rowstride;

                IntPtr desPixs = desPixbuf.Pixels;
                IntPtr srcPixs = srcPixbuf.Pixels;

                int desW = desPixbuf.Width;
                int desH = desPixbuf.Height;

                unsafe{

                    byte *desDeb = (byte *) desPixs.ToPointer();
                    byte *srcDeb = (byte *) srcPixs.ToPointer();

                    int yd = desY;
                    int xd;
                    for(int y=srcY;y<(srcY+height);y++){
                        if (yd>=0){
                            if (yd<desH){
                                xd = desX;
                                byte *srcYDeb = srcDeb + y*srcRowStride;
                                byte *desYDeb = desDeb + yd*desRowStride;
                                for(int x=srcX;x<(srcX+width);x++){
                                    if (xd>=0){
                                        if (xd<desW){
                                            byte *src = srcYDeb + x*srcNChannels;
                                            byte *des = desYDeb + xd*desNChannels;
                                            byte a = *(src+3);
                                            if (a!=0){
                                                *des++ = *src++;
                                                *des++ = *src++;
                                                *des++ = *src;
                                                *des = a;
                                            }
                                        }else{
                                            break;
                                        }
                                    }
                                    xd++;
                                }     
                            }else{
                                break;
                            }
                        }
                        //--
                        yd++;
                    }

                }

            }

        }


        public void Line(Pixbuf pixbuf, int x0, int y0, int x1, int y1, RColor col)
        /*----------------------------------------------------------------------------*\
            Description :



            Date de création : 24-04-2014                       Raymond NGUYEN THANH
        \*----------------------------------------------------------------------------*/
        {
            int     width, height, n_channels;
            bool    steep;
            int     deltax,deltay;
            int     error;
            int     x,y,ystep;
            int     dum;
            //-----------------------------------------------------------------------

            if (pixbuf==null) return;

            n_channels = pixbuf.NChannels;
            //g_assert (pixbuf->get_colorspace() == Gdk::COLORSPACE_RGB); // gdk_pixbuf_get_colorspace (pixbuf)
            //g_assert (pixbuf->get_bits_per_sample()== 8); //  gdk_pixbuf_get_bits_per_sample (pixbuf)
            //g_assert (pixbuf->get_has_alpha()); //gdk_pixbuf_get_has_alpha (pixbuf)
            //g_assert (n_channels == 4);

            width = pixbuf.Width;// gdk_pixbuf_get_width (pixbuf);
            height = pixbuf.Height; // gdk_pixbuf_get_height (pixbuf);


            if ( ((x0 >= 0 && x0 < width) && (y0 >= 0 && y0 < height)) &&
                ((x1 >= 0 && x1 < width) && (y1 >= 0 && y1 < height)) ){

                steep = (Math.Abs(y1-y0) > Math.Abs(x1-x0));
                if (steep){
                    dum = x0;
                    x0  = y0;
                    y0  = dum;
                    dum = x1;
                    x1  = y1;
                    y1  = dum;
                }
                if (x0>x1){
                    dum = x0;
                    x0  = x1;
                    x1  = dum;
                    dum = y0;
                    y0  = y1;
                    y1  = dum;
                }

                deltax = x1 - x0;
                deltay = Math.Abs(y1-y0);
                error  = deltax / 2;

                y  = y0;
                if (y0 < y1){
                    ystep = 1;
                }else{
                    ystep = -1;
                }

                for(x=x0;x<=x1;x++){
                    if (steep){
                        PutPixel( pixbuf , y, x, col.Red, col.Green, col.Blue, col.Alpha);
                    }else{
                        PutPixel( pixbuf , x, y, col.Red, col.Green, col.Blue, col.Alpha);
                    }
                    error = error - deltay;
                    if (error<0){
                        y = y + ystep;
                        error = error + deltax;
                    }
                }
            }

        }

        public void FillRectangle(Pixbuf sprite, 
                                    int x0, int y0, int x1, int y1, byte r, byte g, byte b, byte a)
        {

            if (sprite==null) return;

            if (x1<x0) {
                (x1,x0) = (x0,x1);
            };

            if (y1<y0) {
                (y1,y0) = (y0,y1);
            };

            if ((x0!=x1) || (y0!=y1)) {


                int n_channels = sprite.NChannels;
                int row_stride = sprite.Rowstride;
                int width = sprite.Width;
                int height = sprite.Height;

                IntPtr pixs = sprite.Pixels;

                unsafe{

                    byte *desDeb = (byte *) pixs.ToPointer();

                    for (int y=y0;y<=y1;y++){
                        if ((y>=0)&&(y<height)){
                            byte *desRow = desDeb + y*row_stride;
                            for (int x=x0;x<=x1;x++){
                                if ((x>=0)&&(x<width)){
                                    byte *des = desRow + x*n_channels;
                                    *des = r;
                                    des++;
                                    *des = g;
                                    des++;
                                    *des = b;
                                    des++;
                                    *des = a;
                                }
                            }
                        }
                    
                    }

                }

            }
        }

        public void FillRectangle(Pixbuf sprite, int x0, int y0, int x1, int y1, RColor col)
        {

            if (sprite==null) return;
            FillRectangle(sprite, x0, y0, x1, y1, col.Red, col.Green, col.Blue, col.Alpha);

        }

        public void FlipHorizontaly()
        {

            if ((EditMode.sprite==null)||(EditMode.sprite_bak==null)) return;

            var n_channels = EditMode.sprite.NChannels;
            var width = EditMode.sprite.Width;
            var height = EditMode.sprite.Height;
            var row_stride = EditMode.sprite.Rowstride;

            IntPtr srcpixs = EditMode.sprite_bak.Pixels; 
            IntPtr despixs = EditMode.sprite.Pixels;

            unsafe{

                byte *srcDeb = (byte *) srcpixs.ToPointer();
                byte *desDeb = (byte *) despixs.ToPointer();
                
                var w = width - 1;

                for (int y=0;y<height;y++){
                    int yOffset = y * row_stride;
                    for (int x=0;x<width;x++){
                        var pSrc = srcDeb + yOffset + x *n_channels;
                        var pDes =  desDeb + yOffset + (w - x) * n_channels;
                        *pDes++ = *pSrc++;
                        *pDes++ = *pSrc++;
                        *pDes++ = *pSrc++;
                        *pDes = *pSrc;
                    }
                }

            } 

        } 

        public void FlipVerticaly()
        {
            
            if ((EditMode.sprite==null)||(EditMode.sprite_bak==null)) return;
            
            var n_channels = EditMode.sprite.NChannels;
            var width = EditMode.sprite.Width;
            var height = EditMode.sprite.Height;
            var row_stride = EditMode.sprite.Rowstride;

            IntPtr srcpixs = EditMode.sprite_bak.Pixels; 
            IntPtr despixs = EditMode.sprite.Pixels;

            unsafe{

                byte *srcDeb = (byte *) srcpixs.ToPointer();
                byte *desDeb = (byte *) despixs.ToPointer();
                
                var h = height - 1;

                for (int y=0;y<height;y++){
                    int ySrcOffset = y * row_stride;
                    int yDesOffset = (h-y) * row_stride;
                    for (int x=0;x<width;x++){
                        var pSrc = srcDeb + ySrcOffset + x *n_channels;
                        var pDes = desDeb + yDesOffset + x * n_channels;
                        *pDes++ = *pSrc++;
                        *pDes++ = *pSrc++;
                        *pDes++ = *pSrc++;
                        *pDes = *pSrc;
                     }
                }

            } 

        }

        public void Swing90Left()
        {
            //----------------------------------------------------------

            int w = EditMode.sprite.Width;
            int h = EditMode.sprite.Height;
            if (w!=h){
                var dmax = (h>w?h:w);
                if (EditMode.sprite_bak!=null) EditMode.sprite_bak.Dispose();
                EditMode.sprite_bak = new Pixbuf(Colorspace.Rgb, true, 8 , dmax, dmax);
            }else{
                if (EditMode.sprite_bak==null){
                    EditMode.sprite_bak = new Pixbuf(Colorspace.Rgb, true, 8 , w, h);
                }
            }
            if (EditMode.sprite_bak!=null){
                EditMode.sprite.CopyArea(0,0,w,h,EditMode.sprite_bak,0,0);
                EditMode.undo_mode = EditMode.UndoMode.SWING_LEFT;
            }

            Pixbuf spriteDes = new Pixbuf(Colorspace.Rgb, true, 8 , h, w);

            var rowStrideDes = spriteDes.Rowstride;
            IntPtr pixsDes = spriteDes.Pixels;
            var nChannelsDes = spriteDes.NChannels;

            var rowStrideSrc = EditMode.sprite.Rowstride;
            IntPtr pixsSrc   = EditMode.sprite.Pixels;
            var nChannelsSrc = EditMode.sprite.NChannels;

            unsafe
            {

                byte *desDeb = (byte *) pixsDes.ToPointer();
                byte *srcDeb = (byte *) pixsSrc.ToPointer();

                int    offSetH = w - 1;
                for (int x=0;x<w;x++){
                    for(int y=0;y<h;y++){
                        var pSrc = srcDeb + x * nChannelsSrc + y * rowStrideSrc ;
                        var pDes = desDeb + y * nChannelsDes  + (offSetH-x) * rowStrideDes ;
                        *pDes++ = *pSrc++;
                        *pDes++ = *pSrc++;
                        *pDes++ = *pSrc++;
                        *pDes = *pSrc;
                    }

                }

            }

            EditMode.nbPixelsWidth = h;
            EditMode.nbPixelsHeight = w;

            EditMode.sprite = spriteDes;

        }

        public void Swing90Right()
        {
            //----------------------------------------------------------
            int w = EditMode.sprite.Width;
            int h = EditMode.sprite.Height;
            if (w!=h){
                var dmax = (h>w?h:w);
                if (EditMode.sprite_bak!=null) EditMode.sprite_bak.Dispose();
                EditMode.sprite_bak = new Pixbuf(Colorspace.Rgb, true, 8 , dmax, dmax);
            }else{
                if (EditMode.sprite_bak==null){
                    EditMode.sprite_bak = new Pixbuf(Colorspace.Rgb, true, 8 , w, h);
                }
            }
            if (EditMode.sprite_bak!=null){
                EditMode.sprite.CopyArea(0,0,w,h,EditMode.sprite_bak,0,0);
                EditMode.undo_mode = EditMode.UndoMode.SWING_RIGHT;
            }

            Pixbuf spriteDes = new Pixbuf(Colorspace.Rgb, true, 8 , h, w);

            var rowStrideDes = spriteDes.Rowstride;
            IntPtr pixsDes = spriteDes.Pixels;
            var nChannelsDes = spriteDes.NChannels;

            var rowStrideSrc = EditMode.sprite.Rowstride;
            IntPtr pixsSrc   = EditMode.sprite.Pixels;
            var nChannelsSrc = EditMode.sprite.NChannels;

            unsafe
            {

                byte *desDeb = (byte *) pixsDes.ToPointer();
                byte *srcDeb = (byte *) pixsSrc.ToPointer();

                int    offSetW = h - 1;
                for (int x=0;x<w;x++){
                    for(int y=0;y<h;y++){
                        var pSrc = srcDeb + x * nChannelsSrc + y * rowStrideSrc;
                        var pDes = desDeb + (offSetW - y) * nChannelsDes  + x * rowStrideDes;
                        *pDes++ = *pSrc++;
                        *pDes++ = *pSrc++;
                        *pDes++ = *pSrc++;
                        *pDes = *pSrc;
                    }

                }

            }

            EditMode.nbPixelsWidth = h;
            EditMode.nbPixelsHeight = w;

            EditMode.sprite = spriteDes;

        }

        public bool PtInEditArea(double x, double y)
        {
            //----------------------------------------------------------
            double limLeft, limRight, limTop, limBottom;
            (limLeft,limTop) = PixelToMouse(0, 0);
            (limRight,limBottom) = PixelToMouse(nbPixelsWidth+1, nbPixelsHeight + 1);
            return (x >= limLeft) && (x <= limRight) && (y >= limTop) && (y < limBottom);
        }

        public bool PtInSprite(int x, int y)
        {
            //----------------------------------------------------------
            return (x >= 0) && (x < sprite.Width) && (y >= 0) && (y < sprite.Height);
        }

        public virtual void InitTool()
        {
            
        }

        public virtual bool OnDrawn (Cairo.Context cr)
        {
             return false;
        }

        public virtual bool OnButtonPressEvent(EventButton evnt)
        {
            return false;
        }

        public virtual bool OnButtonReleaseEvent(EventButton evnt)
        {

            return false;
        }

        public virtual bool OnMotionNotifyEvent(EventMotion evnt)
        {
            return false;
        }

    }

}