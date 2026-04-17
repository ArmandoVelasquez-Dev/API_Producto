namespace UMGProductos.Models
{
    public class PedidoRequest
    {
        public string UsuarioId { get; set; } = null!;
        public string MsgValidado { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public string Cliente { get; set; } = null!;
        public string Producto { get; set; } = null!;
        public int Cantidad { get; set; }
    }
}
