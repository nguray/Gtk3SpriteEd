using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;

namespace Gtk3SpriteEd
{

    class RectangleMode : EditMode
    {

        public SelectRect select_rect=null;

        public RectangleMode() : base()
        {
            select_rect = new SelectRect();

        }

        public void InitMode()
        {
            select_rect.Init();
        }

        public void DrawRectangle(Pixbuf sprite, int x0, int y0, int x1, int y1, RColor col)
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

                    //-- Tracer les lignes horizontales
                    if ((y0>=0)&&(y0<height)){
                        byte *desRow = desDeb + y0*row_stride;
                        for (int x=x0;x<=x1;x++) {
                            if ((x>=0)&&(x<width)){
                                byte *des = desRow + x*n_channels;
                                *des = col.Red;
                                des++;
                                *des = col.Green;
                                des++;
                                *des = col.Blue;
                                des++;
                                *des = col.Alpha;
                            }
                        }
                    }
                    if ((y1>=0)&&(y1<height)){
                        byte *desRow = desDeb + y1*row_stride;
                        for (int x=x0;x<=x1;x++) {
                            if ((x>=0)&&(x<width)){
                                byte *des = desRow + x*n_channels;
                                *des = col.Red;
                                des++;
                                *des = col.Green;
                                des++;
                                *des = col.Blue;
                                des++;
                                *des = col.Alpha;
                            }
                        }
                    }

                    //-- Tracer les lignes verticales
                    var _y0 = y0+1;
                    var _y1 = y1;
                    if ((x0>=0)&&(x0<width)){
                        byte *desCol = desDeb + x0*n_channels;
                        for (int y=_y0;y<_y1;y++){
                            if ((y>=0)&&(y<height)){
                                byte *des = desCol + y*row_stride;
                                *des = col.Red;
                                des++;
                                *des = col.Green;
                                des++;
                                *des = col.Blue;
                                des++;
                                *des = col.Alpha;
                            }
                        }
                    }
                    if ((x1>=0)&&(x1<width)){
                        byte *desCol = desDeb + x1*n_channels;
                        for (int y=_y0;y<_y1;y++){
                            if ((y>=0)&&(y<height)){
                                byte *des = desCol + y*row_stride;
                                *des = col.Red;
                                des++;
                                *des = col.Green;
                                des++;
                                *des = col.Blue;
                                des++;
                                *des = col.Alpha;
                            }
                        }
                    }

                }

            }
        
        }


        public void FillRectangle(Pixbuf sprite, int x0, int y0, int x1, int y1, RColor col)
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
                                    *des = col.Red;
                                    des++;
                                    *des = col.Green;
                                    des++;
                                    *des = col.Blue;
                                    des++;
                                    *des = col.Alpha;
                                }
                            }
                        }
                    
                    }

                }

            }
        }

        public override bool OnDrawn (Cairo.Context cr)
        {
            DrawSelectRect( cr, select_rect);
            return true;
        }

        public override bool OnButtonPressEvent(EventButton evnt)
        {
            var tmx = evnt.X - origin_x;
            var tmy = evnt.Y - origin_y;
            (var px,var py) = MouseToPixel( tmx, tmy);

            if (evnt.Button==1){

               if (PtInEditArea(tmx, tmy)){
                    if (select_rect.mode==0){
                        BackupSprite();
                        select_rect.SetCorner(0,px,py);
                        select_rect.SetCorner(2,px,py);
                        return true;
                    }else if (select_rect.mode==1){

                        if (InSelectRect(select_rect, tmx, tmy)){
                            int id_handle = HitHandle(select_rect, tmx, tmy);
                            if (id_handle!=-1){
                                //-- Start mode grab Handle
                                select_rect.sel_corner = id_handle;
                            }else{
                                //-- Start Move Select Rect
                                select_rect.mouse_start_x = tmx;
                                select_rect.mouse_start_y = tmy;
                                select_rect.BackupPosition();
                            }

                        }else{
                            select_rect.mode = 0;
                            select_rect.SetCorner(0,px,py);
                            select_rect.SetCorner(2,px,py);
                            select_rect.sel_corner = -1;
                            return true;
                        }

                    }

               }                

            }

            return false;
        }

        public override bool OnButtonReleaseEvent(EventButton evnt)
        {
            int x1,y1;
            int x2,y2;
            select_rect.sel_corner = -1;
            if (select_rect.mode==0){
                (x1,y1) = select_rect.GetCorner(0);
                (x2,y2) = select_rect.GetCorner(2);
                if ((x1!=x2) && (y1!=y2)) {
                    select_rect.Normalize();
                    select_rect.mode = 1;
                }else{
                    select_rect.Init();
                }                
                return true;
            }
            return false;
        }

        public override bool OnMotionNotifyEvent(EventMotion evnt)
        {
            int dx,dy;
            var tmx = evnt.X - origin_x;
            var tmy = evnt.Y - origin_y;
            (var px,var py) = MouseToPixel( tmx, tmy);

            if ((evnt.State & Gdk.ModifierType.Button1Mask)!=0){

                if (PtInSprite(px, py) ){
                   System.Console.WriteLine("tmx={0} tmy={1} px={2} py={3}",tmx,tmy,px,py);
    
                    if (select_rect.mode==0){
                        select_rect.SetCorner( 2, px, py);

                    }else if (select_rect.mode==1){
                        if (select_rect.sel_corner!=-1){
                            select_rect.SetCorner(select_rect.sel_corner,px,py);
                        }else{
                            var mdx = tmx - select_rect.mouse_start_x;
                            var mdy = tmy - select_rect.mouse_start_y;
                            (dx,dy) = MouseToPixel( mdx, mdy);
                            if ((dx!=0)||(dy!=0)){
                                var left = select_rect.sav_left + dx;
                                var top  = select_rect.sav_top + dy;
                                var right = select_rect.sav_right + dx;
                                var bottom = select_rect.sav_bottom + dy;
                                if ((left<0)||(right>=nbPixelsWidth)){
                                    left = select_rect.left;
                                    right = select_rect.right;
                                }
                                if ((top<0)||(bottom>=nbPixelsHeight)){
                                    top = select_rect.top;
                                    bottom = select_rect.bottom;
                                }

                                select_rect.SetCorner(0,left,top);
                                select_rect.SetCorner(2,right,bottom);

                            }

                        }
                    }

                    if (select_rect.IsEmpty()==false){
                        RestoreSprite();
                        if ((evnt.State & Gdk.ModifierType.ControlMask)!=0){
                            FillRectangle( sprite, select_rect.left,select_rect.top,select_rect.right,select_rect.bottom, foregroundColor);

                        }else{
                            DrawRectangle( sprite, select_rect.left,select_rect.top,select_rect.right,select_rect.bottom, foregroundColor);

                        }
                        return true;
                    }

                }
            }
            return false;
        }

    }

}