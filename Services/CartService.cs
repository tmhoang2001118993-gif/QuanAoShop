using System.Text.Json;
using QuanAoShop.Models;
using Microsoft.AspNetCore.Http;

namespace QuanAoShop.Services
{
    /// <summary>Giỏ hàng lưu trong Session (dạng JSON).</summary>
    public class CartService
    {
        private const string Key = "GIO_HANG";
        private readonly IHttpContextAccessor _accessor;

        public CartService(IHttpContextAccessor accessor) { _accessor = accessor; }

        private ISession Session => _accessor.HttpContext!.Session;

        public List<CartItem> Items()
        {
            var json = Session.GetString(Key);
            if (string.IsNullOrEmpty(json)) return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void Save(List<CartItem> items) =>
            Session.SetString(Key, JsonSerializer.Serialize(items));

        public void Add(CartItem item)
        {
            var items = Items();
            var cur = items.FirstOrDefault(x => x.MaSanPham == item.MaSanPham && x.Size == item.Size);
            if (cur != null) cur.SoLuong += item.SoLuong;
            else items.Add(item);
            Save(items);
        }

        public void SetQty(int index, int soLuong)
        {
            var items = Items();
            if (index < 0 || index >= items.Count) return;
            items[index].SoLuong = Math.Clamp(soLuong, 1, 20);
            Save(items);
        }

        public void Remove(int index)
        {
            var items = Items();
            if (index < 0 || index >= items.Count) return;
            items.RemoveAt(index);
            Save(items);
        }

        public void Clear() => Session.Remove(Key);

        public int Count() => Items().Sum(x => x.SoLuong);

        public decimal Total() => Items().Sum(x => x.DonGia * x.SoLuong);
    }
}
