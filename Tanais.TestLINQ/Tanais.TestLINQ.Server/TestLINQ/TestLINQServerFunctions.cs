using System;
using System.Collections.Generic;
using System.Linq;
using Sungero.Core;
using Sungero.CoreEntities;
using Tanais.TestLINQ.TestLINQ;
using System.IO;

namespace Tanais.TestLINQ.Server
{
  partial class TestLINQFunctions
  {
    [Remote]
    public void GetConfigXML()
    {
      var baseDirectory = AppDomain.CurrentDomain.BaseDirectory; // "C:\rx_ver\261\etc\_261\_builds_bin\SungeroWebServer\"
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