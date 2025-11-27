/* MainWindow.xaml for UnifiedWorkerDb
 * Author:  Kyle Chapman
 * Created: September 23, 2022
 * Updated: November 4, 2022
 * Description:
 *  Unifying the demos from NETD 3202 sections 02 and 03 in Fall of 2022.
 *  This form allows entry of piecework workers, salaried workers or
 *  hourly workers who are validated and then instantiated, with the
 *  objects providing output to be used on the form.
 *  Options to view summary data, clear the form, and exit are also here.
 */

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace UnifiedWorkerDb
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Constructor for the main window class.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            rdoPiecework.IsChecked = true;
            txtName.Focus();
        }

        /// <summary>
        /// Validates input, uses it to create an object from the worker class, and then displays results from that object. If successful it will also disable some fields on the form.
        /// </summary>
        private void CalculateClick(object sender, RoutedEventArgs e)
        {
            try
            {
                // Declare but don't instantiate a base worker.
                // Instantiation will happen later, based on which RadioButton is checked.
                Worker newWorker;

                // The user is trying to enter a Piecework worker.
                if (rdoPiecework.IsChecked == true)
                {
                    int messagesInput;
                    // Type validation done at the presentation level. Further validation will be done in the class.
                    if (int.TryParse(txtMessages.Text, out messagesInput))
                    {
                        // Create the worker object.
                        newWorker = new PieceworkWorker(txtName.Text, messagesInput);
                    }
                    else
                    {
                        // Create and throw a descriptive exception.
                        throw new ArgumentException("Messages must be entered as a whole number.", Worker.MessagesParameter);
                    }
                }

                // The user is trying to enter an Hourly worker.
                else if (rdoHourly.IsChecked == true)
                {
                    double rateInput;
                    double hoursInput;
                    // Type validation done at the presentation level. Further validation will be done in the class.
                    if (double.TryParse(txtRate.Text, out rateInput))
                    {
                        if (double.TryParse(txtHours.Text, out hoursInput))
                        {
                            // Create the worker object.
                            newWorker = new HourlyWorker(txtName.Text, rateInput, hoursInput);
                        }
                        else
                        {
                            // Create and throw a descriptive exception.
                            throw new ArgumentException("The hours worked must be entered as a number.", Worker.HoursParameter);
                        }
                    }
                    else
                    {
                        // Create and throw a descriptive exception.
                        throw new ArgumentException("The pay rate must be entered as a number.", Worker.RateParameter);
                    }
                }

                // The user is trying to enter a Salaried worker.
                else
                {
                    double salaryInput;
                    // Type validation done at the presentation level. Further validation will be done in the class.
                    if (double.TryParse(txtSalary.Text, out salaryInput))
                    {
                        // Create the worker object.
                        newWorker = new SalariedWorker(txtName.Text, salaryInput);
                    }
                    else
                    {
                        // Create and throw a descriptive exception.
                        throw new ArgumentException("Salary must be entered as a number.", Worker.SalaryParameter);
                    }
                }

                // Check that the worker has been instantiated; without code changes, this should always have taken place.
                if (newWorker != null)
                {
                    // Output the worker's pay.
                    txtPay.Text = newWorker.Pay.ToString("c");
                    UpdateStatus("New entry: " + newWorker.ToString());
                    // Disable input fields.
                    txtName.IsEnabled = false;
                    txtMessages.IsEnabled = false;
                    txtSalary.IsEnabled = false;
                    txtRate.IsEnabled = false;
                    txtHours.IsEnabled = false;
                    btnCalculate.IsEnabled = false;
                    // Set focus to clear for the next entry.
                    btnClear.Focus();
                }
            }
            // Catch specific ArgumentExceptions, some of which may be thrown in the class.
            catch (ArgumentException error)
            {
                // If the Name is in error, highlight it and display a message.
                if (error.ParamName == Worker.NameParameter)
                {
                    lblNameError.Content = "*" + error.Message;
                    HighlightError(txtName);
                }
                // If the Messages is in error, highlight it and display a message.
                else if (error.ParamName == Worker.MessagesParameter)
                {
                    lblPayValueError.Content = "*" + error.Message;
                    HighlightError(txtMessages);
                }
                // If the Salary is in error, highlight it and display a message.
                else if (error.ParamName == Worker.SalaryParameter)
                {
                    lblPayValueError.Content = "*" + error.Message;
                    HighlightError(txtSalary);
                }
                // If the Rate is in error, highlight it and display a message.
                else if (error.ParamName == Worker.RateParameter)
                {
                    lblPayValueError.Content = "*" + error.Message;
                    HighlightError(txtRate);
                }
                // If the Hours is in error, highlight it and display a message.
                else if (error.ParamName == Worker.HoursParameter)
                {
                    lblPayValueError.Content = "*" + error.Message;
                    HighlightError(txtHours);
                }
                // There's something else in error? Well, there shouldn't be. Dump it.
                else
                {
                    MessageBox.Show("Unknown Entry Error!\n" +
                        "There is an issue with your entry. You may want to provide the following information to your IT support personnel.\n" +
                        "\nSource:\t" + error.Source +
                        "\nMessage:\t" + error.Message +
                        "\n\nStack Trace:\t" + error.StackTrace,
                        "Entry Error!");
                }
                UpdateStatus("Entry error in " + error.Message);
            }
            // Catch any other exceptions.
            catch (Exception error)
            {
                // We have no information about this issue! Provide all possible information.
                MessageBox.Show("Critical Unknown Error!\n" + 
                    "An unexpected issue has occured please provide the following information to your IT support personnel.\n" +
                    "\nType:\t" + error.GetType().ToString() +
                    "\nSource:\t" + error.Source +
                    "\nMessage:\t" + error.Message +
                    "\n\nStack Trace:\t" + error.StackTrace,
                    "Unknown Error!");
                UpdateStatus("Uh oh. " + error.Message);
            }
        }

        /// <summary>
        /// Clear all input and output fields and re-enable any disabled controls.
        /// </summary>
        private void ClearClick(object sender, RoutedEventArgs e)
        {
            // Clear all input and output fields.
            txtName.Clear();
            txtSalary.Clear();
            txtPay.Clear();

            // Re-enable any controls that may have been disabled.
            txtName.IsEnabled = true;
            txtMessages.IsEnabled = true;
            txtSalary.IsEnabled = true;
            txtRate.IsEnabled = true;
            txtHours.IsEnabled = true;
            btnCalculate.IsEnabled = true;

            // Set focus to facilitate the next entry.
            txtName.Focus();

            UpdateStatus("Cleared entry.");
        }

        /// <summary>
        /// Exit the application.
        /// </summary>
        private void ExitClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// When the summary tab is viewed, populate it using static properties of the worker class.
        /// </summary>
        private void SummaryFocus(object sender, RoutedEventArgs e)
        {
            // These statements depend on the data class and thus can fail.
            // Prepare to catch possible exceptions!
            try
            {
                txtTotalWorkers.Text = Worker.Count.ToString();
                txtAverageSalary.Text = Worker.AverageSalary.ToString("c");
                txtTotalPay.Text = Worker.TotalPay.ToString("c");
                txtAveragePay.Text = "$" + Worker.AveragePay.ToString("n2");
                UpdateStatus("Displayed summary data.");
            }
            // Catch all exceptions.
            catch (Exception error)
            {
                // Something went wrong access data from the class.
                MessageBox.Show("Data Access Error!\n" +
                    "Could not retrieve summary values from the data source. Please provide the following information to your IT support personnel.\n" +
                    "\nType: " + error.GetType().ToString() +
                    "\nMessage: " + error.Message +
                    "\n\nStack Trace: " + error.StackTrace,
                    "Unknown Error!");
                UpdateStatus("Error accessing summary data.");
            }
        }

        /// <summary>
        /// When the employee list is given focus, show the workers in it.
        /// </summary>
        private void EmployeeListFocus(object sender, RoutedEventArgs e)
        {
            lvwEmployees.ItemsSource = Worker.List;
            //dgdEmployees.ItemsSource = Worker.List;
            UpdateStatus("Viewed employee list.");
        }

        /// <summary>
        /// When the form is loaded, initialize the list of workers.
        /// </summary>
        private void OnLoad(object sender, RoutedEventArgs e)
        {
            Worker.Initialize();
            UpdateStatus("Application started.");
        }

        /// <summary>
        /// Depending on which radiobutton is selected, display the appropriate entry fields.
        /// </summary>
        private void RadioChanged(object sender, RoutedEventArgs e)
        {
            if (rdoSalaried.IsChecked == true)
            {
                lblSalary.Visibility = Visibility.Visible;
                txtSalary.Visibility = Visibility.Visible;
            }
            else
            {
                lblSalary.Visibility = Visibility.Hidden;
                txtSalary.Visibility = Visibility.Hidden;
            }

            if (rdoHourly.IsChecked == true)
            {
                lblRate.Visibility = Visibility.Visible;
                txtRate.Visibility = Visibility.Visible;
                lblHours.Visibility = Visibility.Visible;
                txtHours.Visibility = Visibility.Visible;
            }
            else
            {
                lblRate.Visibility = Visibility.Hidden;
                txtRate.Visibility = Visibility.Hidden;
                lblHours.Visibility = Visibility.Hidden;
                txtHours.Visibility = Visibility.Hidden;
            }

            if (rdoPiecework.IsChecked == true)
            {
                lblMessages.Visibility = Visibility.Visible;
                txtMessages.Visibility = Visibility.Visible;
            }
            else
            {
                lblMessages.Visibility = Visibility.Hidden;
                txtMessages.Visibility = Visibility.Hidden;
            }
        }

        /// <summary>
        /// Highlights a TextBox in red and puts focus on it.
        /// </summary>
        /// <param name="errorBox">A textbox in an error state.</param>
        private void HighlightError(TextBox errorBox)
        {
            errorBox.BorderBrush = Brushes.Red;
            errorBox.Background = Brushes.Pink;
            errorBox.SelectAll();
            errorBox.Focus();
        }

        /// <summary>
        /// Clears any colour that has been applied to a TextBox.
        /// </summary>
        /// <param name="errorBox">A textbox that is not in an error state.</param>
        private void UnhighlightError(TextBox errorBox)
        {
            errorBox.BorderBrush = SystemColors.InactiveBorderBrush;
            errorBox.Background = SystemColors.ControlBrush;
        }

        /// <summary>
        /// Rides an elephant toward the distant sunset.
        /// </summary>
        /// <param name="message">Message to display.</param>
        private void UpdateStatus(string message)
        {
            stbTime.Content = DateTime.Now;
            stbMessage.Content = message;
        }

        /// <summary>
        /// Clears errors in a textBox, intended to be used when it is edited.
        /// </summary>
        private void TextBoxEdited(object sender, TextChangedEventArgs e)
        {
            // Change "sender" into a TextBox object.
            TextBox editedBox = (TextBox)sender;
            // Remove colour from this TextBox.
            UnhighlightError(editedBox);
            
            // If a specific TextBox is edited, clear its corresponding error label.
            if (editedBox == txtName)
            {
                lblNameError.Content = String.Empty;
            }
            else if (editedBox == txtSalary || editedBox == txtMessages || editedBox == txtRate || editedBox == txtHours)
            {
                lblPayValueError.Content = String.Empty;
            }
        }
    }
}
