using FEX.Core.Component;
using FEX.Core.Dominio;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

namespace WSIntegracionSAP_SGP.Logica
{
    public class items2
    {
        public items2(string _RutProveedor, string _TipoOperacion, string _Tdoc, string _DocumentNumber, string _FecReg, string _EstadoPago)
        {
            RutProveedor = _RutProveedor;
            TipoOperacion = _TipoOperacion;
            Tdoc = _Tdoc;
            DocumentNumber = _DocumentNumber;
            FecReg = _FecReg;
            EstadoPago = _EstadoPago;
        }

        public string RutProveedor { get; set; }
        public string TipoOperacion { get; set; }
        public string Tdoc { get; set; }
        public string DocumentNumber { get; set; }
        public string FecReg { get; set; }
        public string EstadoPago { get; set; }
    }
    public class items3
    {
        public items3(string _EntRut, string _EntRazonSocial, string _Estado, string _EntSucDescripcion, string _EntDirDireccion, string _CmuNombre, string _RegNombre, string _EntSucNumero, string _pFormaPagoId, string _instCod, string _EntSucInstSuc, string _EntSucCodCtaCteBco, string _EntConNombres, string _EntConApePaterno, string _EntConApeMaterno, string _EntConSexo, string _EntConGlosaCargo, string _EntConMail, string _ProcesoCod, string _Estado_Reg)
        {
            EntRut = _EntRut;
            EntRazonSocial = _EntRazonSocial;
            Estado = _Estado;
            EntSucDescripcion = _EntSucDescripcion;
            EntDirDireccion = _EntDirDireccion;
            CmuNombre = _CmuNombre;
            RegNombre = _RegNombre;
            EntSucNumero = _EntSucNumero;
            pFormaPagoId = _pFormaPagoId;
            instCod = _instCod;
            EntSucInstSuc = _EntSucInstSuc;
            EntSucCodCtaCteBco = _EntSucCodCtaCteBco;
            EntConNombres = _EntConNombres;
            EntConApePaterno = _EntConApePaterno;
            EntConApeMaterno = _EntConApeMaterno;
            EntConSexo = _EntConSexo;
            EntConGlosaCargo = _EntConGlosaCargo;
            EntConMail = _EntConMail;
            ProcesoCod = _ProcesoCod;
            Estado_Reg = _Estado_Reg;
        }
        public string EntRut { get; set; }
        public string EntRazonSocial { get; set; }
        public string Estado { get; set; }
        public string EntSucDescripcion { get; set; }
        public string EntDirDireccion { get; set; }
        public string CmuNombre { get; set; }
        public string RegNombre { get; set; }
        public string EntSucNumero { get; set; }
        public string pFormaPagoId { get; set; }
        public string instCod { get; set; }
        public string EntSucInstSuc { get; set; }
        public string EntSucCodCtaCteBco { get; set; }
        public string EntConNombres { get; set; }
        public string EntConApePaterno { get; set; }
        public string EntConApeMaterno { get; set; }
        public string EntConSexo { get; set; }
        public string EntConGlosaCargo { get; set; }
        public string EntConMail { get; set; }
        public string ProcesoCod { get; set; }
        public string Estado_Reg { get; set; }

    }

    public class items4
    {
        public items4(string _RutProveedor, string _MontoBruto, string _NombreBeneficiario, string _TipoDocto, string _TipoDoctoId, string _NroDocto, string _NdeRP, string _TdoGlosa, string _DocCceId, string _MovCceId, string _Estado_Requerimiento, string _MovCceCalFecha, string _FechaMov)
        {


            RutProveedor = _RutProveedor;
            MontoBruto = _MontoBruto;
            NombreBeneficiario = _NombreBeneficiario;
            TipoDocto = _TipoDocto;
            TipoDoctoId = _TipoDoctoId;
            NroDocto = _NroDocto;
            NdeRP = _NdeRP;
            TdoGlosa = _TdoGlosa;
            DocCceId = _DocCceId;
            MovCceId = _MovCceId;
            Estado_Requerimiento = _Estado_Requerimiento;
            MovCceCalFecha = _MovCceCalFecha;
            FechaMov = _FechaMov;
        }

        public string RutProveedor { get; set; }
        public string MontoBruto { get; set; }
        public string NombreBeneficiario { get; set; }
        public string TipoDocto { get; set; }
        public string TipoDoctoId { get; set; }
        public string NroDocto { get; set; }
        public string NdeRP { get; set; }
        public string TdoGlosa { get; set; }
        public string DocCceId { get; set; }
        public string MovCceId { get; set; }
        public string Estado_Requerimiento { get; set; }
        public string MovCceCalFecha { get; set; }
        public string FechaMov { get; set; }
    }

    public class items5
    {
        public items5(string _ID_DetalleOC, string _Numero_OC, string _ID_OC, string _Cod_Est_OC, string _Estado_OC, string _Fecha_Proceso, string _Usuario_OC, string _RUT, string _Razon_Social, string _Linea_Det_OC, string _Cod_Est_DetOC, string _Estado_Item_OC, string _Cod_Producto_DetOC, string _Descripcion_Producto_DetOC, string _BodegaCod, string _BodegaDes, string _Cantidad_DetOC, string _PrecioUni_DetOC, string _ValorUni_DetOC, string _ValorTotal_DetOC, string _OpeLogtCabId, string _OpeLogtDetId, string _Cod_Estado_Recep, string _Estado_Recep, string _Fecha_Recep, string _Usuario_Recep, string _ID_Bodega_Recep, string _Cantidad_Origen, string _Cantidad_Entrada_Recep, string _Cantidad_Salida_Recep, string _ValorUni_Origen, string _Cantidad_Recep, string _ValorUni_FactRecep, string _ValorOpe_FactRecep, string _FechaEstado_FactRecep, string _Numero_Factura, string _Fecha_Factura, string _FechaVencimiento_factura, string _FechaMov, string _CodEmpresa)
        {
            ID_DetalleOC = _ID_DetalleOC;
            Numero_OC = _Numero_OC;
            ID_OC = _ID_OC;
            Cod_Est_OC = _Cod_Est_OC;
            Estado_OC = _Estado_OC;
            Fecha_Proceso = _Fecha_Proceso;
            Usuario_OC = _Usuario_OC;
            RUT = _RUT;
            Razon_Social = _Razon_Social;
            Linea_Det_OC = _Linea_Det_OC;
            Cod_Est_DetOC = _Cod_Est_DetOC;
            Estado_Item_OC = _Estado_Item_OC;
            Cod_Producto_DetOC = _Cod_Producto_DetOC;
            Descripcion_Producto_DetOC = _Descripcion_Producto_DetOC;
            BodegaCod = _BodegaCod;
            BodegaDes = _BodegaDes;
            Cantidad_DetOC = _Cantidad_DetOC;
            PrecioUni_DetOC = _PrecioUni_DetOC;
            ValorUni_DetOC = _ValorUni_DetOC;
            ValorTotal_DetOC = _ValorTotal_DetOC;
            OpeLogtCabId = _OpeLogtCabId;
            OpeLogtDetId = _OpeLogtDetId;
            Cod_Estado_Recep = _Cod_Estado_Recep;
            Estado_Recep = _Estado_Recep;
            Fecha_Recep = _Fecha_Recep;
            Usuario_Recep = _Usuario_Recep;
            ID_Bodega_Recep = _ID_Bodega_Recep;
            Cantidad_Origen = _Cantidad_Origen;
            Cantidad_Entrada_Recep = _Cantidad_Entrada_Recep;
            Cantidad_Salida_Recep = _Cantidad_Salida_Recep;
            ValorUni_Origen = _ValorUni_Origen;
            Cantidad_Recep = _Cantidad_Recep;
            ValorUni_FactRecep = _ValorUni_FactRecep;
            ValorOpe_FactRecep = _ValorOpe_FactRecep;
            FechaEstado_FactRecep = _FechaEstado_FactRecep;
            Numero_Factura = _Numero_Factura;
            Fecha_Factura = _Fecha_Factura;
            FechaVencimiento_factura = _FechaVencimiento_factura;
            FechaMov = _FechaMov;
            CodEmpresa = _CodEmpresa;


        }
        public string ID_DetalleOC { get; set; }
        public string Numero_OC { get; set; }
        public string ID_OC { get; set; }
        public string Cod_Est_OC { get; set; }
        public string Estado_OC { get; set; }
        public string Fecha_Proceso { get; set; }
        public string Usuario_OC { get; set; }
        public string RUT { get; set; }
        public string Razon_Social { get; set; }
        public string Linea_Det_OC { get; set; }
        public string Cod_Est_DetOC { get; set; }
        public string Estado_Item_OC { get; set; }
        public string Cod_Producto_DetOC { get; set; }
        public string Descripcion_Producto_DetOC { get; set; }
        public string BodegaCod { get; set; }
        public string BodegaDes { get; set; }
        public string Cantidad_DetOC { get; set; }
        public string PrecioUni_DetOC { get; set; }
        public string ValorUni_DetOC { get; set; }
        public string ValorTotal_DetOC { get; set; }
        public string OpeLogtCabId { get; set; }
        public string OpeLogtDetId { get; set; }

        public string Cod_Estado_Recep { get; set; }
        public string Estado_Recep { get; set; }
        public string Fecha_Recep { get; set; }
        public string Usuario_Recep { get; set; }
        public string ID_Bodega_Recep { get; set; }
        public string Cantidad_Origen { get; set; }
        public string Cantidad_Entrada_Recep { get; set; }
        public string Cantidad_Salida_Recep { get; set; }
        public string ValorUni_Origen { get; set; }
        public string Cantidad_Recep { get; set; }
        public string ValorUni_FactRecep { get; set; }
        public string ValorOpe_FactRecep { get; set; }
        public string FechaEstado_FactRecep { get; set; }
        public string Numero_Factura { get; set; }
        public string Fecha_Factura { get; set; }
        public string FechaVencimiento_factura { get; set; }
        public string FechaMov { get; set; }
        public string CodEmpresa { get; set; }

    }

    public class items6
    {
        public items6(string _ID_DetalleOC, string _Numero_OC, string _ID_OC, string _TipoEntidad, string _Cod_Est_OC, string _Fecha_Proceso, string _Razon_Social)
        {
            ID_DetalleOC = _ID_DetalleOC;
            Numero_OC = _Numero_OC;
            ID_OC = _ID_OC;
            TipoEntidad = _TipoEntidad;
            Cod_Est_OC = _Cod_Est_OC;
            Fecha_Proceso = _Fecha_Proceso;
            Razon_Social = _Razon_Social;
        }
        public string ID_DetalleOC { get; set; }
        public string Numero_OC { get; set; }
        public string ID_OC { get; set; }
        public string TipoEntidad { get; set; }
        public string Cod_Est_OC { get; set; }
        public string Fecha_Proceso { get; set; }
        public string Razon_Social { get; set; }

    }

    public class items1
    {
        public items1(string _RutProveedor, string _TipoDocto, string _NroDocto, string _fecha_pago, string _estado_pago, string _TdoId, string _Fec_estado_Reg)
        {
            RutProveedor = _RutProveedor;
            TipoDocto = _TipoDocto;
            NroDocto = _NroDocto;
            fecha_pago = _fecha_pago;
            estado_pago = _estado_pago;
            TdoId = _TdoId;
            Fec_estado_Reg = _Fec_estado_Reg;
        }
        public string RutProveedor { get; set; }
        public string TipoDocto { get; set; }
        public string NroDocto { get; set; }
        public string fecha_pago { get; set; }
        public string estado_pago { get; set; }
        public string TdoId { get; set; }
        public string Fec_estado_Reg { get; set; }

    }
    public class items7
    {
        public items7(string _ID_DetalleOC, string _Numero_OC, string _ID_OC, string _Cod_Est_OC, string _Estado_OC, string _Fecha_Proceso, string _Usuario_OC, string _RUT, string _Razon_Social, string _Linea_Det_OC, string _Cod_Est_DetOC, string _Estado_Item_OC, string _Cod_Producto_DetOC, string _Descripcion_Producto_DetOC, string _BodegaCod, string _BodegaDes, string _Cantidad_DetOC, string _PrecioUni_DetOC, string _ValorUni_DetOC, string _ValorTotal_DetOC, string _OpeLogtCabId, string _OpeLogtDetId, string _Cod_Estado_Recep, string _Estado_Recep, string _Fecha_Recep, string _Usuario_Recep, string _ID_Bodega_Recep, string _Cantidad_Origen, string _Cantidad_Entrada_Recep, string _Cantidad_Salida_Recep, string _ValorUni_Origen, string _Cantidad_Recep, string _ValorUni_FactRecep, string _ValorOpe_FactRecep, string _FechaEstado_FactRecep, string _Numero_Factura, string _Fecha_Factura, string _FechaVencimiento_factura, string _FechaMov, string _CodEmpresa,
            string _ID_DocOrigen_DetOC, string _Unidad, string _EntSucDescripcion, string _EntDirDireccion, string _EntDirFono, string _EntDirFax, string _Fecha_Entrega, string _UsuarioAprobacion, string _AdqGlosa, string _Glosa_Detalle, string _CondPagoDes, string _MonGlosa, string _ValorTotal, string _TotalDesctoItem, string _ValorTotalDescto, string _TotalDesctoGral, string _DesctoProntoPago, string _TotalFlete, string _TotalAfeIva, string _TotalExeIva, string _IVA, string _TotalIva, string _TotalImpuestoAdi, string _TotalImpuestoOtro, string _TotalRetencion, string _TotalOrdenCompra, string _ValorImptoCombust, string _Item_Det_OC,
            string _EjecutivoCompra, string _CodigoCentroCosto, string _NombreCentroCosto, string _PorcentajeDescuento, string _ValorDescuento, string _TipoMoneda, string _TipoCambio, string _ValorNeto, string _ValorCompuesto, string _EmailUsuario, string _UsuarioActivo)
        {
            ID_DetalleOC = _ID_DetalleOC;
            Numero_OC = _Numero_OC;
            ID_OC = _ID_OC;
            Cod_Est_OC = _Cod_Est_OC;
            Estado_OC = _Estado_OC;
            Fecha_Proceso = _Fecha_Proceso;
            Usuario_OC = _Usuario_OC;
            RUT = _RUT;
            Razon_Social = _Razon_Social;
            Linea_Det_OC = _Linea_Det_OC;
            Cod_Est_DetOC = _Cod_Est_DetOC;
            Estado_Item_OC = _Estado_Item_OC;
            Cod_Producto_DetOC = _Cod_Producto_DetOC;
            Descripcion_Producto_DetOC = _Descripcion_Producto_DetOC;
            BodegaCod = _BodegaCod;
            BodegaDes = _BodegaDes;
            Cantidad_DetOC = _Cantidad_DetOC;
            PrecioUni_DetOC = _PrecioUni_DetOC;
            ValorUni_DetOC = _ValorUni_DetOC;
            ValorTotal_DetOC = _ValorTotal_DetOC;
            OpeLogtCabId = _OpeLogtCabId;
            OpeLogtDetId = _OpeLogtDetId;
            Cod_Estado_Recep = _Cod_Estado_Recep;
            Estado_Recep = _Estado_Recep;
            Fecha_Recep = _Fecha_Recep;
            Usuario_Recep = _Usuario_Recep;
            ID_Bodega_Recep = _ID_Bodega_Recep;
            Cantidad_Origen = _Cantidad_Origen;
            Cantidad_Entrada_Recep = _Cantidad_Entrada_Recep;
            Cantidad_Salida_Recep = _Cantidad_Salida_Recep;
            ValorUni_Origen = _ValorUni_Origen;
            Cantidad_Recep = _Cantidad_Recep;
            ValorUni_FactRecep = _ValorUni_FactRecep;
            ValorOpe_FactRecep = _ValorOpe_FactRecep;
            FechaEstado_FactRecep = _FechaEstado_FactRecep;
            Numero_Factura = _Numero_Factura;
            Fecha_Factura = _Fecha_Factura;
            FechaVencimiento_factura = _FechaVencimiento_factura;
            FechaMov = _FechaMov;
            CodEmpresa = _CodEmpresa;
            ID_DocOrigen_DetOC = _ID_DocOrigen_DetOC;
            Unidad = _Unidad;
            EntSucDescripcion = _EntSucDescripcion;
            EntDirDireccion = _EntDirDireccion;
            EntDirFono = _EntDirFono;
            EntDirFax = _EntDirFax;
            Fecha_Entrega = _Fecha_Entrega;
            UsuarioAprobacion = _UsuarioAprobacion;
            AdqGlosa = _AdqGlosa;
            Glosa_Detalle = _Glosa_Detalle;
            CondPagoDes = _CondPagoDes;
            MonGlosa = _MonGlosa;
            ValorTotal = _ValorTotal;
            TotalDesctoItem = _TotalDesctoItem;
            ValorTotalDescto = _ValorTotalDescto;
            TotalDesctoGral = _TotalDesctoGral;
            DesctoProntoPago = _DesctoProntoPago;
            TotalFlete = _TotalFlete;
            TotalAfeIva = _TotalAfeIva;
            TotalExeIva = _TotalExeIva;
            IVA = _IVA;
            TotalIva = _TotalIva;
            TotalImpuestoAdi = _TotalImpuestoAdi;
            TotalImpuestoOtro = _TotalImpuestoOtro;
            TotalRetencion = _TotalRetencion;
            TotalOrdenCompra = _TotalOrdenCompra;
            ValorImptoCombust = _ValorImptoCombust;
            Item_Det_OC = _Item_Det_OC;

            EjecutivoCompra = _EjecutivoCompra;
            CodigoCentroCosto = _CodigoCentroCosto;
            NombreCentroCosto = _NombreCentroCosto;
            PorcentajeDescuento = _PorcentajeDescuento;
            ValorDescuento = _ValorDescuento;
            TipoMoneda = _TipoMoneda;
            TipoCambio = _TipoCambio;
            ValorNeto = _ValorNeto;
            ValorCompuesto = _ValorCompuesto;
            EmailUsuario = _EmailUsuario;
            UsuarioActivo = _UsuarioActivo;
        }


        public string ID_DetalleOC { get; set; }
        public string Numero_OC { get; set; }
        public string ID_OC { get; set; }
        public string Cod_Est_OC { get; set; }
        public string Estado_OC { get; set; }
        public string Fecha_Proceso { get; set; }
        public string Usuario_OC { get; set; }
        public string RUT { get; set; }
        public string Razon_Social { get; set; }
        public string Linea_Det_OC { get; set; }
        public string Cod_Est_DetOC { get; set; }
        public string Estado_Item_OC { get; set; }
        public string Cod_Producto_DetOC { get; set; }
        public string Descripcion_Producto_DetOC { get; set; }
        public string BodegaCod { get; set; }
        public string BodegaDes { get; set; }
        public string Cantidad_DetOC { get; set; }
        public string PrecioUni_DetOC { get; set; }
        public string ValorUni_DetOC { get; set; }
        public string ValorTotal_DetOC { get; set; }
        public string OpeLogtCabId { get; set; }
        public string OpeLogtDetId { get; set; }

        public string Cod_Estado_Recep { get; set; }
        public string Estado_Recep { get; set; }
        public string Fecha_Recep { get; set; }
        public string Usuario_Recep { get; set; }
        public string ID_Bodega_Recep { get; set; }
        public string Cantidad_Origen { get; set; }
        public string Cantidad_Entrada_Recep { get; set; }
        public string Cantidad_Salida_Recep { get; set; }
        public string ValorUni_Origen { get; set; }
        public string Cantidad_Recep { get; set; }
        public string ValorUni_FactRecep { get; set; }
        public string ValorOpe_FactRecep { get; set; }
        public string FechaEstado_FactRecep { get; set; }
        public string Numero_Factura { get; set; }
        public string Fecha_Factura { get; set; }
        public string FechaVencimiento_factura { get; set; }
        public string FechaMov { get; set; }
        public string CodEmpresa { get; set; }
        public string ID_DocOrigen_DetOC { get; set; }
        public string EntSucDescripcion { get; set; }
        public string Unidad { get; set; }
        public string EntDirDireccion { get; set; }
        public string EntDirFono { get; set; }
        public string EntDirFax { get; set; }
        public string Fecha_Entrega { get; set; }
        public string UsuarioAprobacion { get; set; }
        public string AdqGlosa { get; set; }
        public string Glosa_Detalle { get; set; }

        public string CondPagoDes { get; set; }

        public string MonGlosa { get; set; }
        public string ValorTotal { get; set; }
        public string TotalDesctoItem { get; set; }
        public string ValorTotalDescto { get; set; }
        public string TotalDesctoGral { get; set; }
        public string DesctoProntoPago { get; set; }
        public string TotalFlete { get; set; }
        public string TotalAfeIva { get; set; }
        public string TotalExeIva { get; set; }
        public string IVA { get; set; }
        public string TotalIva { get; set; }
        public string TotalImpuestoAdi { get; set; }
        public string TotalImpuestoOtro { get; set; }
        public string TotalRetencion { get; set; }
        public string TotalOrdenCompra { get; set; }
        public string ValorImptoCombust { get; set; }
        public string Item_Det_OC { get; set; }


        public string EjecutivoCompra { get; set; }
        public string CodigoCentroCosto { get; set; }
        public string NombreCentroCosto { get; set; }
        public string PorcentajeDescuento { get; set; }
        public string ValorDescuento { get; set; }
        public string TipoMoneda { get; set; }
        public string TipoCambio { get; set; }
        public string ValorNeto { get; set; }
        public string ValorCompuesto { get; set; }
        public string EmailUsuario { get; set; }
        public string UsuarioActivo { get; set; }


    }

    public class items
    {
        public items(string _RutProveedor, string _TdoId, string _TipoDocto, string _NroDocto, string _FechaMov)
        {
            RutProveedor = _RutProveedor;
            TdoId = _TdoId;
            TipoDocto = _TipoDocto;
            NroDocto = _NroDocto;
            FechaMov = _FechaMov;
        }
        public string RutProveedor { get; set; }
        public string TdoId { get; set; }
        public string TipoDocto { get; set; }
        public string NroDocto { get; set; }
        public string FechaMov { get; set; }
    }

    public class IntegracionSAP_SGP
    {
        private static readonly string logFilePath = "C:\\logs\\WebServiceLog.txt";
        ////static string token;
        ////public static string getDb(string _idEnum)
        ////{
        ////    SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);

        ////    String strRetorno = yourconn.DataSource;


        ////    switch (_idEnum)
        ////    {
        ////        case "0":
        ////            strRetorno = "<BaseDatos><DB ID=\"1\">" + "SBOQA16_FEX" + "</DB><DB ID=\"2\">" + "SBORESITERFEX" + "</DB><DB ID=\"Else\">" + "SBORST" + "</DB></DatosProveedor>";
        ////            break;
        ////        case "1":
        ////            strRetorno = "SBOQA16_FEX";
        ////            break;
        ////        case "2":
        ////            strRetorno = "SBORESITERFEX";
        ////            break;
        ////        default:
        ////            strRetorno = "SBORST";
        ////        break;
        ////    }
        ////    return strRetorno;

        ////}

        //////////public static bool IntegracionAcuse_Guardar(string _RUC, string _cufe, string _resp)
        //////////{
        //////////    FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
        //////////    FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
        //////////    ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();

        //////////    ExxisCorePortal.DBServer.BaseDatos = "FEX_COLOMBIA_AR";
        //////////    ExxisCorePortal.DBServer.Servidor = serverName();
        //////////    ExxisCorePortal.DBServer.Usuario = "sa";
        //////////    ExxisCorePortal.DBServer.Pass = "Sa123456";
        //////////    ExxisCorePortal.DBServer.DriverConex = "SQL Server Native Client 11.0";
        //////////    ExxisCorePortal.DBServer.sDbServerType = "7";

        //////////    if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
        //////////    {
        //////////        List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
        //////////        lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@RUC", typeof(string), _RUC, false));
        //////////        lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@cufe", typeof(string), _cufe, false));
        //////////        lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@resp", typeof(string), _resp, false));

        //////////        bool retorno = false;
        //////////        try
        //////////        {
        //////////            retorno = FEX.Core.Access.FEXDataAccess.DBHelper.EjecutarProcedimiento(ExxisCorePortal.DBServer, "IntegraAcuseRecibo(?,?,?)", lstParam, false);
        //////////            //retorno = FEX.Core.Access.FEXDataAccess.DBHelper.EjecutarProcedimiento(ExxisCorePortal.DBServer, "RegistraTxEmision(?,?,?)", lstParam, false);
        //////////        }

        //////////        catch (Exception ex)
        //////////        {
        //////////            retorno = false;
        //////////        }

        //////////        ExxisCorePortal = null;
        //////////        ExxisConexPortal = null;
        //////////        return true;
        //////////    }
        //////////    else
        //////////    {
        //////////        return false;
        //////////    }
        //////////}




        public static string Read_All_Suppliers(string Tokem, string FechaInicial, String FechaFinal, string Estado)
        {
            try
            {

                List<items3> ItemsSuppliers = new List<items3>();
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                // string strRetorno = string.Empty;
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();
                //  ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer);
                bool conecOK = ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer);
                string errorconect = ExxisConexPortal.CnnErrorDetalle;
                if (conecOK)
                {
                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam3 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                    lstParam3.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@Tokem", typeof(string), Tokem, false));
                    System.Data.DataTable dtRetorno2;
                    try
                    {
                        dtRetorno2 = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", lstParam3, false);
                    }
                    catch (Exception ex)
                    {

                        dtRetorno2 = new System.Data.DataTable();
                    }



                    if (dtRetorno2.Rows.Count > 0)
                    {
                        foreach (System.Data.DataRow item in dtRetorno2.Rows)
                        {
                            ExxisCorePortal.DBServer.BaseDatos = item["DBCompany"].ToString();
                            //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                            // ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(), item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(), item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                        }

                        if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                        {

                            //Codigo si el token es valido
                            if (FechaInicial == "")
                            {
                                FechaInicial = "15550101";
                            }
                            if (FechaFinal == "")
                            {
                                FechaFinal = Convert.ToString(DateTime.Now);
                                FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                            }
                            if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                            {
                                return "Fecha Final no puede ser mayor a Fecha Inicial";
                            }
                            if (Estado != "" && Estado != null && Estado != "A" && Estado != "a" && Estado != "I" && Estado != "i")
                            {
                                return "Debe Ingresar Estado  A ó I  para proveedores respectivamente Activos o Inactivos";
                            }
                            if (Estado == "A" || Estado == "a")
                            {
                                Estado = "N";
                            }
                            if (Estado == "I" || Estado == "i")
                            {
                                Estado = "Y";
                            }
                            List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaInicial", typeof(string), FechaInicial, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFinal", typeof(string), FechaFinal, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@Estado", typeof(string), Estado, false));


                            System.Data.DataTable dtRetorno;
                            try
                            {
                                dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_PROVEEDORES_Obtener(?,?,?)", lstParam, false);
                            }
                            catch (Exception ex)
                            {

                                dtRetorno = new System.Data.DataTable();
                            }

                            ExxisCorePortal = null;
                            ExxisConexPortal = null;

                            if (dtRetorno.Rows.Count > 0)
                            {
                                foreach (System.Data.DataRow item in dtRetorno.Rows)
                                {

                                    //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                                    ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(),
                                    item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(),
                                    item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                                }

                            }
                            else
                            {
                                return "No se encontraron datos con los parámetros indicados";

                                //  strRetorno = string.Empty;
                            }

                            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                            serializer.MaxJsonLength = 500000000;
                            var json = serializer.Serialize(ItemsSuppliers);
                            //  var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ItemsSuppliers);
                            return json;
                            //  return strRetorno;
                        }
                        else
                        {
                            return "Token vencido, favor generar uno nuevo para continuar";
                        }

                    }
                    else
                    {
                        return "Token vencido, favor generar uno nuevo para continuar";
                    }
                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos " + errorconect;
                    //                     return string.Empty;
                }
            }
            catch (Exception ex)
            {

                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //throw;
            }

        }

        //String Cx = ConfigurationManager.ConnectionStrings["CNX"].ConnectionString;
        public static string InvoicePaymentToImpData(string tokem, string FechaInicial, string FechaFinal, string TipoDoc, string EstadoPago)
        {
            try
            {

                List<items2> ItemsSuppliers = new List<items2>();
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                //   string strRetorno = string.Empty;
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();

                if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {

                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam3 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                    lstParam3.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@tokem", typeof(string), tokem, false));


                    System.Data.DataTable dtRetorno2;
                    try
                    {
                        dtRetorno2 = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", lstParam3, false);
                    }
                    catch (Exception ex)
                    {

                        dtRetorno2 = new System.Data.DataTable();

                    }



                    if (dtRetorno2.Rows.Count > 0)
                    {
                        foreach (System.Data.DataRow item in dtRetorno2.Rows)
                        {
                            ExxisCorePortal.DBServer.BaseDatos = item["DBCompany"].ToString();
                            //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                            // ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(), item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(), item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                        }

                        if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                        {
                            //Codigo si el token es valido
                            if (FechaInicial == "")
                            {
                                FechaInicial = "15550101";
                            }
                            if (FechaFinal == "")
                            {
                                FechaFinal = Convert.ToString(DateTime.Now);
                                FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                            }
                            if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                            {
                                return "Fecha Final no puede ser mayor a Fecha Inicial";
                            }
                            if (EstadoPago != "c" && EstadoPago != "a" && EstadoPago != "A" && EstadoPago != "C" && EstadoPago != null && EstadoPago != "")
                            {
                                return "Debe Ingresar Estado de Pago A ó C para compras respectivamente Abiertas o Cerradas";
                            }
                            if (EstadoPago == "A" || EstadoPago == "a")
                            {
                                EstadoPago = "O";
                            }
                            if (EstadoPago == "C" || EstadoPago == "c")
                            {
                                EstadoPago = "C";
                            }
                            else if (EstadoPago == null || EstadoPago == "")
                            {
                                EstadoPago = "";
                            }

                            if (TipoDoc != "01" && TipoDoc != "" && TipoDoc != "02" && TipoDoc != "03" && TipoDoc != "05" && TipoDoc != "07" && TipoDoc != "1" && TipoDoc != "2" && TipoDoc != "3" && TipoDoc != "5" && TipoDoc != "7" && TipoDoc != "10" && TipoDoc != "12" && TipoDoc != "13" && TipoDoc != "14" && TipoDoc != "15" && TipoDoc != "16" && TipoDoc != "33" && TipoDoc != "34" && TipoDoc != "35" && TipoDoc != "39" && TipoDoc != "56" && TipoDoc != "61" && TipoDoc != "99" && TipoDoc != "?" && TipoDoc != null && TipoDoc != "801")
                                return "No se encontraron registros para el tipo de documento indicado";
                            List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaInicial", typeof(string), FechaInicial, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFinal", typeof(string), FechaFinal, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@TipoDoc", typeof(string), TipoDoc, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@EstadoPago", typeof(string), EstadoPago, false));
                            System.Data.DataTable dtRetorno;
                            try
                            {
                                dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_FACTURAS_Obtener(?,?,?,?)", lstParam, false);
                            }
                            catch (Exception ex)
                            {
                                dtRetorno = new System.Data.DataTable();

                            }
                            ExxisCorePortal = null;
                            ExxisConexPortal = null;
                            if (dtRetorno.Rows.Count > 0)
                            {
                                foreach (System.Data.DataRow item in dtRetorno.Rows)
                                {
                                    //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                                    ItemsSuppliers.Add(new items2(item["RutProveedor"].ToString(), item["TipoOperacion"].ToString(), item["Tdoc"].ToString(), item["DocumentNumber"].ToString(), item["FecReg"].ToString(), item["EstadoPago"].ToString()));
                                }
                            }
                            else
                            {
                                return "No se encontraron datos con los parámetros indicados";
                                //  strRetorno = string.Empty;
                            }
                            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                            serializer.MaxJsonLength = 500000000;
                            var json = serializer.Serialize(ItemsSuppliers);
                            //  var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ItemsSuppliers);
                            return json;
                            //  return strRetorno;
                        }
                        else
                        {
                            return "Token vencido, favor generar uno nuevo para continuar";
                        }
                    }
                    else
                    {
                        return "Token vencido, favor generar uno nuevo para continuar";
                    }

                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos";
                    //                     return string.Empty;
                }

            }
            catch (Exception ex)
            {

                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //throw;
            }
        }

        public static string ReadInvoiceDemandForPayment(string tokem, string FechaInicial, string FechaFinal, string TipoDoc)
        {
            try
            {

                List<items4> ItemsSuppliers = new List<items4>();
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                string strRetorno = string.Empty;
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();

                if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam3 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                    lstParam3.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@tokem", typeof(string), tokem, false));


                    System.Data.DataTable dtRetorno2;
                    try
                    {
                        dtRetorno2 = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", lstParam3, false);
                    }
                    catch (Exception ex)
                    {

                        dtRetorno2 = new System.Data.DataTable();

                    }



                    if (dtRetorno2.Rows.Count > 0)
                    {
                        foreach (System.Data.DataRow item in dtRetorno2.Rows)
                        {
                            ExxisCorePortal.DBServer.BaseDatos = item["DBCompany"].ToString();
                            //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                            // ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(), item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(), item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                        }

                        if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                        {

                            if (FechaInicial == "")
                            {
                                FechaInicial = "15550101";
                            }
                            if (FechaFinal == "")
                            {
                                FechaFinal = Convert.ToString(DateTime.Now);
                                FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                            }
                            if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                            {
                                return "Fecha Final no puede ser mayor a Fecha Inicial";
                            }
                            if (TipoDoc != "01" && TipoDoc != "" && TipoDoc != "02" && TipoDoc != "03" && TipoDoc != "05" && TipoDoc != "07" && TipoDoc != "1" && TipoDoc != "2" && TipoDoc != "3" && TipoDoc != "5" && TipoDoc != "7" && TipoDoc != "10" && TipoDoc != "12" && TipoDoc != "13" && TipoDoc != "14" && TipoDoc != "15" && TipoDoc != "16" && TipoDoc != "33" && TipoDoc != "34" && TipoDoc != "35" && TipoDoc != "39" && TipoDoc != "56" && TipoDoc != "61" && TipoDoc != "99" && TipoDoc != "?" && TipoDoc != null && TipoDoc != "801")
                                return "No se encontraron registros para el tipo de documento indicado";
                            List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaInicial", typeof(string), FechaInicial, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFinal", typeof(string), FechaFinal, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@TipoDoc", typeof(string), TipoDoc, false));

                            System.Data.DataTable dtRetorno;
                            try
                            {
                                dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_FACTDEMND_Obtener(?,?,?)", lstParam, false);
                            }
                            catch (Exception ex)
                            {
                                dtRetorno = new System.Data.DataTable();
                            }

                            ExxisCorePortal = null;
                            ExxisConexPortal = null;

                            if (dtRetorno.Rows.Count > 0)
                            {
                                foreach (System.Data.DataRow item in dtRetorno.Rows)
                                {
                                    //                            strRetornum>" + item["FolioNum"].ToString() + "</FolioNum>" + "<DocDate>" + item["DocDate"].ToString() + "</DocDate><DocStatus>" + item["DocStatus"].ToString() + "</DocStatus><Indicator>" + item["Indicator"].ToString() + "</Indicator></DatosProveedor>";
                                    ItemsSuppliers.Add(new items4(item["RutProveedor"].ToString(), item["MontoBruto"].ToString(), item["NombreBeneficiario"].ToString(), item["TipoDocto"].ToString(), item["TipoDoctoId"].ToString(), item["NroDocto"].ToString(), item["NdeRP"].ToString(), item["TdoGlosa"].ToString(), item["DocCceId"].ToString(), item["MovCceId"].ToString(), item["Estado_Requerimiento"].ToString(), item["MovCceCalFecha"].ToString(), item["FechaMov"].ToString()));
                                }
                            }
                            else
                            {
                                return "No se encontraron datos con los parámetros indicados";

                                //  strRetorno = string.Empty;
                            }

                            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                            serializer.MaxJsonLength = 500000000;
                            var json = serializer.Serialize(ItemsSuppliers);
                            //  var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ItemsSuppliers);
                            return json;
                            //  return strRetorno;
                        }
                        else
                        {
                            return "Token vencido, favor generar uno nuevo para continuar";
                        }
                    }
                    else
                    {
                        return "Token vencido, favor generar uno nuevo para continuar";
                    }
                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos";
                    //                     return string.Empty;
                }


            }
            catch (Exception ex)
            {

                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //throw;
            }
        }



        public static string ReadInvoicePayment(string tokem, string FechaInicial, string FechaFinal, string TipoDoc)
        {
            try
            {

                List<items1> ItemsSuppliers = new List<items1>();
                string strRetorno = string.Empty;
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();

                if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {

                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam3 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                    lstParam3.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@tokem", typeof(string), tokem, false));


                    System.Data.DataTable dtRetorno2;
                    try
                    {
                        dtRetorno2 = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", lstParam3, false);
                    }
                    catch (Exception ex)
                    {

                        dtRetorno2 = new System.Data.DataTable();

                    }

                    foreach (System.Data.DataRow item in dtRetorno2.Rows)
                    {
                        ExxisCorePortal.DBServer.BaseDatos = item["DBCompany"].ToString();
                        //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                        // ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(), item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(), item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                    }

                    if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                    {

                        if (dtRetorno2.Rows.Count > 0)
                        {

                            if (FechaInicial == "")
                            {
                                FechaInicial = "15550101";
                            }
                            if (FechaFinal == "")
                            {
                                FechaFinal = Convert.ToString(DateTime.Now);
                                FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                            }
                            if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                            {
                                return "Fecha Final no puede ser mayor a Fecha Inicial";
                            }

                            if (TipoDoc != "01" && TipoDoc != "" && TipoDoc != "02" && TipoDoc != "03" && TipoDoc != "05" && TipoDoc != "07" && TipoDoc != "1" && TipoDoc != "2" && TipoDoc != "3" && TipoDoc != "5" && TipoDoc != "7" && TipoDoc != "10" && TipoDoc != "12" && TipoDoc != "13" && TipoDoc != "14" && TipoDoc != "15" && TipoDoc != "16" && TipoDoc != "33" && TipoDoc != "34" && TipoDoc != "35" && TipoDoc != "39" && TipoDoc != "56" && TipoDoc != "61" && TipoDoc != "99" && TipoDoc != "?" && TipoDoc != null && TipoDoc != "801")
                                return "No se encontraron registros para el tipo de documento indicado";

                            List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaIni", typeof(string), FechaInicial, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFin", typeof(string), FechaFinal, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@TipoDoc", typeof(string), TipoDoc, false));
                            System.Data.DataTable dtRetorno;
                            try
                            {
                                dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_FACTPAG_Obtener(?,?,?)", lstParam, false);
                            }
                            catch (Exception ex)
                            {
                                dtRetorno = new System.Data.DataTable();
                            }

                            ExxisCorePortal = null;
                            ExxisConexPortal = null;


                            if (dtRetorno.Rows.Count > 0)
                            {
                                foreach (System.Data.DataRow item in dtRetorno.Rows)
                                {

                                    ////  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                                    ItemsSuppliers.Add(new items1(item["RutProveedor"].ToString(), item["TipoDocto"].ToString(), item["NroDocto"].ToString(), item["fecha_pago"].ToString(), item["estado_pago"].ToString(), item["TdoId"].ToString(), item["Fec_estado_Reg"].ToString()));
                                }

                            }
                            else
                            {
                                return "No se encontraron datos con los parámetros indicados";

                                //  strRetorno = string.Empty;
                            }

                            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                            serializer.MaxJsonLength = 500000000;
                            var json = serializer.Serialize(ItemsSuppliers);
                            //  var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ItemsSuppliers);
                            return json;
                            //  return strRetorno;
                        }
                        else
                        {
                            return "Token vencido, favor generar uno nuevo para continuar";
                        }
                    }
                    else
                    {
                        return "Token vencido, favor generar uno nuevo para continuar";
                    }
                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos";
                    //                     return string.Empty;
                }

            }
            catch (Exception ex)
            {

                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //throw;
            }
        }



        public static string ReadInvoiceAccounted(string tokem, string FechaInicial, string FechaFinal, String TipoDoc)
        {
            try
            {

                List<items> ItemsSuppliers = new List<items>();
                string strRetorno = string.Empty;
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();
                //  ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer);

                if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {

                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam3 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                    lstParam3.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@tokem", typeof(string), tokem, false));


                    System.Data.DataTable dtRetorno2;
                    try
                    {
                        dtRetorno2 = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", lstParam3, false);
                    }
                    catch (Exception ex)
                    {

                        dtRetorno2 = new System.Data.DataTable();

                    }

                    foreach (System.Data.DataRow item in dtRetorno2.Rows)
                    {
                        ExxisCorePortal.DBServer.BaseDatos = item["DBCompany"].ToString();
                        //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                        // ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(), item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(), item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                    }

                    if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                    {

                        if (dtRetorno2.Rows.Count > 0)
                        {

                            if (FechaInicial == "")
                            {
                                FechaInicial = "15550101";
                            }
                            if (FechaFinal == "")
                            {
                                FechaFinal = Convert.ToString(DateTime.Now);
                                FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                            }
                            if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                            {
                                return "Fecha Final no puede ser mayor a Fecha Inicial";
                            }
                            if (TipoDoc != "01" && TipoDoc != "" && TipoDoc != "02" && TipoDoc != "03" && TipoDoc != "05" && TipoDoc != "07" && TipoDoc != "1" && TipoDoc != "2" && TipoDoc != "3" && TipoDoc != "5" && TipoDoc != "7" && TipoDoc != "10" && TipoDoc != "12" && TipoDoc != "13" && TipoDoc != "14" && TipoDoc != "15" && TipoDoc != "16" && TipoDoc != "33" && TipoDoc != "34" && TipoDoc != "35" && TipoDoc != "39" && TipoDoc != "56" && TipoDoc != "61" && TipoDoc != "99" && TipoDoc != "?" && TipoDoc != null && TipoDoc != "801")
                                return "No se encontraron registros para el tipo de documento indicado";

                            List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaInicial", typeof(string), FechaInicial, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFinal", typeof(string), FechaFinal, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@TipoDoc", typeof(string), TipoDoc, false));
                            System.Data.DataTable dtRetorno;
                            try
                            {
                                dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_FACTCONT_Obtener(?,?,?)", lstParam, false);
                            }
                            catch (Exception ex)
                            {
                                dtRetorno = new System.Data.DataTable();
                            }

                            ExxisCorePortal = null;
                            ExxisConexPortal = null;


                            if (dtRetorno.Rows.Count > 0)
                            {
                                foreach (System.Data.DataRow item in dtRetorno.Rows)
                                {
                                    //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";

                                    ItemsSuppliers.Add(new items(item["RutProveedor"].ToString(), item["TdoId"].ToString(), item["TipoDocto"].ToString(), item["NroDocto"].ToString(), item["FechaMov"].ToString()));
                                }

                            }
                            else
                            {
                                return "No se encontraron datos con los parámetros indicados";

                                //  strRetorno = string.Empty;
                            }
                            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                            serializer.MaxJsonLength = 500000000;
                            var json = serializer.Serialize(ItemsSuppliers);
                            //  var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ItemsSuppliers);
                            return json;
                            //  return strRetorno;
                        }
                        else
                        {
                            return "Token vencido, favor generar uno nuevo para continuar";
                        }
                    }
                    else
                    {
                        return "Token vencido, favor generar uno nuevo para continuar";
                    }
                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos";
                    //                     return string.Empty;
                }

            }
            catch (Exception ex)
            {

                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //throw;
            }
        }



        public static string ReadInvoicePurchaseOrdersOldN1(string tokem, string FechaInicial, string FechaFinal, string EstadoOC)
        {
            try
            {

                List<items5> ItemsSuppliers = new List<items5>();
                string strRetorno = string.Empty;
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();

                if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {

                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam3 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                    lstParam3.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@tokem", typeof(string), tokem, false));


                    System.Data.DataTable dtRetorno2;
                    try
                    {
                        dtRetorno2 = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", lstParam3, false);
                    }
                    catch (Exception ex)
                    {

                        dtRetorno2 = new System.Data.DataTable();

                    }

                    foreach (System.Data.DataRow item in dtRetorno2.Rows)
                    {
                        ExxisCorePortal.DBServer.BaseDatos = item["DBCompany"].ToString();
                        //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                        // ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(), item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(), item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                    }

                    if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                    {

                        if (dtRetorno2.Rows.Count > 0)
                        {

                            if (FechaInicial == "")
                            {
                                FechaInicial = "15550101";
                            }
                            if (FechaFinal == "")
                            {
                                FechaFinal = Convert.ToString(DateTime.Now);
                                FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                            }
                            if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                            {
                                return "Fecha Final no puede ser mayor a Fecha Inicial";
                            }
                            if (EstadoOC != "2" && EstadoOC != "3" && EstadoOC != null && EstadoOC != "")
                            {
                                return "Debe Ingresar Estado de Orden de Compra 2 ó 3 para OC Aprobadas y Anuladas respectivamente";
                            }
                            if (EstadoOC == "3")
                            {
                                EstadoOC = "O";
                            }
                            if (EstadoOC == "2")
                            {
                                EstadoOC = "C";
                            }
                            else if (EstadoOC == null || EstadoOC == "")
                            {
                                EstadoOC = "";
                            }
                            List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaInicial", typeof(string), FechaInicial, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFinal", typeof(string), FechaFinal, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@EstadoOC", typeof(string), EstadoOC, false));
                            System.Data.DataTable dtRetorno;
                            try
                            {
                                dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_OC3_Obtener(?,?,?)", lstParam, false);
                            }
                            catch (Exception ex)
                            {
                                dtRetorno = new System.Data.DataTable();
                            }

                            ExxisCorePortal = null;
                            ExxisConexPortal = null;


                            if (dtRetorno.Rows.Count > 0)
                            {
                                foreach (System.Data.DataRow item in dtRetorno.Rows)
                                {
                                    ////  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";


                                    ItemsSuppliers.Add(new items5(item["ID_DetalleOC"].ToString(), item["Numero_OC"].ToString(), item["ID_OC"].ToString(), item["Cod_Est_OC"].ToString(), item["Estado_OC"].ToString(), item["Fecha_Proceso"].ToString(), item["Usuario_OC"].ToString(), item["RUT"].ToString(), item["Razon_Social"].ToString(), item["Linea_Det_OC"].ToString(), item["Cod_Est_DetOC"].ToString(),
                                        item["Estado_Item_OC"].ToString(), item["Cod_Producto_DetOC"].ToString(), item["Descripcion_Producto_DetOC"].ToString(), item["BodegaCod"].ToString(), item["BodegaDes"].ToString(), item["Cantidad_DetOC"].ToString(), item["PrecioUni_DetOC"].ToString(),
                                        item["ValorUni_DetOC"].ToString(), item["ValorTotal_DetOC"].ToString(), item["OpeLogtCabId"].ToString(), item["OpeLogtDetId"].ToString(),
                                        item["Cod_Estado_Recep"].ToString(), item["Estado_Recep"].ToString(), item["Fecha_Recep"].ToString(), item["Usuario_Recep"].ToString(),
                                        item["ID_Bodega_Recep"].ToString(), item["Cantidad_Origen"].ToString(), item["Cantidad_Entrada_Recep"].ToString(), item["Cantidad_Salida_Recep"].ToString(),
                                        item["ValorUni_Origen"].ToString(), item["Cantidad_Recep"].ToString(), item["ValorUni_FactRecep"].ToString(), item["ValorOpe_FactRecep"].ToString(),
                                        item["FechaEstado_FactRecep"].ToString(), item["Numero_Factura"].ToString(), item["Fecha_Factura"].ToString(), item["FechaVencimiento_factura"].ToString(), item["FechaMov"].ToString(), item["CodEmpresa"].ToString()));
                                }

                            }
                            else
                            {
                                return "No se encontraron datos con los parámetros indicados";

                                //  strRetorno = string.Empty;
                            }
                            try
                            {
                                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                                serializer.MaxJsonLength = 500000000;
                                var json = serializer.Serialize(ItemsSuppliers);
                                // var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ItemsSuppliers);
                                return json;

                            }
                            catch (Exception za)
                            {
                                return za.Message;

                            }
                            //  return strRetorno;
                        }
                        else
                        {
                            return "Token vencido, favor generar uno nuevo para continuar";
                        }
                    }
                    else
                    {
                        return "Token vencido, favor generar uno nuevo para continuar";
                    }
                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos";
                    //                     return string.Empty;
                }

            }
            catch (Exception ex)
            {

                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //throw;
            }
        }




        public static string ReadInvoicePurchaseOrdersReceived(string tokem, string FechaInicial, string FechaFinal, string EstadoOC)
        {
            try
            {

                List<items5> ItemsSuppliers = new List<items5>();
                string strRetorno = string.Empty;
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();

                if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam3 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                    lstParam3.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@tokem", typeof(string), tokem, false));


                    System.Data.DataTable dtRetorno2;
                    try
                    {
                        dtRetorno2 = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", lstParam3, false);
                    }
                    catch (Exception ex)
                    {

                        dtRetorno2 = new System.Data.DataTable();

                    }

                    foreach (System.Data.DataRow item in dtRetorno2.Rows)
                    {
                        ExxisCorePortal.DBServer.BaseDatos = item["DBCompany"].ToString();
                        //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                        // ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(), item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(), item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                    }

                    if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                    {

                        if (dtRetorno2.Rows.Count > 0)
                        {
                            if (FechaInicial == "")
                            {
                                FechaInicial = "15550101";
                            }
                            if (FechaFinal == "")
                            {
                                FechaFinal = Convert.ToString(DateTime.Now);
                                FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                            }
                            if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                            {
                                return "Fecha Final no puede ser mayor a Fecha Inicial";
                            }
                            if (EstadoOC != "2" && EstadoOC != "3" && EstadoOC != null && EstadoOC != "")
                            {
                                return "Debe Ingresar Estado de Orden de Compra 2 ó 3 para OC Aprobadas y Anuladas respectivamente";
                            }
                            if (EstadoOC == "3")
                            {
                                EstadoOC = "O";
                            }
                            if (EstadoOC == "2")
                            {
                                EstadoOC = "C";
                            }
                            else if (EstadoOC == null || EstadoOC == "")
                            {
                                EstadoOC = "";
                            }
                            List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaInicial", typeof(string), FechaInicial, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFinal", typeof(string), FechaFinal, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@EstadoOC", typeof(string), EstadoOC, false));
                            System.Data.DataTable dtRetorno;
                            try
                            {
                                dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_OC3_Obtener(?,?,?)", lstParam, false);
                            }
                            catch (Exception ex)
                            {
                                dtRetorno = new System.Data.DataTable();
                            }

                            ExxisCorePortal = null;
                            ExxisConexPortal = null;


                            if (dtRetorno.Rows.Count > 0)
                            {
                                foreach (System.Data.DataRow item in dtRetorno.Rows)
                                {
                                    ItemsSuppliers.Add(new items5(item["ID_DetalleOC"].ToString(), item["Numero_OC"].ToString(), item["ID_OC"].ToString(), item["Cod_Est_OC"].ToString(), item["Estado_OC"].ToString(), item["Fecha_Proceso"].ToString(), item["Usuario_OC"].ToString(), item["RUT"].ToString(), item["Razon_Social"].ToString(), item["Linea_Det_OC"].ToString(), item["Cod_Est_DetOC"].ToString(), item["Estado_Item_OC"].ToString(), item["Cod_Producto_DetOC"].ToString(), item["Descripcion_Producto_DetOC"].ToString(), item["BodegaCod"].ToString(), item["BodegaDes"].ToString(), item["Cantidad_DetOC"].ToString(), item["PrecioUni_DetOC"].ToString(), item["ValorUni_DetOC"].ToString(), item["ValorTotal_DetOC"].ToString(), item["OpeLogtCabId"].ToString(), item["OpeLogtDetId"].ToString(), item["Cod_Estado_Recep"].ToString(), item["Estado_Recep"].ToString(), item["Fecha_Recep"].ToString(), item["Usuario_Recep"].ToString(), item["ID_Bodega_Recep"].ToString(), item["Cantidad_Origen"].ToString(), item["Cantidad_Entrada_Recep"].ToString(), item["Cantidad_Salida_Recep"].ToString(), item["ValorUni_Origen"].ToString(), item["Cantidad_Recep"].ToString(), item["ValorUni_FactRecep"].ToString(), item["ValorOpe_FactRecep"].ToString(), item["FechaEstado_FactRecep"].ToString(), item["Numero_Factura"].ToString(), item["Fecha_Factura"].ToString(), item["FechaVencimiento_factura"].ToString(), item["FechaMov"].ToString(), item["CodEmpresa"].ToString()));
                                }

                            }
                            else
                            {
                                return "No se encontraron datos con los parámetros indicados";

                                //  strRetorno = string.Empty;
                            }
                            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                            serializer.MaxJsonLength = 500000000;
                            var json = serializer.Serialize(ItemsSuppliers);
                            //  var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ItemsSuppliers);
                            return json;
                            //  return strRetorno;
                        }
                        else
                        {
                            return "Token vencido, favor generar uno nuevo para continuar";
                        }
                    }
                    else
                    {
                        return "Token vencido, favor generar uno nuevo para continuar";
                    }
                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos";
                    //                     return string.Empty;
                }

            }
            catch (Exception ex)
            {

                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //throw;
            }
        }

        public static string ReadInvoicePurchaseOrdersOldN2(string tokem, string FechaInicial, string FechaFinal, string EstadoOC, string NumeroOC, string lineasMax = null)
        {
            try
            {
                List<items7> ItemsSuppliers = new List<items7>();
                string strRetorno = string.Empty;
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();
                if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam3 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                    lstParam3.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@tokem", typeof(string), tokem, false));
                    System.Data.DataTable dtRetorno2;
                    try
                    {
                        dtRetorno2 = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", lstParam3, false);
                    }
                    catch (Exception ex)
                    {
                        dtRetorno2 = new System.Data.DataTable();
                    }

                    foreach (System.Data.DataRow item in dtRetorno2.Rows)
                    {
                        ExxisCorePortal.DBServer.BaseDatos = item["DBCompany"].ToString();
                        //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                        // ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(), item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(), item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                    }

                    if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                    {

                        if (dtRetorno2.Rows.Count > 0)
                        {
                            if (FechaInicial == "")
                            {
                                FechaInicial = "15550101";
                            }
                            if (FechaFinal == "")
                            {
                                FechaFinal = Convert.ToString(DateTime.Now);
                                FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                            }
                            if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                            {
                                return "Fecha Final no puede ser mayor a Fecha Inicial";
                            }
                            if (EstadoOC != "2" && EstadoOC != "3" && EstadoOC != null && EstadoOC != "")
                            {
                                return "Debe Ingresar Estado de Orden de Compra 2 ó 3 para OC Aprobadas y Anuladas respectivamente";
                            }
                            if (EstadoOC == "3")
                            {
                                EstadoOC = "O";
                            }
                            if (EstadoOC == "2")
                            {
                                EstadoOC = "C";
                            }
                            else if (EstadoOC == null || EstadoOC == "")
                            {
                                EstadoOC = "";
                            }
                            List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaInicial", typeof(string), FechaInicial, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFinal", typeof(string), FechaFinal, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@EstadoOC", typeof(string), EstadoOC, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@NOC", typeof(string), NumeroOC, false));
                            System.Data.DataTable dtRetorno;
                            try
                            {
                                dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_OC4_Obtener(?,?,?,?)", lstParam, false);
                            }
                            catch (Exception ex)
                            {
                                dtRetorno = new System.Data.DataTable();
                            }
                            ExxisCorePortal = null;
                            ExxisConexPortal = null;


                            if (dtRetorno.Rows.Count > 0)
                            {
                                int limite = 0;
                                bool aplicarLimite = false;

                                if (!string.IsNullOrWhiteSpace(lineasMax))
                                {
                                    int parsed;
                                    if (int.TryParse(lineasMax, out parsed) && parsed > 1)
                                    {
                                        aplicarLimite = true;
                                        limite = parsed;
                                    }
                                }

                                List<DataRow> rowsFinales = new List<DataRow>();

                                if (aplicarLimite)
                                {
                                    var ocAgrupadas = dtRetorno.AsEnumerable().GroupBy(r => r["Numero_OC"].ToString()).ToList();

                                    int totalLineas = 0;

                                    foreach (var grupo in ocAgrupadas)
                                    {
                                        if (totalLineas + grupo.Count() > limite)
                                            continue;

                                        rowsFinales.AddRange(grupo);
                                        totalLineas += grupo.Count();
                                    }
                                }
                                else
                                {
                                    rowsFinales = dtRetorno.AsEnumerable().ToList();
                                }

                                foreach (var item in rowsFinales)
                                {
                                    ItemsSuppliers.Add(new items7(
                                        item["ID_DetalleOC"].ToString(), item["Numero_OC"].ToString(), item["ID_OC"].ToString(), item["Cod_Est_OC"].ToString(), item["Estado_OC"].ToString(),
                                        item["Fecha_Proceso"].ToString(), item["Usuario_OC"].ToString(), item["RUT"].ToString(), item["Razon_Social"].ToString(),
                                        item["Linea_Det_OC"].ToString(), item["Cod_Est_DetOC"].ToString(), item["Estado_Item_OC"].ToString(), item["Cod_Producto_DetOC"].ToString(),
                                        item["Descripcion_Producto_DetOC"].ToString(), item["BodegaCod"].ToString(), item["BodegaDes"].ToString(), item["Cantidad_DetOC"].ToString(),
                                        item["PrecioUni_DetOC"].ToString(), item["ValorUni_DetOC"].ToString(), item["ValorTotal_DetOC"].ToString(), item["OpeLogtCabId"].ToString(),
                                        item["OpeLogtDetId"].ToString(), item["Cod_Estado_Recep"].ToString(), item["Estado_Recep"].ToString(), item["Fecha_Recep"].ToString(),
                                        item["Usuario_Recep"].ToString(), item["ID_Bodega_Recep"].ToString(), item["Cantidad_Origen"].ToString(), item["Cantidad_Entrada_Recep"].ToString(),
                                        item["Cantidad_Salida_Recep"].ToString(), item["ValorUni_Origen"].ToString(), item["Cantidad_Recep"].ToString(), item["ValorUni_FactRecep"].ToString(),
                                        item["ValorOpe_FactRecep"].ToString(), item["FechaEstado_FactRecep"].ToString(), item["Numero_Factura"].ToString(), item["Fecha_Factura"].ToString(),
                                        item["FechaVencimiento_factura"].ToString(), item["FechaMov"].ToString(), item["CodEmpresa"].ToString(), item["ID_DocOrigen_DetOC"].ToString(),
                                        item["Unidad"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["EntDirFono"].ToString(),
                                        item["EntDirFax"].ToString(), item["Fecha_Entrega"].ToString(), item["UsuarioAprobacion"].ToString(), item["AdqGlosa"].ToString(),
                                        item["Glosa_Detalle"].ToString(), item["CondPagoDes"].ToString(), item["MonGlosa"].ToString(), item["ValorTotal"].ToString(),
                                        item["TotalDesctoItem"].ToString(), item["ValorTotalDescto"].ToString(), item["TotalDesctoGral"].ToString(), item["DesctoProntoPago"].ToString(),
                                        item["TotalFlete"].ToString(), item["TotalAfeIva"].ToString(), item["TotalExeIva"].ToString(), item["IVA"].ToString(),
                                        item["TotalIva"].ToString(), item["TotalImpuestoAdi"].ToString(), item["TotalImpuestoOtro"].ToString(), item["TotalRetencion"].ToString(),
                                        item["TotalOrdenCompra"].ToString(), item["ValorImptoCombust"].ToString(), item["Item_Det_OC"].ToString(), item["EjecutivoCompra"].ToString(),
                                        item["CodigoCentroCosto"].ToString(), item["NombreCentroCosto"].ToString(), item["PorcentajeDescuento"].ToString(), item["ValorDescuento"].ToString(),
                                        item["TipoMoneda"].ToString(), item["TipoCambio"].ToString(), item["ValorNeto"].ToString(), item["ValorCompuesto"].ToString(),
                                        item["EmailUsuario"].ToString(), item["UsuarioActivo"].ToString()
                                    ));
                                }

                                System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                                //serializer.MaxJsonLength = 500000000;
                                serializer.MaxJsonLength = 2000000000;
                                var json = serializer.Serialize(ItemsSuppliers);
                                //  var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ItemsSuppliers);
                                return json;
                            }
                            else
                            {
                                return "No se encontraron datos con los parámetros indicados";
                                //  strRetorno = string.Empty;
                            }

                        }
                        else
                        {
                            return "Token vencido, favor generar uno nuevo para continuar";
                        }
                    }
                    else
                    {
                        return "Token vencido, favor generar uno nuevo para continuar";
                    }
                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos";
                    //                     return string.Empty;
                }
            }
            catch (Exception ex)
            {
                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //throw;
            }
        }

        public static string ReadInvoicePurchaseOrdersOldN2_OLD(string tokem, string FechaInicial, string FechaFinal, string EstadoOC, string NumeroOC)
        {
            try
            {
                List<items7> ItemsSuppliers = new List<items7>();
                string strRetorno = string.Empty;
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();
                if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam3 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                    lstParam3.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@tokem", typeof(string), tokem, false));
                    System.Data.DataTable dtRetorno2;
                    try
                    {
                        dtRetorno2 = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", lstParam3, false);
                    }
                    catch (Exception ex)
                    {
                        dtRetorno2 = new System.Data.DataTable();
                    }

                    foreach (System.Data.DataRow item in dtRetorno2.Rows)
                    {
                        ExxisCorePortal.DBServer.BaseDatos = item["DBCompany"].ToString();
                        //  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                        // ItemsSuppliers.Add(new items3(item["EntRut"].ToString(), item["EntRazonSocial"].ToString(), item["Estado"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["CmuNombre"].ToString(), item["RegNombre"].ToString(), item["EntSucNumero"].ToString(), item["pFormaPagoId"].ToString(), item["instCod"].ToString(), item["EntSucInstSuc"].ToString(), item["EntSucCodCtaCteBco"].ToString(), item["EntConNombres"].ToString(), item["EntConApePaterno"].ToString(), item["EntConApeMaterno"].ToString(), item["EntConSexo"].ToString(), item["EntConGlosaCargo"].ToString(), item["EntConMail"].ToString(), item["ProcesoCod"].ToString(), item["Estado_Reg"].ToString()));
                    }

                    if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                    {

                        if (dtRetorno2.Rows.Count > 0)
                        {
                            if (FechaInicial == "")
                            {
                                FechaInicial = "15550101";
                            }
                            if (FechaFinal == "")
                            {
                                FechaFinal = Convert.ToString(DateTime.Now);
                                FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                            }
                            if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                            {
                                return "Fecha Final no puede ser mayor a Fecha Inicial";
                            }
                            if (EstadoOC != "2" && EstadoOC != "3" && EstadoOC != null && EstadoOC != "")
                            {
                                return "Debe Ingresar Estado de Orden de Compra 2 ó 3 para OC Aprobadas y Anuladas respectivamente";
                            }
                            if (EstadoOC == "3")
                            {
                                EstadoOC = "O";
                            }
                            if (EstadoOC == "2")
                            {
                                EstadoOC = "C";
                            }
                            else if (EstadoOC == null || EstadoOC == "")
                            {
                                EstadoOC = "";
                            }
                            List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaInicial", typeof(string), FechaInicial, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFinal", typeof(string), FechaFinal, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@EstadoOC", typeof(string), EstadoOC, false));
                            lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@NOC", typeof(string), NumeroOC, false));
                            System.Data.DataTable dtRetorno;
                            try
                            {
                                dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_OC4_Obtener(?,?,?,?)", lstParam, false);
                            }
                            catch (Exception ex)
                            {
                                dtRetorno = new System.Data.DataTable();
                            }
                            ExxisCorePortal = null;
                            ExxisConexPortal = null;
                            if (dtRetorno.Rows.Count > 0)
                            {
                                foreach (System.Data.DataRow item in dtRetorno.Rows)
                                {
                                    ////  strRetorno = "<DatosProveedor><CardCode>" + item["CardCode"].ToString() + "</CardCode><CardName>" + item["CardName"].ToString() + "</CardName><CardType>" + item["CardType"].ToString() + "</CardType>" + "<GroupCode>" + item["GroupCode"].ToString() + "</GroupCode><Address>" + item["Address"].ToString() + "</Address><MailAddres>" + item["MailAddres"].ToString() + "</MailAddres><Phone1>" + item["Phone1"].ToString() + "</Phone1><LicTradNum>" + item["LicTradNum"].ToString() + "</LicTradNum><City>" + item["City"].ToString() + "</City>" + "<CreateDate>" + item["CreateDate"].ToString() + "</CreateDate><DocEntry>" + item["DocEntry"].ToString() + "</DocEntry >" + "</DatosProveedor>";
                                    ItemsSuppliers.Add(new items7(item["ID_DetalleOC"].ToString(), item["Numero_OC"].ToString(), item["ID_OC"].ToString(), item["Cod_Est_OC"].ToString(), item["Estado_OC"].ToString(), item["Fecha_Proceso"].ToString(), item["Usuario_OC"].ToString(), item["RUT"].ToString(), item["Razon_Social"].ToString(),
                                        item["Linea_Det_OC"].ToString(), item["Cod_Est_DetOC"].ToString(), item["Estado_Item_OC"].ToString(), item["Cod_Producto_DetOC"].ToString(), item["Descripcion_Producto_DetOC"].ToString(), item["BodegaCod"].ToString(),
                                        item["BodegaDes"].ToString(), item["Cantidad_DetOC"].ToString(), item["PrecioUni_DetOC"].ToString(), item["ValorUni_DetOC"].ToString(), item["ValorTotal_DetOC"].ToString(),
                                        item["OpeLogtCabId"].ToString(), item["OpeLogtDetId"].ToString(), item["Cod_Estado_Recep"].ToString(), item["Estado_Recep"].ToString(), item["Fecha_Recep"].ToString(), item["Usuario_Recep"].ToString(),
                                        item["ID_Bodega_Recep"].ToString(), item["Cantidad_Origen"].ToString(), item["Cantidad_Entrada_Recep"].ToString(), item["Cantidad_Salida_Recep"].ToString(),
                                        item["ValorUni_Origen"].ToString(), item["Cantidad_Recep"].ToString(), item["ValorUni_FactRecep"].ToString(), item["ValorOpe_FactRecep"].ToString(), item["FechaEstado_FactRecep"].ToString(), item["Numero_Factura"].ToString(),
                                        item["Fecha_Factura"].ToString(), item["FechaVencimiento_factura"].ToString(), item["FechaMov"].ToString(), item["CodEmpresa"].ToString(),
                                        item["ID_DocOrigen_DetOC"].ToString(), item["Unidad"].ToString(), item["EntSucDescripcion"].ToString(), item["EntDirDireccion"].ToString(), item["EntDirFono"].ToString(), item["EntDirFax"].ToString(), item["Fecha_Entrega"].ToString(),
                                        item["UsuarioAprobacion"].ToString(), item["AdqGlosa"].ToString(), item["Glosa_Detalle"].ToString(), item["CondPagoDes"].ToString(), item["MonGlosa"].ToString(), item["ValorTotal"].ToString(), item["TotalDesctoItem"].ToString(),
                                        item["ValorTotalDescto"].ToString(), item["TotalDesctoGral"].ToString(), item["DesctoProntoPago"].ToString(), item["TotalFlete"].ToString(), item["TotalAfeIva"].ToString(), item["TotalExeIva"].ToString(), item["IVA"].ToString(),
                                        item["TotalIva"].ToString(), item["TotalImpuestoAdi"].ToString(), item["TotalImpuestoOtro"].ToString(), item["TotalRetencion"].ToString(), item["TotalOrdenCompra"].ToString(), item["ValorImptoCombust"].ToString(), item["Item_Det_OC"].ToString(),
                                        item["EjecutivoCompra"].ToString(), item["CodigoCentroCosto"].ToString(), item["NombreCentroCosto"].ToString(), item["PorcentajeDescuento"].ToString(), item["ValorDescuento"].ToString(), item["TipoMoneda"].ToString(), item["TipoCambio"].ToString(),
                                        item["ValorNeto"].ToString(), item["ValorCompuesto"].ToString(), item["EmailUsuario"].ToString(), item["UsuarioActivo"].ToString()
                                        ));
                                }
                            }
                            else
                            {
                                return "No se encontraron datos con los parámetros indicados";
                                //  strRetorno = string.Empty;
                            }

                            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                            serializer.MaxJsonLength = 2000000000;

                            var json = serializer.Serialize(ItemsSuppliers);
                            //  var json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(ItemsSuppliers);
                            return json;
                            //  return strRetorno;
                        }
                        else
                        {
                            return "Token vencido, favor generar uno nuevo para continuar";
                        }
                    }
                    else
                    {
                        return "Token vencido, favor generar uno nuevo para continuar";
                    }
                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos";
                    //                     return string.Empty;
                }
            }
            catch (Exception ex)
            {
                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //throw;
            }
        }
        public static string ReadCurrencyInfo(string token)
        {
            try
            {
                // Configuración de la conexión a la base de datos
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();

                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB
                {
                    BaseDatos = yourconn.InitialCatalog,
                    Servidor = yourconn.DataSource,
                    Usuario = yourconn.UserID,
                    Pass = yourconn.Password,
                    DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString(),
                    sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString()
                };

                // Validar conexión a la base de datos
                if (!ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    return "Ocurrió un problema al intentar conectarse a la base de datos";
                }

                // Validar el token
                List<FEX.DBHelper.FEX.DBHelper.Parametro> tokenParams = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
        {
            new FEX.DBHelper.FEX.DBHelper.Parametro("@tokem", typeof(string), token, false)
        };

                System.Data.DataTable tokenResult;
                try
                {
                    tokenResult = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", tokenParams, false);
                }
                catch
                {
                    return "Token inválido, favor generar uno nuevo.";
                }

                // Si el token es válido, cambiar base de datos
                if (tokenResult.Rows.Count > 0)
                {
                    ExxisCorePortal.DBServer.BaseDatos = tokenResult.Rows[0]["DBCompany"].ToString();
                }
                else
                {
                    return "Token vencido, favor generar uno nuevo.";
                }

                // Ejecutar el procedimiento almacenado
                List<FEX.DBHelper.FEX.DBHelper.Parametro> procedureParams = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                System.Data.DataTable currencyResult;
                try
                {
                    currencyResult = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_INFO_MONEDA_DECIMALES_obtener()", procedureParams, false);
                }
                catch
                {
                    return "Error al obtener la información de monedas.";
                }

                if (currencyResult.Rows.Count > 0)
                {
                    List<object> currencyList = new List<object>();
                    foreach (System.Data.DataRow row in currencyResult.Rows)
                    {
                        currencyList.Add(new
                        {
                            CodigoMoneda = row["CodigoMoneda"].ToString(),
                            NombreMoneda = row["NombreMoneda"].ToString(),
                            Decimales = Convert.ToInt32(row["Decimales"])
                        });
                    }

                    System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer
                    {
                        MaxJsonLength = 500000000
                    };
                    return serializer.Serialize(currencyList);
                }
                else
                {
                    return "No se encontraron datos de monedas.";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
        public static string GetTypeDocuments(string tokem, string DNI)
        {
            try
            {
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();
                ExxisCorePortal.DBServer.BaseDatos = yourconn.InitialCatalog;
                ExxisCorePortal.DBServer.Servidor = yourconn.DataSource;
                ExxisCorePortal.DBServer.Usuario = yourconn.UserID;
                ExxisCorePortal.DBServer.Pass = yourconn.Password;
                ExxisCorePortal.DBServer.DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString();
                ExxisCorePortal.DBServer.sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString();
                if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    string Ambiente = ConfigurationManager.AppSettings["Ambiente"].ToString();
                    int Amb = Convert.ToInt16(Ambiente);
                    FEXCOMPANY Ocompany = FEXCOMPANYComponent.ObtenerPorDniAmbiente(ExxisCorePortal.DBServer, DNI, Amb);
                    //ExxisCorePortal.DBServer.BaseDatos = Ocompany.DbName;
                    int idfexCompany = Ocompany.IdFexCompany;

                    if (string.IsNullOrEmpty(Ocompany.DbName))
                    {
                        return "No se encontro información para el DNI proporcionado";
                    }
                    if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                    {

                        List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
                        lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@IdFexCompany", typeof(int), idfexCompany, false));
                        System.Data.DataTable dtRetorno;
                        try
                        {
                            dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "FEX_DOCLOC_ListarPorIdFexCompany(?)", lstParam, false);
                        }
                        catch (Exception ex)
                        {
                            dtRetorno = new System.Data.DataTable();
                        }

                        if (dtRetorno.Rows.Count > 0)
                        {
                            List<object> tiposDocList = new List<object>();
                            foreach (System.Data.DataRow row in dtRetorno.Rows)
                            {
                                tiposDocList.Add(new
                                {
                                    CodigoEntidad = row["CodigoEntidad"].ToString(),
                                    Descripcion = row["Descripcion"].ToString()
                                });
                            }

                            System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer
                            {
                                MaxJsonLength = 500000000
                            };
                            return serializer.Serialize(tiposDocList);
                        }

                        else
                        {
                            return "No se encontraron tipos de documentos";
                            //  strRetorno = string.Empty;
                        }
                    }
                    else
                    {
                        return "Ocurrió un problema al intentar conectarse a base de datos  " + ExxisCorePortal.DBServer.BaseDatos;
                    }
                }
                else
                {
                    return "Ocurrió un problema al intentar conectarse a base de datos  " + ExxisCorePortal.DBServer.BaseDatos;
                    //                     return string.Empty;
                }
            }
            catch (Exception)
            {
                return "Ocurrió un problema durante la ejecución del método seleccionado";
                //    throw;
            }
        }
        public static string GetExchangeRateByDate(string token, string FechaInicial, string FechaFinal)
        {
            try
            {
                // Configuración de la conexión a la base de datos
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();

                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB
                {
                    BaseDatos = yourconn.InitialCatalog,
                    Servidor = yourconn.DataSource,
                    Usuario = yourconn.UserID,
                    Pass = yourconn.Password,
                    DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString(),
                    sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString()
                };

                // Validar conexión a la base de datos
                if (!ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    return "Ocurrió un problema al intentar conectarse a la base de datos";
                }

                // Validar el token
                List<FEX.DBHelper.FEX.DBHelper.Parametro> tokenParams = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
        {
            new FEX.DBHelper.FEX.DBHelper.Parametro("@token", typeof(string), token, false)
        };

                System.Data.DataTable tokenResult;
                try
                {
                    tokenResult = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", tokenParams, false);
                }
                catch
                {
                    return "Token inválido, favor generar uno nuevo.";
                }

                // Si el token es válido, cambiar base de datos
                if (tokenResult.Rows.Count > 0)
                {
                    ExxisCorePortal.DBServer.BaseDatos = tokenResult.Rows[0]["DBCompany"].ToString();
                }
                else
                {
                    return "Token vencido, favor generar uno nuevo.";
                }

                if (FechaInicial == "")
                {
                    FechaInicial = "15550101";
                }
                if (FechaFinal == "")
                {
                    FechaFinal = Convert.ToString(DateTime.Now);
                    FechaFinal = DateTime.Now.ToString("yyyyMMdd");
                }
                if (Convert.ToInt32(FechaInicial) > Convert.ToInt32(FechaFinal))
                {
                    return "Fecha Final no puede ser mayor a Fecha Inicial";
                }

                // Ejecutar el procedimiento almacenado para obtener el tipo de cambio
                List<FEX.DBHelper.FEX.DBHelper.Parametro> procedureParams = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
        {
            new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaInicio", typeof(string), FechaInicial, false),
            new FEX.DBHelper.FEX.DBHelper.Parametro("@FechaFin", typeof(string), FechaFinal, false)

            };

                System.Data.DataTable currencyResult;
                try
                {
                    currencyResult = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_INFO_TC_OBTENER(?,?)", procedureParams, false);
                }
                catch
                {
                    return "Error al obtener la información de tipo de cambio.";
                }

                if (currencyResult.Rows.Count > 0)
                {
                    List<object> tipoCambioList = new List<object>();
                    foreach (System.Data.DataRow row in currencyResult.Rows)
                    {
                        tipoCambioList.Add(new
                        {
                            Fecha = row["Fecha"].ToString(),
                            TipoCambio = row["TipoCambio"].ToString(),
                            Moneda = row["Moneda"].ToString()
                        });
                    }

                    // Serializar la lista de resultados a JSON
                    System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer
                    {
                        MaxJsonLength = 500000000
                    };
                    return serializer.Serialize(tipoCambioList);
                }
                else
                {
                    return "No se encontraron datos de tipo de cambio para las fechas y empresa proporcionadas.";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }
        public static string GetZonaUsuario(string token, string codUsuario)
        {
            try
            {
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();

                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB
                {
                    BaseDatos = yourconn.InitialCatalog,
                    Servidor = yourconn.DataSource,
                    Usuario = yourconn.UserID,
                    Pass = yourconn.Password,
                    DriverConex = ConfigurationManager.AppSettings["DriverConex"].ToString(),
                    sDbServerType = ConfigurationManager.AppSettings["sDbServerType"].ToString()
                };

                if (!ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    return "Ocurrió un problema al intentar conectarse a la base de datos";
                }

                List<FEX.DBHelper.FEX.DBHelper.Parametro> tokenParams = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
                {
                    new FEX.DBHelper.FEX.DBHelper.Parametro("@token", typeof(string), token, false)
                };

                System.Data.DataTable tokenResult;
                try
                {
                    tokenResult = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_WSTOKENS_Validar(?)", tokenParams, false);
                }
                catch
                {
                    return "Token inválido, favor generar uno nuevo.";
                }

                // Si el token es válido, cambiar base de datos
                if (tokenResult.Rows.Count > 0)
                {
                    ExxisCorePortal.DBServer.BaseDatos = tokenResult.Rows[0]["DBCompany"].ToString();
                }
                else
                {
                    return "Token vencido, favor generar uno nuevo.";
                }

                // Parámetro vacío para listar todos los usuarios
                if (string.IsNullOrWhiteSpace(codUsuario))
                {
                    codUsuario = null;
                }

                // Ejecutar el procedimiento almacenado para obtener el centro de costo del usuario
                List<FEX.DBHelper.FEX.DBHelper.Parametro> procedureParams = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
                {
                    new FEX.DBHelper.FEX.DBHelper.Parametro("@CodUsuario", typeof(string), codUsuario, false)
                };

                System.Data.DataTable centroCostoResult;
                try
                {
                    centroCostoResult = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(ExxisCorePortal.DBServer, "EXX_FE_INFO_ZONA_Usuario(?)", procedureParams, false);
                }
                catch
                {
                    return "Error al obtener la información de centros de costo.";
                }

                if (centroCostoResult.Rows.Count > 0)
                {
                    List<object> centroCostoList = new List<object>();
                    foreach (System.Data.DataRow row in centroCostoResult.Rows)
                    {
                        centroCostoList.Add(new
                        {
                            Nombre = row["Nombre"].ToString(),
                            Apellido = row["Apellido"].ToString(),
                            EmpleadoID = row["EmpleadoID"].ToString(),
                            CodUsuario = row["CodUsuario"].ToString(),
                            CodigoCCosto = row["CodigoCCosto"].ToString(),
                            NombreCCosto = row["NombreCCosto"].ToString(),
                            Zona = row["Zona"].ToString(),
                            SubZona = row["SubZona"].ToString(),
                            MultipleCentroCosto = row["MultipleCentroCosto"].ToString(),
                            MultiZona = row["MultiZona"].ToString(),
                            LineasDeNegocio = row["LineasDeNegocio"].ToString()
                        });
                    }

                    System.Web.Script.Serialization.JavaScriptSerializer serializer = new System.Web.Script.Serialization.JavaScriptSerializer
                    {
                        MaxJsonLength = 500000000
                    };
                    return serializer.Serialize(centroCostoList);
                }
                else
                {
                    return "No se encontraron datos de centros de costo para el usuario proporcionado.";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        public static string Authentication(string Usuario, string contraseña, string DNI)
        {
            try
            {
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();

                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB
                {
                    BaseDatos = yourconn.InitialCatalog,
                    Servidor = yourconn.DataSource,
                    Usuario = yourconn.UserID,
                    Pass = yourconn.Password,
                    DriverConex = ConfigurationManager.AppSettings["DriverConex"]?.ToString(),
                    sDbServerType = ConfigurationManager.AppSettings["sDbServerType"]?.ToString()
                };

                if (!ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    return $"Error: No se pudo conectar a la base de datos principal ({ExxisCorePortal.DBServer.BaseDatos}).";
                }

                string Ambiente = ConfigurationManager.AppSettings["Ambiente"]?.ToString();
                int Amb = Convert.ToInt16(Ambiente);
                FEXCOMPANY Ocompany;

                try
                {
                    Ocompany = FEXCOMPANYComponent.ObtenerPorDniAmbiente(ExxisCorePortal.DBServer, DNI, Amb);
                }
                catch (Exception ex)
                {
                    return $"Error al obtener datos de la compañía para el DNI '{DNI}': {ex.Message}";
                }

                if (string.IsNullOrEmpty(Ocompany?.DbName))
                {
                    return $"No se encontró información para el DNI '{DNI}'.";
                }

                ExxisCorePortal.DBServer.BaseDatos = Ocompany.DbName;

                if (!ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    return $"Error: No se pudo conectar a la base de datos del cliente ({Ocompany.DbName}).";
                }

                List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
        {
            new FEX.DBHelper.FEX.DBHelper.Parametro("@Usuario", typeof(string), Usuario, false),
            new FEX.DBHelper.FEX.DBHelper.Parametro("@Clave", typeof(string), contraseña, false)
        };

                System.Data.DataTable dtRetorno;

                try
                {
                    dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(
                        ExxisCorePortal.DBServer,
                        "EXX_WSUSERS_Verificar(?,?)",
                        lstParam,
                        false);
                }
                catch (Exception ex)
                {
                    return $"Error al ejecutar SP EXX_WSUSERS_Verificar: {ex.Message}";
                }

                if (dtRetorno.Rows.Count == 0)
                {
                    return "Error de autenticación: usuario o contraseña incorrectos.";
                }

                string token;
                try
                {
                    RandomNumberGenerator random = new RNGCryptoServiceProvider();
                    byte[] arr = new byte[32];
                    random.GetBytes(arr);
                    token = HttpServerUtility.UrlTokenEncode(arr);
                    token += ((int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString("0000000000");
                }
                catch (Exception ex)
                {
                    return $"Error al generar token: {ex.Message}";
                }


                List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam2 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
        {
            new FEX.DBHelper.FEX.DBHelper.Parametro("@Usuario", typeof(string), Usuario, false),
            new FEX.DBHelper.FEX.DBHelper.Parametro("@token", typeof(string), token, false),
            new FEX.DBHelper.FEX.DBHelper.Parametro("@DBCompany", typeof(string), Ocompany.DbName, false)
        };

                long insertedId = 0;
                try
                {
                    DataTable dtToken = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(
                        ExxisCorePortal.DBServer,
                        "EXX_WSTOKENS_Registrar(?,?,?)",
                        lstParam2,
                        false);

                    if (dtToken.Rows.Count > 0)
                    {
                        insertedId = Convert.ToInt64(dtToken.Rows[0]["IdToken"]);
                    }

                }
                catch (Exception ex)
                {
                    return $"Error al registrar token en la base de datos {Ocompany.DbName}: {ex.Message}";
                }

                return token;
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }



        public static string Authentication_old(string Usuario, string contraseña, string DNI)
        {
            try
            {
                SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
                FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
                FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();

                ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB
                {
                    BaseDatos = yourconn.InitialCatalog,
                    Servidor = yourconn.DataSource,
                    Usuario = yourconn.UserID,
                    Pass = yourconn.Password,
                    DriverConex = ConfigurationManager.AppSettings["DriverConex"]?.ToString(),
                    sDbServerType = ConfigurationManager.AppSettings["sDbServerType"]?.ToString()
                };

                if (!ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    return $"Error: No se pudo conectar a la base de datos principal ({ExxisCorePortal.DBServer.BaseDatos}).";
                }

                string Ambiente = ConfigurationManager.AppSettings["Ambiente"]?.ToString();
                int Amb = Convert.ToInt16(Ambiente);
                FEXCOMPANY Ocompany;

                try
                {
                    Ocompany = FEXCOMPANYComponent.ObtenerPorDniAmbiente(ExxisCorePortal.DBServer, DNI, Amb);
                }
                catch (Exception ex)
                {
                    return $"Error al obtener datos de la compañía para el DNI '{DNI}': {ex.Message}";
                }

                if (string.IsNullOrEmpty(Ocompany?.DbName))
                {
                    return $"No se encontró información para el DNI '{DNI}'.";
                }

                ExxisCorePortal.DBServer.BaseDatos = Ocompany.DbName;

                if (!ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
                {
                    return $"Error: No se pudo conectar a la base de datos del cliente ({Ocompany.DbName}).";
                }

                List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
        {
            new FEX.DBHelper.FEX.DBHelper.Parametro("@Usuario", typeof(string), Usuario, false),
            new FEX.DBHelper.FEX.DBHelper.Parametro("@Clave", typeof(string), contraseña, false)
        };

                System.Data.DataTable dtRetorno;

                try
                {
                    dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(
                        ExxisCorePortal.DBServer,
                        "EXX_WSUSERS_Verificar(?,?)",
                        lstParam,
                        false);
                }
                catch (Exception ex)
                {
                    return $"Error al ejecutar SP EXX_WSUSERS_Verificar: {ex.Message}";
                }

                if (dtRetorno.Rows.Count == 0)
                {
                    return "Error de autenticación: usuario o contraseña incorrectos.";
                }

                string token;
                try
                {
                    RandomNumberGenerator random = new RNGCryptoServiceProvider();
                    byte[] arr = new byte[32];
                    random.GetBytes(arr);
                    token = HttpServerUtility.UrlTokenEncode(arr);
                    token += ((int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString("0000000000");
                }
                catch (Exception ex)
                {
                    return $"Error al generar token: {ex.Message}";
                }

                List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam2 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
        {
            new FEX.DBHelper.FEX.DBHelper.Parametro("@Usuario", typeof(string), Usuario, false),
            new FEX.DBHelper.FEX.DBHelper.Parametro("@token", typeof(string), token, false),
            new FEX.DBHelper.FEX.DBHelper.Parametro("@DBCompany", typeof(string), Ocompany.DbName, false)
        };

                try
                {
                    FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(
                        ExxisCorePortal.DBServer,
                        "EXX_WSTOKENS_Registrar(?,?,?)",
                        lstParam2,
                        false);
                }
                catch (Exception ex)
                {
                    return $"Error al registrar token en la base de datos {Ocompany.DbName}: {ex.Message}";
                }

                return token;
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }




        //public static string Authentication(string Usuario, string contraseña, string DNI)
        //{
        //    try
        //    {
        //        IntegracionSAP_SGP.WriteLog($"Inicio de autenticación para Usuario: {Usuario}, DNI: {DNI}");

        //        SqlConnectionStringBuilder yourconn = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["CNX"].ConnectionString);
        //        IntegracionSAP_SGP.WriteLog($"Intentando conectar a la BD principal: {yourconn.InitialCatalog} en {yourconn.DataSource}");

        //        FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
        //        FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();

        //        ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB
        //        {
        //            BaseDatos = yourconn.InitialCatalog,
        //            Servidor = yourconn.DataSource,
        //            Usuario = yourconn.UserID,
        //            Pass = yourconn.Password,
        //            DriverConex = ConfigurationManager.AppSettings["DriverConex"]?.ToString(),
        //            sDbServerType = ConfigurationManager.AppSettings["sDbServerType"]?.ToString()


        //        };
        //        string logMessage = $"Conexión a BD: " +
        //            $"\n  BaseDatos: {ExxisCorePortal.DBServer.BaseDatos}" +
        //            $"\n  Servidor: {ExxisCorePortal.DBServer.Servidor}" +
        //            $"\n  Usuario: {ExxisCorePortal.DBServer.Usuario}" +
        //            $"\n  Pass: {ExxisCorePortal.DBServer.Pass}" +  // <-- OJO: Contraseña en texto plano
        //            $"\n  DriverConex: {ExxisCorePortal.DBServer.DriverConex}" +
        //            $"\n  sDbServerType: {ExxisCorePortal.DBServer.sDbServerType}";

        //        IntegracionSAP_SGP.WriteLog(logMessage);

        //        string logHelper = ConfigurationManager.AppSettings["LogHelper"];
        //        if (!string.IsNullOrEmpty(logHelper))
        //        {
        //            if (logHelper == "Y")
        //            {
        //                ExxisCorePortal.DBServer.CreaLog = true;
        //            }
        //        }



        //        if (!ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
        //        {
        //            string errorMsg = $"Error: No se pudo conectar a la base de datos principal ({ExxisCorePortal.DBServer.BaseDatos}).";
        //            IntegracionSAP_SGP.WriteLog(errorMsg);

        //            string errorconect = ExxisConexPortal.CnnErrorDetalle;
        //            IntegracionSAP_SGP.WriteLog(errorconect);

        //            return errorMsg;
        //        }

        //        IntegracionSAP_SGP.WriteLog("Conexión a BD principal exitosa.");

        //        string Ambiente = ConfigurationManager.AppSettings["Ambiente"]?.ToString();
        //        int Amb = Convert.ToInt16(Ambiente);
        //        FEXCOMPANY Ocompany;

        //        try
        //        {
        //            IntegracionSAP_SGP.WriteLog($"Buscando compañía para DNI: {DNI} en el ambiente {Amb}");
        //            Ocompany = FEXCOMPANYComponent.ObtenerPorDniAmbiente(ExxisCorePortal.DBServer, DNI, Amb);
        //        }
        //        catch (Exception ex)
        //        {
        //            string errorMsg = $"Error al obtener datos de la compañía para el DNI '{DNI}': {ex.Message}";
        //            IntegracionSAP_SGP.WriteLog(errorMsg);
        //            return errorMsg;
        //        }

        //        if (string.IsNullOrEmpty(Ocompany?.DbName))
        //        {
        //            string errorMsg = $"No se encontró información para el DNI '{DNI}'.";
        //            IntegracionSAP_SGP.WriteLog(errorMsg);
        //            return errorMsg;
        //        }

        //        ExxisCorePortal.DBServer.BaseDatos = Ocompany.DbName;
        //        IntegracionSAP_SGP.WriteLog($"Cambiando a BD de cliente: {Ocompany.DbName}");

        //        if (!ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
        //        {
        //            string errorMsg = $"Error: No se pudo conectar a la base de datos del cliente ({Ocompany.DbName}).";
        //            IntegracionSAP_SGP.WriteLog(errorMsg);
        //            return errorMsg;
        //        }

        //        IntegracionSAP_SGP.WriteLog("Conexión a BD del cliente exitosa.");

        //        List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
        //{
        //    new FEX.DBHelper.FEX.DBHelper.Parametro("@Usuario", typeof(string), Usuario, false),
        //    new FEX.DBHelper.FEX.DBHelper.Parametro("@Clave", typeof(string), contraseña, false)
        //};

        //        System.Data.DataTable dtRetorno;

        //        try
        //        {
        //            IntegracionSAP_SGP.WriteLog("Ejecutando procedimiento almacenado de autenticación.");
        //            dtRetorno = FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(
        //                ExxisCorePortal.DBServer,
        //                "EXX_WSUSERS_Verificar(?,?)",
        //                lstParam,
        //                false);
        //        }
        //        catch (Exception ex)
        //        {
        //            string errorMsg = $"Error al ejecutar SP EXX_WSUSERS_Verificar: {ex.Message}";
        //            IntegracionSAP_SGP.WriteLog(errorMsg);
        //            return errorMsg;
        //        }

        //        if (dtRetorno.Rows.Count == 0)
        //        {
        //            string errorMsg = "Error de autenticación: usuario o contraseña incorrectos.";
        //            IntegracionSAP_SGP.WriteLog(errorMsg);
        //            return errorMsg;
        //        }

        //        string token;
        //        try
        //        {
        //            IntegracionSAP_SGP.WriteLog("Generando token de sesión.");
        //            RandomNumberGenerator random = new RNGCryptoServiceProvider();
        //            byte[] arr = new byte[32];
        //            random.GetBytes(arr);
        //            token = HttpServerUtility.UrlTokenEncode(arr);
        //            token += ((int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds).ToString("0000000000");
        //        }
        //        catch (Exception ex)
        //        {
        //            string errorMsg = $"Error al generar token: {ex.Message}";
        //            IntegracionSAP_SGP.WriteLog(errorMsg);
        //            return errorMsg;
        //        }

        //        List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam2 = new List<FEX.DBHelper.FEX.DBHelper.Parametro>
        //{
        //    new FEX.DBHelper.FEX.DBHelper.Parametro("@Usuario", typeof(string), Usuario, false),
        //    new FEX.DBHelper.FEX.DBHelper.Parametro("@token", typeof(string), token, false),
        //    new FEX.DBHelper.FEX.DBHelper.Parametro("@DBCompany", typeof(string), Ocompany.DbName, false)
        //};

        //        try
        //        {
        //            IntegracionSAP_SGP.WriteLog($"Registrando token en la BD: {Ocompany.DbName}");
        //            FEX.Core.Access.FEXDataAccess.DBHelper.ObtenerDataTable(
        //                ExxisCorePortal.DBServer,
        //                "EXX_WSTOKENS_Registrar(?,?,?)",
        //                lstParam2,
        //                false);
        //        }
        //        catch (Exception ex)
        //        {
        //            string errorMsg = $"Error al registrar token en la base de datos {Ocompany.DbName}: {ex.Message}";
        //            IntegracionSAP_SGP.WriteLog(errorMsg);
        //            return errorMsg;
        //        }

        //        IntegracionSAP_SGP.WriteLog($"Autenticación exitosa para Usuario: {Usuario}, Token: {token}");
        //        return token;
        //    }
        //    catch (Exception ex)
        //    {
        //        string errorMsg = $"Error inesperado: {ex.Message}";
        //        IntegracionSAP_SGP.WriteLog(errorMsg);
        //        return errorMsg;
        //    }
        //}

        public static void WriteLog(string message)
        {
            try
            {
                // Asegurar que el directorio de logs exista
                string logDir = Path.GetDirectoryName(logFilePath);
                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }

                // Escribir en el archivo
                using (StreamWriter writer = new StreamWriter(logFilePath, true))
                {
                    writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
                }
            }
            catch (Exception ex)
            {
                // Si falla el log, puedes enviarlo a otro medio como Event Viewer o consola
                Console.WriteLine($"Error al escribir el log: {ex.Message}");
            }
        }

        ////public static bool AcuseRecibo_ActualizarEstado(string _RUC, string _cufe)
        ////{
        ////    string strRetorno = string.Empty;

        ////    FEX.DBHelper.FEX.DBHelper.COREHELPER ExxisCorePortal = new FEX.DBHelper.FEX.DBHelper.COREHELPER();
        ////    FEX.DBHelper.FEX.DBHelper.CONEXIONES ExxisConexPortal = new FEX.DBHelper.FEX.DBHelper.CONEXIONES();
        ////    ExxisCorePortal.DBServer = new FEX.DBHelper.FEX.DBHelper.SERVIDORDB();

        ////    ExxisCorePortal.DBServer.BaseDatos = "FEX_COLOMBIA_AR";
        ////    ExxisCorePortal.DBServer.Servidor = serverName();
        ////    ExxisCorePortal.DBServer.Usuario = "sa";
        ////    ExxisCorePortal.DBServer.Pass = "Sa123456";
        ////    ExxisCorePortal.DBServer.DriverConex = "SQL Server Native Client 11.0";
        ////    ExxisCorePortal.DBServer.sDbServerType = "7";

        ////    if (ExxisConexPortal.VerificaConexionDB(ExxisCorePortal.DBServer))
        ////    {
        ////        List<FEX.DBHelper.FEX.DBHelper.Parametro> lstParam = new List<FEX.DBHelper.FEX.DBHelper.Parametro>();
        ////        lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@RUC", typeof(string), _RUC, false));
        ////        lstParam.Add(new FEX.DBHelper.FEX.DBHelper.Parametro("@cufe", typeof(string), _cufe, false));

        ////        bool retorno = false;
        ////        try
        ////        {
        ////            retorno = FEX.Core.Access.FEXDataAccess.DBHelper.EjecutarProcedimiento(ExxisCorePortal.DBServer, "ActualizaAcuseRecibo(?,?)", lstParam, false);
        ////            //retorno = FEX.Core.Access.FEXDataAccess.DBHelper.EjecutarProcedimiento(ExxisCorePortal.DBServer, "RegistraTxEmision(?,?,?)", lstParam, false);
        ////            retorno = true;
        ////        }

        ////        catch (Exception ex)
        ////        {
        ////            retorno = false;
        ////        }

        ////        ExxisCorePortal = null;
        ////        ExxisConexPortal = null;
        ////        return retorno;
        ////    }
        ////    else
        ////    {
        ////        return false;
        ////    }
        ////}

        ////private static string serverName()
        ////{
        ////    return "hanab1d:30015";
        ////}
        ///


    }
}