/* WorkerList.cs for UnifiedWorkerDb
 * Author:  Kyle Chapman
 * Created: October 6, 2022
 * Updated: October 20, 2022
 * Description:
 * This is data class that will store Workers in a list. No persistent storage!
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnifiedWorkerDb
{
    class WorkerList
    {

        protected static List<Worker> listOfWorkers = new List<Worker>();

        /// <summary>
        /// Returns the list of workers.
        /// </summary>
        protected internal static List<Worker> AllWorkers
        {
            get
            {
                return listOfWorkers;
            }
        }

        /// <summary>
        /// Gets the total number of workers in the list.
        /// </summary>
        protected internal static int Count
        {
            get
            {
                return AllWorkers.Count;
            }
        }

        /// <summary>
        /// Gets the total salary among all workers in the list, intended to be used to calculate an average.
        /// </summary>
        protected internal static double TotalSalary
        {
            get
            {
                double overallSalary = 0;

                foreach (Worker worker in AllWorkers)
                {
                    overallSalary += worker.Salary;
                }

                return overallSalary;
            }
        }

        /// <summary>
        /// Gets the total pay among all workers in the list.
        /// </summary>
        protected internal static double TotalPay
        {
            get
            {
                double overallPay = 0;

                foreach (Worker worker in AllWorkers)
                {
                    overallPay += worker.Pay;
                }

                return overallPay;
            }
        }

        /// <summary>
        /// Adds a worker object into the list.
        /// </summary>
        /// <param name="worker">A worker</param>
        /// <returns>true if successful, false if not</returns>
        protected internal static bool Add(Worker worker)
        {
            listOfWorkers.Add(worker);

            return true;
        }

        /// <summary>
        /// For some data storage methods, refreshing is important. This method is basically the same as access the list for this class though.
        /// </summary>
        /// <returns>List of workers</returns>
        protected internal static List<Worker> RefreshList()
        {
            return listOfWorkers;
        }

    }
}
