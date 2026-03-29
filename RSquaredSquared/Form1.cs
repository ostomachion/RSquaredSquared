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
    private ShapeDefinition? _currentShape;
    private Vector4D _pan = Vector4D.Zero;
    private double _zoom = 1D;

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
        _panXYGroupBox.Text = Strings.PanXYGroupTitle;
        _panZWGroupBox.Text = Strings.PanZWGroupTitle;
        _viewGroupBox.Text = Strings.ViewGroupTitle;
        _rotateGroupBox.Text = Strings.RotateGroupTitle;
        _statusGroupBox.Text = Strings.StatusGroupTitle;
        _keyboardGroupBox.Text = Strings.KeyboardGroupTitle;
        _rotateXYLabel.Text = Strings.RotateXYLabel;
        _rotateXZLabel.Text = Strings.RotateXZLabel;
        _rotateXWLabel.Text = Strings.RotateXWLabel;
        _rotateYZLabel.Text = Strings.RotateYZLabel;
        _rotateYWLabel.Text = Strings.RotateYWLabel;
        _rotateZWLabel.Text = Strings.RotateZWLabel;
        _controlsLabel.Text = Strings.KeyboardHelpText;
        _viewerCanvas.AccessibleName = Strings.ViewerAccessibleName;
        _viewerCanvas.AccessibleDescription = Strings.ViewerAccessibleDescription;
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
        ConfigureActionButton(_panLeftButton, Strings.PanXNegativeText, ViewerAction.PanXNegative);
        ConfigureActionButton(_panRightButton, Strings.PanXPositiveText, ViewerAction.PanXPositive);
        ConfigureActionButton(_panUpButton, Strings.PanYPositiveText, ViewerAction.PanYPositive);
        ConfigureActionButton(_panDownButton, Strings.PanYNegativeText, ViewerAction.PanYNegative);
        ConfigureActionButton(_panZNegativeButton, Strings.PanZNegativeText, ViewerAction.PanZNegative);
        ConfigureActionButton(_panZPositiveButton, Strings.PanZPositiveText, ViewerAction.PanZPositive);
        ConfigureActionButton(_panWNegativeButton, Strings.PanWNegativeText, ViewerAction.PanWNegative);
        ConfigureActionButton(_panWPositiveButton, Strings.PanWPositiveText, ViewerAction.PanWPositive);
        ConfigureActionButton(_zoomInButton, Strings.ZoomInText, ViewerAction.ZoomIn);
        ConfigureActionButton(_zoomOutButton, Strings.ZoomOutText, ViewerAction.ZoomOut);
        ConfigureActionButton(_resetOrientationButton, Strings.ResetOrientationText, ViewerAction.ResetOrientationFront);
        ConfigureActionButton(_isometricOrientationButton, Strings.IsometricOrientationText, ViewerAction.ResetOrientationIsometric);
        ConfigureActionButton(_resetButton, Strings.ResetViewText, ViewerAction.ResetView);
        ConfigureActionButton(_rotateXYNegativeButton, Strings.RotateNegativeText, ViewerAction.RotateXYNegative);
        ConfigureActionButton(_rotateXYPositiveButton, Strings.RotatePositiveText, ViewerAction.RotateXYPositive);
        ConfigureActionButton(_rotateXZNegativeButton, Strings.RotateNegativeText, ViewerAction.RotateXZNegative);
        ConfigureActionButton(_rotateXZPositiveButton, Strings.RotatePositiveText, ViewerAction.RotateXZPositive);
        ConfigureActionButton(_rotateXWNegativeButton, Strings.RotateNegativeText, ViewerAction.RotateXWNegative);
        ConfigureActionButton(_rotateXWPositiveButton, Strings.RotatePositiveText, ViewerAction.RotateXWPositive);
        ConfigureActionButton(_rotateYZNegativeButton, Strings.RotateNegativeText, ViewerAction.RotateYZNegative);
        ConfigureActionButton(_rotateYZPositiveButton, Strings.RotatePositiveText, ViewerAction.RotateYZPositive);
        ConfigureActionButton(_rotateYWNegativeButton, Strings.RotateNegativeText, ViewerAction.RotateYWNegative);
        ConfigureActionButton(_rotateYWPositiveButton, Strings.RotatePositiveText, ViewerAction.RotateYWPositive);
        ConfigureActionButton(_rotateZWNegativeButton, Strings.RotateNegativeText, ViewerAction.RotateZWNegative);
        ConfigureActionButton(_rotateZWPositiveButton, Strings.RotatePositiveText, ViewerAction.RotateZWPositive);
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
        int sideLength = Math.Min(_viewerHostPanel.ClientSize.Width, _viewerHostPanel.ClientSize.Height);

        if (sideLength <= 0)
        {
            return;
        }

        _viewerCanvas.Size = new Size(sideLength, sideLength);
        _viewerCanvas.Location = new Point(
            (_viewerHostPanel.ClientSize.Width - sideLength) / 2,
            (_viewerHostPanel.ClientSize.Height - sideLength) / 2);
    }

    private void ShapeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _currentShape = _shapeComboBox.SelectedItem as ShapeDefinition;
        UpdateStateLabel();
        _viewerCanvas.Invalidate();
    }

    private void AutoRotateCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        UpdateStateLabel();
        _viewerCanvas.Invalidate();
    }

    private void RotationSettingChanged(object? sender, EventArgs e)
    {
        UpdateStateLabel();
    }

    private void ResolutionUpDown_ValueChanged(object? sender, EventArgs e)
    {
        UpdateStateLabel();
        _viewerCanvas.Invalidate();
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
        ExecuteAction(e.Delta >= 0 ? ViewerAction.ZoomIn : ViewerAction.ZoomOut);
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

        if (!_autoRotateCheckBox.Checked)
        {
            return;
        }

        UpdateAutoRotation(elapsedSeconds);
        UpdateStateLabel();
        _viewerCanvas.Invalidate();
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
        return true;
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
        _zoom = 1D;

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
        if (_currentShape is null)
        {
            return;
        }

        Graphics graphics = e.Graphics;
        graphics.Clear(_viewerCanvas.BackColor);
        graphics.SmoothingMode = SmoothingMode.None;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.PixelOffsetMode = PixelOffsetMode.Half;

        Rectangle availableBounds = _viewerCanvas.ClientRectangle;

        if (availableBounds.Width <= 0 || availableBounds.Height <= 0)
        {
            return;
        }

        int wzResolution = CurrentWzResolution;
        int sampleResolution = CurrentXyResolution;
        double extent = ViewExtent;
        Vector4D[] transformedVertices = GetTransformedVertices(_currentShape.Topology);

        using SolidBrush tileBackgroundBrush = new(Color.FromArgb(33, 39, 54));
        using SolidBrush contentBackgroundBrush = new(Color.FromArgb(10, 13, 20));
        using SolidBrush fillBrush = new(Color.FromArgb(90, 186, 255));
        using SolidBrush sliceFaceBrush = new(Color.FromArgb(64, 255, 255, 255));
        using SolidBrush sliceVertexBrush = new(Color.FromArgb(255, 255, 214, 102));
        using Pen tileBorderPen = new(Color.FromArgb(84, 94, 112));
        using Pen axisPen = new(Color.FromArgb(56, 72, 100));
        using Pen sliceEdgePen = new(Color.FromArgb(255, 255, 214, 102), 1.4F);

        for (int row = 0; row < wzResolution; row++)
        {
            double zSlice = SampleAtCellCenter(row, extent, -extent, wzResolution);

            for (int column = 0; column < wzResolution; column++)
            {
                double wSlice = SampleAtCellCenter(column, -extent, extent, wzResolution);
                Rectangle tileBounds = GetPartitionBounds(availableBounds, row, column, wzResolution);

                DrawSliceTile(
                    graphics,
                    tileBounds,
                    zSlice,
                    wSlice,
                    extent,
                    sampleResolution,
                    tileBackgroundBrush,
                    contentBackgroundBrush,
                    fillBrush,
                    tileBorderPen,
                    axisPen,
                    sliceFaceBrush,
                    sliceEdgePen,
                    sliceVertexBrush,
                    transformedVertices,
                    _currentShape);
            }
        }
    }

    private void DrawSliceTile(
        Graphics graphics,
        Rectangle tileBounds,
        double zSlice,
        double wSlice,
        double extent,
        int sampleResolution,
        Brush tileBackgroundBrush,
        Brush contentBackgroundBrush,
        SolidBrush fillBrush,
        Pen tileBorderPen,
        Pen axisPen,
        Brush sliceFaceBrush,
        Pen sliceEdgePen,
        Brush sliceVertexBrush,
        IReadOnlyList<Vector4D> transformedVertices,
        ShapeDefinition shape)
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

                fillBrush.Color = GetPixelColor(samplePoint);
                Rectangle cellBounds = GetPartitionBounds(contentBounds, row, column, sampleResolution);
                graphics.FillRectangle(fillBrush, cellBounds);
            }
        }

        DrawSliceOverlay(
            graphics,
            contentBounds,
            extent,
            zSlice,
            wSlice,
            shape.Topology,
            transformedVertices,
            sliceFaceBrush,
            sliceEdgePen,
            sliceVertexBrush);
    }

    private void DrawSliceOverlay(
        Graphics graphics,
        Rectangle contentBounds,
        double extent,
        double zSlice,
        double wSlice,
        ShapeTopology? topology,
        IReadOnlyList<Vector4D> transformedVertices,
        Brush sliceFaceBrush,
        Pen sliceEdgePen,
        Brush sliceVertexBrush)
    {
        if (topology is null || transformedVertices.Count == 0)
        {
            return;
        }

        List<PointF> polygonPoints = GetSlicePolygonPoints(topology, transformedVertices, zSlice, wSlice);

        if (polygonPoints.Count == 0)
        {
            return;
        }

        PointF[] projectedPoints = ProjectSlicePoints(polygonPoints, contentBounds, extent);

        if (projectedPoints.Length >= 3)
        {
            SmoothingMode priorSmoothingMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.FillPolygon(sliceFaceBrush, projectedPoints);
            graphics.DrawPolygon(sliceEdgePen, projectedPoints);
            DrawSliceVertices(graphics, projectedPoints, sliceVertexBrush);
            graphics.SmoothingMode = priorSmoothingMode;
            return;
        }

        if (projectedPoints.Length == 2)
        {
            SmoothingMode priorSmoothingMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.DrawLine(sliceEdgePen, projectedPoints[0], projectedPoints[1]);
            DrawSliceVertices(graphics, projectedPoints, sliceVertexBrush);
            graphics.SmoothingMode = priorSmoothingMode;
            return;
        }

        DrawSliceVertices(graphics, projectedPoints, sliceVertexBrush);
    }

    private void DrawAxes(Graphics graphics, Rectangle contentBounds, double extent, Pen axisPen)
    {
        const float xAxisPosition = 0.5F;
        const float yAxisPosition = 0.5F;

        if (xAxisPosition is >= 0F and <= 1F)
        {
            float x = contentBounds.Left + MathF.Round(contentBounds.Width * xAxisPosition);
            graphics.DrawLine(axisPen, x, contentBounds.Top, x, contentBounds.Bottom);
        }

        if (yAxisPosition is >= 0F and <= 1F)
        {
            float y = contentBounds.Top + MathF.Round(contentBounds.Height * yAxisPosition);
            graphics.DrawLine(axisPen, contentBounds.Left, y, contentBounds.Right, y);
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

    private Vector4D[] GetTransformedVertices(ShapeTopology? topology)
    {
        if (topology is null)
        {
            return [];
        }

        Vector4D[] transformedVertices = new Vector4D[topology.Vertices.Count];

        for (int index = 0; index < topology.Vertices.Count; index++)
        {
            transformedVertices[index] = TransformToViewerSpace(topology.Vertices[index]);
        }

        return transformedVertices;
    }

    private static List<PointF> GetSlicePolygonPoints(
        ShapeTopology topology,
        IReadOnlyList<Vector4D> transformedVertices,
        double zSlice,
        double wSlice)
    {
        List<PointF> polygonPoints = [];

        foreach (EdgeDefinition edge in topology.Edges)
        {
            Vector4D start = transformedVertices[edge.StartVertexIndex];
            Vector4D end = transformedVertices[edge.EndVertexIndex];
            AddSliceIntersections(polygonPoints, start, end, zSlice, wSlice);
        }

        return SortDistinctPoints(polygonPoints);
    }

    private static void AddSliceIntersections(List<PointF> points, Vector4D start, Vector4D end, double zSlice, double wSlice)
    {
        double? tZ = TryGetSliceParameter(start.Z, end.Z, zSlice);
        double? tW = TryGetSliceParameter(start.W, end.W, wSlice);

        if (tZ is null || tW is null)
        {
            return;
        }

        if (double.IsNaN(tZ.Value) && double.IsNaN(tW.Value))
        {
            points.Add(new PointF((float)start.X, (float)start.Y));
            points.Add(new PointF((float)end.X, (float)end.Y));
            return;
        }

        double parameter = double.IsNaN(tZ.Value) ? tW.Value : tZ.Value;

        if (!double.IsNaN(tZ.Value) && !double.IsNaN(tW.Value) && Math.Abs(tZ.Value - tW.Value) > SliceTolerance)
        {
            return;
        }

        if (parameter < -SliceTolerance || parameter > 1D + SliceTolerance)
        {
            return;
        }

        parameter = Math.Clamp(parameter, 0D, 1D);
        float x = (float)(start.X + ((end.X - start.X) * parameter));
        float y = (float)(start.Y + ((end.Y - start.Y) * parameter));
        points.Add(new PointF(x, y));
    }

    private static double? TryGetSliceParameter(double start, double end, double slice)
    {
        double delta = end - start;

        if (Math.Abs(delta) <= SliceTolerance)
        {
            return Math.Abs(start - slice) <= SliceTolerance ? double.NaN : null;
        }

        return (slice - start) / delta;
    }

    private static List<PointF> SortDistinctPoints(List<PointF> points)
    {
        List<PointF> distinctPoints = [];

        foreach (PointF point in points)
        {
            if (distinctPoints.Exists(existing => AreClose(existing, point)))
            {
                continue;
            }

            distinctPoints.Add(point);
        }

        if (distinctPoints.Count <= 2)
        {
            return distinctPoints;
        }

        float centroidX = 0F;
        float centroidY = 0F;

        foreach (PointF point in distinctPoints)
        {
            centroidX += point.X;
            centroidY += point.Y;
        }

        centroidX /= distinctPoints.Count;
        centroidY /= distinctPoints.Count;

        distinctPoints.Sort((left, right) =>
            Math.Atan2(left.Y - centroidY, left.X - centroidX)
                .CompareTo(Math.Atan2(right.Y - centroidY, right.X - centroidX)));
        return distinctPoints;
    }

    private static PointF[] ProjectSlicePoints(IReadOnlyList<PointF> points, Rectangle contentBounds, double extent)
    {
        PointF[] projectedPoints = new PointF[points.Count];

        for (int index = 0; index < points.Count; index++)
        {
            projectedPoints[index] = ProjectSlicePoint(points[index], contentBounds, extent);
        }

        return projectedPoints;
    }

    private static PointF ProjectSlicePoint(PointF point, Rectangle contentBounds, double extent)
    {
        float xRatio = (float)((point.X + extent) / (extent * 2D));
        float yRatio = (float)((extent - point.Y) / (extent * 2D));
        xRatio = Math.Clamp(xRatio, 0F, 1F);
        yRatio = Math.Clamp(yRatio, 0F, 1F);

        return new PointF(
            contentBounds.Left + (contentBounds.Width * xRatio),
            contentBounds.Top + (contentBounds.Height * yRatio));
    }

    private static void DrawSliceVertices(Graphics graphics, IReadOnlyList<PointF> points, Brush vertexBrush)
    {
        const float radius = 2.6F;

        foreach (PointF point in points)
        {
            graphics.FillEllipse(vertexBrush, point.X - radius, point.Y - radius, radius * 2F, radius * 2F);
        }
    }

    private static bool AreClose(PointF left, PointF right)
        => Math.Abs(left.X - right.X) <= 0.001F && Math.Abs(left.Y - right.Y) <= 0.001F;

    private Color GetPixelColor(Vector4D samplePoint)
    {
        double projectedDistance = Math.Sqrt((samplePoint.X * samplePoint.X) + (samplePoint.Y * samplePoint.Y));

        if (projectedDistance <= 1E-9D)
        {
            return Color.White;
        }

        double angle = Math.Atan2(samplePoint.Y, samplePoint.X);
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
