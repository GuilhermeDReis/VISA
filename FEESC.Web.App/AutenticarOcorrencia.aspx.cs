using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework.BLL;
using FEESC.Framework;
using System.Net;
using System.IO;
using System.Text;

namespace Visa
{
    public partial class AutenticarOcorrencia : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var usuarioLogado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            //HttpWebRequest request = (HttpWebRequest)WebRequest.Create("http://localhost:56814/Autenticar.aspx");
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create("http://feesc-virtual1/ocorrencias/Autenticar.aspx");
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.Accept = "Accept=text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";
            request.KeepAlive = true;
            request.Headers.Add("Keep-Alive: 300");

            var content = string.Format("{0}@{1}", usuarioLogado.Login, usuarioLogado.Senha);
            byte[] _byteVersion = Encoding.ASCII.GetBytes(content);

            request.ContentLength = _byteVersion.Length;

            Stream stream = request.GetRequestStream();
            stream.Write(_byteVersion, 0, _byteVersion.Length);
            stream.Close();

            try
            {

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    var ret = reader.ReadToEnd();
                    if (ret != "error")
                    {
                        Response.Redirect("http://feesc-virtual1/ocorrencias/Default.aspx?" + ret, false);
                        //Response.Redirect("http://localhost:56814/Default.aspx?" + ret, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}
