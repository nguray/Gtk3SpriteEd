using System;

namespace Gtk3SpriteEd
{

    class RColor
    {
        public byte Red { get; set;}
        public byte Green { get; set;}
        public byte Blue { get; set;}
        public byte Alpha{ get; set;}

        public RColor(){
            Red = 0;
            Green = 0;
            Blue = 0;
            Alpha = 0;
        }

        public RColor(byte r, byte g, byte b, byte a){
            Red = r;
            Green = g;
            Blue = b;
            Alpha = a;
        }

        public override bool Equals(object obj)
        {
            //
            // See the full list of guidelines at
            //   http://go.microsoft.com/fwlink/?LinkID=85237
            // and also the guidance for operator== at
            //   http://go.microsoft.com/fwlink/?LinkId=85238
            //
            
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            return obj is RColor && this == (RColor)obj;
            
        }
        
        // override object.GetHashCode
        public override int GetHashCode()
        {
            return (Red, Green, Blue, Alpha).GetHashCode();
        }

        public static bool operator ==(RColor x, RColor y)
        {
            return x.Red == y.Red && x.Green == y.Green && x.Blue == y.Blue && x.Alpha == y.Alpha;
        }

        public static bool operator !=(RColor x, RColor y)
        {
            return !(x == y);
        }

        public override String ToString()
        {
            return String.Format("({0}, {1}, {2}, {3})", Red, Green, Blue, Alpha);
        }


    }
}