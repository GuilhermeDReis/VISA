using System;
using System.Collections.Generic;
using System.Web;
using Aquarium.Data;

namespace Visa.ControllersCode
{
    public class SIS_PARAMETRO : BusinessRules, IActionHandler
    {
        [RowFilter("SIS_PARAMETRO", "grid", "ID_APLICACAO", RowFilterOperation.Equal)]
        public Int32 Aplicacao {
            get {
                return 3;
            }
        }

        #region IActionHandler Members        

        void IActionHandler.BeforeSqlAction(ActionArgs args, ActionResult result)
        {
            args["ID_APLICACAO"].Modified = true;
            args["ID_APLICACAO"].NewValue = 3;

        }        

        #endregion
    }
}
