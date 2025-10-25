using System;
using Gtk;
using UI = Gtk.Builder.ObjectAttribute;
using System.Collections.Generic;

namespace Gtk3SpriteEd
{
    class MainWindow : Window
    {

        [UI] private MenuItem newItem = null;
        [UI] private MenuItem openItem = null;
        [UI] private MenuItem saveItem = null;
        [UI] private MenuItem saveAsItem = null;
        [UI] private MenuItem quitItem = null;
        [UI] private MenuItem aboutItem = null;

        [UI] private MenuItem undoItem = null;
        [UI] private MenuItem copyItem = null;
        [UI] private MenuItem cutItem = null;
        [UI] private MenuItem pasteItem = null;
        
        [UI] private MenuItem FlipHorizontaly = null;
        [UI] private MenuItem FlipVerticaly = null;
        [UI] private MenuItem SwingLeft = null;
        [UI] private MenuItem SwingRight = null;

        [UI] private ToolButton CurrentTool = null;
        [UI] private ToolButton SelectTool = null;
        [UI] private ToolButton PencilTool = null;
        [UI] private ToolButton RectangleTool = null;
        [UI] private ToolButton EllipseTool = null;
        [UI] private ToolButton FloodFillTool = null;
        [UI] private ToolButton PlayTool = null;

        [UI] private Box vbox = null;
        
        private EditArea editarea1 = null;
        private SpritesBar spritesbar1 = null;
        private ColorsBar colorsbar1 = null;

        public MainWindow() : this(new Builder("MainWindow.glade")) { }

        private MainWindow(Builder builder) : base(builder.GetRawOwnedObject("MainWindow"))
        {

            //Gtk.IconTheme.Default.AddResourcePath("res");
            //Gdk.Pixbuf image1 = Gdk.Pixbuf.LoadFromResource("Gtk3SpriteEd.res.FlipHorizontaly.png");
            //Gtk.IconTheme.Default.AddResourcePath("res");

            Gtk.IconTheme.Default.AppendSearchPath("res");

            builder.Autoconnect(this);

            SetDefaultSize(760, 800);

		    editarea1 = new EditArea ();            
            spritesbar1 = new SpritesBar();
            colorsbar1 = new ColorsBar();
            colorsbar1.LoadPalette();

            RColor col = colorsbar1.GetForegroundColor();
            editarea1.SetForegroundColor(col);
            col = colorsbar1.GetBackgroundColor();
            editarea1.SetBackgroundColor(col);

            editarea1.SetSprite(spritesbar1.CurrentSprite());
            spritesbar1.SpriteChanged += editarea1.SetSprite;

            editarea1.EditChanged += spritesbar1.RefreshDisplay;
            editarea1.PickColor += OnPickColor;
            editarea1.SpriteTransForm += spritesbar1.OnSpriteTransform;

            var hbox = new Gtk.Box(Orientation.Horizontal,2);
            hbox.PackStart(editarea1,true,true,4);
            hbox.PackEnd(spritesbar1,false,true,4);

            vbox.PackStart(hbox,true,true,2);
            vbox.PackStart(colorsbar1,false,true,4);

            vbox.ShowAll();

            DeleteEvent += Window_DeleteEvent;

            AccelGroup agr = new AccelGroup();
            AddAccelGroup(agr);

            newItem.Activated += onMenuNewItem;
            newItem.AddAccelerator("activate", agr, new AccelKey(
            Gdk.Key.n, Gdk.ModifierType.ControlMask, AccelFlags.Visible));

            openItem.Activated += onMenuOpenItem;
            openItem.AddAccelerator("activate", agr, new AccelKey(
            Gdk.Key.o, Gdk.ModifierType.ControlMask, AccelFlags.Visible));

            saveItem.Activated += onMenuSaveItem;
            saveItem.AddAccelerator("activate", agr, new AccelKey(
            Gdk.Key.s, Gdk.ModifierType.ControlMask, AccelFlags.Visible));

            saveAsItem.Activated += onMenuSaveAsItem;
            saveAsItem.AddAccelerator("activate", agr, new AccelKey(
            Gdk.Key.s, Gdk.ModifierType.ControlMask|Gdk.ModifierType.ShiftMask, AccelFlags.Visible));

            quitItem.Activated += onMenuQuitItem;

            undoItem.Activated += onMenuUndoItem;
            undoItem.AddAccelerator("activate", agr, new AccelKey(
            Gdk.Key.z, Gdk.ModifierType.ControlMask, AccelFlags.Visible));

            pasteItem.Activated += onMenuPasteItem;
            pasteItem.AddAccelerator("activate", agr, new AccelKey(
            Gdk.Key.v, Gdk.ModifierType.ControlMask, AccelFlags.Visible));

            copyItem.Activated += onMenuCopyItem;
            copyItem.AddAccelerator("activate", agr, new AccelKey(
            Gdk.Key.c, Gdk.ModifierType.ControlMask, AccelFlags.Visible));

            cutItem.Activated += onMenuCutItem;
            cutItem.AddAccelerator("activate", agr, new AccelKey(
            Gdk.Key.x, Gdk.ModifierType.ControlMask, AccelFlags.Visible));

            FlipHorizontaly.Activated += onMenuFlipHorizontaly;
            FlipVerticaly.Activated += onMenuFlipVerticaly;
            SwingLeft.Activated += onMenuSwing90Left;
            SwingRight.Activated += onMenuSwing90Right;

            aboutItem.Activated += onMenuAboutItem;

            // Tool Bar
            SelectTool.Clicked += onSelectMode;
            PencilTool.Clicked += onPencilMode;
            RectangleTool.Clicked += onRectangleMode;
            EllipseTool.Clicked += onEllipseMode;
            FloodFillTool.Clicked += onFillMode;
            PlayTool.Clicked += onPlayToolClicked;


		    // Enable Drop on MainWindow
            TargetEntry[] VtvD = new TargetEntry[]{
                    new TargetEntry("text/uri-list", 0, 0),
                    new TargetEntry("text/plain", 0, 1),
                    new TargetEntry("STRING", 0, 1)
            };
			
			Gtk.Drag.DestSet(this, 
                             DestDefaults.All, VtvD, 
                             Gdk.DragAction.Copy | 
                             Gdk.DragAction.Move |
                             Gdk.DragAction.Link |
                             Gdk.DragAction.Ask);
            this.DragDataReceived += OnDragDataReceived;

            //--
            colorsbar1.ForeColorChanged += editarea1.SetForegroundColor;
            colorsbar1.BackColorChanged += editarea1.SetBackgroundColor;
            colorsbar1.ColorsChanged    += editarea1.SetColors;
            colorsbar1.RequestChooseColor += OnChooseColorDialog;

        }

        private void OnDragDataReceived(object sender, DragDataReceivedArgs e)
        {
            bool has_url = false;
            var targets = e.Context.ListTargets();
            foreach (Gdk.Atom target in targets) {
                if (target.Name == "text/uri-list") {
                    has_url = true;
                    break;
                }
            }

            if (has_url){
                var uri_list = e.SelectionData.Uris;
                if (uri_list.Length>0){
                    var path = new Uri(uri_list[0]).LocalPath;
                    if (path.EndsWith(".png")||path.EndsWith(".PNG")){
                        spritesbar1.LoadCurrentSprite(path);
                    }
                }
            }
    
        }

        void OnPickColor(byte r, byte g, byte b, byte a)
        {
            //---------------------------------------------------------
            colorsbar1.SetForegroundColor( r, g, b, a);
        }

        void OnChooseColorDialog(int idColor)
        {
            //---------------------------------------------------------
            using (ColorChooserDialog colorChooser  =new ColorChooserDialog("Choose Color",this))
            {
                RColor rcol = colorsbar1.GetColor(idColor);
                Gdk.RGBA rgba;
                rgba.Red = rcol.Red/255.0;
                rgba.Green = rcol.Green/255.0;
                rgba.Blue = rcol.Blue/255.0;
                rgba.Alpha = rcol.Alpha/255.0;
                colorChooser.Rgba = rgba;
                colorChooser.UseAlpha = true;
                //colorChooser.ShowEditor = true;

                if (colorChooser.Run()==(int) ResponseType.Ok){
                    rgba = colorChooser.Rgba;
                    rcol.Red = (byte) (rgba.Red*255.0);
                    rcol.Green = (byte) (rgba.Green*255.0);
                    rcol.Blue = (byte) (rgba.Blue*255.0);
                    rcol.Alpha = (byte) (rgba.Alpha*255.0);
                }
                colorChooser.Hide();
            }

		    // using (ColorSelectionDialog colorSelectionDialog = new ColorSelectionDialog ("Choose color")) {

			// 	colorSelectionDialog.TransientFor = this;
            //     RColor rcol = colorsbar1.GetColor(idColor);
            //     Gdk.RGBA rgba;
            //     rgba.Red = rcol.Red/255.0;
            //     rgba.Green = rcol.Green/255.0;
            //     rgba.Blue = rcol.Blue/255.0;
            //     rgba.Alpha = rcol.Alpha/255.0;
            //     var colSelection = colorSelectionDialog.ColorSelection;
            //     colSelection.HasOpacityControl = true;
            //     colSelection.SetPreviousRgba(rgba);
            //     colSelection.CurrentRgba = rgba;
			// 	colSelection.HasPalette = true;

			// 	if (colorSelectionDialog.Run () == (int) ResponseType.Ok) {
            //         rcol.Red = (byte) (colSelection.CurrentRgba.Red*255.0);
            //         rcol.Green = (byte) (colSelection.CurrentRgba.Green*255.0);
            //         rcol.Blue = (byte) (colSelection.CurrentRgba.Blue*255.0);
            //         rcol.Alpha = (byte) (colSelection.CurrentRgba.Alpha*255.0);
			// 	}

			// 	colorSelectionDialog.Hide ();
			
            // }

        }

        private void Window_DeleteEvent(object sender, DeleteEventArgs a)
        {
            colorsbar1.SavePalette();
            Application.Quit();
        }
        
    	static void OnActivate (object obj, EventArgs args)
        {

        }

        void onPlayToolClicked(object obj, EventArgs args)
        {
            if (PlayTool.IconName == "PlayToolIcon"){
                PlayTool.IconName = "PauseToolIcon";
                spritesbar1.PlaySequence();

            }else{
                PlayTool.IconName = "PlayToolIcon";
                spritesbar1.PlaySequence();

            }

        }

        void onSelectMode(object obj, EventArgs args)
        {
            Console.WriteLine(">>Select Mode");
            CurrentTool.IconName = "SelectBoxIcon";
            editarea1.SetSelectMode();
        }

        void onPencilMode(object obj, EventArgs args)
        {
            Console.WriteLine(">>Pencil Mode");
            CurrentTool.IconName = "PencilIcon";
            editarea1.SetPencilMode();
        }

        void onRectangleMode(object obj, EventArgs args)
        {
            Console.WriteLine(">>Rectangle Mode");
            CurrentTool.IconName = "RectangleIcon";
            editarea1.SetRectangleMode();
        }

        void onEllipseMode(object obj, EventArgs args)
        {
            Console.WriteLine(">>Ellipse Mode");
            CurrentTool.IconName = "EllipseIcon";
            editarea1.SetEllipseMode();
        }

        void onFillMode(object obj, EventArgs args)
        {
            Console.WriteLine(">>FloodFill Mode");
            CurrentTool.IconName = "FloodFillIcon";
            editarea1.SetFillMode();
        }

        void onDoNothing(object obj, EventArgs args)
        {
            Console.WriteLine(">>Do Nothing");
        }

        //-------------------------------------------------
        //-- File Menu
        //-------------------------------------------------
        void onMenuNewItem(object obj, EventArgs args)
        {
            //---------------------------------------------
            //Console.WriteLine(">>File Menu New");
            var dlg = new Gtk.Dialog("New Sprite",this,DialogFlags.Modal|DialogFlags.DestroyWithParent);
            dlg.AddButton("Cancel",Gtk.ResponseType.Cancel);
            dlg.AddButton("Create",Gtk.ResponseType.Ok);

            var hbox1 = new Gtk.Box(Orientation.Horizontal,2);
            var width_entry = new Gtk.Entry();
            width_entry.Text = "32";
            width_entry.WidthChars = 6;
            width_entry.Alignment = 0.5F;
            var width_label = new Gtk.Label("Width : ");
            hbox1.PackStart(width_label,true,true,4);
            hbox1.PackStart(width_entry,false,true,4);

            var hbox2 = new Gtk.Box(Orientation.Horizontal,2);
            var height_entry = new Gtk.Entry();
            height_entry.Text = "32";
            height_entry.WidthChars = 6;
            height_entry.Alignment = 0.5F;
            var height_label = new Gtk.Label("Height : ");
            hbox2.PackStart(height_label,true,true,4);
            hbox2.PackStart(height_entry,false,true,4);

            var vbox = dlg.ContentArea;
            vbox.PackStart(hbox1,true,true,2);
            vbox.PackStart(hbox2,true,true,2);
            vbox.ShowAll();

            if (dlg.Run()==(int)Gtk.ResponseType.Ok){
                int w = int.Parse(width_entry.Text);
                int h = int.Parse(height_entry.Text);
                spritesbar1.NewCurrentSprite(w,h);
                dlg.Destroy();
            }else{
                dlg.Destroy();
            }

        }

        void onMenuOpenItem(object obj, EventArgs args)
        {
            //---------------------------------------------
            var chooser = new Gtk.FileChooserDialog("Open PNG File",this,Gtk.FileChooserAction.Open);
            chooser.DefaultResponse = Gtk.ResponseType.Ok;
            chooser.AddButton("Cancel",Gtk.ResponseType.Cancel);
            chooser.AddButton("Open",Gtk.ResponseType.Ok);
            var filter = new Gtk.FileFilter();
            filter.Name = "PNG Files";
            filter.AddPattern("*.png");
            chooser.AddFilter(filter);
            if (chooser.Run()==(int) Gtk.ResponseType.Ok){
                var fileName = chooser.Filename;
                spritesbar1.LoadCurrentSprite(fileName);
                chooser.Destroy();
            }else{
                chooser.Destroy();
            }

        }

        void onMenuSaveItem(object obj, EventArgs args)
        {
            //---------------------------------------------
            if (spritesbar1.GetCurrentFileName()!=null){
                spritesbar1.SaveCurrentSprite();
            }else{
                onMenuSaveAsItem( obj, args);
            }
        }

        void onMenuSaveAsItem(object obj, EventArgs args)
        {
            //---------------------------------------------
            var chooser = new Gtk.FileChooserDialog("Save PNG File",this,Gtk.FileChooserAction.Save);
            chooser.DefaultResponse = Gtk.ResponseType.Ok;
            chooser.AddButton("Cancel",Gtk.ResponseType.Cancel);
            chooser.AddButton("Save",Gtk.ResponseType.Ok);
            var filter = new Gtk.FileFilter();
            filter.Name = "PNG Files";
            filter.AddPattern("*.png");
            chooser.AddFilter(filter);
            if (chooser.Run()==(int) Gtk.ResponseType.Ok){
                var fileName = chooser.Filename;
                spritesbar1.SaveCurrentSprite(fileName);
                chooser.Destroy();
            }else{
                chooser.Destroy();
            }

        }

    	void onMenuQuitItem (object obj, EventArgs args)
		{
			//Gtk.Action action = (Gtk.Action)obj;
			//Console.WriteLine ("Action {0} (type={1}) activated",
			//		   action.Name, action.GetType ().FullName);
            //---------------------------------------------
            //Console.WriteLine(">>File Menu Quit");
            colorsbar1.SavePalette();
            Application.Quit();
		}

        //-------------------------------------------------
        //-- About Menu
        //-------------------------------------------------
     	void onMenuAboutItem (object obj, EventArgs args)
		{
            var aboutDlg = new Gtk.AboutDialog();
            aboutDlg.ProgramName = "SpriteEditor";
            aboutDlg.TransientFor = this;
            aboutDlg.Version = "0.9";
            aboutDlg.Copyright = "c) Raymond NGUYEN THANH";
            aboutDlg.Comments = "Small Sprite Editor";
            aboutDlg.LogoIconName = "FloodFillIcon";
            aboutDlg.Run();
            aboutDlg.Destroy();
		}

        //-------------------------------------------------
        //-- Edit Menu
        //-------------------------------------------------
        void onMenuUndoItem(object obj, EventArgs args)
        {
            Console.WriteLine(">>Edit Menu Undo");
            editarea1.DoUndoEdit();
        }

        void onMenuCopyItem(object obj, EventArgs args)
        {
            Console.WriteLine(">>Edit Menu Copy");
            editarea1.DoCopyEdit();
        }
 
        void onMenuPasteItem(object obj, EventArgs args)
        {
            Console.WriteLine(">>Edit Menu Paste");
            CurrentTool.IconName = "SelectBoxIcon";
            editarea1.DoPasteEdit();
        }

        void onMenuCutItem(object obj, EventArgs args)
        {
            Console.WriteLine(">>Edit Menu Cut");
            editarea1.DoCutEdit();
        }

        void onMenuFlipHorizontaly(object obj, EventArgs args)
        {
            Console.WriteLine(">>Edit Menu FlipHorizontaly");
            editarea1.DoFlipHorizontaly();
        }

        void onMenuFlipVerticaly(object obj, EventArgs args)
        {
            Console.WriteLine(">>Edit Menu FlipVerticaly");
            editarea1.DoFlipVerticaly();
        }

        void onMenuSwing90Left(object obj, EventArgs args)
        {
            Console.WriteLine(">>Edit Menu Swing90Left");
            editarea1.DoSwing90Left();
        }

        void onMenuSwing90Right(object obj, EventArgs args)
        {
            Console.WriteLine(">>Edit Menu Swing90Right");
            editarea1.DoSwing90Right();
        }

    }
}
