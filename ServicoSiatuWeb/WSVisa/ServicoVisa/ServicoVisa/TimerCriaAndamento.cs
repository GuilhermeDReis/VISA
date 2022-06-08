using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using System.Web;


namespace ServicoVisa
{
    public class TimerCriaAndamento
    {
        private Timer _timer;
        private object _lock = new object();

        private static TimerCriaAndamento _instance;

        public static TimerCriaAndamento Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new TimerCriaAndamento();
                return _instance;
            }
        }

        private TimerCriaAndamento()
        { }

        public void Iniciar()
        {
            if (_timer != null)
                return;

            _timer = new Timer(5 * 60 * 1000);
            _timer.Elapsed += new ElapsedEventHandler(_timer_Elapsed);
            _timer.Start();
        }

        void _timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            lock (_lock)
            {
                var lista = Singleton<VsFilaErroAndamentoErpBLL>.Instance.RetornaListaAguardandoAndamento();
                foreach(var item in lista)
                {
                    Singleton<VsFilaErroAndamentoErpBLL>.Instance.CriaAndamento(item);
                }
            }
        }


    }
}