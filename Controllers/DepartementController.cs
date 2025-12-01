using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

using GestEmpASP.Models;


namespace GestEmpASP.Controllers

{
    public class DepartementController: Controller
    {
    
    public DepartementController()
    {
    }

    [HttpGet]

    public IActionResult Index ()
    {
        return View();
    }  
    [HttpPost]

    public IActionResult Create ()
        {
            return View();
        } 
    }    
}
