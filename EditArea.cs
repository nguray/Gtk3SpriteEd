using GLib;
using Gdk;
using Gtk;
using Cairo;
using System;

namespace Gtk3SpriteEd
{
    class EditArea : Gtk.DrawingArea
    {

        public delegate void EditChangedEventHandler(EventArgs args);
        public event EditChangedEventHandler EditChanged;

        public delegate void PickColorEventHandler(byte r, byte g, byte b, byte a);
        public event PickColorEventHandler PickColor;

        public delegate void SpriteTranformEventHandler(Pixbuf newSprite);
        public event SpriteTranformEventHandler SpriteTransForm;

        double mouse_press_x = 0.0;
        double mouse_press_y = 0.0;

        double start_origin_x = 0.0;
        double start_origin_y = 0.0;

        private EditMode        curEditMode;    
        private SelectMode      selectMode;    
        private PencilMode      pencilMode;    
        private RectangleMode   rectangleMode;    
        private EllipseMode     ellipseMode;    
        private FillMode        fillMode;    

        private static Gdk.Atom _atom = Gdk.Atom.Intern("CLIPBOARD", false);
        private Gtk.Clipboard _clipBoard = Gtk.Clipboard.Get(_atom);

        public EditArea() : base()
        {
            //SetSizeRequest(100, 400);
            Events |= Gdk.EventMask.ButtonPressMask | Gdk.EventMask.ButtonReleaseMask |
                      Gdk.EventMask.PointerMotionMask | Gdk.EventMask.PointerMotionHintMask |
                      Gdk.EventMask.ScrollMask;

            selectMode = new SelectMode();
            pencilMode = new PencilMode();
            rectangleMode = new RectangleMode();
            ellipseMode = new EllipseMode();
            fillMode = new FillMode();

            curEditMode = pencilMode;
        
            //EditMode.sprite = new Pixbuf(Colorspace.Rgb, true, 8 ,32, 32);
            //EditMode.sprite.Fill(0xFFFFF0FF); // R G B A

            //surface = (ImageSurface) Gdk.CairoHelper.SurfaceCreateFromPixbuf(sprite, 1, this.Window);
            // var cr = new Cairo.Context (surface);
            // cr.SetSourceRGBA(1.0,0,0,1.0);
            // for(double i=0.0;i<16.0;i++){
            //     cr.Rectangle(i,i,1,1);
            // }
            // cr.Fill();
            EditMode.foregroundColor = new RColor(0, 0, 0, 255);
            EditMode.backgroundColor = new RColor(0, 0, 0, 0);
            
        }

        protected override bool OnDrawn (Cairo.Context cr)
        {

            int h = Allocation.Height;
            int w = Allocation.Width;

            //-- Calculer la taille du pixel affiché
            double o1,o2;
            o1 = ((double) (w-4)) / EditMode.nbPixelsWidth;
            o2 = ((double) (h-4)) / EditMode.nbPixelsHeight;
            if (o1<o2){
                EditMode.offSet = (int) (o1 * EditMode.scale);
            }else{
                EditMode.offSet = (int) (o2 * EditMode.scale);
            }
            
            cr.Translate(EditMode.origin_x,EditMode.origin_y);
            
            cr.SetSourceRGBA( 1.0, 1.0, 1.0, 1.0);
            cr.Paint();

            cr.SetSourceRGBA( 255.0/255.0, 252.0/255.0, 242.0/255.0, 1.0);
            cr.Rectangle(1.0,1.0,EditMode.nbPixelsWidth*EditMode.offSet+1.0,
                        EditMode.nbPixelsHeight*EditMode.offSet+1.0);
            cr.Fill();

            cr.SetSourceRGBA(0.0,0.0,0.0,1.0);
            cr.LineWidth = 0.8;

            int x, y;
            for (int row = 0; row <= EditMode.nbPixelsHeight; row++)
            {
                y = row * EditMode.offSet + 2;
                for (int col = 0; col <= EditMode.nbPixelsWidth; col++)
                {
                    x = col * EditMode.offSet + 2;
                    cr.MoveTo( x - 0.5, y);
                    cr.LineTo( x + 0.5, y);
                }
            }
            cr.Stroke();

            if (EditMode.sprite!=null){
                Gdk.CairoHelper.SetSourcePixbuf(cr, EditMode.sprite, EditMode.nbPixelsWidth*EditMode.offSet+10, 1);
                cr.Paint();

                byte r,g,b,a;
                int n_channels = EditMode.sprite.NChannels;
                int row_stride = EditMode.sprite.Rowstride;
                int dx = EditMode.offSet - 1;
                int px,py;
                
                IntPtr pixs = EditMode.sprite.Pixels;
                unsafe{
                    
                    byte *srcDeb = (byte *) pixs.ToPointer();
                    byte *src;

                    for (int iy=0;iy<EditMode.nbPixelsHeight;iy++){
                        py = iy*EditMode.offSet+2;
                        for (int ix=0;ix<EditMode.nbPixelsWidth;ix++ ){
                            src = srcDeb + iy*row_stride + ix*n_channels;
                            r = *src++;
                            g = *src++;
                            b = *src++;
                            a = *src;
                            if (a!=0){
                                cr.SetSourceRGBA(r/255.0,g/255.0,b/255.0,a/255.0);
                                px = ix*EditMode.offSet + 2;
                                cr.Rectangle( px, py, dx, dx);
                                cr.Fill();
                            }
                        }
                    }
                }
            }
            
            curEditMode.OnDrawn(cr);

            if (EditMode.sprite_copy!=null){
                Gdk.CairoHelper.SetSourcePixbuf(cr, EditMode.sprite_copy, EditMode.nbPixelsWidth*EditMode.offSet+10, 70);
                cr.Paint();
            }

            //Gdk.Pixbuf sprite_bak =  new Gdk.Pixbuf(surface.Data, Gdk.Colorspace.Rgb, true, 8 ,32, 32, surface.Stride);
            //Gdk.CairoHelper.SetSourcePixbuf(cr, sprite_bak, nbPixelsWidth*offSet+10, 64);
            //cr.Paint();
            //sprite_bak.Dispose();

            // Gdk.Rectangle titleArea = TitleArea;

            // Gdk.CairoHelper.SetSourcePixbuf (cr, Icon, 0, 0);
            // cr.Paint ();
            
            // int layout_x = icon.Width + 1;
            // titleArea.Width -= icon.Width - 1;
            
            // int layoutWidth, layoutHeight;
            // Layout.GetPixelSize (out layoutWidth, out layoutHeight);
            
            // int layout_y = (titleArea.Height - layoutHeight) / 2;
            
            // StyleContext.RenderLayout (cr, layout_x, layout_y, Layout);
        
            return base.OnDrawn (cr);
        }

        protected override bool OnButtonPressEvent(EventButton evnt)
        {
            var tmx = evnt.X - EditMode.origin_x;
            var tmy = evnt.Y - EditMode.origin_y;

            if ((evnt.Button==1) && ((evnt.State & Gdk.ModifierType.ShiftMask)!=0)){
                System.Console.WriteLine("Pick Color");
                (var px,var py) = curEditMode.MouseToPixel( tmx, tmy);
                if (curEditMode.PtInEditArea(tmx, tmy)){
                    byte r,g,b,a;
                    curEditMode.GetPixel(EditMode.sprite, px, py, out r,out g, out b, out a);
                    EditMode.foregroundColor.Red   = r;
                    EditMode.foregroundColor.Green = g;
                    EditMode.foregroundColor.Blue  = b;
                    EditMode.foregroundColor.Alpha = a;
                    PickColor?.Invoke(r, g, b, a);
                }
            }else if (evnt.Button==2){
                mouse_press_x = evnt.X;
                mouse_press_y = evnt.Y;
                start_origin_x = EditMode.origin_x;
                start_origin_y = EditMode.origin_y;

            }else{
                if (curEditMode.OnButtonPressEvent(evnt)){
                    EditChanged?.Invoke(EventArgs.Empty);
                    QueueDraw();
                }
            }

            return base.OnButtonPressEvent (evnt);
        }

        protected override bool OnButtonReleaseEvent(EventButton evnt)
        {

            if (curEditMode.OnButtonReleaseEvent(evnt)){
                QueueDraw();
            }

            return base.OnButtonReleaseEvent (evnt);
        }

        protected override bool OnMotionNotifyEvent(EventMotion evnt)
        {
            if ((evnt.State & Gdk.ModifierType.Button2Mask)!=0){
                var dx = evnt.X - mouse_press_x;
                var dy = evnt.Y - mouse_press_y;
                EditMode.origin_x = start_origin_x + dx;
                EditMode.origin_y = start_origin_y + dy;
                QueueDraw();
            }else{
                if (curEditMode.OnMotionNotifyEvent(evnt)){
                    EditChanged?.Invoke(EventArgs.Empty);
                    QueueDraw();
                }
            }

            return base.OnMotionNotifyEvent (evnt);            
        }

        protected override bool OnScrollEvent(EventScroll evnt)
        {
            if (evnt.Direction==Gdk.ScrollDirection.Up){
                if (EditMode.scale<5.0){
                    EditMode.scale += 0.05;
                    QueueDraw();
                }
            }else if (evnt.Direction==Gdk.ScrollDirection.Down){
                if (EditMode.scale>0.5){
                    EditMode.scale -= 0.05;
                    QueueDraw();
                }

            }
            return base.OnScrollEvent (evnt);
        }

        public void SetForegroundColor(RColor color)
        {
            EditMode.foregroundColor.Red   = color.Red;
            EditMode.foregroundColor.Green = color.Green;
            EditMode.foregroundColor.Blue  = color.Blue;
            EditMode.foregroundColor.Alpha = color.Alpha;

        }

        public void SetBackgroundColor(RColor color)
        {
            EditMode.backgroundColor.Red   = color.Red;
            EditMode.backgroundColor.Green = color.Green;
            EditMode.backgroundColor.Blue  = color.Blue;
            EditMode.backgroundColor.Alpha = color.Alpha;

        }

        public void SetColors(RColor foreColor,RColor backColor)
        {

            EditMode.foregroundColor.Red   = foreColor.Red;
            EditMode.foregroundColor.Green = foreColor.Green;
            EditMode.foregroundColor.Blue  = foreColor.Blue;
            EditMode.foregroundColor.Alpha = foreColor.Alpha;

            EditMode.backgroundColor.Red   = backColor.Red;
            EditMode.backgroundColor.Green = backColor.Green;
            EditMode.backgroundColor.Blue  = backColor.Blue;
            EditMode.backgroundColor.Alpha = backColor.Alpha;

        }

        public void SetSelectMode()
        {
            curEditMode = selectMode;
            EditMode.mode = EditMode.EditTool.SELECT;
            selectMode.InitTool();
            QueueDraw();
        }

        public void SetPencilMode()
        {
            curEditMode = pencilMode;
            EditMode.mode = EditMode.EditTool.PENCIL;
            pencilMode.InitTool();
            QueueDraw();
        }

        public void SetRectangleMode()
        {
            curEditMode = rectangleMode;
            EditMode.mode = EditMode.EditTool.RECTANGLE;
            rectangleMode.InitTool();
            QueueDraw();
        }

        public void SetEllipseMode()
        {
            curEditMode = ellipseMode;
            EditMode.mode = EditMode.EditTool.ELLIPSE;
            ellipseMode.InitTool();
            QueueDraw();
        }

        public void SetFillMode()
        {
            curEditMode = fillMode;
            EditMode.mode = EditMode.EditTool.FLOOD_FILL;
            fillMode.InitTool();
            QueueDraw();
       }

        public void SetSprite(Pixbuf newsprite)
        {
            EditMode.sprite = newsprite;
            EditMode.sprite_bak = EditMode.sprite.Copy();
            EditMode.nbPixelsWidth = newsprite.Width;
            EditMode.nbPixelsHeight = newsprite.Height;
            QueueDraw();
        }

        public void DoCopyEdit()
        {
            if (EditMode.mode==EditMode.EditTool.SELECT){
                if (selectMode.select_rect.IsEmpty()==false){
                    if (EditMode.sprite_copy!=null){
                        EditMode.sprite_copy.Dispose();
                    }
                    EditMode.sprite_copy = new Pixbuf(Colorspace.Rgb,true,8,
                                                        selectMode.select_rect.Width(),selectMode.select_rect.Height());
                    EditMode.sprite.CopyArea(selectMode.select_rect.left,selectMode.select_rect.top,
                                        selectMode.select_rect.Width(),selectMode.select_rect.Height(),
                                        EditMode.sprite_copy,0,0);

                    _clipBoard.Image = EditMode.sprite_copy;


                    selectMode.InitTool();
                    QueueDraw();
                }
            }
        }

        public void OnRequestImage(Clipboard  clipboard,Pixbuf image)
        {
            System.Console.WriteLine("Request Image");
            //-- Free Previous copy
            if (EditMode.sprite_copy!=null){
                EditMode.sprite_copy.Dispose();
            }
            //-- Create new from clipboard image
            EditMode.sprite_copy = image.Copy();
            //-- Setup select rectangle
            var w = EditMode.sprite_copy.Width;
            var h = EditMode.sprite_copy.Height;
            selectMode.select_rect.left  = 0;
            selectMode.select_rect.top   = 0;
            selectMode.select_rect.right = w-1;
            selectMode.select_rect.bottom = h-1;
            //-- Copy clipboard image to current sprite
            //EditMode.sprite_copy.CopyArea(0,0,w,h,EditMode.sprite,0,0);
            selectMode.BlitPixbuf(EditMode.sprite_copy, 0, 0, w, h, EditMode.sprite, 0, 0);

            //-- Setup selectMode
            selectMode.select_rect.mode = 2;
            QueueDraw();

        }

        public void DoPasteEdit()
        {
            SetSelectMode();
            selectMode.BackupSprite();

            if (_clipBoard.WaitIsImageAvailable()){
                _clipBoard.RequestImage(OnRequestImage);

            }

        }

        public void DoCutEdit()
        {
            if (EditMode.mode==EditMode.EditTool.SELECT){
                //-- Free Previous copy
                if (EditMode.sprite_copy!=null){
                    EditMode.sprite_copy.Dispose();
                }
                //-- Create new Pixbuf to store select zone 
                EditMode.sprite_copy = new Pixbuf(Colorspace.Rgb,true,8,
                                                    selectMode.select_rect.Width(),selectMode.select_rect.Height());
                EditMode.sprite.CopyArea(selectMode.select_rect.left,selectMode.select_rect.top,
                                    selectMode.select_rect.Width(),selectMode.select_rect.Height(),
                                    EditMode.sprite_copy,0,0);
                //-- Send to Clipboard
                _clipBoard.Image = EditMode.sprite_copy;
                //-- Clear background with backgroundColor
                selectMode.FillRectangle(EditMode.sprite,
                                selectMode.select_rect.left,selectMode.select_rect.top,
                                selectMode.select_rect.right,selectMode.select_rect.bottom,EditMode.backgroundColor);
                selectMode.InitTool();
                QueueDraw();
            }
            
        }

        public void DoUndoEdit()
        {
            selectMode.InitTool();
            pencilMode.InitTool();
            rectangleMode.InitTool();
            ellipseMode.InitTool();
            fillMode.InitTool();

            switch (EditMode.undo_mode){
                case EditMode.UndoMode.PENCIL:
                case EditMode.UndoMode.RECTANGLE:
                case EditMode.UndoMode.ELLIPSE:
                case EditMode.UndoMode.FILL:
                case EditMode.UndoMode.FLIP_HORIZONTALY:
                case EditMode.UndoMode.FLIP_VERTICALY:
                    curEditMode.RestoreSprite();
                    break;
                case EditMode.UndoMode.SWING_LEFT:
                    curEditMode.Swing90Right();
                    break;
                case EditMode.UndoMode.SWING_RIGHT:
                    EditMode.undo_mode = EditMode.UndoMode.SWING_LEFT;
                    curEditMode.Swing90Left();
                    break;
                default:
                    break;

            }

            QueueDraw();
        }

        public void DoFlipHorizontaly()
        {
            selectMode.BackupSprite();
            EditMode.undo_mode = EditMode.UndoMode.FLIP_HORIZONTALY;
            curEditMode.FlipHorizontaly();
            QueueDraw();
        }

        public void DoFlipVerticaly()
        {
            selectMode.BackupSprite();
            EditMode.undo_mode = EditMode.UndoMode.FLIP_VERTICALY;
            curEditMode.FlipVerticaly();
            QueueDraw();
        }

        public void DoSwing90Left()
        {
            curEditMode.Swing90Left();
            SpriteTransForm?.Invoke(EditMode.sprite);
            QueueDraw();
        }

        public void DoSwing90Right()
        {
            curEditMode.Swing90Right();
            SpriteTransForm?.Invoke(EditMode.sprite);
            QueueDraw();
        }

     }


}