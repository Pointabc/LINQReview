using System;
using System.Collections.Generic;
using System.Linq;
using Sungero.Core;
using Sungero.CoreEntities;
using Tanais.TestLINQ.TestLINQ;
using RXExtensions;

namespace Tanais.TestLINQ
{
  partial class TestLINQClientHandlers
  {

    public override void Showing(Sungero.Presentation.FormShowingEventArgs e)
    {
      _obj.Name = $"[{"sdasds".CharCount('s').ToString()}] ";
      
      var banks = Sungero.Parties.Banks.GetAll();
      var provaider = banks.Provider;
      var bankIds = banks.GetQEntityIds<Sungero.Parties.IBank>().Where(x => x < 50);
      
      _obj.Name += string.Join(", ", bankIds.ToArray());
      
      Functions.TestLINQ.Remote.GetConfigXML(_obj);
    }

  }
}