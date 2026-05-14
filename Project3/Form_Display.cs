using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Project3
{
    /// <summary>
    /// Main display form for viewing stock data, charts, and filtering by date range
    /// </summary>
    public partial class Form_Display : Form
    {
        // Member variables
        List<Candlestick> allCandlesticks;           // Complete list of loaded stock data
        List<Candlestick> filteredCandlesticks;      // Filtered list based on date range
        StockReader stockReader;                      // Reader for loading CSV files
        private BindingList<Candlestick> candlesticks = new BindingList<Candlestick>();  // Bound to Chart
        private string currentFilePath;               // Path to currently loaded file

        /// <summary>
        /// Default constructor - Auto-loads ABBV_Daily.csv with initial date range
        /// </summary>
        public Form_Display()
        {
            InitializeComponent();
            // Initialize the stock reader
            stockReader = new StockReader();

            // Wire up button click events
            button_LoadStock.Click += button_LoadStock_Click;
            button_refresh.Click += button_refresh_Click;

            // Connect the BindingSource to the BindingList BEFORE loading data
            candlestickBindingSource.DataSource = candlesticks;

            // Set initial date range: January 28, 2021 to February 28, 2021
            dateTimePicker_Start.Value = new DateTime(2021, 1, 28);
            dateTimePicker_End.Value = new DateTime(2021, 2, 28);

            // IMPORTANT: Populate ComboBox at RUNTIME (as required by spec - 30 point penalty if not!)
            PopulatePatternComboBox();

            // Auto-load ABBV_Daily.csv on startup
            LoadStockFile("../ABBV_daily.csv");
        }

        /// <summary>
        /// Constructor that accepts initial stock data and date range
        /// </summary>
        /// <param name="data">List of candlestick data to display</param>
        /// <param name="startDate">Starting date for filtering</param>
        /// <param name="endDate">Ending date for filtering</param>
        /// <param name="filePath">Path to the loaded stock file</param>
        public Form_Display(List<Candlestick> data, DateTime startDate, DateTime endDate, string filePath)
        {
            InitializeComponent();

            // Initialize the stock reader
            stockReader = new StockReader();

            // Store all candlesticks
            allCandlesticks = data;
            currentFilePath = filePath;

            // Set the date pickers to the provided dates
            dateTimePicker_Start.Value = startDate;
            dateTimePicker_End.Value = endDate;

            // Wire up button click events
            button_LoadStock.Click += button_LoadStock_Click;
            button_refresh.Click += button_refresh_Click;

            // Connect the BindingSource to the BindingList
            candlestickBindingSource.DataSource = candlesticks;

            // IMPORTANT: Populate ComboBox at RUNTIME (as required by spec)
            PopulatePatternComboBox();

            // Update form title with stock name
            string stockName = System.IO.Path.GetFileNameWithoutExtension(filePath);
            this.Text = $"Stock Viewer - {stockName}";

            // Load and display the data
            FilterAndDisplayData();
        }

        /// <summary>
        /// Event handler for Load Stock button
        /// Opens file dialog and loads new stock data
        /// All selected files open in NEW windows - main window always stays on ABBV_daily
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void button_LoadStock_Click(object sender, EventArgs e)
        {
            // Show the OpenFileDialog with period filters
            if (openFileDialog_LoadTicker.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] selectedFiles = openFileDialog_LoadTicker.FileNames;

                    // Open ALL selected files in new windows (don't update main window)
                    for (int i = 0; i < selectedFiles.Length; i++)
                    {
                        try
                        {
                            // Read the stock data
                            List<Candlestick> stockData = stockReader.ReadCandlestickFromCsv(selectedFiles[i]);

                            // Get current date range
                            DateTime startDate = dateTimePicker_Start.Value.Date;
                            DateTime endDate = dateTimePicker_End.Value.Date;

                            // Create and show new form for this stock
                            Form_Display newForm = new Form_Display(stockData, startDate, endDate, selectedFiles[i]);
                            newForm.Show();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error loading {System.IO.Path.GetFileName(selectedFiles[i])}: {ex.Message}", 
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Display error message if file loading fails
                    MessageBox.Show($"Error loading stock data: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Event handler for Refresh button
        /// Filters data based on current date range selection
        /// </summary>
        /// <param name="sender">The button that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void button_refresh_Click(object sender, EventArgs e)
        {
            // Reapply filters with current date range settings
            FilterAndDisplayData();
        }

        /// <summary>
        /// Filters candlestick data based on selected date range and updates the display
        /// Uses a for loop to filter by date with early exit optimization
        /// </summary>
        private void FilterAndDisplayData()
        {
            // Check if data exists
            if (allCandlesticks == null || allCandlesticks.Count == 0)
            {
                return;
            }

            // Get the selected date range from date pickers
            DateTime startDate = dateTimePicker_Start.Value.Date;
            DateTime endDate = dateTimePicker_End.Value.Date;

            // First, sort all candlesticks by date using LINQ
            var sortedCandlesticks = allCandlesticks.OrderBy(c => c.date).ToList();

            // Initialize the filtered list
            filteredCandlesticks = new List<Candlestick>();

            // Loop through sorted candlesticks and filter by date range
            for (int i = 0; i < sortedCandlesticks.Count; i++)
            {
                DateTime currentDate = sortedCandlesticks[i].date.Date;

                // Check if current date is before start date - skip it
                if (currentDate < startDate)
                {
                    continue; // Keep looking for start date
                }

                // Check if current date is within range (between start and end)
                if (currentDate >= startDate && currentDate <= endDate)
                {
                    filteredCandlesticks.Add(sortedCandlesticks[i]);
                }

                // Check if current date is past end date - stop searching
                if (currentDate > endDate)
                {
                    break; // No need to check remaining items, they're all later
                }
            }

            // Update the binding list which is bound to the Chart
            candlesticks.Clear();
            foreach (var candlestick in filteredCandlesticks)
            {
                candlesticks.Add(candlestick);
            }

            // Update the chart display using data binding
            Chart_Candlesticks.DataBind();
        }

        /// <summary>
        /// Helper method to load a stock file by name or path
        /// </summary>
        /// <param name="fileName">Name or path of the CSV file to load</param>
        private void LoadStockFile(string fileName)
        {
            try
            {
                // Use the provided path (e.g., "../ABBV_Daily.csv")
                string stockDataPath = fileName;

                // Read the stock data
                allCandlesticks = stockReader.ReadCandlestickFromCsv(stockDataPath);
                currentFilePath = stockDataPath;

                // Update form title with stock name
                string stockName = System.IO.Path.GetFileNameWithoutExtension(fileName);
                this.Text = $"Stock Viewer - {stockName}";

                // Filter and display the data
                FilterAndDisplayData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading {fileName}: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Form load event handler
        /// Initializes the form controls
        /// </summary>
        /// <param name="sender">The form that triggered the event</param>
        /// <param name="e">Event arguments</param>
        private void Form1_Load(object sender, EventArgs e)
        {
            // Enable refresh button
            button_refresh.Enabled = true;
        }
        /// <summary>
        /// Converts Candlestick list to SmartCandlestick list
        /// </summary>
        private List<SmartCandlestick> ConvertToSmartCandlestick(List<Candlestick> list)
        {
            List<SmartCandlestick> smartList = new List<SmartCandlestick>();
            foreach (var c in list)
            {
                SmartCandlestick sc = new SmartCandlestick(c);
                smartList.Add(sc);
            }
            return smartList;
        }

        private void KeepAnnotations_CheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Populates pattern ComboBox at RUNTIME (required by spec)
        /// </summary>
        private void PopulatePatternComboBox()
        {
            SelectPattern_ComboBox.Items.Clear();
            SelectPattern_ComboBox.Items.Add("Marubozu");
            SelectPattern_ComboBox.Items.Add("Bullish Marubozu");
            SelectPattern_ComboBox.Items.Add("Bearish Marubozu");
            SelectPattern_ComboBox.Items.Add("Engulfing Pattern");
            SelectPattern_ComboBox.Items.Add("Bullish Engulfing");
            SelectPattern_ComboBox.Items.Add("Bearish Engulfing");
            SelectPattern_ComboBox.Items.Add("Doji");
            SelectPattern_ComboBox.Items.Add("Three White Soldiers");
            SelectPattern_ComboBox.Items.Add("Three Black Crows");
            SelectPattern_ComboBox.Items.Add("Harami");
        }

        /// <summary>
        /// Handles pattern selection and adds annotations to chart
        /// </summary>
        private void SelectPattern_ComboBox_SelectedIndexChange(object sender, EventArgs e)
        {
            // Clear old annotations unless checkbox is checked
            if (!KeepAnnotations_CheckBox.Checked)
            {
                Chart_Candlesticks.Annotations.Clear();
            }

            // Verify we have data
            if (filteredCandlesticks == null || filteredCandlesticks.Count == 0)
            {
                MessageBox.Show("No data available to analyze.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Create appropriate recognizer based on selection
            Recognizer recognizer = null;
            string selectedPattern = SelectPattern_ComboBox.SelectedItem.ToString();

            switch (selectedPattern)
            {
                case "Marubozu":
                    recognizer = new Recognizer_Marubozu();
                    break;
                case "Bullish Marubozu":
                    recognizer = new Recognizer_BullishMarubozu();
                    break;
                case "Bearish Marubozu":
                    recognizer = new Recognizer_BearishMarubozu();
                    break;
                case "Engulfing Pattern":
                    recognizer = new Recognizer_Engulfing();
                    break;
                case "Bearish Engulfing":
                    recognizer = new Recognizer_BearishEngulfing();
                    break;
                case "Bullish Engulfing":
                    recognizer = new Recognizer_BullishEngulfing();
                    break;
                case "Doji":
                    recognizer = new Recognizer_Doji();
                    break;
                case "Three White Soldiers":
                    recognizer = new Recognizer_ThreeWhiteSoldiers();
                    break;
                case "Three Black Crows":
                    recognizer = new Recognizer_ThreeBlackCrows();
                    break;
                case "Harami":
                    recognizer = new Recognizer_Harami();
                    break;

                default:
                    MessageBox.Show("Unknown pattern selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            // Run pattern recognition
            List<SmartCandlestick> smartCandlesticks = ConvertToSmartCandlestick(filteredCandlesticks);
            List<int> patternIndices = recognizer.Recognize(smartCandlesticks);

            // Add annotations for each found pattern
            foreach (int index in patternIndices)
            {
                AddAnnotation(index, selectedPattern);
            }

            // Refresh chart
            Chart_Candlesticks.Invalidate();
        }

        /// <summary>
        /// Adds text annotation at specified candlestick index
        /// </summary>
        private void AddAnnotation(int index, string patternName)
        {
            System.Windows.Forms.DataVisualization.Charting.TextAnnotation annotation = 
                new System.Windows.Forms.DataVisualization.Charting.TextAnnotation();

            annotation.Text = patternName;
            annotation.AxisX = Chart_Candlesticks.ChartAreas[0].AxisX;
            annotation.AxisY = Chart_Candlesticks.ChartAreas[0].AxisY;
            annotation.AnchorDataPoint = Chart_Candlesticks.Series[0].Points[index];
            annotation.AnchorY = (double)filteredCandlesticks[index].high + 1;

            annotation.ForeColor = Color.Red;
            annotation.Font = new Font("Arial", 8, FontStyle.Bold);

            Chart_Candlesticks.Annotations.Add(annotation);
        }
    }
}