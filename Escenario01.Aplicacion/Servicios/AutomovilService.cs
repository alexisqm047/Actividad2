using Escenario01.Aplicacion.Dtos;
using Escenario01.Aplicacion.Interfaces;
using Escenario01.Dominio.Entidades;
using Escenario01.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escenario01.Aplicacion.Servicios;

public class AutomovilService : IAutomovilService
{
    private readonly IAutomovilBuilder _builder;
    public AutomovilService(IAutomovilBuilder builder)
    {
        _builder = builder;
    }
    public async Task<dtoAutomovilResponse> CrearAsync(dtoCrearAutomovilRequest request)
    {
        Automovil automovil = _builder
            .ConMotor(request.motor)
            .ConColor(request.color)
            .ConLlantas(request.llantas)
            .ConSistemaSonido(request.sistemaSonido)
            .ConInteriores(request.interiores)
            .ConPrecio(request.precio)
            .Build();

        if (request.tieneGps)
        {
            _builder.ConGps(request.gps);
        }
        else {
            _builder.ConGps("Sin GPS");
        }


        if (request.tieneTecho)
        {
            _builder.ConTechoSolar(request.techo);
        }
        else
        {
            _builder.ConTechoSolar("Techo Estandard");
        }
        

        automovil = _builder.Build();

        var response = new dtoAutomovilResponse
        {
            motor = automovil.motor,
            color = automovil.color,
            llantas = automovil.llantas,
            sistemaSonido = automovil.sistemaSonido,
            interiores = automovil.interiores,
            gps = automovil.navegacionGps,
            techo = automovil.techo,
            precio = automovil.precio
        };

        return await Task.FromResult(response);
    }
}
