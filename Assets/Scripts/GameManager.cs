using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kopdes
{
    public enum GameState { Title, Playing, DayEnd, GameOver }

    public class GameManager : MonoBehaviour
    {
        public static GameManager I { get; private set; }

        [Header("Referensi (diisi otomatis oleh KopdesBuilder)")]
        public Cashier cashier;
        public Transform doorOutside, doorInside;
        public Material customerMaterial;

        [Header("Ekonomi")]
        public int money = 200000;
        public int dailyRent = 50000;
        public int wholesalePrice = 2500;

        [Header("Hari")]
        public float dayLength = 180f;      // detik nyata per hari
        public int openHour = 8, closeHour = 22;
        public int maxCustomers = 6;

        [Header("Status")]
        public GameState state = GameState.Title;
        public int day = 1;
        public float reputation = 50f;
        public int served, lost, revenue, spent;

        [HideInInspector] public Shelf[] shelves;
        PlayerController player;
        float dayTimer, spawnTimer;
        string gameOverReason = "";

        void Awake() { I = this; }

        void Start()
        {
            shelves = FindObjectsByType<Shelf>(FindObjectsSortMode.None);
            player = FindFirstObjectByType<PlayerController>();
        }

        // ---------- Logika ----------
        void Update()
        {
            switch (state)
            {
                case GameState.Title:
                    if (GameInput.Interact()) StartDay();
                    break;

                case GameState.Playing:
                    dayTimer += Time.deltaTime;
                    spawnTimer -= Time.deltaTime;
                    if (spawnTimer <= 0f && Customer.All.Count < maxCustomers && dayTimer < dayLength - 20f)
                    {
                        Spawn();
                        spawnTimer = Random.Range(0.7f, 1.3f) * Mathf.Lerp(14f, 5f, reputation / 100f);
                    }
                    if (dayTimer >= dayLength) EndDay();
                    break;

                case GameState.DayEnd:
                    if (GameInput.Interact()) { day++; StartDay(); }
                    break;

                case GameState.GameOver:
                    if (GameInput.Interact()) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                    break;
            }
        }

        void StartDay()
        {
            state = GameState.Playing;
            dayTimer = 0f; spawnTimer = 2f;
            served = lost = revenue = spent = 0;
        }

        void EndDay()
        {
            state = GameState.DayEnd;
            foreach (var c in new List<Customer>(Customer.All)) c.ForceLeave();
            money -= dailyRent; spent += dailyRent;
            if (money < 0) { state = GameState.GameOver; gameOverReason = "Uang habis, Kopdes bangkrut!"; }
        }

        void Spawn()
        {
            var root = new GameObject("Customer");
            root.transform.position = doorOutside.position;

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Destroy(body.GetComponent<Collider>());
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0, 0.75f, 0);
            body.transform.localScale = new Vector3(0.55f, 0.75f, 0.55f);
            var m1 = new Material(customerMaterial) { color = Color.HSVToRGB(Random.value, 0.55f, 0.85f) };
            body.GetComponent<Renderer>().sharedMaterial = m1;

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(head.GetComponent<Collider>());
            head.transform.SetParent(root.transform, false);
            head.transform.localPosition = new Vector3(0, 1.68f, 0);
            head.transform.localScale = Vector3.one * 0.36f;
            var m2 = new Material(customerMaterial) { color = new Color(0.85f, 0.65f, 0.5f) };
            head.GetComponent<Renderer>().sharedMaterial = m2;

            root.AddComponent<Customer>().Init(this);
        }

        public void AddSale(int amount)
        {
            money += amount; revenue += amount; served++;
            AddReputation(2f);
        }

        public void AddReputation(float d)
        {
            reputation = Mathf.Clamp(reputation + d, 0f, 100f);
            if (reputation <= 0f && state == GameState.Playing)
            {
                state = GameState.GameOver;
                gameOverReason = "Reputasi hancur, warga tidak mau belanja lagi!";
            }
        }

        public static string Rp(int v)
        {
            return (v < 0 ? "-" : "") + "Rp " + Mathf.Abs(v).ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
        }

        string TimeString()
        {
            float t = state == GameState.Playing ? dayTimer / dayLength : 1f;
            float h = openHour + (closeHour - openHour) * t;
            int hh = Mathf.FloorToInt(h), mm = Mathf.FloorToInt((h - hh) * 60f);
            return hh.ToString("00") + ":" + mm.ToString("00");
        }

        // ---------- UI (IMGUI, tanpa dependensi package) ----------
        GUIStyle style;

        void Panel(Rect r, float a)
        {
            var c = GUI.color; GUI.color = new Color(0, 0, 0, a);
            GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = c;
        }

        void Txt(Rect r, string t, int size, TextAnchor anchor, Color col, bool bold = false)
        {
            if (style == null) style = new GUIStyle(GUI.skin.label) { richText = false, wordWrap = true };
            style.fontSize = Mathf.RoundToInt(size * Screen.height / 1080f);
            style.alignment = anchor;
            style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            style.normal.textColor = Color.black;
            GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), t, style);
            style.normal.textColor = col;
            GUI.Label(r, t, style);
        }

        void OnGUI()
        {
            float s = Screen.height / 1080f, W = Screen.width, H = Screen.height;
            var white = Color.white;
            var red = new Color(1f, 0.3f, 0.3f);

            if (state == GameState.Playing)
            {
                Panel(new Rect(20 * s, 20 * s, 460 * s, 200 * s), 0.5f);
                Txt(new Rect(36 * s, 26 * s, 440 * s, 50 * s), $"Hari {day}   {TimeString()}", 36, TextAnchor.UpperLeft, white, true);
                Txt(new Rect(36 * s, 78 * s, 440 * s, 40 * s), "Uang: " + Rp(money), 30, TextAnchor.UpperLeft, new Color(0.6f, 1f, 0.6f));
                Txt(new Rect(36 * s, 116 * s, 440 * s, 40 * s), $"Reputasi: {reputation:0}/100", 28, TextAnchor.UpperLeft, white);
                Txt(new Rect(36 * s, 150 * s, 440 * s, 40 * s), $"Dilayani: {served}   Kecewa: {lost}", 26, TextAnchor.UpperLeft, white);
                if (player) Txt(new Rect(36 * s, 184 * s, 440 * s, 36 * s), $"Bawa barang: {player.carried}/{player.carryMax}", 26, TextAnchor.UpperLeft, new Color(1f, 0.9f, 0.4f));

                Txt(new Rect(0, H / 2 - 20 * s, W, 40 * s), "+", 36, TextAnchor.MiddleCenter, white);
                if (player && !string.IsNullOrEmpty(player.prompt))
                {
                    Panel(new Rect(W / 2 - 520 * s, H * 0.58f, 1040 * s, 60 * s), 0.45f);
                    Txt(new Rect(W / 2 - 520 * s, H * 0.58f, 1040 * s, 60 * s), player.prompt, 30, TextAnchor.MiddleCenter, white);
                }
                Txt(new Rect(20 * s, H - 50 * s, 1400 * s, 40 * s),
                    "WASD gerak | Mouse lihat | Shift lari | E interaksi | Esc lepas kursor", 22, TextAnchor.LowerLeft, new Color(1, 1, 1, 0.7f));
                return;
            }

            Panel(new Rect(0, 0, W, H), 0.75f);
            var r = new Rect(W / 2 - 700 * s, H / 2 - 360 * s, 1400 * s, 720 * s);

            if (state == GameState.Title)
            {
                Txt(new Rect(r.x, r.y, r.width, 120 * s), "KOPDES SIMULATOR", 96, TextAnchor.MiddleCenter, red, true);
                Txt(new Rect(r.x, r.y + 120 * s, r.width, 60 * s), "Kelola Koperasi Desa Merah Putih", 36, TextAnchor.MiddleCenter, white);
                Txt(new Rect(r.x, r.y + 230 * s, r.width, 340 * s),
                    "1. Ambil stok di GUDANG (peti coklat, kiri depan)\n" +
                    "2. Isi rak yang kosong dengan barang yang kamu bawa\n" +
                    "3. Layani pelanggan di KASIR (E) sebelum mereka bosan\n" +
                    "4. Rak kosong & antrean panjang menurunkan reputasi\n" +
                    "5. Bayar sewa tiap hari. Jangan sampai bangkrut!", 32, TextAnchor.UpperCenter, white);
                Txt(new Rect(r.x, r.y + 620 * s, r.width, 60 * s), "Tekan E / Enter untuk mulai", 40, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.4f), true);
            }
            else if (state == GameState.DayEnd)
            {
                Txt(new Rect(r.x, r.y, r.width, 100 * s), $"Hari {day} Selesai", 80, TextAnchor.MiddleCenter, white, true);
                Txt(new Rect(r.x, r.y + 140 * s, r.width, 400 * s),
                    $"Pelanggan dilayani : {served}\nPelanggan kecewa   : {lost}\n" +
                    $"Pendapatan         : {Rp(revenue)}\nPengeluaran (stok+sewa): {Rp(spent)}\n" +
                    $"Saldo              : {Rp(money)}\nReputasi           : {reputation:0}/100", 38, TextAnchor.UpperCenter, white);
                Txt(new Rect(r.x, r.y + 600 * s, r.width, 60 * s), "Tekan E untuk lanjut ke hari berikutnya", 38, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.4f), true);
            }
            else // GameOver
            {
                Txt(new Rect(r.x, r.y + 100 * s, r.width, 120 * s), "GAME OVER", 100, TextAnchor.MiddleCenter, red, true);
                Txt(new Rect(r.x, r.y + 260 * s, r.width, 100 * s), gameOverReason, 40, TextAnchor.MiddleCenter, white);
                Txt(new Rect(r.x, r.y + 380 * s, r.width, 80 * s), $"Kamu bertahan {day} hari", 38, TextAnchor.MiddleCenter, white);
                Txt(new Rect(r.x, r.y + 560 * s, r.width, 60 * s), "Tekan E untuk main lagi", 38, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.4f), true);
            }
        }
    }
}
