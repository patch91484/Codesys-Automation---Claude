using Codesys_Automation.User_Controls;
using Microsoft.Toolkit.Uwp.UI.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Security.Cryptography;
using Windows.UI;
using Windows.UI.Composition;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using Windows.UI.Xaml.Shapes;
using Path = Windows.UI.Xaml.Shapes.Path;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Codesys_Automation.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Main_Layout : Page
    {
        public static Main_Layout CurrentInstance { get; private set; }
        public Main_Layout()
        {
            this.InitializeComponent();
            CurrentInstance = this;
            nextInput = 1.01f;
            nextOutput = 1.01f;
            nextAnalog = 1.01f;
            nextInputIn.Text = "1.01";
            nextOutputIn.Text = "1.01";
            nextAnalogIn.Text = "1.01";
        }

        public Canvas canvas { get { return canvasControl; } }

        public string prefix { get { return tagPrefix.Text; } }

        /// <summary>
        /// Snapshot of the current auto-addressing state, for saving to file.
        /// </summary>
        public ProjectSettings GetSettings()
        {
            return new ProjectSettings
            {
                TagPrefix = tagPrefix.Text,
                IoPrefix = ioPrefix.Text,
                NextInput = nextInput,
                NextOutput = nextOutput,
                NextAnalog = nextAnalog,
                InputsPerCard = inputsPerCard,
                OutputsPerCard = outputsPerCard,
                AnalogsPerCard = analogsPerCard,
            };
        }

        /// <summary>
        /// Restores auto-addressing state loaded from file, updating both the backing
        /// fields and the text boxes that display them (mirrors what the constructor
        /// does for the default 1.01/empty starting state).
        /// </summary>
        public void ApplySettings(ProjectSettings settings)
        {
            if (settings == null) { return; }

            tagPrefix.Text = settings.TagPrefix ?? "";
            ioPrefix.Text = settings.IoPrefix ?? "";

            nextInput = settings.NextInput;
            nextOutput = settings.NextOutput;
            nextAnalog = settings.NextAnalog;
            nextInputIn.Text = nextInput.ToString();
            nextOutputIn.Text = nextOutput.ToString();
            nextAnalogIn.Text = nextAnalog.ToString();

            inputsPerCard = settings.InputsPerCard;
            outputsPerCard = settings.OutputsPerCard;
            analogsPerCard = settings.AnalogsPerCard;
            inputsPerCardIn.Text = inputsPerCard.ToString();
            outputsPerCardIn.Text = outputsPerCard.ToString();
            analogsPerCardIn.Text = analogsPerCard.ToString();
        }

        private void tagNameTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {

            }
        }

        private void commentTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {

            }
        }

        private bool isDrawing = false;
        private Path path;
        Point startPoint;
        private float nextInput;
        private float nextOutput;
        private float nextAnalog;
        private int inputsPerCard;
        private int outputsPerCard;
        private int analogsPerCard;
        // Generate random id starting number. Prevents duplicate ids
        private int nextId = (int)CryptographicBuffer.GenerateRandomNumber();
        private Point scrollStartPoint = new Point();
        private double hOffset = 1;
        private double vOffset = 1;
        private bool moveCanvasWindow;
        private Rectangle selectionRectangle;
        private bool drawRectangle;
        List<ParentControl> selectedElements = new List<ParentControl>();
        private bool parentControlPressed;
        private Point lastPoint;
        private bool hasLastPoint = false;

        private void canvasControl_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            var pointer = e.GetCurrentPoint(sender as UIElement);
            if (pointer.Properties.PointerUpdateKind == Windows.UI.Input.PointerUpdateKind.MiddleButtonPressed)
            {
                moveCanvasWindow = true;
                scrollStartPoint = e.GetCurrentPoint(scrollViewer).Position;
                hOffset = scrollViewer.HorizontalOffset;
                vOffset = scrollViewer.VerticalOffset;
            }
            else if (pointer.Properties.PointerUpdateKind == Windows.UI.Input.PointerUpdateKind.LeftButtonPressed)
            {
                if (e.OriginalSource is TextBlock || e.OriginalSource is Ellipse)
                {
                    if (e.OriginalSource is TextBlock textBlock)
                    {
                        Grid grid1 = textBlock.Parent as Grid;
                        Grid grid2 = grid1.Parent as Grid;
                        ParentControl parent = grid2.Parent as ParentControl;
                        if (!selectedElements.Contains(parent))
                        {
                            selectedElements.Clear();
                            selectedElements.Add(parent);
                        }
                        
                        parentControlPressed = true;
                    }
                }

                else
                {
                    startPoint = e.GetCurrentPoint(canvasControl).Position;
                    selectionRectangle = new Rectangle
                    {
                        Stroke = new SolidColorBrush(Windows.UI.Colors.Black),
                        StrokeThickness = 2,
                        StrokeDashArray = new DoubleCollection() { 2, 2 },
                        Fill = new SolidColorBrush(Windows.UI.Colors.Transparent),
                        Width = 0,
                        Height = 0
                    };
                    Canvas.SetLeft(selectionRectangle, startPoint.X);
                    Canvas.SetTop(selectionRectangle, startPoint.Y);
                    canvasControl.Children.Add(selectionRectangle);
                    drawRectangle = true; 
                }
            }
        }

        private void canvasControl_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            if (drawRectangle)
            {
                foreach (UIElement child in canvasControl.Children)
                {
                    if (child is ParentControl parentControl)
                    {
                        if (IsElementSelectedByRectangle(parentControl, selectionRectangle))
                        {
                            if (!selectedElements.Contains(parentControl))
                            {
                                selectedElements.Add(parentControl);
                            }
                            
                            parentControl.color = new SolidColorBrush(Windows.UI.Colors.LightGreen);
                        }
                    } 
                }
            }

            moveCanvasWindow = false;
            drawRectangle = false;
            parentControlPressed = false;
            canvasControl.Children.Remove(selectionRectangle);
            hasLastPoint = false;
        }

        private void canvasControl_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (isDrawing)
            {
                Point endPoint = e.GetCurrentPoint(canvasControl).Position;
                UpdateBezierCurve(path, newEndPoint: endPoint);
                Canvas.SetZIndex(path, 0);
            }
            else if (moveCanvasWindow)
            {
                Point currentPosition = e.GetCurrentPoint(scrollViewer).Position;
                scrollViewer.ChangeView(hOffset + (scrollStartPoint.X - currentPosition.X), vOffset + (scrollStartPoint.Y - currentPosition.Y), null);
            }
            else if (drawRectangle)
            {
                Point currentPoint = e.GetCurrentPoint(canvasControl).Position;
                if (selectionRectangle != null)
                {
                    selectionRectangle.Width = Math.Abs(currentPoint.X - startPoint.X);
                    selectionRectangle.Height = Math.Abs(currentPoint.Y - startPoint.Y);
                    Canvas.SetLeft(selectionRectangle, Math.Min(startPoint.X, currentPoint.X));
                    Canvas.SetTop(selectionRectangle, Math.Min(startPoint.Y, currentPoint.Y));
                }
            }
            else if (selectedElements.Count > 0 && parentControlPressed)
            {
                Point currentPoint = e.GetCurrentPoint(canvasControl).Position;

                if (!hasLastPoint)
                {
                    lastPoint = currentPoint;
                    hasLastPoint = true;
                }

                Point delta = new Point(currentPoint.X - lastPoint.X, currentPoint.Y - lastPoint.Y);
                lastPoint = currentPoint;

                foreach (ParentControl parent in selectedElements)
                {
                    double left = Canvas.GetLeft(parent) + delta.X;
                    double top = Canvas.GetTop(parent) + delta.Y;
                    Canvas.SetLeft(parent, left);
                    Canvas.SetTop(parent, top);
                    foreach (Path path in parent.RightConnections)
                    {
                        Tuple<Point, Point> p = GetStartAndEndPoints(path);
                        Point startPoint = p.Item1;
                        startPoint.X += delta.X;
                        startPoint.Y += delta.Y;
                        UpdateBezierCurve(path, newStartPoint: startPoint);
                    }
                    
                    foreach (Path path in parent.LeftConnections)
                    {
                        Tuple<Point, Point> p = GetStartAndEndPoints(path);
                        Point endPoint = p.Item2;
                        endPoint.X += delta.X;
                        endPoint.Y += delta.Y;
                        UpdateBezierCurve(path, newEndPoint: endPoint);
                    }
                }
            }
        }

        private void scrollViewer_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Escape)
            {
                canvasControl.Children.Remove(path);
                isDrawing = false;
            }
        }

        private Point findCenter(Ellipse ellipse)
        {
            Grid grid = (Grid)ellipse.Parent;
            Grid parentGrid = (Grid)grid.Parent;
            ParentControl parent = (ParentControl)parentGrid.Parent;
            //Canvas canvas = (Canvas)parent.Parent;
            Canvas canvas = parent.FindParentCanvas(parent);
            // Get the center coorinates of the ellipse
            // Get the position of the RightNode1 ellipse relative to its parent Grid
            var nodePosition = ellipse.TransformToVisual(grid).TransformPoint(new Point(0, 0));

            // Get the position of the Grid ellipse relative to its parent Grid
            var gridPosition = grid.TransformToVisual(parentGrid).TransformPoint(new Point(0, 0));

            // Get the position of the Parent Grid ellipse relative to its Conv
            var parentGridPosition = parentGrid.TransformToVisual(parent).TransformPoint(new Point(0, 0));

            // Get the position of the Conv relative to the Canvas that the user control is placed on
            var parentControlPosition = parent.TransformToVisual(canvas).TransformPoint(new Point(0, 0));

            // Calculate the center coordinates of the ellipse relative to the Canvas
            var centerX = nodePosition.X + gridPosition.X + parentControlPosition.X + (ellipse.Width / 2);
            var centerY = nodePosition.Y + gridPosition.Y + parentControlPosition.Y + (ellipse.Height / 2);

            return new Point(centerX, centerY);
        }

        private ParentControl GetParent(UIElement ellipse)
        {
            Grid grid = (Grid)VisualTreeHelper.GetParent(ellipse);
            Grid parentGrid = (Grid)grid.Parent;
            ParentControl parent = (ParentControl)parentGrid.Parent;
            return parent;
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

        // Adds a ParentControl to the canvas
        // customControl holds the conv instance
        private void Conv_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId};
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            Conv conv = new Conv();
            parentControl.customControl = conv;
            parentControl.TagName = "Conv";
            nextId++;
        }

        private void GatePct_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId };
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            GatePct gatePct = new GatePct();
            parentControl.customControl = gatePct;
            parentControl.TagName = "GatePct";
            nextId++;

        }

        private void LegTwinMtr_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId };
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            LegTwinMtr legTwinMtr = new LegTwinMtr();
            parentControl.customControl = legTwinMtr;
            parentControl.TagName = "LegTwinMtr";
            nextId++;

        }

        private void GateOC_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId };
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            GateOC gateOC = new GateOC();
            parentControl.customControl = gateOC;
            parentControl.TagName = "GateOC";
            nextId++;

        }

        private void GateOC4Lmt_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId };
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            GateOC4Lmt gateOC4Lmt = new GateOC4Lmt();
            parentControl.customControl = gateOC4Lmt;
            parentControl.TagName = "GateOC4Lmt";
            nextId++;

        }

        private void GateVFD_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId };
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            GateVFD gateVFD = new GateVFD();
            parentControl.customControl = gateVFD;
            parentControl.TagName = "GateVFD";
            nextId++;

        }

        private void DstLimits_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId };
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            DstLimits dstLimits = new DstLimits();
            parentControl.customControl = dstLimits;
            parentControl.TagName = "DstLimits";
            nextId++;

        }

        private void SchlagelDst_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId };
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            SchlagelDst schlagelDst = new SchlagelDst();
            parentControl.customControl = schlagelDst;
            parentControl.TagName = "SchlagelDst";
            nextId++;

        }

        private void Tank_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId };
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            Tank tank = new Tank();
            parentControl.customControl = tank;
            parentControl.TagName = "Tank";
            nextId++;

        }
        private void Fan_Click(object sender, RoutedEventArgs e)
        {
            ParentControl parentControl = new ParentControl() { Id = nextId };
            parentControl.MainPageInstance = this;
            canvasControl.Children.Add(parentControl);
            Canvas.SetZIndex(parentControl, 1);
            Fan fan = new Fan();
            parentControl.customControl = fan;
            parentControl.TagName = "Fan";
            nextId++;

        }

        private object _currentObject;

        private ParentControl _parentControl;

        public void Update_PropertyEditor(object eqInstance)
        {
            _currentObject = eqInstance;

            var properties = new BindingList<PropertyNameValue<object>>();

            // TagName and Comment live on the ParentControl wrapper, not on
            // customControl itself, so reflection over _currentObject alone
            // will never surface them. Add them explicitly, ahead of the
            // customControl's own properties.
            if (_parentControl != null)
            {
                properties.Add(new PropertyNameValue<object> { Name = "TagName", Value = _parentControl.TagName });
                properties.Add(new PropertyNameValue<object> { Name = "Comment", Value = _parentControl.comment });
            }

            // OrderBy MetadataToken gives a stable, deterministic order (close to
            // declaration order) instead of relying on GetProperties()'s
            // unspecified ordering, which .NET explicitly does not guarantee.
            // Skip TagName/Comment here - customControl classes (Conv, GateOC,
            // etc.) each have their own TagName/Comment properties too, which
            // would otherwise duplicate the wrapper's rows added above.
            foreach (var property in _currentObject.GetType().GetProperties().OrderBy(p => p.MetadataToken))
            {
                if (property.Name == "TagName" || property.Name == "Comment")
                {
                    continue;
                }
                object propertyValue = property.GetValue(_currentObject);
                properties.Add(new PropertyNameValue<object> { Name = property.Name, Value = propertyValue });
            }

            PropertyEditor.ItemsSource = properties;
        }


        private void PropertyEditor_CellEditEnding(object sender, Microsoft.Toolkit.Uwp.UI.Controls.DataGridCellEditEndingEventArgs e)
        {
            if (e.Column.Header.ToString() == "Value" && e.EditAction == DataGridEditAction.Commit)
            {
                int rowIndex = e.Row.GetIndex();
                string propertyName = ((PropertyNameValue<object>)e.Row.DataContext).Name;
                string newValueString = ((TextBox)e.EditingElement).Text;

                // TagName and Comment live on the ParentControl wrapper, not on
                // customControl - handle them here, before ever looking the
                // property up on _currentObject, since that lookup always
                // fails for these two and would otherwise return early.
                if (propertyName == "TagName")
                {
                    _parentControl.TagName = newValueString;
                    // customControl has its own TagName property too (reflected
                    // separately into Addresses on save) - keep it in sync so the
                    // saved file doesn't end up with two different values for it.
                    PropertyInfo ccTagName = _currentObject?.GetType().GetProperty("TagName");
                    ccTagName?.SetValue(_currentObject, newValueString);
                    return;
                }
                if (propertyName == "Comment")
                {
                    _parentControl.comment = newValueString;
                    PropertyInfo ccComment = _currentObject?.GetType().GetProperty("Comment");
                    ccComment?.SetValue(_currentObject, newValueString);
                    return;
                }

                PropertyInfo propertyToUpdate = _currentObject?.GetType().GetProperty(propertyName);
                if (propertyToUpdate == null)
                {
                    // Handle the case when the property doesn't exist on the object
                    return;
                }

                Type propertyType = propertyToUpdate.PropertyType;

                object newValue = null;
                string node = ioPrefix.Text;

                try
                {
                    if (propertyType == typeof(float))
                    {
                        newValue = Convert.ChangeType(newValueString, typeof(float));
                    }
                    else if (propertyType == typeof(int))
                    {
                        newValue = Convert.ChangeType(newValueString, typeof(int));
                    }
                    else if (propertyType == typeof(string))
                    {
                        newValue = newValueString;
                    }
                }
                catch (FormatException)
                {
                    // Handle the case when the entered value cannot be converted to the required type
                }

                if (newValue != null)
                {
                    propertyToUpdate.SetValue(_currentObject, newValue);
                }
            }
        }

        public void Clear_PropertyEditor()
        {
            PropertyEditor.ItemsSource = null;
        }

        private ParentControl _fromParent;

        private void canvasControl_Tapped(object sender, TappedRoutedEventArgs e)
        {
            Point point = e.GetPosition(this);

            var element = e.OriginalSource as FrameworkElement;

            if (element != null)
            {
                ParentControl parent;
                Point centerPoint;
                Ellipse node;

                switch (element.Name)
                {
                    case "RightNode1":

                        node = e.OriginalSource as Ellipse;
                        centerPoint = findCenter(node);

                        startPoint = centerPoint;
                        Point endPoint = startPoint;

                        // Define control points
                        Point controlPoint1 = new Point(startPoint.X + (endPoint.X - startPoint.X) * 0.5, startPoint.Y);
                        Point controlPoint2 = new Point(startPoint.X + (endPoint.X - startPoint.X) * 0.5, endPoint.Y);

                        // Create a PathFigure with the start point
                        PathFigure pathFigure = new PathFigure
                        {
                            StartPoint = startPoint,
                            IsClosed = false
                        };

                        // Create a BezierSegment with the control points and end point
                        BezierSegment bezierSegment = new BezierSegment
                        {
                            Point1 = controlPoint1,
                            Point2 = controlPoint2,
                            Point3 = endPoint
                        };

                        // Add the BezierSegment to the PathFigure
                        pathFigure.Segments.Add(bezierSegment);

                        // Create a PathGeometry and add the PathFigure to it
                        PathGeometry pathGeometry = new PathGeometry();
                        pathGeometry.Figures.Add(pathFigure);

                        // Assign the PathGeometry to the Path element
                        path = new Path
                        {
                            Data = pathGeometry,
                            Stroke = new SolidColorBrush(Windows.UI.Colors.Black),
                            StrokeThickness = 2
                        };

                        isDrawing = true;
                        canvasControl.Children.Add(path);

                        //Add path to conv list
                        parent = GetParent(node);
                        parent.RightConnections.Add(path);
                        _fromParent = parent;

                        break;

                    case "LeftNode1":

                        if (isDrawing)
                        {
                            node = e.OriginalSource as Ellipse;
                            endPoint = findCenter(node);
                            UpdateBezierCurve(path, newEndPoint: endPoint);
                            isDrawing = false;

                            //Add line to conv list
                            parent = GetParent(node);
                            parent.LeftConnections.Add(path);
                            _fromParent.FlowsTo.Add(parent.Id);
                        }

                        break;

                    case "TextBlock1":

                        ParentControl parentControl = GetParent(e.OriginalSource as UIElement);
                        _parentControl = parentControl;
                        Clear_Grids();
                        TextBlock textBlock = e.OriginalSource as TextBlock;
                        Grid grid1 = textBlock.Parent as Grid;
                        grid1.Background = new SolidColorBrush(Windows.UI.Colors.LightGreen);
                        foreach (Path path in parentControl.RightConnections)
                        {
                            path.Stroke = new SolidColorBrush((Windows.UI.Colors.YellowGreen));
                        }
                        foreach (Path path in parentControl.LeftConnections)
                        {
                            path.Stroke = new SolidColorBrush((Windows.UI.Colors.YellowGreen));
                        }
                        Object eqInstance = parentControl.customControl;
                        Update_PropertyEditor(eqInstance);

                        //Update the EqType combobox
                        EqType.ItemsSource = null;
                        if (eqInstance is Conv)
                        {
                            EqType.ItemsSource = Conv.GetConvType();
                        }
                        else if (eqInstance is LegTwinMtr)
                        {
                            EqType.ItemsSource = LegTwinMtr.GetLegType();
                        }
                        else if (eqInstance is GateOC || eqInstance is GateOC4Lmt || eqInstance is GatePct)
                        {
                            EqType.ItemsSource = GateOC.GetGateType();
                        }
                        else if (eqInstance is Fan)
                        {
                            EqType.ItemsSource = Fan.GetFanType();
                        }
                        else if (eqInstance is Tank)
                        {
                            EqType.ItemsSource = Tank.GetFanType();
                        }

                        break;

                    default:

                        Clear_Grids();
                        break;
                }
            }
        }

        private void Clear_Grids()
        {
            selectedElements.Clear();
            PropertyEditor.ItemsSource = null;
            foreach (var child in canvasControl.Children)
            {
                if (child is ParentControl parentControl)
                {
                    parentControl.GridControl.Background = new SolidColorBrush(Colors.LightBlue);
                }
                else if (child is Path path)
                {
                    path.Stroke = new SolidColorBrush(Colors.Black);
                }
            }

        }

        private void PropertyEditor_Tapped(object sender, TappedRoutedEventArgs e)
        {
            
        }

        private List<string> inputProperties = new List<string>
        {
            "Auto", "BrAux", "BrTrp", "MtrL", "OLdTrp", "OLdRst", "PlgL", "Run", "SlkChnL", "Slo10", "Slo20", "VoltsOk",
            "OpnL", "ClsL", "MstOpnL", "MstClsL", "SlvOpnL", "SlvClsL",
            "Auto1", "Auto2", "BrAux1", "BrAux2", "BrTrp1", "BrTrp2", "OLdTrp1", "OLdTrp2", "Run1", "Run2", "VoltsOk1", "VoltsOk2",
            "BtFn1_Auto", "BtFn1_BrAux", "BtFn1_BrTrp", "BtFn1_OLdTrp", "BtFn1_OLdRst", "BtFn1_Run", "BtFn1_VoltsOk",
            "BtFn2_Auto", "BtFn2_BrAux", "BtFn2_BrTrp", "BtFn2_OLdTrp", "BtFn2_OLdRst", "BtFn2_Run", "BtFn2_VoltsOk",
            "BtFn3_Auto", "BtFn3_BrAux", "BtFn3_BrTrp", "BtFn3_OLdTrp", "BtFn3_OLdRst", "BtFn3_Run", "BtFn3_VoltsOk",
            "BtFn4_Auto", "BtFn4_BrAux", "BtFn4_BrTrp", "BtFn4_OLdTrp", "BtFn4_OLdRst", "BtFn4_Run", "BtFn4_VoltsOk",
            "BtFn5_Auto", "BtFn5_BrAux", "BtFn5_BrTrp", "BtFn5_OLdTrp", "BtFn5_OLdRst", "BtFn5_Run", "BtFn5_VoltsOk",
            "BtFn6_Auto", "BtFn6_BrAux", "BtFn6_BrTrp", "BtFn6_OLdTrp", "BtFn6_OLdRst", "BtFn6_Run", "BtFn6_VoltsOk",
            "TpFns_BrAux", "TpFns_BrTrp", "TpFns_OLdTrp", "TpFns_Run", "TpFns_AllRun", "TpFns_VoltsOk",
            "Pos1L","Pos2L","Pos3L","Pos4L","Pos5L","Pos6L","Pos7L","Pos8L","Pos9L","Pos10L","Pos11L","Pos12L","Pos13L","Pos14L","Pos15L","Pos16L","Pos17L","Pos18L","Pos19L","Pos20L",
            "FlSnsr"
        };

        private List<string> outputProperties = new List<string>
        {
            "Rn",
            "Opn", "Cls",
            "Rn1", "Rn2",
            "BtFn1_Rn", "BtFn2_Rn", "BtFn3_Rn", "BtFn4_Rn", "BtFn5_Rn", "BtFn6_Rn",
            "TpFns_Rn"
        };

        private List<string> analogProperties = new List<string>
        {
            "Amm", "Spd", "Pct_In",
            "Amm1", "Amm2",
            "LvlSnsr"
        };

        private void PropertyEditor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var dataGrid = (DataGrid)sender;

            string prefix;

            if (dataGrid == null) return;

            DataGridColumn dataGridColumn = dataGrid.CurrentColumn;

            if (dataGrid.SelectedItem is PropertyNameValue<object> selectedProperty)
            {
                string propertyName = selectedProperty.Name;

                PropertyInfo propertyToUpdate = _currentObject?.GetType().GetProperty(propertyName);
                if (propertyToUpdate == null)
                {
                    // Handle the case when the property doesn't exist on the object
                    return;
                }

                if ((string)dataGridColumn.Header == "Value")
                {
                    if (ioPrefix.Text == "")
                    {
                        prefix = "";
                    }
                    else
                    {
                        prefix = ioPrefix.Text + "_";
                    }

                    if (inputProperties.Contains(propertyName))
                    {
                        string newValue = prefix + "I" + nextInput.ToString().Replace(".", "_");
                        newValue = Regex.Replace(newValue, @"(_)(\d)$", "$1${2}0"); // fixes the addresses ending in _10 showed as _1
                        propertyToUpdate.SetValue(_currentObject, newValue);
                        selectedProperty.Value = newValue;
                        nextInput = IncrementNextInput(nextInput, inputsPerCard);
                        nextInputIn.Text = nextInput.ToString();
                    }
                    else if (outputProperties.Contains(propertyName))
                    {
                        string newValue = prefix + "O" + nextOutput.ToString().Replace(".", "_");
                        newValue = Regex.Replace(newValue, @"(_)(\d)$", "$1${2}0"); // fixes the addresses ending in _10 showed as _1
                        propertyToUpdate.SetValue(_currentObject, newValue);
                        selectedProperty.Value = newValue;
                        nextOutput = IncrementNextInput(nextOutput, outputsPerCard);
                        nextOutputIn.Text = nextOutput.ToString();
                    }
                    else if (analogProperties.Contains(propertyName))
                    {
                        string newValue = prefix + "AI" + nextAnalog.ToString().Replace(".","_");
                        newValue = Regex.Replace(newValue, @"(_)(\d)$", "$1${2}0"); // fixes the addresses ending in _10 showed as _1
                        propertyToUpdate.SetValue(_currentObject, newValue);
                        selectedProperty.Value = newValue;
                        nextAnalog = IncrementNextInput(nextAnalog, analogsPerCard);
                        nextAnalogIn.Text = nextAnalog.ToString();
                    } 
                }
            }
        }

        public float IncrementNextInput(float nextInput, int inputsPerCard)
        {
            // Increment nextInput by 0.01
            nextInput += 0.01f;

            // Round to two decimal places
            nextInput = (float)Math.Round(nextInput, 2);

            // Check if the last two decimals equal the value of inputsPerCard
            int lastTwoDecimals = (int)Math.Round((nextInput % 1) * 100);
            if (lastTwoDecimals == inputsPerCard+1)
            {
                // Increment nextInput by 1 and set the decimal part to 0.01
                nextInput = (float)Math.Floor(nextInput) + 1.01f;

                // Again round to two decimal places
                nextInput = (float)Math.Round(nextInput, 2);
            }

            return nextInput;
        }


        private void inputsPerCardIn_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(inputsPerCardIn.Text, out int value))
            {
                inputsPerCard = value;
                inputsPerCardIn.Text = value.ToString();
            }
            else
            {
                inputsPerCardIn.Text = "";
            }
        }

        private void outputsPerCardIn_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(outputsPerCardIn.Text, out int value))
            {
                outputsPerCard = value;
                outputsPerCardIn.Text = value.ToString();
            }
            else
            {
                outputsPerCardIn.Text = "";
            }
        }

        private void analogsPerCardIn_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(analogsPerCardIn.Text, out int value))
            {
                analogsPerCard = value;
                analogsPerCardIn.Text = value.ToString();
            }
            else
            {
                analogsPerCardIn.Text = "";
            }
        }

        private void PropertyEditor_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            var dataGrid = (DataGrid)sender;
            if (dataGrid == null) return;

            var dataGridRow = FindDataGridRow(e.OriginalSource as DependencyObject);
            if (dataGridRow == null) return;

            if (dataGridRow.DataContext is PropertyNameValue<object> selectedProperty)
            {
                string propertyName = selectedProperty.Name;

                PropertyInfo propertyToUpdate = _currentObject?.GetType().GetProperty(propertyName);
                if (propertyToUpdate == null)
                {
                    // Handle the case when the property doesn't exist on the object
                    return;
                }

                propertyToUpdate.SetValue(_currentObject, "");
                selectedProperty.Value = null;

                if (inputProperties.Contains(propertyName))
                {
                    nextInput -= 0.01f;
                    nextInputIn.Text = nextInput.ToString();
                }
                else if (outputProperties.Contains(propertyName))
                {
                    nextOutput -= 0.01f;
                    nextOutputIn.Text = nextOutput.ToString();
                }
                else if (analogProperties.Contains(propertyName))
                {
                    nextAnalog -= 0.01f;
                    nextAnalogIn.Text = nextAnalog.ToString();
                }
            }
        }

        // Helper method to find the DataGridRow containing the specified DependencyObject
        private static DataGridRow FindDataGridRow(DependencyObject source)
        {
            while (source != null && !(source is DataGridRow))
            {
                source = VisualTreeHelper.GetParent(source);
            }

            return source as DataGridRow;
        }

        private void EqType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EqType.SelectedItem != null)
            {
                if (_currentObject is Conv convObject)
                {
                    convObject.SetType(EqType.SelectedItem.ToString());
                }
                else if (_currentObject is LegTwinMtr legObject)
                {
                    legObject.SetType(EqType.SelectedItem.ToString());
                }
                else if (_currentObject is GateOC gate)
                {
                    gate.SetType(EqType.SelectedItem.ToString());
                }
                else if (_currentObject is GateOC4Lmt gate1)
                {
                    gate1.SetType(EqType.SelectedItem.ToString());
                }
                else if (_currentObject is GatePct gate2)
                {
                    gate2.SetType(EqType.SelectedItem.ToString());
                }
                else if (_currentObject is Fan fan)
                {
                    fan.SetType(EqType.SelectedItem.ToString());
                }
                else if (_currentObject is Tank tank)
                {
                    tank.SetType(EqType.SelectedItem.ToString());
                }
            }
        }

        public static explicit operator Main_Layout(bool v)
        {
            throw new NotImplementedException();
        }

        private void nextInputIn_LostFocus(object sender, RoutedEventArgs e)
        {
            if (float.TryParse(nextInputIn.Text, out float value))
            {
                nextInput = value;
            }
            else
            {
                nextInputIn.Text = "";
            }
        }
        private void nextOutputIn_LostFocus(object sender, RoutedEventArgs e)
        {
            if (float.TryParse(nextOutputIn.Text, out float value))
            {
                nextOutput = value;
            }
            else
            {
                nextOutputIn.Text = "";
            }
        }

        private void nextAnalogIn_LostFocus(object sender, RoutedEventArgs e)
        {
            if (float.TryParse(nextAnalogIn.Text, out float value))
            {
                nextAnalog = value;
            }
            else
            {
                nextAnalogIn.Text = "";
            }
        }

        private void DrawBezierCurveBetweenParents(ParentControl fromParent, ParentControl toParent)
        {
            Ellipse leftNode = fromParent.RightNode;
            Ellipse rightNode = toParent.LeftNode;
            Point leftPoint = findCenter(leftNode);
            // Paths need adusted when called from here. Not sure why
            //leftPoint.X += 100 + (fromParent.TagName.Length*5);
            //leftPoint.Y += 9;
            Point rightPoint = findCenter(rightNode);
            //rightPoint.X += 6;
            //rightPoint.Y += 9;


            // Define control points
            Point controlPoint1 = new Point(leftPoint.X + (rightPoint.X - leftPoint.X) * 0.5, leftPoint.Y);
            Point controlPoint2 = new Point(leftPoint.X + (rightPoint.X - leftPoint.X) * 0.5, rightPoint.Y);

            // Create a PathFigure with the start point
            PathFigure pathFigure = new PathFigure
            {
                StartPoint = leftPoint,
                IsClosed = false
            };

            // Create a BezierSegment with the control points and end point
            BezierSegment bezierSegment = new BezierSegment
            {
                Point1 = controlPoint1,
                Point2 = controlPoint2,
                Point3 = rightPoint
            };

            // Add the BezierSegment to the PathFigure
            pathFigure.Segments.Add(bezierSegment);

            // Create a PathGeometry and add the PathFigure to it
            PathGeometry pathGeometry = new PathGeometry();
            pathGeometry.Figures.Add(pathFigure);

            // Assign the PathGeometry to the Path element
            path = new Path
            {
                Data = pathGeometry,
                Stroke = new SolidColorBrush(Windows.UI.Colors.Black),
                StrokeThickness = 2
            };

            canvasControl.Children.Add(path);

            //Add path to conv list
            fromParent.RightConnections.Add(path);
            toParent.LeftConnections.Add(path);
        }

        public void ReDrawAllPaths()
        {
            foreach (var child in canvasControl.Children)
            {
                if (child is ParentControl parentControl)
                {
                    foreach (int flowsTo in parentControl.FlowsTo)
                    {
                        ParentControl rightParent = GetControlById(flowsTo);
                        DrawBezierCurveBetweenParents(parentControl, rightParent);
                    }
                }
            }
        }

        public ParentControl GetControlById(int id)
        {
            foreach (var child in canvasControl.Children)
            {
                if (child is ParentControl parentControl && parentControl.Id == id)
                {
                    return parentControl;
                }
            }
            return null; // return null if no match is found
        }

        private void canvasControl_RightTapped(object sender, RightTappedRoutedEventArgs e)
        {
            // Removes a path from the canvas if the right clicked element was a path 
            // Also removes it from the connected parents' properties

            var element = e.OriginalSource as FrameworkElement;

            if (element is Path path)
            {
                Canvas canvas = sender as Canvas;
                List<ParentControl> leftParents = new List<ParentControl>();
                List<ParentControl> rightParents = new List<ParentControl>();

                foreach (var child in canvas.Children)
                {
                    if (child is ParentControl parent)
                    {
                        foreach (Path rightPath in parent.RightConnections)
                        {
                            if (ReferenceEquals(rightPath, path))
                            {
                                leftParents.Add(parent);
                            }
                        }
                        foreach (Path leftPath in parent.LeftConnections)
                        {
                            if (ReferenceEquals(leftPath, path))
                            {
                                rightParents.Add(parent);
                            }
                        }
                    }
                }

                foreach (ParentControl leftParent in leftParents)
                {
                    leftParent.RightConnections.Remove(path);
                }

                foreach (ParentControl rightParent in rightParents)
                {
                    rightParent.LeftConnections.Remove(path);
                    foreach (ParentControl leftParent in leftParents)
                    {
                        leftParent.FlowsTo.Remove(rightParent.Id);
                    }
                }

                canvas.Children.Remove(element);
            }
        }
        private void PropertyEditor_PreviewKeyDown(object sender, KeyRoutedEventArgs e)
        {
            // Prevent the Enter key from selecting the next cell in Property Editor
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                e.Handled = true;
            }
        }

        // GetPath removed: it duplicated the leg Inlk calculation already done
        // (more completely) by Paths.xaml.cs, which is the authoritative source.
        // The only external caller (Equipment.xaml.cs) has been updated to stop
        // calling it. ReplaceFirstOccurrence below is left in place as a general
        // utility, though nothing in this file calls it anymore either.
        public string ReplaceFirstOccurrence(string input, string search, string replace)
        {
            int pos = input.IndexOf(search);
            if (pos < 0)
            {
                return input;
            }
            return input.Substring(0, pos) + replace + input.Substring(pos + search.Length);
        }
        public async Task<string> GetOptionsFromParent(ICustomControl customControl)
        {
            string result = "";

            Type objectType = customControl.GetType();
            PropertyInfo[] properties = objectType.GetProperties();
            string tagName = null;
            string tagProperty = (string)properties.FirstOrDefault(p => p.Name == "TagName").GetValue(customControl);
            if (!String.IsNullOrEmpty(tagProperty))
            {
                tagName = tagProperty;
            }
            else
            {
                var dialog = new ContentDialog()
                {
                    Title = "Error",
                    Content = "Blocks are missing tag names",
                    CloseButtonText = "Ok"
                };

                await dialog.ShowAsync();
                return "";
            }

            foreach (PropertyInfo property in properties)
            {
                object value = property.GetValue(customControl);

                if (value != null)
                {
                    string strValue = value.ToString();

                    if (!string.IsNullOrEmpty(strValue))
                    {
                        string propertyName = property.Name;

                        switch (propertyName)
                        {
                            case "PlgL":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblPlgL := TRUE;\n";
                                break;
                            case "SlkChnL":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblSlkChnL := TRUE;\n";
                                break;
                            case "BrAux":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblBrAux := TRUE;\n";
                                break;
                            case "BrTrp":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblBrTrp := TRUE;\n";
                                break;
                            case "LocStpPb":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblLocStp := TRUE;\n";
                                break;
                            case "MtrL":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblMtrL := TRUE;\n";
                                break;
                            case "OLdTrp":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblOLdTrp := TRUE;\n";
                                break;
                            case "Slo10":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblSlo10 := TRUE;\n";
                                break;
                            case "Slo20":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblSlo20 := TRUE;\n";
                                break;
                            case "Spd":
                                result += $"GVL.{prefix}{ tagName}.Options.EnblPctSpd := TRUE;\n";
                                break;
                        }
                    }
                }

            }

            return result;
        }
        private bool IsElementSelectedByRectangle(UIElement element, Rectangle selectionRectangle)
        {
            GeneralTransform itemTransform = element.TransformToVisual(canvasControl);
            Rect itemRect = itemTransform.TransformBounds(new Rect(new Point(0, 0), new Size(element.DesiredSize.Width, element.DesiredSize.Height)));

            GeneralTransform selectionTransform = selectionRectangle.TransformToVisual(canvasControl);
            Rect selectionRect = selectionTransform.TransformBounds(new Rect(new Point(0, 0), new Size(selectionRectangle.Width, selectionRectangle.Height)));

            itemRect.Intersect(selectionRect);

            return !itemRect.IsEmpty;
        }


    }
}
