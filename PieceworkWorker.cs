/* PieceworkWorker.cs for UnifiedWorkerDb
 * Author:  Kyle Chapman
 * Created: September 27, 2022
 * Updated: November 4, 2022
 * Description:
 * This is a class representing individual worker objects. Workers have their
 * own names, numbers of messages, and calculated pay values. As well, summary
 * values / properties are available for things like total workers, total pay
 * among all workers and the average pay among workers.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace UnifiedWorkerDb
{
    // Set the data access according to your preference.
    using Workers = WorkerDatabase;

    class PieceworkWorker : Worker
    {
        #region "Declarations"

        // Instance variables.
        // All the variables I need are inherited.

        // Constants for validation.
        internal const int MinimumMessages = 1;
        internal const int MaximumMessages = 1000000;

        #endregion

        #region "Constructor"

        /// <summary>
        /// Default constructor.
        /// </summary>
        internal PieceworkWorker() : base()
        {
        }

        /// <summary>
        /// Parametrized constructor; sets up a worker with a name, number of messages, and updated summary values. Also has some buisness rule validation.
        /// </summary>
        /// <param name="nameValue">the worker's name (full?)</param>
        /// <param name="messageValue">the number of messages sent by the worker</param>
        internal PieceworkWorker(string nameValue, int messageValue)
        {
            Name = nameValue;
            Messages = messageValue;

            // Calculate the pay!
            GetPay();

            // Add the worker into the list via the Data class.
            Workers.Add(this);
        }

        #endregion

        #region "Properties"

        /// <summary>
        /// The number of messages sent by the worker.
        /// </summary>
        protected internal new int Messages
        {
            get
            {
                return workerMessages;
            }
            set
            {
                if (value >= MinimumMessages && value <= MaximumMessages)
                {
                    workerMessages = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(MessagesParameter, "You must enter messages between " + MinimumMessages + " and " + MaximumMessages + ".");
                }
            }
        }

        #endregion

        #region "Methods"
        /// <summary>
        /// Calculates the pay value for this worker based on their number of messages sent.
        /// </summary>
        protected internal override double GetPay()
        {
            // Declarations; arrays represent the ranges of values and their pay scale.
            int[] messageRanges = new int[] { 1, 1250, 2500, 3750, 5000 };
            double[] rateValues = new double[] { 0.02, 0.024, 0.028, 0.034, 0.04 };
            double payRate = 0.0;

            // Cycle through the array; if you exceed the message value, use the corresponding pay rate.
            for (int counter = 0; counter < messageRanges.Length; counter++)
            {
                if (Messages >= messageRanges[counter])
                {
                    payRate = rateValues[counter];
                }
            }

            // Calculate the pay using the identified pay rate.
            workerPay = Math.Round(payRate * Messages, 2);
            return workerPay;
        }

        /// <summary>
        /// Allows display of a worker object as a string
        /// </summary>
        /// <returns>the worker object as a string</returns>
        public override string ToString()
        {
            return "(P) " + Name + " - " + Messages.ToString() + " messages - " + Pay.ToString("c") + " current pay";
        }
        #endregion

    }
}
