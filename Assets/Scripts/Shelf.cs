using System.Collections.Generic;
using UnityEngine;

namespace Kopdes
{
    public class Shelf : Interactable
    {
        public string productName = "Barang";
        public int price = 3500;
        public int maxStock = 8;
        public int stock = 4;
        public Color itemColor = Color.white;

        readonly List<GameObject> items = new List<GameObject>();

        /// Titik berdiri pelanggan (di depan rak).
        public Vector3 StandPoint
        {
            get { var p = transform.position + transform.forward * 1.4f; p.y = 0f; return p; }
        }

        void Start()
        {
            var body = transform.Find("Body");
            Material mat = null;
            if (body && body.TryGetComponent<Renderer>(out var r))
            {
                mat = new Material(r.sharedMaterial);
                mat.color = itemColor;
            }
            for (int i = 0; i < maxStock; i++)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(g.GetComponent<Collider>());
                g.transform.SetParent(transform, false);
                g.transform.localPosition = new Vector3(-0.9f + (i % 4) * 0.6f, 0.6f + (i / 4) * 0.6f, 0.45f);
                g.transform.localScale = new Vector3(0.45f, 0.45f, 0.3f);
                if (mat) g.GetComponent<Renderer>().sharedMaterial = mat;
                items.Add(g);
            }
            Refresh();
        }

        public void Refresh()
        {
            for (int i = 0; i < items.Count; i++) items[i].SetActive(i < stock);
        }

        public bool TryTake()
        {
            if (stock <= 0) return false;
            stock--; Refresh(); return true;
        }

        public override string Prompt(PlayerController p)
        {
            string s = $"{productName}  {GameManager.Rp(price)}  [{stock}/{maxStock}]";
            if (p.carried > 0 && stock < maxStock) return $"[E] Isi rak - {s}";
            return stock >= maxStock ? $"{s} (penuh)" : $"{s} (bawa barang dari gudang)";
        }

        public override void Interact(PlayerController p)
        {
            int n = Mathf.Min(p.carried, maxStock - stock);
            if (n <= 0) return;
            stock += n; p.carried -= n; Refresh();
        }
    }
}
