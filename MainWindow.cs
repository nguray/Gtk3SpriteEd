using System;
using Gtk;
using UI = Gtk.Builder.ObjectAttribute;
using System.Collections.Generic;

namespace Gtk3SpriteEd
{
    class MainWindow : Window
    {

        [UI] private MenuItem undoItem = null;
        [UI] private MenuItem copyItem = null;
        [UI] private MenuItem cutItem = null;
        [UI] private MenuItem pasteItem = null;
        [UI] private ToolButton CurrentTool = null;
        [UI] private ToolButton SelectTool = null;
        [UI] private ToolButton PencilTool = null;
        [UI] private ToolButton RectangleTool = null;
        [UI] private ToolButton EllipseTool = null;
        [UI] private ToolButton FloodFillTool = null;
        [UI] private Box vbox = null;
        
        private EditArea editarea1 = null;
        private SpritesBar spritesbar1 = null;
        private ColorsBar colorsbar1 = null;

        public MainWindow() : this(new Builder("MainWindow.glade")) { }

        private MainWindow(Builder builder) : base(builder.GetRawOwnedObject("MainWindow"))
        {

            //Gtk.IconTheme.Default.AddResourcePath("res");
            Gtk.IconTheme.Default.AppendSearchPath("res");

            builder.Autoconnect(this);

            SetDefaultSize(760, 760);

		    editarea1 = new EditArea ();            
            //editarea1.OnEventTest += EditArea_OnEventTest;

            spritesbar1 = new SpritesBar();
            colorsbar1 = new ColorsBar();

            editarea1.SetSprite(spritesbar1.CurrentSprite());
            spritesbar1.SpriteChanged += editarea1.SetSprite;

            editarea1.EditChanged += spritesbar1.RefreshDisplay;

            var hbox = new Gtk.Box(Orientation.Horizontal,2);
            hbox.PackStart(editarea1,true,true,4);
            hbox.PackEnd(spritesbar1,false,true,4);

            vbox.PackStart(hbox,true,true,2);
            vbox.PackStart(colorsbar1,false,true,4);

            vbox.ShowAll();

            DeleteEvent += Window_DeleteEvent;

            undoItem.Activated += onMenuUndoItem;
            pasteItem.Activated += onDoNothing;
            copyItem.Activated += onDoNothing;
            cutItem.Activated += onDoNothing;

            // Tool Bar
            SelectTool.Clicked += onSelectMode;
            PencilTool.Clicked += onPencilMode;
            RectangleTool.Clicked += onRectangleMode;
            EllipseTool.Clicked += onEllipseMode;
            FloodFillTool.Clicked += onFillMode;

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
            colorsbar1.ColorsChanged += editarea1.SetColors;

        }

        private void OnDragDataReceived(object sender, DragDataReceivedArgs e)
        {
            byte[] data = e.SelectionData.Data;
            Int64 value = BitConverter.ToInt64(data, 0);
            if (value != 0)
            {
                //GCHandle handle = (GCHandle)new IntPtr(value);
                //DragDropData = (ISerializable)handle.Target;
            }
        }

        private void EditArea_OnEventTest(object sender, EventArgs a)
        {
            Console.WriteLine(">>EditArea OnEventTest");
        }

        private void Window_DeleteEvent(object sender, DeleteEventArgs a)
        {
            Application.Quit();
        }

    	static void OnActivate (object obj, EventArgs args)
        {

        }

    	static void OnQuit (object obj, EventArgs args)
		{
			//Gtk.Action action = (Gtk.Action)obj;
			//Console.WriteLine ("Action {0} (type={1}) activated",
			//		   action.Name, action.GetType ().FullName);
            Application.Quit();
		}

        static void onMenuUndoItem(object obj, EventArgs args)
        {
            Console.WriteLine(">>Edit Menu Undo");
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

    }
}
