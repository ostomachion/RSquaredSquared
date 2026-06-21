using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace RSquaredSquared;

public partial class Form1 : Form
{
    private const int DefaultXyResolution = 25;
    private const int DefaultWzResolution = 25;
    private const double BaseViewExtent = 1D;
    private const double ZoomFactor = 1.12D;
    private const double DefaultZoom = 0.64D;
    private const double MinZoom = 0.35D;
    private const double MaxZoom = 6D;
    private const double SliceTolerance = 1E-9D;
    private const double AutoRotationTargetBlend = 0.22D;
    private const double AutoRotationAngleChangeSpeed = 0.55D;
    private const double AutoRotationAxisDriftSpeed = 0.75D;
    private readonly Stopwatch _animationClock = Stopwatch.StartNew();
    private readonly double[] _angles = new double[6];
    private readonly ShapeDefinition[] _shapes;
    private readonly System.Windows.Forms.Timer _animationTimer;
    private readonly Random _random = new();
    private readonly double[] _autoRotationPhases = new double[6];
    private readonly double[] _autoRotationBaseAngles = new double[6];
    private readonly double[] _autoRotationTargetAngles = new double[6];
    private Matrix4D _orientation = Matrix4D.Identity;
    private Matrix4D _inverseOrientation = Matrix4D.Identity;
    private long _lastAnimationTick;
    private Point _lastDragPoint;
    private bool _isDragging;
    private ShapeDefinition? _currentShape;
    private Vector4D _pan = Vector4D.Zero;
    private double _zoom = 1D;
    private Color _crosshairColor1 = Color.White;
    private Color _crosshairColor2 = Color.White;

    public Form1()
    {
        InitializeComponent();
        _xyResolutionUpDown.Value = DefaultXyResolution;
        _wzResolutionUpDown.Value = DefaultWzResolution;

        _shapes = [.. ShapeCatalog.CreateDefaultShapes()];
        _animationTimer = new System.Windows.Forms.Timer { Interval = 16 };
        _animationTimer.Tick += AnimationTimer_Tick;

        ApplyUiText();
        ConfigureActionButtons();
        InitializeShapeChooser();
        ResetView(seedAutoRotation: true);

        Shown += Form1_Shown;
        _animationTimer.Start();
    }

    private enum RotationPlane
    {
        XY,
        XZ,
        XW,
        YZ,
        YW,
        ZW,
    }

    private enum ViewerAction
    {
        RotateXYPositive,
        RotateXYNegative,
        RotateXZPositive,
        RotateXZNegative,
        RotateXWPositive,
        RotateXWNegative,
        RotateYZPositive,
        RotateYZNegative,
        RotateYWPositive,
        RotateYWNegative,
        RotateZWPositive,
        RotateZWNegative,
        PanXNegative,
        PanXPositive,
        PanYPositive,
        PanYNegative,
        PanZPositive,
        PanZNegative,
        PanWNegative,
        PanWPositive,
        ZoomIn,
        ZoomOut,
        ResetOrientationFront,
        ResetOrientationIsometric,
        ResetView,
    }

    private double ViewExtent => BaseViewExtent / _zoom;

    private int CurrentXyResolution => Decimal.ToInt32(_xyResolutionUpDown.Value);

    private int CurrentWzResolution => Decimal.ToInt32(_wzResolutionUpDown.Value);

    private void ApplyUiText()
    {
        Text = Strings.AppTitle;
        _shapeLabel.Text = Strings.ShapeLabel;
        _autoRotateCheckBox.Text = Strings.AutoRotateLabel;
        _rotationStepLabel.Text = Strings.RotationStepLabel;
        _xyResolutionLabel.Text = Strings.XyResolutionLabel;
        _wzResolutionLabel.Text = Strings.WzResolutionLabel;
        _statusGroupBox.Text = Strings.StatusGroupTitle;
        _keyboardGroupBox.Text = Strings.KeyboardGroupTitle;
        _controlsLabel.Text = Strings.KeyboardHelpText;
        _viewerCanvas.AccessibleName = Strings.ViewerAccessibleName;
        _viewerCanvas.AccessibleDescription = Strings.ViewerAccessibleDescription;
        _viewerCanvas2.AccessibleName = Strings.ViewerAccessibleName;
        _viewerCanvas2.AccessibleDescription = Strings.ViewerAccessibleDescription;
        _shapeComboBox.AccessibleName = Strings.ShapeComboAccessibleName;
        _shapeComboBox.AccessibleDescription = Strings.ShapeComboAccessibleDescription;
        _autoRotateCheckBox.AccessibleName = Strings.AutoRotateAccessibleName;
        _autoRotateCheckBox.AccessibleDescription = Strings.AutoRotateAccessibleDescription;
        _rotationStepUpDown.AccessibleName = Strings.RotationStepAccessibleName;
        _rotationStepUpDown.AccessibleDescription = Strings.RotationStepAccessibleDescription;
        _xyResolutionUpDown.AccessibleName = Strings.XyResolutionAccessibleName;
        _xyResolutionUpDown.AccessibleDescription = Strings.XyResolutionAccessibleDescription;
        _wzResolutionUpDown.AccessibleName = Strings.WzResolutionAccessibleName;
        _wzResolutionUpDown.AccessibleDescription = Strings.WzResolutionAccessibleDescription;
    }

    private void ConfigureActionButtons()
    {
    }

    private static void ConfigureActionButton(Button button, string text, ViewerAction action)
    {
        ArgumentNullException.ThrowIfNull(button);

        button.Text = text;
        button.Tag = action;
        button.AccessibleName = text;
        button.AccessibleDescription = text;
    }

    private void InitializeShapeChooser()
    {
        _shapeComboBox.DisplayMember = nameof(ShapeDefinition.DisplayName);
        _shapeComboBox.DataSource = _shapes;
        _shapeComboBox.SelectedIndex = 0;
        _currentShape = _shapes[0];
        _autoRotateCheckBox.Checked = true;
        UpdateStateLabel();
    }

    private void Form1_Shown(object? sender, EventArgs e)
    {
        UpdateViewerCanvasBounds();
        _viewerCanvas.Focus();
    }

    private void ViewerHostPanel_Resize(object? sender, EventArgs e)
    {
        UpdateViewerCanvasBounds();
    }

    private void UpdateViewerCanvasBounds()
    {
        int availableWidth = _viewerHostPanel.ClientSize.Width;
        int availableHeight = _viewerHostPanel.ClientSize.Height;

        if (availableWidth <= 0 || availableHeight <= 0)
        {
            return;
        }

        int spacing = 12;
        int canvasWidth = (availableWidth - spacing) / 2;
        int canvasHeight = Math.Min(canvasWidth, availableHeight);

        _viewerCanvas.Size = new Size(canvasHeight, canvasHeight);
        _viewerCanvas.Location = new Point(
            (canvasWidth - canvasHeight) / 2,
            (availableHeight - canvasHeight) / 2);

        _viewerCanvas2.Size = new Size(canvasHeight, canvasHeight);
        _viewerCanvas2.Location = new Point(
            canvasWidth + spacing + ((canvasWidth - canvasHeight) / 2),
            (availableHeight - canvasHeight) / 2);
    }

    private void ShapeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _currentShape = _shapeComboBox.SelectedItem as ShapeDefinition;
        UpdateStateLabel();
        _viewerCanvas.Invalidate();
        _viewerCanvas2.Invalidate();
    }

    private void AutoRotateCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        UpdateStateLabel();
        _viewerCanvas.Invalidate();
        _viewerCanvas2.Invalidate();
    }

    private void RotationSettingChanged(object? sender, EventArgs e)
    {
        UpdateStateLabel();
    }

    private void ResolutionUpDown_ValueChanged(object? sender, EventArgs e)
    {
        UpdateStateLabel();
        _viewerCanvas.Invalidate();
        _viewerCanvas2.Invalidate();
    }

    private void ActionButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.Tag is not ViewerAction action)
        {
            return;
        }

        ExecuteAction(action);
        _viewerCanvas.Focus();
    }

    private void ViewerCanvas_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!TryHandleViewerKey(e.KeyCode, e.Modifiers))
        {
            return;
        }

        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void ViewerCanvas_MouseWheel(object? sender, MouseEventArgs e)
    {
        bool shiftPressed = (ModifierKeys & Keys.Shift) == Keys.Shift;
        ViewerAction action = e.Delta >= 0
            ? (shiftPressed ? ViewerAction.RotateXYPositive : ViewerAction.RotateZWNegative)
            : (shiftPressed ? ViewerAction.RotateXYNegative : ViewerAction.RotateZWPositive);
        ExecuteAction(action);
    }

    private void ViewerCanvas_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
        {
            return;
        }

        _lastDragPoint = e.Location;
        _isDragging = true;
        _viewerCanvas.Focus();
    }

    private void ViewerCanvas_MouseMove(object? sender, MouseEventArgs e)
    {
        if (!_isDragging)
        {
            return;
        }

        int deltaX = e.Location.X - _lastDragPoint.X;
        int deltaY = e.Location.Y - _lastDragPoint.Y;

        if (deltaX == 0 && deltaY == 0)
        {
            return;
        }

        bool shiftPressed = (ModifierKeys & Keys.Shift) == Keys.Shift;
        ExecuteDragRotation(deltaX, deltaY, shiftPressed);
        _lastDragPoint = e.Location;
    }

    private void ViewerCanvas_MouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _isDragging = false;
        }
    }

    private void ViewerCanvas_MouseLeave(object? sender, EventArgs e)
    {
        _isDragging = false;
    }

    private void AnimationTimer_Tick(object? sender, EventArgs e)
    {
        long currentTick = _animationClock.ElapsedTicks;

        if (_lastAnimationTick == 0)
        {
            _lastAnimationTick = currentTick;
            return;
        }

        double elapsedSeconds = (currentTick - _lastAnimationTick) / (double)Stopwatch.Frequency;
        _lastAnimationTick = currentTick;

        _crosshairColor1 = Color.FromArgb(
            _random.Next(256),
            _random.Next(256),
            _random.Next(256));

        _crosshairColor2 = Color.FromArgb(
            _random.Next(256),
            _random.Next(256),
            _random.Next(256));

        if (!_autoRotateCheckBox.Checked)
        {
            _viewerCanvas.Invalidate();
            _viewerCanvas2.Invalidate();
            return;
        }

        UpdateAutoRotation(elapsedSeconds);
        UpdateStateLabel();
        _viewerCanvas.Invalidate();
        _viewerCanvas2.Invalidate();
    }

    private bool TryHandleViewerKey(Keys keyCode, Keys modifiers)
    {
        bool shiftPressed = (modifiers & Keys.Shift) == Keys.Shift;
        ViewerAction? action = (keyCode, shiftPressed) switch
        {
            (Keys.Q, false) => ViewerAction.RotateZWNegative,
            (Keys.E, false) => ViewerAction.RotateZWPositive,
            (Keys.A, false) => ViewerAction.RotateXWNegative,
            (Keys.D, false) => ViewerAction.RotateXWPositive,
            (Keys.W, false) => ViewerAction.RotateYZNegative,
            (Keys.S, false) => ViewerAction.RotateYZPositive,
            (Keys.S, true) => ViewerAction.RotateXZNegative,
            (Keys.W, true) => ViewerAction.RotateXZPositive,
            (Keys.Q, true) => ViewerAction.RotateXYPositive,
            (Keys.E, true) => ViewerAction.RotateXYNegative,
            (Keys.D, true) => ViewerAction.RotateYWNegative,
            (Keys.A, true) => ViewerAction.RotateYWPositive,
            (Keys.Left, false) => ViewerAction.PanWNegative,
            (Keys.Right, false) => ViewerAction.PanWPositive,
            (Keys.Up, false) => ViewerAction.PanZPositive,
            (Keys.Down, false) => ViewerAction.PanZNegative,
            (Keys.Left, true) => ViewerAction.PanXNegative,
            (Keys.Right, true) => ViewerAction.PanXPositive,
            (Keys.Up, true) => ViewerAction.PanYPositive,
            (Keys.Down, true) => ViewerAction.PanYNegative,
            (Keys.PageUp, _) => ViewerAction.PanZPositive,
            (Keys.PageDown, _) => ViewerAction.PanZNegative,
            (Keys.Home, _) => ViewerAction.PanWNegative,
            (Keys.End, _) => ViewerAction.PanWPositive,
            (Keys.Oemplus, _) or (Keys.Add, _) => ViewerAction.ZoomIn,
            (Keys.OemMinus, _) or (Keys.Subtract, _) => ViewerAction.ZoomOut,
            (Keys.D0, _) or (Keys.NumPad0, _) => ViewerAction.ResetView,
            (Keys.D1, _) or (Keys.NumPad1, _) => ViewerAction.ResetOrientationFront,
            (Keys.D2, _) or (Keys.NumPad2, _) => ViewerAction.ResetOrientationIsometric,
            _ => null,
        };

        if (action is null)
        {
            return false;
        }

        return ExecuteAction(action.Value);
    }

    private bool ExecuteAction(ViewerAction action)
    {
        bool handled = action switch
        {
            ViewerAction.RotateXYPositive => ApplyRotationInput(RotationPlane.XY, +1),
            ViewerAction.RotateXYNegative => ApplyRotationInput(RotationPlane.XY, -1),
            ViewerAction.RotateXZPositive => ApplyRotationInput(RotationPlane.XZ, +1),
            ViewerAction.RotateXZNegative => ApplyRotationInput(RotationPlane.XZ, -1),
            ViewerAction.RotateXWPositive => ApplyRotationInput(RotationPlane.XW, +1),
            ViewerAction.RotateXWNegative => ApplyRotationInput(RotationPlane.XW, -1),
            ViewerAction.RotateYZPositive => ApplyRotationInput(RotationPlane.YZ, +1),
            ViewerAction.RotateYZNegative => ApplyRotationInput(RotationPlane.YZ, -1),
            ViewerAction.RotateYWPositive => ApplyRotationInput(RotationPlane.YW, +1),
            ViewerAction.RotateYWNegative => ApplyRotationInput(RotationPlane.YW, -1),
            ViewerAction.RotateZWPositive => ApplyRotationInput(RotationPlane.ZW, +1),
            ViewerAction.RotateZWNegative => ApplyRotationInput(RotationPlane.ZW, -1),
            ViewerAction.PanXNegative => PanBy(-1D, 0D, 0D, 0D),
            ViewerAction.PanXPositive => PanBy(+1D, 0D, 0D, 0D),
            ViewerAction.PanYPositive => PanBy(0D, +1D, 0D, 0D),
            ViewerAction.PanYNegative => PanBy(0D, -1D, 0D, 0D),
            ViewerAction.PanZPositive => PanBy(0D, 0D, +1D, 0D),
            ViewerAction.PanZNegative => PanBy(0D, 0D, -1D, 0D),
            ViewerAction.PanWNegative => PanBy(0D, 0D, 0D, -1D),
            ViewerAction.PanWPositive => PanBy(0D, 0D, 0D, +1D),
            ViewerAction.ZoomIn => AdjustZoom(ZoomFactor),
            ViewerAction.ZoomOut => AdjustZoom(1D / ZoomFactor),
            ViewerAction.ResetOrientationFront => ResetOrientation(OrientationPreset.Front),
            ViewerAction.ResetOrientationIsometric => ResetOrientation(OrientationPreset.Isometric),
            ViewerAction.ResetView => ResetView(seedAutoRotation: _autoRotateCheckBox.Checked),
            _ => false,
        };

        if (!handled)
        {
            return false;
        }

        UpdateStateLabel();
        _viewerCanvas.Invalidate();
        _viewerCanvas2.Invalidate();
        return true;
    }

    private void ExecuteDragRotation(int deltaX, int deltaY, bool shiftPressed)
    {
        foreach (ViewerAction action in GetDragActions(deltaX, deltaY, shiftPressed))
        {
            ExecuteAction(action);
        }
    }

    private static IEnumerable<ViewerAction> GetDragActions(int deltaX, int deltaY, bool shiftPressed)
    {
        const int threshold = 6;
        int horizontalSteps = Math.Abs(deltaX) / threshold;
        int verticalSteps = Math.Abs(deltaY) / threshold;

        ViewerAction? horizontalAction = deltaX switch
        {
            > 0 => shiftPressed ? ViewerAction.RotateYWNegative : ViewerAction.RotateXWPositive,
            < 0 => shiftPressed ? ViewerAction.RotateYWPositive : ViewerAction.RotateXWNegative,
            _ => null,
        };

        ViewerAction? verticalAction = deltaY switch
        {
            > 0 => shiftPressed ? ViewerAction.RotateXZNegative : ViewerAction.RotateYZPositive,
            < 0 => shiftPressed ? ViewerAction.RotateXZPositive : ViewerAction.RotateYZNegative,
            _ => null,
        };

        if (horizontalAction is not null)
        {
            for (int index = 0; index < horizontalSteps; index++)
            {
                yield return horizontalAction.Value;
            }
        }

        if (verticalAction is not null)
        {
            for (int index = 0; index < verticalSteps; index++)
            {
                yield return verticalAction.Value;
            }
        }
    }

    private bool ApplyRotationInput(RotationPlane plane, int direction)
    {
        double delta = DegreesToRadians((double)_rotationStepUpDown.Value);

        if (_autoRotateCheckBox.Checked)
        {
            return false;
        }

        ApplyRotationDelta(plane, delta * direction);
        return true;
    }

    private void UpdateAutoRotation(double elapsedSeconds)
    {
        for (int index = 0; index < _autoRotationPhases.Length; index++)
        {
            _autoRotationPhases[index] += elapsedSeconds * (AutoRotationAxisDriftSpeed + (index * 0.07D));

            if (_autoRotationPhases[index] >= 1D)
            {
                _autoRotationPhases[index] -= 1D;
                _autoRotationBaseAngles[index] = _autoRotationTargetAngles[index];
                _autoRotationTargetAngles[index] = (_random.NextDouble() - 0.5D) * (Math.PI * 2D * AutoRotationTargetBlend);
            }

            double smoothStep = SmoothStep(_autoRotationPhases[index]);
            double angleDelta = (_autoRotationBaseAngles[index] + ((_autoRotationTargetAngles[index] - _autoRotationBaseAngles[index]) * smoothStep))
                * AutoRotationAngleChangeSpeed
                * elapsedSeconds;

            ApplyRotationDelta((RotationPlane)index, angleDelta);
        }
    }

    private void ApplyRotationDelta(RotationPlane plane, double angle)
    {
        if (angle == 0D)
        {
            return;
        }

        (int axisA, int axisB) = GetPlaneAxes(plane);
        Matrix4D deltaRotation = Matrix4D.CreatePlaneRotation(axisA, axisB, angle);
        _orientation = deltaRotation.Multiply(_orientation);
        _inverseOrientation = _orientation.Transpose();
        _angles[(int)plane] = NormalizeAngle(_angles[(int)plane] + angle);
    }

    private bool PanBy(double deltaX, double deltaY, double deltaZ, double deltaW)
    {
        double panStep = ViewExtent * 0.15D;
        _pan = _pan + new Vector4D(deltaX * panStep, deltaY * panStep, deltaZ * panStep, deltaW * panStep);
        return true;
    }

    private bool AdjustZoom(double factor)
    {
        _zoom = Math.Clamp(_zoom * factor, MinZoom, MaxZoom);
        return true;
    }

    private bool ResetView(bool seedAutoRotation)
    {
        Array.Clear(_angles);
        _orientation = Matrix4D.Identity;
        _inverseOrientation = Matrix4D.Identity;
        _pan = Vector4D.Zero;
        _zoom = DefaultZoom;

        if (seedAutoRotation)
        {
            ResetAutoRotationState();
        }

        return true;
    }

    private bool ResetOrientation(OrientationPreset preset)
    {
        Array.Clear(_angles);
        _orientation = Matrix4D.Identity;
        _inverseOrientation = Matrix4D.Identity;

        switch (preset)
        {
            case OrientationPreset.Front:
                break;
            case OrientationPreset.Isometric:
                ApplyRotationDelta(RotationPlane.XY, DegreesToRadians(22D));
                ApplyRotationDelta(RotationPlane.XZ, DegreesToRadians(18D));
                ApplyRotationDelta(RotationPlane.XW, DegreesToRadians(-14D));
                ApplyRotationDelta(RotationPlane.YZ, DegreesToRadians(26D));
                ApplyRotationDelta(RotationPlane.YW, DegreesToRadians(17D));
                ApplyRotationDelta(RotationPlane.ZW, DegreesToRadians(12D));
                break;
            default:
                return false;
        }

        return true;
    }

    private void ResetAutoRotationState()
    {
        Array.Clear(_autoRotationPhases);
        Array.Clear(_autoRotationBaseAngles);

        for (int index = 0; index < _autoRotationTargetAngles.Length; index++)
        {
            _autoRotationTargetAngles[index] = (_random.NextDouble() - 0.5D) * (Math.PI / 3D);
            _autoRotationPhases[index] = _random.NextDouble();
        }
    }

    private void UpdateStateLabel()
    {
        string autoState = _autoRotateCheckBox.Checked ? Strings.AutoStateOn : Strings.AutoStateOff;
        string shapeName = _currentShape?.DisplayName ?? string.Empty;
        _statusSummaryLabel.Text = string.Format(
            CultureInfo.CurrentCulture,
            Strings.StatusSummaryFormat,
            shapeName,
            _rotationStepUpDown.Value,
            CurrentXyResolution,
            CurrentWzResolution,
            autoState);
        string stateLine = string.Format(
            CultureInfo.CurrentCulture,
            Strings.StateFormat,
            _zoom,
            _pan.X,
            _pan.Y,
            _pan.Z,
            _pan.W,
            autoState);
        string rotationLine = string.Format(
            CultureInfo.CurrentCulture,
            Strings.RotationFormat,
            RadiansToDegrees(_angles[(int)RotationPlane.XY]),
            RadiansToDegrees(_angles[(int)RotationPlane.XZ]),
            RadiansToDegrees(_angles[(int)RotationPlane.XW]),
            RadiansToDegrees(_angles[(int)RotationPlane.YZ]),
            RadiansToDegrees(_angles[(int)RotationPlane.YW]),
            RadiansToDegrees(_angles[(int)RotationPlane.ZW]));

        _stateLabel.Text = $"{stateLine}{Environment.NewLine}{rotationLine}";
    }

    private void ViewerCanvas_Paint(object? sender, PaintEventArgs e)
    {
        DrawSliceGrid(e.Graphics, _viewerCanvas.ClientRectangle, SliceMode.XYonWZ);
    }

    private void ViewerCanvas2_Paint(object? sender, PaintEventArgs e)
    {
        DrawSliceGrid(e.Graphics, _viewerCanvas2.ClientRectangle, SliceMode.WZonXY);
    }

    private enum SliceMode
    {
        XYonWZ,
        WZonXY,
    }

    private void DrawSliceGrid(Graphics graphics, Rectangle availableBounds, SliceMode mode)
    {
        if (_currentShape is null)
        {
            return;
        }

        graphics.Clear(_viewerCanvas.BackColor);
        graphics.SmoothingMode = SmoothingMode.None;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;

        if (availableBounds.Width <= 0 || availableBounds.Height <= 0)
        {
            return;
        }

        int outerResolution;
        int innerResolution;

        if (mode == SliceMode.XYonWZ)
        {
            outerResolution = CurrentWzResolution;
            innerResolution = CurrentXyResolution;
        }
        else
        {
            outerResolution = CurrentXyResolution;
            innerResolution = CurrentWzResolution;
        }

        double extent = ViewExtent;

        using SolidBrush contentBackgroundBrush = new(Color.FromArgb(10, 13, 20));
        using SolidBrush fillBrush = new(Color.FromArgb(90, 186, 255));

        for (int row = 0; row < outerResolution; row++)
        {
            for (int column = 0; column < outerResolution; column++)
            {
                Rectangle tileBounds = GetPartitionBounds(availableBounds, row, column, outerResolution);

                if (mode == SliceMode.XYonWZ)
                {
                    double zSlice = SampleAtCellCenter(row, extent, -extent, outerResolution);
                    double wSlice = SampleAtCellCenter(column, -extent, extent, outerResolution);

                    DrawSliceTileXYonWZ(
                        graphics,
                        tileBounds,
                        zSlice,
                        wSlice,
                        extent,
                        innerResolution,
                        contentBackgroundBrush,
                        fillBrush,
                        _currentShape,
                        mode);
                }
                else
                {
                    double ySlice = SampleAtCellCenter(row, extent, -extent, outerResolution);
                    double xSlice = SampleAtCellCenter(column, -extent, extent, outerResolution);

                    DrawSliceTileWZonXY(
                        graphics,
                        tileBounds,
                        xSlice,
                        ySlice,
                        extent,
                        innerResolution,
                        contentBackgroundBrush,
                        fillBrush,
                        _currentShape,
                        mode);
                }
            }
        }

        DrawCrosshair(graphics, availableBounds);
    }

    private void DrawCrosshair(Graphics graphics, Rectangle bounds)
    {
        int centerX = bounds.Left + (bounds.Width / 2);
        int centerY = bounds.Top + (bounds.Height / 2);
        int leftQuarter = bounds.Left + (bounds.Width / 4);
        int rightQuarter = bounds.Left + (3 * bounds.Width / 4);
        int topQuarter = bounds.Top + (bounds.Height / 4);
        int bottomQuarter = bounds.Top + (3 * bounds.Height / 4);

        int smallCrossSize = 10;
        int smallCrossBlack = 4;
        int smallCrossWhite = 3;

        DrawCrossAtGridPosition(graphics, bounds.Left, bounds.Top, 0, 0, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, leftQuarter, bounds.Top, 1, 0, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, centerX, bounds.Top, 2, 0, 14, 6, 4);
        DrawCrossAtGridPosition(graphics, rightQuarter, bounds.Top, 3, 0, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, bounds.Right, bounds.Top, 4, 0, smallCrossSize, smallCrossBlack, smallCrossWhite);

        DrawCrossAtGridPosition(graphics, bounds.Left, topQuarter, 0, 1, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, leftQuarter, topQuarter, 1, 1, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, centerX, topQuarter, 2, 1, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, rightQuarter, topQuarter, 3, 1, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, bounds.Right, topQuarter, 4, 1, smallCrossSize, smallCrossBlack, smallCrossWhite);

        DrawCrossAtGridPosition(graphics, bounds.Left, centerY, 0, 2, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, leftQuarter, centerY, 1, 2, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, centerX, centerY, 2, 2, 14, 6, 4);
        DrawCrossAtGridPosition(graphics, rightQuarter, centerY, 3, 2, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, bounds.Right, centerY, 4, 2, smallCrossSize, smallCrossBlack, smallCrossWhite);

        DrawCrossAtGridPosition(graphics, bounds.Left, bottomQuarter, 0, 3, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, leftQuarter, bottomQuarter, 1, 3, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, centerX, bottomQuarter, 2, 3, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, rightQuarter, bottomQuarter, 3, 3, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, bounds.Right, bottomQuarter, 4, 3, smallCrossSize, smallCrossBlack, smallCrossWhite);

        DrawCrossAtGridPosition(graphics, bounds.Left, bounds.Bottom, 0, 4, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, leftQuarter, bounds.Bottom, 1, 4, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, centerX, bounds.Bottom, 2, 4, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, rightQuarter, bounds.Bottom, 3, 4, smallCrossSize, smallCrossBlack, smallCrossWhite);
        DrawCrossAtGridPosition(graphics, bounds.Right, bounds.Bottom, 4, 4, smallCrossSize, smallCrossBlack, smallCrossWhite);
    }

    private void DrawCrossAtGridPosition(Graphics graphics, int x, int y, int gridCol, int gridRow, int size, int blackWidth, int colorWidth)
    {
        Color crossColor = ((gridCol + gridRow) % 2 == 0) ? _crosshairColor1 : _crosshairColor2;
        DrawSingleCross(graphics, x, y, size, blackWidth, colorWidth, crossColor);
    }

    private void DrawSingleCross(Graphics graphics, int x, int y, int size, int blackWidth, int colorWidth, Color crossColor)
    {
        using Pen blackOutlinePen = new(Color.Black, blackWidth);
        using Pen colorCrossPen = new(crossColor, colorWidth);

        graphics.DrawLine(blackOutlinePen, x - size, y, x + size, y);
        graphics.DrawLine(blackOutlinePen, x, y - size, x, y + size);

        graphics.DrawLine(colorCrossPen, x - size, y, x + size, y);
        graphics.DrawLine(colorCrossPen, x, y - size, x, y + size);
    }

    private void DrawSliceTileXYonWZ(
        Graphics graphics,
        Rectangle tileBounds,
        double zSlice,
        double wSlice,
        double extent,
        int sampleResolution,
        Brush contentBackgroundBrush,
        SolidBrush fillBrush,
        ShapeDefinition shape,
        SliceMode mode)
    {
        Rectangle contentBounds = tileBounds;

        if (contentBounds.Width <= 0 || contentBounds.Height <= 0)
        {
            return;
        }

        graphics.FillRectangle(contentBackgroundBrush, contentBounds);

        for (int row = 0; row < sampleResolution; row++)
        {
            double y = SampleAtCellCenter(row, extent, -extent, sampleResolution);

            for (int column = 0; column < sampleResolution; column++)
            {
                double x = SampleAtCellCenter(column, -extent, extent, sampleResolution);
                Vector4D samplePoint = new(x, y, zSlice, wSlice);
                Vector4D objectPoint = TransformToObjectSpace(samplePoint);

                if (!shape.Contains(objectPoint))
                {
                    continue;
                }

                fillBrush.Color = GetPixelColor(samplePoint, mode);
                Rectangle cellBounds = GetPartitionBounds(contentBounds, row, column, sampleResolution);
                graphics.FillRectangle(fillBrush, cellBounds);
            }
        }
    }

    private void DrawSliceTileWZonXY(
        Graphics graphics,
        Rectangle tileBounds,
        double xSlice,
        double ySlice,
        double extent,
        int sampleResolution,
        Brush contentBackgroundBrush,
        SolidBrush fillBrush,
        ShapeDefinition shape,
        SliceMode mode)
    {
        Rectangle contentBounds = tileBounds;

        if (contentBounds.Width <= 0 || contentBounds.Height <= 0)
        {
            return;
        }

        graphics.FillRectangle(contentBackgroundBrush, contentBounds);

        for (int row = 0; row < sampleResolution; row++)
        {
            double z = SampleAtCellCenter(row, extent, -extent, sampleResolution);

            for (int column = 0; column < sampleResolution; column++)
            {
                double w = SampleAtCellCenter(column, -extent, extent, sampleResolution);
                Vector4D samplePoint = new(xSlice, ySlice, z, w);
                Vector4D objectPoint = TransformToObjectSpace(samplePoint);

                if (!shape.Contains(objectPoint))
                {
                    continue;
                }

                fillBrush.Color = GetPixelColor(samplePoint, mode);
                Rectangle cellBounds = GetPartitionBounds(contentBounds, row, column, sampleResolution);
                graphics.FillRectangle(fillBrush, cellBounds);
            }
        }
    }

    private static Rectangle GetPartitionBounds(Rectangle bounds, int row, int column, int count)
    {
        int left = bounds.Left + ((column * bounds.Width) / count);
        int right = bounds.Left + (((column + 1) * bounds.Width) / count);
        int top = bounds.Top + ((row * bounds.Height) / count);
        int bottom = bounds.Top + (((row + 1) * bounds.Height) / count);

        return Rectangle.FromLTRB(left, top, right, bottom);
    }

    private Color GetPixelColor(Vector4D samplePoint, SliceMode mode)
    {
        double projectedDistance;
        double angle;

        if (mode == SliceMode.XYonWZ)
        {
            projectedDistance = Math.Sqrt((samplePoint.X * samplePoint.X) + (samplePoint.Y * samplePoint.Y));
            angle = Math.Atan2(samplePoint.Y, samplePoint.X);
        }
        else
        {
            projectedDistance = Math.Sqrt((samplePoint.Z * samplePoint.Z) + (samplePoint.W * samplePoint.W));
            angle = Math.Atan2(samplePoint.W, samplePoint.Z);
        }

        if (projectedDistance <= 1E-9D)
        {
            return Color.White;
        }

        double lightness = GetProjectedLightness(projectedDistance);
        double chroma = GetProjectedChroma(projectedDistance);
        double hue = GetProjectedHueDegrees(angle);
        return OklchToSrgb(lightness, chroma, hue);
    }

    private static double GetProjectedLightness(double distance)
    {
        const double unitDistance = 1D;
        const double unitLightness = 0.7D;

        if (distance <= unitDistance)
        {
            double ratio = distance / unitDistance;
            double easedRatio = Math.Pow(ratio, 0.82D);
            return 1D - ((1D - unitLightness) * easedRatio);
        }

        return unitLightness * Math.Exp(-0.58D * (distance - unitDistance));
    }

    private static double GetProjectedChroma(double distance)
    {
        const double unitDistance = 1D;
        const double unitChroma = 0.2D;

        if (distance <= unitDistance)
        {
            double ratio = distance / unitDistance;
            return unitChroma * Math.Pow(ratio, 0.9D);
        }

        return unitChroma * Math.Exp(-0.72D * (distance - unitDistance));
    }

    private static double GetProjectedHueDegrees(double angleRadians)
    {
        double angle = angleRadians * (180D / Math.PI);

        if (angle < 0D)
        {
            angle += 360D;
        }

        return angle switch
        {
            <= 90D => Lerp(29D, 109D, angle / 90D),
            <= 180D => Lerp(109D, 142D, (angle - 90D) / 90D),
            <= 270D => Lerp(142D, 264D, (angle - 180D) / 90D),
            _ => LerpWrapped(264D, 29D, (angle - 270D) / 90D),
        };
    }

    private static Color OklchToSrgb(double lightness, double chroma, double hueDegrees)
    {
        lightness = Math.Clamp(lightness, 0D, 1D);
        chroma = Math.Max(0D, chroma);

        for (int attempt = 0; attempt < 8; attempt++)
        {
            double hueRadians = hueDegrees * (Math.PI / 180D);
            double a = chroma * Math.Cos(hueRadians);
            double b = chroma * Math.Sin(hueRadians);
            (double red, double green, double blue) = OklabToLinearSrgb(lightness, a, b);

            if (IsInGamut(red) && IsInGamut(green) && IsInGamut(blue))
            {
                return Color.FromArgb(
                    ToSrgbByte(red),
                    ToSrgbByte(green),
                    ToSrgbByte(blue));
            }

            chroma *= 0.82D;
        }

        double fallbackHueRadians = hueDegrees * (Math.PI / 180D);
        double fallbackA = chroma * Math.Cos(fallbackHueRadians);
        double fallbackB = chroma * Math.Sin(fallbackHueRadians);
        (double fallbackRed, double fallbackGreen, double fallbackBlue) = OklabToLinearSrgb(lightness, fallbackA, fallbackB);
        return Color.FromArgb(
            ToSrgbByte(Math.Clamp(fallbackRed, 0D, 1D)),
            ToSrgbByte(Math.Clamp(fallbackGreen, 0D, 1D)),
            ToSrgbByte(Math.Clamp(fallbackBlue, 0D, 1D)));
    }

    private static (double Red, double Green, double Blue) OklabToLinearSrgb(double lightness, double a, double b)
    {
        double l = lightness + (0.3963377774D * a) + (0.2158037573D * b);
        double m = lightness - (0.1055613458D * a) - (0.0638541728D * b);
        double s = lightness - (0.0894841775D * a) - (1.2914855480D * b);

        double l3 = l * l * l;
        double m3 = m * m * m;
        double s3 = s * s * s;

        return (
            +(4.0767416621D * l3) - (3.3077115913D * m3) + (0.2309699292D * s3),
            -(1.2684380046D * l3) + (2.6097574011D * m3) - (0.3413193965D * s3),
            -(0.0041960863D * l3) - (0.7034186147D * m3) + (1.7076147010D * s3));
    }

    private static bool IsInGamut(double value) => value is >= 0D and <= 1D;

    private static int ToSrgbByte(double linear)
    {
        double srgb = linear <= 0.0031308D
            ? 12.92D * linear
            : (1.055D * Math.Pow(linear, 1D / 2.4D)) - 0.055D;
        return (int)Math.Round(Math.Clamp(srgb, 0D, 1D) * 255D);
    }

    private static double Lerp(double start, double end, double amount)
        => start + ((end - start) * amount);

    private static double LerpWrapped(double start, double end, double amount)
    {
        double wrappedEnd = end;

        if (wrappedEnd < start)
        {
            wrappedEnd += 360D;
        }

        double value = Lerp(start, wrappedEnd, amount);
        return value >= 360D ? value - 360D : value;
    }

    private Vector4D TransformToObjectSpace(Vector4D point)
    {
        return _inverseOrientation.Transform(point - _pan);
    }

    private Vector4D TransformToViewerSpace(Vector4D point)
    {
        return _orientation.Transform(point) + _pan;
    }

    private static (int AxisA, int AxisB) GetPlaneAxes(RotationPlane plane)
        => plane switch
        {
            RotationPlane.XY => (0, 1),
            RotationPlane.XZ => (0, 2),
            RotationPlane.XW => (0, 3),
            RotationPlane.YZ => (1, 2),
            RotationPlane.YW => (1, 3),
            RotationPlane.ZW => (2, 3),
            _ => throw new ArgumentOutOfRangeException(nameof(plane)),
        };

    private static double SampleAtCellCenter(int index, double start, double end, int count)
    {
        if (count <= 1)
        {
            return (start + end) * 0.5D;
        }

        double step = (end - start) / count;
        return start + ((index + 0.5D) * step);
    }

    private static double DegreesToRadians(double degrees) => degrees * (Math.PI / 180D);

    private static double RadiansToDegrees(double radians) => radians * (180D / Math.PI);

    private static double NormalizeAngle(double angle)
    {
        double normalized = angle % (Math.PI * 2D);

        if (normalized < 0D)
        {
            normalized += Math.PI * 2D;
        }

        return normalized;
    }

    private static double SmoothStep(double value)
    {
        value = Math.Clamp(value, 0D, 1D);
        return value * value * (3D - (2D * value));
    }

    private enum OrientationPreset
    {
        Front,
        Isometric,
    }
}
