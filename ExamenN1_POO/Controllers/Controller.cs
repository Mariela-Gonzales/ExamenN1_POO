
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ExamenN1_POO.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    
    public class Controller : ControllerBase
    {
        
        [HttpGet("/api/salud/imcpeso={peso}&altura={altura}")]
         public IActionResult Controller.IMC (int IMC)
        {
            int IMC == int imcpeso /(altura*altura)
        
            if (IMC < 18.5) 
                return Ok ( new{Message="Bajo peso"});
            else if (IMC < 25)
                return Ok ( new{Message="Normal"}); 
           else if (IMC < 30) 
                return Ok ( new{Message="Sobrepeso"});
            else 
                return Ok ( new{Message="Obesidad"});

        }
    

        [HttpGet("/api/matematicas/tabla/{numero} hasta={limite}")]
        public IActionResult tabla (int Limit);
        int numeroo;
  
        if (Limit < 0)
        {
            return BadRequest ("El limite debe ser positivo");
        }
        list <int> sequence = new List <int>();
        int a = 0;
        int b= 0;
        while (a<=Limit)
        {
            result= numeroo * a ;
            int temp = a + b;
            a = b;

        }
        return Ok ( new{Message= numeroo + "x" + a + "="+result});
    }

}

        [HttpGet(/api/conversiones/temperatura)]
        public IActionResult conversiones(int temperatura)
        double C;
        double F;
        double K;

        {
             CelsiusaFarenheit== (C × 9/5) + 32;
             FarenheitaCelsius== (F - 32) × 5/9;
             CelsiusaKelvin== C + 273.15;
             KelvinaCelsius=== K- 273.15;
        }

        return Ok(new { conversiones });

         [HttpPost] 
         public IActionResult Create(Contraseña)
         public class Controller
            [Required]
            [StringLength(20, ErrorMessage = "La contraseña debe contener al menos 8 dígitos", MinimumLength = 8)]


}

}


 
