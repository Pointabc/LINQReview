using System;
using System.Collections.Generic;
using System.Linq;
using Sungero.Core;
using Sungero.CoreEntities;
using Tanais.TestLINQ.TestLINQ;
using System.IO;
using System.Xml.Linq;

namespace Tanais.TestLINQ.Server
{
  partial class TestLINQFunctions
  {
    [Remote]
    public void GetConfigXML()
    {
      var baseDirectory = AppDomain.CurrentDomain.BaseDirectory; // "C:\rx_ver\261\etc\_261\_builds_bin\SungeroWebServer\"
      var oneMoreBaseDirectory = System.AppContext.BaseDirectory;//AppDomain.CurrentDomain.Ge;
      
      var advancedSignaturesSettings = Sungero.Domain.Server.AppSettings.Instance.AdvancedSignaturesSettings;
      var otherConfigFileName = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "_ConfigSettings.xml");
      /*_obj.ConfigSettings = File.Exists(otherConfigFileName)
        ? File.ReadAllText(otherConfigFileName)
        : $"Файл {otherConfigFileName} не найден";*/
      
      if (File.Exists(otherConfigFileName))
      {
        // Загружаем XML
        XDocument doc = XDocument.Load(otherConfigFileName);

        // Получаем значение атрибута from у элемента import
        string importFrom = doc.Descendants("import")
          .FirstOrDefault()?
          .Attribute("from")?
          .Value;
        
        _obj.ConfigSettings = File.Exists(importFrom)
        ? File.ReadAllText(importFrom)
        : $"Файл {otherConfigFileName} не найден";
      }
      
      var configFileName = string.Empty;
      var searchString = @"etc\";

      var etcIndex = baseDirectory.IndexOf(searchString, StringComparison.OrdinalIgnoreCase);
      if (etcIndex >= 0)
      {
        var directory = baseDirectory.Substring(0, etcIndex + searchString.Length);
        configFileName = System.IO.Path.Combine(directory, "config.yml");
      }
      
      _obj.ConfigYML = File.Exists(configFileName)
        ? File.ReadAllText(configFileName)
        : baseDirectory;
    }
  }
}