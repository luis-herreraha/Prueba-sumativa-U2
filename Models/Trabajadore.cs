using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace U1_evaluacion_sumativa.Models;

public partial class Trabajadore
{
    public int Id { get; set; }

    public string Cargo { get; set; } = null!;

    public int InicioProyectoId { get; set; }

    public int UsuariosId { get; set; }

    public virtual InicioProyecto InicioProyecto { get; set; } = null!;
    [ValidateNever]
    public virtual Usuario Usuarios { get; set; } = null!;
}
