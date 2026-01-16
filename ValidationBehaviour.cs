using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Tocaciu_NiculinaLarisa_Lab7
{
    public class ValidationBehaviour : Behavior<Editor>
    {
        protected override void OnAttachedTo(Editor entry)
        {
            entry.TextChanged += OnEntryTextChanged;
            base.OnAttachedTo(entry);
        }

        protected override void OnDetachingFrom(Editor entry)
        {
            entry.TextChanged -= OnEntryTextChanged;
            base.OnDetachingFrom(entry);
        }

        void OnEntryTextChanged(object sender, TextChangedEventArgs args)
        {
            ((Editor)sender).BackgroundColor =
                string.IsNullOrEmpty(args.NewTextValue)
                    ? Color.FromArgb("#AA4A44")  
                    : Color.FromArgb("#999966");  
        }
    }
}
