using System;
using System.Collections.Generic;
using System.Linq;
using Sungero.Core;
using Sungero.CoreEntities;
using Tanais.TestLINQ.TestLINQ;
using System.IO;
using System.Runtime.InteropServices;

namespace Tanais.TestLINQ.Server
{
  partial class TestLINQFunctions
  {
    [Remote]
    public void GetConfigXML()
    {
      var configFileName = string.Empty;
      var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
      
      if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
      {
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
      else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
      {
        // В config.yml должкн быть смонтирован файл config.yml.
        configFileName = @"/tmp/config.yml";
        _obj.ConfigYML = File.Exists(configFileName)
          ? File.ReadAllText(configFileName)
          : baseDirectory;
      }
    }
  }
}