using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;

namespace Gtk3SpriteEd
{

    class SelectMode : EditMode 
    {

        public SelectRect select_rect=null;

        public SelectMode() : base()
        {
            select_rect = new SelectRect();
        }

        public override void InitTool()
        {
            select_rect.Init();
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

                    }else if (select_rect.mode==2){
                        if (InSelectRect(select_rect, tmx, tmy)){
                            //--
                            select_rect.mouse_start_x = tmx;
                            select_rect.mouse_start_y = tmy;
                            select_rect.BackupPosition();
                            return true;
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
                    //System.Console.WriteLine("tmx={0} tmy={1} px={2} py={3}",tmx,tmy,px,py);
    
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
                    }else if (select_rect.mode==2){
                        var mdx = tmx - select_rect.mouse_start_x;
                        var mdy = tmy - select_rect.mouse_start_y;
                        (dx,dy) = MouseToPixel(mdx,mdy);
                        if ((dx!=0)||(dy!=0)){
                            var left = select_rect.sav_left + dx;
                            var top = select_rect.sav_top + dy;
                            var right = select_rect.sav_right + dx;
                            var bottom = select_rect.sav_bottom + dy;
                            var rect = new RRect( left, top, right, bottom);
                            if (rect.left<0){
                                rect.Offset(-rect.left,0);
                            }else if (rect.right>=EditMode.nbPixelsWidth){
                                rect.Offset(EditMode.nbPixelsWidth-rect.right-1,0);
                            }
                            if (rect.top<0){
                                rect.Offset(0,-rect.top);
                            }else if (rect.bottom>=EditMode.nbPixelsHeight){
                                rect.Offset(0,EditMode.nbPixelsHeight-rect.bottom-1);
                            }
                            select_rect.SetCorner(0, rect.left, rect.top);
                            select_rect.SetCorner(2, rect.right, rect.bottom);
                            
                            RestoreSprite();
                            //EditMode.sprite_copy.CopyArea( 0, 0, 
                            //                                select_rect.Width(), select_rect.Height(),
                            //                                EditMode.sprite, select_rect.left, select_rect.top);
                            BlitPixbuf(EditMode.sprite_copy, 0, 0, select_rect.Width(), select_rect.Height(),
                                                         EditMode.sprite, select_rect.left, select_rect.top);

                        }
                    }

                    if (select_rect.IsEmpty()==false){
                        return true;
                    }

                }
            }
            return false;
        }

    }

}