using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;

namespace Gtk3SpriteEd
{

    class EllipseMode : EditMode 
    {
        public SelectRect select_rect=null;

        public void DrawHorizontalLine(Pixbuf sprite, int xLeft, int xRight, int y, RColor col)
        {
            //---------------------------------------------

            byte red   = col.Red;
            byte green = col.Green;          
            byte blue  = col.Blue;
            byte alpha = col.Alpha;

            for (int x=xLeft; x<=xRight;x++) {

                PutPixel( sprite, x , y , red, green, blue, alpha);

            }
        
        }

        public void FillEllipse( Pixbuf sprite, int left, int top, int right, int bottom, RColor col)
        {
            //---------------------------------------------
            int a = (right - left) / 2;
            int b = (bottom - top) / 2;
        
            int x = 0;
            int y = b;
        
            int a2 = a * a;
            int b2 = b * b;
            int a2b2 = a2 + b2;
            int a2sqr = a2 + a2;
            int b2sqr = b2 + b2;
            int a4sqr = a2sqr + a2sqr;
            int b4sqr = b2sqr + b2sqr;
            int a8sqr = a4sqr + a4sqr;
            int b8sqr = b4sqr + b4sqr;
            int a4sqr_b4sqr = a4sqr + b4sqr;
        
            int _fn = a8sqr + a4sqr;
            int _fnn = a8sqr;
            int _fnnw = a8sqr;
            int _fnw = a8sqr + a4sqr - b8sqr * a + b8sqr;
            int _fnwn = a8sqr;
            int _fnwnw = a8sqr + b8sqr;
            int _fnww = b8sqr;
            int _fwnw = b8sqr;
            int _fww = b8sqr;
            int d1 = b2 - b4sqr * a + a4sqr;
        
            while ((_fnw < a2b2) || (d1 < 0) || (((_fnw - _fn) > b2) && (y > 0))) {
        
                DrawHorizontalLine( sprite, left + x, right - x, top + y, col);
                DrawHorizontalLine( sprite, left + x, right - x, bottom - y, col);
        
                y -= 1;
                if ((d1 < 0) || ((_fnw - _fn) > b2)) {
                    d1 = d1 + _fn;
                    _fn = _fn + _fnn;
                    _fnw = _fnw + _fnwn;
                }else{
                    x += 1;
                    d1 = d1 + _fnw;
                    _fn = _fn + _fnnw;
                    _fnw = _fnw + _fnwnw;
                }

            }
        
            int _fw = _fnw - _fn + b4sqr;
            int d2 = d1 + (_fw + _fw - _fn - _fn + a4sqr_b4sqr + a8sqr) / 4;
            _fnw = _fnw + (b4sqr - a4sqr);
        
            int old_y = y + 1;
        
            while (x <= a) {
                if (y != old_y) {
                    DrawHorizontalLine( sprite, left + x, right - x, top + y, col);
                    DrawHorizontalLine( sprite, left + x, right - x, bottom - y, col);
                }
                old_y = y;

                x += 1;
                if (d2<0) {
                    y -= 1;
                    d2 = d2 + _fnw;
                    _fw = _fw + _fwnw;
                    _fnw = _fnw + _fnwnw;
                }else{
                    d2 = d2 + _fw;
                    _fw = _fw + _fww;
                    _fnw = _fnw + _fnww;
                }
        
            }
        
        }    

        public void BorderEllipse( Pixbuf sprite, int left, int top, int right, int bottom, RColor col) 
        {
            //---------------------------------------------
            int a = (right - left) / 2;
            int b = (bottom - top) / 2;

            int x = 0;
            int y = b;

            int a2 = a * a;
            int b2 = b * b;
            int  a2b2 = a2 + b2;
            int  a2sqr = a2 + a2;
            int  b2sqr = b2 + b2;
            int  a4sqr = a2sqr + a2sqr;
            int  b4sqr = b2sqr + b2sqr;
            int  a8sqr = a4sqr + a4sqr;
            int  b8sqr = b4sqr + b4sqr;
            int  a4sqr_b4sqr = a4sqr + b4sqr;
        
            int  _fn = a8sqr + a4sqr;
            int  _fnn = a8sqr;
            int  _fnnw = a8sqr;
            int  _fnw = a8sqr + a4sqr - b8sqr * a + b8sqr;
            int  _fnwn = a8sqr;
            int  _fnwnw = a8sqr + b8sqr;
            int  _fnww = b8sqr;
            int  _fwnw = b8sqr;
            int  _fww = b8sqr;
            int  d1 = b2 - b4sqr * a + a4sqr;

            byte red = col.Red;
            byte green = col.Green;
            byte blue = col.Blue;
            byte alpha = col.Alpha;

            while ((_fnw < a2b2) || (d1 < 0) || (((_fnw - _fn) > b2) && (y > 0))) {

                PutPixel( sprite, (left + x), (top + y), red, green, blue, alpha);
                PutPixel( sprite, (right - x), (top + y), red, green, blue, alpha);
                PutPixel( sprite, (left + x), (bottom - y), red, green, blue, alpha);
                PutPixel( sprite, (right - x), (bottom - y), red, green, blue, alpha);


                y -= 1;
                if ((d1 < 0) || ((_fnw - _fn) > b2)) {
                    d1 += _fn;
                    _fn += _fnn;
                    _fnw += _fnwn;
                } else {
                    x += 1;
                    d1 += _fnw;
                    _fn += _fnnw;
                    _fnw += _fnwnw;
                }
            }

            var _fw = _fnw - _fn + b4sqr;
            var d2 = d1 + (_fw + _fw - _fn - _fn + a4sqr_b4sqr + a8sqr) / 4;
            _fnw = _fnw + (b4sqr - a4sqr);
        
            while (x <= a) {

                PutPixel( sprite, (left + x), (top + y), red, green, blue, alpha);
                PutPixel( sprite, (right - x), (top + y), red, green, blue, alpha);
                PutPixel( sprite, (left + x), (bottom - y), red, green, blue, alpha);
                PutPixel( sprite, (right - x), (bottom - y), red, green, blue, alpha);

                x += 1;
                if (d2 < 0) {
                    y -= 1;
                    d2 += _fnw;
                    _fw += _fwnw;
                    _fnw += _fnwnw;
                } else {
                    d2 += _fw;
                    _fw += _fww;
                    _fnw += _fnww;
                }
            }

        }


        public EllipseMode() : base()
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
                        EditMode.undo_mode = EditMode.UndoMode.ELLIPSE;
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
                    }

                    if (select_rect.IsEmpty()==false){
                        RestoreSprite();
                        if ((evnt.State & Gdk.ModifierType.ControlMask)!=0){
                            FillEllipse( sprite, select_rect.left,select_rect.top,select_rect.right,select_rect.bottom, foregroundColor);
                        
                        }else{
                            BorderEllipse( sprite, select_rect.left,select_rect.top,select_rect.right,select_rect.bottom, foregroundColor);

                        }
                        return true;
                    }

                }
            }
            return false;
        }

    }

}