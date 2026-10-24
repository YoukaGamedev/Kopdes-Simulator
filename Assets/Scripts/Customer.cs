using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kopdes
{
    public class Customer : MonoBehaviour
    {
        public static readonly List<Customer> All = new List<Customer>();

        public float speed = 2.2f;
        public int basket;

        GameManager gm;
        bool paid;

        void Awake() { All.Add(this); }
        void OnDestroy() { All.Remove(this); }

        public void Init(GameManager g)
        {
            gm = g;
            StartCoroutine(Routine());
        }

        public bool IsReady
        {
            get
            {
                var q = gm.cashier.queue;
                return !paid && q.Count > 0 && q[0] == this &&
                       (transform.position - gm.cashier.SlotPos(0)).sqrMagnitude < 0.06f;
            }
        }

        public void Pay()
        {
            paid = true;
            gm.AddSale(basket);
        }

        public void ForceLeave()
        {
            StopAllCoroutines();
            gm.cashier.queue.Remove(this);
            StartCoroutine(Leave());
        }

        IEnumerator Routine()
        {
            yield return Walk(gm.doorInside.position);

            var pool = new List<Shelf>(gm.shelves);
            int want = Mathf.Min(Random.Range(1, 4), pool.Count);
            for (int i = 0; i < want; i++)
            {
                int k = Random.Range(0, pool.Count);
                var s = pool[k]; pool.RemoveAt(k);

                var sp = s.StandPoint;
                yield return Walk(new Vector3(sp.x, 0f, 0f));
                yield return Walk(sp);
                FaceTowards(s.transform.position);
                yield return new WaitForSeconds(Random.Range(1f, 2f));

                if (s.TryTake()) basket += s.price;
                else gm.AddReputation(-1.5f);           // barang habis -> kecewa
            }

            if (basket <= 0) { gm.lost++; yield return Leave(); yield break; }

            var cashier = gm.cashier;
            cashier.queue.Add(this);
            float patience = 45f;
            while (!paid)
            {
                int idx = Mathf.Max(0, cashier.queue.IndexOf(this));
                MoveToward(cashier.SlotPos(idx));
                patience -= Time.deltaTime;
                if (patience <= 0f)
                {
                    cashier.queue.Remove(this);
                    gm.lost++;
                    gm.AddReputation(-3f);               // antre kelamaan
                    break;
                }
                yield return null;
            }
            yield return Leave();
        }

        IEnumerator Leave()
        {
            yield return Walk(gm.doorInside.position);
            yield return Walk(gm.doorOutside.position);
            Destroy(gameObject);
        }

        IEnumerator Walk(Vector3 target)
        {
            target.y = 0f;
            while ((transform.position - target).sqrMagnitude > 0.0025f)
            {
                MoveToward(target);
                yield return null;
            }
        }

        void MoveToward(Vector3 t)
        {
            t.y = 0f;
            var p = transform.position;
            var d = t - p; d.y = 0f;
            if (d.sqrMagnitude > 0.0004f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), 10f * Time.deltaTime);
            transform.position = Vector3.MoveTowards(p, t, speed * Time.deltaTime);
        }

        void FaceTowards(Vector3 t)
        {
            var d = t - transform.position; d.y = 0f;
            if (d.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(d);
        }
    }
}
