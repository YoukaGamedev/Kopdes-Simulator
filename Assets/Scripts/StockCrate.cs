using UnityEngine;

namespace Kopdes
{
    public class StockCrate : Interactable
    {
        public override string Prompt(PlayerController p)
        {
            var gm = GameManager.I;
            if (p.carried >= p.carryMax) return "Tangan penuh - isi rak dulu";
            return $"[E] Ambil stok gudang ({GameManager.Rp(gm.wholesalePrice)}/pcs)  Dibawa: {p.carried}/{p.carryMax}";
        }

        public override void Interact(PlayerController p)
        {
            var gm = GameManager.I;
            int n = Mathf.Min(p.carryMax - p.carried, gm.money / gm.wholesalePrice);
            if (n <= 0) return;
            int cost = n * gm.wholesalePrice;
            gm.money -= cost; gm.spent += cost; p.carried += n;
        }
    }
}
