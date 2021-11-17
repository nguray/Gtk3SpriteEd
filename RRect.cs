
namespace Gtk3SpriteEd
{

    class RRect {
        
        public int left = 0;
        public int top = 0;
        public int right = 0;
        public int bottom = 0;

        public RRect(){
            left = 0;
            top  = 0;
            right  = 0;
            bottom = 0;
        }

        public RRect(int l, int t, int r, int b){
            left = l;
            top  = t;
            right  = r;
            bottom = b;
        }

        public int Width(){
            return right - left;
        }

        public int Height(){
            return bottom - top;
        }

        public bool IsEmpty(){
            return ((right==left) && (bottom==top));
        }

        public void Empty(){
            left  = 0;
            right = 0;
            top   = 0;
            bottom= 0;
        }

        public bool PtInRect(int x, int y){
            return ((x>=left)&&(x<=right)&&(y>=top)&&(y<=bottom));
        }

        public void Normalize(){
            if (left>right){
                (right,left) = (left,right);
            }
            if (top>bottom){
                (bottom,top) = (top,bottom);
            }
        }

        public void Offset(int dx,int dy){
            left  += dx;
            right += dx;
            top   += dy;
            bottom+= dy;
        }

    }

}