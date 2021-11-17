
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

    }
}