using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using Windows.UI.Xaml.Shapes;
using Path = Windows.UI.Xaml.Shapes.Path;
using Codesys_Automation.Views;
using Codesys_Automation;
using System.Diagnostics;
using Windows.UI;


// The User Control item template is documented at https://go.microsoft.com/fwlink/?LinkId=234236

namespace Codesys_Automation.User_Controls
{
    public partial class ParentControl : UserControl
    {
        public ParentControl()
        {
            this.InitializeComponent();
            this.Loaded += ParentControl_Loaded;
        }

        private void ParentControl_Loaded(object sender, RoutedEventArgs e)
        {
            width = this.ActualWidth;
        }

        public Main_Layout MainPageInstance { get; set; }
        public ICustomControl customControl { get; set; }
        public int Id { get; set; }
        public string TagName
        {
            get { return TextBlock1.Text; }
            set { TextBlock1.Text = value; }
        }

        public Grid GridControl
        {
            get { return Grid1; }
        }

        public SolidColorBrush color
        {
            get { return (SolidColorBrush)Grid1.Background; }
            set { Grid1.Background = value; }
        }

        public double width { get; set; }
        public string comment { get; set; }

        public List<Path> RightConnections { get; set; } = new List<Path>();
        public List<Path> LeftConnections { get; set; } = new List<Path>();
        public List<int> FlowsTo { get; set; } = new List<int>();
        public Ellipse LeftNode => LeftNode1;
        public Ellipse RightNode => RightNode1;


        private void Parent_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            // Get the parent Canvas of the Conv control
            //Canvas parentCanvas = (Canvas)VisualTreeHelper.GetParent(this);
            Canvas parentCanvas = FindParentCanvas(this);

            //UIElement uIElement = (UIElement)VisualTreeHelper.GetParent((Grid)VisualTreeHelper.GetParent(this));

            // Remove the Conv control from the parent Canvas
            parentCanvas.Children.Remove(this);

            // Remove all lines connected to the Conv
            foreach (Path path in RightConnections)
            {
                parentCanvas.Children.Remove(path);
            }
            foreach (Path path in LeftConnections)
            {
                parentCanvas.Children.Remove(path);
            }

            // Remove Parent control id from all other connected parent controls
            foreach (var element in parentCanvas.Children)
            {
                if (element is ParentControl parent)
                {
                    if (parent.FlowsTo.Contains(this.Id))
                    {
                        parent.FlowsTo.Remove(this.Id);
                    } 
                }
            }
        }

        private void Grid_ManipulationDelta(object sender, ManipulationDeltaRoutedEventArgs e)
        {
            //// Get the parent Canvas of the Conv control
            ////Canvas parentCanvas = (Canvas)VisualTreeHelper.GetParent(this);
            //Canvas parentCanvas = FindParentCanvas(this);
            ////UIElement uIElement = (UIElement)VisualTreeHelper.GetParent((Grid)VisualTreeHelper.GetParent(this));


            //// Calculate the new position of the Conv control based on the manipulation delta
            //double left = Canvas.GetLeft(this) + e.Delta.Translation.X;
            //double top = Canvas.GetTop(this) + e.Delta.Translation.Y;

            //// Limit the new position of the Conv control to the bounds of the parent Canvas
            //if (left < 0)
            //{
            //    left = 0;
            //}
            //else if (left > parentCanvas.ActualWidth - this.ActualWidth)
            //{
            //    left = parentCanvas.ActualWidth - this.ActualWidth;
            //}

            //if (top < 0)
            //{
            //    top = 0;
            //}
            //else if (top > parentCanvas.ActualHeight - this.ActualHeight)
            //{
            //    top = parentCanvas.ActualHeight - this.ActualHeight;
            //}

            //// Update the position of the Conv control
            //Canvas.SetLeft(this, left);
            //Canvas.SetTop(this, top);

            //// Update the position of the lines connected to the nodes
            //foreach (Path path in RightConnections)
            //{
            //    Tuple<Point, Point> p = GetStartAndEndPoints(path);
            //    Point startPoint = p.Item1;
            //    startPoint.X += e.Delta.Translation.X;
            //    startPoint.Y += e.Delta.Translation.Y;
            //    UpdateBezierCurve(path, newStartPoint: startPoint);
            //}

            //foreach (Path path in LeftConnections)
            //{
            //    Tuple<Point, Point> p = GetStartAndEndPoints(path);
            //    Point endPoint = p.Item2;
            //    endPoint.X += e.Delta.Translation.X;
            //    endPoint.Y += e.Delta.Translation.Y;
            //    UpdateBezierCurve(path, newEndPoint: endPoint);
            //}
        }

        private void Node_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            Ellipse ellipse = sender as Ellipse;
            if (ellipse != null)
            {
                ellipse.Fill = new SolidColorBrush(Windows.UI.Colors.LightGreen);
            }
        }

        private void Node_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            Ellipse ellipse = sender as Ellipse;
            if (ellipse != null)
            {
                ellipse.Fill = new SolidColorBrush(Windows.UI.Colors.White);
            }
        }

        private void UpdateBezierCurve(Path path, Point? newStartPoint = null, Point? newEndPoint = null)
        {
            if (path != null)
            {
                PathGeometry pathGeometry = path.Data as PathGeometry;
                if (pathGeometry != null)
                {
                    PathFigure pathFigure = pathGeometry.Figures[0];

                    Point startPoint = newStartPoint ?? pathFigure.StartPoint;
                    pathFigure.StartPoint = startPoint;

                    BezierSegment bezierSegment = pathFigure.Segments[0] as BezierSegment;
                    if (bezierSegment != null)
                    {
                        Point endPoint = newEndPoint ?? bezierSegment.Point3;

                        // Calculate the control points based on start and end points
                        Point controlPoint1 = new Point(startPoint.X + (endPoint.X - startPoint.X) * 0.5, startPoint.Y);
                        Point controlPoint2 = new Point(startPoint.X + (endPoint.X - startPoint.X) * 0.5, endPoint.Y);

                        bezierSegment.Point1 = controlPoint1;
                        bezierSegment.Point2 = controlPoint2;
                        bezierSegment.Point3 = endPoint;
                    }
                }
            }
        }

        private Tuple<Point, Point> GetStartAndEndPoints(Path path)
        {
            if (path != null)
            {
                PathGeometry pathGeometry = path.Data as PathGeometry;
                if (pathGeometry != null)
                {
                    PathFigure pathFigure = pathGeometry.Figures[0];
                    Point startPoint = pathFigure.StartPoint;

                    BezierSegment bezierSegment = pathFigure.Segments[0] as BezierSegment;
                    if (bezierSegment != null)
                    {
                        Point endPoint = bezierSegment.Point3;
                        return Tuple.Create(startPoint, endPoint);
                    }
                }
            }
            return null;
        }

        public Canvas FindParentCanvas(DependencyObject child)
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            if (parentObject == null)
            {
                return null;
            }

            Canvas parentCanvas = parentObject as Canvas;
            if (parentCanvas != null && parentCanvas.Name == "canvasControl")
            {
                return parentCanvas;
            }
            else
            {
                return FindParentCanvas(parentObject);
            }
        }

        private void Parent_Tapped(object sender, TappedRoutedEventArgs e)
        {
            //ParentControl parentControl = sender as ParentControl;
            //Object eqInstance = parentControl.customControl;
            //MainPageInstance.Update_PropertyEditor(eqInstance);
        }

        private void Grid_Tapped(object sender, TappedRoutedEventArgs e)
        {
            //Grid grid = sender as Grid;
            //grid.Background = new SolidColorBrush(Windows.UI.Colors.LightGreen);
        }

        private void Parent_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            //e.Handled = true;
        }
    }
}
