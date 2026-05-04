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
      _obj.Name = "sdasd".CharCount('s').ToString();
      
      var banks = Sungero.Parties.Banks.GetAll();
      var bankIds = banks.GetEEntityIds<Sungero.Parties.IBank>();
      
      _obj.Name += string.Join(", ", bankIds.ToArray());
    }

  }
}