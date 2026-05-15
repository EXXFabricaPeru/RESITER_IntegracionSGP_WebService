using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

namespace WSIntegracionSAP_SGP
{
    /// <summary>
    /// Summary description for IntegracionSAP_SGP
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class IntegracionSAP_SGP : System.Web.Services.WebService
    {

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string Authentication(string Usuario, string Contraseña, String DNI)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.Authentication(Usuario, Contraseña, DNI);
        }

        ////[WebMethod]
        ////[ScriptMethod(UseHttpGet = true)]
        ////public string getDb(string Usuario, string Contraseña)
        ////{
        ////    return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.Authentication(Usuario, Contraseña);
        ////}
        
        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string Read_All_Suppliers(string Token, string FechaInicial, String FechaFinal, String Estado)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.Read_All_Suppliers(Token, FechaInicial, FechaFinal, Estado);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string InvoicePaymentToImpData(string Token, string FechaInicial, String FechaFinal, string TipoDoc, string EstadoPago)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.InvoicePaymentToImpData(Token, FechaInicial, FechaFinal, TipoDoc, EstadoPago);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string ReadInvoiceDemandForPayment(string Token, string FechaInicial, String FechaFinal, string TipoDoc)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.ReadInvoiceDemandForPayment(Token, FechaInicial, FechaFinal, TipoDoc);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string ReadInvoicePayment(string Token, string FechaInicial, string FechaFinal, string TipoDoc)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.ReadInvoicePayment(Token, FechaInicial, FechaFinal, TipoDoc);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string ReadInvoiceAccounted(string Token, string FechaInicial, string FechaFinal, String TipoDoc)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.ReadInvoiceAccounted(Token, FechaInicial, FechaFinal, TipoDoc);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string ReadInvoicePurchaseOrdersOldN1(string Token, string FechaInicial, string FechaFinal, string EstadoOC)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.ReadInvoicePurchaseOrdersOldN1(Token, FechaInicial, FechaFinal, EstadoOC);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string ReadInvoicePurchaseOrdersReceived(string Token, string FechaInicial, string FechaFinal, string EstadoOC)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.ReadInvoicePurchaseOrdersReceived(Token, FechaInicial, FechaFinal, EstadoOC);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string ReadInvoicePurchaseOrdersOldN2(string Token, string FechaInicial, string FechaFinal, string EstadoOC, string NumeroOC, string LineasMax)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.ReadInvoicePurchaseOrdersOldN2(Token, FechaInicial,  FechaFinal,  EstadoOC, NumeroOC, LineasMax);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string ReadCurrencyInfo(string Token)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.ReadCurrencyInfo(Token);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string GetTypeDocuments(string Token,string DNI)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.GetTypeDocuments(Token,DNI);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string GetExchangeRateByDate(string Token, string FechaInicial, string FechaFinal)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.GetExchangeRateByDate(Token, FechaInicial, FechaFinal);
        }

        [WebMethod]
        [ScriptMethod(UseHttpGet = true)]
        public string GetZonaUsuario(string Token, string codUsuario)
        {
            return WSIntegracionSAP_SGP.Logica.IntegracionSAP_SGP.GetZonaUsuario(Token, codUsuario);
        }


        //[WebMethod]
        //[ScriptMethod(UseHttpGet = true)]
        //public string ReadInvoiceAccounted()
        //{
        //    return WSAcuseRecibo.Logica.AcuseRecibo.ReadInvoiceAccounted();
        //}
    }
}
