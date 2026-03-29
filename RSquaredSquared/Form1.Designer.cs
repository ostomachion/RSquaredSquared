namespace RSquaredSquared
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            _rootLayout = new TableLayoutPanel();
            _controlsLayout = new TableLayoutPanel();
            _shapeLabel = new Label();
            _shapeComboBox = new ComboBox();
            _autoRotateCheckBox = new CheckBox();
            _rotationStepLabel = new Label();
            _rotationStepUpDown = new NumericUpDown();
            _rotationDeltaLabel = new Label();
            _rotationDeltaUpDown = new NumericUpDown();
            _xyResolutionLabel = new Label();
            _xyResolutionUpDown = new NumericUpDown();
            _wzResolutionLabel = new Label();
            _wzResolutionUpDown = new NumericUpDown();
            _viewerAreaLayout = new TableLayoutPanel();
            _leftToolsLayout = new TableLayoutPanel();
            _panXYGroupBox = new GroupBox();
            _panXYLayout = new TableLayoutPanel();
            _panUpButton = new Button();
            _panLeftButton = new Button();
            _panRightButton = new Button();
            _panDownButton = new Button();
            _panZWGroupBox = new GroupBox();
            _panZWLayout = new TableLayoutPanel();
            _panZNegativeButton = new Button();
            _panZPositiveButton = new Button();
            _panWNegativeButton = new Button();
            _panWPositiveButton = new Button();
            _viewGroupBox = new GroupBox();
            _viewLayout = new TableLayoutPanel();
            _zoomInButton = new Button();
            _zoomOutButton = new Button();
            _resetButton = new Button();
            _viewerHostPanel = new Panel();
            _viewerCanvas = new SliceGridView();
            _rightToolsLayout = new TableLayoutPanel();
            _rotateGroupBox = new GroupBox();
            _rotateLayout = new TableLayoutPanel();
            _rotateXYLabel = new Label();
            _rotateXYNegativeButton = new Button();
            _rotateXYPositiveButton = new Button();
            _rotateXZLabel = new Label();
            _rotateXZNegativeButton = new Button();
            _rotateXZPositiveButton = new Button();
            _rotateXWLabel = new Label();
            _rotateXWNegativeButton = new Button();
            _rotateXWPositiveButton = new Button();
            _rotateYZLabel = new Label();
            _rotateYZNegativeButton = new Button();
            _rotateYZPositiveButton = new Button();
            _rotateYWLabel = new Label();
            _rotateYWNegativeButton = new Button();
            _rotateYWPositiveButton = new Button();
            _rotateZWLabel = new Label();
            _rotateZWNegativeButton = new Button();
            _rotateZWPositiveButton = new Button();
            _infoLayout = new TableLayoutPanel();
            _statusGroupBox = new GroupBox();
            _statusLayout = new TableLayoutPanel();
            _statusSummaryLabel = new Label();
            _stateLabel = new Label();
            _keyboardGroupBox = new GroupBox();
            _keyboardLayout = new TableLayoutPanel();
            _controlsLabel = new Label();
            components = new System.ComponentModel.Container();
            ((System.ComponentModel.ISupportInitialize)_rotationStepUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_rotationDeltaUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_xyResolutionUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_wzResolutionUpDown).BeginInit();
            _rootLayout.SuspendLayout();
            _controlsLayout.SuspendLayout();
            _viewerAreaLayout.SuspendLayout();
            _leftToolsLayout.SuspendLayout();
            _panXYGroupBox.SuspendLayout();
            _panXYLayout.SuspendLayout();
            _panZWGroupBox.SuspendLayout();
            _panZWLayout.SuspendLayout();
            _viewGroupBox.SuspendLayout();
            _viewLayout.SuspendLayout();
            _rightToolsLayout.SuspendLayout();
            _rotateGroupBox.SuspendLayout();
            _rotateLayout.SuspendLayout();
            _infoLayout.SuspendLayout();
            _statusGroupBox.SuspendLayout();
            _statusLayout.SuspendLayout();
            _keyboardGroupBox.SuspendLayout();
            _keyboardLayout.SuspendLayout();
            SuspendLayout();
            // 
            // _rootLayout
            // 
            _rootLayout.ColumnCount = 1;
            _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootLayout.Controls.Add(_controlsLayout, 0, 0);
            _rootLayout.Controls.Add(_viewerAreaLayout, 0, 1);
            _rootLayout.Controls.Add(_infoLayout, 0, 2);
            _rootLayout.Dock = DockStyle.Fill;
            _rootLayout.Location = new Point(12, 12);
            _rootLayout.Margin = new Padding(0);
            _rootLayout.Name = "_rootLayout";
            _rootLayout.RowCount = 3;
            _rootLayout.RowStyles.Add(new RowStyle());
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _rootLayout.RowStyles.Add(new RowStyle());
            _rootLayout.Size = new Size(1240, 837);
            _rootLayout.TabIndex = 0;
            // 
            // _controlsLayout
            // 
            _controlsLayout.AutoSize = true;
            _controlsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _controlsLayout.ColumnCount = 12;
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle());
            _controlsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _controlsLayout.Controls.Add(_shapeLabel, 0, 0);
            _controlsLayout.Controls.Add(_shapeComboBox, 1, 0);
            _controlsLayout.Controls.Add(_autoRotateCheckBox, 2, 0);
            _controlsLayout.Controls.Add(_rotationStepLabel, 3, 0);
            _controlsLayout.Controls.Add(_rotationStepUpDown, 4, 0);
            _controlsLayout.Controls.Add(_rotationDeltaLabel, 5, 0);
            _controlsLayout.Controls.Add(_rotationDeltaUpDown, 6, 0);
            _controlsLayout.Controls.Add(_xyResolutionLabel, 7, 0);
            _controlsLayout.Controls.Add(_xyResolutionUpDown, 8, 0);
            _controlsLayout.Controls.Add(_wzResolutionLabel, 9, 0);
            _controlsLayout.Controls.Add(_wzResolutionUpDown, 10, 0);
            _controlsLayout.Dock = DockStyle.Fill;
            _controlsLayout.Location = new Point(0, 0);
            _controlsLayout.Margin = new Padding(0, 0, 0, 12);
            _controlsLayout.Name = "_controlsLayout";
            _controlsLayout.RowCount = 1;
            _controlsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _controlsLayout.Size = new Size(1240, 38);
            _controlsLayout.TabIndex = 0;
            // 
            // _shapeLabel
            // 
            _shapeLabel.Anchor = AnchorStyles.Left;
            _shapeLabel.AutoSize = true;
            _shapeLabel.Location = new Point(3, 7);
            _shapeLabel.Name = "_shapeLabel";
            _shapeLabel.Size = new Size(0, 25);
            _shapeLabel.TabIndex = 0;
            // 
            // _shapeComboBox
            // 
            _shapeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            _shapeComboBox.FormattingEnabled = true;
            _shapeComboBox.Location = new Point(9, 3);
            _shapeComboBox.Name = "_shapeComboBox";
            _shapeComboBox.Size = new Size(180, 33);
            _shapeComboBox.TabIndex = 1;
            _shapeComboBox.SelectedIndexChanged += ShapeComboBox_SelectedIndexChanged;
            // 
            // _autoRotateCheckBox
            // 
            _autoRotateCheckBox.Anchor = AnchorStyles.Left;
            _autoRotateCheckBox.AutoSize = true;
            _autoRotateCheckBox.Location = new Point(195, 5);
            _autoRotateCheckBox.Name = "_autoRotateCheckBox";
            _autoRotateCheckBox.Size = new Size(15, 14);
            _autoRotateCheckBox.TabIndex = 2;
            _autoRotateCheckBox.UseVisualStyleBackColor = true;
            _autoRotateCheckBox.CheckedChanged += AutoRotateCheckBox_CheckedChanged;
            // 
            // _rotationStepLabel
            // 
            _rotationStepLabel.Anchor = AnchorStyles.Left;
            _rotationStepLabel.AutoSize = true;
            _rotationStepLabel.Location = new Point(216, 7);
            _rotationStepLabel.Name = "_rotationStepLabel";
            _rotationStepLabel.Size = new Size(0, 25);
            _rotationStepLabel.TabIndex = 3;
            // 
            // _rotationStepUpDown
            // 
            _rotationStepUpDown.DecimalPlaces = 1;
            _rotationStepUpDown.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            _rotationStepUpDown.Location = new Point(222, 3);
            _rotationStepUpDown.Maximum = new decimal(new int[] { 45, 0, 0, 0 });
            _rotationStepUpDown.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            _rotationStepUpDown.Name = "_rotationStepUpDown";
            _rotationStepUpDown.Size = new Size(90, 31);
            _rotationStepUpDown.TabIndex = 4;
            _rotationStepUpDown.Value = new decimal(new int[] { 5, 0, 0, 0 });
            _rotationStepUpDown.ValueChanged += RotationSettingChanged;
            // 
            // _rotationDeltaLabel
            // 
            _rotationDeltaLabel.Anchor = AnchorStyles.Left;
            _rotationDeltaLabel.AutoSize = true;
            _rotationDeltaLabel.Location = new Point(318, 7);
            _rotationDeltaLabel.Name = "_rotationDeltaLabel";
            _rotationDeltaLabel.Size = new Size(0, 25);
            _rotationDeltaLabel.TabIndex = 5;
            // 
            // _rotationDeltaUpDown
            // 
            _rotationDeltaUpDown.DecimalPlaces = 1;
            _rotationDeltaUpDown.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            _rotationDeltaUpDown.Location = new Point(324, 3);
            _rotationDeltaUpDown.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
            _rotationDeltaUpDown.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
            _rotationDeltaUpDown.Name = "_rotationDeltaUpDown";
            _rotationDeltaUpDown.Size = new Size(110, 31);
            _rotationDeltaUpDown.TabIndex = 6;
            _rotationDeltaUpDown.Value = new decimal(new int[] { 18, 0, 0, 0 });
            _rotationDeltaUpDown.ValueChanged += RotationSettingChanged;
            // 
            // _xyResolutionLabel
            // 
            _xyResolutionLabel.Anchor = AnchorStyles.Left;
            _xyResolutionLabel.AutoSize = true;
            _xyResolutionLabel.Location = new Point(440, 7);
            _xyResolutionLabel.Name = "_xyResolutionLabel";
            _xyResolutionLabel.Size = new Size(0, 25);
            _xyResolutionLabel.TabIndex = 7;
            // 
            // _xyResolutionUpDown
            // 
            _xyResolutionUpDown.Location = new Point(446, 3);
            _xyResolutionUpDown.Maximum = new decimal(new int[] { 32, 0, 0, 0 });
            _xyResolutionUpDown.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            _xyResolutionUpDown.Name = "_xyResolutionUpDown";
            _xyResolutionUpDown.Size = new Size(80, 31);
            _xyResolutionUpDown.TabIndex = 8;
            _xyResolutionUpDown.Value = new decimal(new int[] { 25, 0, 0, 0 });
            _xyResolutionUpDown.ValueChanged += ResolutionUpDown_ValueChanged;
            // 
            // _wzResolutionLabel
            // 
            _wzResolutionLabel.Anchor = AnchorStyles.Left;
            _wzResolutionLabel.AutoSize = true;
            _wzResolutionLabel.Location = new Point(532, 7);
            _wzResolutionLabel.Name = "_wzResolutionLabel";
            _wzResolutionLabel.Size = new Size(0, 25);
            _wzResolutionLabel.TabIndex = 9;
            // 
            // _wzResolutionUpDown
            // 
            _wzResolutionUpDown.Location = new Point(538, 3);
            _wzResolutionUpDown.Maximum = new decimal(new int[] { 32, 0, 0, 0 });
            _wzResolutionUpDown.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            _wzResolutionUpDown.Name = "_wzResolutionUpDown";
            _wzResolutionUpDown.Size = new Size(80, 31);
            _wzResolutionUpDown.TabIndex = 10;
            _wzResolutionUpDown.Value = new decimal(new int[] { 25, 0, 0, 0 });
            _wzResolutionUpDown.ValueChanged += ResolutionUpDown_ValueChanged;
            // 
            // _viewerAreaLayout
            // 
            _viewerAreaLayout.ColumnCount = 3;
            _viewerAreaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            _viewerAreaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _viewerAreaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260F));
            _viewerAreaLayout.Controls.Add(_leftToolsLayout, 0, 0);
            _viewerAreaLayout.Controls.Add(_viewerHostPanel, 1, 0);
            _viewerAreaLayout.Controls.Add(_rightToolsLayout, 2, 0);
            _viewerAreaLayout.Dock = DockStyle.Fill;
            _viewerAreaLayout.Location = new Point(0, 50);
            _viewerAreaLayout.Margin = new Padding(0);
            _viewerAreaLayout.Name = "_viewerAreaLayout";
            _viewerAreaLayout.RowCount = 1;
            _viewerAreaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _viewerAreaLayout.Size = new Size(1240, 567);
            _viewerAreaLayout.TabIndex = 1;
            // 
            // _leftToolsLayout
            // 
            _leftToolsLayout.AutoSize = true;
            _leftToolsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _leftToolsLayout.ColumnCount = 1;
            _leftToolsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _leftToolsLayout.Controls.Add(_panXYGroupBox, 0, 0);
            _leftToolsLayout.Controls.Add(_panZWGroupBox, 0, 1);
            _leftToolsLayout.Controls.Add(_viewGroupBox, 0, 2);
            _leftToolsLayout.Dock = DockStyle.Fill;
            _leftToolsLayout.Location = new Point(0, 0);
            _leftToolsLayout.Margin = new Padding(0, 0, 12, 0);
            _leftToolsLayout.Name = "_leftToolsLayout";
            _leftToolsLayout.RowCount = 4;
            _leftToolsLayout.RowStyles.Add(new RowStyle());
            _leftToolsLayout.RowStyles.Add(new RowStyle());
            _leftToolsLayout.RowStyles.Add(new RowStyle());
            _leftToolsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _leftToolsLayout.Size = new Size(174, 567);
            _leftToolsLayout.TabIndex = 0;
            // 
            // _panXYGroupBox
            // 
            _panXYGroupBox.AutoSize = true;
            _panXYGroupBox.AutoSizeMode = AutoSizeMode.GrowOnly;
            _panXYGroupBox.Controls.Add(_panXYLayout);
            _panXYGroupBox.Dock = DockStyle.Fill;
            _panXYGroupBox.Location = new Point(0, 0);
            _panXYGroupBox.Margin = new Padding(0, 0, 0, 12);
            _panXYGroupBox.Name = "_panXYGroupBox";
            _panXYGroupBox.Padding = new Padding(10, 8, 10, 10);
            _panXYGroupBox.Size = new Size(174, 177);
            _panXYGroupBox.TabIndex = 0;
            _panXYGroupBox.TabStop = false;
            // 
            // _panXYLayout
            // 
            _panXYLayout.ColumnCount = 3;
            _panXYLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            _panXYLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            _panXYLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            _panXYLayout.Controls.Add(_panUpButton, 1, 0);
            _panXYLayout.Controls.Add(_panLeftButton, 0, 1);
            _panXYLayout.Controls.Add(_panRightButton, 2, 1);
            _panXYLayout.Controls.Add(_panDownButton, 1, 2);
            _panXYLayout.Dock = DockStyle.Fill;
            _panXYLayout.Location = new Point(10, 32);
            _panXYLayout.Margin = new Padding(0);
            _panXYLayout.Name = "_panXYLayout";
            _panXYLayout.RowCount = 3;
            _panXYLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            _panXYLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            _panXYLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            _panXYLayout.Size = new Size(154, 135);
            _panXYLayout.TabIndex = 0;
            // 
            // _panUpButton
            // 
            _panUpButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _panUpButton.Location = new Point(54, 3);
            _panUpButton.Name = "_panUpButton";
            _panUpButton.Size = new Size(45, 39);
            _panUpButton.TabIndex = 0;
            _panUpButton.UseVisualStyleBackColor = true;
            _panUpButton.Click += ActionButton_Click;
            // 
            // _panLeftButton
            // 
            _panLeftButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _panLeftButton.Location = new Point(3, 48);
            _panLeftButton.Name = "_panLeftButton";
            _panLeftButton.Size = new Size(45, 39);
            _panLeftButton.TabIndex = 1;
            _panLeftButton.UseVisualStyleBackColor = true;
            _panLeftButton.Click += ActionButton_Click;
            // 
            // _panRightButton
            // 
            _panRightButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _panRightButton.Location = new Point(105, 48);
            _panRightButton.Name = "_panRightButton";
            _panRightButton.Size = new Size(46, 39);
            _panRightButton.TabIndex = 2;
            _panRightButton.UseVisualStyleBackColor = true;
            _panRightButton.Click += ActionButton_Click;
            // 
            // _panDownButton
            // 
            _panDownButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _panDownButton.Location = new Point(54, 93);
            _panDownButton.Name = "_panDownButton";
            _panDownButton.Size = new Size(45, 39);
            _panDownButton.TabIndex = 3;
            _panDownButton.UseVisualStyleBackColor = true;
            _panDownButton.Click += ActionButton_Click;
            // 
            // _panZWGroupBox
            // 
            _panZWGroupBox.AutoSize = true;
            _panZWGroupBox.AutoSizeMode = AutoSizeMode.GrowOnly;
            _panZWGroupBox.Controls.Add(_panZWLayout);
            _panZWGroupBox.Dock = DockStyle.Fill;
            _panZWGroupBox.Location = new Point(0, 189);
            _panZWGroupBox.Margin = new Padding(0, 0, 0, 12);
            _panZWGroupBox.Name = "_panZWGroupBox";
            _panZWGroupBox.Padding = new Padding(10, 8, 10, 10);
            _panZWGroupBox.Size = new Size(174, 131);
            _panZWGroupBox.TabIndex = 1;
            _panZWGroupBox.TabStop = false;
            // 
            // _panZWLayout
            // 
            _panZWLayout.ColumnCount = 2;
            _panZWLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _panZWLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _panZWLayout.Controls.Add(_panZNegativeButton, 0, 0);
            _panZWLayout.Controls.Add(_panZPositiveButton, 1, 0);
            _panZWLayout.Controls.Add(_panWNegativeButton, 0, 1);
            _panZWLayout.Controls.Add(_panWPositiveButton, 1, 1);
            _panZWLayout.Dock = DockStyle.Fill;
            _panZWLayout.Location = new Point(10, 32);
            _panZWLayout.Margin = new Padding(0);
            _panZWLayout.Name = "_panZWLayout";
            _panZWLayout.RowCount = 2;
            _panZWLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            _panZWLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            _panZWLayout.Size = new Size(154, 89);
            _panZWLayout.TabIndex = 0;
            // 
            // _panZNegativeButton
            // 
            _panZNegativeButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _panZNegativeButton.Location = new Point(3, 3);
            _panZNegativeButton.Name = "_panZNegativeButton";
            _panZNegativeButton.Size = new Size(71, 38);
            _panZNegativeButton.TabIndex = 0;
            _panZNegativeButton.UseVisualStyleBackColor = true;
            _panZNegativeButton.Click += ActionButton_Click;
            // 
            // _panZPositiveButton
            // 
            _panZPositiveButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _panZPositiveButton.Location = new Point(80, 3);
            _panZPositiveButton.Name = "_panZPositiveButton";
            _panZPositiveButton.Size = new Size(71, 38);
            _panZPositiveButton.TabIndex = 1;
            _panZPositiveButton.UseVisualStyleBackColor = true;
            _panZPositiveButton.Click += ActionButton_Click;
            // 
            // _panWNegativeButton
            // 
            _panWNegativeButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _panWNegativeButton.Location = new Point(3, 47);
            _panWNegativeButton.Name = "_panWNegativeButton";
            _panWNegativeButton.Size = new Size(71, 39);
            _panWNegativeButton.TabIndex = 2;
            _panWNegativeButton.UseVisualStyleBackColor = true;
            _panWNegativeButton.Click += ActionButton_Click;
            // 
            // _panWPositiveButton
            // 
            _panWPositiveButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _panWPositiveButton.Location = new Point(80, 47);
            _panWPositiveButton.Name = "_panWPositiveButton";
            _panWPositiveButton.Size = new Size(71, 39);
            _panWPositiveButton.TabIndex = 3;
            _panWPositiveButton.UseVisualStyleBackColor = true;
            _panWPositiveButton.Click += ActionButton_Click;
            // 
            // _viewGroupBox
            // 
            _viewGroupBox.AutoSize = true;
            _viewGroupBox.AutoSizeMode = AutoSizeMode.GrowOnly;
            _viewGroupBox.Controls.Add(_viewLayout);
            _viewGroupBox.Dock = DockStyle.Fill;
            _viewGroupBox.Location = new Point(0, 332);
            _viewGroupBox.Margin = new Padding(0);
            _viewGroupBox.Name = "_viewGroupBox";
            _viewGroupBox.Padding = new Padding(10, 8, 10, 10);
            _viewGroupBox.Size = new Size(174, 131);
            _viewGroupBox.TabIndex = 2;
            _viewGroupBox.TabStop = false;
            // 
            // _viewLayout
            // 
            _viewLayout.ColumnCount = 2;
            _viewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _viewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _viewLayout.Controls.Add(_zoomInButton, 0, 0);
            _viewLayout.Controls.Add(_zoomOutButton, 1, 0);
            _viewLayout.Controls.Add(_resetButton, 0, 1);
            _viewLayout.Dock = DockStyle.Fill;
            _viewLayout.Location = new Point(10, 32);
            _viewLayout.Margin = new Padding(0);
            _viewLayout.Name = "_viewLayout";
            _viewLayout.RowCount = 2;
            _viewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            _viewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            _viewLayout.Size = new Size(154, 89);
            _viewLayout.TabIndex = 0;
            // 
            // _zoomInButton
            // 
            _zoomInButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _zoomInButton.Location = new Point(3, 3);
            _zoomInButton.Name = "_zoomInButton";
            _zoomInButton.Size = new Size(71, 38);
            _zoomInButton.TabIndex = 0;
            _zoomInButton.UseVisualStyleBackColor = true;
            _zoomInButton.Click += ActionButton_Click;
            // 
            // _zoomOutButton
            // 
            _zoomOutButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _zoomOutButton.Location = new Point(80, 3);
            _zoomOutButton.Name = "_zoomOutButton";
            _zoomOutButton.Size = new Size(71, 38);
            _zoomOutButton.TabIndex = 1;
            _zoomOutButton.UseVisualStyleBackColor = true;
            _zoomOutButton.Click += ActionButton_Click;
            // 
            // _resetButton
            // 
            _viewLayout.SetColumnSpan(_resetButton, 2);
            _resetButton.Dock = DockStyle.Fill;
            _resetButton.Location = new Point(3, 47);
            _resetButton.Name = "_resetButton";
            _resetButton.Size = new Size(148, 39);
            _resetButton.TabIndex = 2;
            _resetButton.UseVisualStyleBackColor = true;
            _resetButton.Click += ActionButton_Click;
            // 
            // _viewerHostPanel
            // 
            _viewerHostPanel.Controls.Add(_viewerCanvas);
            _viewerHostPanel.Dock = DockStyle.Fill;
            _viewerHostPanel.Location = new Point(198, 0);
            _viewerHostPanel.Margin = new Padding(0);
            _viewerHostPanel.Name = "_viewerHostPanel";
            _viewerHostPanel.Size = new Size(782, 567);
            _viewerHostPanel.TabIndex = 1;
            _viewerHostPanel.Resize += ViewerHostPanel_Resize;
            // 
            // _viewerCanvas
            // 
            _viewerCanvas.AccessibleRole = AccessibleRole.Graphic;
            _viewerCanvas.Anchor = AnchorStyles.None;
            _viewerCanvas.Location = new Point(107, 0);
            _viewerCanvas.Margin = new Padding(0);
            _viewerCanvas.Name = "_viewerCanvas";
            _viewerCanvas.Size = new Size(567, 567);
            _viewerCanvas.TabIndex = 1;
            _viewerCanvas.Paint += ViewerCanvas_Paint;
            _viewerCanvas.KeyDown += ViewerCanvas_KeyDown;
            _viewerCanvas.MouseWheel += ViewerCanvas_MouseWheel;
            // 
            // _rightToolsLayout
            // 
            _rightToolsLayout.AutoSize = true;
            _rightToolsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _rightToolsLayout.ColumnCount = 1;
            _rightToolsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rightToolsLayout.Controls.Add(_rotateGroupBox, 0, 0);
            _rightToolsLayout.Dock = DockStyle.Fill;
            _rightToolsLayout.Location = new Point(992, 0);
            _rightToolsLayout.Margin = new Padding(12, 0, 0, 0);
            _rightToolsLayout.Name = "_rightToolsLayout";
            _rightToolsLayout.RowCount = 2;
            _rightToolsLayout.RowStyles.Add(new RowStyle());
            _rightToolsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _rightToolsLayout.Size = new Size(248, 567);
            _rightToolsLayout.TabIndex = 2;
            // 
            // _rotateGroupBox
            // 
            _rotateGroupBox.AutoSize = true;
            _rotateGroupBox.AutoSizeMode = AutoSizeMode.GrowOnly;
            _rotateGroupBox.Controls.Add(_rotateLayout);
            _rotateGroupBox.Dock = DockStyle.Fill;
            _rotateGroupBox.Location = new Point(0, 0);
            _rotateGroupBox.Margin = new Padding(0);
            _rotateGroupBox.Name = "_rotateGroupBox";
            _rotateGroupBox.Padding = new Padding(10, 8, 10, 10);
            _rotateGroupBox.Size = new Size(248, 289);
            _rotateGroupBox.TabIndex = 0;
            _rotateGroupBox.TabStop = false;
            // 
            // _rotateLayout
            // 
            _rotateLayout.ColumnCount = 3;
            _rotateLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rotateLayout.ColumnStyles.Add(new ColumnStyle());
            _rotateLayout.ColumnStyles.Add(new ColumnStyle());
            _rotateLayout.Controls.Add(_rotateXYLabel, 0, 0);
            _rotateLayout.Controls.Add(_rotateXYNegativeButton, 1, 0);
            _rotateLayout.Controls.Add(_rotateXYPositiveButton, 2, 0);
            _rotateLayout.Controls.Add(_rotateXZLabel, 0, 1);
            _rotateLayout.Controls.Add(_rotateXZNegativeButton, 1, 1);
            _rotateLayout.Controls.Add(_rotateXZPositiveButton, 2, 1);
            _rotateLayout.Controls.Add(_rotateXWLabel, 0, 2);
            _rotateLayout.Controls.Add(_rotateXWNegativeButton, 1, 2);
            _rotateLayout.Controls.Add(_rotateXWPositiveButton, 2, 2);
            _rotateLayout.Controls.Add(_rotateYZLabel, 0, 3);
            _rotateLayout.Controls.Add(_rotateYZNegativeButton, 1, 3);
            _rotateLayout.Controls.Add(_rotateYZPositiveButton, 2, 3);
            _rotateLayout.Controls.Add(_rotateYWLabel, 0, 4);
            _rotateLayout.Controls.Add(_rotateYWNegativeButton, 1, 4);
            _rotateLayout.Controls.Add(_rotateYWPositiveButton, 2, 4);
            _rotateLayout.Controls.Add(_rotateZWLabel, 0, 5);
            _rotateLayout.Controls.Add(_rotateZWNegativeButton, 1, 5);
            _rotateLayout.Controls.Add(_rotateZWPositiveButton, 2, 5);
            _rotateLayout.Dock = DockStyle.Fill;
            _rotateLayout.Location = new Point(10, 32);
            _rotateLayout.Margin = new Padding(0);
            _rotateLayout.Name = "_rotateLayout";
            _rotateLayout.RowCount = 6;
            _rotateLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
            _rotateLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
            _rotateLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
            _rotateLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
            _rotateLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
            _rotateLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66667F));
            _rotateLayout.Size = new Size(228, 247);
            _rotateLayout.TabIndex = 0;
            // 
            // _rotateXYLabel
            // 
            _rotateXYLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _rotateXYLabel.AutoSize = true;
            _rotateXYLabel.Location = new Point(3, 8);
            _rotateXYLabel.Name = "_rotateXYLabel";
            _rotateXYLabel.Size = new Size(108, 25);
            _rotateXYLabel.TabIndex = 0;
            // 
            // _rotateXYNegativeButton
            // 
            _rotateXYNegativeButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateXYNegativeButton.Location = new Point(117, 3);
            _rotateXYNegativeButton.Name = "_rotateXYNegativeButton";
            _rotateXYNegativeButton.Size = new Size(51, 35);
            _rotateXYNegativeButton.TabIndex = 1;
            _rotateXYNegativeButton.UseVisualStyleBackColor = true;
            _rotateXYNegativeButton.Click += ActionButton_Click;
            // 
            // _rotateXYPositiveButton
            // 
            _rotateXYPositiveButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateXYPositiveButton.Location = new Point(174, 3);
            _rotateXYPositiveButton.Name = "_rotateXYPositiveButton";
            _rotateXYPositiveButton.Size = new Size(51, 35);
            _rotateXYPositiveButton.TabIndex = 2;
            _rotateXYPositiveButton.UseVisualStyleBackColor = true;
            _rotateXYPositiveButton.Click += ActionButton_Click;
            // 
            // _rotateXZLabel
            // 
            _rotateXZLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _rotateXZLabel.AutoSize = true;
            _rotateXZLabel.Location = new Point(3, 49);
            _rotateXZLabel.Name = "_rotateXZLabel";
            _rotateXZLabel.Size = new Size(108, 25);
            _rotateXZLabel.TabIndex = 3;
            // 
            // _rotateXZNegativeButton
            // 
            _rotateXZNegativeButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateXZNegativeButton.Location = new Point(117, 44);
            _rotateXZNegativeButton.Name = "_rotateXZNegativeButton";
            _rotateXZNegativeButton.Size = new Size(51, 35);
            _rotateXZNegativeButton.TabIndex = 4;
            _rotateXZNegativeButton.UseVisualStyleBackColor = true;
            _rotateXZNegativeButton.Click += ActionButton_Click;
            // 
            // _rotateXZPositiveButton
            // 
            _rotateXZPositiveButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateXZPositiveButton.Location = new Point(174, 44);
            _rotateXZPositiveButton.Name = "_rotateXZPositiveButton";
            _rotateXZPositiveButton.Size = new Size(51, 35);
            _rotateXZPositiveButton.TabIndex = 5;
            _rotateXZPositiveButton.UseVisualStyleBackColor = true;
            _rotateXZPositiveButton.Click += ActionButton_Click;
            // 
            // _rotateXWLabel
            // 
            _rotateXWLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _rotateXWLabel.AutoSize = true;
            _rotateXWLabel.Location = new Point(3, 90);
            _rotateXWLabel.Name = "_rotateXWLabel";
            _rotateXWLabel.Size = new Size(108, 25);
            _rotateXWLabel.TabIndex = 6;
            // 
            // _rotateXWNegativeButton
            // 
            _rotateXWNegativeButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateXWNegativeButton.Location = new Point(117, 85);
            _rotateXWNegativeButton.Name = "_rotateXWNegativeButton";
            _rotateXWNegativeButton.Size = new Size(51, 35);
            _rotateXWNegativeButton.TabIndex = 7;
            _rotateXWNegativeButton.UseVisualStyleBackColor = true;
            _rotateXWNegativeButton.Click += ActionButton_Click;
            // 
            // _rotateXWPositiveButton
            // 
            _rotateXWPositiveButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateXWPositiveButton.Location = new Point(174, 85);
            _rotateXWPositiveButton.Name = "_rotateXWPositiveButton";
            _rotateXWPositiveButton.Size = new Size(51, 35);
            _rotateXWPositiveButton.TabIndex = 8;
            _rotateXWPositiveButton.UseVisualStyleBackColor = true;
            _rotateXWPositiveButton.Click += ActionButton_Click;
            // 
            // _rotateYZLabel
            // 
            _rotateYZLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _rotateYZLabel.AutoSize = true;
            _rotateYZLabel.Location = new Point(3, 131);
            _rotateYZLabel.Name = "_rotateYZLabel";
            _rotateYZLabel.Size = new Size(108, 25);
            _rotateYZLabel.TabIndex = 9;
            // 
            // _rotateYZNegativeButton
            // 
            _rotateYZNegativeButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateYZNegativeButton.Location = new Point(117, 126);
            _rotateYZNegativeButton.Name = "_rotateYZNegativeButton";
            _rotateYZNegativeButton.Size = new Size(51, 35);
            _rotateYZNegativeButton.TabIndex = 10;
            _rotateYZNegativeButton.UseVisualStyleBackColor = true;
            _rotateYZNegativeButton.Click += ActionButton_Click;
            // 
            // _rotateYZPositiveButton
            // 
            _rotateYZPositiveButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateYZPositiveButton.Location = new Point(174, 126);
            _rotateYZPositiveButton.Name = "_rotateYZPositiveButton";
            _rotateYZPositiveButton.Size = new Size(51, 35);
            _rotateYZPositiveButton.TabIndex = 11;
            _rotateYZPositiveButton.UseVisualStyleBackColor = true;
            _rotateYZPositiveButton.Click += ActionButton_Click;
            // 
            // _rotateYWLabel
            // 
            _rotateYWLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _rotateYWLabel.AutoSize = true;
            _rotateYWLabel.Location = new Point(3, 172);
            _rotateYWLabel.Name = "_rotateYWLabel";
            _rotateYWLabel.Size = new Size(108, 25);
            _rotateYWLabel.TabIndex = 12;
            // 
            // _rotateYWNegativeButton
            // 
            _rotateYWNegativeButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateYWNegativeButton.Location = new Point(117, 167);
            _rotateYWNegativeButton.Name = "_rotateYWNegativeButton";
            _rotateYWNegativeButton.Size = new Size(51, 35);
            _rotateYWNegativeButton.TabIndex = 13;
            _rotateYWNegativeButton.UseVisualStyleBackColor = true;
            _rotateYWNegativeButton.Click += ActionButton_Click;
            // 
            // _rotateYWPositiveButton
            // 
            _rotateYWPositiveButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateYWPositiveButton.Location = new Point(174, 167);
            _rotateYWPositiveButton.Name = "_rotateYWPositiveButton";
            _rotateYWPositiveButton.Size = new Size(51, 35);
            _rotateYWPositiveButton.TabIndex = 14;
            _rotateYWPositiveButton.UseVisualStyleBackColor = true;
            _rotateYWPositiveButton.Click += ActionButton_Click;
            // 
            // _rotateZWLabel
            // 
            _rotateZWLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _rotateZWLabel.AutoSize = true;
            _rotateZWLabel.Location = new Point(3, 213);
            _rotateZWLabel.Name = "_rotateZWLabel";
            _rotateZWLabel.Size = new Size(108, 25);
            _rotateZWLabel.TabIndex = 15;
            // 
            // _rotateZWNegativeButton
            // 
            _rotateZWNegativeButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateZWNegativeButton.Location = new Point(117, 208);
            _rotateZWNegativeButton.Name = "_rotateZWNegativeButton";
            _rotateZWNegativeButton.Size = new Size(51, 36);
            _rotateZWNegativeButton.TabIndex = 16;
            _rotateZWNegativeButton.UseVisualStyleBackColor = true;
            _rotateZWNegativeButton.Click += ActionButton_Click;
            // 
            // _rotateZWPositiveButton
            // 
            _rotateZWPositiveButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _rotateZWPositiveButton.Location = new Point(174, 208);
            _rotateZWPositiveButton.Name = "_rotateZWPositiveButton";
            _rotateZWPositiveButton.Size = new Size(51, 36);
            _rotateZWPositiveButton.TabIndex = 17;
            _rotateZWPositiveButton.UseVisualStyleBackColor = true;
            _rotateZWPositiveButton.Click += ActionButton_Click;
            // 
            // _infoLayout
            // 
            _infoLayout.AutoSize = true;
            _infoLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _infoLayout.ColumnCount = 2;
            _infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            _infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            _infoLayout.Controls.Add(_statusGroupBox, 0, 0);
            _infoLayout.Controls.Add(_keyboardGroupBox, 1, 0);
            _infoLayout.Dock = DockStyle.Fill;
            _infoLayout.Location = new Point(0, 629);
            _infoLayout.Margin = new Padding(0, 12, 0, 0);
            _infoLayout.Name = "_infoLayout";
            _infoLayout.RowCount = 1;
            _infoLayout.RowStyles.Add(new RowStyle());
            _infoLayout.Size = new Size(1240, 208);
            _infoLayout.TabIndex = 2;
            // 
            // _statusGroupBox
            // 
            _statusGroupBox.AutoSize = true;
            _statusGroupBox.AutoSizeMode = AutoSizeMode.GrowOnly;
            _statusGroupBox.Controls.Add(_statusLayout);
            _statusGroupBox.Dock = DockStyle.Fill;
            _statusGroupBox.Location = new Point(0, 0);
            _statusGroupBox.Margin = new Padding(0, 0, 12, 0);
            _statusGroupBox.Name = "_statusGroupBox";
            _statusGroupBox.Padding = new Padding(10, 8, 10, 10);
            _statusGroupBox.Size = new Size(459, 208);
            _statusGroupBox.TabIndex = 0;
            _statusGroupBox.TabStop = false;
            // 
            // _statusLayout
            // 
            _statusLayout.AutoSize = true;
            _statusLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _statusLayout.ColumnCount = 1;
            _statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _statusLayout.Controls.Add(_statusSummaryLabel, 0, 0);
            _statusLayout.Controls.Add(_stateLabel, 0, 1);
            _statusLayout.Dock = DockStyle.Fill;
            _statusLayout.Location = new Point(10, 32);
            _statusLayout.Margin = new Padding(0);
            _statusLayout.Name = "_statusLayout";
            _statusLayout.RowCount = 2;
            _statusLayout.RowStyles.Add(new RowStyle());
            _statusLayout.RowStyles.Add(new RowStyle());
            _statusLayout.Size = new Size(439, 166);
            _statusLayout.TabIndex = 0;
            // 
            // _statusSummaryLabel
            // 
            _statusSummaryLabel.AutoSize = true;
            _statusSummaryLabel.Dock = DockStyle.Fill;
            _statusSummaryLabel.Location = new Point(0, 0);
            _statusSummaryLabel.Margin = new Padding(0, 0, 0, 8);
            _statusSummaryLabel.Name = "_statusSummaryLabel";
            _statusSummaryLabel.Size = new Size(439, 25);
            _statusSummaryLabel.TabIndex = 0;
            // 
            // _stateLabel
            // 
            _stateLabel.AutoSize = true;
            _stateLabel.Dock = DockStyle.Fill;
            _stateLabel.Location = new Point(0, 33);
            _stateLabel.Margin = new Padding(0);
            _stateLabel.Name = "_stateLabel";
            _stateLabel.Size = new Size(439, 25);
            _stateLabel.TabIndex = 1;
            // 
            // _keyboardGroupBox
            // 
            _keyboardGroupBox.AutoSize = true;
            _keyboardGroupBox.AutoSizeMode = AutoSizeMode.GrowOnly;
            _keyboardGroupBox.Controls.Add(_keyboardLayout);
            _keyboardGroupBox.Dock = DockStyle.Fill;
            _keyboardGroupBox.Location = new Point(471, 0);
            _keyboardGroupBox.Margin = new Padding(0);
            _keyboardGroupBox.Name = "_keyboardGroupBox";
            _keyboardGroupBox.Padding = new Padding(10, 8, 10, 10);
            _keyboardGroupBox.Size = new Size(769, 208);
            _keyboardGroupBox.TabIndex = 1;
            _keyboardGroupBox.TabStop = false;
            // 
            // _keyboardLayout
            // 
            _keyboardLayout.AutoSize = true;
            _keyboardLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _keyboardLayout.ColumnCount = 1;
            _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _keyboardLayout.Controls.Add(_controlsLabel, 0, 0);
            _keyboardLayout.Dock = DockStyle.Fill;
            _keyboardLayout.Location = new Point(10, 32);
            _keyboardLayout.Margin = new Padding(0);
            _keyboardLayout.Name = "_keyboardLayout";
            _keyboardLayout.RowCount = 1;
            _keyboardLayout.RowStyles.Add(new RowStyle());
            _keyboardLayout.Size = new Size(749, 166);
            _keyboardLayout.TabIndex = 0;
            // 
            // _controlsLabel
            // 
            _controlsLabel.AutoSize = true;
            _controlsLabel.Dock = DockStyle.Fill;
            _controlsLabel.Location = new Point(0, 0);
            _controlsLabel.Margin = new Padding(0);
            _controlsLabel.Name = "_controlsLabel";
            _controlsLabel.Size = new Size(749, 25);
            _controlsLabel.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 861);
            Controls.Add(_rootLayout);
            MinimumSize = new Size(1200, 860);
            Name = "Form1";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)_rotationStepUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_rotationDeltaUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_xyResolutionUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_wzResolutionUpDown).EndInit();
            _rootLayout.ResumeLayout(false);
            _rootLayout.PerformLayout();
            _controlsLayout.ResumeLayout(false);
            _controlsLayout.PerformLayout();
            _viewerAreaLayout.ResumeLayout(false);
            _viewerAreaLayout.PerformLayout();
            _leftToolsLayout.ResumeLayout(false);
            _leftToolsLayout.PerformLayout();
            _panXYGroupBox.ResumeLayout(false);
            _panZWGroupBox.ResumeLayout(false);
            _viewGroupBox.ResumeLayout(false);
            _panXYLayout.ResumeLayout(false);
            _panZWLayout.ResumeLayout(false);
            _viewLayout.ResumeLayout(false);
            _rightToolsLayout.ResumeLayout(false);
            _rightToolsLayout.PerformLayout();
            _rotateGroupBox.ResumeLayout(false);
            _rotateLayout.ResumeLayout(false);
            _rotateLayout.PerformLayout();
            _infoLayout.ResumeLayout(false);
            _infoLayout.PerformLayout();
            _statusGroupBox.ResumeLayout(false);
            _statusGroupBox.PerformLayout();
            _statusLayout.ResumeLayout(false);
            _statusLayout.PerformLayout();
            _keyboardGroupBox.ResumeLayout(false);
            _keyboardGroupBox.PerformLayout();
            _keyboardLayout.ResumeLayout(false);
            _keyboardLayout.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel _rootLayout;
        private TableLayoutPanel _controlsLayout;
        private Label _shapeLabel;
        private ComboBox _shapeComboBox;
        private CheckBox _autoRotateCheckBox;
        private Label _rotationStepLabel;
        private NumericUpDown _rotationStepUpDown;
        private Label _rotationDeltaLabel;
        private NumericUpDown _rotationDeltaUpDown;
        private Label _xyResolutionLabel;
        private NumericUpDown _xyResolutionUpDown;
        private Label _wzResolutionLabel;
        private NumericUpDown _wzResolutionUpDown;
        private TableLayoutPanel _viewerAreaLayout;
        private TableLayoutPanel _leftToolsLayout;
        private GroupBox _panXYGroupBox;
        private TableLayoutPanel _panXYLayout;
        private Button _panUpButton;
        private Button _panLeftButton;
        private Button _panRightButton;
        private Button _panDownButton;
        private GroupBox _panZWGroupBox;
        private TableLayoutPanel _panZWLayout;
        private Button _panZNegativeButton;
        private Button _panZPositiveButton;
        private Button _panWNegativeButton;
        private Button _panWPositiveButton;
        private GroupBox _viewGroupBox;
        private TableLayoutPanel _viewLayout;
        private Button _zoomInButton;
        private Button _zoomOutButton;
        private Button _resetButton;
        private Panel _viewerHostPanel;
        private SliceGridView _viewerCanvas;
        private TableLayoutPanel _rightToolsLayout;
        private GroupBox _rotateGroupBox;
        private TableLayoutPanel _rotateLayout;
        private Label _rotateXYLabel;
        private Button _rotateXYNegativeButton;
        private Button _rotateXYPositiveButton;
        private Label _rotateXZLabel;
        private Button _rotateXZNegativeButton;
        private Button _rotateXZPositiveButton;
        private Label _rotateXWLabel;
        private Button _rotateXWNegativeButton;
        private Button _rotateXWPositiveButton;
        private Label _rotateYZLabel;
        private Button _rotateYZNegativeButton;
        private Button _rotateYZPositiveButton;
        private Label _rotateYWLabel;
        private Button _rotateYWNegativeButton;
        private Button _rotateYWPositiveButton;
        private Label _rotateZWLabel;
        private Button _rotateZWNegativeButton;
        private Button _rotateZWPositiveButton;
        private TableLayoutPanel _infoLayout;
        private GroupBox _statusGroupBox;
        private TableLayoutPanel _statusLayout;
        private Label _statusSummaryLabel;
        private Label _stateLabel;
        private GroupBox _keyboardGroupBox;
        private TableLayoutPanel _keyboardLayout;
        private Label _controlsLabel;
    }
}
