using CommunityToolkit.Mvvm.Input;
using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace ClocStudio.Behaviors
{
    public class DropBehavior : Behavior<UIElement>
    {
        public static readonly DependencyProperty DropCommandProperty =
            DependencyProperty.Register(nameof(DropCommand), typeof(IAsyncRelayCommand),
                typeof(DropBehavior), new PropertyMetadata(null));

        public IAsyncRelayCommand DropCommand
        {
            get => (IAsyncRelayCommand)GetValue(DropCommandProperty);
            set => SetValue(DropCommandProperty, value);
        }

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.AllowDrop = true;
            AssociatedObject.PreviewDragOver += OnPreviewDragOver;
            AssociatedObject.Drop += OnDrop;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.PreviewDragOver -= OnPreviewDragOver;
            AssociatedObject.Drop -= OnDrop;
        }

        private void OnPreviewDragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[]? files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files?.Any(Directory.Exists) == true)
                {
                    e.Effects = DragDropEffects.Copy;
                }
                else
                {
                    e.Effects = DragDropEffects.None;
                }
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }

            e.Handled = true;
        }

        private async void OnDrop(object sender, DragEventArgs e)
        {
            if (DropCommand is null)
                return;

            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            if (e.Data.GetData(DataFormats.FileDrop) is not string[] files)
                return;

            foreach (string file in files)
            {
                if (!Directory.Exists(file))
                    continue;

                if (DropCommand.IsRunning && DropCommand.ExecutionTask is not null)
                    await DropCommand.ExecutionTask;
                if (DropCommand.CanExecute(file))
                    await DropCommand.ExecuteAsync(file);
            }

            e.Handled = true;
        }
    }
}
