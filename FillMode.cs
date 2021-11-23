using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;
using System.Collections.Generic;

namespace Gtk3SpriteEd
{

    class FillMode : EditMode 
    {
        public FillMode() : base()
        {

        }

        public (byte r,byte g,byte b,byte a, bool res) floodFillGetColor(Pixbuf sprite,int ix,int iy)
        {
            byte r = 0;
            byte g = 0;
            byte b = 0;
            byte a = 0;
            bool fRes = false;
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
                fRes = true;

            }
            return (r,g,b,a,fRes);
        }


        public void FloodFill(Pixbuf sprite, int fill_x, int fill_y, RColor fill_color)
        {
            //-----------------------------------------------------------------------
        
            byte des_red;
            byte des_green;
            byte des_blue;
            byte des_alpha;
            bool fRes;

            (des_red,des_green,des_blue,des_alpha,fRes) = floodFillGetColor( sprite, fill_x, fill_y);


            if (!fRes||(fill_color.Red==des_red)&&(fill_color.Green==des_green)&&(fill_color.Blue==des_blue)&&(fill_color.Alpha==des_alpha)) {
                return;
            }

            var width  = sprite.Width;  
            var height = sprite.Height; 
        
            //-- Créer la pile
            Stack<RPoint> stk = new Stack<RPoint>();

            stk.Push(new RPoint(fill_x,fill_y));
        
            int  x,y;
            bool fStartNord = false;
            bool fStartSud  = false;
            int  xStartLine  = 0;
            int  xEndLine    = 0;
            bool fNord = false;
            bool fSud  = false;
            RPoint  pt;
            int     start_x;
            int     start_y;

            byte pix_red;
            byte pix_green;
            byte pix_blue;
            byte pix_alpha;
             

            while (stk.Count!=0) {

                pt = stk.Pop();
                start_x = pt.x;
                start_y = pt.y;
        
                //-- Vérifier au Nord
                fStartNord = false;       
                if  (start_y>0) {
                    (pix_red, pix_green, pix_blue, pix_alpha, fRes) = floodFillGetColor( sprite, start_x, start_y-1);
                    if (fRes) {
                        if ((pix_red==des_red)&&
                            (pix_green==des_green)&&
                            (pix_blue==des_blue)&&
                            (pix_alpha==des_alpha))
                        {
                            stk.Push(new RPoint(start_x,start_y-1));
                            fStartNord = true;
                        }
                    }

                }
        
                //-- Vérifier au sud
                fStartSud = false;
                if (start_y<(height-1)) {
                    (pix_red, pix_green, pix_blue, pix_alpha, fRes) = floodFillGetColor( sprite, start_x, start_y+1);
                    if (fRes) {
                        if ((pix_red==des_red)&&
                            (pix_green==des_green)&&
                            (pix_blue==des_blue)&&
                            (pix_alpha==des_alpha))
                        {
                            stk.Push(new RPoint(start_x,start_y+1));
                            fStartSud = true;
                        }
                    }
                }

                y = start_y;

                //-- Aller vers l'est
                xEndLine = start_x;
                fNord = fStartNord;
                fSud = fStartSud;
                if (xEndLine<(width-1)){

                    x = xEndLine + 1;
                    while(true){

                        (pix_red, pix_green, pix_blue, pix_alpha, fRes) = floodFillGetColor( sprite, x, y);

                        if ((fRes==false) ||
                            ((pix_red!=des_red)||
                            (pix_green!=des_green)||
                            (pix_blue!=des_blue)||
                            (pix_alpha!=des_alpha))                         
                        ){
                            break;
                        }

                        //-- Vérifier au Nord
                        (pix_red, pix_green, pix_blue, pix_alpha, fRes) = floodFillGetColor( sprite, x, y-1);

                        if ((fRes==true) && (y>0)) {
                            if ((pix_red==des_red)&&
                                (pix_green==des_green)&&
                                (pix_blue==des_blue)&&
                                (pix_alpha==des_alpha))
                            
                            {
                                if (fNord==false){
                                    stk.Push(new RPoint(x,y-1));            
                                    fNord = true;        
                                }
                            }else{
                                fNord = false;
                            }
                        }else{
                            fNord = false;
                        }

                        //-- Vérifier au sud
                        (pix_red, pix_green, pix_blue, pix_alpha, fRes) = floodFillGetColor( sprite, x, y+1);
                        if ((y<(height-1)) && (fRes==true)) {
                            if ((pix_red==des_red)&&
                                (pix_green==des_green)&&
                                (pix_blue==des_blue)&&
                                (pix_alpha==des_alpha)) 
                            {
                                if (fSud==false) {
                                    stk.Push(new RPoint(x,y+1));            
                                    fSud = true;        
                                }
                            }else{
                                fSud = false;
                            }
                        }else{
                            fSud = false;
                        }

                        xEndLine = x;
                        x = x + 1;
                        if (x>=width) {
                            break;
                        }
                    }
        
                }else{
                    xEndLine = width-1;

                }
        
                //-- Aller vers l'ouest
                xStartLine = start_x;
                fNord = fStartNord;
                fSud = fStartSud;
                if (xStartLine>0) {
                    
                    x = xStartLine - 1;

                    while(true){

                        (pix_red, pix_green, pix_blue, pix_alpha, fRes) = floodFillGetColor( sprite, x, y);
                        if ((fRes==false) ||
                            ((pix_red!=des_red)||
                            (pix_green!=des_green)||
                            (pix_blue!=des_blue)||
                            (pix_alpha!=des_alpha))
                        ){
                            break;
                        }

                        //-- Vérifier au Nord
                        (pix_red, pix_green, pix_blue, pix_alpha, fRes) = floodFillGetColor( sprite, x, y-1);
                        if ((fRes==true) && (y>0)) {
                            if ((pix_red==des_red)&&
                                (pix_green==des_green)&&
                                (pix_blue==des_blue)&&
                                (pix_alpha==des_alpha))
                            {
                                if (fNord==false){
                                    stk.Push(new RPoint(x,y-1));            
                                    fNord = true;        
                                }
                            }else{
                                fNord = false;
                            }
                        }else{
                            fNord = false;
                        }

                        //-- Vérifier au sud
                        (pix_red, pix_green, pix_blue, pix_alpha, fRes) = floodFillGetColor( sprite, x, y+1);
                        if ((y<(height-1)) && (fRes==true)) {
                            if ((pix_red==des_red)&&
                                (pix_green==des_green)&&
                                (pix_blue==des_blue)&&
                                (pix_alpha==des_alpha))
                            {
                                if (fSud==false) {
                                    stk.Push(new RPoint(x,y+1));            
                                    fSud = true;        
                                }
                            }else{
                                fSud = false;
                            }
                        }else{
                            fSud = false;
                        }

                        xStartLine = x;
                        x = x - 1;
                        if (x<0) {
                            break;
                        }
                    }

                }else{
                    xStartLine = 0;
                }
                //-- Tracer la line
                for (int x1=xStartLine;x1<=xEndLine;x1++){
                    PutPixel( sprite, x1 , y , fill_color.Red, fill_color.Green, fill_color.Blue, fill_color.Alpha);

                }
        
            }
        
        }

        public override void InitTool()
        {

        }

        public override bool OnDrawn (Cairo.Context cr)
        {
            return true;
        }

        public override bool OnButtonPressEvent(EventButton evnt)
        {
            var tmx = evnt.X - origin_x;
            var tmy = evnt.Y - origin_y;

            (var px,var py) = MouseToPixel( tmx, tmy);

            if (evnt.Button==1){
                if (PtInSprite(px, py)){
                    BackupSprite();
                    EditMode.undo_mode = EditMode.UndoMode.FILL;
                    FloodFill(EditMode.sprite, px, py, EditMode.foregroundColor);
                    return true;
                }
            }
            return false;
        }

        public override bool OnButtonReleaseEvent(EventButton evnt)
        {
            return false;
        }

        public override bool OnMotionNotifyEvent(EventMotion evnt)
        {
            return false;
        }

    }

}