/* SalariedWorker.cs for UnifiedWorkerDb
 * Author:  Kyle Chapman
 * Created: September 27, 2022
 * Updated: November 1, 2022
 * Description:
 * This is a class representing individual worker objects. Workers have their
 * own names, pay rates, and calculated pay values. As well, summary values /
 * properties are available for things like total workers, total pay among all
 * workers and the average pay among workers.
 */

using System;
using System.Collections.Generic;

namespace UnifiedWorkerDb
{
    // Set the data access according to your preference.
    using Workers = WorkerDatabase;

    public class SalariedWorker : Worker
    {
        #region "Declarations"
        // Instance variables.
        // All inherited!

        // Some constants.
        private const double MinimumSalary = 25480.0;
        private const int WeeksPerYear = 52;
        private const int PayPeriod = 2;

        #endregion

        #region "Constructors"

        /// <summary>
        /// Default constructor.
        /// </summary>
        internal SalariedWorker() : base()
        {
        }

        /// <summary>
        /// Parametrized constructor; creates the worker, validates and sets their values, and also calculates some values based on it.
        /// </summary>
        /// <param name="nameValue">worker's name</param>
        /// <param name="salaryValue">worker's annual salary</param>
        internal SalariedWorker(string nameValue, double salaryValue)
        {
            // Attempt to set the Name and Salary using property procedures. This includes validation.
            Name = nameValue;
            Salary = salaryValue;

            // This line calculates this worker's pay.
            GetPay();

            // Add the worker into the list via the Data class.
            Workers.Add(this);
        }
        #endregion

        #region "Properties"
        /// <summary>
        /// The worker's annual salary.
        /// </summary>
        protected internal new double Salary
        {
            get
            {
                return workerSalary;
            }
            set
            {
                // Business rule validation; the salary cannot be so low.
                if (value < MinimumSalary)
                {
                    // Create and throw a descriptive exception.
                    // This will be "handled"/responded to in the main window's code.
                    throw new ArgumentOutOfRangeException(SalaryParameter, "The salary must be greater than " + MinimumSalary.ToString("c") + ".");
                }
                else
                {
                    // If we get here, the entry is valid, so set the value.
                    workerSalary = value;
                }
            }
        }

        #endregion

        #region "Methods"
        /// <summary>
        /// This method calcalates a salaried worker's pay by dividing their salary.
        /// </summary>
        /// <returns>the worker's calculated pay</returns>
        protected internal override double GetPay()
        {
            // Calculate the raw workerPay.
            workerPay = workerSalary / WeeksPerYear * PayPeriod;
            // Round workerPay to be treated closer to real currency.
            workerPay = Math.Round(workerPay, 2, MidpointRounding.AwayFromZero);

            return workerPay;
        }

        /// <summary>
        /// Allows display of a worker object as a string
        /// </summary>
        /// <returns>the worker object as a string</returns>
        public override string ToString()
        {
            return "(S) " + Name + " - " + Salary.ToString("c") + " annual salary - " + Pay.ToString("c") + " current pay";
        }

        #endregion
    }
}
