using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Land
{
    public enum TileType { Grass, Rock }

    public class GameSurface : FrameworkElement
    {
        private BitmapImage grassTile, rockTile, playerSprite;
        private TileType[,] map;
        private int mapWidth = 100, mapHeight = 100;

        private int playerX = 50, playerY = 50; // Player grid position
        private double camOffsetX = 100, camOffsetY = 100;

        public GameSurface()
        {
            // Load your images
            grassTile = new BitmapImage(new Uri("C:\\Users\\Nihal\\Game Map\\Land\\Land\\GameAssets\\Block of Grass.png", UriKind.Relative));
            rockTile = new BitmapImage(new Uri("C:\\Users\\Nihal\\Game Map\\Land\\Land\\GameAssets\\rock.png", UriKind.Relative));
            playerSprite = new BitmapImage(new Uri("C:\\Users\\Nihal\\Game Map\\Land\\Land\\GameAssets\\knight.png", UriKind.Relative));

            // Initialize map with mostly grass and some rocks
            map = new TileType[mapWidth, mapHeight];
            var rnd = new Random(123);
            for (int x = 0; x < mapWidth; x++)
                for (int y = 0; y < mapHeight; y++)
                    map[x, y] = rnd.NextDouble() < 0.02 ? TileType.Rock : TileType.Grass;

            // Enable keyboard focus
            Focusable = true;
            Focus();
            KeyDown += GameSurface_KeyDown;

            UpdateCamera();
        }

        private void GameSurface_KeyDown(object sender, KeyEventArgs e)
        {
            int newX = playerX;
            int newY = playerY;

            if (e.Key == Key.Up) newY--;
            if (e.Key == Key.Down) newY++;
            if (e.Key == Key.Left) newX--;
            if (e.Key == Key.Right) newX++;

            if (newX >= 0 && newX < mapWidth && newY >= 0 && newY < mapHeight)
            {
                playerX = newX;
                playerY = newY;
                UpdateCamera();
                InvalidateVisual();
            }
        }

        private void UpdateCamera()
        {
            int tileSize = grassTile.PixelWidth;
            int tileHeight = grassTile.PixelHeight;

            double playerIsoX = (playerX - playerY) * (tileSize / 2.0);
            double playerIsoY = (playerX + playerY) * (tileHeight / 4.0);

            double centerX = ActualWidth / 2.0 - (tileSize / 2.0);
            double centerY = ActualHeight / 2.0 - (tileHeight / 4.0); // use quarter height for diamond correction

            camOffsetX = centerX - playerIsoX;
            camOffsetY = centerY - playerIsoY;
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            int tileSize = grassTile.PixelWidth;
            int tileHeight = grassTile.PixelHeight;

            // Compute visible tile range (basic viewport culling)
            int visibleRange = 20; // number of tiles to draw around player
            int startX = Math.Max(0, playerX - visibleRange);
            int endX = Math.Min(mapWidth, playerX + visibleRange);
            int startY = Math.Max(0, playerY - visibleRange);
            int endY = Math.Min(mapHeight, playerY + visibleRange);

            for (int x = startX; x < endX; x++)
            {
                for (int y = startY; y < endY; y++)
                {
                    BitmapImage tileImg = map[x, y] == TileType.Grass ? grassTile : rockTile;

                    double isoX = (x - y) * (tileSize / 2.0) + camOffsetX;
                    double isoY = (x + y) * (tileHeight / 4.0) + camOffsetY;

                    DrawIsoImage(dc, tileImg, isoX, isoY);
                }
            }

            // Draw player
            double playerIsoX = (playerX - playerY) * (tileSize / 2.0) + camOffsetX;
            double playerIsoY = (playerX + playerY) * (tileHeight / 4.0) + camOffsetY;
            DrawIsoImage(dc, playerSprite, playerIsoX, playerIsoY);
        }

        private void DrawIsoImage(DrawingContext dc, BitmapImage img, double isoX, double isoY)
        {
            int tileHeight = img.PixelHeight;
            dc.PushTransform(new ScaleTransform(1.0, 0.5, isoX, isoY + tileHeight / 2.0));
            dc.DrawImage(img, new Rect(isoX, isoY, img.PixelWidth, tileHeight));
            dc.Pop();
        }
    }
}
