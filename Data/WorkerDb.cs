/* WorkerDatabase.cs for UnifiedWorkerDb
 * Author:  Kyle Chapman
 * Created: October 6, 2022
 * Updated: November 4, 2022
 * Description:
 * This is data class that will store Workers in a database.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient; // This may work or not depending on local versions.
                             // See this StackOverflow answer: https://stackoverflow.com/a/54472192
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace UnifiedWorkerDb
{
    class WorkerDatabase : WorkerList
    {

        //private static List<SalariedWorker> listOfWorkers = new List<SalariedWorker>();

        /// <summary>
        /// Return connection string
        /// </summary>
        /// <returns>Connection string</returns>
        private static string? GetConnectionString()
        {
            /* Somehow, we need to have a working connection string. 
             * This is best done by adding an App.config file to your project by
             * using Add -> New Item... -> Application Configuration file.
             * For further details, refer to the our course content including
             * class sessions from Week 6/7 and
             * https://docs.microsoft.com/en-us/dotnet/framework/data/adonet/connection-strings-and-configuration-files .
             * Other options may be viable. */

            string? returnValue = null;

            // Look for myConnectionString in the connectionStrings section.
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[1];

            // If found, return the connection string.
            if (settings != null)
            {
                returnValue = settings.ConnectionString;
            }

            return returnValue;
        }

        /// <summary>
        /// Returns the list of workers.
        /// </summary>
        internal static new List<Worker> AllWorkers
        {
            get
            {
                List<Worker> workersFromDb = new List<Worker>();
                using (var dbConnection = new SqlConnection(GetConnectionString()))
                {
                    string query = "SELECT * FROM [WorkersTable]";
                    var command = new SqlCommand(query, dbConnection);
                    command.CommandType = CommandType.Text;
                    dbConnection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                // Read records for each worker from the database, sequentially.
                                // For many of these values, they are nullable.
                                // We use an inline if to assign a harmless default value if the value is null in the DB,
                                // and assign a properly-typed value for the constructor if one exists.

                                string name = reader.GetString(1);
                                int messages = reader.IsDBNull(2) ? 0 : reader.GetInt32(2);
                                double salary = reader.IsDBNull(3) ? 0.0 : (double)reader.GetDecimal(3);
                                double rate = reader.IsDBNull(4) ? 0.0 : (double)reader.GetDecimal(4);
                                double hours = reader.IsDBNull(5) ? 0.0 : (double)reader.GetDecimal(5);

                                // If messages are positive, the worker is a Piecework worker.
                                if (messages > 0)
                                {
                                    PieceworkWorker newEntry = new PieceworkWorker();
                                    newEntry.Name = name;
                                    newEntry.Messages = messages;
                                    newEntry.GetPay();
                                    workersFromDb.Add(newEntry);
                                }
                                // If messages aren't positive and salary is, the worker is a Salaried worker.
                                else if (salary > 0)
                                {
                                    SalariedWorker newEntry = new SalariedWorker();
                                    newEntry.Name = name;
                                    newEntry.Salary = salary;
                                    newEntry.GetPay();
                                    workersFromDb.Add(newEntry);
                                }
                                // If it's not another type of worker and rate and hours exist, it's an Hourly worker.
                                else if (rate > 0 && hours > 0)
                                {
                                    HourlyWorker newEntry = new HourlyWorker();
                                    newEntry.Name = name;
                                    newEntry.Rate = rate;
                                    newEntry.Hours = hours;
                                    newEntry.GetPay();
                                    workersFromDb.Add(newEntry);
                                }
                                // If none of the above conditions are met... then the worker in the DB must be null?
                                else
                                {
                                    throw new DataException("Worker " + name + " does not have a valid worker type.");
                                }
                            }
                        }
                    }
                }

                return workersFromDb;
            }
        }

        /// <summary>
        /// Adds a worker object into the list.
        /// </summary>
        /// <param name="worker">A worker</param>
        /// <returns>true if successful, false if not</returns>
        internal static new bool Add(Worker worker)
        {
            listOfWorkers.Add(worker);
            InsertIntoDb(worker);

            return true;
        }

        /// <summary>
        /// For some data storage methods, refreshing is important. This method is basically the same as access the list for this class though.
        /// </summary>
        /// <returns>List of workers</returns>
        internal static new List<Worker> RefreshList()
        {
            listOfWorkers = AllWorkers;
            return listOfWorkers;
        }

        /// <summary>
        /// Function to add a new worker to the worker database
        /// </summary>
        /// <param name="insertWorker">a worker object to be inserted</param>
        /// <returns>true if successful</returns>
        private static bool InsertIntoDb(Worker insertWorker)
        {
            // Store the error state for this DB transaction.
            bool isError = false;
            Exception dbError = new Exception();
            // Create return value
            bool returnValue = false;

            try
            {
                // Declare the SQL connection
                SqlConnection dbConnection = new SqlConnection(GetConnectionString());

                // Create new SQL command and assign it paramaters
                SqlCommand command = new SqlCommand("INSERT INTO [WorkersTable] VALUES(@name, @messages, @salary, @rate, @hours, @pay, @entryDate)", dbConnection);

                // Set the values for the parameters in the query above.
                command.Parameters.AddWithValue("@name", insertWorker.Name);
                command.Parameters.AddWithValue("@messages", insertWorker.Messages); 
                command.Parameters.AddWithValue("@salary", insertWorker.Salary);
                command.Parameters.AddWithValue("@rate", insertWorker.Rate);
                command.Parameters.AddWithValue("@hours", insertWorker.Hours);
                command.Parameters.AddWithValue("@pay", insertWorker.Pay);
                // TO DO This line assumes the worker class has no Date property. Careful!
                command.Parameters.AddWithValue("@entryDate", DateTime.Now);

                dbConnection.Open();
                returnValue = (command.ExecuteNonQuery() == 1);
                dbConnection.Close();
            }
            catch (Exception error)
            {
                isError = true;
                dbError = error;
            }
            if (isError)
            {
                throw dbError;
            }

            // Return the true if this worked, false if it failed
            return returnValue;
        }

        
    }
}
