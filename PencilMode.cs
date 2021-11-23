using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;

namespace Gtk3SpriteEd
{
    class PencilMode : EditMode 
    {

        private int lastPixelX = 0;
        private int lastPixelY = 0;


        public PencilMode() : base()
        {

        }

        public override void InitTool()
        {
            lastPixelX = -1;
            lastPixelY = -1;
        }

        public override bool OnDrawn (Cairo.Context cr)
        {

            return true;
        }

        public override bool OnButtonPressEvent(EventButton evnt)
        {
            //int px=0, py=0;
            var tmx = evnt.X - origin_x;
            var tmy = evnt.Y - origin_y;

            (var px,var py) = MouseToPixel( tmx, tmy);

            if (evnt.Button==1){
                if (PtInSprite(px, py)){
                    old_px = px;
                    old_py = py;
                    BackupSprite();
                    EditMode.undo_mode = EditMode.UndoMode.PENCIL;
                    //System.Console.WriteLine("x={0} y={1}", px, py);
                    if ((evnt.State & Gdk.ModifierType.ControlMask)!=0){
                        Line( sprite, lastPixelX, lastPixelY, px, py, foregroundColor);

                    }else{
                        PutPixel(sprite, px, py, foregroundColor.Red, foregroundColor.Green,
                                    foregroundColor.Blue, foregroundColor.Alpha);

                    }
                    return true;
                }

            }else if (evnt.Button==3){
                if (PtInSprite(px, py)){
                    old_px = px;
                    old_py = py;
                    //System.Console.WriteLine("x={0} y={1}", px, py);
                    PutPixel(sprite, px, py, backgroundColor.Red, backgroundColor.Green, 
                                backgroundColor.Blue, backgroundColor.Alpha);

                }
                return true;
            }

            return false;
        }

        public override bool OnButtonReleaseEvent(EventButton evnt)
        {
            var tmx = evnt.X - origin_x;
            var tmy = evnt.Y - origin_y;
            (var px,var py) = MouseToPixel( tmx, tmy);
            if (PtInEditArea(tmx, tmy)){
                lastPixelX = px;
                lastPixelY = py;
            }

            return false;
        }

        public override bool OnMotionNotifyEvent(EventMotion evnt)
        {
            var tmx = evnt.X - origin_x;
            var tmy = evnt.Y - origin_y;
            (var px,var py) = MouseToPixel( tmx, tmy);
            if ((evnt.State & Gdk.ModifierType.Button1Mask)!=0) {
                if (PtInSprite(px, py)){
                    if ((px!=old_px)||(py!=old_py)){
                        old_px = px;
                        old_py = py;
                        if ((evnt.State & Gdk.ModifierType.ControlMask)!=0){
                            RestoreSprite();
                            Line( sprite, lastPixelX, lastPixelY, px, py, foregroundColor);

                        }else{
                            //System.Console.WriteLine("x={0} y={1}", px, py);
                            PutPixel(sprite, px, py, foregroundColor.Red, foregroundColor.Green,
                                    foregroundColor.Blue,foregroundColor.Alpha);
                        }
                        return true;           
                    }
                }
            }else if ((evnt.State & Gdk.ModifierType.Button3Mask)!=0) {
                if (PtInSprite(px, py)){
                    if ((px!=old_px)||(py!=old_py)){
                        old_px = px;
                        old_py = py;
                        //System.Console.WriteLine("x={0} y={1}", px, py);
                        PutPixel(sprite, px, py,backgroundColor.Red, backgroundColor.Green,
                                    backgroundColor.Blue, backgroundColor.Alpha);
                        return true;            
                    }
                }
            }

            return false;            
        }

    }

}