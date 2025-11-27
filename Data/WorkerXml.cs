/* WorkerXml.cs for UnifiedWorkerDb
 * Author:  Kyle Chapman
 * Created: October 6, 2022
 * Updated: November 1, 2022
 * Description:
 * This is data class that will store Workers in an XML file.
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace UnifiedWorkerDb
{
    class WorkerXml : WorkerList
    {
        private static string filename = "workers.xml";
        //private static List<SalariedWorker> workerList = new List<SalariedWorker>();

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

            var serializer = new System.Xml.Serialization.XmlSerializer(listOfWorkers.GetType());

            StreamWriter sw = new StreamWriter(filename);

            serializer.Serialize(sw, listOfWorkers);

            return true;
        }

        /// <summary>
        /// Refreshes the list of workers from the file
        /// </summary>
        /// <returns>List of workers</returns>
        internal static new List<Worker> RefreshList()
        {
            List<Worker> refreshedList = new List<Worker>();

            // Using a FileStream, create an XmlTextReader.
            Stream fs = new FileStream(filename, FileMode.Open);
            XmlReader reader = new XmlTextReader(fs);
            XmlSerializer serializer = new XmlSerializer(refreshedList.GetType());
            
            if (serializer.CanDeserialize(reader))
            {
                // Call the Deserialize method to restore the object's state.
                refreshedList = (List<Worker>)serializer.Deserialize(reader);
            }
            fs.Close();

            listOfWorkers = refreshedList;
            return refreshedList;
        }

    }
}
