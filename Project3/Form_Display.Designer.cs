namespace Project3
{
    partial class Form_Display
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.button_refresh = new System.Windows.Forms.Button();
            this.openFileDialog_LoadTicker = new System.Windows.Forms.OpenFileDialog();
            this.button_LoadStock = new System.Windows.Forms.Button();
            this.dateTimePicker_Start = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_End = new System.Windows.Forms.DateTimePicker();
            this.textBox_StartDate = new System.Windows.Forms.TextBox();
            this.textBox_EndDate = new System.Windows.Forms.TextBox();
            this.Chart_Candlesticks = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.SelectPattern_ComboBox = new System.Windows.Forms.ComboBox();
            this.KeepAnnotations_CheckBox = new System.Windows.Forms.CheckBox();
            this.SearchPattern_label = new System.Windows.Forms.Label();
            this.candlestickBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.Chart_Candlesticks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.candlestickBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // button_refresh
            // 
            this.button_refresh.Location = new System.Drawing.Point(370, 16);
            this.button_refresh.Name = "button_refresh";
            this.button_refresh.Size = new System.Drawing.Size(75, 23);
            this.button_refresh.TabIndex = 2;
            this.button_refresh.Text = "Refresh";
            this.button_refresh.UseVisualStyleBackColor = true;
            // 
            // openFileDialog_LoadTicker
            // 
            this.openFileDialog_LoadTicker.DefaultExt = "CSV";
            this.openFileDialog_LoadTicker.FileName = "ABBV_daily.CSV";
            this.openFileDialog_LoadTicker.Filter = "All|*.csv|Monthly|*_Monthly.csv|Weekly|*_Weekly.csv|Daily|*_Daily.csv";
            this.openFileDialog_LoadTicker.FilterIndex = 4;
            this.openFileDialog_LoadTicker.InitialDirectory = "C:\\Users\\jacob\\source\\repos\\course_files_export\\Stock Data";
            this.openFileDialog_LoadTicker.Multiselect = true;
            this.openFileDialog_LoadTicker.ReadOnlyChecked = true;
            this.openFileDialog_LoadTicker.ShowReadOnly = true;
            // 
            // button_LoadStock
            // 
            this.button_LoadStock.Location = new System.Drawing.Point(281, 16);
            this.button_LoadStock.Name = "button_LoadStock";
            this.button_LoadStock.Size = new System.Drawing.Size(75, 23);
            this.button_LoadStock.TabIndex = 0;
            this.button_LoadStock.Text = "Load Stock";
            this.button_LoadStock.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker_Start
            // 
            this.dateTimePicker_Start.Location = new System.Drawing.Point(75, 18);
            this.dateTimePicker_Start.Name = "dateTimePicker_Start";
            this.dateTimePicker_Start.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker_Start.TabIndex = 4;
            // 
            // dateTimePicker_End
            // 
            this.dateTimePicker_End.Location = new System.Drawing.Point(533, 19);
            this.dateTimePicker_End.Name = "dateTimePicker_End";
            this.dateTimePicker_End.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker_End.TabIndex = 5;
            // 
            // textBox_StartDate
            // 
            this.textBox_StartDate.BackColor = System.Drawing.SystemColors.Control;
            this.textBox_StartDate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_StartDate.Location = new System.Drawing.Point(12, 22);
            this.textBox_StartDate.Name = "textBox_StartDate";
            this.textBox_StartDate.Size = new System.Drawing.Size(57, 13);
            this.textBox_StartDate.TabIndex = 6;
            this.textBox_StartDate.Text = "Start Date:";
            // 
            // textBox_EndDate
            // 
            this.textBox_EndDate.BackColor = System.Drawing.SystemColors.Control;
            this.textBox_EndDate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox_EndDate.Location = new System.Drawing.Point(455, 21);
            this.textBox_EndDate.Name = "textBox_EndDate";
            this.textBox_EndDate.Size = new System.Drawing.Size(57, 13);
            this.textBox_EndDate.TabIndex = 7;
            this.textBox_EndDate.Text = "End Date:";
            // 
            // Chart_Candlesticks
            // 
            chartArea1.AxisY.IsStartedFromZero = false;
            chartArea1.Name = "ChartArea_Candlestick";
            chartArea2.AlignWithChartArea = "ChartArea_Candlestick";
            chartArea2.Name = "ChartArea_Volume";
            this.Chart_Candlesticks.ChartAreas.Add(chartArea1);
            this.Chart_Candlesticks.ChartAreas.Add(chartArea2);
            this.Chart_Candlesticks.DataSource = this.candlestickBindingSource;
            legend1.Name = "Legend1";
            this.Chart_Candlesticks.Legends.Add(legend1);
            this.Chart_Candlesticks.Location = new System.Drawing.Point(75, 55);
            this.Chart_Candlesticks.Name = "Chart_Candlesticks";
            series1.ChartArea = "ChartArea_Candlestick";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series1.CustomProperties = "PriceDownColor=Red, PriceUpColor=Green";
            series1.IsXValueIndexed = true;
            series1.Legend = "Legend1";
            series1.Name = "Series_Candlestick";
            series1.XValueMember = "date";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;
            series1.YValueMembers = "high,low,open,close";
            series1.YValuesPerPoint = 4;
            series1.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Double;
            series2.ChartArea = "ChartArea_Volume";
            series2.IsXValueIndexed = true;
            series2.Legend = "Legend1";
            series2.Name = "Series_Volume";
            series2.XValueMember = "date";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;
            series2.YValueMembers = "volume";
            series2.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.UInt64;
            this.Chart_Candlesticks.Series.Add(series1);
            this.Chart_Candlesticks.Series.Add(series2);
            this.Chart_Candlesticks.Size = new System.Drawing.Size(658, 383);
            this.Chart_Candlesticks.TabIndex = 8;
            this.Chart_Candlesticks.Text = "chart1";
            // 
            // SelectPattern_ComboBox
            // 
            this.SelectPattern_ComboBox.FormattingEnabled = true;
            this.SelectPattern_ComboBox.Location = new System.Drawing.Point(740, 76);
            this.SelectPattern_ComboBox.Name = "SelectPattern_ComboBox";
            this.SelectPattern_ComboBox.Size = new System.Drawing.Size(121, 21);
            this.SelectPattern_ComboBox.TabIndex = 9;
            this.SelectPattern_ComboBox.SelectedIndexChanged += new System.EventHandler(this.SelectPattern_ComboBox_SelectedIndexChange);
            // 
            // KeepAnnotations_CheckBox
            // 
            this.KeepAnnotations_CheckBox.AutoSize = true;
            this.KeepAnnotations_CheckBox.Location = new System.Drawing.Point(740, 21);
            this.KeepAnnotations_CheckBox.Name = "KeepAnnotations_CheckBox";
            this.KeepAnnotations_CheckBox.Size = new System.Drawing.Size(116, 17);
            this.KeepAnnotations_CheckBox.TabIndex = 10;
            this.KeepAnnotations_CheckBox.Text = "Keep Annotations?";
            this.KeepAnnotations_CheckBox.UseVisualStyleBackColor = true;
            this.KeepAnnotations_CheckBox.CheckedChanged += new System.EventHandler(this.KeepAnnotations_CheckBox_CheckedChanged);
            // 
            // SearchPattern_label
            // 
            this.SearchPattern_label.AutoSize = true;
            this.SearchPattern_label.Location = new System.Drawing.Point(737, 55);
            this.SearchPattern_label.Name = "SearchPattern_label";
            this.SearchPattern_label.Size = new System.Drawing.Size(81, 13);
            this.SearchPattern_label.TabIndex = 11;
            this.SearchPattern_label.Text = "Search Pattern:";
            // 
            // candlestickBindingSource
            // 
            this.candlestickBindingSource.DataSource = typeof(Project3.Candlestick);
            // 
            // Form_Display
            // 
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(885, 456);
            this.Controls.Add(this.SearchPattern_label);
            this.Controls.Add(this.KeepAnnotations_CheckBox);
            this.Controls.Add(this.SelectPattern_ComboBox);
            this.Controls.Add(this.Chart_Candlesticks);
            this.Controls.Add(this.textBox_EndDate);
            this.Controls.Add(this.textBox_StartDate);
            this.Controls.Add(this.dateTimePicker_End);
            this.Controls.Add(this.dateTimePicker_Start);
            this.Controls.Add(this.button_LoadStock);
            this.Controls.Add(this.button_refresh);
            this.Name = "Form_Display";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Chart_Candlesticks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.candlestickBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_refresh;
        private System.Windows.Forms.OpenFileDialog openFileDialog_LoadTicker;
        private System.Windows.Forms.Button button_LoadStock;
        private System.Windows.Forms.DateTimePicker dateTimePicker_Start;
        private System.Windows.Forms.DateTimePicker dateTimePicker_End;
        private System.Windows.Forms.TextBox textBox_StartDate;
        private System.Windows.Forms.TextBox textBox_EndDate;
        private System.Windows.Forms.BindingSource candlestickBindingSource;
        private System.Windows.Forms.DataVisualization.Charting.Chart Chart_Candlesticks;
        private System.Windows.Forms.ComboBox SelectPattern_ComboBox;
        private System.Windows.Forms.CheckBox KeepAnnotations_CheckBox;
        private System.Windows.Forms.Label SearchPattern_label;
    }
}

