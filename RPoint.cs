using System;

namespace Gtk3SpriteEd
{
    class RPoint{

        public int x;
        public int y;
        
        public RPoint(){
            x = 0;
            y = 0;
        }
        public RPoint(int nx,int ny){
            x = nx;
            y = ny;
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
            return obj is RPoint && this == (RPoint)obj;
            
        }
        
        // override object.GetHashCode
        public override int GetHashCode()
        {
            return (x, y).GetHashCode();
        }

        public static bool operator ==(RPoint p1, RPoint p2)
        {
            return p1.x == p2.x && p1.y == p2.y ;
        }

        public static bool operator !=(RPoint x, RPoint y)
        {
            return !(x == y);
        }

        public override String ToString()
        {
            return String.Format("({0}, {1})", x, y);
        }

    }

}