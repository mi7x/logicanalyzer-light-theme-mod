using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using System;

namespace LogicAnalyzer.Dialogs
{
    public partial class MessageDialog : Window
    {
        public string? Result { get; private set; }

        public MessageDialog()
        {
            InitializeComponent();
            Focusable = true;

            AddHandler(InputElement.KeyDownEvent, OnDialogKeyDown,
                RoutingStrategies.Tunnel, handledEventsToo: true);
        }

        private void OnDialogKeyDown(object? sender, KeyEventArgs e)
        {
            Console.WriteLine($"[MessageDialog KeyDown] Key={e.Key}");

            if (e.Key == Key.Escape)
            {
                Result = _cancelName;
                e.Handled = true;
                Close();
            }
            else if (e.Key == Key.Enter)
            {
                Result = _defaultName;
                e.Handled = true;
                Close();
            }
        }

        private string? _cancelName;
        private string? _defaultName;

        public static MessageDialog Create(string title, string message, params (string Label, bool IsDefault, bool IsCancel)[] buttons)
        {
            var dlg = new MessageDialog();
            dlg.Title = title;
            dlg.txtMessage.Text = message;

            var panel = (StackPanel)((Grid)dlg.Content!).Children[1];

            foreach (var (label, isDefault, isCancel) in buttons)
            {
                var btn = new Button
                {
                    Content = label,
                    MinWidth = 100,
                    HorizontalContentAlignment = HorizontalAlignment.Center
                };

                if (isDefault)
                {
                    dlg._defaultName = label;
                    btn.Classes.Add("accent");
                }
                if (isCancel)
                {
                    dlg._cancelName = label;
                }

                btn.Click += (s, e) =>
                {
                    dlg.Result = label;
                    dlg.Close();
                };

                panel.Children.Add(btn);
            }

            // If no cancel defined, first button is cancel fallback
            if (dlg._cancelName == null && buttons.Length > 0)
                dlg._cancelName = buttons[0].Label;
            // If no default defined, first button is default
            if (dlg._defaultName == null && buttons.Length > 0)
                dlg._defaultName = buttons[0].Label;

            return dlg;
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            this.Focus();
            Console.WriteLine("[MessageDialog] Opened and focused");
        }
    }
}
