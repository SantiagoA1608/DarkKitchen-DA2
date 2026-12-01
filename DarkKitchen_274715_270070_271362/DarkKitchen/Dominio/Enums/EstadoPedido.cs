namespace Dominio.Enums;

public enum EstadoPedido
{
    /// <summary>Pedido solicitado por el cliente, aún no preparado.</summary>
    Pendiente,

    /// <summary>Pedido listo para ser entregado.</summary>
    Preparado,

    /// <summary>Pedido cancelado por el administrativo, no se entregará.</summary>
    Cancelado,

    /// <summary>Pedido en proceso de entrega al cliente.</summary>
    EnCamino,

    /// <summary>Pedido recibido por el cliente.</summary>
    Entregado,

    /// <summary>Pedido que no pudo entregarse porque no había nadie en la dirección.</summary>
    NoEntregado,

    /// <summary>Pedido demorado por el preparador, puede pasar a Preparado o Cancelado.</summary>
    Demorado,
}
