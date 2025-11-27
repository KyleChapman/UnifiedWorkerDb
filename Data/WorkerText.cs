/* WorkerText.cs for UnifiedWorkerDb
 * Author:  Kyle Chapman
 * Created: October 6, 2022
 * Updated: November 4, 2022
 * Description:
 * This is data class that will store Workers in a text file.
 */

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace UnifiedWorkerDb
{
    class WorkerText : WorkerList
    {
        private static string filename = "workers.txt";

        /// <summary>
        /// Returns the list of workers.
        /// </summary>
        internal static new List<Worker> AllWorkers
        {
            get
            {
                return listOfWorkers;
            }
        }

        /// <summary>
        /// Adds a worker object into the list.
        /// </summary>
        /// <param name="worker">A worker</param>
        /// <returns>true if successful, false if not</returns>
        internal static new bool Add(Worker newWorker)
        {
            listOfWorkers.Add(newWorker);

            using (StreamWriter sw = new StreamWriter(filename))
            {
                foreach (Worker worker in listOfWorkers)
                {
                    sw.WriteLine(worker.Name);
                    sw.WriteLine(worker.Messages);
                    sw.WriteLine(worker.Salary);
                    sw.WriteLine(worker.Rate);
                    sw.WriteLine(worker.Hours); 
                    sw.WriteLine(worker.Pay);
                }
            }

            return true;
        }

        /// <summary>
        /// Refreshes the list of workers from the file
        /// </summary>
        /// <returns>List of workers</returns>
        internal static new List<Worker> RefreshList()
        {
            List<Worker> refreshedList = new List<Worker>();

            // Create an instance of StreamReader to read from a file.
            // The using statement also closes the StreamReader.
            using (StreamReader sr = new StreamReader(filename))
            {
                bool isReading = true;

                while (isReading)
                {
                    string name = sr.ReadLine()!;
                    string messages = sr.ReadLine()!;
                    string salary = sr.ReadLine()!;
                    string rate = sr.ReadLine()!;
                    string hours = sr.ReadLine()!;
                    string pay = sr.ReadLine()!;

                    if (name != null && pay != null)
                    {
                        int numericMessages;
                        double numericSalary;
                        double numericRate;
                        double numericHours;

                        if (int.TryParse(messages, out numericMessages) && numericMessages > 0)
                        {
                            PieceworkWorker newEntry = new PieceworkWorker();
                            newEntry.Name = name;
                            newEntry.Messages = numericMessages;
                            newEntry.GetPay();
                            refreshedList.Add(newEntry);
                        }
                        else if (double.TryParse(salary, out numericSalary) && numericSalary > 0)
                        {
                            SalariedWorker newEntry = new SalariedWorker();
                            newEntry.Name = name;
                            newEntry.Salary = numericSalary;
                            newEntry.GetPay();
                            refreshedList.Add(newEntry);
                        }
                        else if (double.TryParse(rate, out numericRate) && double.TryParse(hours, out numericHours))
                        {
                            HourlyWorker newEntry = new HourlyWorker();
                            newEntry.Name = name;
                            newEntry.Rate = numericRate;
                            newEntry.Hours = numericHours;
                            newEntry.GetPay();
                            refreshedList.Add(newEntry);
                        }
                        else
                        {
                            throw new DataException("Worker " + name + " does not have a valid worker type.");
                        }

                        
                    }
                    else
                    {
                        isReading = false;
                    }
                }
            }

            listOfWorkers = refreshedList;
            return refreshedList;
        }

    }
}
