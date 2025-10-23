using Serilog.Events;
using Serilog.Formatting;
using System.Text.Json;
using System.Xml;

namespace Services
{
    public class CustomJsonFormatter : ITextFormatter
    {
        public void Format(LogEvent logEvent, TextWriter output)
        {
            //Begin writing logs to Json format
            output.WriteLine("{");

            //Adds log level
            output.WriteLine($"\t\"Level\": \"{logEvent.Level}\",");

            //Special line to add timestamp at the end
            output.WriteLine($"\t\"Time\": \"{logEvent.Timestamp:dd/MM/yyyy HH:mm:ss}\",");

            //Adds log message
            output.WriteLine($"\t\"Message\": \"{logEvent.MessageTemplate.Text}\"{(logEvent.Properties.Count() > 0 ? "," : "")}");

            if (logEvent.Properties.Count() > 0)
            {

                output.WriteLine("\t\"Data\": {");

                //Explecitely adding name here because of order issues in property list
                if (logEvent.Properties.ContainsKey("Name"))
                {
                    string nameValue = logEvent.Properties["Name"].ToString().Trim('"');  //Remove not wanted quotes
                    output.WriteLine($"\t\t\"Name\": \"{nameValue}\",");
                }

                //Adds the other properties except "Name" to avoid repetition
                for (int i = 0; i < logEvent.Properties.Count; i++)
                {
                    if (logEvent.Properties.Keys.ElementAt(i) != "Name")
                    {
                        string propertyValue = logEvent.Properties.Values.ElementAt(i).ToString().Trim('"').Replace("\\", "\\\\");  // Remove not wanted quotes
                        output.WriteLine($"\t\t\"{logEvent.Properties.Keys.ElementAt(i)}\": \"{propertyValue}\"{(i == logEvent.Properties.Count - 1 ? "" : ",")}");
                    }
                }

                output.WriteLine("\t}");
            }

            output.WriteLine("},");
        }
    }
}