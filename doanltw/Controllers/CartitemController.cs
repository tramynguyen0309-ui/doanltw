using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using doanltw.Models;
using doanltw.Models.HOA;

namespace doanltw.Controllers
{
    public class CartitemController : Controller
    {
        HoaDb_newEntities db = new HoaDb_newEntities();
        const string CartSession = "CartSession";
        // GET: Cartitem
        public List<CartItem> GetCart()
        {
            var cart = Session[CartSession];
            if (cart == null)
            {
                var newCart = new List<CartItem>();
                Session[CartSession] = newCart;
                return newCart;
            }
            return (List<CartItem>)cart;
        }
        public ActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }
        public ActionResult AddItem(int productId, int quantity)
        {
            var product = db.tb_Product.Find(productId);
            if (product != null)
            {
                List<CartItem> cart = GetCart();
                var item = cart.FirstOrDefault(m => m.ProductId == productId);

                if (item != null)
                {
                    item.Quantity += quantity;
                }
                else
                {
                    var newItem = new CartItem()
                    {
                        ProductId = productId,
                        ProductName = product.Title,
                        Price = product.Price.GetValueOrDefault(),
                        ImagePath = product.ImagePath,
                        Quantity = quantity
                    };
                    cart.Add(newItem);
                }
                Session[CartSession] = cart;
            }
            return RedirectToAction("Index");
        }

        public ActionResult UpdateQuantity(int productId, int newQuantity)
        {
            var cart = GetCart();

            // 1. Nếu số lượng <= 0, coi như xóa sản phẩm
            if (newQuantity <= 0)
            {
                return RedirectToAction("RemoveItem", new { productId = productId });
            }

            // 2. Tìm sản phẩm và cập nhật số lượng
            var item = cart.FirstOrDefault(m => m.ProductId == productId);
            if (item != null)
            {
                item.Quantity = newQuantity;
                Session[CartSession] = cart; // Lưu lại Session
            }

            return RedirectToAction("Index");
        }
        
        public ActionResult RemoveItem(int productId)
        {
            var cart = GetCart();

            // 1. Tìm sản phẩm muốn xóa
            var itemToRemove = cart.FirstOrDefault(m => m.ProductId == productId);

            // 2. Xóa sản phẩm và lưu lại Session
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                Session[CartSession] = cart; // Lưu lại Session
            }

            return RedirectToAction("Index"); // Quay lại trang Giỏ hàng
        }


        [ChildActionOnly]
        public PartialViewResult CartPartial()
        {
            var cart = GetCart();
       
            ViewBag.CartCount = cart.Sum(x => x.Quantity); 
            return PartialView("_CartPartial");
        }
    }
}