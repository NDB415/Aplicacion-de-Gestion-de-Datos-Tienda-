using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoJonathanDiaz_1.Conexion
{
    internal class Protocolo
    {

        // ── Categoría Vehículo ──
        public const string INSERT_CATEGORIA = "INSERT_CATEGORIA";
        public const string CONSULTAR_CATEGORIAS = "CONSULTAR_CATEGORIAS";

        // ── Vehículo ──
        public const string INSERT_VEHICULO = "INSERT_VEHICULO";
        public const string CONSULTAR_VEHICULOS = "CONSULTAR_VEHICULOS";

        // ── Vendedor ──
        public const string INSERT_VENDEDOR = "INSERT_VENDEDOR";
        public const string CONSULTAR_VENDEDORES = "CONSULTAR_VENDEDORES";

        // ── Sucursal ──
        public const string INSERT_SUCURSAL = "INSERT_SUCURSAL";
        public const string CONSULTAR_SUCURSALES = "CONSULTAR_SUCURSALES";

        // ── Cliente ──
        public const string INSERT_CLIENTE = "INSERT_CLIENTE";
        public const string CONSULTAR_CLIENTES = "CONSULTAR_CLIENTES";

        // ── Vehículo x Sucursal ──
        public const string INSERT_VEH_SUC = "INSERT_VEH_SUC";
        public const string CONSULTAR_VEH_SUC = "CONSULTAR_VEH_SUC";

        // ── Venta ──
        public const string REGISTRAR_VENTA = "REGISTRAR_VENTA";
        public const string CONSULTAR_VEH_POR_SUC = "CONSULTAR_VEH_POR_SUC";
        public const string CONSULTAR_VENTAS_CLIENTE = "CONSULTAR_VENTAS_CLIENTE";

        public const string BUSCAR_CLIENTE = "BUSCAR_CLIENTE";

        // ── Respuestas del servidor ──
        public const string OK = "OK";
        public const string ERROR = "ERROR";
        public const string FIN = "FIN";         // fin de lista
        public const string FILA = "FILA";        // una fila de datos

    }
}
