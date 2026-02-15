using System.Collections.Generic;
using System.Linq;

namespace Pollyglot.PortalWWW.Models.Shop;

public class CartVm
{
    public List<CartItemVm> Items { get; set; } = new();
    public decimal Razem => Items.Sum(item => item.CenaMiesieczna * item.Ilosc);
}
