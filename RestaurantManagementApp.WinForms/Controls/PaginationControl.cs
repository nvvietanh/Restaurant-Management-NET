namespace RestaurantManagementApp.WinForms.Controls;

/// <summary>
/// Custom control for pagination
/// </summary>
public partial class PaginationControl : UserControl
{
    private int _currentPage = 1;
    private int _totalPages = 1;
    private int _pageSize = 20;
    private int _totalRecords = 0;

    // Controls
    private Button btnFirst = null!;
    private Button btnPrevious = null!;
    private Button btnNext = null!;
    private Button btnLast = null!;
    private Label lblPageInfo = null!;
    private ComboBox cmbPageSize = null!;
    private Label lblPageSize = null!;

    // Events
    public event EventHandler? PageChanged;
    public event EventHandler? PageSizeChanged;

    [System.ComponentModel.Browsable(true)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
    public int CurrentPage
    {
        get => _currentPage;
        set
        {
            if (value < 1) value = 1;
            if (value > _totalPages) value = _totalPages;
            
            if (_currentPage != value)
            {
                _currentPage = value;
                UpdateUI();
                PageChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    [System.ComponentModel.Browsable(true)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
    public int TotalPages
    {
        get => _totalPages;
        set
        {
            _totalPages = value < 1 ? 1 : value;
            UpdateUI();
        }
    }

    [System.ComponentModel.Browsable(true)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
    public int PageSize
    {
        get => _pageSize;
        set
        {
            if (_pageSize != value)
            {
                _pageSize = value;
                UpdateUI();
                PageSizeChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    [System.ComponentModel.Browsable(true)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
    public int TotalRecords
    {
        get => _totalRecords;
        set
        {
            _totalRecords = value;
            _totalPages = (int)Math.Ceiling((double)_totalRecords / _pageSize);
            UpdateUI();
        }
    }

    public PaginationControl()
    {
        InitializeComponent();
        InitializeControls();
        UpdateUI();
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        
        // Set control properties
        AutoScaleMode = AutoScaleMode.Font;
        Size = new Size(600, 40);
        BackColor = Color.White;
        
        ResumeLayout(false);
    }

    private void InitializeControls()
    {
        // Button: First
        btnFirst = new Button
        {
            Text = "<<",
            Width = 40,
            Height = 30,
            Location = new Point(10, 5),
            FlatStyle = FlatStyle.Flat
        };
        btnFirst.Click += (s, e) => CurrentPage = 1;

        // Button: Previous
        btnPrevious = new Button
        {
            Text = "<",
            Width = 40,
            Height = 30,
            Location = new Point(55, 5),
            FlatStyle = FlatStyle.Flat
        };
        btnPrevious.Click += (s, e) => CurrentPage--;

        // Label: Page Info
        lblPageInfo = new Label
        {
            Text = "Trang 1 / 1",
            Width = 120,
            Height = 30,
            Location = new Point(100, 5),
            TextAlign = ContentAlignment.MiddleCenter,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Button: Next
        btnNext = new Button
        {
            Text = ">",
            Width = 40,
            Height = 30,
            Location = new Point(225, 5),
            FlatStyle = FlatStyle.Flat
        };
        btnNext.Click += (s, e) => CurrentPage++;

        // Button: Last
        btnLast = new Button
        {
            Text = ">>",
            Width = 40,
            Height = 30,
            Location = new Point(270, 5),
            FlatStyle = FlatStyle.Flat
        };
        btnLast.Click += (s, e) => CurrentPage = TotalPages;

        // Label: Page Size
        lblPageSize = new Label
        {
            Text = "Số dòng:",
            Width = 60,
            Height = 30,
            Location = new Point(330, 5),
            TextAlign = ContentAlignment.MiddleLeft
        };

        // ComboBox: Page Size
        cmbPageSize = new ComboBox
        {
            Width = 70,
            Height = 30,
            Location = new Point(395, 5),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbPageSize.Items.AddRange(new object[] { 10, 20, 50, 100 });
        cmbPageSize.SelectedItem = 20;
        cmbPageSize.SelectedIndexChanged += (s, e) =>
        {
            if (cmbPageSize.SelectedItem != null)
            {
                PageSize = (int)cmbPageSize.SelectedItem;
            }
        };

        // Add controls
        Controls.AddRange(new Control[]
        {
            btnFirst, btnPrevious, lblPageInfo, btnNext, btnLast,
            lblPageSize, cmbPageSize
        });
    }

    private void UpdateUI()
    {
        if (lblPageInfo == null) return;

        // Update page info
        lblPageInfo.Text = $"Trang {_currentPage} / {_totalPages} ({_totalRecords} bản ghi)";

        // Update button states
        btnFirst.Enabled = _currentPage > 1;
        btnPrevious.Enabled = _currentPage > 1;
        btnNext.Enabled = _currentPage < _totalPages;
        btnLast.Enabled = _currentPage < _totalPages;
    }

    /// <summary>
    /// Reset pagination to first page
    /// </summary>
    public void Reset()
    {
        _currentPage = 1;
        UpdateUI();
    }
}
