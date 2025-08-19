using Microsoft.Gaming.XboxGameBar;
using Microsoft.Gaming.XboxGameBar.Input;
using System;
using System.Collections.Generic;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace App5
{
    public sealed partial class Widget1 : Page
    {
        private XboxGameBarWidget widget = null;
        private XboxGameBarHotkeyWatcher hotkeyWatcher = null;
        public Widget1()
        {
            this.InitializeComponent();
        }
        protected override async void OnNavigatedTo(NavigationEventArgs e) {
            widget = e.Parameter as XboxGameBarWidget;
            Windows.Foundation.Size size;
            size.Height = 40;
            size.Width = 40;
            await widget.TryResizeWindowAsync(size);
            await widget.CenterWindowAsync();
            // Setup hotkey watcher for CTRL + ALT + T
            List<VirtualKey> virtualKeys = new List<VirtualKey> { VirtualKey.Control, VirtualKey.Menu /*ALT*/, VirtualKey.N };
            hotkeyWatcher = XboxGameBarHotkeyWatcher.CreateWatcher(widget, virtualKeys);
            hotkeyWatcher.HotkeySetStateChanged += HotkeyWatcher_HotkeySetStateChanged;
            hotkeyWatcher.Start();
        }
        private async void HotkeyWatcher_HotkeySetStateChanged(XboxGameBarHotkeyWatcher sender, HotkeySetStateChangedArgs args)
        {
            Windows.Foundation.Size size;
            size.Height = 40;
            size.Width = 40;
            await widget.TryResizeWindowAsync(size);
            await widget.CenterWindowAsync();
        }

    }

}
