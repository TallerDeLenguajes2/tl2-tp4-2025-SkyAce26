namespace Cadeteria.Controllers;

using MiCadeteria;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CadeteriaController : ControllerBase
{
    private static Cadeteria _cadeteria;
    public CadeteriaController()
    {
        if (_cadeteria == null)
        {
            var ruta = Path.Combine(Environment.CurrentDirectory, "Datos", "cadetes.csv");
            List<Cadete> listaCadetes = Cadeteria.LeerCadetesDesdeCSV(ruta);

            _cadeteria = new Cadeteria("MiCadeteria", "12345678", listaCadetes);
        }
    }

    [HttpGet("pedidos")]
    public IActionResult GetPedidos()
    {
        return Ok(_cadeteria.GetListadoPedidos());
    }

    [HttpGet("cadetes")]
    public IActionResult GetCadetes()
    {
        return Ok(_cadeteria.GetListadoCadetes());
    }

    [HttpGet("informe")]
    public IActionResult GetInforme()
    {
        string informe = _cadeteria.generarInforme();
        return Ok(informe);
    }

    [HttpPost("agregar-pedido")]
    public IActionResult AgregarPedido(Pedidos pedido)
    {
        bool agregar = _cadeteria.agregarPedido(pedido);
        if (agregar) return Ok("Pedido agregado");
        return BadRequest("No se pudo agregar el pedido");
    }

    [HttpPut("asignar-pedido")]
    public IActionResult AsignarPedido(int nroPedido, int idCadete)
    {
        var pedido = _cadeteria.GetListadoPedidos().Find(p => p.GetNro() == nroPedido);
        if (pedido == null) return NotFound("Pedido no encontrado");

        bool asignar = _cadeteria.asignarPedidoCadete(idCadete, pedido);
        if (asignar) return Ok("Pedido asignado al cadete");
        return NotFound("El pedido no se pudo asignar al cadete.");
    }

    [HttpPut("cambiar-estado")]
    public IActionResult CambiarEstadoPedido(int nroPedido, int nuevoEstado)
    {
        string estadoNuevo;
        switch (nuevoEstado)
        {
            case 0:
                estadoNuevo = "Entregado";
                break;
            case 1:
                estadoNuevo = "EnProceso";
                break;
            default:
                estadoNuevo = "incorrecto";
                break;
        }

        bool cambiar = _cadeteria.cambiarEstadoPedido(nroPedido, estadoNuevo);
        if (cambiar) return Ok("Pedido cambiado de estado");
        return NotFound("Pedido no encontrado");
    }

    [HttpPut("reasignar-pedido")]
    public IActionResult CambiarCadetePedido(int nroPedido, int idCadeteNuevo)
    {
        var pedido = _cadeteria.GetListadoPedidos().Find(p => p.GetNro() == nroPedido);
        if (pedido == null) return NotFound("Pedido no encontrado.");

        var cadeteActual = pedido.GetCadete();
        if (cadeteActual == null) return BadRequest("El pedido no tiene cadete asignado actualmente.");

        int idCadete = cadeteActual.GetId();

        bool reasignar = _cadeteria.reasignarPedidos(idCadete, idCadeteNuevo, nroPedido);
        if (reasignar) return Ok("Pedido reasignado.");
        return NotFound("El pedido no pudo ser reasignado");
    }


}