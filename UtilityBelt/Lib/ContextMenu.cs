using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib {
    public class ContextMenu {
        public class ContextMenuItem {
            public string Text { get; set; } = "";
            public int Icon { get; set; } = 0;
            public Func<UBCommon.Models.Frame, bool> ClickHandler { get; set; }

            public void Draw(VirindiViewService.DxTexture texture, ContextMenu contextMenu, int yOffset) {
                var height = ContextMenu.MenuItemHeight - (contextMenu.BorderSize * 2);
                var width = ContextMenu.MenuWidth - (contextMenu.BorderSize * 2);
                var X = contextMenu.X + (contextMenu.BorderSize * 2);
                var Y = yOffset + contextMenu.BorderSize;

                // background
                texture.Fill(new Rectangle(X, Y, width, height), contextMenu.BackgroundColor);

                // outside border
                texture.DrawLine(new PointF(X, Y), new PointF(X + MenuWidth + (contextMenu.BorderSize * 2), Y), contextMenu.BorderColor, contextMenu.BorderSize);
                texture.DrawLine(new PointF(X + width, Y), new PointF(X + width, Y + height), contextMenu.BorderColor, contextMenu.BorderSize);
                texture.DrawLine(new PointF(X + width, Y + height), new PointF(X, Y + height), contextMenu.BorderColor, contextMenu.BorderSize);
                texture.DrawLine(new PointF(X, Y + height), new PointF(X, Y), contextMenu.BorderColor, contextMenu.BorderSize);

                var iconSize = 18;

                texture.DrawPortalImageNoBorder(Icon, new Rectangle(X , Y + contextMenu.BorderSize * 2, MenuItemHeight - contextMenu.BorderSize * 4, MenuItemHeight - contextMenu.BorderSize * 4));

                // title
                try {
                    texture.BeginText("arial", 9, 1, false);
                    texture.WriteText(Text, contextMenu.FontColor, VirindiViewService.WriteTextFormats.VerticalCenter, new Rectangle(X + iconSize + contextMenu.BorderSize * 1, Y + contextMenu.BorderSize, width - iconSize, height));
                }
                catch (Exception ex) { Logger.LogException(ex); }
                finally { texture.EndText(); }
            }
        }

        public static int MenuTitleHeight = 18;
        public static int MenuItemHeight = 18;
        public static int MenuWidth = 150;

        public string Title { get; set; } = "";
        public int X { get; set; }
        public int Y { get; set; }
        public Color BackgroundColor { get; set; } = Color.FromArgb(200, Color.DarkSlateBlue);
        public Color FontColor { get; set; } = Color.White;
        public Color BorderColor { get; set; } = Color.DarkSlateGray;
        public Color HighlightColor { get; set; } = Color.FromArgb(220, Color.MediumSlateBlue);
        public int BorderSize { get; set; } = 1;
        public int Height { get => MenuTitleHeight + (MenuItems.Count * MenuItemHeight) + (BorderSize * 2); }

        public UBCommon.Models.Frame Frame = new UBCommon.Models.Frame();

        public List<ContextMenuItem> MenuItems = new List<ContextMenuItem>();

        public ContextMenu() {

        }

        public void Draw(VirindiViewService.DxTexture texture) {
            try {
                texture.BeginRender();

                var height = Height;
                var width = MenuWidth + (BorderSize * 2);

                // background
                texture.Fill(new Rectangle(X, Y, width, height), BackgroundColor);

                // outside border
                texture.DrawLine(new PointF(X, Y), new PointF(X + MenuWidth + (BorderSize * 2), Y), BorderColor, BorderSize);
                texture.DrawLine(new PointF(X + width, Y), new PointF(X + width, Y + height), BorderColor, BorderSize);
                texture.DrawLine(new PointF(X + width, Y + height), new PointF(X, Y + height), BorderColor, BorderSize);
                texture.DrawLine(new PointF(X, Y + height), new PointF(X, Y), BorderColor, BorderSize);

                // title
                try {
                    texture.BeginText("arial", 10, 2000, false, 1, 255);
                    texture.WriteText(Title, FontColor, VirindiViewService.WriteTextFormats.VerticalCenter, new Rectangle(X + BorderSize * 2, Y + BorderSize, MenuWidth, MenuTitleHeight));
                }
                catch (Exception ex) { Logger.LogException(ex); }
                finally { texture.EndText(); }

                var yOffset = Y + MenuTitleHeight;
                foreach (var menuItem in MenuItems) {
                    menuItem.Draw(texture, this, yOffset);
                    yOffset += MenuItemHeight;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
            finally { texture.EndRender(); }
        }

        internal bool HandleClick(Point point) {
            var yOffset = MenuTitleHeight;
            foreach (var menuItem in MenuItems) {
                if (point.Y > yOffset && point.Y < yOffset + MenuItemHeight) {
                    var res = menuItem.ClickHandler?.Invoke(Frame);
                    return (res == true);
                }
                yOffset += MenuItemHeight;
            }
            return false;
        }

        internal void HandleMouseOver(Point point) {
        }
    }
}
