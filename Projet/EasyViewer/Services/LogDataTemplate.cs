using System.Xml;
using System.Xml.Serialization;

namespace Services
{
    public class LogDataTemplate
    {
        public string Date { get; set; }
        public string Level { get; set; }
        public string Message { get; set; }

        public object? Data { get; set; }

        public LogDataTemplate() { }
        public LogDataTemplate(LogDataTemplateXML log)
        {
            Date = log.Date;
            Level = log.Level;
            Message = log.Message;
            Data = log.Data;
        }
    }
    
    public class LogDataTemplateXML
    {
        public string Date { get; set; }
        public string Level { get; set; }
        public string Message { get; set; }


        [XmlElement("Data")]
        public XmlElement? Data { get; set; }

        public LogDataTemplateXML() { }
        public LogDataTemplateXML(LogDataTemplate log)
        {
            Date = log.Date;
            Level = log.Level;
            Message = log.Message;

            if (log.Data != null)
            {
                var xmlSerializer = new XmlSerializer(log.Data.GetType());
                using (var stringWriter = new StringWriter())
                {
                    using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true }))
                    {
                        xmlSerializer.Serialize(xmlWriter, log.Data);
                    }

                    var xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(stringWriter.ToString());
                    Data = xmlDoc.DocumentElement;
                }
            }
        }
    }
}
