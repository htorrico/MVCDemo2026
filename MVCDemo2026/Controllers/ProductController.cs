using MVCDemo2026.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCDemo2026.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            //A la base de datos a traer la información
            //A la capa negocio a traer la información 
            List<ProductModel> models = new List<ProductModel>();
            models.Add(new ProductModel { ID = 1, Name = "Laptop", Decription = "Laptop de alta gama", Price = 1500.00m });
            models.Add(new ProductModel { ID = 2, Name = "Smartphone", Decription = "Smartphone con cámara de alta resolución", Price = 800.00m });
            models.Add(new ProductModel { ID = 3, Name = "Tablet", Decription = "Tablet con pantalla de 10 pulgadas", Price = 400.00m });
            models.Add(new ProductModel { ID = 4, Name = "Monitor", Decription = "Monitor de 27 pulgadas con resolución 4K", Price = 300.00m });



            return View(models);
        }
        public ActionResult Create()
        {
            return View();
        }

        public ActionResult Update()
        {
            return View();
        }

        public ActionResult Delete()
        {
            return View();
        }
    }
}