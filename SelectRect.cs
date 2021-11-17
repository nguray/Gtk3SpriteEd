
namespace Gtk3SpriteEd
{

    class SelectRect
    {
        public int     left;
        public int     top;
        public int     right;
        public int     bottom;
        public int mode = 0;
        public int sel_corner = -1;
        public double  mouse_start_x=0.0;
        public double  mouse_start_y=0.0;
        public int     sav_left;
        public int     sav_top;
        public int     sav_right;
        public int     sav_bottom;

        public SelectRect(){
            left   = 0;
            top    = 0;
            right  = 0;
            bottom = 0;
            mode   = 0;
            sel_corner = -1;
            mouse_start_x = 0.0;
            mouse_start_y = 0.0;
            sav_left   = 0;
            sav_top    = 0;
            sav_right  = 0;
            sav_bottom = 0;
        }


        public SelectRect(int l,int t,int r,int b){
            left   = l;
            top    = t;
            right  = r;
            bottom = b;
            mode   = 0;
            sel_corner = -1;
            mouse_start_x = 0.0;
            mouse_start_y = 0.0;
            sav_left   = 0;
            sav_top    = 0;
            sav_right  = 0;
            sav_bottom = 0;
        }

        public void BackupPosition()
        {
            sav_left   = left;
            sav_top    = top;
            sav_right  = right;
            sav_bottom = bottom;

        }

        public void RestorePosition()
        {
            left   = sav_left;
            top    = sav_top;
            right  = sav_right;
            bottom = sav_bottom;

        }

        public (int,int) GetCorner(int n) {
            if (n==0) {
                return (left,top);
            }else if (n==1) {
                return (right,top);
            }else if (n==2) {
                return (right,bottom);
            }else if (n==3) {
                return (left,bottom);
            }else{
                return (0,0);
            }
        }

        public void SetCorner(int n,int x,int y) {
            if (n==0) {
                left = x;
                top = y;
            }else if (n==1) {
                right = x;
                top = y;
            }else if (n==2) {
                right = x;
                bottom = y;
            }else if (n==3) {
                left = x;
                bottom = y;
            }
        }

        public void Normalize() {
            if (left>right) {
                var dum  = left;
                left     = right;
                right    = dum;
            }
            if (top>bottom) {
                var dum  = top;
                top      = bottom;
                bottom   = dum;
            }
        }

        public void Empty(){
            left = 0;
            right = 0;
            top = 0;
            bottom = 0;
        }
        
        public bool IsEmpty() {
            return ((right==left) || (bottom==top));
        }

        public void Init() {
            Empty();
            mode = 0;
            mouse_start_x = 0.0;
            mouse_start_y = 0.0;
        }

        public int Width() {
            return right-left+1;
        }

        public int Height(){
            return bottom-top+1;
        }

        public void Offset(int dx,int dy) {
            left   += dx;
            right  += dx;
            top    += dy;
            bottom += dy;
        }

    }

}