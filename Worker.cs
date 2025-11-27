/* Worker.cs for UnifiedWorkerDb
 * Author:  Kyle Chapman
 * Created: November 1, 2022
 * Updated: November 1, 2022
 * Description:
 * This is an abstract base class representing individual worker objects.
 * Workers have their own names, and some means of having a calculated
 * pay values. As well, summary values / properties are available for
 * things like total workers, total pay among all workers and the average
 * pay among workers.
 */

using System;
using System.Collections.Generic;

namespace UnifiedWorkerDb
{
    // Set the data access according to your preference.
    using Workers = WorkerDatabase;

    public abstract class Worker
    {
        #region "Declarations"
        // Instance variables.
        protected string workerName = String.Empty;
        protected int workerMessages = 0;
        protected double workerSalary = 0.0;
        protected double workerRate = 0.0;
        protected double workerHours = 0.0;
        protected double workerPay = 0.0;
        
        // Some constants.
        protected internal const string NameParameter = "Name";
        protected internal const string MessagesParameter = "Messages";
        protected internal const string SalaryParameter = "Salary";
        protected internal const string RateParameter = "Rate";
        protected internal const string HoursParameter = "Hours";
        #endregion

        #region "Constructors"

        /// <summary>
        /// Default constructor.
        /// </summary>
        internal Worker()
        {
        }

        #endregion

        #region "Properties"
        /// <summary>
        /// The worker's name.
        /// </summary>
        protected internal string Name
        {
            get
            {
                return workerName;
            }
            set
            {
                // Business rule validation; the name cannot be blank.
                if (value.Trim() == String.Empty)
                {
                    // Create and throw a descriptive exception.
                    // This will be "handled"/responded to in the main window's code.
                    throw new ArgumentNullException(NameParameter, "The name cannot be left blank.");
                }
                else
                {
                    // If we get here, the entry is valid, so set the value.
                    workerName = value;
                }
            }
        }

        /// <summary>
        /// Gets the workers' number of messages. Always 0 for this class.
        /// </summary>
        protected internal virtual int Messages { get => workerMessages; }

        /// <summary>
        /// Gets the worker's salary. Always 0 for this class.
        /// </summary>
        protected internal virtual double Salary { get => workerSalary;  }

        /// <summary>
        /// Gets the worker's hourly base rate. Always 0 for this class.
        /// </summary>
        protected internal virtual double Rate { get => workerRate; }

        /// <summary>
        /// Gets the worker's number of hours worked. Always 0 for this class.
        /// </summary>
        protected internal virtual double Hours { get => workerHours; }

        /// <summary>
        /// The worker's pay for this pay period.
        /// </summary>
        protected internal double Pay { get => workerPay; }

        /// <summary>
        /// The total number of workers created.
        /// </summary>
        protected internal static int Count
        {
            get
            {
                return Workers.Count;
            }
        }

        /// <summary>
        /// The total pay among workers made so far.
        /// </summary>
        protected internal static double TotalPay
        {
            get
            {
                return Workers.TotalPay;
            }
        }

        /// <summary>
        /// The average salary among workers made so far.
        /// </summary>
        protected internal static double AverageSalary
        {
            get
            {
                if (Count == 0)
                {
                    return 0;
                }
                return Workers.TotalSalary / Count;
            }
        }

        /// <summary>
        /// The average pay among workers made so far.
        /// </summary>
        protected internal static double AveragePay
        {
            get
            {
                if (Count == 0)
                {
                    return 0;
                }
                return TotalPay / Count;
            }
        }

        /// <summary>
        /// Retrieves the list of workers from the data class.
        /// </summary>
        protected internal static List<Worker> List
        {
            get
            {
                return Workers.AllWorkers;
            }
        }

        #endregion

        #region "Methods"
        /// <summary>
        /// This method calcalates a salaried worker's pay by some means.
        /// </summary>
        /// <returns>the worker's calculated pay</returns>
        protected internal abstract double GetPay(); 

        /// <summary>
        /// Restores the list used by the program from whatever the data source is.
        /// </summary>
        /// <returns>List of workers</returns>
        protected internal static void Initialize()
        {
            Workers.RefreshList();
        }

        /// <summary>
        /// Allows display of a worker object as a string
        /// </summary>
        /// <returns>the worker object as a string</returns>
        public override string ToString()
        {
            return "(?) " + Name + " - " + Pay.ToString("c") + " current pay";
        }

        #endregion
    }
}
