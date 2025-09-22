using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams;
using Telerik.Windows.Diagrams.Core;

namespace SiteGraphic
{
    public partial class MainWindow : Window
    {
        private RadDiagramShape? _clickedShape;
        private bool _isAddingDoor;
        private RadDiagramShape? _backgroundShape;
        private readonly Size _doorDefaultSize = new Size(40, 40);

        public MainWindow()
        {
            InitializeComponent();

            FloorDiagram.MouseRightButtonUp += FloorDiagram_MouseRightButtonUp;
            FloorDiagram.PreviewMouseLeftButtonUp += FloorDiagram_MouseLeftButtonUp;
            FloorDiagram.PreviewMouseWheel += FloorDiagram_PreviewMouseWheel;


            FloorDiagram.ActiveTool = MouseTool.PanTool;

            Loaded += (_, __) => AddBackgroundImage("testimg.jpg");
            FloorDiagram.PreviewMouseLeftButtonDown += FloorDiagram_PreviewMouseLeftButtonDown;
        }

        private void AddBackgroundImage(string imagePath)
        {
            FloorDiagram.Zoom = 3.0;

            var image = new System.Windows.Controls.Image
            {
                Source = new BitmapImage(new Uri(imagePath, UriKind.Relative)),
                Stretch = Stretch.Fill
            };

            _backgroundShape = new RadDiagramShape
            {
                Content = image,
                Width = 800,
                Height = 600,
                IsHitTestVisible = false,
                IsSelected = false,
                BorderThickness = new Thickness(0),
                IsManipulationEnabled = false,
                IsManipulationAdornerVisible = false,
                BorderBrush = Brushes.Transparent,
                Background = Brushes.Transparent,
                IsResizingEnabled = false,
                IsDraggingEnabled = false,
                
            };

            CenterShape(_backgroundShape);

            FloorDiagram.Items.Add(_backgroundShape);
        }

        private void CenterShape(RadDiagramShape shape)
        {
            shape.Position = new Point(
                FloorDiagram.ActualWidth / 2 - shape.Width / 2,
                FloorDiagram.ActualHeight / 2 - shape.Height / 2);
        }

        private void AddDoorButton_Click(object sender, RoutedEventArgs e)
        {
            _isAddingDoor = true;
            FloorDiagram.Cursor = Cursors.Cross;
        }

        private void FloorDiagram_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isAddingDoor)
                return;

            var clickPosition = FloorDiagram.GetTransformedPoint(e.GetPosition(FloorDiagram));

            var doorShape = new RadDiagramShape
            {
                Content = "Door",
                Width = _doorDefaultSize.Width,
                Height = _doorDefaultSize.Height,
                Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.RectangleShape),
                Position = clickPosition
            };

            FloorDiagram.Items.Add(doorShape);

            _isAddingDoor = false;
            FloorDiagram.Cursor = Cursors.Arrow;
        }

        private void FloorDiagram_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            var diagramPoint = FloorDiagram.GetTransformedPoint(e.GetPosition(FloorDiagram));
            _clickedShape = null;

            foreach (var item in FloorDiagram.Items)
            {
                if (item is RadDiagramShape shape && shape != _backgroundShape)
                {
                    var rect = new Rect(shape.Position, new Size(shape.Width, shape.Height));
                    if (rect.Contains(diagramPoint))
                    {
                        _clickedShape = shape;
                        break;
                    }
                }
            }

            if (_clickedShape != null && Resources["ShapeMenu"] is RadContextMenu menu)
            {
                menu.PlacementTarget = FloorDiagram;
                menu.HorizontalOffset = e.GetPosition(FloorDiagram).X;
                menu.VerticalOffset = e.GetPosition(FloorDiagram).Y;
                menu.IsOpen = true;
            }
        }

        private void Increase_Click(object sender, RoutedEventArgs e)
        {
            if (_clickedShape == null) return;

            _clickedShape.Width *= 2;
            _clickedShape.Height *= 2;
        }

        private void Decrease_Click(object sender, RoutedEventArgs e)
        {
            if (_clickedShape == null) return;

            _clickedShape.Width /= 2;
            _clickedShape.Height /= 2;
        }

        private void DeleteDoor_Click(object sender, RoutedEventArgs e)
        {
            if (_clickedShape == null) return;

            FloorDiagram.Items.Remove(_clickedShape);
            _clickedShape = null;
        }

        private void FloorDiagram_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
                FloorDiagram.Zoom += FloorDiagram.Zoom;
            else
                FloorDiagram.Zoom -= FloorDiagram.Zoom / 2;

            e.Handled = true;
        }

        private void FloorDiagram_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var clickedPoint = e.GetPosition(FloorDiagram);
            RadDiagramShape? clickedShape = null;

            foreach (var item in FloorDiagram.Items)
            {
                if (item is RadDiagramShape shape && shape != _backgroundShape)
                {
                    var rect = new Rect(shape.Position, new Size(shape.Width, shape.Height));
                    if (rect.Contains(FloorDiagram.GetTransformedPoint(clickedPoint)))
                    {
                        clickedShape = shape;
                        break;
                    }
                }
            }

            //lock background shape
            if (clickedShape == null)
            {
                e.Handled = true;
            }
            else
            {
                _clickedShape = clickedShape;
            }
        }
    }
}
