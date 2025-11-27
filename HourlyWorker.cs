/* HourlyWorker.cs for UnifiedWorkerDb
 * Author:  Kyle Chapman
 * Created: September 27, 2022
 * Updated: November 1, 2022
 * Description:
 * This is a class representing individual worker objects. Workers have their
 * own names, pay rates, hours worked, and calculated pay values. As well,
 * summary values / properties are available for things like total workers,
 * total pay among all workers and the average pay among workers.
 */

using System;
using System.Collections.Generic;

namespace UnifiedWorkerDb
{
    // This line indicates the actual data source.
    using Workers = WorkerDatabase;

    public class HourlyWorker : Worker
    {
        #region "Declarations"
        // Instance variables.
        // All of these already exist!

        // Some constants.
        private const double MinimumRate = 15.0;
        private const double MaximumRate = 120.0;
        private const double MinimumHours = 0.0;
        private const double MaximumHours = 24.0 * 14.0;

        #endregion

        #region "Constructors"

        /// <summary>
        /// Default constructor.
        /// </summary>
        internal HourlyWorker() : base()
        {
        }

        /// <summary>
        /// Parametrized constructor; creates the worker, validates and sets their values, and also calculates some values based on it.
        /// </summary>
        /// <param name="nameValue">worker's name</param>
        /// <param name="rateValue">worker's hourly pay rate</param>
        /// <param name="hoursValue">worker's hours worked in this pay period</param>
        internal HourlyWorker(string nameValue, double rateValue, double hoursValue) : base()
        {
            // Attempt to set the Name, pay Rate and Hours worked using property procedures. This includes validation.
            Name = nameValue;
            Rate = rateValue;
            Hours = hoursValue;

            // This line calculates this worker's pay.
            GetPay();

            // Add the worker into the list via the Data class.
            Workers.Add(this);
        }
        #endregion

        #region "Properties"
        /// <summary>
        /// The worker's hourly pay rate.
        /// </summary>
        protected internal new double Rate
        {
            get
            {
                return workerRate;
            }
            set
            {
                // Business rule validation; the salary cannot be so low.
                if (value < MinimumRate || value > MaximumRate)
                {
                    // Create and throw a descriptive exception.
                    // This will be "handled"/responded to in the main window's code.
                    throw new ArgumentOutOfRangeException(RateParameter, "Please enter the worker's pay rate between " + MinimumRate.ToString("c") + " and " + MaximumRate.ToString("c") + ".");
                }
                else
                {
                    // If we get here, the entry is valid, so set the value.
                    workerRate = value;
                }
            }
        }

        /// <summary>
        /// The worker's hours worked for this pay period.
        /// </summary>
        protected internal new double Hours
        {
            get
            {
                return workerHours;
            }
            set
            {
                // Business rule validation; the salary cannot be so low.
                if (value < MinimumHours || value > MaximumHours)
                {
                    // Create and throw a descriptive exception.
                    // This will be "handled"/responded to in the main window's code.
                    throw new ArgumentOutOfRangeException(HoursParameter, "Please enter the worker's hours worked between " + MinimumHours.ToString() + " and " + MaximumHours.ToString() + ".");
                }
                else
                {
                    // If we get here, the entry is valid, so set the value.
                    workerHours = value;
                }
            }
        }

        #endregion

        #region "Methods"
        /// <summary>
        /// Currently called in the constructor, the GetPay() method is
        /// used to calculate a worker's pay using their pay rate and hours
        /// worked. This also updates all summary values.
        /// </summary>
        /// <returns>the worker's calculated pay</returns>
        protected internal override double GetPay()
        {
            const double OvertimeThreshold = 40.0;
            const double OvertimePayRate = 1.5;

            // If the employee's hours exceed the overtime threshold
            if (workerHours > OvertimeThreshold)
            {
                // Calculate employee's pay for 40 normal hours, plus overtime pay
                workerPay = workerRate * OvertimeThreshold + workerRate * OvertimePayRate * (workerHours - OvertimeThreshold);
            }
            // If the employee did not do overtime hours, calculate pay normally
            else
            {
                workerPay = workerRate * workerHours;
            }

            // Add some rounding.
            workerPay = Math.Round(workerPay, 2);

            return workerPay;
        }

        /// <summary>
        /// Allows display of a worker object as a string
        /// </summary>
        /// <returns>the worker object as a string</returns>
        public override string ToString()
        {
            return "(H) " + Name + " - " + Hours.ToString("c") + " hours @ " + Rate.ToString("c") + "/hour - " + Pay.ToString("c") + " current pay";
        }
        
        #endregion
    }
}
