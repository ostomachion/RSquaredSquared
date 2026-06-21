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
            _xyResolutionLabel = new Label();
            _xyResolutionUpDown = new NumericUpDown();
            _wzResolutionLabel = new Label();
            _wzResolutionUpDown = new NumericUpDown();
            _viewerAreaLayout = new TableLayoutPanel();
            _leftToolsLayout = new TableLayoutPanel();
            _viewerHostPanel = new Panel();
            _viewerCanvas = new SliceGridView();
            _viewerCanvas2 = new SliceGridView();
            _rightToolsLayout = new TableLayoutPanel();
            _statusGroupBox = new GroupBox();
            _statusLayout = new TableLayoutPanel();
            _statusSummaryLabel = new Label();
            _stateLabel = new Label();
            _keyboardGroupBox = new GroupBox();
            _keyboardLayout = new TableLayoutPanel();
            _controlsLabel = new Label();
            components = new System.ComponentModel.Container();
            ((System.ComponentModel.ISupportInitialize)_rotationStepUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_xyResolutionUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_wzResolutionUpDown).BeginInit();
            _rootLayout.SuspendLayout();
            _controlsLayout.SuspendLayout();
            _viewerAreaLayout.SuspendLayout();
            _leftToolsLayout.SuspendLayout();
            _rightToolsLayout.SuspendLayout();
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
            _rootLayout.Dock = DockStyle.Fill;
            _rootLayout.Location = new Point(12, 12);
            _rootLayout.Margin = new Padding(0);
            _rootLayout.Name = "_rootLayout";
            _rootLayout.RowCount = 2;
            _rootLayout.RowStyles.Add(new RowStyle());
            _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _rootLayout.Size = new Size(1240, 837);
            _rootLayout.TabIndex = 0;
            // 
            // _controlsLayout
            // 
            _controlsLayout.AutoSize = true;
            _controlsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _controlsLayout.ColumnCount = 10;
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
            _controlsLayout.Controls.Add(_xyResolutionLabel, 5, 0);
            _controlsLayout.Controls.Add(_xyResolutionUpDown, 6, 0);
            _controlsLayout.Controls.Add(_wzResolutionLabel, 7, 0);
            _controlsLayout.Controls.Add(_wzResolutionUpDown, 8, 0);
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
            // _xyResolutionLabel
            // 
            _xyResolutionLabel.Anchor = AnchorStyles.Left;
            _xyResolutionLabel.AutoSize = true;
            _xyResolutionLabel.Location = new Point(318, 7);
            _xyResolutionLabel.Name = "_xyResolutionLabel";
            _xyResolutionLabel.Size = new Size(0, 25);
            _xyResolutionLabel.TabIndex = 5;
            // 
            // _xyResolutionUpDown
            // 
            _xyResolutionUpDown.Location = new Point(324, 3);
            _xyResolutionUpDown.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            _xyResolutionUpDown.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            _xyResolutionUpDown.Name = "_xyResolutionUpDown";
            _xyResolutionUpDown.Size = new Size(80, 31);
            _xyResolutionUpDown.TabIndex = 6;
            _xyResolutionUpDown.Value = new decimal(new int[] { 25, 0, 0, 0 });
            _xyResolutionUpDown.ValueChanged += ResolutionUpDown_ValueChanged;
            // 
            // _wzResolutionLabel
            // 
            _wzResolutionLabel.Anchor = AnchorStyles.Left;
            _wzResolutionLabel.AutoSize = true;
            _wzResolutionLabel.Location = new Point(410, 7);
            _wzResolutionLabel.Name = "_wzResolutionLabel";
            _wzResolutionLabel.Size = new Size(0, 25);
            _wzResolutionLabel.TabIndex = 7;
            // 
            // _wzResolutionUpDown
            // 
            _wzResolutionUpDown.Location = new Point(416, 3);
            _wzResolutionUpDown.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            _wzResolutionUpDown.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            _wzResolutionUpDown.Name = "_wzResolutionUpDown";
            _wzResolutionUpDown.Size = new Size(80, 31);
            _wzResolutionUpDown.TabIndex = 8;
            _wzResolutionUpDown.Value = new decimal(new int[] { 25, 0, 0, 0 });
            _wzResolutionUpDown.ValueChanged += ResolutionUpDown_ValueChanged;
            // 
            // _viewerAreaLayout
            // 
            _viewerAreaLayout.ColumnCount = 3;
            _viewerAreaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
            _viewerAreaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _viewerAreaLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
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
            _leftToolsLayout.Controls.Add(_statusGroupBox, 0, 0);
            _leftToolsLayout.Dock = DockStyle.Fill;
            _leftToolsLayout.Location = new Point(0, 0);
            _leftToolsLayout.Margin = new Padding(0, 0, 12, 0);
            _leftToolsLayout.Name = "_leftToolsLayout";
            _leftToolsLayout.RowCount = 2;
            _leftToolsLayout.RowStyles.Add(new RowStyle());
            _leftToolsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _leftToolsLayout.Size = new Size(304, 567);
            _leftToolsLayout.TabIndex = 0;
            // 
            // _viewerHostPanel
            // 
            _viewerHostPanel.Controls.Add(_viewerCanvas);
            _viewerHostPanel.Controls.Add(_viewerCanvas2);
            _viewerHostPanel.Dock = DockStyle.Fill;
            _viewerHostPanel.Location = new Point(332, 0);
            _viewerHostPanel.Margin = new Padding(0);
            _viewerHostPanel.Name = "_viewerHostPanel";
            _viewerHostPanel.Size = new Size(476, 567);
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
            _viewerCanvas.MouseDown += ViewerCanvas_MouseDown;
            _viewerCanvas.MouseLeave += ViewerCanvas_MouseLeave;
            _viewerCanvas.MouseMove += ViewerCanvas_MouseMove;
            _viewerCanvas.MouseUp += ViewerCanvas_MouseUp;
            _viewerCanvas.MouseWheel += ViewerCanvas_MouseWheel;
            // 
            // _viewerCanvas2
            // 
            _viewerCanvas2.AccessibleRole = AccessibleRole.Graphic;
            _viewerCanvas2.Anchor = AnchorStyles.None;
            _viewerCanvas2.Location = new Point(107, 0);
            _viewerCanvas2.Margin = new Padding(0);
            _viewerCanvas2.Name = "_viewerCanvas2";
            _viewerCanvas2.Size = new Size(567, 567);
            _viewerCanvas2.TabIndex = 2;
            _viewerCanvas2.Paint += ViewerCanvas2_Paint;
            _viewerCanvas2.KeyDown += ViewerCanvas_KeyDown;
            _viewerCanvas2.MouseDown += ViewerCanvas_MouseDown;
            _viewerCanvas2.MouseLeave += ViewerCanvas_MouseLeave;
            _viewerCanvas2.MouseMove += ViewerCanvas_MouseMove;
            _viewerCanvas2.MouseUp += ViewerCanvas_MouseUp;
            _viewerCanvas2.MouseWheel += ViewerCanvas_MouseWheel;
            // 
            // _rightToolsLayout
            // 
            _rightToolsLayout.AutoSize = true;
            _rightToolsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _rightToolsLayout.ColumnCount = 1;
            _rightToolsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rightToolsLayout.Controls.Add(_keyboardGroupBox, 0, 0);
            _rightToolsLayout.Dock = DockStyle.Fill;
            _rightToolsLayout.Location = new Point(820, 0);
            _rightToolsLayout.Margin = new Padding(12, 0, 0, 0);
            _rightToolsLayout.Name = "_rightToolsLayout";
            _rightToolsLayout.RowCount = 2;
            _rightToolsLayout.RowStyles.Add(new RowStyle());
            _rightToolsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _rightToolsLayout.Size = new Size(420, 567);
            _rightToolsLayout.TabIndex = 2;
            // 
            // _statusGroupBox
            // 
            _statusGroupBox.AutoSize = true;
            _statusGroupBox.AutoSizeMode = AutoSizeMode.GrowOnly;
            _statusGroupBox.Controls.Add(_statusLayout);
            _statusGroupBox.Dock = DockStyle.Fill;
            _statusGroupBox.Location = new Point(0, 0);
            _statusGroupBox.Margin = new Padding(0);
            _statusGroupBox.Name = "_statusGroupBox";
            _statusGroupBox.Padding = new Padding(10, 8, 10, 10);
            _statusGroupBox.Size = new Size(304, 148);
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
            _statusLayout.Size = new Size(284, 106);
            _statusLayout.TabIndex = 0;
            // 
            // _statusSummaryLabel
            // 
            _statusSummaryLabel.AutoSize = true;
            _statusSummaryLabel.Dock = DockStyle.Fill;
            _statusSummaryLabel.Location = new Point(0, 0);
            _statusSummaryLabel.Margin = new Padding(0, 0, 0, 8);
            _statusSummaryLabel.Name = "_statusSummaryLabel";
            _statusSummaryLabel.Size = new Size(284, 25);
            _statusSummaryLabel.TabIndex = 0;
            // 
            // _stateLabel
            // 
            _stateLabel.AutoSize = true;
            _stateLabel.Dock = DockStyle.Fill;
            _stateLabel.Location = new Point(0, 33);
            _stateLabel.Margin = new Padding(0);
            _stateLabel.Name = "_stateLabel";
            _stateLabel.Size = new Size(284, 50);
            _stateLabel.TabIndex = 1;
            // 
            // _keyboardGroupBox
            // 
            _keyboardGroupBox.AutoSize = true;
            _keyboardGroupBox.AutoSizeMode = AutoSizeMode.GrowOnly;
            _keyboardGroupBox.Controls.Add(_keyboardLayout);
            _keyboardGroupBox.Dock = DockStyle.Fill;
            _keyboardGroupBox.Location = new Point(0, 0);
            _keyboardGroupBox.Margin = new Padding(0);
            _keyboardGroupBox.Name = "_keyboardGroupBox";
            _keyboardGroupBox.Padding = new Padding(10, 8, 10, 10);
            _keyboardGroupBox.Size = new Size(420, 208);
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
            _keyboardLayout.Size = new Size(400, 166);
            _keyboardLayout.TabIndex = 0;
            // 
            // _controlsLabel
            // 
            _controlsLabel.AutoSize = true;
            _controlsLabel.Dock = DockStyle.Fill;
            _controlsLabel.Location = new Point(0, 0);
            _controlsLabel.Margin = new Padding(0);
            _controlsLabel.Name = "_controlsLabel";
            _controlsLabel.Size = new Size(400, 150);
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
            _rightToolsLayout.ResumeLayout(false);
            _rightToolsLayout.PerformLayout();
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
        private Label _xyResolutionLabel;
        private NumericUpDown _xyResolutionUpDown;
        private Label _wzResolutionLabel;
        private NumericUpDown _wzResolutionUpDown;
        private TableLayoutPanel _viewerAreaLayout;
        private TableLayoutPanel _leftToolsLayout;
        private Panel _viewerHostPanel;
        private SliceGridView _viewerCanvas;
        private SliceGridView _viewerCanvas2;
        private TableLayoutPanel _rightToolsLayout;
        private GroupBox _statusGroupBox;
        private TableLayoutPanel _statusLayout;
        private Label _statusSummaryLabel;
        private Label _stateLabel;
        private GroupBox _keyboardGroupBox;
        private TableLayoutPanel _keyboardLayout;
        private Label _controlsLabel;
    }
}
