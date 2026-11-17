using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using SudokuGraphics;

namespace Sudoku.GameEngines
{
    public sealed class MessageDialog
    {
        private readonly Rectangle _bounds = new Rectangle(120, 250, 360, 250);
        private readonly string _message;
        private readonly Button _okButton;

        public bool IsOpen { get; private set; }

        public MessageDialog(string message)
        {
            _message = message;
            _okButton = new Button(new Rectangle(262, 430, 75, 38), "OK", Theme.ButtonPrimary, () => Art.NoteFont);
        }

        public void Open()
        {
            IsOpen = true;
        }

        public void HandleClick(Point position)
        {
            if (_okButton.Contains(position))
            {
                IsOpen = false;
            }
        }

        public void UpdateCursor(Point position)
        {
            _okButton.UpdateCursor(position);
        }

        public void Draw(GraphicsEngine graphicsEngine)
        {
            graphicsEngine.FillRectangle(_bounds, Theme.Background);
            Vector2 textSize = Art.NoteFont.MeasureString(_message);
            graphicsEngine.SpriteBatch.DrawString(
                Art.NoteFont,
                _message,
                new Vector2(_bounds.X + (_bounds.Width - textSize.X) / 2, _bounds.Y + 45),
                Theme.TextPrimary);
            _okButton.Draw(graphicsEngine);
        }
    }
}
