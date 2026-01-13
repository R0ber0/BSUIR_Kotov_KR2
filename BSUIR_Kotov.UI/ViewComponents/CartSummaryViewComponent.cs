using Microsoft.AspNetCore.Mvc;
using System;

namespace BSUIR_Kotov.UI.ViewComponents  
{
    public class CartSummaryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var model = new CartSummaryModel { ItemCount = 0, TotalCost = 00.00m }; 
            return View(model);  
        }
    }

    public class CartSummaryModel
    {
        public int ItemCount { get; set; }
        public decimal TotalCost { get; set; }
    }
}