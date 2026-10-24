using System.Collections.Generic;
using UnityEngine;

namespace Kopdes
{
    public class Cashier : Interactable
    {
        public Transform queueStart;
        public Vector3 queueDir = Vector3.forward;
        public float slotSpacing = 0.9f;
        public readonly List<Customer> queue = new List<Customer>();

        public Vector3 SlotPos(int i) { return queueStart.position + queueDir * (i * slotSpacing); }

        public override string Prompt(PlayerController p)
        {
            if (queue.Count == 0) return "Belum ada pelanggan di kasir";
            var c = queue[0];
            return c.IsReady ? $"[E] Layani pelanggan - total {GameManager.Rp(c.basket)}" : "Pelanggan sedang mendekat...";
        }

        public override void Interact(PlayerController p)
        {
            if (queue.Count == 0 || !queue[0].IsReady) return;
            var c = queue[0];
            queue.RemoveAt(0);
            c.Pay();
        }
    }
}
