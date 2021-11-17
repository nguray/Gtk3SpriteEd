using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;

namespace Gtk3SpriteEd
{

    class EllipseMode : EditMode 
    {
        public EllipseMode() : base()
        {

        }

        public override bool OnDrawn (Cairo.Context cr)
        {
            return true;
        }

        public override bool OnButtonPressEvent(EventButton evnt)
        {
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